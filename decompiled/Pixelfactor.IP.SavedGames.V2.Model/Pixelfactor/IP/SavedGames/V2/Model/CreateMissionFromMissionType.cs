// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9853
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public static class CreateMissionFromMissionType
    {
        // ---- Methods ----

        // RVA: 0x1E50AB4 Offset: 0x1E50AB4
        public static ModelMission Create(MissionType jobType)
        {
            if ((*(0x3B0A3A5) & 1) != 0) {
                x19 = jobType;
                x8 = *(0x3B0A3A5);
                goto L_1E50B10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelBreakdownMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelCourierMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDeliverShipMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDestroyUnitsMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMission));
            *(0x3B0A3A5) = 1;
            x8 = 1;
            L_1E50B10:
            if ((jobType - 1) > 3) goto L_1E50BC4;
            goto (0x1e50b34 + MEM8(0x2b41d7b[(jobType - 1)])); // indirect jump / switch
            L_1E50BC4:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMission));
            if (x0 == 0) goto L_1E50BF4;
            Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMission.ctor(x0);
            return x0;
            L_1E50BF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
