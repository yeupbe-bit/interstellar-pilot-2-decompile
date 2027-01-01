// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1321
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class MissionManagerWeighting : IWeighted
    {
        // ---- Fields ----
        public MissionManagerMissionType MissionType; // 0x10
        private float weight; // 0x14

        // ---- Methods ----

        // RVA: 0x1FAC648 Offset: 0x1FAC648
        public float get_Weight()
        {
            return this;
        }

        // RVA: 0x1FAC650 Offset: 0x1FAC650
        public void set_Weight(float value)
        {
            this.weight = f0;
            return;
        }

        // RVA: 0x1FAC658 Offset: 0x1FAC658
        public void .ctor()
        {
            this.MissionType = 0x3f80;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
