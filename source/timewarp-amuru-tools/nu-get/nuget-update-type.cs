#region Purpose
// Classifies the change from a current package version to a candidate version.
#endregion

namespace TimeWarp.Amuru;

public enum NuGetUpdateType
{
  None,
  Stable,
  Major,
  Minor,
  Patch
}
