// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 786
// ============================================================================
public class CreateUnitVariantComponentList.ComponentItemComparer : IComparer<ComponentClass>
{
    // ---- Fields ----
    public int SortDirection; // 0x10
    public CreateUnitVariantComponentList.SortPriceMode SortPriceMode; // 0x14

    // ---- Methods ----

    // RVA: 0x1E8E1A0 Offset: 0x1E8E1A0
    public int Compare(ComponentClass x, ComponentClass y)
    {
        local_c = 0;
        if (this.SortPriceMode == 1) {
            x0 = this;
            x1 = x;
            x19 = this;
            x2 = y;
            x20 = y;
            goto L_1E8E214;
        }
        if (this.SortPriceMode != 0) {
            x0 = 0;
            goto L_1E8E250;
        }
        if (x == 0) {
            x0 = 0;
            goto L_1E8E260;
        }
        t1 = INDIRECT_CALL(MEM64(MEM64(x) + 0x178))(x, MEM64(MEM64(x) + 0x180), y, x3, x4, x5, x6, x7);
        if (y == 0) {
            x0 = t1;
            goto L_1E8E260;
        }
        t2 = INDIRECT_CALL(MEM64(MEM64(y) + 0x178))(y, MEM64(MEM64(y) + 0x180), x2, x3, x4, x5, x6, x7);
        if (t1 == 0) {
            x0 = t2;
            goto L_1E8E260;
        }
        t3 = System.String.CompareTo(t1, t2);
        x0 = t3;
        goto L_1E8E248;
        L_1E8E214:
        if (x1 == 0) goto L_1E8E260;
        t4 = Pixelfactor.IP.Engine.UnitComponents.ComponentClass.GetActualCost(x1);
        local_c = t4;
        if (y == 0) {
            x0 = t4;
            goto L_1E8E260;
        }
        t5 = Pixelfactor.IP.Engine.UnitComponents.ComponentClass.GetActualCost(y);
        t6 = System.Int32.CompareTo((sp + 12), t5);
        x0 = t6;
        L_1E8E248:
        x0 = (this.SortDirection * x0);
        L_1E8E250:
        return x0;
        L_1E8E260:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1E8DD58 Offset: 0x1E8DD58
    public void .ctor()
    {
        this.SortDirection = f0;
        System.Object.ctor(this); // tail call
        return;
    }
}
