// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1170
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class ComponentBaySpawnData
    {
        // ---- Fields ----
        public float InitialCondition; // 0x10
        public ComponentBay TargetBay; // 0x18

        // ---- Methods ----

        // RVA: 0x1F38214 Offset: 0x1F38214
        public void .ctor()
        {
            this.InitialCondition = 0x3f800000;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
