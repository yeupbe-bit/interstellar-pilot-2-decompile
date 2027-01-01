// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 264
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class SimpleLabelCycler : MonoBehaviour
    {
        // ---- Fields ----
        public int CurIndex; // 0x18
        public Text[] Labels; // 0x20

        // ---- Methods ----

        // RVA: 0x20AE0E8 Offset: 0x20AE0E8
        public Text get_CurrentLabel()
        {
            if (((this.CurIndex >> 31) & 1) != 0) goto L_20AE11C;
            if (this.Labels == 0) {
                x0 = this;
                goto L_20AE128;
            }
            if (this.CurIndex >= MEM32(this.Labels + 0x18)) goto L_20AE11C;
            if (this.CurIndex >= MEM32(this.Labels + 0x18)) goto L_20AE12C;
            x0 = MEM64((this.Labels + this.CurIndex) + 0x20);
            goto L_20AE120;
            L_20AE11C:
            x0 = 0;
            L_20AE120:
            return x0;
            L_20AE128:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20AE12C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x20AE130 Offset: 0x20AE130
        public void CycleLabel(int step)
        {
            if ((*(0x3B0B97F) & 1) != 0) {
                x1 = step;
                x19 = this;
                x21 = step;
                goto L_20AE164;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B97F) = 1;
            L_20AE164:
            t1 = Pixelfactor.IP.UI.SimpleLabelCycler.get_CurrentLabel(this);
            if (this.Labels == 0) {
                x0 = t1;
                goto L_20AE280;
            }
            if (MEM64(this.Labels + 0x18) == 0) {
                x2 = MEM64(this.Labels + 0x18);
                x20 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20AE1A0;
            }
            t2 = Pixelfactor.Maths.WrapValue((this.CurIndex + step), 0, MEM64(this.Labels + 0x18));
            x0 = t2;
            x20 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            goto L_20AE1A4;
            L_20AE1A0:
            x0 = 0;
            L_20AE1A4:
            this.CurIndex = x0;
            t3 = Pixelfactor.IP.UI.SimpleLabelCycler.get_CurrentLabel(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t3;
                goto L_20AE1C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t3;
            L_20AE1C8:
            t4 = UnityEngine.Object.op_Inequality(x19, x20);
            if ((t4 & 1) == 0) goto L_20AE270;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20AE1EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20AE1EC:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_20AE220;
            if (x20 == 0) {
                x0 = t5;
                goto L_20AE280;
            }
            t6 = UnityEngine.Component.get_gameObject(x20);
            if (t6 == 0) {
                x0 = t6;
                goto L_20AE280;
            }
            UnityEngine.GameObject.SetActive(t6, 0);
            L_20AE220:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20AE230;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20AE230:
            t7 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t7 & 1) == 0) goto L_20AE270;
            if (x19 == 0) {
                x0 = t7;
                goto L_20AE280;
            }
            t8 = UnityEngine.Component.get_gameObject(x19);
            if (t8 == 0) {
                x0 = t8;
                goto L_20AE280;
            }
            UnityEngine.GameObject.SetActive(t8, 1); // tail call
            return;
            L_20AE270:
            return;
            L_20AE280:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20AE284 Offset: 0x20AE284
        private void Awake()
        {
            if ((*(0x3B0B980) & 1) != 0) {
                x19 = this;
                goto L_20AE2B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B980) = 1;
            L_20AE2B8:
            t1 = Pixelfactor.IP.UI.SimpleLabelCycler.get_CurrentLabel(this);
            if (this.Labels == 0) {
                x0 = t1;
                goto L_20AE358;
            }
            x0 = t1;
            x20 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            x23 = 4;
            x8 = this.Labels;
            L_20AE2D8:
            if ((x23 - 4) >= MEM32(x8 + 0x18)) goto L_20AE35C;
            if ((x23 - 4) >= MEM32(x8 + 0x18)) goto L_20AE370;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(x8[x23]);
                x24 = (x23 - 4);
                goto L_20AE304;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(x8[x23]);
            x24 = (x23 - 4);
            L_20AE304:
            t2 = UnityEngine.Object.op_Inequality(x21, x20);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20AE34C;
            }
            if (this.Labels == 0) {
                x0 = t2;
                goto L_20AE358;
            }
            if (x24 >= MEM32(this.Labels + 0x18)) {
                x0 = t2;
                goto L_20AE370;
            }
            if (MEM64(this.Labels[x23]) == 0) {
                x0 = MEM64(this.Labels[x23]);
                goto L_20AE358;
            }
            t3 = UnityEngine.Component.get_gameObject(MEM64(this.Labels[x23]));
            if (t3 == 0) {
                x0 = t3;
                goto L_20AE358;
            }
            UnityEngine.GameObject.SetActive(t3, 0);
            L_20AE34C:
            if (this.Labels != 0) {
                x23 = (x23 + 1);
                x8 = this.Labels;
                goto L_20AE2D8;
            }
            L_20AE358:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20AE35C:
            return;
            L_20AE370:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x20AE374 Offset: 0x20AE374
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
