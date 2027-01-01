// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1961
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAttitudeSetupSpecific : FactionAttitudeSetup
    {
        // ---- Fields ----
        public Faction TargetFaction; // 0x20

        // ---- Methods ----

        // RVA: 0x20EF0A8 Offset: 0x20EF0A8
        protected override void apply(EngineASX engine, Faction sourceFaction, bool forceTwoWay)
        {
            if ((*(0x3B0BBC9) & 1) != 0) {
                x1 = engine;
                x19 = sourceFaction;
                x2 = sourceFaction;
                x20 = engine;
                x21 = forceTwoWay;
                x22 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                x3 = forceTwoWay;
                goto L_20EF0F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBC9) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20EF0F0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20EF100;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20EF100:
            t1 = UnityEngine.Object.op_Inequality(sourceFaction, 0);
            if ((t1 & 1) == 0) goto L_20EF164;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x23 = this.TargetFaction;
                goto L_20EF128;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x23 = this.TargetFaction;
            L_20EF128:
            t2 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t2 & 1) == 0) goto L_20EF164;
            Pixelfactor.IP.Engine.Factions.FactionAttitudeSetup.ApplyToFaction(this, engine, sourceFaction, this.TargetFaction, (forceTwoWay & 1)); // tail call
            return;
            L_20EF164:
            return;
        }

        // RVA: 0x20EF178 Offset: 0x20EF178
        public void .ctor()
        {
            MEM32(this + 0x18) = 0x3f000000;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
