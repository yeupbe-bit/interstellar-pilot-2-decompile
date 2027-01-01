// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1962
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionBuildUnitType : IWeighted
    {
        // ---- Fields ----
        public UnitClass UnitClass; // 0x10
        private float weight; // 0x18

        // ---- Methods ----

        // RVA: 0x20EF188 Offset: 0x20EF188
        public float get_Weight()
        {
            return this;
        }

        // RVA: 0x20EF190 Offset: 0x20EF190
        public void set_Weight(float value)
        {
            this.weight = f0;
            return;
        }

        // RVA: 0x20EF198 Offset: 0x20EF198
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
