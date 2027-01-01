// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 2008
// ============================================================================
private sealed class FactionWarDeclarationMessageGenerator.<>c
{
    // ---- Fields ----
    public static readonly FactionWarDeclarationMessageGenerator.<>c <>9; // 0x0
    public static Func<Faction, long> <>9__2_0; // 0x8
    public static Func<Faction, long> <>9__3_0; // 0x10

    // ---- Methods ----

    // RVA: 0x210571C Offset: 0x210571C
    private static void .cctor()
    {
        if ((*(0x3B0BC96) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.<>c));
            goto L_210574C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.<>c));
        *(0x3B0BC96) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionWarDeclarationMessageGenerator.<>c));
        L_210574C:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_2105788;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_2105788:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x210578C Offset: 0x210578C
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2105794 Offset: 0x2105794
    internal long <GenerateMessageTextForWarDeclaredOnPlayer>b__2_0(Faction e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21057A4;
        }
        return Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(e); // tail call
        L_21057A4:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x21057AC Offset: 0x21057AC
    internal long <GenerateMessageTextForWarDeclaredBetweenNpcs>b__3_0(Faction e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_21057BC;
        }
        return Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(e); // tail call
        L_21057BC:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
