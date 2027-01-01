// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: (global)
// TypeDefIndex: 7751
// ============================================================================
private sealed class SaveGameWriter.<>c
{
    // ---- Fields ----
    public static readonly SaveGameWriter.<>c <>9; // 0x0
    public static Func<ModelDialog, bool> <>9__4_0; // 0x8
    public static Func<ModelUnit, bool> <>9__9_0; // 0x10
    public static Func<ModelPerson, bool> <>9__21_0; // 0x18
    public static Func<ModelUnit, bool> <>9__23_0; // 0x20
    public static Func<ModelUnit, bool> <>9__24_0; // 0x28
    public static Func<ModelUnit, bool> <>9__25_0; // 0x30
    public static Func<ModelUnit, bool> <>9__26_0; // 0x38
    public static Func<ModelUnit, bool> <>9__27_0; // 0x40
    public static Func<ModelUnit, bool> <>9__28_0; // 0x48
    public static Func<ModelUnit, bool> <>9__29_0; // 0x50
    public static Func<ModelUnit, bool> <>9__30_0; // 0x58
    public static Func<ModelSector, bool> <>9__31_0; // 0x60
    public static Func<ModelFleet, bool> <>9__33_0; // 0x68
    public static Func<ModelUnit, bool> <>9__35_0; // 0x70
    public static Func<ModelUnit, bool> <>9__36_0; // 0x78
    public static Func<ModelUnit, bool> <>9__37_0; // 0x80
    public static Func<ModelFaction, bool> <>9__42_0; // 0x88
    public static Func<ModelFaction, bool> <>9__51_0; // 0x90
    public static Func<ModelFaction, bool> <>9__52_0; // 0x98
    public static Func<ModelUnit, IEnumerable<ModelJob>> <>9__56_0; // 0xA0
    public static Func<ModelFaction, bool> <>9__57_0; // 0xA8
    public static Func<ModelPerson, bool> <>9__58_0; // 0xB0
    public static Func<ModelFleet, bool> <>9__64_0; // 0xB8
    public static Func<ModelFleet, bool> <>9__65_0; // 0xC0
    public static Func<ModelUnit, bool> <>9__69_0; // 0xC8
    public static Func<ModelUnit, bool> <>9__71_0; // 0xD0
    public static Func<ModelUnit, IEnumerable<ModelPassengerGroup>> <>9__73_0; // 0xD8
    public static Func<ModelFaction, bool> <>9__75_0; // 0xE0
    public static Func<ModelUnit, bool> <>9__77_0; // 0xE8
    public static Func<ModelUnit, bool> <>9__79_0; // 0xF0
    public static Func<ModelUnit, bool> <>9__81_0; // 0xF8
    public static Func<ModelUnit, bool> <>9__83_0; // 0x100
    public static Func<ModelUnit, bool> <>9__85_0; // 0x108
    public static Func<ModelUnit, bool> <>9__87_0; // 0x110
    public static Func<ModelUnit, bool> <>9__88_0; // 0x118
    public static Func<ModelUnit, bool> <>9__89_0; // 0x120
    public static Func<ModelUnit, bool> <>9__90_0; // 0x128
    public static Func<ModelUnit, bool> <>9__91_0; // 0x130
    public static Func<ModelUnit, bool> <>9__92_0; // 0x138
    public static Func<ModelUnit, IEnumerable<ModelComponentUnitModDataItem>> <>9__92_1; // 0x140
    public static Func<ModelUnit, bool> <>9__93_0; // 0x148
    public static Func<ModelUnit, bool> <>9__97_0; // 0x150
    public static Func<ModelFaction, bool> <>9__106_0; // 0x158
    public static Func<ModelFaction, bool> <>9__109_0; // 0x160
    public static Func<ModelFaction, bool> <>9__110_0; // 0x168
    public static Func<ModelFaction, bool> <>9__113_0; // 0x170
    public static Func<ModelFaction, <>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>> <>9__113_1; // 0x178
    public static Func<<>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>, IEnumerable<ModelFactionOpinionDataItem>> <>9__113_2; // 0x180
    public static Func<KeyValuePair<ModelUnitClass, int>, bool> <>9__117_0; // 0x188
    public static Func<KeyValuePair<ModelUnitClass, int>, bool> <>9__117_1; // 0x190

    // ---- Methods ----

    // RVA: 0x1D96FF8 Offset: 0x1D96FF8
    private static void .cctor()
    {
        if ((*(0x3B09E09) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
            goto L_1D97028;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
        *(0x3B09E09) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c));
        L_1D97028:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_1D97064;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_1D97064:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97068 Offset: 0x1D97068
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x1D97070 Offset: 0x1D97070
    internal bool <WriteDialogOwners>b__4_0(ModelDialog e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D9708C;
        }
        return (MEM64(e + 0x30) != 0 ? 1 : 0);
        L_1D9708C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97090 Offset: 0x1D97090
    internal bool <WriteReadCustomUnitClasses>b__9_0(ModelUnit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D970B4;
        }
        t1 = System.String.IsNullOrWhiteSpace(MEM64(e + 0xC8));
        return ((-t1) & 1);
        L_1D970B4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D970B8 Offset: 0x1D970B8
    internal bool <WritePersonCustomTitles>b__21_0(ModelPerson e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D970DC;
        }
        t1 = System.String.IsNullOrWhiteSpace(MEM64(e + 0x40));
        return ((-t1) & 1);
        L_1D970DC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D970E0 Offset: 0x1D970E0
    internal bool <WriteUnitCargoCapacity>b__23_0(ModelUnit e)
    {
        if ((*(0x3B09E0A) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D9710C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
        *(0x3B09E0A) = 1;
        L_1D9710C:
        if (e == 0) goto L_1D97138;
        if (MEM64(e + 0x80) == 0) goto L_1D97128;
        x0 = (MEM8(MEM64(e + 0x80) + 0x28) != 0 ? 1 : 0);
        goto L_1D9712C;
        L_1D97128:
        x0 = 0;
        L_1D9712C:
        return x0;
        L_1D97138:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D9713C Offset: 0x1D9713C
    internal bool <WriteUnitScanRange>b__24_0(ModelUnit e)
    {
        if ((*(0x3B09E0B) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D97168;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
        *(0x3B09E0B) = 1;
        L_1D97168:
        if (e == 0) goto L_1D97194;
        if (MEM64(e + 0x80) == 0) goto L_1D97184;
        x0 = (MEM8(MEM64(e + 0x80) + 0x40) != 0 ? 1 : 0);
        goto L_1D97188;
        L_1D97184:
        x0 = 0;
        L_1D97188:
        return x0;
        L_1D97194:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97198 Offset: 0x1D97198
    internal bool <WriteInvulnerableUnits>b__25_0(ModelUnit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D971AC;
        }
        return MEM8(e + 0x90);
        L_1D971AC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D971B0 Offset: 0x1D971B0
    internal bool <WriteNoDestructionUnits>b__26_0(ModelUnit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D971C4;
        }
        return MEM8(e + 0x91);
        L_1D971C4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D971C8 Offset: 0x1D971C8
    internal bool <WriteUnitMass>b__27_0(ModelUnit e)
    {
        if ((*(0x3B09E0C) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D971F4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
        *(0x3B09E0C) = 1;
        L_1D971F4:
        if (e == 0) goto L_1D97210;
        return (MEM8(e + 0xC0) != 0 ? 1 : 0);
        L_1D97210:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97214 Offset: 0x1D97214
    internal bool <WriteUnitTurnRates>b__28_0(ModelUnit e)
    {
        if ((*(0x3B09E0D) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D97240;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
        *(0x3B09E0D) = 1;
        L_1D97240:
        if (e == 0) goto L_1D9727C;
        if (MEM64(e + 0x80) == 0) goto L_1D9725C;
        if (MEM8(MEM64(e + 0x80) + 0x30) == 0) {
            x8 = MEM64(e + 0x80);
            goto L_1D97264;
        }
        x0 = 1;
        goto L_1D97270;
        L_1D9725C:
        x0 = 0;
        goto L_1D97270;
        L_1D97264:
        x0 = (MEM8(x8 + 0x38) != 0 ? 1 : 0);
        L_1D97270:
        return x0;
        L_1D9727C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97280 Offset: 0x1D97280
    internal bool <WriteUnitsUnderConstruction>b__29_0(ModelUnit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D972AC;
        }
        if (MEM64(e + 0x80) == 0) goto L_1D972A0;
        x0 = (MEM32(MEM64(e + 0x80) + 0x50) != 0 ? 1 : 0);
        goto L_1D972A4;
        L_1D972A0:
        x0 = 0;
        L_1D972A4:
        return x0;
        L_1D972AC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D972B0 Offset: 0x1D972B0
    internal bool <WriteUnitTotalDamageReceived>b__30_0(ModelUnit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D972DC;
        }
        if (MEM64(e + 0x88) == 0) goto L_1D972D0;
        x0 = (MEM32(e + 0x94) > 0 ? 1 : 0);
        goto L_1D972D4;
        L_1D972D0:
        x0 = 0;
        L_1D972D4:
        return x0;
        L_1D972DC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D972E0 Offset: 0x1D972E0
    internal bool <WriteCustomSectorAppearances>b__31_0(ModelSector e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D972FC;
        }
        return (MEM64(e + 0x88) != 0 ? 1 : 0);
        L_1D972FC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97300 Offset: 0x1D97300
    internal bool <WritePlayerFleetSettings>b__33_0(ModelFleet e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D9732C;
        }
        if (MEM64(e + 0x60) == 0) goto L_1D97320;
        x0 = (MEM64(MEM64(e + 0x60) + 0x38) != 0 ? 1 : 0);
        goto L_1D97324;
        L_1D97320:
        x0 = 0;
        L_1D97324:
        return x0;
        L_1D9732C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97330 Offset: 0x1D97330
    internal bool <WriteUnitCaptureCooldownTimes>b__35_0(ModelUnit e)
    {
        if ((*(0x3B09E0E) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D9735C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>.get_HasValue()));
        *(0x3B09E0E) = 1;
        L_1D9735C:
        if (e == 0) goto L_1D97388;
        if (MEM64(e + 0x80) == 0) goto L_1D97378;
        x0 = (MEM8(MEM64(e + 0x80) + 0x10) != 0 ? 1 : 0);
        goto L_1D9737C;
        L_1D97378:
        x0 = 0;
        L_1D9737C:
        return x0;
        L_1D97388:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D9738C Offset: 0x1D9738C
    internal bool <WriteAutoTurretModuleData>b__36_0(ModelUnit e)
    {
        if ((*(0x3B09E0F) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D973B8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<AutoTurretFireMode>.get_HasValue()));
        *(0x3B09E0F) = 1;
        L_1D973B8:
        if (e == 0) goto L_1D973E4;
        if (MEM64(e + 0x80) == 0) goto L_1D973D4;
        x0 = (MEM8(MEM64(e + 0x80) + 0xBC) != 0 ? 1 : 0);
        goto L_1D973D8;
        L_1D973D4:
        x0 = 0;
        L_1D973D8:
        return x0;
        L_1D973E4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D973E8 Offset: 0x1D973E8
    internal bool <WriteUnitRadii>b__37_0(ModelUnit e)
    {
        if ((*(0x3B09E10) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D97414;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
        *(0x3B09E10) = 1;
        L_1D97414:
        if (e == 0) goto L_1D97430;
        return (MEM8(e + 0xB8) != 0 ? 1 : 0);
        L_1D97430:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97434 Offset: 0x1D97434
    internal bool <WriteAllFactionTransactions>b__42_0(ModelFaction e)
    {
        if ((*(0x3B09E11) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D97460;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionTransaction>.get_Count()));
        *(0x3B09E11) = 1;
        L_1D97460:
        if (e == 0) goto L_1D9748C;
        if (MEM64(e + 0xF0) == 0) goto L_1D9747C;
        x0 = (MEM32(MEM64(e + 0xF0) + 0x18) > 0 ? 1 : 0);
        goto L_1D97480;
        L_1D9747C:
        x0 = 0;
        L_1D97480:
        return x0;
        L_1D9748C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97490 Offset: 0x1D97490
    internal bool <WriteFactionMercenaryData>b__51_0(ModelFaction e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D974BC;
        }
        if (MEM64(e + 0xE0) == 0) goto L_1D974B0;
        x0 = (MEM64(MEM64(e + 0xE0) + 0x50) != 0 ? 1 : 0);
        goto L_1D974B4;
        L_1D974B0:
        x0 = 0;
        L_1D974B4:
        return x0;
        L_1D974BC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D974C0 Offset: 0x1D974C0
    internal bool <WriteFactionAIExcludedUnits>b__52_0(ModelFaction e)
    {
        if ((*(0x3B09E12) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D974EC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnit>.get_Count()));
        *(0x3B09E12) = 1;
        L_1D974EC:
        if (e == 0) goto L_1D97520;
        if (MEM64(e + 0xE0) == 0) goto L_1D97510;
        if (MEM64(MEM64(e + 0xE0) + 0x48) == 0) goto L_1D97510;
        x0 = (MEM32(MEM64(MEM64(e + 0xE0) + 0x48) + 0x18) > 0 ? 1 : 0);
        goto L_1D97514;
        L_1D97510:
        x0 = 0;
        L_1D97514:
        return x0;
        L_1D97520:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97524 Offset: 0x1D97524
    internal IEnumerable<ModelJob> <WriteJobs>b__56_0(ModelUnit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D97538;
        }
        return MEM64(e + 0xA8);
        L_1D97538:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D9753C Offset: 0x1D9753C
    internal bool <WriteFactionLeaders>b__57_0(ModelFaction e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D97558;
        }
        return (MEM64(e + 0xD8) != 0 ? 1 : 0);
        L_1D97558:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D9755C Offset: 0x1D9755C
    internal bool <WriteNpcPilots>b__58_0(ModelPerson e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D97578;
        }
        return (MEM64(e + 0x78) != 0 ? 1 : 0);
        L_1D97578:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D9757C Offset: 0x1D9757C
    internal bool <WriteNamedFleets>b__64_0(ModelFleet e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D975A0;
        }
        t1 = System.String.IsNullOrWhiteSpace(MEM64(e + 0x18));
        return ((-t1) & 1);
        L_1D975A0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D975A4 Offset: 0x1D975A4
    internal bool <WriteFleetOrders>b__65_0(ModelFleet e)
    {
        if ((*(0x3B09E13) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D975D0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Count()));
        *(0x3B09E13) = 1;
        L_1D975D0:
        if (e == 0) goto L_1D975FC;
        if (MEM64(e + 0x68) == 0) goto L_1D975FC;
        if (MEM64(MEM64(e + 0x68) + 0x10) == 0) goto L_1D975FC;
        return (MEM32(MEM64(MEM64(e + 0x68) + 0x10) + 0x18) > 0 ? 1 : 0);
        L_1D975FC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97600 Offset: 0x1D97600
    internal bool <WriteHangars>b__69_0(ModelUnit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D9762C;
        }
        if (MEM64(e + 0x80) == 0) goto L_1D97620;
        x0 = (MEM64(MEM64(e + 0x80) + 0xA0) != 0 ? 1 : 0);
        goto L_1D97624;
        L_1D97620:
        x0 = 0;
        L_1D97624:
        return x0;
        L_1D9762C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97630 Offset: 0x1D97630
    internal bool <WriteWormholes>b__71_0(ModelUnit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D9764C;
        }
        return (MEM64(e + 0xA0) != 0 ? 1 : 0);
        L_1D9764C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97650 Offset: 0x1D97650
    internal IEnumerable<ModelPassengerGroup> <WritePassengerGroups>b__73_0(ModelUnit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D97664;
        }
        return MEM64(e + 0x98);
        L_1D97664:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97668 Offset: 0x1D97668
    internal bool <WriteAllFactionIntel>b__75_0(ModelFaction e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D97684;
        }
        return (MEM64(e + 0xB8) != 0 ? 1 : 0);
        L_1D97684:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97688 Offset: 0x1D97688
    internal bool <WriteAllUnitHealthDatas>b__77_0(ModelUnit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D976A4;
        }
        return (MEM64(e + 0x88) != 0 ? 1 : 0);
        L_1D976A4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D976A8 Offset: 0x1D976A8
    internal bool <WriteActiveUnits>b__79_0(ModelUnit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D976C4;
        }
        return (MEM64(e + 0xB0) != 0 ? 1 : 0);
        L_1D976C4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D976C8 Offset: 0x1D976C8
    internal bool <WriteAllUnitComponentHealthData>b__81_0(ModelUnit e)
    {
        if ((*(0x3B09E14) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D97718;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitComponentHealthDataItem>.get_Count()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.GetValueOrDefault()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
        *(0x3B09E14) = 1;
        L_1D97718:
        if (e == 0) goto L_1D97780;
        if (MEM64(e + 0x80) == 0) goto L_1D97770;
        if (MEM64(MEM64(e + 0x80) + 0x98) == 0) {
            x8 = MEM64(MEM64(e + 0x80) + 0x98);
            goto L_1D97754;
        }
        if (MEM64(MEM64(MEM64(e + 0x80) + 0x98) + 0x10) == 0) goto L_1D97780;
        local_8 = 0;
        System.Nullable<int>.ctor((sp + 8), MEM32(MEM64(MEM64(MEM64(e + 0x80) + 0x98) + 0x10) + 0x18));
        x8 = 0;
        L_1D97754:
        x0 = (((x8 & 0xff) != 0 ? 1 : 0) & ((x8 >> 32) > 0 ? 1 : 0));
        goto L_1D97774;
        L_1D97770:
        x0 = 0;
        L_1D97774:
        return x0;
        L_1D97780:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97784 Offset: 0x1D97784
    internal bool <WriteAllShieldHealthData>b__83_0(ModelUnit e)
    {
        if ((*(0x3B09E15) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D977D4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitShieldHealthDataItem>.get_Count()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.GetValueOrDefault()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
        *(0x3B09E15) = 1;
        L_1D977D4:
        if (e == 0) goto L_1D9783C;
        if (MEM64(e + 0x80) == 0) goto L_1D9782C;
        if (MEM64(MEM64(e + 0x80) + 0x90) == 0) {
            x8 = MEM64(MEM64(e + 0x80) + 0x90);
            goto L_1D97810;
        }
        if (MEM64(MEM64(MEM64(e + 0x80) + 0x90) + 0x10) == 0) goto L_1D9783C;
        local_8 = 0;
        System.Nullable<int>.ctor((sp + 8), MEM32(MEM64(MEM64(MEM64(e + 0x80) + 0x90) + 0x10) + 0x18));
        x8 = 0;
        L_1D97810:
        x0 = (((x8 & 0xff) != 0 ? 1 : 0) & ((x8 >> 32) > 0 ? 1 : 0));
        goto L_1D97830;
        L_1D9782C:
        x0 = 0;
        L_1D97830:
        return x0;
        L_1D9783C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97840 Offset: 0x1D97840
    internal bool <WriteComponentUnitCargo>b__85_0(ModelUnit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D9786C;
        }
        if (MEM64(e + 0x80) == 0) goto L_1D97860;
        x0 = (MEM64(MEM64(e + 0x80) + 0x88) != 0 ? 1 : 0);
        goto L_1D97864;
        L_1D97860:
        x0 = 0;
        L_1D97864:
        return x0;
        L_1D9786C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97870 Offset: 0x1D97870
    internal bool <WriteUnitEngineThrottles>b__87_0(ModelUnit e)
    {
        if ((*(0x3B09E16) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D9789C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
        *(0x3B09E16) = 1;
        L_1D9789C:
        if (e == 0) goto L_1D978C8;
        if (MEM64(e + 0x80) == 0) goto L_1D978B8;
        x0 = (MEM8(MEM64(e + 0x80) + 0x80) != 0 ? 1 : 0);
        goto L_1D978BC;
        L_1D978B8:
        x0 = 0;
        L_1D978BC:
        return x0;
        L_1D978C8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D978CC Offset: 0x1D978CC
    internal bool <WritePoweredDownComponents>b__88_0(ModelUnit e)
    {
        if ((*(0x3B09E17) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D978F8;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.get_Count()));
        *(0x3B09E17) = 1;
        L_1D978F8:
        if (e == 0) goto L_1D9792C;
        if (MEM64(e + 0x80) == 0) goto L_1D9791C;
        if (MEM64(MEM64(e + 0x80) + 0x70) == 0) goto L_1D9791C;
        x0 = (MEM32(MEM64(MEM64(e + 0x80) + 0x70) + 0x18) > 0 ? 1 : 0);
        goto L_1D97920;
        L_1D9791C:
        x0 = 0;
        L_1D97920:
        return x0;
        L_1D9792C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97930 Offset: 0x1D97930
    internal bool <WriteAutoFireComponents>b__89_0(ModelUnit e)
    {
        if ((*(0x3B09E18) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D9795C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.get_Count()));
        *(0x3B09E18) = 1;
        L_1D9795C:
        if (e == 0) goto L_1D97990;
        if (MEM64(e + 0x80) == 0) goto L_1D97980;
        if (MEM64(MEM64(e + 0x80) + 0x78) == 0) goto L_1D97980;
        x0 = (MEM32(MEM64(MEM64(e + 0x80) + 0x78) + 0x18) > 0 ? 1 : 0);
        goto L_1D97984;
        L_1D97980:
        x0 = 0;
        L_1D97984:
        return x0;
        L_1D97990:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97994 Offset: 0x1D97994
    internal bool <WriteCloakedUnits>b__90_0(ModelUnit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D979C0;
        }
        if (MEM64(e + 0x80) == 0) goto L_1D979B4;
        x0 = (MEM8(MEM64(e + 0x80) + 0x68) != 0 ? 1 : 0);
        goto L_1D979B8;
        L_1D979B4:
        x0 = 0;
        L_1D979B8:
        return x0;
        L_1D979C0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D979C4 Offset: 0x1D979C4
    internal bool <WriteUnitCapacitorCharges>b__91_0(ModelUnit e)
    {
        if ((*(0x3B09E19) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D979F0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
        *(0x3B09E19) = 1;
        L_1D979F0:
        if (e == 0) goto L_1D97A1C;
        if (MEM64(e + 0x80) == 0) goto L_1D97A0C;
        x0 = (MEM8(MEM64(e + 0x80) + 0x60) != 0 ? 1 : 0);
        goto L_1D97A10;
        L_1D97A0C:
        x0 = 0;
        L_1D97A10:
        return x0;
        L_1D97A1C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97A20 Offset: 0x1D97A20
    internal bool <WriteModdedComponents>b__92_0(ModelUnit e)
    {
        if ((*(0x3B09E1A) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D97A70;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelComponentUnitModDataItem>.get_Count()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.GetValueOrDefault()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
        *(0x3B09E1A) = 1;
        L_1D97A70:
        if (e == 0) goto L_1D97AD8;
        if (MEM64(e + 0x80) == 0) goto L_1D97AC8;
        if (MEM64(MEM64(e + 0x80) + 0x58) == 0) {
            x8 = MEM64(MEM64(e + 0x80) + 0x58);
            goto L_1D97AAC;
        }
        if (MEM64(MEM64(MEM64(e + 0x80) + 0x58) + 0x10) == 0) goto L_1D97AD8;
        local_8 = 0;
        System.Nullable<int>.ctor((sp + 8), MEM32(MEM64(MEM64(MEM64(e + 0x80) + 0x58) + 0x10) + 0x18));
        x8 = 0;
        L_1D97AAC:
        x0 = (((x8 & 0xff) != 0 ? 1 : 0) & ((x8 >> 32) > 0 ? 1 : 0));
        goto L_1D97ACC;
        L_1D97AC8:
        x0 = 0;
        L_1D97ACC:
        return x0;
        L_1D97AD8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97ADC Offset: 0x1D97ADC
    internal IEnumerable<ModelComponentUnitModDataItem> <WriteModdedComponents>b__92_1(ModelUnit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D97B00;
        }
        if (MEM64(e + 0x80) == 0) goto L_1D97B00;
        if (MEM64(MEM64(e + 0x80) + 0x58) == 0) goto L_1D97B00;
        return MEM64(MEM64(MEM64(e + 0x80) + 0x58) + 0x10);
        L_1D97B00:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97B04 Offset: 0x1D97B04
    internal bool <WriteAllComponentUnits>b__93_0(ModelUnit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D97B20;
        }
        return (MEM64(e + 0x80) != 0 ? 1 : 0);
        L_1D97B20:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97B24 Offset: 0x1D97B24
    internal bool <WriteNamedUnits>b__97_0(ModelUnit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_1D97B48;
        }
        t1 = System.String.IsNullOrWhiteSpace(MEM64(e + 0x70));
        return ((-t1) & 1);
        L_1D97B48:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97B4C Offset: 0x1D97B4C
    internal bool <WriteFactionAvatarProfiles>b__106_0(ModelFaction e)
    {
        if ((*(0x3B09E1B) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D97B78;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<byte>.get_Count()));
        *(0x3B09E1B) = 1;
        L_1D97B78:
        if (e == 0) goto L_1D97BA4;
        if (MEM64(e + 0x100) == 0) goto L_1D97B94;
        x0 = (MEM32(MEM64(e + 0x100) + 0x18) > 0 ? 1 : 0);
        goto L_1D97B98;
        L_1D97B94:
        x0 = 0;
        L_1D97B98:
        return x0;
        L_1D97BA4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97BA8 Offset: 0x1D97BA8
    internal bool <WriteAllFactionRelations>b__109_0(ModelFaction e)
    {
        if ((*(0x3B09E1C) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D97BD4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionRelationDataItem>.get_Count()));
        *(0x3B09E1C) = 1;
        L_1D97BD4:
        if (e == 0) goto L_1D97C08;
        if (MEM64(e + 0xC0) == 0) goto L_1D97BF8;
        if (MEM64(MEM64(e + 0xC0) + 0x10) == 0) goto L_1D97C08;
        x0 = (MEM32(MEM64(MEM64(e + 0xC0) + 0x10) + 0x18) > 0 ? 1 : 0);
        goto L_1D97BFC;
        L_1D97BF8:
        x0 = 0;
        L_1D97BFC:
        return x0;
        L_1D97C08:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97C0C Offset: 0x1D97C0C
    internal bool <WriteFactionRecentDamageReceived>b__110_0(ModelFaction e)
    {
        if ((*(0x3B09E1D) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D97C38;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionRecentDamageItem>.get_Count()));
        *(0x3B09E1D) = 1;
        L_1D97C38:
        if (e == 0) goto L_1D97C64;
        if (MEM64(e + 0xC8) == 0) goto L_1D97C54;
        x0 = (MEM32(MEM64(e + 0xC8) + 0x18) > 0 ? 1 : 0);
        goto L_1D97C58;
        L_1D97C54:
        x0 = 0;
        L_1D97C58:
        return x0;
        L_1D97C64:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97C68 Offset: 0x1D97C68
    internal bool <WriteAllFactionOpinions>b__113_0(ModelFaction e)
    {
        if ((*(0x3B09E1E) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D97C94;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFactionOpinionDataItem>.get_Count()));
        *(0x3B09E1E) = 1;
        L_1D97C94:
        if (e == 0) goto L_1D97CC8;
        if (MEM64(e + 0xD0) == 0) goto L_1D97CB8;
        if (MEM64(MEM64(e + 0xD0) + 0x10) == 0) goto L_1D97CC8;
        x0 = (MEM32(MEM64(MEM64(e + 0xD0) + 0x10) + 0x18) > 0 ? 1 : 0);
        goto L_1D97CBC;
        L_1D97CB8:
        x0 = 0;
        L_1D97CBC:
        return x0;
        L_1D97CC8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97CCC Offset: 0x1D97CCC
    internal <>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>> <WriteAllFactionOpinions>b__113_1(ModelFaction e)
    {
        if ((*(0x3B09E1F) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c__DisplayClass113_0));
            goto L_1D97D50;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ModelFactionOpinionDataItem>()));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ModelFactionOpinionDataItem>()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ModelFactionOpinionDataItem, bool>));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c__DisplayClass113_0.<WriteAllFactionOpinions>b__3()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c__DisplayClass113_0));
        IL2CPP_RUNTIME_CLASS_INIT(methodof(<>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>..ctor()));
        IL2CPP_RUNTIME_CLASS_INIT(typeof(<>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>));
        *(0x3B09E1F) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c__DisplayClass113_0));
        L_1D97D50:
        il2cpp_helper_0xB0EBB0(MEM64(x21));
        if (x0 == 0) goto L_1D97E38;
        System.Object.ctor(x0);
        MEM64(x0 + 0x10) = e;
        IL2CPP_WRITE_BARRIER((x0 + 0x10), e);
        if (MEM64((x0 + 0x10)) == 0) goto L_1D97E38;
        if (MEM64(MEM64((x0 + 0x10)) + 0xD0) == 0) goto L_1D97E38;
        il2cpp_helper_0xB0EBB0(typeof(System.Func<ModelFactionOpinionDataItem, bool>));
        if (x0 == 0) goto L_1D97E38;
        System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.SaveGameWriter.<>c__DisplayClass113_0.<WriteAllFactionOpinions>b__3()));
        t1 = System.Linq.Enumerable.Where<object>(MEM64(MEM64(MEM64((x0 + 0x10)) + 0xD0) + 0x10), x0);
        t2 = System.Linq.Enumerable.ToList<object>(t1);
        il2cpp_helper_0xB0EBB0(typeof(<>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>));
        if (x0 == 0) goto L_1D97E38;
        <>f__AnonymousType0<object, object>.ctor(x0, MEM64((x0 + 0x10)), t2);
        return x0;
        L_1D97E38:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97E44 Offset: 0x1D97E44
    internal IEnumerable<ModelFactionOpinionDataItem> <WriteAllFactionOpinions>b__113_2(<>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>> e)
    {
        if ((*(0x3B09E20) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_1D97E70;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(<>f__AnonymousType0<ModelFaction, List<ModelFactionOpinionDataItem>>.get_Items()));
        *(0x3B09E20) = 1;
        L_1D97E70:
        if (e == 0) goto L_1D97E84;
        return MEM64(e + 0x18);
        L_1D97E84:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x1D97E88 Offset: 0x1D97E88
    internal bool <WriteFactionStats>b__117_0(KeyValuePair<ModelUnitClass, int> e)
    {
        if ((*(0x3B09E21) & 1) != 0) {
            x19 = (e >> 32);
            goto L_1D97EB4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<ModelUnitClass, int>.get_Value()));
        *(0x3B09E21) = 1;
        x19 = (e >> 32);
        L_1D97EB4:
        return (x19 > 0 ? 1 : 0);
    }

    // RVA: 0x1D97EC8 Offset: 0x1D97EC8
    internal bool <WriteFactionStats>b__117_1(KeyValuePair<ModelUnitClass, int> e)
    {
        if ((*(0x3B09E22) & 1) != 0) {
            x19 = (e >> 32);
            goto L_1D97EF4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<ModelUnitClass, int>.get_Value()));
        *(0x3B09E22) = 1;
        x19 = (e >> 32);
        L_1D97EF4:
        return (x19 > 0 ? 1 : 0);
    }
}
