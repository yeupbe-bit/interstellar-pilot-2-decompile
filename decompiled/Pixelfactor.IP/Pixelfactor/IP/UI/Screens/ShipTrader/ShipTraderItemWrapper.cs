// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.ShipTrader
// TypeDefIndex: 514
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.ShipTrader
{
    public class ShipTraderItemWrapper
    {
        // ---- Fields ----
        private CustomUnitVariant <CustomUnitVariant>k__BackingField; // 0x10
        private UnitShipTraderItem <ShipTraderItem>k__BackingField; // 0x18
        private float <SellMultiplier>k__BackingField; // 0x20
        private UnitClass <UnitClass>k__BackingField; // 0x28

        // ---- Methods ----

        // RVA: 0x21B8BDC Offset: 0x21B8BDC
        public CustomUnitVariant get_CustomUnitVariant()
        {
            return this.<CustomUnitVariant>k__BackingField;
        }

        // RVA: 0x21B8BE4 Offset: 0x21B8BE4
        public void set_CustomUnitVariant(CustomUnitVariant value)
        {
            this.<CustomUnitVariant>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x21B8BEC Offset: 0x21B8BEC
        public UnitShipTraderItem get_ShipTraderItem()
        {
            return this.<ShipTraderItem>k__BackingField;
        }

        // RVA: 0x21B8BF4 Offset: 0x21B8BF4
        public void set_ShipTraderItem(UnitShipTraderItem value)
        {
            this.<ShipTraderItem>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x21B8BFC Offset: 0x21B8BFC
        public static ShipTraderItemWrapper FromShipTraderItem(UnitShipTraderItem shipTraderItem)
        {
            if ((*(0x3B0C365) & 1) != 0) {
                x19 = shipTraderItem;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ShipTrader.ShipTraderItemWrapper));
                goto L_21B8C30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ShipTrader.ShipTraderItemWrapper));
            *(0x3B0C365) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ShipTrader.ShipTraderItemWrapper));
            L_21B8C30:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21B8C8C;
            MEM32(x0 + 0x20) = 0x3f800000;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = shipTraderItem;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), shipTraderItem);
            if (shipTraderItem == 0) goto L_21B8C8C;
            MEM64(x0 + 0x28) = MEM64(shipTraderItem + 0x18);
            IL2CPP_WRITE_BARRIER((x0 + 0x28), MEM64(shipTraderItem + 0x18));
            MEM32(x0 + 0x20) = MEM32(shipTraderItem + 0x10);
            return x0;
            L_21B8C8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B8CA0 Offset: 0x21B8CA0
        public static ShipTraderItemWrapper FromCustomVariant(CustomUnitVariant customUnitVariant)
        {
            if ((*(0x3B0C366) & 1) != 0) {
                x19 = customUnitVariant;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ShipTrader.ShipTraderItemWrapper));
                goto L_21B8CD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.ShipTrader.ShipTraderItemWrapper));
            *(0x3B0C366) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.ShipTrader.ShipTraderItemWrapper));
            L_21B8CD4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21B8D28;
            MEM32(x0 + 0x20) = 0x3f800000;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = customUnitVariant;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), customUnitVariant);
            if (customUnitVariant == 0) goto L_21B8D28;
            MEM64(x0 + 0x28) = MEM64(customUnitVariant + 0x20);
            IL2CPP_WRITE_BARRIER((x0 + 0x28), MEM64(customUnitVariant + 0x20));
            return x0;
            L_21B8D28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B8D2C Offset: 0x21B8D2C
        public float get_SellMultiplier()
        {
            return this;
        }

        // RVA: 0x21B8D34 Offset: 0x21B8D34
        public void set_SellMultiplier(float value)
        {
            this.<SellMultiplier>k__BackingField = f0;
            return;
        }

        // RVA: 0x21B8D3C Offset: 0x21B8D3C
        public UnitClass get_UnitClass()
        {
            return this.<UnitClass>k__BackingField;
        }

        // RVA: 0x21B8D44 Offset: 0x21B8D44
        public void set_UnitClass(UnitClass value)
        {
            this.<UnitClass>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x28), value); // tail call
            return;
        }

        // RVA: 0x21B8D4C Offset: 0x21B8D4C
        public bool get_RequiresIap()
        {
            if ((*(0x3B0C367) & 1) != 0) {
                x19 = this;
                goto L_21B8D78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C367) = 1;
            L_21B8D78:
            t1 = Pixelfactor.IP.billing.Products.get_IAPEnabled();
            if ((t1 & 1) == 0) goto L_21B8DE8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.<UnitClass>k__BackingField;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21B8DA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.<UnitClass>k__BackingField;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21B8DA0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21B8DE8;
            if (this.<UnitClass>k__BackingField == 0) {
                x0 = t2;
                goto L_21B8DF8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(this.<UnitClass>k__BackingField + 0x58);
                goto L_21B8DD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(this.<UnitClass>k__BackingField + 0x58);
            L_21B8DD0:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_21B8DE8:
            return 0;
            L_21B8DF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B8DFC Offset: 0x21B8DFC
        public IPProduct get_RequiredProduct()
        {
            if ((*(0x3B0C368) & 1) != 0) {
                x19 = this;
                goto L_21B8E28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C368) = 1;
            L_21B8E28:
            t1 = Pixelfactor.IP.billing.Products.get_IAPEnabled();
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_21B8E80;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.<UnitClass>k__BackingField;
                goto L_21B8E58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.<UnitClass>k__BackingField;
            L_21B8E58:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_21B8E80;
            }
            if (this.<UnitClass>k__BackingField == 0) {
                x0 = 0;
                goto L_21B8E8C;
            }
            x0 = MEM64(this.<UnitClass>k__BackingField + 0x58);
            L_21B8E80:
            return x0;
            L_21B8E8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B8E90 Offset: 0x21B8E90
        public string GetClassAndSeriesName()
        {
            if (this.<CustomUnitVariant>k__BackingField == 0) {
                x8 = this;
                goto L_21B8EAC;
            }
            return Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.get_FullName(this.<CustomUnitVariant>k__BackingField); // tail call
            L_21B8EAC:
            if (this.<UnitClass>k__BackingField == 0) {
                x0 = this.<UnitClass>k__BackingField;
                goto L_21B8EC4;
            }
            return Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(this.<UnitClass>k__BackingField, 0); // tail call
            L_21B8EC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B8EC8 Offset: 0x21B8EC8
        public string GetDescription()
        {
            if (this.<CustomUnitVariant>k__BackingField == 0) {
                x0 = this;
                goto L_21B8EDC;
            }
            x8 = (this.<CustomUnitVariant>k__BackingField + 0x18);
            goto L_21B8EE8;
            L_21B8EDC:
            if (this.<UnitClass>k__BackingField == 0) goto L_21B8EF4;
            x8 = (this.<UnitClass>k__BackingField + 0x80);
            L_21B8EE8:
            return MEM64(x8);
            L_21B8EF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B8EF8 Offset: 0x21B8EF8
        public int GetCost(Faction sellerFaction, Faction buyerFaction)
        {
            if ((*(0x3B0C369) & 1) != 0) {
                x1 = sellerFaction;
                x19 = buyerFaction;
                x2 = buyerFaction;
                x20 = sellerFaction;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21B8F3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C369) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21B8F3C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x23 = this.<CustomUnitVariant>k__BackingField;
                goto L_21B8F50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x23 = this.<CustomUnitVariant>k__BackingField;
            L_21B8F50:
            if (*(0x3B067FB) != 0) goto L_21B8F70;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21B8F70:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21B8F84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21B8F84:
            if (x23 == 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21B8FC4;
            }
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.CalculateMoneyValue(this.<CustomUnitVariant>k__BackingField);
            return Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetItemSaleCostPerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), t1, sellerFaction, buyerFaction); // tail call
            L_21B8FC4:
            if (this.<UnitClass>k__BackingField == 0) goto L_21B8FF4;
            return Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetItemSaleCostPerUnit(x22, MEM64(this.<UnitClass>k__BackingField + 0xC8), sellerFaction, buyerFaction); // tail call
            L_21B8FF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21B8C90 Offset: 0x21B8C90
        public void .ctor()
        {
            this.<SellMultiplier>k__BackingField = 0x3f800000;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
