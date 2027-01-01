// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 2011
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionWarDeclarationSettings : MonoBehaviour
    {
        // ---- Fields ----
        public float BaseOpinionChangeForWar; // 0x18
        public float OpinionChangeForJoiningFriendInWar; // 0x1C
        public float OpinionChangeForDenyingRequestToJoinFriendInWar; // 0x20
        public double MinFactionRelationshipAgeToJoinWar; // 0x28
        public float JoinWarRelationshipToRequestorFactor; // 0x30
        public float JoinWarRelationshipToOppositionFactionFactor; // 0x34
        public int MaxFriendsAskedToJoinWar; // 0x38
        public float RequestFriendMinOpinion; // 0x3C
        public float RequestFriendRelationshipFactor; // 0x40

        // ---- Methods ----

        // RVA: 0x21067A0 Offset: 0x21067A0
        public void .ctor()
        {
            this.JoinWarRelationshipToRequestorFactor = f0;
            this.OpinionChangeForDenyingRequestToJoinFriendInWar = 0xbe19;
            this.BaseOpinionChangeForWar = *(0x2B44B28);
            this.MinFactionRelationshipAgeToJoinWar = 0x20000000409c;
            this.MaxFriendsAskedToJoinWar = 8;
            this.RequestFriendMinOpinion = *(0x2B44B30);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
