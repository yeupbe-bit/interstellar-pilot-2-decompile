// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.KeyBindings
// TypeDefIndex: 684
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.KeyBindings
{
    public class KeyBindingsScrollList : ScrollList<KeyBindingWrapper>
    {
        // ---- Methods ----

        // RVA: 0x21ED768 Offset: 0x21ED768
        public void .ctor()
        {
            if ((*(0x3B0C5B5) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<KeyBindingWrapper>));
                goto L_21ED7A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<KeyBindingWrapper>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<KeyBindingWrapper>));
            *(0x3B0C5B5) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<KeyBindingWrapper>));
            L_21ED7A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<KeyBindingWrapper>..ctor()));
                goto L_21ED7C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<KeyBindingWrapper>..ctor()));
            L_21ED7C0:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
