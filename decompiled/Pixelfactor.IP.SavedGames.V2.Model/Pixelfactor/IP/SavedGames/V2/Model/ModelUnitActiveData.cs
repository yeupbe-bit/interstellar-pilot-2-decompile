// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9919
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public class ModelUnitActiveData
    {
        // ---- Fields ----
        private Vec3 <Velocity>k__BackingField; // 0x10
        private float <CurrentTurn>k__BackingField; // 0x1C

        // ---- Methods ----

        // RVA: 0x1E5C6BC Offset: 0x1E5C6BC
        public Vec3 get_Velocity()
        {
            return this;
        }

        // RVA: 0x1E5C6C8 Offset: 0x1E5C6C8
        public void set_Velocity(Vec3 value)
        {
            this.<Velocity>k__BackingField = f0;
            MEM64(this + 0x18) = f1;
            MEM32(this + 0x18) = f2;
            return;
        }

        // RVA: 0x1E5C6D4 Offset: 0x1E5C6D4
        public float get_CurrentTurn()
        {
            return this;
        }

        // RVA: 0x1E5C6DC Offset: 0x1E5C6DC
        public void set_CurrentTurn(float value)
        {
            this.<CurrentTurn>k__BackingField = f0;
            return;
        }

        // RVA: 0x1E5C6E4 Offset: 0x1E5C6E4
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
