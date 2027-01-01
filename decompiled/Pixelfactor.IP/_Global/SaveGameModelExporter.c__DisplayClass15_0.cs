// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1700
// ============================================================================
private sealed class SaveGameModelExporter.<>c__DisplayClass15_0
{
    // ---- Fields ----
    public SaveGameModelExporter <>4__this; // 0x10
    public EngineASX engine; // 0x18

    // ---- Methods ----

    // RVA: 0x20604F0 Offset: 0x20604F0
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x20604F8 Offset: 0x20604F8
    internal void <Export>b__0()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_2060510;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportSectors(this.<>4__this); // tail call
        return;
        L_2060510:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060514 Offset: 0x2060514
    internal void <Export>b__1()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_206052C;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFactions(this.<>4__this); // tail call
        return;
        L_206052C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060530 Offset: 0x2060530
    internal void <Export>b__2()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_2060548;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportPatrolPaths(this.<>4__this); // tail call
        return;
        L_2060548:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x206054C Offset: 0x206054C
    internal void <Export>b__3()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_2060564;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFactionRelations(this.<>4__this); // tail call
        return;
        L_2060564:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060568 Offset: 0x2060568
    internal void <Export>b__4()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_2060580;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFactionOpinions(this.<>4__this); // tail call
        return;
        L_2060580:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060584 Offset: 0x2060584
    internal void <Export>b__5()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_206059C;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportUnits(this.<>4__this); // tail call
        return;
        L_206059C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20605A0 Offset: 0x20605A0
    internal void <Export>b__6()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_20605B8;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportUnitComponents(this.<>4__this); // tail call
        return;
        L_20605B8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20605BC Offset: 0x20605BC
    internal void <Export>b__7()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_20605D4;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFactionIntel(this.<>4__this); // tail call
        return;
        L_20605D4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20605D8 Offset: 0x20605D8
    internal void <Export>b__8()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_20605F0;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportPassengerGroups(this.<>4__this); // tail call
        return;
        L_20605F0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20605F4 Offset: 0x20605F4
    internal void <Export>b__9()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_206060C;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportWormholes(this.<>4__this); // tail call
        return;
        L_206060C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060610 Offset: 0x2060610
    internal void <Export>b__10()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_2060628;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportDockedUnits(this.<>4__this); // tail call
        return;
        L_2060628:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x206062C Offset: 0x206062C
    internal void <Export>b__11()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_2060644;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFleets(this.<>4__this); // tail call
        return;
        L_2060644:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060648 Offset: 0x2060648
    internal void <Export>b__12()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_2060674;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportDialog(this.<>4__this);
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_2060674;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportDialogOptionStageLinks(this.<>4__this); // tail call
        return;
        L_2060674:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060678 Offset: 0x2060678
    internal void <Export>b__13()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_2060690;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportPeople(this.<>4__this); // tail call
        return;
        L_2060690:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060694 Offset: 0x2060694
    internal void <Export>b__14()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_20606AC;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportDialogOwners(this.<>4__this); // tail call
        return;
        L_20606AC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20606B0 Offset: 0x20606B0
    internal void <Export>b__15()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_20606C8;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFleetOrders(this.<>4__this); // tail call
        return;
        L_20606C8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20606CC Offset: 0x20606CC
    internal void <Export>b__16()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_20606E4;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportJobs(this.<>4__this); // tail call
        return;
        L_20606E4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20606E8 Offset: 0x20606E8
    internal void <Export>b__17()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_2060700;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFactionAIs(this.<>4__this); // tail call
        return;
        L_2060700:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060704 Offset: 0x2060704
    internal void <Export>b__18()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_206071C;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportBountyBoards(this.<>4__this); // tail call
        return;
        L_206071C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060720 Offset: 0x2060720
    internal void <Export>b__19()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_2060738;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFleetSpawners(this.<>4__this); // tail call
        return;
        L_2060738:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x206073C Offset: 0x206073C
    internal void <Export>b__20()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_2060754;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportMissions(this.<>4__this); // tail call
        return;
        L_2060754:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060758 Offset: 0x2060758
    internal void <Export>b__21()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_2060798;
        }
        if (this.engine == 0) {
            x0 = this.<>4__this;
            goto L_2060798;
        }
        t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportPlayer(this.<>4__this, MEM64(this.engine + 0x4B0));
        if (MEM64(this.<>4__this + 0x10) == 0) {
            x0 = t1;
            goto L_2060798;
        }
        MEM64(MEM64(this.<>4__this + 0x10) + 0x58) = t1;
        IL2CPP_WRITE_BARRIER((MEM64(this.<>4__this + 0x10) + 0x58), t1); // tail call
        return;
        L_2060798:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x206079C Offset: 0x206079C
    internal void <Export>b__22()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_20607B4;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFactionTransactions(this.<>4__this); // tail call
        return;
        L_20607B4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20607B8 Offset: 0x20607B8
    internal void <Export>b__23()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_20607E8;
        }
        t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportScenarioData(this.<>4__this);
        if (MEM64(this.<>4__this + 0x10) == 0) {
            x0 = t1;
            goto L_20607E8;
        }
        MEM64(MEM64(this.<>4__this + 0x10) + 0x70) = t1;
        IL2CPP_WRITE_BARRIER((MEM64(this.<>4__this + 0x10) + 0x70), t1); // tail call
        return;
        L_20607E8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20607EC Offset: 0x20607EC
    internal void <Export>b__24()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_2060804;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportMoons(this.<>4__this); // tail call
        return;
        L_2060804:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060808 Offset: 0x2060808
    internal void <Export>b__25()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_2060820;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportSeedOptions(this.<>4__this); // tail call
        return;
        L_2060820:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060824 Offset: 0x2060824
    internal void <Export>b__26()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_206083C;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportTriggerGroups(this.<>4__this); // tail call
        return;
        L_206083C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060840 Offset: 0x2060840
    internal void <Export>b__27()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_2060870;
        }
        t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportEngineData(this.<>4__this);
        if (MEM64(this.<>4__this + 0x10) == 0) {
            x0 = t1;
            goto L_2060870;
        }
        MEM64(MEM64(this.<>4__this + 0x10) + 0x90) = t1;
        IL2CPP_WRITE_BARRIER((MEM64(this.<>4__this + 0x10) + 0x90), t1); // tail call
        return;
        L_2060870:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060874 Offset: 0x2060874
    internal void <Export>b__28()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_206088C;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportDitchedUnits(this.<>4__this); // tail call
        return;
        L_206088C:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2060890 Offset: 0x2060890
    internal void <Export>b__29()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_20608A8;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportPlayerUnitFleetSettings(this.<>4__this); // tail call
        return;
        L_20608A8:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20608AC Offset: 0x20608AC
    internal void <Export>b__30()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_20608C4;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportPlayerDefaultFleetSettings(this.<>4__this); // tail call
        return;
        L_20608C4:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20608C8 Offset: 0x20608C8
    internal void <Export>b__31()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_20608E0;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportTractoringUnits(this.<>4__this); // tail call
        return;
        L_20608E0:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x20608E4 Offset: 0x20608E4
    internal void <Export>b__32()
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            goto L_20608FC;
        }
        Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportClaims(this.<>4__this); // tail call
        return;
        L_20608FC:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
