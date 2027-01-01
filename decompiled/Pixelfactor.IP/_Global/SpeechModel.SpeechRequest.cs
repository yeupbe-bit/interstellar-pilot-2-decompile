// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1139
// ============================================================================
public class SpeechModel.SpeechRequest
{
    // ---- Fields ----
    public bool AllowSkip; // 0x10
    public DialogEvent DialogEvent; // 0x18
    public bool Expires; // 0x20
    public bool IsImportant; // 0x21
    public float RequestTime; // 0x24
    public float ShowTime; // 0x28
    public Person SourcePerson; // 0x30
    public Unit SourceUnit; // 0x38
    public UnitClass SourceUnitClass; // 0x40
    public Faction SourceFaction; // 0x48
    public bool PlayWhenSourceNull; // 0x50
    public string SourcePilotText; // 0x58
    public string SourceText; // 0x60
    public string Text; // 0x68
    public float Timeout; // 0x70

    // ---- Methods ----

    // RVA: 0x1F2FF78 Offset: 0x1F2FF78
    public bool get_ShowTimeElapsed()
    {
        t1 = UnityEngine.Time.get_time();
        return (t1 > this.ShowTime ? 1 : 0);
    }

    // RVA: 0x1F2F808 Offset: 0x1F2F808
    public float GetDistanceFromSource(HudScreen hud)
    {
        if ((*(0x3B0AC43) & 1) != 0) {
            x1 = hud;
            x19 = this;
            x20 = hud;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_1F2F850;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0AC43) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_1F2F850:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x21 = this.SourcePerson;
            goto L_1F2F864;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x21 = this.SourcePerson;
        L_1F2F864:
        t1 = UnityEngine.Object.op_Inequality(x21, 0);
        if ((t1 & 1) == 0) {
            x0 = t1;
            goto L_1F2F934;
        }
        if (hud == 0) {
            x0 = t1;
            goto L_1F2F954;
        }
        t2 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.get_PlayerUnit(hud);
        if (t2 == 0) {
            x0 = t2;
            goto L_1F2F954;
        }
        t3 = UnityEngine.Component.get_transform(t2);
        if (t3 == 0) {
            x0 = t3;
            goto L_1F2F954;
        }
        UnityEngine.Transform.get_position(t3);
        if (this.SourcePerson == 0) {
            x0 = this.SourcePerson;
            goto L_1F2F954;
        }
        t4 = UnityEngine.Component.get_transform(this.SourcePerson);
        if (t4 == 0) {
            x0 = t4;
            goto L_1F2F954;
        }
        UnityEngine.Transform.get_position(t4);
        if (*(0x3B06710) != 0) {
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            goto L_1F2F8F4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
        *(0x3B06710) = 1;
        f10 = f2;
        f11 = f0;
        f12 = f1;
        f13 = f2;
        f8 = f0;
        f9 = f1;
        L_1F2F8F4:
        if (MEM32(typeof(System.Math) + 0xE0) != 0) {
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            x0 = typeof(System.Math);
            goto L_1F2F918;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
        f11 = (f8 - f11);
        f8 = (f10 - f13);
        f9 = (f9 - f12);
        L_1F2F918:
        goto L_1F2F938;
        L_1F2F934:
        L_1F2F938:
        return x0;
        L_1F2F954:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F2F958 Offset: 0x1F2F958
    public bool CanShow()
    {
        t1 = UnityEngine.Time.get_time();
        return (t1 > this.ShowTime ? 1 : 0);
    }

    // RVA: 0x1F2F750 Offset: 0x1F2F750
    public bool IsValid()
    {
        if ((*(0x3B0AC44) & 1) != 0) {
            x19 = this;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_1F2F784;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0AC44) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_1F2F784:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = this.SourcePerson;
            goto L_1F2F798;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = this.SourcePerson;
        L_1F2F798:
        t1 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t1 & 1) == 0) goto L_1F2F7EC;
        if (this.SourcePerson == 0) {
            x0 = this.SourcePerson;
            goto L_1F2F804;
        }
        t2 = Pixelfactor.IP.Engine.Person.get_Sector(this.SourcePerson);
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = t2;
            goto L_1F2F7D0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = t2;
        L_1F2F7D0:
        t3 = UnityEngine.Object.op_Inequality(x20, 0);
        if ((t3 & 1) == 0) goto L_1F2F7EC;
        x0 = 1;
        goto L_1F2F7F8;
        L_1F2F7EC:
        x0 = (this.PlayWhenSourceNull != 0 ? 1 : 0);
        L_1F2F7F8:
        return x0;
        L_1F2F804:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1F2F450 Offset: 0x1F2F450
    public void .ctor()
    {
        this.Expires = 0x101;
        System.Object.ctor(this); // tail call
        return;
    }
}
