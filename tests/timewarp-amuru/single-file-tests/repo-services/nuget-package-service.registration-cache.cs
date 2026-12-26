#!/usr/bin/env -S dotnet --

#region Purpose
// Proves NuGetPackageService shares one registration walk per package id.
#endregion

#if !JARIBU_MULTI
return await RunAllTests();
#endif

namespace NuGetPackageService_
{
  [TestTag("Repo")]
  public class RegistrationCache_Given_
  {
    [ModuleInitializer]
    internal static void Register() => RegisterTests<RegistrationCache_Given_>();

    public static async Task RepeatSearchAndLatest_Should_DownloadTheWalkOnce()
    {
      using RecordingHandler recordingHandler = new(static (httpRequestMessage, _) =>
      {
        string uri = httpRequestMessage.RequestUri!.AbsoluteUri;
        if (uri.EndsWith("/index.json", StringComparison.Ordinal))
        {
          return Task.FromResult(Json("""
            {
              "items": [
                { "@id": "https://registration.test/contoso.widget/page.json" }
              ]
            }
            """));
        }

        return Task.FromResult(Json("""
          {
            "items": [
              { "catalogEntry": { "version": "1.0.0", "listed": true } },
              { "catalogEntry": { "version": "1.2.0" } },
              { "catalogEntry": { "version": "2.0.0", "listed": false } },
              { "catalogEntry": { "version": "1.5.0", "listed": true } },
              { "catalogEntry": { "version": "3.0.0-beta", "listed": true } },
              { "catalogEntry": { "version": "4.0.0-beta", "listed": false } }
            ]
          }
          """));
      });

      var nuGetPackageService = NuGetPackageService.WithHandler(recordingHandler);

      NuGetSearchResult? nuGetSearchResult = await nuGetPackageService.SearchAsync("Contoso.Widget");
      PackageVersionInfo? latestPackageVersionInfo = await nuGetPackageService.GetLatestVersionsAsync("contoso.widget");
      NuGetSearchResult? againNuGetSearchResult = await nuGetPackageService.SearchAsync("CONTOSO.WIDGET");

      nuGetSearchResult.ShouldNotBeNull();
      againNuGetSearchResult.ShouldNotBeNull();
      nuGetSearchResult.Versions.Count.ShouldBe(6);
      againNuGetSearchResult.Versions.Select(static nuGetPackageVersion => nuGetPackageVersion.Version).ShouldBe(nuGetSearchResult.Versions.Select(static nuGetPackageVersion => nuGetPackageVersion.Version));
      Version(nuGetSearchResult, "2.0.0").Listed.ShouldBeFalse();
      Version(nuGetSearchResult, "4.0.0-beta").Listed.ShouldBeFalse();
      Version(nuGetSearchResult, "1.5.0").Listed.ShouldBeTrue();
      Version(nuGetSearchResult, "1.2.0").Listed.ShouldBeTrue();
      Version(nuGetSearchResult, "3.0.0-beta").Listed.ShouldBeTrue();
      latestPackageVersionInfo.ShouldNotBeNull();
      latestPackageVersionInfo.StableVersion.ShouldBe("1.5.0");
      latestPackageVersionInfo.PrereleaseVersion.ShouldBe("3.0.0-beta");
      recordingHandler.RequestCount.ShouldBe(2);
      recordingHandler.RequestUris.ShouldContain("https://api.nuget.org/v3/registration5-gz-semver2/contoso.widget/index.json");
      recordingHandler.RequestUris.ShouldContain("https://registration.test/contoso.widget/page.json");
    }

    public static async Task UnlistedOnly_Should_ReturnNullLatestAndKeepSearchVersions()
    {
      using RecordingHandler recordingHandler = new(static (_, _) => Task.FromResult(Json("""
        {
          "items": [
            {
              "items": [
                { "catalogEntry": { "version": "2.0.0", "listed": false } },
                { "catalogEntry": { "version": "2.1.0-beta", "listed": false } }
              ]
            }
          ]
        }
        """)));
      var nuGetPackageService = NuGetPackageService.WithHandler(recordingHandler);

      PackageVersionInfo? latestPackageVersionInfo = await nuGetPackageService.GetLatestVersionsAsync("Contoso.Widget");
      NuGetSearchResult? nuGetSearchResult = await nuGetPackageService.SearchAsync("Contoso.Widget");

      latestPackageVersionInfo.ShouldBeNull();
      nuGetSearchResult.ShouldNotBeNull();
      nuGetSearchResult.Versions.Count.ShouldBe(2);
      nuGetSearchResult.Versions.All(static nuGetPackageVersion => !nuGetPackageVersion.Listed).ShouldBeTrue();
      recordingHandler.RequestCount.ShouldBe(1);
    }

    public static async Task SeparateInstances_Should_EachReadTheSamePackage()
    {
      typeof(NuGetPackageService).GetConstructors().Length.ShouldBe(1);
      using RecordingHandler recordingHandler = new(static (_, _) => Task.FromResult(Json("""
        { "items": [ { "items": [ { "catalogEntry": { "version": "1.0.0" } } ] } ] }
        """)));
      var firstNuGetPackageService = NuGetPackageService.WithHandler(recordingHandler);
      var secondNuGetPackageService = NuGetPackageService.WithHandler(recordingHandler);

      await firstNuGetPackageService.SearchAsync("Contoso.Widget");
      await secondNuGetPackageService.SearchAsync("Contoso.Widget");
      recordingHandler.RequestCount.ShouldBe(2);
    }

    public static async Task MissingSecondPage_Should_FailAndRetryTheWholeRegistration()
    {
      int pageReads = 0;
      using RecordingHandler recordingHandler = new((httpRequestMessage, _) =>
      {
        if (httpRequestMessage.RequestUri!.AbsolutePath.EndsWith("/index.json", StringComparison.Ordinal))
        {
          return Task.FromResult(Json("""
            { "items": [
              { "items": [ { "catalogEntry": { "version": "1.0.0" } } ] },
              { "@id": "https://registration.test/page2.json" }
            ] }
            """));
        }

        return Task.FromResult(++pageReads == 1
          ? new HttpResponseMessage(System.Net.HttpStatusCode.NotFound)
          : Json("""{ "items": [ { "catalogEntry": { "version": "2.0.0" } } ] }"""));
      });
      var nuGetPackageService = NuGetPackageService.WithHandler(recordingHandler);

      HttpRequestException httpRequestException = await Should.ThrowAsync<HttpRequestException>(
        () => nuGetPackageService.SearchAsync("Contoso.Widget"));
      httpRequestException.StatusCode.ShouldBe(System.Net.HttpStatusCode.NotFound);
      PackageVersionInfo? latestPackageVersionInfo = await nuGetPackageService.GetLatestVersionsAsync("Contoso.Widget");
      latestPackageVersionInfo.ShouldNotBeNull();
      latestPackageVersionInfo.StableVersion.ShouldBe("2.0.0");
      NuGetSearchResult? nuGetSearchResult = await nuGetPackageService.SearchAsync("Contoso.Widget");
      nuGetSearchResult.ShouldNotBeNull();
      nuGetSearchResult.Versions.Count.ShouldBe(2);
      recordingHandler.RequestCount.ShouldBe(4);
    }

    public static async Task MalformedRegistration_Should_ThrowAndAllowRetry()
    {
      string[] invalidIndexes =
      [
        "{}",
        """{ "items": null }""",
        """{ "items": [ {} ] }""",
        """{ "items": [ { "@id": " " } ] }""",
        """{ "items": [ { "items": {} } ] }""",
        """{ "items": [ { "items": [ {} ] } ] }""",
        """{ "items": [ { "@id": "https://registration.test/missing-items.json" } ] }"""
      ];
      foreach (string index in invalidIndexes)
      {
        int reads = 0;
        using RecordingHandler recordingHandler = new((httpRequestMessage, _) =>
        {
          if (!httpRequestMessage.RequestUri!.AbsolutePath.EndsWith("/index.json", StringComparison.Ordinal))
          {
            return Task.FromResult(Json("{}"));
          }

          return Task.FromResult(Json(++reads == 1 ? index :
            """{ "items": [ { "items": [ { "catalogEntry": { "version": "1.0.0" } } ] } ] }"""));
        });
        var nuGetPackageService = NuGetPackageService.WithHandler(recordingHandler);

        await Should.ThrowAsync<InvalidDataException>(() => nuGetPackageService.SearchAsync("Contoso.Widget"));
        NuGetSearchResult? nuGetSearchResult = await nuGetPackageService.SearchAsync("Contoso.Widget");
        nuGetSearchResult.ShouldNotBeNull();
        reads.ShouldBe(2);
      }
    }

    public static async Task NotFound_Should_ReturnNullAndLetTheNextCallRetry()
    {
      using RecordingHandler recordingHandler = new(static (_, _) =>
        Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.NotFound)));
      var nuGetPackageService = NuGetPackageService.WithHandler(recordingHandler);

      NuGetSearchResult? nuGetSearchResult = await nuGetPackageService.SearchAsync("Missing.Pkg");
      PackageVersionInfo? latestPackageVersionInfo = await nuGetPackageService.GetLatestVersionsAsync("missing.pkg");

      nuGetSearchResult.ShouldBeNull();
      latestPackageVersionInfo.ShouldBeNull();
      recordingHandler.RequestCount.ShouldBe(2);
    }

    public static async Task FailedRead_Should_ThrowAndLetTheNextCallRetry()
    {
      int calls = 0;
      using RecordingHandler recordingHandler = new((_, _) =>
      {
        int call = Interlocked.Increment(ref calls);
        if (call == 1)
        {
          return Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError));
        }

        return Task.FromResult(Json("""
          {
            "items": [
              { "items": [ { "catalogEntry": { "version": "1.2.3", "listed": true } } ] }
            ]
          }
          """));
      });
      var nuGetPackageService = NuGetPackageService.WithHandler(recordingHandler);

      Exception? exception = null;
      try
      {
        await nuGetPackageService.SearchAsync("Contoso.Flaky");
      }
      catch (HttpRequestException httpRequestException)
      {
        exception = httpRequestException;
      }

      exception.ShouldBeOfType<HttpRequestException>();

      NuGetSearchResult? nuGetSearchResult = await nuGetPackageService.SearchAsync("Contoso.Flaky");
      nuGetSearchResult.ShouldNotBeNull();
      nuGetSearchResult.Versions.Count.ShouldBe(1);
      nuGetSearchResult.Versions[0].Version.ShouldBe("1.2.3");
      recordingHandler.RequestCount.ShouldBe(2);
    }

    public static async Task ConcurrentCallers_Should_ShareOneInFlightRead()
    {
      TaskCompletionSource<bool> releaseTaskCompletionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);
      using RecordingHandler recordingHandler = new(async (_, _) =>
      {
        await releaseTaskCompletionSource.Task;
        return Json("""
          {
            "items": [
              { "items": [ { "catalogEntry": { "version": "9.9.9", "listed": true } } ] }
            ]
          }
          """);
      });
      var nuGetPackageService = NuGetPackageService.WithHandler(recordingHandler);

      try
      {
        Task<NuGetSearchResult?> first = nuGetPackageService.SearchAsync("Contoso.Widget");
        Task<PackageVersionInfo?> second = nuGetPackageService.GetLatestVersionsAsync("Contoso.Widget");
        await WaitUntilAsync(() => recordingHandler.RequestCount >= 1);
        await Task.Delay(50);
        recordingHandler.RequestCount.ShouldBe(1);
        releaseTaskCompletionSource.TrySetResult(true);

        NuGetSearchResult? nuGetSearchResult = await first;
        PackageVersionInfo? latestPackageVersionInfo = await second;
        nuGetSearchResult.ShouldNotBeNull();
        latestPackageVersionInfo.ShouldNotBeNull();
        latestPackageVersionInfo.StableVersion.ShouldBe("9.9.9");
        nuGetSearchResult.Versions.Count.ShouldBe(1);
        recordingHandler.RequestCount.ShouldBe(1);
      }
      finally
      {
        releaseTaskCompletionSource.TrySetResult(true);
      }
    }

    public static async Task InFlightNotFound_Should_ShareOneRequestAndLetALaterCallRetry()
    {
      TaskCompletionSource<bool> releaseTaskCompletionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);
      int calls = 0;
      using RecordingHandler recordingHandler = new(async (_, _) =>
      {
        int call = Interlocked.Increment(ref calls);
        if (call == 1)
        {
          await releaseTaskCompletionSource.Task;
          return new HttpResponseMessage(System.Net.HttpStatusCode.NotFound);
        }

        return Json("""
          {
            "items": [
              { "items": [ { "catalogEntry": { "version": "1.0.0", "listed": true } } ] }
            ]
          }
          """);
      });
      var nuGetPackageService = NuGetPackageService.WithHandler(recordingHandler);

      try
      {
        Task<NuGetSearchResult?> first = nuGetPackageService.SearchAsync("Contoso.Missing");
        Task<PackageVersionInfo?> second = nuGetPackageService.GetLatestVersionsAsync("contoso.missing");
        await WaitUntilAsync(() => Volatile.Read(ref calls) >= 1);
        calls.ShouldBe(1);
        releaseTaskCompletionSource.TrySetResult(true);

        NuGetSearchResult? nuGetSearchResult = await first;
        PackageVersionInfo? latestPackageVersionInfo = await second;
        nuGetSearchResult.ShouldBeNull();
        latestPackageVersionInfo.ShouldBeNull();

        PackageVersionInfo? retriedPackageVersionInfo = await nuGetPackageService.GetLatestVersionsAsync("Contoso.Missing");
        retriedPackageVersionInfo.ShouldNotBeNull();
        retriedPackageVersionInfo.StableVersion.ShouldBe("1.0.0");
        calls.ShouldBe(2);
      }
      finally
      {
        releaseTaskCompletionSource.TrySetResult(true);
      }
    }

    public static async Task CallerCancel_Should_LeaveTheSharedReadForTheOtherCaller()
    {
      TaskCompletionSource<bool> releaseTaskCompletionSource = new(TaskCreationOptions.RunContinuationsAsynchronously);
      bool sharedTokenCanBeCanceled = true;
      using RecordingHandler recordingHandler = new(async (_, cancellationToken) =>
      {
        sharedTokenCanBeCanceled = cancellationToken.CanBeCanceled;
        await releaseTaskCompletionSource.Task;
        return Json("""
          {
            "items": [
              { "items": [ { "catalogEntry": { "version": "1.0.0" } } ] }
            ]
          }
          """);
      });
      var nuGetPackageService = NuGetPackageService.WithHandler(recordingHandler);
      using CancellationTokenSource cancellationTokenSource = new();

      try
      {
        Task<NuGetSearchResult?> cancelled = nuGetPackageService.SearchAsync("Contoso.Widget", cancellationTokenSource.Token);
        Task<PackageVersionInfo?> other = nuGetPackageService.GetLatestVersionsAsync("Contoso.Widget");
        await WaitUntilAsync(() => recordingHandler.RequestCount >= 1);
        await cancellationTokenSource.CancelAsync();

        Exception? exception = null;
        try
        {
          await cancelled;
        }
        catch (OperationCanceledException operationCanceledException)
        {
          exception = operationCanceledException;
        }

        exception.ShouldNotBeNull();
        exception.ShouldBeAssignableTo<OperationCanceledException>();
        releaseTaskCompletionSource.TrySetResult(true);

        PackageVersionInfo? latestPackageVersionInfo = await other;
        latestPackageVersionInfo.ShouldNotBeNull();
        latestPackageVersionInfo.StableVersion.ShouldBe("1.0.0");

        NuGetSearchResult? againNuGetSearchResult = await nuGetPackageService.SearchAsync("Contoso.Widget");
        againNuGetSearchResult.ShouldNotBeNull();
        recordingHandler.RequestCount.ShouldBe(1);
        sharedTokenCanBeCanceled.ShouldBeFalse();
      }
      finally
      {
        releaseTaskCompletionSource.TrySetResult(true);
      }
    }

    public static async Task EmptyPackageId_Should_ThrowWithoutARequest()
    {
      using RecordingHandler recordingHandler = new(static (_, _) => Task.FromResult(Json("{}")));
      var nuGetPackageService = NuGetPackageService.WithHandler(recordingHandler);

      Exception? exception = null;
      try
      {
        await nuGetPackageService.SearchAsync("");
      }
      catch (ArgumentException argumentException)
      {
        exception = argumentException;
      }

      exception.ShouldBeOfType<ArgumentException>();
      recordingHandler.RequestCount.ShouldBe(0);
    }

    public static Task NullHandler_Should_Throw()
    {
      Exception? exception = null;
      try
      {
        _ = NuGetPackageService.WithHandler(null!);
      }
      catch (ArgumentNullException argumentNullException)
      {
        exception = argumentNullException;
      }

      exception.ShouldBeOfType<ArgumentNullException>();
      return Task.CompletedTask;
    }

    private static NuGetPackageVersion Version(NuGetSearchResult nuGetSearchResult, string version) =>
      nuGetSearchResult.Versions.Single(nuGetPackageVersion => nuGetPackageVersion.Version == version);

    private static HttpResponseMessage Json(string json)
    {
      return new HttpResponseMessage(System.Net.HttpStatusCode.OK)
      {
        Content = new StringContent(json)
      };
    }

    private static async Task WaitUntilAsync(Func<bool> condition)
    {
      using CancellationTokenSource timeoutCancellationTokenSource = new(TimeSpan.FromSeconds(5));
      while (!condition())
      {
        await Task.Delay(10, timeoutCancellationTokenSource.Token);
      }
    }

    private sealed class RecordingHandler : HttpMessageHandler
    {
      private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> Responder;
      private readonly List<string> Uris = [];
      private int RequestCountField;

      public RecordingHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responder)
      {
        Responder = responder;
      }

      public int RequestCount => Volatile.Read(ref RequestCountField);

      public IReadOnlyList<string> RequestUris
      {
        get
        {
          lock (Uris)
          {
            return Uris.ToList();
          }
        }
      }

      protected override async Task<HttpResponseMessage> SendAsync
      (
        HttpRequestMessage request,
        CancellationToken cancellationToken
      )
      {
        lock (Uris)
        {
          Uris.Add(request.RequestUri!.AbsoluteUri);
        }

        Interlocked.Increment(ref RequestCountField);
        return await Responder(request, cancellationToken);
      }
    }
  }
}
