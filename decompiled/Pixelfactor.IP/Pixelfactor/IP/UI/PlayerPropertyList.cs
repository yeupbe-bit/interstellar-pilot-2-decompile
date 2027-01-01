// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 237
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class PlayerPropertyList : ScrollList<Unit>
    {
        // ---- Fields ----
        public PropertyScreen PropertyScreen; // 0xF8

        // ---- Methods ----

        // RVA: 0x20A6540 Offset: 0x20A6540
        public void .ctor()
        {
            if ((*(0x3B0B92E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<Unit>));
                goto L_20A6580;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<Unit>));
            *(0x3B0B92E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<Unit>));
            L_20A6580:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Unit>..ctor()));
                goto L_20A6598;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Unit>..ctor()));
            L_20A6598:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
