#region Purpose
// Reads nuget.org registration once per package id and derives search and latest versions from that read.
#endregion

#region Design
// Uses nuget.org's registration index to avoid the NuGet.Protocol dependency chain.
// Keeps NuGet.Versioning for NuGet-compatible parsing, normalization, and comparison.
// Registration metadata INCLUDES unlisted versions. Search keeps them (Listed=false)
// so existence checks see versions nuget.org still rejects on republish. Latest
// selection skips catalogEntry.listed == false. The service targets nuget.org
// package version checks, not authenticated/custom feeds.
// The parameterless constructor stores one walk per package id for the process.
// SearchAsync and GetLatestVersionsAsync share that walk, including a walk that
// is still in flight. The stored list keeps every version. A 404 and a failed
// walk are dropped when the attempt finishes so a later call can retry. Callers
// that already joined the attempt observe that one result. The caller's
// cancellation token cancels only that caller's wait. The HttpMessageHandler
// constructor keeps a separate cache so a stand-in handler cannot fill the
// process cache. The caller owns that handler.
// - StartRegistrationRead: Queue the walk so GetOrStartRegistration publishes the in-flight task before the
//   walk can finish and drop a 404 or a failure.
// - AddLeafVersions: Absent "listed" means listed. False is an unlisted version that still occupies the
//   id/version on the feed.
#endregion

namespace TimeWarp.Amuru;

public sealed class NuGetPackageService : INuGetPackageService
{
  private const string RegistrationBaseUrl = "https://api.nuget.org/v3/registration5-gz-semver2";
  private static readonly HttpClient SharedHttpClient = new
  (
    new HttpClientHandler
    {
      AutomaticDecompression = System.Net.DecompressionMethods.GZip | System.Net.DecompressionMethods.Deflate,
      CheckCertificateRevocationList = true
    }
  );

  private static readonly ConcurrentDictionary<string, Task<RegistrationSnapshot>> ProcessRegistrations = new(StringComparer.Ordinal);

  private readonly ConcurrentDictionary<string, Task<RegistrationSnapshot>> Registrations;
  private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> SendAsync;

  public NuGetPackageService()
    : this
    (
      ProcessRegistrations,
      static (httpRequestMessage, cancellationToken) => SharedHttpClient.SendAsync(httpRequestMessage, cancellationToken)
    )
  {
  }

  public NuGetPackageService([TypeStemIdentifier("Shipped public API name")] HttpMessageHandler handler)
    : this
    (
      new ConcurrentDictionary<string, Task<RegistrationSnapshot>>(StringComparer.Ordinal),
      CreateSend(handler)
    )
  {
  }

  private NuGetPackageService
  (
    ConcurrentDictionary<string, Task<RegistrationSnapshot>> registrations,
    Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> sendAsync
  )
  {
    Registrations = registrations;
    SendAsync = sendAsync;
  }

  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Reliability",
    "CA2000",
    Justification = "disposeHandler is false. The invoker only forwards to the caller-owned handler and holds no resources of its own. The send delegate keeps it alive for the life of this service."
  )]
  private static Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> CreateSend(HttpMessageHandler httpMessageHandler)
  {
    ArgumentNullException.ThrowIfNull(httpMessageHandler);
    HttpMessageInvoker httpMessageInvoker = new(httpMessageHandler, disposeHandler: false);
    return (httpRequestMessage, cancellationToken) => httpMessageInvoker.SendAsync(httpRequestMessage, cancellationToken);
  }

  public async Task<NuGetSearchResult?> SearchAsync(string packageId, CancellationToken cancellationToken = default)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(packageId);

    RegistrationSnapshot registrationSnapshot = await GetRegistrationAsync(packageId, cancellationToken).ConfigureAwait(false);
    if (!registrationSnapshot.Found || registrationSnapshot.Versions.Count == 0)
    {
      return null;
    }

    #pragma warning disable IDE0007
    List<NuGetPackageVersion> packageVersions = registrationSnapshot.Versions
#pragma warning restore IDE0007
      .OrderByDescending(static registeredPackageVersion => registeredPackageVersion.NuGetVersion, VersionComparer.Default)
      .Select(static registeredPackageVersion => new NuGetPackageVersion(registeredPackageVersion.NuGetVersion.ToNormalizedString(), Listed: registeredPackageVersion.Listed))
      .ToList();

    return new NuGetSearchResult(packageId, packageVersions);
  }

  public async Task<PackageVersionInfo?> GetLatestVersionsAsync(string packageId, CancellationToken cancellationToken = default)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(packageId);

    RegistrationSnapshot registrationSnapshot = await GetRegistrationAsync(packageId, cancellationToken).ConfigureAwait(false);
    if (!registrationSnapshot.Found)
    {
      return null;
    }

    NuGetVersion? stableVersionNuGetVersion = null;
    NuGetVersion? prereleaseVersionNuGetVersion = null;

    foreach (RegisteredPackageVersion registeredPackageVersion in registrationSnapshot.Versions)
    {
      if (!registeredPackageVersion.Listed)
      {
        continue;
      }

      NuGetVersion nuGetVersion = registeredPackageVersion.NuGetVersion;
      if (!nuGetVersion.IsPrerelease)
      {
        if (stableVersionNuGetVersion == null || nuGetVersion > stableVersionNuGetVersion)
        {
          stableVersionNuGetVersion = nuGetVersion;
        }
      }
      else
      {
        if (prereleaseVersionNuGetVersion == null || nuGetVersion > prereleaseVersionNuGetVersion)
        {
          prereleaseVersionNuGetVersion = nuGetVersion;
        }
      }
    }

    if (stableVersionNuGetVersion == null && prereleaseVersionNuGetVersion == null)
    {
      return null;
    }

    return new PackageVersionInfo
    (
      stableVersionNuGetVersion?.ToNormalizedString(),
      prereleaseVersionNuGetVersion?.ToNormalizedString()
    );
  }

  public string? ParseVersion(string version)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(version);

    string normalized = version.StartsWith('v', StringComparison.Ordinal) ? version[1..] : version;

    if (NuGetVersion.TryParse(normalized, out NuGetVersion? parsedNuGetVersion))
    {
      return parsedNuGetVersion.ToNormalizedString();
    }

    return null;
  }

  public int CompareVersions(string version1, string version2)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(version1);
    ArgumentException.ThrowIfNullOrWhiteSpace(version2);

    if (!NuGetVersion.TryParse(version1, out NuGetVersion? v1NuGetVersion))
    {
      throw new ArgumentException($"Invalid version format: {version1}", nameof(version1));
    }

    if (!NuGetVersion.TryParse(version2, out NuGetVersion? v2NuGetVersion))
    {
      throw new ArgumentException($"Invalid version format: {version2}", nameof(version2));
    }

    return v1NuGetVersion.CompareTo(v2NuGetVersion);
  }

  public string GetUpdateType(string currentVersion, string latestVersion)
  {
    ArgumentException.ThrowIfNullOrWhiteSpace(currentVersion);
    ArgumentException.ThrowIfNullOrWhiteSpace(latestVersion);

    if (!NuGetVersion.TryParse(currentVersion, out NuGetVersion? currentNuGetVersion))
    {
      throw new ArgumentException($"Invalid version format: {currentVersion}", nameof(currentVersion));
    }

    if (!NuGetVersion.TryParse(latestVersion, out NuGetVersion? latestNuGetVersion))
    {
      throw new ArgumentException($"Invalid version format: {latestVersion}", nameof(latestVersion));
    }

    if (currentNuGetVersion.CompareTo(latestNuGetVersion) >= 0)
    {
      return "none";
    }

    if (currentNuGetVersion.IsPrerelease && !latestNuGetVersion.IsPrerelease &&
        currentNuGetVersion.Major == latestNuGetVersion.Major &&
        currentNuGetVersion.Minor == latestNuGetVersion.Minor &&
        currentNuGetVersion.Patch == latestNuGetVersion.Patch)
    {
      return "stable";
    }

    if (latestNuGetVersion.Major > currentNuGetVersion.Major) return "major";
    if (latestNuGetVersion.Minor > currentNuGetVersion.Minor) return "minor";
    return "patch";
  }

  private readonly record struct RegisteredPackageVersion(NuGetVersion NuGetVersion, bool Listed);

  private readonly record struct RegistrationSnapshot
  (
    bool Found,
    IReadOnlyList<RegisteredPackageVersion> Versions
  );

  private async Task<RegistrationSnapshot> GetRegistrationAsync(string packageId, CancellationToken cancellationToken)
  {
    string key = packageId.ToLowerInvariant();
    Task<RegistrationSnapshot> registration = GetOrStartRegistration(key);
    return await registration.WaitAsync(cancellationToken).ConfigureAwait(false);
  }

  private Task<RegistrationSnapshot> GetOrStartRegistration(string key)
  {
    while (true)
    {
      if (Registrations.TryGetValue(key, out Task<RegistrationSnapshot>? existing))
      {
        if (IsReusable(existing))
        {
          return existing;
        }

        Registrations.TryRemove(new KeyValuePair<string, Task<RegistrationSnapshot>>(key, existing));
        continue;
      }

      TaskCompletionSource<RegistrationSnapshot> createdTaskCompletionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);
      if (!Registrations.TryAdd(key, createdTaskCompletionSource.Task))
      {
        continue;
      }

      StartRegistrationRead(key, createdTaskCompletionSource);
      return createdTaskCompletionSource.Task;
    }
  }

  private static bool IsReusable(Task<RegistrationSnapshot> registration)
  {
    if (!registration.IsCompleted)
    {
      return true;
    }

    return registration.Status == TaskStatus.RanToCompletion && registration.Result.Found;
  }

  private void StartRegistrationRead(string key, TaskCompletionSource<RegistrationSnapshot> createdTaskCompletionSource)
  {
    _ = Task.Run(() => ReadAndPublishAsync(key, createdTaskCompletionSource));
  }

  [System.Diagnostics.CodeAnalysis.SuppressMessage(
    "Design",
    "CA1031",
    Justification = "Every failed walk must leave the cache and complete the shared task. JSON, IO, and HTTP failures are all retryable and none of them may stick."
  )]
  private async Task ReadAndPublishAsync(string key, TaskCompletionSource<RegistrationSnapshot> createdTaskCompletionSource)
  {
    try
    {
      RegistrationSnapshot registrationSnapshot = await ReadRegistrationAsync(key).ConfigureAwait(false);
      if (!registrationSnapshot.Found)
      {
        createdTaskCompletionSource.TrySetResult(registrationSnapshot);
        Registrations.TryRemove(new KeyValuePair<string, Task<RegistrationSnapshot>>(key, createdTaskCompletionSource.Task));
        return;
      }

      createdTaskCompletionSource.TrySetResult(registrationSnapshot);
    }
    catch (Exception exception)
    {
      createdTaskCompletionSource.TrySetException(exception);
      Registrations.TryRemove(new KeyValuePair<string, Task<RegistrationSnapshot>>(key, createdTaskCompletionSource.Task));
      ObserveFault(createdTaskCompletionSource.Task);
    }
  }

  private static void ObserveFault(Task registration)
  {
    _ = registration.ContinueWith
    (
      static completed =>
      {
        _ = completed.Exception;
      },
      CancellationToken.None,
      TaskContinuationOptions.OnlyOnFaulted,
      TaskScheduler.Default
    );
  }

  private async Task<RegistrationSnapshot> ReadRegistrationAsync(string packageId)
  {
    string escapedPackageId = Uri.EscapeDataString(packageId);
    string url = $"{RegistrationBaseUrl}/{escapedPackageId}/index.json";

    using HttpRequestMessage httpRequestMessage = new(HttpMethod.Get, url);
    using HttpResponseMessage httpResponseMessage = await SendAsync(httpRequestMessage, CancellationToken.None).ConfigureAwait(false);

    if (httpResponseMessage.StatusCode == System.Net.HttpStatusCode.NotFound)
    {
      return new RegistrationSnapshot(false, []);
    }

    httpResponseMessage.EnsureSuccessStatusCode();

    using JsonDocument jsonDocument = await ReadJsonDocumentAsync(httpResponseMessage.Content, CancellationToken.None).ConfigureAwait(false);

    if (!jsonDocument.RootElement.TryGetProperty("items", out JsonElement pagesElement) ||
        pagesElement.ValueKind != JsonValueKind.Array)
    {
      return new RegistrationSnapshot(true, []);
    }

    List<RegisteredPackageVersion> versions = [];
    foreach (JsonElement pageElement in pagesElement.EnumerateArray())
    {
      await AddPageVersionsAsync(pageElement, versions).ConfigureAwait(false);
    }

    return new RegistrationSnapshot(true, versions);
  }

  private async Task AddPageVersionsAsync
  (
    JsonElement pageElement,
    List<RegisteredPackageVersion> versions
  )
  {
    if (pageElement.TryGetProperty("items", out JsonElement itemsElement))
    {
      AddLeafVersions(itemsElement, versions);
      return;
    }

    await AddExternalPageVersionsAsync(pageElement, versions).ConfigureAwait(false);
  }

  private async Task AddExternalPageVersionsAsync
  (
    JsonElement pageElement,
    List<RegisteredPackageVersion> versions
  )
  {
    if (!pageElement.TryGetProperty("@id", out JsonElement pageUrlElement))
    {
      return;
    }

    string? pageUrl = pageUrlElement.GetString();
    if (string.IsNullOrWhiteSpace(pageUrl))
    {
      return;
    }

    using HttpRequestMessage httpRequestMessage = new(HttpMethod.Get, pageUrl);
    using HttpResponseMessage httpResponseMessage = await SendAsync(httpRequestMessage, CancellationToken.None).ConfigureAwait(false);

    if (httpResponseMessage.StatusCode == System.Net.HttpStatusCode.NotFound)
    {
      return;
    }

    httpResponseMessage.EnsureSuccessStatusCode();

    using JsonDocument pageDocumentJsonDocument = await ReadJsonDocumentAsync(httpResponseMessage.Content, CancellationToken.None).ConfigureAwait(false);

    if (!pageDocumentJsonDocument.RootElement.TryGetProperty("items", out JsonElement itemsElement))
    {
      return;
    }

    AddLeafVersions(itemsElement, versions);
  }

  private static void AddLeafVersions
  (
    JsonElement itemsElement,
    List<RegisteredPackageVersion> versions
  )
  {
    if (itemsElement.ValueKind != JsonValueKind.Array)
    {
      return;
    }

    foreach (JsonElement itemElement in itemsElement.EnumerateArray())
    {
      if (!itemElement.TryGetProperty("catalogEntry", out JsonElement catalogEntryElement) ||
          !catalogEntryElement.TryGetProperty("version", out JsonElement versionElement))
      {
        continue;
      }

      bool listed = !catalogEntryElement.TryGetProperty("listed", out JsonElement listedElement)
        || listedElement.ValueKind != JsonValueKind.False;

      string? version = versionElement.GetString();
      if (version != null && NuGetVersion.TryParse(version, out NuGetVersion? parsedVersionNuGetVersion))
      {
        versions.Add(new RegisteredPackageVersion(parsedVersionNuGetVersion, listed));
      }
    }
  }

  private static async Task<JsonDocument> ReadJsonDocumentAsync(HttpContent httpContent, CancellationToken cancellationToken)
  {
    byte[] bytes = await httpContent.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
    if (bytes.Length >= 2 && bytes[0] == 0x1F && bytes[1] == 0x8B)
    {
      using MemoryStream compressedStreamMemoryStream = new(bytes);
      using System.IO.Compression.GZipStream gzipStream = new
      (
        compressedStreamMemoryStream,
        System.IO.Compression.CompressionMode.Decompress
      );
      using MemoryStream decompressedStreamMemoryStream = new();
      await gzipStream.CopyToAsync(decompressedStreamMemoryStream, cancellationToken).ConfigureAwait(false);
      return JsonDocument.Parse(decompressedStreamMemoryStream.ToArray());
    }

    return JsonDocument.Parse(bytes);
  }
}
