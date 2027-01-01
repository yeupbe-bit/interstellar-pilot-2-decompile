// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoFactory
// TypeDefIndex: 839
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoFactory
{
    public class CargoFactoryProfileItemComponentUI : MonoBehaviour
    {
        // ---- Fields ----
        public Text Text; // 0x18
        public Image CargoIcon; // 0x20
        private CargoFactoryProfileItemComponent cargoFactoryProfileItemComponent; // 0x28

        // ---- Methods ----

        // RVA: 0x1EA10DC Offset: 0x1EA10DC
        public void Refresh()
        {
            if ((*(0x3B0A6BE) & 1) != 0) {
                x19 = this;
                goto L_1EA1118;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0A6BE) = 1;
            L_1EA1118:
            if (this.cargoFactoryProfileItemComponent == 0) goto L_1EA1200;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = this.Text;
                x21 = MEM32(this.cargoFactoryProfileItemComponent + 0x18);
                goto L_1EA1140;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = this.Text;
            x21 = MEM32(this.cargoFactoryProfileItemComponent + 0x18);
            L_1EA1140:
            t1 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCargoAmount(x21);
            if (x20 == 0) {
                x0 = t1;
                goto L_1EA1210;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x5E8))(x20, t1, MEM64(MEM64(x20) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.CargoIcon;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1EA1184;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.CargoIcon;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EA1184:
            if (*(0x3B067FB) != 0) goto L_1EA11A4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EA11A4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EA11B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EA11B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EA1210;
            if (this.cargoFactoryProfileItemComponent == 0) goto L_1EA1210;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1EA1210;
            }
            t3 = Pixelfactor.IP.Engine.EngineResources.GetCargoSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(this.cargoFactoryProfileItemComponent + 0x10));
            if (x20 == 0) {
                x0 = t3;
                goto L_1EA1210;
            }
            UnityEngine.UI.Image.set_sprite(x20, t3); // tail call
            return;
            L_1EA1200:
            return;
            L_1EA1210:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA1214 Offset: 0x1EA1214
        public CargoFactoryProfileItemComponent get_CargoFactoryProfileItemComponent()
        {
            return this.cargoFactoryProfileItemComponent;
        }

        // RVA: 0x1EA121C Offset: 0x1EA121C
        public void set_CargoFactoryProfileItemComponent(CargoFactoryProfileItemComponent value)
        {
            this.cargoFactoryProfileItemComponent = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x1EA1224 Offset: 0x1EA1224
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
