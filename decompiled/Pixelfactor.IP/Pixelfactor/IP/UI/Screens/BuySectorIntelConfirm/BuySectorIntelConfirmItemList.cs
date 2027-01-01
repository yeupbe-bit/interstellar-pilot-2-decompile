// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.BuySectorIntelConfirm
// TypeDefIndex: 845
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.BuySectorIntelConfirm
{
    public class BuySectorIntelConfirmItemList : ScrollList<Unit>
    {
        // ---- Methods ----

        // RVA: 0x1EA1F7C Offset: 0x1EA1F7C
        public void .ctor()
        {
            if ((*(0x3B0A6CF) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<Unit>));
                goto L_1EA1FBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<Unit>));
            *(0x3B0A6CF) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<Unit>));
            L_1EA1FBC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Unit>..ctor()));
                goto L_1EA1FD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Unit>..ctor()));
            L_1EA1FD4:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
