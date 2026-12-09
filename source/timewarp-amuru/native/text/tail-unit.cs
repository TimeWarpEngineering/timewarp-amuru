#region Purpose
// Unit and header mode for the native Tail command.
#endregion

namespace TimeWarp.Amuru.Native.Text;

public enum TailUnit
{
  Lines = 0,

  Bytes = 1
}

public enum TailHeaders
{
  Auto = 0,

  Never = 1,

  Always = 2
}
