// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 57
// ============================================================================
namespace Pixelfactor.IP
{
    public class TurretGroup
    {
        // ---- Fields ----
        public List<ActiveTurret> Turrets; // 0x10

        // ---- Methods ----

        // RVA: 0x1D6F4FC Offset: 0x1D6F4FC
        public void .ctor()
        {
            if ((*(0x3B09CFE) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ActiveTurret>));
                goto L_1D6F53C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ActiveTurret>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ActiveTurret>));
            *(0x3B09CFE) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ActiveTurret>));
            L_1D6F53C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1D6F580;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Turrets = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1D6F580:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
