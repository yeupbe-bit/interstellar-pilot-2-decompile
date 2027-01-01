// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1701
// ============================================================================
private sealed class SaveGameModelExporter.<>c
{
    // ---- Fields ----
    public static readonly SaveGameModelExporter.<>c <>9; // 0x0
    public static Func<Faction, bool> <>9__26_0; // 0x8
    public static Func<ModelUnit, bool> <>9__27_2; // 0x10
    public static Func<Mission, bool> <>9__37_0; // 0x18
    public static Func<MissionObjective, ModelMissionObjective> <>9__38_1; // 0x20
    public static Func<Person, string> <>9__40_1; // 0x28
    public static Func<FactionBountyItem, bool> <>9__41_0; // 0x30
    public static Func<ModelSector, bool> <>9__43_1; // 0x38
    public static Func<ModelUnit, bool> <>9__43_3; // 0x40
    public static Func<CargoClass, ModelCargoClass> <>9__43_4; // 0x48
    public static Func<MissionSpec, bool> <>9__44_0; // 0x50
    public static Func<FleetOrder, bool> <>9__69_0; // 0x58
    public static Func<CargoClass, ModelCargoClass> <>9__71_1; // 0x60
    public static Func<CargoClass, ModelCargoClass> <>9__71_2; // 0x68
    public static Func<PassengerGroup, bool> <>9__78_0; // 0x70
    public static Func<Unit, bool> <>9__80_0; // 0x78
    public static Func<ModelUnit, bool> <>9__80_2; // 0x80
    public static Func<ModelSector, bool> <>9__80_4; // 0x88
    public static Func<ModelUnit, bool> <>9__80_6; // 0x90
    public static Func<Unit, bool> <>9__85_1; // 0x98
    public static Func<CargoFactoryItem, ModelComponentUnitFactoryItemData> <>9__86_0; // 0xA0
    public static Func<AIPatrolPathNodeBehaviour, ModelSectorPatrolPathNode> <>9__107_1; // 0xA8
    public static Func<AvatarProfile, byte> <>9__108_1; // 0xB0
    public static Func<KeyValuePair<UnitClass, int>, ModelUnitClass> <>9__128_0; // 0xB8
    public static Func<KeyValuePair<UnitClass, int>, int> <>9__128_1; // 0xC0
    public static Func<KeyValuePair<UnitClass, int>, ModelUnitClass> <>9__128_2; // 0xC8
    public static Func<KeyValuePair<UnitClass, int>, int> <>9__128_3; // 0xD0

    // ---- Methods ----

    // RVA: 0x2060900 Offset: 0x2060900
    private static void .cctor()
    {
        if ((*(0x3B0B653) & 1) != 0) {
            x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
            goto L_2060930;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
        *(0x3B0B653) = 1;
        x20 = &slot(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.<>c));
        L_2060930:
        il2cpp_helper_0xB0EBB0(MEM64(x20));
        if (x0 == 0) goto L_206096C;
        System.Object.ctor(x0);
        MEM64(MEM64(MEM64(x20) + 0xB8)) = x0;
        IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), x0); // tail call
        return;
        L_206096C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060970 Offset: 0x2060970
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2060978 Offset: 0x2060978
    internal bool <ExportFactionTransactions>b__26_0(Faction e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2060988;
        }
        return Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(e); // tail call
        L_2060988:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060990 Offset: 0x2060990
    internal bool <ExportPlayer>b__27_2(ModelUnit e)
    {
        return (e != 0 ? 1 : 0);
    }

    // RVA: 0x206099C Offset: 0x206099C
    internal bool <ExportMissions>b__37_0(Mission e)
    {
        if ((*(0x3B0B654) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_20609D0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0B654) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_20609D0:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20609E0;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_20609E0:
        return UnityEngine.Object.op_Inequality(e, 0); // tail call
    }

    // RVA: 0x20609F8 Offset: 0x20609F8
    internal ModelMissionObjective <ExportMission>b__38_1(MissionObjective e)
    {
        if ((*(0x3B0B655) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective));
            goto L_2060A2C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective));
        *(0x3B0B655) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective));
        L_2060A2C:
        il2cpp_helper_0xB0EBB0(MEM64(x21));
        if (x0 == 0) goto L_2060ACC;
        Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionObjective.ctor(x0);
        if (e == 0) goto L_2060ACC;
        MEM32(x0 + 0x10) = MEM32(e + 0x18);
        MEM64(x0 + 0x18) = MEM64(e + 0x30);
        IL2CPP_WRITE_BARRIER((x0 + 0x18), MEM64(e + 0x30));
        MEM64(x0 + 0x20) = MEM64(e + 0x20);
        IL2CPP_WRITE_BARRIER((x0 + 0x20), MEM64(e + 0x20));
        MEM8((x0 + 0x20) + 0x8) = MEM8(e + 0x28);
        MEM32((x0 + 0x20) + 0xC) = MEM32(e + 0x2C);
        t1 = UnityEngine.Component.get_gameObject(e);
        if (t1 == 0) {
            x0 = t1;
            goto L_2060ACC;
        }
        t2 = UnityEngine.GameObject.get_activeSelf(t1);
        MEM8(x0 + 0x30) = (t2 & 1);
        MEM8(x0 + 0x31) = MEM8(e + 0x48);
        MEM8(x0 + 0x33) = MEM8(e + 0x5C);
        MEM8(x0 + 0x32) = MEM8(e + 0x5D);
        return x0;
        L_2060ACC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060AD0 Offset: 0x2060AD0
    internal string <ExportFleetSpawner>b__40_1(Person e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2060AE0;
        }
        return UnityEngine.Object.get_name(e); // tail call
        L_2060AE0:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060AE8 Offset: 0x2060AE8
    internal bool <ExportBountyBoards>b__41_0(FactionBountyItem e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2060AF8;
        }
        return Pixelfactor.IP.Engine.Factions.Bounty.FactionBountyItem.get_IsValid(e); // tail call
        L_2060AF8:
        local_-10 = x30;
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060B00 Offset: 0x2060B00
    internal bool <ExportFactionAI>b__43_1(ModelSector e)
    {
        return (e != 0 ? 1 : 0);
    }

    // RVA: 0x2060B0C Offset: 0x2060B0C
    internal bool <ExportFactionAI>b__43_3(ModelUnit e)
    {
        return (e != 0 ? 1 : 0);
    }

    // RVA: 0x2060B18 Offset: 0x2060B18
    internal ModelCargoClass <ExportFactionAI>b__43_4(CargoClass e)
    {
        return Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelCargoClass(e); // tail call
    }

    // RVA: 0x2060B24 Offset: 0x2060B24
    internal bool <ExportJobs>b__44_0(MissionSpec e)
    {
        if ((*(0x3B0B656) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_2060B58;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0B656) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_2060B58:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2060B68;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_2060B68:
        return UnityEngine.Object.op_Inequality(e, 0); // tail call
    }

    // RVA: 0x2060B80 Offset: 0x2060B80
    internal bool <ExportFleetOrders>b__69_0(FleetOrder e)
    {
        if ((*(0x3B0B657) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_2060BB4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0B657) = 1;
        x21 = &slot(typeof(UnityEngine.Object));
        L_2060BB4:
        if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2060BC4;
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
        L_2060BC4:
        t1 = UnityEngine.Object.op_Inequality(e, 0);
        if ((t1 & 1) == 0) goto L_2060BF0;
        if (e == 0) {
            x0 = t1;
            goto L_2060C00;
        }
        return Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.get_IsValid(e); // tail call
        L_2060BF0:
        return 0;
        L_2060C00:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060C04 Offset: 0x2060C04
    internal ModelCargoClass <ExportFleetOrder>b__71_1(CargoClass e)
    {
        return Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelCargoClass(e); // tail call
    }

    // RVA: 0x2060C10 Offset: 0x2060C10
    internal ModelCargoClass <ExportFleetOrder>b__71_2(CargoClass e)
    {
        return Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelCargoClass(e); // tail call
    }

    // RVA: 0x2060C1C Offset: 0x2060C1C
    internal bool <ExportPassengerGroups>b__78_0(PassengerGroup e)
    {
        return (e != 0 ? 1 : 0);
    }

    // RVA: 0x2060C28 Offset: 0x2060C28
    internal bool <ExportFactionIntel>b__80_0(Unit e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2060C4C;
        }
        t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(e);
        return (t1 != 1 ? 1 : 0);
        L_2060C4C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060C50 Offset: 0x2060C50
    internal bool <ExportFactionIntel>b__80_2(ModelUnit e)
    {
        return (e != 0 ? 1 : 0);
    }

    // RVA: 0x2060C5C Offset: 0x2060C5C
    internal bool <ExportFactionIntel>b__80_4(ModelSector e)
    {
        return (e != 0 ? 1 : 0);
    }

    // RVA: 0x2060C68 Offset: 0x2060C68
    internal bool <ExportFactionIntel>b__80_6(ModelUnit e)
    {
        return (e != 0 ? 1 : 0);
    }

    // RVA: 0x2060C74 Offset: 0x2060C74
    internal bool <ExportUnitComponents>b__85_1(Unit unit)
    {
        if ((*(0x3B0B658) & 1) != 0) {
            x0 = this;
            x1 = unit;
            x19 = unit;
            goto L_2060CA0;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
        *(0x3B0B658) = 1;
        L_2060CA0:
        if (unit == 0) goto L_2060CD8;
        if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
            x19 = MEM64(unit + 0x88);
            goto L_2060CC0;
        }
        IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
        x19 = MEM64(unit + 0x88);
        L_2060CC0:
        return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        L_2060CD8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060CDC Offset: 0x2060CDC
    internal ModelComponentUnitFactoryItemData <ExportUnitComponentData>b__86_0(CargoFactoryItem x)
    {
        if ((*(0x3B0B659) & 1) != 0) {
            x1 = x;
            x19 = x;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryItemData));
            goto L_2060D10;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryItemData));
        *(0x3B0B659) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryItemData));
        L_2060D10:
        il2cpp_helper_0xB0EBB0(MEM64(x21));
        if (x0 == 0) goto L_2060D48;
        Pixelfactor.IP.SavedGames.V2.Model.ModelComponentUnitFactoryItemData.ctor(x0);
        if (x == 0) goto L_2060D48;
        MEM64(x0 + 0x10) = MEM64(x + 0x18);
        return x0;
        L_2060D48:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060D4C Offset: 0x2060D4C
    internal ModelSectorPatrolPathNode <GetPatrolPaths>b__107_1(AIPatrolPathNodeBehaviour node)
    {
        if ((*(0x3B0B65A) & 1) != 0) {
            x1 = node;
            x20 = node;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPathNode));
            goto L_2060D80;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPathNode));
        *(0x3B0B65A) = 1;
        x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPathNode));
        L_2060D80:
        il2cpp_helper_0xB0EBB0(MEM64(x21));
        if (x0 == 0) goto L_2060DD0;
        Pixelfactor.IP.SavedGames.V2.Model.ModelSectorPatrolPathNode.ctor(x0);
        if (node == 0) goto L_2060DD0;
        MEM32(x0 + 0x1C) = MEM32(node + 0x18);
        Pixelfactor.IP.Engine.AIPatrolPathNodeBehaviour.get_SectorPosition(node);
        Pixelfactor.IP.Engine.SaveGame.Extensions.ToVec3(0);
        MEM64(x0 + 0x10) = f0;
        MEM64(x0 + 0x18) = f1;
        MEM32(x0 + 0x18) = f2;
        return x0;
        L_2060DD0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060DD4 Offset: 0x2060DD4
    internal byte <ExportFaction>b__108_1(AvatarProfile e)
    {
        if (e == 0) {
            x0 = this;
            x1 = e;
            goto L_2060DE8;
        }
        return MEM32(e + 0x18);
        L_2060DE8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060DEC Offset: 0x2060DEC
    internal ModelUnitClass <ExportFactionStats>b__128_0(KeyValuePair<UnitClass, int> e)
    {
        if ((*(0x3B0B65B) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_2060E18;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<UnitClass, int>.get_Key()));
        *(0x3B0B65B) = 1;
        L_2060E18:
        if (e == 0) goto L_2060E2C;
        return MEM32(e + 0xC4);
        L_2060E2C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060E30 Offset: 0x2060E30
    internal int <ExportFactionStats>b__128_1(KeyValuePair<UnitClass, int> e)
    {
        if ((*(0x3B0B65C) & 1) != 0) {
            x19 = x2;
            goto L_2060E5C;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<UnitClass, int>.get_Value()));
        *(0x3B0B65C) = 1;
        x19 = x2;
        L_2060E5C:
        return x19;
    }

    // RVA: 0x2060E6C Offset: 0x2060E6C
    internal ModelUnitClass <ExportFactionStats>b__128_2(KeyValuePair<UnitClass, int> e)
    {
        if ((*(0x3B0B65D) & 1) != 0) {
            x0 = this;
            x1 = e;
            x19 = e;
            goto L_2060E98;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<UnitClass, int>.get_Key()));
        *(0x3B0B65D) = 1;
        L_2060E98:
        if (e == 0) goto L_2060EAC;
        return MEM32(e + 0xC4);
        L_2060EAC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060EB0 Offset: 0x2060EB0
    internal int <ExportFactionStats>b__128_3(KeyValuePair<UnitClass, int> e)
    {
        if ((*(0x3B0B65E) & 1) != 0) {
            x19 = x2;
            goto L_2060EDC;
        }
        IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<UnitClass, int>.get_Value()));
        *(0x3B0B65E) = 1;
        x19 = x2;
        L_2060EDC:
        return x19;
    }
}
