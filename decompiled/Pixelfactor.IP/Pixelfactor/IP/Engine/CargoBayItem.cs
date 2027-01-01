// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1167
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class CargoBayItem
    {
        // ---- Fields ----
        public CargoClass CargoClass; // 0x10
        public int Quantity; // 0x18

        // ---- Methods ----

        // RVA: 0x1F38164 Offset: 0x1F38164
        public float get_Load()
        {
            if (this.CargoClass == 0) {
                x0 = this;
                goto L_1F38188;
            }
            return this;
            L_1F38188:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1F3818C Offset: 0x1F3818C
        public CargoBayItem Clone()
        {
            if ((*(0x3B0AC9F) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.CargoBayItem));
                goto L_1F381C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            *(0x3B0AC9F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            L_1F381C0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F38200;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = this.CargoClass;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), this.CargoClass);
            MEM32(x0 + 0x18) = this.Quantity;
            return x0;
            L_1F38200:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F38204 Offset: 0x1F38204
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
