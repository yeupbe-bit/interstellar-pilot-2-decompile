// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoFactory
// TypeDefIndex: 838
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoFactory
{
    public class CargoFactoryItemStatusUI : MonoBehaviour
    {
        // ---- Fields ----
        public Text StatusText; // 0x18
        public Text TimeRemainingText; // 0x20

        // ---- Methods ----

        // RVA: 0x1EA0DCC Offset: 0x1EA0DCC
        public void Refresh(CargoFactoryItem item)
        {
            t1 = Pixelfactor.IP.UI.Screens.CargoFactory.CargoFactoryItemStatusUI.GetStatusText(this, item);
            if (this.StatusText == 0) {
                x0 = t1;
                goto L_1EA0E74;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.StatusText) + 0x5E8))(this.StatusText, t1, MEM64(MEM64(this.StatusText) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.TimeRemainingText == 0) {
                x0 = this.TimeRemainingText;
                goto L_1EA0E74;
            }
            t3 = UnityEngine.Component.get_gameObject(this.TimeRemainingText);
            if (item == 0) {
                x0 = t3;
                goto L_1EA0E74;
            }
            if (t3 == 0) {
                x0 = t3;
                goto L_1EA0E74;
            }
            UnityEngine.GameObject.SetActive(t3, (MEM32(item + 0x1C) == 1 ? 1 : 0));
            if (MEM32(item + 0x1C) != 1) goto L_1EA0E68;
            t4 = Pixelfactor.IP.UI.Screens.CargoFactory.CargoFactoryItemStatusUI.GetTimeRemainingText(x0, item);
            if (this.TimeRemainingText == 0) {
                x0 = t4;
                goto L_1EA0E74;
            }
            goto MEM64(MEM64(this.TimeRemainingText) + 0x5E8); // indirect jump / switch
            L_1EA0E68:
            return;
            L_1EA0E74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA0F2C Offset: 0x1EA0F2C
        public string GetStatusText(CargoFactoryItem item)
        {
            if ((*(0x3B0A6BC) & 1) != 0) {
                x0 = this;
                x1 = item;
                x19 = item;
                goto L_1EA0F70;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Producing" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Insufficient Cargo Space" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Idle" /* string literal */);
            *(0x3B0A6BC) = 1;
            L_1EA0F70:
            if (item == 0) goto L_1EA0FB0;
            return MEM64((MEM32(item + 0x1C) == 2 ? &slot("Insufficient Cargo Space" /* string literal */) : (MEM32(item + 0x1C) == 1 ? &slot("Producing" /* string literal */) : &slot("Idle" /* string literal */))));
            L_1EA0FB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA0FB4 Offset: 0x1EA0FB4
        public string GetTimeRemainingText(CargoFactoryItem item)
        {
            if ((*(0x3B0A6BD) & 1) != 0) {
                x0 = this;
                x1 = item;
                x19 = item;
                goto L_1EA0FF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.TimeSpan));
            IL2CPP_RUNTIME_CLASS_INIT("Time Remaining {0}:{1}" /* string literal */);
            *(0x3B0A6BD) = 1;
            L_1EA0FF4:
            local_8 = 0;
            local_4 = 0;
            if (item == 0) goto L_1EA10D0;
            t1 = Pixelfactor.IP.Engine.CargoFactory.CargoFactoryItem.get_ProductionTimeRemaining(item);
            if (MEM32(typeof(System.TimeSpan) + 0xE0) != 0) {
                f8 = t1;
                goto L_1EA1028;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.TimeSpan));
            f8 = t1;
            L_1EA1028:
            t2 = System.TimeSpan.FromSeconds(0);
            local_8 = t2;
            t3 = System.TimeSpan.get_Minutes((sp + 8));
            local_4 = t3;
            t4 = System.Int32.ToString((sp + 4));
            if (t4 == 0) {
                x0 = t4;
                goto L_1EA10D0;
            }
            t5 = System.String.PadLeft(t4, 2, 0x30);
            t6 = System.TimeSpan.get_Seconds((sp + 8));
            local_4 = t6;
            t7 = System.Int32.ToString((sp + 4));
            if (t7 == 0) {
                x0 = t7;
                goto L_1EA10D0;
            }
            t8 = System.String.PadLeft(t7, 2, 0x30);
            t9 = System.String.Format("Time Remaining {0}:{1}" /* string literal */, t5, t8);
            return t9;
            L_1EA10D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA10D4 Offset: 0x1EA10D4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
