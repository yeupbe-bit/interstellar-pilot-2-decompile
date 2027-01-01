// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core
// TypeDefIndex: 2171
// ============================================================================
namespace Pixelfactor.IP.Engine.Core
{
    public interface ICreditsSource
    {
        // ---- Methods ----

        public abstract int get_Credits();

        public abstract void set_Credits(int value);

        public abstract bool IsAffordableConsideringReserve(int cost);
    }
}
