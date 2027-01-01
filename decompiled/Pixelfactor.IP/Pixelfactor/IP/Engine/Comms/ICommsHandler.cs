// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms
// TypeDefIndex: 2219
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms
{
    public interface ICommsHandler
    {
        // ---- Methods ----

        public abstract ICommsStage GetStage();

        public abstract void Hide();

        public abstract void Show();

        public abstract Faction get_OwnerFaction();

        public abstract Person get_OwnerPilot();

        public abstract bool get_IsEnabled();

        public abstract void set_IsEnabled(bool value);
    }
}
