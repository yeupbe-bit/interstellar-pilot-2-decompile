// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 803
// ============================================================================
public class ComponentTradeItemList.ComponentItemComparer : IComparer<ComponentClass>
{
    // ---- Fields ----
    public ComponentTradeItemList ParentUI; // 0x10
    public int SortDirection; // 0x18
    public ComponentTradeItemList.SortPriceMode SortPriceMode; // 0x1C

    // ---- Methods ----

    // RVA: 0x1E96A1C Offset: 0x1E96A1C
    public int Compare(ComponentClass x, ComponentClass y)
    {
        local_c = 0;
        if (this.SortPriceMode == 1) {
            x0 = this;
            x1 = x;
            x19 = this;
            x2 = y;
            x20 = y;
            goto L_1E96A90;
        }
        if (this.SortPriceMode != 0) {
            x0 = 0;
            goto L_1E96AD8;
        }
        if (x == 0) {
            x0 = 0;
            goto L_1E96AE8;
        }
        t1 = INDIRECT_CALL(MEM64(MEM64(x) + 0x178))(x, MEM64(MEM64(x) + 0x180), y, x3, x4, x5, x6, x7);
        if (y == 0) {
            x0 = t1;
            goto L_1E96AE8;
        }
        t2 = INDIRECT_CALL(MEM64(MEM64(y) + 0x178))(y, MEM64(MEM64(y) + 0x180), x2, x3, x4, x5, x6, x7);
        if (t1 == 0) {
            x0 = t2;
            goto L_1E96AE8;
        }
        t3 = System.String.CompareTo(t1, t2);
        x0 = t3;
        goto L_1E96AD0;
        L_1E96A90:
        if (this.ParentUI == 0) goto L_1E96AE8;
        if (MEM64(this.ParentUI + 0xF8) == 0) {
            x0 = MEM64(this.ParentUI + 0xF8);
            goto L_1E96AE8;
        }
        t4 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.GetBuyPrice(MEM64(this.ParentUI + 0xF8), x1);
        local_c = t4;
        if (this.ParentUI == 0) {
            x0 = t4;
            goto L_1E96AE8;
        }
        if (MEM64(this.ParentUI + 0xF8) == 0) {
            x0 = MEM64(this.ParentUI + 0xF8);
            goto L_1E96AE8;
        }
        t5 = Pixelfactor.IP.UI.Screens.ComponentTrade.ComponentTradeScreen.GetBuyPrice(MEM64(this.ParentUI + 0xF8), y);
        t6 = System.Int32.CompareTo((sp + 12), t5);
        x0 = t6;
        L_1E96AD0:
        x0 = (this.SortDirection * x0);
        L_1E96AD8:
        return x0;
        L_1E96AE8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E962E4 Offset: 0x1E962E4
    public void .ctor()
    {
        this.SortDirection = f0;
        System.Object.ctor(this); // tail call
        return;
    }
}
