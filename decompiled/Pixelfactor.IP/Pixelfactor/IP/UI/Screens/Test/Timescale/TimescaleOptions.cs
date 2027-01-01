// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test.Timescale
// TypeDefIndex: 482
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test.Timescale
{
    public class TimescaleOptions : MonoBehaviour
    {
        // ---- Fields ----
        public TextMeshProUGUI CurrentTimeMultiplierLabel; // 0x18

        // ---- Methods ----

        // RVA: 0x21AB088 Offset: 0x21AB088
        private void Update()
        {
            if ((*(0x3B0C2D9) & 1) != 0) {
                x19 = this;
                x20 = &slot("{0:N2}" /* string literal */);
                x21 = &slot(typeof(float));
                goto L_21AB0D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT("{0:N2}" /* string literal */);
            *(0x3B0C2D9) = 1;
            x20 = &slot("{0:N2}" /* string literal */);
            x21 = &slot(typeof(float));
            L_21AB0D4:
            t1 = UnityEngine.Time.get_timeScale();
            local_c = t1;
            il2cpp_helper_0xB0EA88(MEM64(x21));
            t2 = System.String.Format(MEM64(x20), x0);
            if (this.CurrentTimeMultiplierLabel == 0) {
                x0 = t2;
                goto L_21AB130;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.CurrentTimeMultiplierLabel) + 0x558))(this.CurrentTimeMultiplierLabel, t2, MEM64(MEM64(this.CurrentTimeMultiplierLabel) + 0x560), x3, x4, x5, x6, x7);
            return;
            L_21AB130:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21AB134 Offset: 0x21AB134
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
