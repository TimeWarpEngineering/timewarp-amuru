#region Purpose
// Anonymous pipe ends for one JSON-RPC child.
#endregion

#region Design
// Each pipe has a child end passed to ProcessStartInfo and a parent end kept by this process.
// Taking a parent end clears it so disposing the set does not dispose a handle a stream owns.
// The child ends are disposed after Process.Start, which has already duplicated them.
#endregion

namespace TimeWarp.Amuru.JsonRpc;

internal sealed partial class JsonRpcChildProcess
{
  private static PipeEnds OpenPipes()
  {
    SafeFileHandle.CreateAnonymousPipe
    (
      out SafeFileHandle childInputSafeFileHandle,
      out SafeFileHandle parentInputSafeFileHandle,
      asyncRead: false,
      asyncWrite: true
    );
    SafeFileHandle.CreateAnonymousPipe
    (
      out SafeFileHandle parentOutputSafeFileHandle,
      out SafeFileHandle childOutputSafeFileHandle,
      asyncRead: true,
      asyncWrite: false
    );
    SafeFileHandle.CreateAnonymousPipe
    (
      out SafeFileHandle parentErrorSafeFileHandle,
      out SafeFileHandle childErrorSafeFileHandle,
      asyncRead: true,
      asyncWrite: false
    );
    return new PipeEnds(childInputSafeFileHandle, parentInputSafeFileHandle, childOutputSafeFileHandle, parentOutputSafeFileHandle, childErrorSafeFileHandle, parentErrorSafeFileHandle);
  }

  private sealed class PipeEnds : IDisposable
  {
    private SafeFileHandle? ChildInputHandleSafeFileHandle;
    private SafeFileHandle? ParentInputHandleSafeFileHandle;
    private SafeFileHandle? ChildOutputHandleSafeFileHandle;
    private SafeFileHandle? ParentOutputHandleSafeFileHandle;
    private SafeFileHandle? ChildErrorHandleSafeFileHandle;
    private SafeFileHandle? ParentErrorHandleSafeFileHandle;

    public PipeEnds
    (
      SafeFileHandle childInputSafeFileHandle,
      SafeFileHandle parentInputSafeFileHandle,
      SafeFileHandle childOutputSafeFileHandle,
      SafeFileHandle parentOutputSafeFileHandle,
      SafeFileHandle childErrorSafeFileHandle,
      SafeFileHandle parentErrorSafeFileHandle
    )
    {
      ChildInputHandleSafeFileHandle = childInputSafeFileHandle;
      ParentInputHandleSafeFileHandle = parentInputSafeFileHandle;
      ChildOutputHandleSafeFileHandle = childOutputSafeFileHandle;
      ParentOutputHandleSafeFileHandle = parentOutputSafeFileHandle;
      ChildErrorHandleSafeFileHandle = childErrorSafeFileHandle;
      ParentErrorHandleSafeFileHandle = parentErrorSafeFileHandle;
    }

    public SafeFileHandle ChildInputSafeFileHandle => ChildInputHandleSafeFileHandle ?? throw new ObjectDisposedException(nameof(PipeEnds));

    public SafeFileHandle ParentInputSafeFileHandle => Take(ref ParentInputHandleSafeFileHandle);

    public SafeFileHandle ChildOutputSafeFileHandle => ChildOutputHandleSafeFileHandle ?? throw new ObjectDisposedException(nameof(PipeEnds));

    public SafeFileHandle ParentOutputSafeFileHandle => Take(ref ParentOutputHandleSafeFileHandle);

    public SafeFileHandle ChildErrorSafeFileHandle => ChildErrorHandleSafeFileHandle ?? throw new ObjectDisposedException(nameof(PipeEnds));

    public SafeFileHandle ParentErrorSafeFileHandle => Take(ref ParentErrorHandleSafeFileHandle);

    public void DisposeChildEnds()
    {
      DisposeHandle(ref ChildInputHandleSafeFileHandle);
      DisposeHandle(ref ChildOutputHandleSafeFileHandle);
      DisposeHandle(ref ChildErrorHandleSafeFileHandle);
    }

    public void DisposeAll()
    {
      DisposeChildEnds();
      DisposeHandle(ref ParentInputHandleSafeFileHandle);
      DisposeHandle(ref ParentOutputHandleSafeFileHandle);
      DisposeHandle(ref ParentErrorHandleSafeFileHandle);
    }

    public void Dispose() => DisposeAll();

    private static SafeFileHandle Take(ref SafeFileHandle? safeFileHandle)
    {
      SafeFileHandle takenSafeFileHandle = safeFileHandle ?? throw new ObjectDisposedException(nameof(PipeEnds));
      safeFileHandle = null;
      return takenSafeFileHandle;
    }

    private static void DisposeHandle(ref SafeFileHandle? safeFileHandle)
    {
      safeFileHandle?.Dispose();
      safeFileHandle = null;
    }
  }
}
