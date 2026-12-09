#region Purpose
// Unified bash-style aliases over Native.FileSystem Commands and Direct APIs.
#endregion

#region Design
// Thin renames so scripts can `global using static` bash names.
// Rm keeps separate recursive/force bools for 1.0 compatibility; a flags enum is deferred.
// New verbs (Cp/Mv/Mkdir/Touch/Test/Find/Stat) wrap the 1.1 FileSystem operations.
// Grep and Sed wrap Text.SelectString and Text.ReplaceInFiles. Tail wraps Text.Tail.
// Awk stays out: no caller.
// - CatDirect: Note: These have different return types, so they can coexist with Commands versions
#endregion

namespace TimeWarp.Amuru.Native.Aliases;

public static class Bash
{
  public static CommandOutput Cat(string path) =>
    FileSystem.Commands.GetContent(path);

  public static CommandOutput Ls(string path = ".") =>
    FileSystem.Commands.GetChildItem(path);

  public static CommandOutput Pwd() =>
    FileSystem.Commands.GetLocation();

  public static CommandOutput Cd(string path) =>
    FileSystem.Commands.SetLocation(path);

  public static CommandOutput Rm(string path, bool recursive = false, bool force = false) =>
    FileSystem.Commands.RemoveItem(path, recursive, force);

  public static CommandOutput Cp(
    string source,
    string destination,
    bool recursive = false,
    bool overwrite = false,
    bool preserveAttributes = true) =>
    FileSystem.Commands.CopyItem(source, destination, recursive, overwrite, preserveAttributes);

  public static CommandOutput Mv(string source, string destination, bool overwrite = false) =>
    FileSystem.Commands.MoveItem(source, destination, overwrite);

  public static CommandOutput Mkdir(string path) =>
    FileSystem.Commands.Mkdir(path);

  public static CommandOutput Touch(string path) =>
    FileSystem.Commands.Touch(path);

  public static CommandOutput Test(string path) =>
    FileSystem.Commands.TestPath(path);

  public static CommandOutput Test(string path, FileSystem.ItemType itemType) =>
    FileSystem.Commands.TestPath(path, itemType);

  public static CommandOutput Find(string path, [TypeStemIdentifier("Shipped public API name")] FileSystem.FindCriteria? criteria = null) =>
    FileSystem.Commands.FindItem(path, criteria);

  public static CommandOutput Stat(string path) =>
    FileSystem.Commands.GetItemProperty(path);

  public static IAsyncEnumerable<string> CatDirect(string path) =>
    FileSystem.Direct.GetContent(path);

  public static IAsyncEnumerable<FileSystemInfo> LsDirect(string path = ".") =>
    FileSystem.Direct.GetChildItem(path);

  public static string PwdDirect() =>
    FileSystem.Direct.GetLocation();

  public static void CdDirect(string path) =>
    FileSystem.Direct.SetLocation(path);

  public static void RmDirect(string path, bool recursive = false, bool force = false) =>
    FileSystem.Direct.RemoveItem(path, recursive, force);

  public static void CpDirect(
    string source,
    string destination,
    bool recursive = false,
    bool overwrite = false,
    bool preserveAttributes = true) =>
    FileSystem.Direct.CopyItem(source, destination, recursive, overwrite, preserveAttributes);

  public static void MvDirect(string source, string destination, bool overwrite = false) =>
    FileSystem.Direct.MoveItem(source, destination, overwrite);

  public static FileSystemInfo MkdirDirect(string path) =>
    FileSystem.Direct.Mkdir(path);

  public static FileSystemInfo TouchDirect(string path) =>
    FileSystem.Direct.Touch(path);

  public static bool TestDirect(string path) =>
    FileSystem.Direct.TestPath(path);

  public static IAsyncEnumerable<FileSystemInfo> FindDirect(
    string path,
    [TypeStemIdentifier("Shipped public API name")] FileSystem.FindCriteria? criteria = null) =>
    FileSystem.Direct.FindItem(path, criteria);

  public static FileSystem.ItemProperty StatDirect(string path) =>
    FileSystem.Direct.GetItemProperty(path);

  public static CommandOutput Grep(string pattern, string path, [TypeStemIdentifier("Shipped public API name")] Text.SelectStringOptions? options = null) =>
    Text.Commands.SelectString(pattern, path, options);

  public static CommandOutput Sed(
    string pattern,
    string replacement,
    string path,
    [TypeStemIdentifier("Shipped public API name")] Text.ReplaceInFilesOptions? options = null) =>
    Text.Commands.ReplaceInFiles(pattern, replacement, path, options);

  public static IAsyncEnumerable<Text.TextMatch> GrepDirect(
    string pattern,
    string path,
    [TypeStemIdentifier("Shipped public API name")] Text.SelectStringOptions? options = null,
    CancellationToken cancellationToken = default) =>
    Text.Direct.SelectString(pattern, path, options, cancellationToken);

  public static IAsyncEnumerable<Text.ReplaceResult> SedDirect(
    string pattern,
    string replacement,
    string path,
    [TypeStemIdentifier("Shipped public API name")] Text.ReplaceInFilesOptions? options = null,
    CancellationToken cancellationToken = default) =>
    Text.Direct.ReplaceInFiles(pattern, replacement, path, options, cancellationToken);

  public static Text.TailOutput Tail(params string[] arguments) =>
    Text.Commands.Tail(arguments);

  public static Text.TailOutput Tail([TypeStemIdentifier("Shipped public API name")] Text.TailOptions options, params string[] paths) =>
    Text.Commands.Tail(options, paths);

  public static Text.TailRunResult TailDirect(
    [TypeStemIdentifier("Shipped public API name")] Text.TailOptions options,
    IReadOnlyList<string> paths,
    [TypeStemIdentifier("Shipped public API name")] Stream standardInput,
    [TypeStemIdentifier("Shipped public API name")] Stream standardOutput,
    [TypeStemIdentifier("Shipped public API name")] Stream standardError,
    CancellationToken cancellationToken = default) =>
    Text.Direct.Tail(options, paths, standardInput, standardOutput, standardError, cancellationToken);
}