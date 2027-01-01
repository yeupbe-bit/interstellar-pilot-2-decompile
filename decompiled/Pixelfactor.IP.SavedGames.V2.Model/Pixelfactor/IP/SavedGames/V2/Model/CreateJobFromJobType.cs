// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.Model.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.Model
// TypeDefIndex: 9851
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.Model
{
    public static class CreateJobFromJobType
    {
        // ---- Methods ----

        // RVA: 0x1E507E4 Offset: 0x1E507E4
        public static ModelJob CreateJob(JobType jobType)
        {
            if ((*(0x3B0A3A3) & 1) != 0) {
                x19 = jobType;
                x8 = *(0x3B0A3A3);
                goto L_1E50834;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelBreakdownJob));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelCourierJob));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelDeliverShipJob));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Jobs.JobTypes.ModelDestroyFleetJob));
            *(0x3B0A3A3) = 1;
            x8 = 1;
            L_1E50834:
            if ((jobType - 1) > 3) goto L_1E508F4;
            goto (0x1e50858 + MEM8(0x2b41d73[(jobType - 1)])); // indirect jump / switch
            L_1E508F4:
            local_c = jobType;
            il2cpp_helper_0xB0E95C(typeof(int));
            il2cpp_helper_0xB0EA88(x0);
            il2cpp_helper_0xB0E95C("Unknown job type {0}" /* string literal */);
            t1 = System.String.Format(x0, x0);
            il2cpp_helper_0xB0E95C(typeof(System.NotImplementedException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.NotImplementedException.ctor(x0, t1);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SavedGames.V2.Model.CreateJobFromJobType.CreateJob()));
            il2cpp_helper_0xB0EA70(x0);
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
