// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoFactory
// TypeDefIndex: 840
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoFactory
{
    public class CargoFactoryProfileItemCreditsUI : MonoBehaviour
    {
        // ---- Fields ----
        public Text Text; // 0x18
        private CargoFactoryProfileItem cargoFactoryProfileItem; // 0x20

        // ---- Methods ----

        // RVA: 0x1EA122C Offset: 0x1EA122C
        public void Refresh()
        {
            if ((*(0x3B0A6BF) & 1) != 0) {
                x20 = this;
                goto L_1EA1258;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0A6BF) = 1;
            L_1EA1258:
            if (this.cargoFactoryProfileItem == 0) goto L_1EA12C0;
            t1 = Pixelfactor.IP.UI.Screens.CargoFactory.CargoFactoryProfileItemCreditsUI.CalculateRevenueCredits(this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = this.Text;
                x20 = t1;
                goto L_1EA128C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = this.Text;
            x20 = t1;
            L_1EA128C:
            t2 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCredits(x20, 0);
            if (x19 == 0) {
                x0 = t2;
                goto L_1EA12CC;
            }
            goto MEM64(MEM64(x19) + 0x5E8); // indirect jump / switch
            L_1EA12C0:
            return;
            L_1EA12CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA12D0 Offset: 0x1EA12D0
        private int CalculateRevenueCredits()
        {
            if ((*(0x3B0A6C0) & 1) != 0) {
                x0 = this;
                x19 = 0x3b0a000;
                x20 = this;
                goto L_1EA133C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoFactoryProfileItemInput>.GetEnumerator()));
            *(0x3B0A6C0) = 1;
            x19 = 0x3b0a000;
            L_1EA133C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.cargoFactoryProfileItem == 0) goto L_1EA1454;
            if (MEM64(this.cargoFactoryProfileItem + 0x18) == 0) {
                x0 = MEM64(this.cargoFactoryProfileItem + 0x18);
                goto L_1EA1454;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.cargoFactoryProfileItem + 0x18));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = 0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoFactoryProfileItemInput>.MoveNext()));
            x25 = 0x3b06000;
            x26 = 1;
            L_1EA139C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1EA141C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1EA13C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1EA13C0:
            if (MEM8(x25 + 0x7FB) != 0) goto L_1EA13D4;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x25 + 0x7FB) = x26;
            L_1EA13D4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1EA13E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1EA13E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1EA1448;
            if (this.cargoFactoryProfileItem == 0) goto L_1EA144C;
            if (x22 == 0) goto L_1EA1450;
            t3 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryProfileItemInput.CalculateConsumerRevenue(x22, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440), 0);
            x0 = t3;
            x19 = (t3 + x19);
            goto L_1EA139C;
            L_1EA141C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1EA1428:
            return x19;
            L_1EA1448:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EA144C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EA1450:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EA1454:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1EA1470;
            L_1EA1470:
            if (x1 != 1) {
                x20 = x0;
                goto L_1EA14A4;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_1EA1428;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_1EA14A4:
            x21 = 0;
            goto L_1EA14B0;
            L_1EA14B0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1EA14C8;
            _Unwind_Resume(x20);
            L_1EA14C8:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EA14D4 Offset: 0x1EA14D4
        public CargoFactoryProfileItem get_CargoFactoryProfileItem()
        {
            return this.cargoFactoryProfileItem;
        }

        // RVA: 0x1EA14DC Offset: 0x1EA14DC
        public void set_CargoFactoryProfileItem(CargoFactoryProfileItem value)
        {
            this.cargoFactoryProfileItem = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1EA14E4 Offset: 0x1EA14E4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
