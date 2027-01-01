// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Hints
// TypeDefIndex: 1043
// ============================================================================
namespace Pixelfactor.IP.Hints
{
    public class HintsDisplay : MonoBehaviour
    {
        // ---- Fields ----
        public List<HintItem> Prefabs; // 0x18
        private HintItem displayedItem; // 0x20
        public Transform HintTransform; // 0x28

        // ---- Methods ----

        // RVA: 0x1F05AD0 Offset: 0x1F05AD0
        private void Update()
        {
            if ((*(0x3B0AABC) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F05B08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AABC) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F05B08:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x20);
                x21 = this.displayedItem;
                goto L_1F05B20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x20);
            x21 = this.displayedItem;
            L_1F05B20:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F05B58;
            t2 = Pixelfactor.IP.Hints.HintsDisplay.GetNewDisplayItem(this);
            this.displayedItem = t2;
            IL2CPP_WRITE_BARRIER(x20, t2); // tail call
            return;
            L_1F05B58:
            return;
        }

        // RVA: 0x1F05B68 Offset: 0x1F05B68
        private HintItem GetNewDisplayItem()
        {
            if ((*(0x3B0AABD) & 1) != 0) {
                x19 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<HintItem>()));
                x20 = this;
                x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<HintItem>()));
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F05BE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<HintItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<HintItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<RectTransform>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<HintItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AABD) = 1;
            x19 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<HintItem>()));
            x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<HintItem>()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F05BE0:
            Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<object>(this.Prefabs);
            t1 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(this.Prefabs);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t1;
                goto L_1F05C10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t1;
            L_1F05C10:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x19 = 0;
                goto L_1F05DC4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = &slot(methodof(UnityEngine.Object.Instantiate<HintItem>()));
                goto L_1F05C40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = &slot(methodof(UnityEngine.Object.Instantiate<HintItem>()));
            L_1F05C40:
            t3 = UnityEngine.Object.Instantiate<object>(x21);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F05DD8;
            }
            t4 = UnityEngine.Component.get_transform(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F05DD8;
            }
            UnityEngine.Transform.SetParent(t4, this.HintTransform, 1);
            t5 = UnityEngine.Component.GetComponent<object>(t3);
            if (*(0x3B0670E) != 0) {
                x0 = t5;
                x19 = t3;
                x20 = t5;
                x21 = 0x3b06000;
                goto L_1F05CA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector2));
            *(0x3B0670E) = 1;
            x19 = t3;
            x20 = t5;
            x21 = 0x3b06000;
            L_1F05CA8:
            if (x20 == 0) goto L_1F05DD8;
            UnityEngine.RectTransform.set_anchorMin(x20, 0);
            if (*(0x3B09D96) != 0) {
                x22 = &slot(typeof(UnityEngine.Vector2));
                goto L_1F05CEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector2));
            *(0x3B09D96) = 1;
            x22 = &slot(typeof(UnityEngine.Vector2));
            L_1F05CEC:
            UnityEngine.RectTransform.set_anchorMax(x20, 0);
            if (MEM8(x21 + 0x70E) != 0) goto L_1F05D20;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector2));
            MEM8(x21 + 0x70E) = 1;
            L_1F05D20:
            UnityEngine.RectTransform.set_sizeDelta(x20, 0);
            if (MEM8(x21 + 0x70E) != 0) goto L_1F05D54;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector2));
            MEM8(x21 + 0x70E) = 1;
            L_1F05D54:
            UnityEngine.RectTransform.set_anchoredPosition(x20, 0);
            t6 = UnityEngine.Component.get_transform(x19);
            if (*(0x3B07B17) != 0) {
                x0 = t6;
                x20 = t6;
                goto L_1F05D9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B07B17) = 1;
            x20 = t6;
            L_1F05D9C:
            if (x20 == 0) goto L_1F05DD8;
            UnityEngine.Transform.set_localScale(x20, 0);
            L_1F05DC4:
            return x19;
            L_1F05DD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F05DDC Offset: 0x1F05DDC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
