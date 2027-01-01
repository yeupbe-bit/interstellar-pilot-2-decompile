// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 338
// ============================================================================
private sealed class OrdersHelper.<>c__DisplayClass51_0
{
    // ---- Fields ----
    public Fleet fleet; // 0x10

    // ---- Methods ----

    // RVA: 0x2162C28 Offset: 0x2162C28
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2169664 Offset: 0x2169664
    internal string <GetQueuedOrdersText>b__1(FleetOrder order)
    {
        if ((*(0x3B0C06F) & 1) != 0) {
            x0 = this;
            x1 = order;
            x19 = order;
            x20 = this;
            goto L_2169694;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
        *(0x3B0C06F) = 1;
        L_2169694:
        if (this.fleet == 0) goto L_21696D4;
        if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
            x20 = MEM64(this.fleet + 0x148);
            x21 = MEM64(this.fleet + 0x20);
            goto L_21696BC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
        x20 = MEM64(this.fleet + 0x148);
        x21 = MEM64(this.fleet + 0x20);
        L_21696BC:
        return Pixelfactor.IP.UI.Screens.OrdersHelper.GetFleetOrderText(order, x20, x21); // tail call
        L_21696D4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
