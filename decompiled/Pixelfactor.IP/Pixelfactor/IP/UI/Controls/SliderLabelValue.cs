// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Controls
// TypeDefIndex: 932
// ============================================================================
namespace Pixelfactor.IP.UI.Controls
{
    public class SliderLabelValue : MonoBehaviour
    {
        // ---- Fields ----
        public string CustomFormat; // 0x18
        public TextMeshProUGUI Label; // 0x20

        // ---- Methods ----

        // RVA: 0x1EBC5D4 Offset: 0x1EBC5D4
        private void Awake()
        {
            if ((*(0x3B0A7EE) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Controls.SliderLabelValue.<>c__DisplayClass2_0));
                goto L_1EBC63C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Slider>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Controls.SliderLabelValue.<>c__DisplayClass2_0.<Awake>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Controls.SliderLabelValue.<>c__DisplayClass2_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            *(0x3B0A7EE) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Controls.SliderLabelValue.<>c__DisplayClass2_0));
            L_1EBC63C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EBC718;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), this);
            t1 = UnityEngine.Component.GetComponent<object>(this);
            MEM64(x0 + 0x18) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t1);
            if (MEM64((x0 + 0x18)) == 0) goto L_1EBC718;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_1EBC718;
            UnityEngine.Events.UnityAction<float>.ctor(x0, x0, methodof(Pixelfactor.IP.UI.Controls.SliderLabelValue.<>c__DisplayClass2_0.<Awake>b__0()));
            if (MEM64(MEM64((x0 + 0x18)) + 0x120) == 0) goto L_1EBC718;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(MEM64((x0 + 0x18)) + 0x120), x0);
            if (MEM64((x0 + 0x18)) == 0) goto L_1EBC718;
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64((x0 + 0x18))) + 0x418))(MEM64((x0 + 0x18)), MEM64(MEM64(MEM64((x0 + 0x18))) + 0x420), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Controls.SliderLabelValue.RefreshLabel(this, MEM64((x0 + 0x18)), x2); // tail call
            return;
            L_1EBC718:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBC724 Offset: 0x1EBC724
        private void RefreshLabel(Slider slider, float value)
        {
            local_1c = f0;
            if ((*(0x3B0A7EF) & 1) != 0) {
                f8 = f0;
                x19 = this;
                x2 = value;
                x20 = slider;
                goto L_1EBC77C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("{0:N0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0:N1}" /* string literal */);
            *(0x3B0A7EF) = 1;
            f8 = f0;
            L_1EBC77C:
            t1 = System.String.IsNullOrWhiteSpace(this.CustomFormat);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1EBC7BC;
            }
            if (slider == 0) {
                x0 = t1;
                goto L_1EBC82C;
            }
            if (MEM8(slider + 0x114) == 0) {
                x19 = this.Label;
                x8 = &slot(typeof(float));
                goto L_1EBC7FC;
            }
            local_18 = f8;
            x0 = typeof(float);
            x1 = (sp + 0x18);
            x19 = this.Label;
            x20 = &slot("{0:N0}" /* string literal */);
            goto L_1EBC810;
            L_1EBC7BC:
            t2 = System.Single.ToString((sp + 0x1c), MEM64(x19 + 0x18));
            if (MEM64(x19 + 0x20) == 0) {
                x0 = t2;
                goto L_1EBC82C;
            }
            x0 = t2;
            x19 = MEM64(x19 + 0x20);
            L_1EBC7D0:
            t3 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x558))(x19, x0, MEM64(MEM64(x19) + 0x560), x3, x4, x5, x6, x7);
            return;
            L_1EBC7FC:
            local_c = f8;
            x0 = MEM64(x8);
            x1 = (sp + 12);
            x20 = &slot("{0:N1}" /* string literal */);
            L_1EBC810:
            il2cpp_helper_0xB0EA88(x0);
            t4 = System.String.Format(MEM64(x20), x0);
            if (x19 != 0) {
                x0 = t4;
                goto L_1EBC7D0;
            }
            x0 = t4;
            L_1EBC82C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBC830 Offset: 0x1EBC830
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
