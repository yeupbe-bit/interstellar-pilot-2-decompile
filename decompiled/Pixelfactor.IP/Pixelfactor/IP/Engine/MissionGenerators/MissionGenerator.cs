// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.MissionGenerators
// TypeDefIndex: 1778
// ============================================================================
namespace Pixelfactor.IP.Engine.MissionGenerators
{
    public abstract class MissionGenerator : MonoBehaviour
    {
        // ---- Methods ----

        public abstract MissionManagerMissionType get_MissionType();

        // RVA: 0x2079D68 Offset: 0x2079D68
        public MissionSpec GenerateMissionSpec(Unit missionLocationUnit, Faction faction, EngineASX engine)
        {
            goto MEM64(MEM64(this) + 0x188); // indirect jump / switch
        }

        protected abstract MissionSpec generateMissionSpec(Unit missionLocationUnit, Faction faction, EngineASX engine);

        // RVA: 0x2079D74 Offset: 0x2079D74
        public virtual bool CanGenerateMission(Unit missionLocationUnit, Faction missionLocationFaction)
        {
            return 1;
        }

        // RVA: 0x2077BDC Offset: 0x2077BDC
        protected void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
