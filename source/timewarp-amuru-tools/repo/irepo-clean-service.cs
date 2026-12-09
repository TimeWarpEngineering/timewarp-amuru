#region Purpose
// Interface for repository cleaning operations
#endregion

namespace TimeWarp.Amuru;

public sealed record CleanResult
(
  int ObjDirectoriesDeleted,
  int BinDirectoriesDeleted,
  int RootBinFilesCleaned
);

public interface IRepoCleanService
{
  Task<CleanResult> CleanAsync(CancellationToken cancellationToken = default);

  Task<int> CleanLocalFeedAsync(CancellationToken cancellationToken = default);
}
