// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 41
// ============================================================================
namespace Pixelfactor.IP
{
    public class ScreenshotTaker : MonoBehaviour
    {
        // ---- Fields ----
        public int Counter; // 0x18
        public KeyCode InputKey; // 0x1C
        public string NamePrefix; // 0x20
        public const string DefaultNamePrefix = "screenshot_";
        private static string postFix; // 0x0
        public string TargetPath; // 0x28
        public const string DefaultPath = "C:\\dev\\temp\\asx\\screenshots";

        // ---- Methods ----

        // RVA: 0x1D6CB40 Offset: 0x1D6CB40
        public void .ctor()
        {
            if ((*(0x3B09CD8) & 1) != 0) {
                x19 = this;
                x20 = &slot("C:\\dev\\temp\\asx\\screenshots" /* string literal */);
                x21 = &slot("screenshot_" /* string literal */);
                goto L_1D6CB8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("C:\\dev\\temp\\asx\\screenshots" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("screenshot_" /* string literal */);
            *(0x3B09CD8) = 1;
            x20 = &slot("C:\\dev\\temp\\asx\\screenshots" /* string literal */);
            x21 = &slot("screenshot_" /* string literal */);
            L_1D6CB8C:
            this.InputKey = 0x11a;
            this.NamePrefix = MEM64(x21);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(x21));
            this.TargetPath = MEM64(x20);
            IL2CPP_WRITE_BARRIER((this + 0x28), MEM64(x20));
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x1D6CBCC Offset: 0x1D6CBCC
        private static void .cctor()
        {
            if ((*(0x3B09CD9) & 1) != 0) {
                x19 = &slot(".png" /* string literal */);
                x20 = &slot(typeof(Pixelfactor.IP.ScreenshotTaker));
                goto L_1D6CC10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ScreenshotTaker));
            IL2CPP_RUNTIME_CLASS_INIT(".png" /* string literal */);
            *(0x3B09CD9) = 1;
            x19 = &slot(".png" /* string literal */);
            x20 = &slot(typeof(Pixelfactor.IP.ScreenshotTaker));
            L_1D6CC10:
            MEM64(MEM64(MEM64(x20) + 0xB8)) = MEM64(x19);
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), MEM64(x19)); // tail call
            return;
        }
    }
}
