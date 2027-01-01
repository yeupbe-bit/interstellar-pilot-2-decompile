// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.UnitComponents
// TypeDefIndex: 2146
// ============================================================================
namespace Pixelfactor.IP.Engine.UnitComponents
{
    public class PassengerModuleComponent : ComponentBase
    {
        // ---- Fields ----
        public PassengerModuleClass PassengerModuleClass; // 0x50

        // ---- Methods ----

        // RVA: 0x21248DC Offset: 0x21248DC
        public override ComponentClass get_ComponentClass()
        {
            return this.PassengerModuleClass;
        }

        // RVA: 0x21248E4 Offset: 0x21248E4
        protected override void onAttachedToUnit(UnitComponentHolder unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_2124904;
            }
            MEM64(unit + 0x138) = this;
            IL2CPP_WRITE_BARRIER((unit + 0x138), this); // tail call
            return;
            L_2124904:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2124908 Offset: 0x2124908
        protected override void onDetachedFromUnit(UnitComponentHolder unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_2124924;
            }
            MEM64(unit + 0x138) = 0;
            IL2CPP_WRITE_BARRIER((unit + 0x138), 0); // tail call
            return;
            L_2124924:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2124928 Offset: 0x2124928
        public void .ctor()
        {
            MEM8(this + 0x20) = 1;
            MEM32(this + 0x30) = 0x3f800000;
            MEM32(this + 0x38) = 0x3f800000;
            MEM8(this + 0x48) = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
