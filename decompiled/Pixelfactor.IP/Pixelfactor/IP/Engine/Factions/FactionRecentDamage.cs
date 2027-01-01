// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1992
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionRecentDamage
    {
        // ---- Fields ----
        internal float lastAttackOpinionChangeRecentAttacks; // 0x10
        private float recentDamageReceived; // 0x14
        private float timeOfLastDamageReceived; // 0x18
        public Faction TargetFaction; // 0x20

        // ---- Methods ----

        // RVA: 0x20FE3EC Offset: 0x20FE3EC
        public float get_TimeOfLastDamageReceived()
        {
            return this;
        }

        // RVA: 0x20FE3F4 Offset: 0x20FE3F4
        public void set_TimeOfLastDamageReceived(float value)
        {
            this.timeOfLastDamageReceived = f0;
            return;
        }

        // RVA: 0x20FE3FC Offset: 0x20FE3FC
        public void AddToRecentDamageReceived(float damage)
        {
            this.recentDamageReceived = max((this.recentDamageReceived + f0), 0);
            return;
        }

        // RVA: 0x20FE424 Offset: 0x20FE424
        public float get_RecentDamageReceived()
        {
            return this;
        }

        // RVA: 0x20FE414 Offset: 0x20FE414
        public void set_RecentDamageReceived(float value)
        {
            this.recentDamageReceived = max(f0, 0);
            return;
        }

        // RVA: 0x20FE42C Offset: 0x20FE42C
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
