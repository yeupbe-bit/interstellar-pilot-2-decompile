// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud.QuickTractor
// TypeDefIndex: 716
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud.QuickTractor
{
    public class QuickTractorButton : MonoBehaviour
    {
        // ---- Fields ----
        public Button Button; // 0x18
        public Image CargoIconImage; // 0x20
        private Cargo cargoComponent; // 0x28

        // ---- Methods ----

        // RVA: 0x1E78D08 Offset: 0x1E78D08
        public Cargo get_CargoComponent()
        {
            return this.cargoComponent;
        }

        // RVA: 0x1E78D10 Offset: 0x1E78D10
        public void set_CargoComponent(Cargo value)
        {
            if ((*(0x3B0A4D3) & 1) != 0) {
                x20 = this;
                x21 = value;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E78D58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4D3) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E78D58:
            this.cargoComponent = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = (this + 0x28);
                x21 = MEM64((this + 0x28));
                goto L_1E78D80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = (this + 0x28);
            x21 = MEM64((this + 0x28));
            L_1E78D80:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1E78E2C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.CargoIconImage;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E78DB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.CargoIconImage;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E78DB0:
            if (*(0x3B067FB) != 0) goto L_1E78DD0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E78DD0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E78DE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E78DE4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E78E3C;
            if (MEM64(x19) == 0) goto L_1E78E3C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1E78E3C;
            }
            t2 = Pixelfactor.IP.Engine.EngineResources.GetCargoSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(MEM64(x19) + 0x18));
            if (x20 == 0) {
                x0 = t2;
                goto L_1E78E3C;
            }
            UnityEngine.UI.Image.set_sprite(x20, t2); // tail call
            return;
            L_1E78E2C:
            return;
            L_1E78E3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E78E40 Offset: 0x1E78E40
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
