// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Bounty
// TypeDefIndex: 867
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Bounty
{
    public class BountyScreenItemList : ScrollList<FactionBountyItem>
    {
        // ---- Methods ----

        // RVA: 0x1EAA40C Offset: 0x1EAA40C
        public void .ctor()
        {
            if ((*(0x3B0A72F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<FactionBountyItem>));
                goto L_1EAA44C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<FactionBountyItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<FactionBountyItem>));
            *(0x3B0A72F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<FactionBountyItem>));
            L_1EAA44C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<FactionBountyItem>..ctor()));
                goto L_1EAA464;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<FactionBountyItem>..ctor()));
            L_1EAA464:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
