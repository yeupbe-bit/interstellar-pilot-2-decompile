// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.SaveGame
// TypeDefIndex: 1689
// ============================================================================
namespace Pixelfactor.IP.Engine.SaveGame
{
    public class EngineLoadException : Exception
    {
        // ---- Methods ----

        // RVA: 0x202C188 Offset: 0x202C188
        public void .ctor(string message)
        {
            if ((*(0x3B0B549) & 1) != 0) {
                x1 = message;
                x19 = message;
                x20 = this;
                x22 = &slot(typeof(System.Exception));
                goto L_202C1C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Exception));
            *(0x3B0B549) = 1;
            x22 = &slot(typeof(System.Exception));
            L_202C1C4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_202C1D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_202C1D4:
            System.Exception.ctor(this, message); // tail call
            return;
        }

        // RVA: 0x202C580 Offset: 0x202C580
        public void .ctor(string message, Exception innerException)
        {
            if ((*(0x3B0B54A) & 1) != 0) {
                x1 = message;
                x19 = innerException;
                x2 = innerException;
                x20 = message;
                x21 = this;
                x23 = &slot(typeof(System.Exception));
                goto L_202C5C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Exception));
            *(0x3B0B54A) = 1;
            x23 = &slot(typeof(System.Exception));
            L_202C5C0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_202C5D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_202C5D0:
            System.Exception.ctor(this, message, innerException); // tail call
            return;
        }

        // RVA: 0x202C6B8 Offset: 0x202C6B8
        public void .ctor()
        {
            if ((*(0x3B0B54B) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Exception));
                goto L_202C6EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Exception));
            *(0x3B0B54B) = 1;
            x21 = &slot(typeof(System.Exception));
            L_202C6EC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_202C6FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_202C6FC:
            System.Exception.ctor(this); // tail call
            return;
        }
    }
}
