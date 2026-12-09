#region Purpose
// Defines how CommandMock treats command executions that have no matching setup.
#endregion

namespace TimeWarp.Amuru.Testing;

public enum MockBehavior
{
  Strict,

  Loose,
}
