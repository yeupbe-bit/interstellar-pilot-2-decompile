// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2023
// ============================================================================
public class FactionTradeNetwork.TradeLocation
{
    // ---- Fields ----
    private int <UnitId>k__BackingField; // 0x10
    private Unit <Unit>k__BackingField; // 0x18
    private List<FactionTradeNetworkBuy> <BuyingItems>k__BackingField; // 0x20

    // ---- Methods ----

    // RVA: 0x21096F8 Offset: 0x21096F8
    public int get_UnitId()
    {
        return this.<UnitId>k__BackingField;
    }

    // RVA: 0x2109700 Offset: 0x2109700
    public void set_UnitId(int value)
    {
        this.<UnitId>k__BackingField = value;
        return;
    }

    // RVA: 0x2109708 Offset: 0x2109708
    public Unit get_Unit()
    {
        return this.<Unit>k__BackingField;
    }

    // RVA: 0x2109710 Offset: 0x2109710
    public void set_Unit(Unit value)
    {
        this.<Unit>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
        return;
    }

    // RVA: 0x2109718 Offset: 0x2109718
    public List<FactionTradeNetworkBuy> get_BuyingItems()
    {
        return this.<BuyingItems>k__BackingField;
    }

    // RVA: 0x2109720 Offset: 0x2109720
    public void set_BuyingItems(List<FactionTradeNetworkBuy> value)
    {
        this.<BuyingItems>k__BackingField = value;
        IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
        return;
    }

    // RVA: 0x21094D8 Offset: 0x21094D8
    public void .ctor()
    {
        if ((*(0x3B0BCB1) & 1) != 0) {
            x19 = this;
            x21 = &slot(typeof(System.Collections.Generic.List<FactionTradeNetworkBuy>));
            goto L_2109518;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionTradeNetworkBuy>..ctor()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionTradeNetworkBuy>));
        *(0x3B0BCB1) = 1;
        x21 = &slot(typeof(System.Collections.Generic.List<FactionTradeNetworkBuy>));
        L_2109518:
        il2cpp_helper_0xB0EBB0(MEM64(x21));
        if (x0 == 0) goto L_2109560;
        System.Collections.Generic.List<FactionTradeNetworkBuy>.ctor(x0, 4);
        this.<BuyingItems>k__BackingField = x0;
        IL2CPP_WRITE_BARRIER((this + 0x20), x0);
        System.Object.ctor(this); // tail call
        return;
        L_2109560:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
