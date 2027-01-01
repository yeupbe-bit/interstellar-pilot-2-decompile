// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CreateUnitVariant
// TypeDefIndex: 795
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CreateUnitVariant
{
    public class ManageUnitVariantsList : ScrollList<ManageUnitVariantItemWrapper>
    {
        // ---- Methods ----

        // RVA: 0x1E931A0 Offset: 0x1E931A0
        public void .ctor()
        {
            if ((*(0x3B0A604) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<ManageUnitVariantItemWrapper>));
                goto L_1E931E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<ManageUnitVariantItemWrapper>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<ManageUnitVariantItemWrapper>));
            *(0x3B0A604) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<ManageUnitVariantItemWrapper>));
            L_1E931E0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ManageUnitVariantItemWrapper>..ctor()));
                goto L_1E931F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<ManageUnitVariantItemWrapper>..ctor()));
            L_1E931F8:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
