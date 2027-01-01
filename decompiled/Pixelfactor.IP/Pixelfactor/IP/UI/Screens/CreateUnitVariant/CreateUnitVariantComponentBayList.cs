// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CreateUnitVariant
// TypeDefIndex: 783
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CreateUnitVariant
{
    public class CreateUnitVariantComponentBayList : ScrollList<ComponentBay>
    {
        // ---- Fields ----
        public CreateUnitVariantComponentsScreen ParentScreen; // 0xF8

        // ---- Methods ----

        // RVA: 0x1E8D750 Offset: 0x1E8D750
        public void .ctor()
        {
            if ((*(0x3B0A5CC) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<ComponentBay>));
                goto L_1E8D790;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<ComponentBay>));
            *(0x3B0A5CC) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<ComponentBay>));
            L_1E8D790:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>..ctor()));
                goto L_1E8D7A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ComponentBay>..ctor()));
            L_1E8D7A8:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
