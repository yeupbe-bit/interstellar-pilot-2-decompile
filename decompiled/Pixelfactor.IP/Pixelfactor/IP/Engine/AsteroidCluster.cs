// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1162
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class AsteroidCluster : MonoBehaviour
    {
        // ---- Fields ----
        private Unit unit; // 0x18
        public AsteroidType AsteroidType; // 0x20

        // ---- Methods ----

        // RVA: 0x1F36E84 Offset: 0x1F36E84
        public Unit get_Unit()
        {
            return this.unit;
        }

        // RVA: 0x1F36E8C Offset: 0x1F36E8C
        public void set_Unit(Unit value)
        {
            this.unit = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1F36E94 Offset: 0x1F36E94
        public void Init(Unit unit)
        {
            this.unit = unit;
            IL2CPP_WRITE_BARRIER((this + 0x18), unit); // tail call
            return;
        }

        // RVA: 0x1F36E9C Offset: 0x1F36E9C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
