// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Settings
// TypeDefIndex: 1665
// ============================================================================
namespace Pixelfactor.IP.Engine.Settings
{
    public class NpcFleetFormationStylePreference : IWeighted
    {
        // ---- Fields ----
        private float weight; // 0x10
        public FleetFormationStyle FleetFormationStyle; // 0x18

        // ---- Methods ----

        // RVA: 0x20261B4 Offset: 0x20261B4
        public float get_Weight()
        {
            return this;
        }

        // RVA: 0x20261BC Offset: 0x20261BC
        public void set_Weight(float value)
        {
            this.weight = f0;
            return;
        }

        // RVA: 0x20261C4 Offset: 0x20261C4
        public void .ctor()
        {
            this.weight = 0x3f800000;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
