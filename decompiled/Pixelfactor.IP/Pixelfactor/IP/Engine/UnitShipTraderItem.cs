// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1231
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitShipTraderItem
    {
        // ---- Fields ----
        public float SellMultiplier; // 0x10
        public UnitClass UnitClass; // 0x18
        private CustomUnitVariant customUnitVariant; // 0x20

        // ---- Methods ----

        // RVA: 0x1F65968 Offset: 0x1F65968
        public CustomUnitVariant get_CustomUnitVariant()
        {
            return this.customUnitVariant;
        }

        // RVA: 0x1F65970 Offset: 0x1F65970
        public void set_CustomUnitVariant(CustomUnitVariant value)
        {
            this.customUnitVariant = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1F65978 Offset: 0x1F65978
        public bool get_RequiresIap()
        {
            if ((*(0x3B0AE83) & 1) != 0) {
                x19 = this;
                goto L_1F659A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE83) = 1;
            L_1F659A4:
            t1 = Pixelfactor.IP.billing.Products.get_IAPEnabled();
            if ((t1 & 1) == 0) goto L_1F65A14;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.UnitClass;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F659CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.UnitClass;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F659CC:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F65A14;
            if (this.UnitClass == 0) {
                x0 = t2;
                goto L_1F65A24;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(this.UnitClass + 0x58);
                goto L_1F659FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(this.UnitClass + 0x58);
            L_1F659FC:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1F65A14:
            return 0;
            L_1F65A24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F65A28 Offset: 0x1F65A28
        public IPProduct get_RequiredProduct()
        {
            if ((*(0x3B0AE84) & 1) != 0) {
                x19 = this;
                goto L_1F65A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE84) = 1;
            L_1F65A54:
            t1 = Pixelfactor.IP.billing.Products.get_IAPEnabled();
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F65AAC;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.UnitClass;
                goto L_1F65A84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.UnitClass;
            L_1F65A84:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_1F65AAC;
            }
            if (this.UnitClass == 0) {
                x0 = 0;
                goto L_1F65AB8;
            }
            x0 = MEM64(this.UnitClass + 0x58);
            L_1F65AAC:
            return x0;
            L_1F65AB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F65ABC Offset: 0x1F65ABC
        public void .ctor()
        {
            this.SellMultiplier = 0x3f800000;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
