// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1959
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public abstract class FactionAttitudeSetup
    {
        // ---- Fields ----
        public float HostilityDuration; // 0x10
        public Neutrality Neutrality; // 0x14
        public float Opinion; // 0x18
        public bool PermanentPeace; // 0x1C
        public bool PermanentWar; // 0x1D

        // ---- Methods ----

        // RVA: 0x20EE964 Offset: 0x20EE964
        public void Apply(EngineASX engine, Faction sourceFaction, bool forceTwoWay)
        {
            if ((*(0x3B0BBC6) & 1) != 0) {
                x1 = engine;
                x19 = sourceFaction;
                x2 = sourceFaction;
                x20 = engine;
                x21 = forceTwoWay;
                x22 = this;
                x24 = &slot(typeof(UnityEngine.Object));
                x3 = forceTwoWay;
                goto L_20EE9AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBC6) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_20EE9AC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20EE9BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20EE9BC:
            t1 = UnityEngine.Object.op_Equality(engine, 0);
            if ((t1 & 1) != 0) goto L_20EE9FC;
            goto MEM64(MEM64(this) + 0x178); // indirect jump / switch
            L_20EE9FC:
            il2cpp_helper_0xB0E95C(typeof(System.NullReferenceException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("engine" /* string literal */);
            System.NullReferenceException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.Factions.FactionAttitudeSetup.Apply()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x20EEA48 Offset: 0x20EEA48
        public void ApplyToFaction(EngineASX engine, Faction sourceFaction, Faction targetFaction)
        {
        }

        // RVA: 0x20EEA50 Offset: 0x20EEA50
        public void ApplyToFaction(EngineASX engine, Faction sourceFaction, Faction targetFaction, bool forceTwoWay)
        {
            if ((*(0x3B0BBC7) & 1) != 0) {
                x0 = this;
                x1 = engine;
                x19 = sourceFaction;
                x2 = sourceFaction;
                x20 = engine;
                x21 = forceTwoWay;
                x22 = this;
                x23 = targetFaction;
                x3 = targetFaction;
                x4 = forceTwoWay;
                goto L_20EEAE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("FactionSetup: Source and Target are the same: " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Invalid FactionAttitude. Marked as Hostile & PermaPeace. SourceFaction: {0} TargetFaction: {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Invalid FactionAttitude. Marked as Allied & PermaPeace. SourceFaction: {0} TargetFaction: {1}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("FactionAttitudeSetup cannot apply an attitude for target faction {0}. It does not exist in the scenario" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot apply attitude setup for target faction \"{0}\". Source and target factions are the same" /* string literal */);
            *(0x3B0BBC7) = 1;
            L_20EEAE0:
            if (sourceFaction == 0) goto L_20EEDAC;
            if (engine == 0) goto L_20EEDAC;
            t1 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(engine, MEM32(sourceFaction + 0x1F4));
            if (targetFaction == 0) {
                x0 = t1;
                goto L_20EEDAC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetFactionByid(engine, MEM32(targetFaction + 0x1F4));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x23 = t2;
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_20EEB30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x23 = t2;
            x26 = &slot(typeof(UnityEngine.Object));
            L_20EEB30:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) {
                x25 = &slot(typeof(UnityEngine.Debug));
                goto L_20EECA4;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x25 = &slot(typeof(UnityEngine.Debug));
                goto L_20EEB5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x25 = &slot(typeof(UnityEngine.Debug));
            L_20EEB5C:
            t4 = UnityEngine.Object.op_Inequality(x19, x23);
            if ((t4 & 1) == 0) goto L_20EECF8;
            if (this.Neutrality != 1) {
                x8 = this.Neutrality;
                goto L_20EEBC8;
            }
            if (this.PermanentPeace == 0) goto L_20EEC18;
            t5 = System.String.Format("Invalid FactionAttitude. Marked as Hostile & PermaPeace. SourceFaction: {0} TargetFaction: {1}" /* string literal */, x19, x23);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = t5;
                goto L_20EEBB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = t5;
            L_20EEBB8:
            UnityEngine.Debug.LogWarning(x24);
            x8 = this.Neutrality;
            L_20EEBC8:
            if (x8 != 1) goto L_20EEC18;
            if (this.PermanentWar == 0) goto L_20EEC18;
            t6 = System.String.Format("Invalid FactionAttitude. Marked as Allied & PermaPeace. SourceFaction: {0} TargetFaction: {1}" /* string literal */, x19, x23);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = t6;
                goto L_20EEC0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = t6;
            L_20EEC0C:
            UnityEngine.Debug.LogWarning(x24);
            L_20EEC18:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_20EEC28;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_20EEC28:
            t7 = UnityEngine.Object.op_Equality(x19, x23);
            if ((t7 & 1) == 0) goto L_20EED4C;
            if (x19 == 0) {
                x0 = t7;
                goto L_20EEDAC;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x168))(x19, MEM64(MEM64(x19) + 0x170), x2, x3, x4, x5, x6, x7);
            t9 = System.String.Concat("FactionSetup: Source and Target are the same: " /* string literal */, t8);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x19 = t9;
                goto L_20EEC84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x19 = t9;
            L_20EEC84:
            UnityEngine.Debug.LogWarning(x19); // tail call
            return;
            L_20EECA4:
            t10 = System.String.Format("FactionAttitudeSetup cannot apply an attitude for target faction {0}. It does not exist in the scenario" /* string literal */, x23);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t10;
                goto L_20EECD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t10;
            L_20EECD4:
            UnityEngine.Debug.Log(x20, x19); // tail call
            return;
            L_20EECF8:
            t11 = System.String.Format("Cannot apply attitude setup for target faction \"{0}\". Source and target factions are the same" /* string literal */, x23);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = t11;
                goto L_20EED28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = t11;
            L_20EED28:
            UnityEngine.Debug.LogWarning(x20, x19); // tail call
            return;
            L_20EED4C:
            Pixelfactor.IP.Engine.Factions.FactionAttitudeSetup.applyToFaction(this, x20, x19, x23);
            if (this.Neutrality != 0) goto L_20EED84;
            if ((forceTwoWay & 1) != 0) goto L_20EED84;
            return;
            L_20EED84:
            Pixelfactor.IP.Engine.Factions.FactionAttitudeSetup.applyToFaction(this, x20, x23, x19); // tail call
            return;
            L_20EEDAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        protected abstract void apply(EngineASX engine, Faction sourceFaction, bool forceTwoWay);

        // RVA: 0x20EEDB0 Offset: 0x20EEDB0
        private void applyToFaction(EngineASX engine, Faction sourceFaction, Faction targetFaction)
        {
            if (sourceFaction == 0) {
                x0 = this;
                x1 = engine;
                x2 = sourceFaction;
                x3 = targetFaction;
                goto L_20EEE34;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.CreateOrSetAttitude(sourceFaction, targetFaction, this.Neutrality, 0);
            if (t1 == 0) {
                x0 = t1;
                goto L_20EEE34;
            }
            Pixelfactor.IP.Engine.Factions.FactionAttitude.SetOpinionAndRecordTimeOfChange(t1, x1, x2);
            MEM32(t1 + 0x18) = this.Neutrality;
            MEM8(t1 + 0x20) = this.PermanentPeace;
            MEM8(t1 + 0x21) = this.PermanentWar;
            if (this.Neutrality != 1) goto L_20EEE28;
            if (engine == 0) goto L_20EEE34;
            MEM64(t1 + 0x10) = (MEM64(engine + 0x600) + ((int)(this.HostilityDuration)));
            L_20EEE28:
            return;
            L_20EEE34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EEE38 Offset: 0x20EEE38
        protected void .ctor()
        {
            this.Opinion = 0x3f000000;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
