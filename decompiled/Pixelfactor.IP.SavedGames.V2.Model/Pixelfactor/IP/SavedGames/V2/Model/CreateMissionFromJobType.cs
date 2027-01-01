// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9852
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public static class CreateMissionFromJobType
    {
        // ---- Methods ----

        // RVA: 0x1E50970 Offset: 0x1E50970
        public static ModelMission Create(JobType jobType)
        {
            if ((*(0x3B0A3A4) & 1) != 0) {
                x19 = jobType;
                x8 = *(0x3B0A3A4);
                goto L_1E509CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelBreakdownMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelCourierMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDeliverShipMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.Missions.ModelDestroyUnitsMission));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMission));
            *(0x3B0A3A4) = 1;
            x8 = 1;
            L_1E509CC:
            if ((jobType - 1) > 3) goto L_1E50A80;
            goto (0x1e509f0 + MEM8(0x2b41d77[(jobType - 1)])); // indirect jump / switch
            L_1E50A80:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMission));
            if (x0 == 0) goto L_1E50AB0;
            Pixelfactor.IP.SavedGames.V2.Model.Jobs.ModelMission.ctor(x0);
            return x0;
            L_1E50AB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
