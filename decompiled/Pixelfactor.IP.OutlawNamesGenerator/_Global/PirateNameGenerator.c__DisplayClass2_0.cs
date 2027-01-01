// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.OutlawNamesGenerator.dll
// Namespace: (global)
// TypeDefIndex: 11625
// ============================================================================
private sealed class PirateNameGenerator.<>c__DisplayClass2_0
{
    // ---- Fields ----
    public Nullable<int> personCount; // 0x10
    public GenderChoice genderChoice; // 0x18
    public PirateName pirateName; // 0x20

    // ---- Methods ----

    // RVA: 0x1D7F3F4 Offset: 0x1D7F3F4
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1D7FA30 Offset: 0x1D7FA30
    internal bool <GenerateName>b__0(PirateName e)
    {
        if ((*(0x3B09D9F) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_1D7FA60;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
        *(0x3B09D9F) = 1;
        L_1D7FA60:
        if (this.personCount == 0) goto L_1D7FA7C;
        if (e == 0) goto L_1D7FAA8;
        if (MEM8(e + 0x2C) != 0) goto L_1D7FA80;
        x0 = 0;
        goto L_1D7FA9C;
        L_1D7FA7C:
        if (e == 0) goto L_1D7FAA8;
        L_1D7FA80:
        x0 = ((MEM32(e + 0x28) == 0 ? 1 : 0) | (MEM32(e + 0x28) == this.genderChoice ? 1 : 0));
        L_1D7FA9C:
        return x0;
        L_1D7FAA8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D7FAAC Offset: 0x1D7FAAC
    internal bool <GenerateName>b__1(string e)
    {
        if ((*(0x3B09DA0) & 1) != 0) {
            x1 = e;
            x19 = e;
            x20 = this;
            x21 = &slot(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator));
            goto L_1D7FAE8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator));
        *(0x3B09DA0) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator));
        L_1D7FAE8:
        if (MEM32(MEM64(x21) + 0xE0) != 0) {
            x20 = this.pirateName;
            goto L_1D7FAFC;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        x20 = this.pirateName;
        L_1D7FAFC:
        return Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.CanUseAdjective(e, x20); // tail call
    }

    // RVA: 0x1D7FB14 Offset: 0x1D7FB14
    internal bool <GenerateName>b__2(PirateGroupName e)
    {
        if ((*(0x3B09DA1) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            x20 = this;
            goto L_1D7FB50;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator));
        *(0x3B09DA1) = 1;
        L_1D7FB50:
        if (this.personCount == 0) goto L_1D7FB64;
        if (e == 0) goto L_1D7FBC4;
        if (MEM8(e + 0x18) == 0) goto L_1D7FBB4;
        L_1D7FB64:
        if (this.pirateName == 0) goto L_1D7FBC4;
        if (e == 0) goto L_1D7FBC4;
        if (MEM32(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator) + 0xE0) == 0) {
            x0 = typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator);
            x19 = MEM32(e + 0x1C);
            x20 = this.genderChoice;
            x21 = MEM32(this.pirateName + 0x28);
            goto L_1D7FBA0;
        }
        if (this.genderChoice == 0) {
            x19 = MEM32(e + 0x1C);
            goto L_1D7FBA8;
        }
        x19 = MEM32(e + 0x1C);
        x20 = this.genderChoice;
        x21 = MEM32(this.pirateName + 0x28);
        L_1D7FB94:
        if (x21 != 0) goto L_1D7FBA8;
        goto L_1D7FBAC;
        L_1D7FBA0:
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
        if (x20 != 0) goto L_1D7FB94;
        L_1D7FBA8:
        L_1D7FBAC:
        x0 = (x19 == 0 ? 1 : 0);
        goto L_1D7FBB8;
        L_1D7FBB4:
        x0 = 0;
        L_1D7FBB8:
        return x0;
        L_1D7FBC4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
