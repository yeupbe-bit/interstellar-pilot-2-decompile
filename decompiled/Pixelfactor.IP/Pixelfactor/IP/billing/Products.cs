// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.billing
// TypeDefIndex: 2310
// ============================================================================
namespace Pixelfactor.IP.billing
{
    public static class Products
    {
        // ---- Methods ----

        // RVA: 0x215119C Offset: 0x215119C
        public static bool HasProduct(string product)
        {
            if ((*(0x3B0BF7E) & 1) != 0) {
                x19 = product;
                x21 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
                goto L_21511D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            *(0x3B0BF7E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            L_21511D0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21511E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21511E0:
            t1 = Pixelfactor.IP.ZFrame.ZPlayerPrefs.GetInt(product, 0, 1);
            return (t1 == 1 ? 1 : 0);
        }

        // RVA: 0x2150AD8 Offset: 0x2150AD8
        public static bool HasProduct(IPProduct product)
        {
            if (product == 0) {
                x0 = product;
                goto L_2150AEC;
            }
            return Pixelfactor.IP.billing.Products.HasProduct(MEM64(product + 0x18)); // tail call
            L_2150AEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2151068 Offset: 0x2151068
        public static void SetHasProduct(string product, bool hasProduct)
        {
            if ((*(0x3B0BF7F) & 1) != 0) {
                x1 = hasProduct;
                x19 = product;
                x20 = hasProduct;
                x21 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
                goto L_21510A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            *(0x3B0BF7F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            L_21510A4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = (hasProduct & 1);
                goto L_21510B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = (hasProduct & 1);
            L_21510B8:
            Pixelfactor.IP.ZFrame.ZPlayerPrefs.SetInt(product, x20); // tail call
            return;
        }

        // RVA: 0x2151208 Offset: 0x2151208
        public static bool get_IAPEnabled()
        {
            return 1;
        }
    }
}
