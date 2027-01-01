// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Controls
// TypeDefIndex: 912
// ============================================================================
namespace Pixelfactor.IP.UI.Controls
{
    public class GenericCargoList : ScrollList<CargoBayItem>
    {
        // ---- Methods ----

        // RVA: 0x1EB9318 Offset: 0x1EB9318
        public void .ctor()
        {
            if ((*(0x3B0A7C3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>));
                goto L_1EB9358;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>));
            *(0x3B0A7C3) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>));
            L_1EB9358:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>..ctor()));
                goto L_1EB9370;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoBayItem>..ctor()));
            L_1EB9370:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
