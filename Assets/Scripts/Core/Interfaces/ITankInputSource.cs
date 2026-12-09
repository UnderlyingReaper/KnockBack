using Kickback.Core.Data;

namespace Kickback.Core.Interfaces
{
    /// <summary>
    /// Decouples tank simulation from physical input devices, AI, or network RPCs.
    /// </summary>
    public interface ITankInputSource
    {
        TankInputData ConsumeInput();
    }
}
