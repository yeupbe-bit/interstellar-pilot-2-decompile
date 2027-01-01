// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.BuildMode
// TypeDefIndex: 857
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.BuildMode
{
    public class BuildModeItemWrapper
    {
        // ---- Fields ----
        private CustomUnitVariant <CustomUnitVariant>k__BackingField; // 0x10
        private UnitClass <UnitClass>k__BackingField; // 0x18

        // ---- Methods ----

        // RVA: 0x1EA622C Offset: 0x1EA622C
        public CustomUnitVariant get_CustomUnitVariant()
        {
            return this.<CustomUnitVariant>k__BackingField;
        }

        // RVA: 0x1EA6234 Offset: 0x1EA6234
        public void set_CustomUnitVariant(CustomUnitVariant value)
        {
            this.<CustomUnitVariant>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1EA623C Offset: 0x1EA623C
        public UnitClass get_UnitClass()
        {
            return this.<UnitClass>k__BackingField;
        }

        // RVA: 0x1EA6244 Offset: 0x1EA6244
        public void set_UnitClass(UnitClass value)
        {
            this.<UnitClass>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1EA624C Offset: 0x1EA624C
        public static BuildModeItemWrapper FromUnitClass(UnitClass unitClass)
        {
            if ((*(0x3B0A6F9) & 1) != 0) {
                x19 = unitClass;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeItemWrapper));
                goto L_1EA6280;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeItemWrapper));
            *(0x3B0A6F9) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeItemWrapper));
            L_1EA6280:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EA62B8;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = unitClass;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), unitClass);
            return x0;
            L_1EA62B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA62C4 Offset: 0x1EA62C4
        public static BuildModeItemWrapper FromCustomVariant(CustomUnitVariant customUnitVariant)
        {
            if ((*(0x3B0A6FA) & 1) != 0) {
                x19 = customUnitVariant;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeItemWrapper));
                goto L_1EA62F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeItemWrapper));
            *(0x3B0A6FA) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildModeItemWrapper));
            L_1EA62F8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1EA6344;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = customUnitVariant;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), customUnitVariant);
            if (customUnitVariant == 0) goto L_1EA6344;
            MEM64(x0 + 0x18) = MEM64(customUnitVariant + 0x20);
            IL2CPP_WRITE_BARRIER((x0 + 0x18), MEM64(customUnitVariant + 0x20));
            return x0;
            L_1EA6344:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA6348 Offset: 0x1EA6348
        public bool get_RequiresIap()
        {
            if ((*(0x3B0A6FB) & 1) != 0) {
                x19 = this;
                goto L_1EA6374;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A6FB) = 1;
            L_1EA6374:
            t1 = Pixelfactor.IP.billing.Products.get_IAPEnabled();
            if ((t1 & 1) == 0) goto L_1EA63E4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.<UnitClass>k__BackingField;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1EA639C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.<UnitClass>k__BackingField;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1EA639C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1EA63E4;
            if (this.<UnitClass>k__BackingField == 0) {
                x0 = t2;
                goto L_1EA63F4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(this.<UnitClass>k__BackingField + 0x58);
                goto L_1EA63CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(this.<UnitClass>k__BackingField + 0x58);
            L_1EA63CC:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1EA63E4:
            return 0;
            L_1EA63F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA63F8 Offset: 0x1EA63F8
        public IPProduct get_RequiredProduct()
        {
            if ((*(0x3B0A6FC) & 1) != 0) {
                x19 = this;
                goto L_1EA6424;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A6FC) = 1;
            L_1EA6424:
            t1 = Pixelfactor.IP.billing.Products.get_IAPEnabled();
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1EA647C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.<UnitClass>k__BackingField;
                goto L_1EA6454;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.<UnitClass>k__BackingField;
            L_1EA6454:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_1EA647C;
            }
            if (this.<UnitClass>k__BackingField == 0) {
                x0 = 0;
                goto L_1EA6488;
            }
            x0 = MEM64(this.<UnitClass>k__BackingField + 0x58);
            L_1EA647C:
            return x0;
            L_1EA6488:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA648C Offset: 0x1EA648C
        public string GetClassAndSeriesName()
        {
        }

        // RVA: 0x1EA6494 Offset: 0x1EA6494
        public static string GetClassAndSeriesName(UnitClass unitClass, CustomUnitVariant customUnitVariant)
        {
            if (customUnitVariant == 0) {
                x0 = unitClass;
                x1 = customUnitVariant;
                goto L_1EA64A4;
            }
            return Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.get_FullName(customUnitVariant); // tail call
            L_1EA64A4:
            if (x0 == 0) goto L_1EA64B4;
            return Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(x0, 0); // tail call
            L_1EA64B4:
            local_-10 = x30;
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA64BC Offset: 0x1EA64BC
        public string GetShortDescriptionElseLong()
        {
            if (this.<CustomUnitVariant>k__BackingField == 0) {
                x0 = this;
                goto L_1EA64D4;
            }
            return MEM64(this.<CustomUnitVariant>k__BackingField + 0x18);
            L_1EA64D4:
            if (MEM64(x0 + 0x18) == 0) {
                x0 = MEM64(x0 + 0x18);
                goto L_1EA64E8;
            }
            return Pixelfactor.IP.Engine.UnitClass.GetShortDescriptionElseLong(MEM64(x0 + 0x18)); // tail call
            L_1EA64E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA64EC Offset: 0x1EA64EC
        public string GetDescription()
        {
            if (this.<CustomUnitVariant>k__BackingField == 0) {
                x0 = this;
                goto L_1EA6500;
            }
            x8 = (this.<CustomUnitVariant>k__BackingField + 0x18);
            goto L_1EA650C;
            L_1EA6500:
            if (this.<UnitClass>k__BackingField == 0) goto L_1EA6518;
            x8 = (this.<UnitClass>k__BackingField + 0x80);
            L_1EA650C:
            return MEM64(x8);
            L_1EA6518:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA606C Offset: 0x1EA606C
        public int GetCost(Faction sellerFaction, Faction buyerFaction)
        {
            return Pixelfactor.IP.UI.Screens.BuildMode.BuildModeItemWrapper.GetCost(sellerFaction, buyerFaction, this.<UnitClass>k__BackingField, this.<CustomUnitVariant>k__BackingField); // tail call
        }

        // RVA: 0x1EA651C Offset: 0x1EA651C
        public static int GetCost(Faction sellerFaction, Faction buyerFaction, UnitClass unitClass, CustomUnitVariant customUnitVariant)
        {
            if ((*(0x3B0A6FD) & 1) != 0) {
                x1 = buyerFaction;
                x19 = buyerFaction;
                x2 = unitClass;
                x20 = sellerFaction;
                x21 = unitClass;
                x22 = customUnitVariant;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x3 = customUnitVariant;
                goto L_1EA6564;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A6FD) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1EA6564:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1EA6574;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1EA6574:
            if (*(0x3B067FB) != 0) goto L_1EA6594;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1EA6594:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1EA65A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1EA65A8:
            if (customUnitVariant == 0) {
                x23 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EA65E8;
            }
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.CalculateMoneyValue(customUnitVariant);
            return Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetItemSaleCostPerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), t1, sellerFaction, buyerFaction); // tail call
            L_1EA65E8:
            if (unitClass == 0) goto L_1EA6614;
            return Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetItemSaleCostPerUnit(x23, MEM64(unitClass + 0xC8), sellerFaction, buyerFaction); // tail call
            L_1EA6614:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA62BC Offset: 0x1EA62BC
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
