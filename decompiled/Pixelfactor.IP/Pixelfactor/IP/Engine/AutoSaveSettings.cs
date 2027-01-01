// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1357
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class AutoSaveSettings : MonoBehaviour
    {
        // ---- Fields ----
        public bool AutoSaveAfterDuration; // 0x18
        public string AutoSaveAfterDurationKey; // 0x20
        public int AutoSaveAfterDurationMinutes; // 0x28
        public string AutoSaveAfterDurationMinutesKey; // 0x30
        public bool AutoSaveOnDocking; // 0x38
        public string AutoSaveOnDockingKey; // 0x40
        public bool AutoSaveOnWormholeExit; // 0x48
        public string AutoSaveOnWormholeExitKey; // 0x50

        // ---- Methods ----

        // RVA: 0x1FC15D0 Offset: 0x1FC15D0
        public void .ctor()
        {
            if ((*(0x3B0B23D) & 1) != 0) {
                x19 = this;
                x20 = &slot("auto_save_on_wormhole_exit" /* string literal */);
                x21 = &slot("auto_save_on_docking" /* string literal */);
                x22 = &slot("auto_save_after_duration_minutes" /* string literal */);
                x23 = &slot("auto_save_after_duration" /* string literal */);
                goto L_1FC1648;
            }
            IL2CPP_RUNTIME_CLASS_INIT("auto_save_after_duration" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("auto_save_on_wormhole_exit" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("auto_save_after_duration_minutes" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("auto_save_on_docking" /* string literal */);
            *(0x3B0B23D) = 1;
            x20 = &slot("auto_save_on_wormhole_exit" /* string literal */);
            x21 = &slot("auto_save_on_docking" /* string literal */);
            x22 = &slot("auto_save_after_duration_minutes" /* string literal */);
            x23 = &slot("auto_save_after_duration" /* string literal */);
            L_1FC1648:
            this.AutoSaveAfterDuration = 1;
            this.AutoSaveAfterDurationKey = MEM64(x23);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(x23));
            this.AutoSaveAfterDurationMinutes = 15;
            this.AutoSaveAfterDurationMinutesKey = MEM64(x22);
            IL2CPP_WRITE_BARRIER((this + 0x30), MEM64(x22));
            this.AutoSaveOnDocking = 1;
            this.AutoSaveOnDockingKey = MEM64(x21);
            IL2CPP_WRITE_BARRIER((this + 0x40), MEM64(x21));
            this.AutoSaveOnWormholeExit = 1;
            this.AutoSaveOnWormholeExitKey = MEM64(x20);
            IL2CPP_WRITE_BARRIER((this + 0x50), MEM64(x20));
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
