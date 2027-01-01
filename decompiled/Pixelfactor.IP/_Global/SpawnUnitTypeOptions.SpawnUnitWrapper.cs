// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 463
// ============================================================================
private struct SpawnUnitTypeOptions.SpawnUnitWrapper
{
    // ---- Fields ----
    public UnitClass UnitClass; // 0x0
    public CustomUnitVariant CustomUnitVariant; // 0x8

    // ---- Methods ----

    // RVA: 0x21A5C9C Offset: 0x21A5C9C
    public int GetCost(Faction sellerFaction, Faction buyerFaction)
    {
        if ((*(0x3B0C2A0) & 1) != 0) {
            x1 = sellerFaction;
            x19 = buyerFaction;
            x2 = buyerFaction;
            x20 = sellerFaction;
            x21 = this;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            goto L_21A5CE0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B0C2A0) = 1;
        x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
        L_21A5CE0:
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x23 = this.CustomUnitVariant;
            goto L_21A5CF4;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x23 = this.CustomUnitVariant;
        L_21A5CF4:
        if (*(0x3B067FB) != 0) goto L_21A5D14;
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
        *(0x3B067FB) = 1;
        L_21A5D14:
        if (MEM32(MEM64(x22) + 0xE0) != 0) {
            x0 = MEM64(x22);
            goto L_21A5D28;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
        x0 = MEM64(x22);
        L_21A5D28:
        if (x23 == 0) {
            x22 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            goto L_21A5D68;
        }
        t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.CalculateMoneyValue(this.CustomUnitVariant);
        return Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetItemSaleCostPerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), t1, sellerFaction, buyerFaction); // tail call
        L_21A5D68:
        if (this.UnitClass == 0) goto L_21A5D98;
        return Pixelfactor.IP.UI.Screens.ShipBuyScreen.GetItemSaleCostPerUnit(x22, MEM64(this.UnitClass + 0xC8), sellerFaction, buyerFaction); // tail call
        L_21A5D98:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21A5838 Offset: 0x21A5838
    public string GetClassAndSeriesName()
    {
        if (this.CustomUnitVariant == 0) {
            x8 = this;
            goto L_21A5854;
        }
        return Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.get_FullName(this.CustomUnitVariant); // tail call
        L_21A5854:
        if (this.UnitClass == 0) {
            x0 = this.UnitClass;
            goto L_21A586C;
        }
        return Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(this.UnitClass, 0); // tail call
        L_21A586C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
