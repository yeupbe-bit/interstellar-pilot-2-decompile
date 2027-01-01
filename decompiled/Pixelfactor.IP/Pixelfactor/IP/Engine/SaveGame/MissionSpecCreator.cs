// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.SaveGame
// TypeDefIndex: 1695
// ============================================================================
namespace Pixelfactor.IP.Engine.SaveGame
{
    public static class MissionSpecCreator
    {
        // ---- Methods ----

        // RVA: 0x202CC6C Offset: 0x202CC6C
        public static MissionSpec CreateMissionSpecFromType(JobType specType, Unit unit)
        {
            if ((*(0x3B0B54E) & 1) != 0) {
                x20 = specType;
                x8 = *(0x3B0B54E);
                goto L_202CCC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<BreakdownMissionSpec>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CourierMissionSpec>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<DeliverShipMissionSpec>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<DestroyGroupMissionSpec>()));
            *(0x3B0B54E) = 1;
            x8 = 1;
            L_202CCC0:
            if ((specType - 1) > 3) goto L_202CD3C;
            goto (0x202cce4 + MEM8(0x2b43d00[(specType - 1)])); // indirect jump / switch
            L_202CD3C:
            return 0;
        }
    }
}
