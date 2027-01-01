// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test.Timescale
// TypeDefIndex: 484
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test.Timescale
{
    public class TimescaleOptionsGenerator : MonoBehaviour
    {
        // ---- Fields ----
        public Button ButtonPrefab; // 0x18
        public Transform TargetTransform; // 0x20
        private float[] timescales; // 0x28

        // ---- Methods ----

        // RVA: 0x219EAF8 Offset: 0x219EAF8
        public void Generate()
        {
            if ((*(0x3B0C2DA) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_219EB8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.Timescale.TimescaleOptionsGenerator.<>c__DisplayClass3_0.<Generate>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.Timescale.TimescaleOptionsGenerator.<>c__DisplayClass3_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT("ButtonTimescale_{0:N2}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Time x{0:N2}" /* string literal */);
            *(0x3B0C2DA) = 1;
            L_219EB8C:
            if (this.timescales == 0) goto L_219ED38;
            if (MEM32(this.timescales + 0x18) < 1) goto L_219ED18;
            x24 = this.timescales;
            x25 = 0;
            x26 = &slot("Time x{0:N2}" /* string literal */);
            x27 = (this.timescales + 0x20);
            x28 = &slot(methodof(Pixelfactor.IP.UI.Screens.Test.Timescale.TimescaleOptionsGenerator.<>c__DisplayClass3_0.<Generate>b__0()));
            L_219EBC0:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.Test.Timescale.TimescaleOptionsGenerator.<>c__DisplayClass3_0));
            if (x0 == 0) goto L_219ED38;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this);
            if (x25 >= MEM32(x24 + 0x18)) goto L_219ED3C;
            MEM32(x0 + 0x10) = MEM32(x27[x25]);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = x0;
                x21 = this.TargetTransform;
                x22 = this.ButtonPrefab;
                goto L_219EC20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = x0;
            x21 = this.TargetTransform;
            x22 = this.ButtonPrefab;
            L_219EC20:
            t1 = UnityEngine.Object.Instantiate<object>(x22, x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_219ED38;
            }
            t2 = UnityEngine.Component.get_gameObject(t1);
            local_c = MEM32(x20 + 0x10);
            il2cpp_helper_0xB0EA88(local_b0);
            t3 = System.String.Format("ButtonTimescale_{0:N2}" /* string literal */, x0);
            if (t2 == 0) {
                x0 = t3;
                goto L_219ED38;
            }
            UnityEngine.Object.set_name(t2, t3);
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_219ED38;
            UnityEngine.Events.UnityAction.ctor(x0, x20, MEM64(x28));
            if (MEM64(t1 + 0xF8) == 0) goto L_219ED38;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(t1 + 0xF8), x0);
            local_8 = MEM32(x20 + 0x10);
            il2cpp_helper_0xB0EA88(local_b0);
            t4 = System.String.Format(MEM64(x26), x0);
            Pixelfactor.IP.UI.Extensions.ButtonExtensions.SetText(t1, t4);
            if ((x25 + 1) < MEM64(x24 + 0x18)) {
                x25 = (x25 + 1);
                goto L_219EBC0;
            }
            L_219ED18:
            return;
            L_219ED38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_219ED3C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x21AB144 Offset: 0x21AB144
        private void OnButtonClick(float timescale)
        {
            UnityEngine.Time.set_timeScale(0); // tail call
            return;
        }

        // RVA: 0x21AB14C Offset: 0x21AB14C
        public void .ctor()
        {
            if ((*(0x3B0C2DB) & 1) != 0) {
                x19 = this;
                x20 = &slot(metadata(Field$<PrivateImplementationDetails>.54531040E2D3F62D697D871ED944FF1A307C774F810584D577EF1063171EFD95));
                x22 = &slot(typeof(float[]));
                goto L_21AB198;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float[]));
            IL2CPP_RUNTIME_CLASS_INIT(metadata(Field$<PrivateImplementationDetails>.54531040E2D3F62D697D871ED944FF1A307C774F810584D577EF1063171EFD95));
            *(0x3B0C2DB) = 1;
            x20 = &slot(metadata(Field$<PrivateImplementationDetails>.54531040E2D3F62D697D871ED944FF1A307C774F810584D577EF1063171EFD95));
            x22 = &slot(typeof(float[]));
            L_21AB198:
            il2cpp_helper_0xB0E9F0(MEM64(x22));
            System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(x0, MEM64(x20));
            this.timescales = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
