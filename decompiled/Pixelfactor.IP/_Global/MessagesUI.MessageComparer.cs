// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 175
// ============================================================================
public class MessagesUI.MessageComparer : IComparer<PlayerActiveMessage>
{
    // ---- Fields ----
    public MessagesUI.SortMode Mode; // 0x10
    public int SortDirection; // 0x14

    // ---- Methods ----

    // RVA: 0x1F8CA78 Offset: 0x1F8CA78
    public int Compare(PlayerActiveMessage x, PlayerActiveMessage y)
    {
        if (this.Mode == 1) {
            x0 = this;
            x1 = x;
            x19 = y;
            x2 = y;
            goto L_1F8CAD0;
        }
        if (this.Mode != 0) goto L_1F8CAF0;
        if (x == 0) goto L_1F8CB00;
        t1 = Pixelfactor.IP.Engine.PlayerActiveMessage.GetFromText(x);
        if (y == 0) {
            x0 = t1;
            goto L_1F8CB00;
        }
        t2 = Pixelfactor.IP.Engine.PlayerActiveMessage.GetFromText(y);
        return System.String.Compare(t1, t2); // tail call
        L_1F8CAD0:
        if (y == 0) goto L_1F8CB00;
        if (x1 == 0) goto L_1F8CB00;
        return System.Double.CompareTo((y + 0x18), 0); // tail call
        L_1F8CAF0:
        return 0;
        L_1F8CB00:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F8C2CC Offset: 0x1F8C2CC
    public void .ctor()
    {
        this.Mode = f0;
        System.Object.ctor(this); // tail call
        return;
    }
}
