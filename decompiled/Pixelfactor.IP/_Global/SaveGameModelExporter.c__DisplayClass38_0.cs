// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: (global)
// TypeDefIndex: 1703
// ============================================================================
private sealed class SaveGameModelExporter.<>c__DisplayClass38_0
{
    // ---- Fields ----
    public ModelMission modelMission; // 0x10
    public SaveGameModelExporter <>4__this; // 0x18

    // ---- Methods ----

    // RVA: 0x2060F60 Offset: 0x2060F60
    public void .ctor()
    {
        System.Object.ctor(this); // tail call
        return;
    }

    // RVA: 0x2060F68 Offset: 0x2060F68
    internal ModelMissionStage <ExportMission>b__0(MissionStage e)
    {
        if ((*(0x3B0B660) & 1) != 0) {
            x1 = e;
            x19 = e;
            x21 = this;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage));
            goto L_2060FA4;
        }
        IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage));
        *(0x3B0B660) = 1;
        x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage));
        L_2060FA4:
        il2cpp_helper_0xB0EBB0(MEM64(x22));
        if (x0 == 0) goto L_2061004;
        Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMissionStage.ctor(x0);
        MEM64(x0 + 0x10) = this.modelMission;
        IL2CPP_WRITE_BARRIER((x0 + 0x10), this.modelMission);
        if (e == 0) goto L_2061004;
        MEM8(x0 + 0x18) = MEM8(e + 0x18);
        MEM64(x0 + 0x20) = MEM64(e + 0x20);
        IL2CPP_WRITE_BARRIER((x0 + 0x20), MEM64(e + 0x20));
        MEM8(x0 + 0x28) = MEM8(e + 0x28);
        return x0;
        L_2061004:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }

    // RVA: 0x2061008 Offset: 0x2061008
    internal ModelUnit <ExportMission>b__2(Unit e)
    {
        if (this.<>4__this == 0) {
            x0 = this.<>4__this;
            x1 = e;
            goto L_2061020;
        }
        return Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.GetModelUnit(this.<>4__this, e); // tail call
        L_2061020:
        IL2CPP_THROW_NULL_REFERENCE(x0);
    }
}
