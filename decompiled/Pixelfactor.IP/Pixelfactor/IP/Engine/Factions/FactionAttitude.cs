// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1958
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAttitude
    {
        // ---- Fields ----
        public double HostilityEndTime; // 0x10
        public Neutrality Neutrality; // 0x18
        private float opinion; // 0x1C
        public bool PermanentPeace; // 0x20
        public bool RestrictHostilityTimeout; // 0x21
        public Faction TargetFaction; // 0x28
        private double createdTime; // 0x30
        private float timeOfLastOpinionChange; // 0x38

        // ---- Methods ----

        // RVA: 0x20EE76C Offset: 0x20EE76C
        public double GetAge()
        {
            if ((*(0x3B0BBC3) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20EE798;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BBC3) = 1;
            L_20EE798:
            if (this.createdTime <= 0) goto L_20EE80C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20EE7BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20EE7BC:
            if (*(0x3B067FB) != 0) goto L_20EE7DC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20EE7DC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20EE7F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20EE7F0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20EE820;
            goto L_20EE814;
            L_20EE80C:
            L_20EE814:
            return x0;
            L_20EE820:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EE824 Offset: 0x20EE824
        public double get_CreatedTime()
        {
            return this;
        }

        // RVA: 0x20EE82C Offset: 0x20EE82C
        public void set_CreatedTime(double value)
        {
            this.createdTime = f0;
            return;
        }

        // RVA: 0x20EE834 Offset: 0x20EE834
        public float get_TimeOfLastOpinionChange()
        {
            return this;
        }

        // RVA: 0x20EE83C Offset: 0x20EE83C
        public void set_TimeOfLastOpinionChange(float value)
        {
            this.timeOfLastOpinionChange = f0;
            return;
        }

        // RVA: 0x20EE844 Offset: 0x20EE844
        public bool get_IsHostile()
        {
            return (this.Neutrality == 1 ? 1 : 0);
        }

        // RVA: 0x20EE854 Offset: 0x20EE854
        public float get_Opinion()
        {
            return this;
        }

        // RVA: 0x20EE85C Offset: 0x20EE85C
        public void set_Opinion(float value)
        {
            if ((*(0x3B0BBC4) & 1) != 0) {
                f8 = f0;
                x1 = value;
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction));
                goto L_20EE898;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            *(0x3B0BBC4) = 1;
            f8 = f0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            L_20EE898:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20EE8A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20EE8A8:
            t1 = Pixelfactor.IP.Engine.Factions.Faction.ClampOpinion(0);
            this.opinion = t1;
            return;
        }

        // RVA: 0x20EE8C8 Offset: 0x20EE8C8
        public double get_Editor_LastTimeMadePeace()
        {
            return this;
        }

        // RVA: 0x20EE8D0 Offset: 0x20EE8D0
        public void SetOpinionAndRecordTimeOfChange(float newOpinion, Faction ourFaction)
        {
            if ((*(0x3B0BBC5) & 1) != 0) {
                f8 = f0;
                x1 = newOpinion;
                x19 = this;
                x2 = ourFaction;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction));
                goto L_20EE90C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            *(0x3B0BBC5) = 1;
            f8 = f0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.Faction));
            L_20EE90C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20EE91C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20EE91C:
            t1 = Pixelfactor.IP.Engine.Factions.Faction.ClampOpinion(0);
            if (t1 == this.opinion) goto L_20EE944;
            this.opinion = t1;
            t2 = UnityEngine.Time.get_time();
            this.timeOfLastOpinionChange = t2;
            L_20EE944:
            return;
        }

        // RVA: 0x20EE954 Offset: 0x20EE954
        public void .ctor()
        {
            this.createdTime = -0x4010000000000000;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
