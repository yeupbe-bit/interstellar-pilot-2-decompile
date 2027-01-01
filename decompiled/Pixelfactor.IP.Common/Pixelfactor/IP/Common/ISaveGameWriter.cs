// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.Common.dll
// Namespace: Pixelfactor.IP.Common
// TypeDefIndex: 11482
// ============================================================================
namespace Pixelfactor.IP.Common
{
    public interface ISaveGameWriter
    {
        // ---- Methods ----

        public abstract void Write(BinaryWriter writer, ISavedGame savedGame, Action<string> logger);
    }
}
