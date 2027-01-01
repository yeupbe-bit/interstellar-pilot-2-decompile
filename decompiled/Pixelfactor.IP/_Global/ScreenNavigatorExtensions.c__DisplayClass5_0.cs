// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 220
// ============================================================================
private sealed class ScreenNavigatorExtensions.<>c__DisplayClass5_0
{
    // ---- Fields ----
    public ScreenNavigator screenNavigator; // 0x10
    public CustomVariantType variantType; // 0x18

    // ---- Methods ----

    // RVA: 0x20A2B48 Offset: 0x20A2B48
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20A2B50 Offset: 0x20A2B50
    internal void <ShowCreateCustomUnitVariantWizard>b__0(UnitClass unitClass)
    {
        if ((*(0x3B0B905) & 1) != 0) {
            x19 = this;
            x20 = unitClass;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant));
            goto L_20A2B8C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant));
        *(0x3B0B905) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant));
        L_20A2B8C:
        t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.GetNewUnitVariantName(unitClass);
        il2cpp_helper_0xB0EBB0(MEM64(x21));
        if (x0 == 0) goto L_20A2C04;
        Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.ctor(x0);
        MEM64(x0 + 0x20) = unitClass;
        IL2CPP_WRITE_BARRIER((x0 + 0x20), unitClass);
        MEM64(x0 + 0x10) = t1;
        IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
        Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowCreateCustomVariantScreen(this.screenNavigator, x0, 1, 0, this.variantType, 0); // tail call
        return;
        L_20A2C04:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
