// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.CargoPrices
// TypeDefIndex: 826
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.CargoPrices
{
    public class CargoPriceTypeList : ScrollList<CargoPriceTypeData>
    {
        // ---- Methods ----

        // RVA: 0x1E9F9AC Offset: 0x1E9F9AC
        public void .ctor()
        {
            if ((*(0x3B0A6A5) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<CargoPriceTypeData>));
                goto L_1E9F9EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<CargoPriceTypeData>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<CargoPriceTypeData>));
            *(0x3B0A6A5) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<CargoPriceTypeData>));
            L_1E9F9EC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoPriceTypeData>..ctor()));
                goto L_1E9FA04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<CargoPriceTypeData>..ctor()));
            L_1E9FA04:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
