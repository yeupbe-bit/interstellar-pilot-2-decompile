// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scenarios
// TypeDefIndex: 992
// ============================================================================
namespace Pixelfactor.IP.Scenarios
{
    public class SkirmishWorld : WorldBase
    {
        // ---- Fields ----
        public PilotRankingSystem PilotRankingSystem; // 0x178
        public Vector3 PlayerUnitFudgePosition; // 0x180
        public float MinNpcRestrictedWeaponUsage; // 0x18C
        public float MaxNpcRestrictedWeaponUsage; // 0x190
        private List<Faction> activeAIFactions; // 0x198
        public Faction AIFactionPrefab; // 0x1A0
        public Person AIPilotPrefab; // 0x1A8
        public SkirmishScenarioData DefaultLoadData; // 0x1B0
        public Fleet FleetPrefab; // 0x1B8
        public int MaxShipLootCount; // 0x1C0
        public int MaxShipLootInstances; // 0x1C4
        public int MinShipLootCount; // 0x1C8
        public int MinShipLootInstances; // 0x1CC
        private Dictionary<CargoClass, ProjectileClass> playerCompatibleCargoClasses; // 0x1D0
        private SkirmishScenarioData scenarioData; // 0x1D8
        public float TeamDistanceFromOrigin; // 0x1E0
        public float UnitSpacing; // 0x1E4
        public float ShipLootProbability; // 0x1E8

        // ---- Methods ----

        // RVA: 0x1ED62F0 Offset: 0x1ED62F0
        protected override ScenarioLoadData CreateDefaultLoadData()
        {
            return this.DefaultLoadData;
        }

        // RVA: 0x1ED62F8 Offset: 0x1ED62F8
        protected override void OnNewGame()
        {
            if ((*(0x3B0A8C4) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0a000;
                goto L_1ED641C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SkirmishScenarioData));
            IL2CPP_RUNTIME_CLASS_INIT("Skirmish scenario data is invalid.. creating new data" /* string literal */);
            *(0x3B0A8C4) = 1;
            x20 = 0x3b0a000;
            L_1ED641C:
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM64(this + 0x100) == 0) {
                x1 = MEM64(this + 0x100);
                goto L_1ED649C;
            }
            if (MEM8(MEM64(MEM64(this + 0x100)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.SkirmishScenarioData) + 0x12C)) {
                x1 = MEM64(this + 0x100);
                x8 = typeof(Pixelfactor.IP.Engine.SkirmishScenarioData);
                goto L_1ED6A0C;
            }
            if (MEM64(MEM64(MEM64(MEM64(this + 0x100)) + 0xC8)[(MEM8(typeof(Pixelfactor.IP.Engine.SkirmishScenarioData) + 0x12C) - 1)]) != typeof(Pixelfactor.IP.Engine.SkirmishScenarioData)) {
                x1 = MEM64(this + 0x100);
                x8 = typeof(Pixelfactor.IP.Engine.SkirmishScenarioData);
                goto L_1ED6A0C;
            }
            this.scenarioData = MEM64(this + 0x100);
            if (MEM8(MEM64(MEM64(this + 0x100)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.SkirmishScenarioData) + 0x12C)) {
                x1 = MEM64(this + 0x100);
                x8 = typeof(Pixelfactor.IP.Engine.SkirmishScenarioData);
                goto L_1ED6A0C;
            }
            if (MEM64(MEM64(MEM64(MEM64(this + 0x100)) + 0xC8)[(MEM8(typeof(Pixelfactor.IP.Engine.SkirmishScenarioData) + 0x12C) - 1)]) != typeof(Pixelfactor.IP.Engine.SkirmishScenarioData)) {
                x1 = MEM64(this + 0x100);
                x8 = typeof(Pixelfactor.IP.Engine.SkirmishScenarioData);
                goto L_1ED6A0C;
            }
            x1 = MEM64(this + 0x100);
            x20 = (this + 0x1d8);
            goto L_1ED64A4;
            L_1ED649C:
            this.scenarioData = 0;
            x20 = (this + 0x1d8);
            L_1ED64A4:
            IL2CPP_WRITE_BARRIER(x20, x1);
            t1 = Pixelfactor.IP.Scenarios.SkirmishWorld.IsScenarioDataValid(x0, MEM64(x20));
            if ((t1 & 1) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1ED64FC;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x22 = &slot("Skirmish scenario data is invalid.. creating new data" /* string literal */);
                goto L_1ED64E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = &slot("Skirmish scenario data is invalid.. creating new data" /* string literal */);
            L_1ED64E0:
            UnityEngine.Debug.LogError(MEM64(x22));
            this.scenarioData = this.DefaultLoadData;
            IL2CPP_WRITE_BARRIER(x20, this.DefaultLoadData);
            L_1ED64FC:
            Pixelfactor.IP.Engine.WorldBase.OnNewGame(this);
            t2 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_1ED652C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_1ED652C:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_1ED654C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_1ED654C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1ED6560;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1ED6560:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1ED6A08;
            if (x20 == 0) goto L_1ED6A08;
            MEM8(x20 + 0x27) = (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x28C) != 1 ? 1 : 0);
            t3 = Pixelfactor.IP.Engine.WorldBase.get_Permissions(this);
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = t3;
                goto L_1ED65AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = t3;
            L_1ED65AC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1ED65C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1ED65C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1ED6A08;
            if (x20 == 0) goto L_1ED6A08;
            MEM8(x20 + 0x2F) = (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x28C) != 1 ? 1 : 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ED65F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ED65F8:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1ED6618;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1ED6618:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1ED662C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1ED662C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ED6A08;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_1ED6A08;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18) == 0) goto L_1ED6A18;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = (this + 0xF8);
                x21 = MEM64(this + 0xF8);
                goto L_1ED6668;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = (this + 0xF8);
            x21 = MEM64(this + 0xF8);
            L_1ED6668:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) == 0) goto L_1ED66EC;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1ED668C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1ED668C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1ED66A8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1ED66A8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1ED66BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1ED66BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ED6A08;
            t5 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            MEM64(x20) = t5;
            IL2CPP_WRITE_BARRIER(x20, t5);
            L_1ED66EC:
            Pixelfactor.IP.Scenarios.SkirmishWorld.CreateTeamsAndShips(this);
            Pixelfactor.IP.Scenarios.SkirmishWorld.SetFactionsAtWar(this);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.PilotRanking.PromotePilotsFromShipSeeder.Seed(1, 1, 0);
            Pixelfactor.IP.Scenarios.SkirmishWorld.PopulatePlayerCompatibleCargoClasses(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1ED6728;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1ED6728:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1ED6744;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1ED6744:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1ED6758;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1ED6758:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ED6A08;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_1ED6A08;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_60 = local_8;
            local_70 = local_18;
            x0 = t6;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            L_1ED67D0:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1ED69AC;
            }
            if (this == 0) {
                x0 = t7;
                goto L_1ED69F4;
            }
            if (MEM64(this + 0x90) == 0) {
                x0 = MEM64(this + 0x90);
                goto L_1ED69F8;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntelScanner.PerformFullScanImmediate(MEM64(this + 0x90));
            if (this.AIPilotPrefab == 0) {
                x0 = this.AIPilotPrefab;
                goto L_1ED69FC;
            }
            t8 = System.Collections.Generic.List<object>.GetEnumerator(this.AIPilotPrefab);
            local_40 = local_8;
            local_50 = local_18;
            x0 = t8;
            L_1ED681C:
            t9 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1ED68F0;
            }
            if (this == 0) {
                x0 = t9;
                goto L_1ED6944;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_1ED694C;
            }
            Pixelfactor.IP.Engine.Npcs.FleetTargetScanner.PerformScanImmediate(MEM64(this + 0x38));
            if (MEM64(this + 0x120) == 0) {
                x0 = MEM64(this + 0x120);
                goto L_1ED6954;
            }
            t10 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this + 0x120));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t10;
            L_1ED6868:
            t11 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_1ED6890;
            }
            t12 = UnityEngine.Time.get_time();
            if (this == 0) goto L_1ED68B8;
            MEM32(this + 0x174) = t12;
            goto L_1ED6868;
            L_1ED6890:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x21 = 0;
                goto L_1ED6938;
            }
            if (9 == 9) {
                x21 = 0;
                goto L_1ED681C;
            }
            if (9 == 0) {
                x21 = 0;
                goto L_1ED681C;
            }
            x19 = 9;
            goto L_1ED68FC;
            L_1ED68B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ED69F4;
            L_1ED68F0:
            x19 = 7;
            x21 = 0;
            goto L_1ED6900;
            L_1ED68FC:
            x21 = 0;
            L_1ED6900:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x21 != 0) goto L_1ED6A00;
            if (x19 == 7) goto L_1ED67D0;
            if (x19 == 0) goto L_1ED67D0;
            goto L_1ED69AC;
            L_1ED6938:
            il2cpp_helper_0xAF5570(x21);
            goto L_1ED69F4;
            L_1ED6944:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ED69F4;
            L_1ED694C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ED69F4;
            L_1ED6954:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ED69F4;
            L_1ED69AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            L_1ED69B8:
            return;
            L_1ED69F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED69F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED69FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED6A00:
            il2cpp_helper_0xAF5570(x21);
            L_1ED6A08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED6A0C:
            il2cpp_helper_0xB0EE7C(x1);
            L_1ED6A18:
            il2cpp_helper_0xB0E95C(typeof(System.ApplicationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Cannot initialise skirmish. No sectors have been created" /* string literal */);
            System.ApplicationException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Scenarios.SkirmishWorld.OnNewGame()));
            il2cpp_helper_0xB0EA70(x0);
            il2cpp_helper_0xAF5570(x21);
            goto L_1ED6A98;
            L_1ED6A98:
            if (x1 != 1) {
                x19 = x0;
                goto L_1ED6AD0;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t13) == 0) goto L_1ED69B8;
            il2cpp_helper_0xAF5570(MEM64(t13));
            x19 = x0;
            L_1ED6AD0:
            x20 = 0;
            goto L_1ED6ADC;
            L_1ED6ADC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (x20 != 0) goto L_1ED6AF4;
            _Unwind_Resume(x19);
            L_1ED6AF4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1ED6B00 Offset: 0x1ED6B00
        private bool IsScenarioDataValid(SkirmishScenarioData scenarioData)
        {
            if ((*(0x3B0A8C5) & 1) != 0) {
                x0 = this;
                x1 = scenarioData;
                x19 = scenarioData;
                goto L_1ED6B60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<SkirmishTeamParams>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishTeamParams, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeamParams>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c.<IsScenarioDataValid>b__20_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c));
            *(0x3B0A8C5) = 1;
            L_1ED6B60:
            if (scenarioData == 0) goto L_1ED6C34;
            if (MEM64(scenarioData + 0x40) == 0) goto L_1ED6C20;
            if (MEM32(MEM64(scenarioData + 0x40) + 0x18) < 2) goto L_1ED6C20;
            if (MEM32(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c);
                x19 = MEM64(scenarioData + 0x40);
                x22 = &slot(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c));
                goto L_1ED6B94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c));
            x0 = typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c);
            x19 = MEM64(scenarioData + 0x40);
            x22 = &slot(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c));
            L_1ED6B94:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ED6BFC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<SkirmishTeamParams, bool>));
                goto L_1ED6BB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<SkirmishTeamParams, bool>));
            L_1ED6BB8:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1ED6C34;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c.<IsScenarioDataValid>b__20_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_1ED6BFC:
            t1 = System.Linq.Enumerable.Count<object>(x19, x20);
            x0 = (t1 > 1 ? 1 : 0);
            goto L_1ED6C24;
            L_1ED6C20:
            x0 = 0;
            L_1ED6C24:
            return x0;
            L_1ED6C34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED7708 Offset: 0x1ED7708
        protected override void OnStateChanged(WorldBase.ScenarioState oldState)
        {
            Pixelfactor.IP.Engine.WorldBase.OnStateChanged(this, oldState); // tail call
            return;
        }

        // RVA: 0x1ED7710 Offset: 0x1ED7710
        protected override void update()
        {
            Pixelfactor.IP.Engine.WorldBase.update(this);
            if (MEM32(this + 0x114) != 1) goto L_1ED7740;
            if (MEM64(this + 0xE0) == 0) {
                x0 = MEM64(this + 0xE0);
                goto L_1ED7748;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyPlayerInCombat(MEM64(this + 0xE0)); // tail call
            return;
            L_1ED7740:
            return;
            L_1ED7748:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED774C Offset: 0x1ED774C
        protected override void OnUnitDestroyed(Unit unit)
        {
            Pixelfactor.IP.Engine.WorldBase.OnUnitDestroyed(this, unit);
        }

        // RVA: 0x1ED7778 Offset: 0x1ED7778
        private void CreateLootItemsForDestroyedUnits(Unit unit)
        {
            if ((*(0x3B0A8C6) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_1ED77E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<KeyValuePair<CargoClass, ProjectileClass>>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, ProjectileClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, ProjectileClass>.get_Key()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.KeyValuePair<CargoClass, ProjectileClass>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A8C6) = 1;
            L_1ED77E0:
            if (unit == 0) goto L_1ED7900;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x20);
                goto L_1ED7800;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0x20);
            L_1ED7800:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1ED78EC;
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t2 == 1) goto L_1ED783C;
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t3 != 2) goto L_1ED78EC;
            L_1ED783C:
            if (this.playerCompatibleCargoClasses == 0) {
                x0 = this.playerCompatibleCargoClasses;
                goto L_1ED7900;
            }
            t4 = System.Collections.Generic.Dictionary<object, object>.get_Count(this.playerCompatibleCargoClasses);
            if (t4 < 1) goto L_1ED78EC;
            t5 = UnityEngine.Random.get_value();
            if (t5 >= 0) goto L_1ED78EC;
            t6 = UnityEngine.Random.Range(this.MinShipLootInstances, (this.MaxShipLootInstances + 1));
            if (t6 < 1) goto L_1ED78EC;
            x21 = t6;
            x24 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<KeyValuePair<CargoClass, ProjectileClass>>()));
            L_1ED7898:
            t7 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<KeyValuePair<object, object>>(this.playerCompatibleCargoClasses);
            t8 = UnityEngine.Random.Range(this.MinShipLootCount, (this.MaxShipLootCount + 1));
            if (x1 == 0) {
                x0 = t8;
                goto L_1ED7900;
            }
            if ((MEM32(x1 + 0x44) * t8) < 1) {
                x2 = (MEM32(x1 + 0x44) * t8);
                goto L_1ED78E4;
            }
            Pixelfactor.IP.Engine.Unit.CreateLootItem(unit, t7, (MEM32(x1 + 0x44) * t8));
            L_1ED78E4:
            if ((MEM32(x1 + 0x44) * t8) != 1) {
                x21 = (x21 - 1);
                goto L_1ED7898;
            }
            L_1ED78EC:
            return;
            L_1ED7900:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED7468 Offset: 0x1ED7468
        private void SetupDiplomacy()
        {
            Pixelfactor.IP.Scenarios.SkirmishWorld.SetFactionsAtWar(this); // tail call
            return;
        }

        // RVA: 0x1ED7904 Offset: 0x1ED7904
        private void SetFactionsAtWar()
        {
            if ((*(0x3B0A8C7) & 1) != 0) {
                x19 = this;
                goto L_1ED7940;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Item()));
            *(0x3B0A8C7) = 1;
            L_1ED7940:
            if (this.activeAIFactions == 0) {
                x0 = this.activeAIFactions;
                goto L_1ED79F4;
            }
            if (MEM32(this.activeAIFactions + 0x18) < 1) goto L_1ED79E4;
            x0 = this.activeAIFactions;
            x20 = 0;
            x23 = &slot(methodof(System.Collections.Generic.List<Faction>.get_Item()));
            x8 = MEM32(this.activeAIFactions + 0x18);
            L_1ED7960:
            if (x0 == 0) goto L_1ED79F4;
            if (x8 < 1) goto L_1ED79D4;
            x21 = 0;
            L_1ED7970:
            if (x20 == x21) goto L_1ED79C0;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (this.activeAIFactions == 0) {
                x0 = t1;
                goto L_1ED79F4;
            }
            t2 = System.Collections.Generic.List<object>.get_Item(this.activeAIFactions, x21);
            if (t1 == 0) {
                x0 = t2;
                goto L_1ED79F4;
            }
            Pixelfactor.IP.Engine.Factions.Faction.SetAsHostileTo(t1, t2, 1, 0);
            x0 = this.activeAIFactions;
            L_1ED79C0:
            if (x0 == 0) goto L_1ED79F4;
            if ((x21 + 1) < MEM32(x0 + 0x18)) {
                x21 = (x21 + 1);
                goto L_1ED7970;
            }
            L_1ED79D4:
            if ((x20 + 1) < MEM32(x0 + 0x18)) {
                x20 = (x20 + 1);
                x8 = MEM32(x0 + 0x18);
                goto L_1ED7960;
            }
            L_1ED79E4:
            return;
            L_1ED79F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED6C38 Offset: 0x1ED6C38
        private void CreateTeamsAndShips()
        {
            if ((*(0x3B0A8C8) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1ED6D70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<SkirmishTeamParamsItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<SkirmishTeamParamsItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Skip<SkirmishTeamParamsItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<SkirmishTeamParamsItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<SkirmishTeamParams>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<SkirmishTeamParamsItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<SkirmishTeamParams>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishTeamParams, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SkirmishTeamParamsItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeamParams>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeamParams>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c.<CreateTeamsAndShips>b__27_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c.<CreateTeamsAndShips>b__27_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c.<CreateTeamsAndShips>b__27_3()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c.<CreateTeamsAndShips>b__27_4()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT("Team {0}" /* string literal */);
            *(0x3B0A8C8) = 1;
            L_1ED6D70:
            if (this.scenarioData == 0) goto L_1ED7464;
            if (MEM32(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c);
                x21 = MEM64(this.scenarioData + 0x40);
                x28 = &slot(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c));
                goto L_1ED6D98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c));
            x0 = typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c);
            x21 = MEM64(this.scenarioData + 0x40);
            x28 = &slot(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c));
            L_1ED6D98:
            if (MEM64(MEM64(x0 + 0xB8) + 0x20) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x20);
                goto L_1ED6E00;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<SkirmishTeamParams, bool>));
                goto L_1ED6DBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x28);
            x22 = &slot(typeof(System.Func<SkirmishTeamParams, bool>));
            L_1ED6DBC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1ED7464;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c.<CreateTeamsAndShips>b__27_0()));
            MEM64(MEM64(MEM64(x28) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x28) + 0xB8) + 0x20), x0);
            x22 = x0;
            L_1ED6E00:
            t1 = System.Linq.Enumerable.Where<object>(x21, x22);
            t2 = System.Linq.Enumerable.ToArray<object>(t1);
            local_0 = t2;
            f8 = ?;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = 0;
            x22 = 0;
            x23 = 0x3b07000;
            x26 = &slot(methodof(System.Collections.Generic.List<SkirmishTeamParams>.get_Item()));
            L_1ED6E54:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1ED6E64;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1ED6E64:
            if (MEM8(x23 + 0xB16) != 0) goto L_1ED6E7C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x23 + 0xB16) = 1;
            L_1ED6E7C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1ED6E90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1ED6E90:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1ED7464;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1ED7464;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) == 0) goto L_1ED7464;
            if (x22 >= MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x110) + 0x18)) goto L_1ED743C;
            if (this.scenarioData == 0) goto L_1ED7464;
            if (MEM64(this.scenarioData + 0x40) == 0) {
                x0 = MEM64(this.scenarioData + 0x40);
                goto L_1ED7464;
            }
            if (x22 >= MEM32(MEM64(this.scenarioData + 0x40) + 0x18)) goto L_1ED7434;
            t3 = System.Collections.Generic.List<object>.get_Item(MEM64(this.scenarioData + 0x40), x22);
            if (t3 == 0) {
                x0 = t3;
                goto L_1ED7464;
            }
            t4 = System.Linq.Enumerable.Any<object>(MEM64(t3 + 0x10));
            if ((t4 & 1) == 0) goto L_1ED7434;
            t5 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(this.AIFactionPrefab, 0);
            local_c = (x22 + 1);
            il2cpp_helper_0xB0EA88(typeof(int));
            t6 = System.String.Format("Team {0}" /* string literal */, x0);
            if (t5 == 0) {
                x0 = t6;
                goto L_1ED7464;
            }
            MEM64(t5 + 0x1C0) = t6;
            IL2CPP_WRITE_BARRIER((t5 + 0x1c0), t6);
            MEM64(t5 + 0x1E8) = t6;
            IL2CPP_WRITE_BARRIER((t5 + 0x1e8), t6);
            Pixelfactor.IP.Engine.Factions.Faction.Init(t5);
            t7 = UnityEngine.Random.Range(0, x1);
            MEM32(t5 + 0x150) = t7;
            Pixelfactor.IP.Engine.Factions.Faction.AutoNameGameObject(t5);
            MEM64(t5 + 0x1D0) = this.PilotRankingSystem;
            IL2CPP_WRITE_BARRIER((t5 + 0x1d0), this.PilotRankingSystem);
            if (t2 == 0) goto L_1ED7464;
            if (this.scenarioData == 0) goto L_1ED7464;
            if (MEM64(this.scenarioData + 0x40) == 0) {
                x0 = MEM64(this.scenarioData + 0x40);
                goto L_1ED7464;
            }
            t8 = System.Collections.Generic.List<object>.get_Item(MEM64(this.scenarioData + 0x40), x22);
            if (t8 == 0) {
                x0 = t8;
                goto L_1ED7464;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                x24 = t5;
                x25 = MEM64(t8 + 0x10);
                goto L_1ED6FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            x24 = t5;
            x25 = MEM64(t8 + 0x10);
            L_1ED6FF0:
            if (x22 == 0) {
                x23 = x26;
                x8 = MEM64(x0 + 0xB8);
                goto L_1ED70B4;
            }
            if (MEM64(MEM64(x0 + 0xB8) + 0x38) != 0) {
                x23 = x26;
                x26 = MEM32(t2 + 0x18);
                x27 = MEM64(MEM64(x0 + 0xB8) + 0x38);
                goto L_1ED7070;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x23 = x26;
                x26 = MEM32(t2 + 0x18);
                goto L_1ED701C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x28);
            x23 = x26;
            x26 = MEM32(t2 + 0x18);
            L_1ED701C:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SkirmishTeamParamsItem, bool>));
            if (x0 == 0) goto L_1ED7464;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c.<CreateTeamsAndShips>b__27_2()));
            MEM64(MEM64(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c) + 0xB8) + 0x38) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c) + 0xB8) + 0x38), x0);
            x27 = x0;
            x28 = &slot(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c));
            L_1ED7070:
            t9 = System.Linq.Enumerable.Where<object>(x25, x27);
            t10 = System.Linq.Enumerable.ToArray<object>(t9);
            t11 = Pixelfactor.IP.Scenarios.SkirmishWorld.CreateFleetAndShips(this, x21, x26, x24, t10);
            x0 = t11;
            goto L_1ED7394;
            L_1ED70B4:
            if (MEM64(x8 + 0x28) != 0) {
                x26 = MEM32(t2 + 0x18);
                x27 = MEM64(x8 + 0x28);
                goto L_1ED7128;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x26 = MEM32(t2 + 0x18);
                goto L_1ED70D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x28);
            x26 = MEM32(t2 + 0x18);
            L_1ED70D4:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SkirmishTeamParamsItem, bool>));
            if (x0 == 0) goto L_1ED7464;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c.<CreateTeamsAndShips>b__27_3()));
            MEM64(MEM64(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c) + 0xB8) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c) + 0xB8) + 0x28), x0);
            x27 = x0;
            x28 = &slot(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c));
            L_1ED7128:
            t12 = System.Linq.Enumerable.Where<object>(x25, x27);
            t13 = System.Linq.Enumerable.Skip<object>(t12, 1);
            t14 = System.Linq.Enumerable.ToArray<object>(t13);
            t15 = Pixelfactor.IP.Scenarios.SkirmishWorld.CreateFleetAndShips(this, x21, x26, x24, t14);
            if (this.scenarioData == 0) {
                x0 = t15;
                goto L_1ED7464;
            }
            if (MEM64(this.scenarioData + 0x40) == 0) {
                x0 = MEM64(this.scenarioData + 0x40);
                goto L_1ED7464;
            }
            t16 = System.Collections.Generic.List<object>.get_Item(MEM64(this.scenarioData + 0x40), 0);
            if (t16 == 0) {
                x0 = t16;
                goto L_1ED7464;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x0 = MEM64(x28);
                x25 = t15;
                x26 = MEM64(t16 + 0x10);
                goto L_1ED71BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x0 = MEM64(x28);
            x25 = t15;
            x26 = MEM64(t16 + 0x10);
            L_1ED71BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x30) != 0) {
                x27 = MEM64(MEM64(x0 + 0xB8) + 0x30);
                goto L_1ED722C;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_1ED71D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x28);
            L_1ED71D8:
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SkirmishTeamParamsItem, bool>));
            if (x0 == 0) goto L_1ED7464;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c.<CreateTeamsAndShips>b__27_4()));
            MEM64(MEM64(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c) + 0xB8) + 0x30) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c) + 0xB8) + 0x30), x0);
            x27 = x0;
            x28 = &slot(typeof(Pixelfactor.IP.Scenarios.SkirmishWorld.<>c));
            L_1ED722C:
            t17 = System.Linq.Enumerable.Where<object>(x26, x27);
            t18 = System.Linq.Enumerable.First<object>(t17);
            t19 = Pixelfactor.IP.Scenarios.SkirmishWorld.CreateUnit(this, t18);
            if (t19 == 0) {
                x0 = t19;
                goto L_1ED7464;
            }
            t20 = UnityEngine.Component.get_transform(t19);
            if (x25 == 0) {
                x0 = t20;
                goto L_1ED7464;
            }
            t21 = UnityEngine.Component.get_transform(x25);
            if (t21 == 0) {
                x0 = t21;
                goto L_1ED7464;
            }
            UnityEngine.Transform.get_localPosition(t21);
            t22 = UnityEngine.Component.get_transform(x25);
            if (t22 == 0) {
                x0 = t22;
                goto L_1ED7464;
            }
            UnityEngine.Transform.get_localRotation(t22);
            t23 = UnityEngine.Quaternion.op_Multiply(0, x1);
            if (t20 == 0) {
                x0 = t23;
                goto L_1ED7464;
            }
            UnityEngine.Transform.set_localPosition(t20, 0);
            t24 = UnityEngine.Component.get_transform(t19);
            t25 = UnityEngine.Component.get_transform(x25);
            if (t25 == 0) {
                x0 = t25;
                goto L_1ED7464;
            }
            t26 = UnityEngine.Transform.get_localRotation(t25);
            if (t24 == 0) {
                x0 = t26;
                goto L_1ED7464;
            }
            UnityEngine.Transform.set_localRotation(t24, 0);
            t27 = Pixelfactor.IP.Scenarios.SkirmishWorld.CreatePlayer(this);
            if (t27 == 0) {
                x0 = t27;
                goto L_1ED7464;
            }
            if (MEM64(t27 + 0x48) == 0) {
                x0 = MEM64(t27 + 0x48);
                goto L_1ED7464;
            }
            Pixelfactor.IP.Engine.Person.set_Faction(MEM64(t27 + 0x48), x24);
            if (MEM64(t19 + 0x88) == 0) {
                x0 = MEM64(t19 + 0x88);
                goto L_1ED7464;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotPerson(MEM64(t19 + 0x88), MEM64(t27 + 0x48));
            t28 = Pixelfactor.IP.Scenarios.SkirmishWorld.CreateNpcPerson(this, x24);
            if (t28 == 0) {
                x0 = t28;
                goto L_1ED7464;
            }
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(t28, t19);
            Pixelfactor.IP.Scenarios.SkirmishWorld.CreateNpcPilot(this, t28);
            if (MEM64(this + 0xE0) == 0) {
                x0 = MEM64(this + 0xE0);
                goto L_1ED7464;
            }
            Pixelfactor.IP.Engine.EngineASX.set_LocalPlayer(MEM64(this + 0xE0), t27);
            L_1ED7394:
            if (this.scenarioData == 0) goto L_1ED7464;
            if (MEM64(this.scenarioData + 0x40) == 0) {
                x0 = MEM64(this.scenarioData + 0x40);
                goto L_1ED7464;
            }
            t29 = System.Collections.Generic.List<object>.get_Item(MEM64(this.scenarioData + 0x40), x22);
            if (t29 == 0) {
                x0 = t29;
                goto L_1ED7464;
            }
            MEM64(x24 + 0x50) = MEM64(t29 + 0x18);
            if (this.activeAIFactions == 0) {
                x0 = this.activeAIFactions;
                goto L_1ED7464;
            }
            MEM32(this.activeAIFactions + 0x1C) = (MEM32(this.activeAIFactions + 0x1C) + 1);
            if (MEM64(this.activeAIFactions + 0x10) == 0) {
                x0 = this.activeAIFactions;
                goto L_1ED7464;
            }
            if (MEM64(this.activeAIFactions + 0x18) >= MEM32(MEM64(this.activeAIFactions + 0x10) + 0x18)) {
                x0 = this.activeAIFactions;
                x23 = 0x3b07000;
                x26 = x23;
                x9 = methodof(System.Collections.Generic.List<Faction>.Add());
                goto L_1ED741C;
            }
            MEM32(this.activeAIFactions + 0x18) = (MEM64(this.activeAIFactions + 0x18) + 1);
            MEM64((MEM64(this.activeAIFactions + 0x10) + MEM64(this.activeAIFactions + 0x18)) + 0x20) = x24;
            IL2CPP_WRITE_BARRIER(((MEM64(this.activeAIFactions + 0x10) + MEM64(this.activeAIFactions + 0x18)) + 0x20), x24);
            x23 = 0x3b07000;
            x26 = x23;
            goto L_1ED7430;
            L_1ED741C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x24);
            L_1ED7430:
            x21 = (x21 + 1);
            L_1ED7434:
            x22 = (x22 + 1);
            goto L_1ED6E54;
            L_1ED743C:
            return;
            L_1ED7464:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED79F8 Offset: 0x1ED79F8
        private Fleet CreateFleetAndShips(int teamIndex, int teamCount, Faction faction, SkirmishTeamParamsItem[] ships)
        {
            if ((*(0x3B0A8C9) & 1) != 0) {
                x1 = teamIndex;
                x19 = ships;
                x2 = teamCount;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = teamCount;
                x23 = teamIndex;
                x24 = faction;
                x3 = faction;
                x4 = ships;
                goto L_1ED7A64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A8C9) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1ED7A64:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.FleetPrefab;
                x25 = &slot(methodof(UnityEngine.Object.Instantiate<Fleet>()));
                goto L_1ED7A80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.FleetPrefab;
            x25 = &slot(methodof(UnityEngine.Object.Instantiate<Fleet>()));
            L_1ED7A80:
            t1 = UnityEngine.Object.Instantiate<object>(x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_1ED7C78;
            }
            Pixelfactor.IP.Engine.Fleet.Init(t1);
            Pixelfactor.IP.Engine.Fleet.set_Faction(t1, faction);
            Pixelfactor.IP.Engine.SectorObject.set_Sector(t1, MEM64(this + 0xF8));
            if (MEM64(t1 + 0xC8) == 0) goto L_1ED7C78;
            MEM8(MEM64(t1 + 0xC8) + 0x38) = 0;
            MEM64(MEM64(t1 + 0xC8) + 0x24) = f2;
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            UnityEngine.Quaternion.op_Multiply(0, x1);
            local_8 = f1;
            local_10 = f0;
            local_4 = f2;
            t2 = UnityEngine.Component.get_transform(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1ED7C78;
            }
            UnityEngine.Transform.set_localPosition(t2, 0);
            t3 = UnityEngine.Component.get_transform(t1);
            if (t3 == 0) {
                x0 = t3;
                goto L_1ED7C78;
            }
            UnityEngine.Transform.set_localRotation(t3, 0);
            Pixelfactor.IP.Scenarios.SkirmishWorld.CreateNpcShips(this, t1, ships, x3, x4);
            return t1;
            L_1ED7C78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED8018 Offset: 0x1ED8018
        private void CreateNpcShips(Fleet fleet, SkirmishTeamParamsItem[] ships, Vector3 localPosition, Quaternion localRotation)
        {
            if ((*(0x3B0A8CA) & 1) != 0) {
                f10 = f4;
                f11 = f3;
                f12 = f2;
                f13 = f1;
                f14 = f0;
                f8 = f6;
                f9 = f5;
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                x2 = ships;
                x20 = ships;
                x21 = this;
                x22 = 0x3b0a000;
                x3 = localPosition;
                x4 = localRotation;
                goto L_1ED80A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            *(0x3B0A8CA) = 1;
            f10 = f4;
            f11 = f3;
            f12 = f2;
            f13 = f1;
            f14 = f0;
            f8 = f6;
            f9 = f5;
            x22 = 0x3b0a000;
            L_1ED80A8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (ships == 0) goto L_1ED82A8;
            if (MEM64(ships + 0x18) < 1) goto L_1ED8194;
            x24 = 0;
            x25 = (ships + 0x20);
            x8 = (MEM64(ships + 0x18) & 0xffffffff);
            L_1ED80CC:
            if (x24 >= x8) goto L_1ED82B8;
            t1 = Pixelfactor.IP.Scenarios.SkirmishWorld.CreateUnit(this, MEM64(x25[x24]));
            if (fleet == 0) {
                x0 = t1;
                goto L_1ED82A8;
            }
            if (t1 == 0) {
                x0 = t1;
                x22 = t1;
                goto L_1ED82A8;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(t1, MEM64(fleet + 0x148));
            t2 = UnityEngine.Component.get_transform(t1);
            t3 = UnityEngine.Component.get_transform(fleet);
            if (t3 == 0) {
                x0 = t3;
                x22 = t1;
                goto L_1ED82A8;
            }
            t4 = UnityEngine.Transform.get_localRotation(t3);
            if (t2 == 0) {
                x0 = t4;
                x22 = t1;
                goto L_1ED82A8;
            }
            UnityEngine.Transform.set_rotation(t2, 0);
            t5 = Pixelfactor.IP.Scenarios.SkirmishWorld.CreateNpcPerson(this, MEM64(fleet + 0x148));
            if (t5 == 0) {
                x0 = t5;
                x22 = t1;
                goto L_1ED82A8;
            }
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(t5, t1);
            if (MEM64(t1 + 0x88) == 0) {
                x0 = MEM64(t1 + 0x88);
                x22 = t1;
                goto L_1ED82A8;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotPerson(MEM64(t1 + 0x88), t5);
            t6 = Pixelfactor.IP.Scenarios.SkirmishWorld.CreateNpcPilot(this, t5);
            if (t6 == 0) {
                x0 = t6;
                x22 = t1;
                goto L_1ED82A8;
            }
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(t6, fleet);
            if ((x24 + 1) < MEM32(ships + 0x18)) {
                x22 = t1;
                x24 = (x24 + 1);
                x8 = MEM32(ships + 0x18);
                goto L_1ED80CC;
            }
            x22 = t1;
            L_1ED8194:
            if (fleet == 0) goto L_1ED82A8;
            t7 = UnityEngine.Component.get_transform(fleet);
            if (t7 == 0) {
                x0 = t7;
                goto L_1ED82A8;
            }
            UnityEngine.Transform.set_localPosition(t7, 0);
            t8 = UnityEngine.Component.get_transform(fleet);
            if (t8 == 0) {
                x0 = t8;
                goto L_1ED82A8;
            }
            UnityEngine.Transform.set_localRotation(t8, 0);
            if (MEM64(fleet + 0x128) == 0) {
                x0 = MEM64(fleet + 0x128);
                goto L_1ED82A8;
            }
            t9 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x128));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t9;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            L_1ED8220:
            t10 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1ED8274;
            }
            if (this == 0) {
                x0 = t10;
                goto L_1ED82B0;
            }
            t11 = UnityEngine.Component.get_transform(this);
            if (MEM64(this + 0x140) == 0) {
                x0 = t11;
                goto L_1ED82B4;
            }
            t12 = Pixelfactor.IP.Engine.Fleet.GetPilotFleetFormationSectorPosition(fleet, MEM64(MEM64(this + 0x140) + 0x58));
            if (t11 == 0) {
                x0 = t12;
                goto L_1ED82AC;
            }
            UnityEngine.Transform.set_localPosition(t11, 0);
            goto L_1ED8220;
            L_1ED8274:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1ED8280:
            return;
            L_1ED82A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED82AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED82B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED82B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED82B8:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_1ED82D4;
            L_1ED82D4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1ED8308;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t13) == 0) goto L_1ED8280;
            il2cpp_helper_0xAF5570(MEM64(t13));
            x19 = x0;
            L_1ED8308:
            x20 = 0;
            goto L_1ED8314;
            L_1ED8314:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1ED832C;
            _Unwind_Resume(x19);
            L_1ED832C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1ED7C7C Offset: 0x1ED7C7C
        private Unit CreateUnit(SkirmishTeamParamsItem skirmishTeamParamsItem)
        {
            t1 = Pixelfactor.IP.Scenarios.SkirmishWorld.spawnUnit(this, skirmishTeamParamsItem, MEM64(this + 0xF8));
            if (t1 == 0) {
                x0 = t1;
                goto L_1ED7D14;
            }
            t2 = UnityEngine.Component.get_transform(t1);
            if (*(0x3B0666F) != 0) {
                x0 = t2;
                x19 = t1;
                x20 = t2;
                goto L_1ED7CC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x19 = t1;
            x20 = t2;
            L_1ED7CC0:
            if (x20 == 0) goto L_1ED7D14;
            UnityEngine.Transform.set_localPosition(x20, 0);
            if (MEM64(x19 + 0x88) == 0) goto L_1ED7D14;
            MEM32(MEM64(x19 + 0x88) + 0x150) = (MEM32(MEM64(x19 + 0x88) + 0x150) + 0x45fa0000);
            return x19;
            L_1ED7D14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED7D18 Offset: 0x1ED7D18
        private GamePlayer CreatePlayer()
        {
            if ((*(0x3B0A8CB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1ED7D68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GamePlayer>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A8CB) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1ED7D68:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(this + 0x120);
                x20 = &slot(methodof(UnityEngine.Object.Instantiate<GamePlayer>()));
                goto L_1ED7D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(this + 0x120);
            x20 = &slot(methodof(UnityEngine.Object.Instantiate<GamePlayer>()));
            L_1ED7D84:
            t1 = UnityEngine.Object.Instantiate<object>(x19);
            if (t1 == 0) {
                x0 = t1;
                goto L_1ED7E58;
            }
            Pixelfactor.IP.Engine.GamePlayer.Awake(t1);
            if (MEM64(t1 + 0x48) == 0) {
                x0 = MEM64(t1 + 0x48);
                goto L_1ED7E58;
            }
            Pixelfactor.IP.Engine.Person.Init(MEM64(t1 + 0x48));
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = t1;
                x20 = MEM64(t1 + 0x48);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1ED7DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = t1;
            x20 = MEM64(t1 + 0x48);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1ED7DCC:
            if (*(0x3B07B16) != 0) goto L_1ED7DEC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1ED7DEC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1ED7E00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1ED7E00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1ED7E58;
            if (x20 == 0) goto L_1ED7E58;
            MEM64(x20 + 0xA8) = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x308);
            IL2CPP_WRITE_BARRIER((x20 + 0xA8), MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x308));
            MEM64(x20 + 0xA0) = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x308);
            IL2CPP_WRITE_BARRIER((x20 + 0xA0), MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x308));
            if (MEM64(x19 + 0x48) == 0) {
                x0 = MEM64(x19 + 0x48);
                goto L_1ED7E58;
            }
            Pixelfactor.IP.Engine.Person.RefreshName(MEM64(x19 + 0x48));
            return x19;
            L_1ED7E58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED8338 Offset: 0x1ED8338
        private Unit spawnUnit(SkirmishTeamParamsItem item, Sector sector)
        {
            if ((*(0x3B0A8CC) & 1) != 0) {
                x0 = this;
                x1 = item;
                x19 = item;
                x2 = sector;
                x20 = this;
                x21 = sector;
                goto L_1ED8388;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0A8CC) = 1;
            L_1ED8388:
            if (item == 0) goto L_1ED84EC;
            if (MEM64(item + 0x10) == 0) goto L_1ED84EC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x22 = MEM64(MEM64(item + 0x10) + 0xC8);
                goto L_1ED83B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x22 = MEM64(MEM64(item + 0x10) + 0xC8);
            L_1ED83B0:
            t1 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnit(x22, sector, 0, 0, 0);
            if (MEM64(item + 0x18) == 0) {
                x0 = t1;
                x19 = t1;
                goto L_1ED83EC;
            }
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.InstallComponentsAddCargoAndRename(MEM64(item + 0x18), t1);
            x19 = t1;
            goto L_1ED8414;
            L_1ED83EC:
            if (x19 == 0) goto L_1ED84EC;
            if (MEM64(x19 + 0x88) == 0) {
                x0 = MEM64(x19 + 0x88);
                goto L_1ED84EC;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.InstallDefaultComponents(MEM64(x19 + 0x88), 0);
            if (MEM64(x19 + 0x88) == 0) {
                x0 = MEM64(x19 + 0x88);
                goto L_1ED84EC;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.AddDefaultCargoLoadout(MEM64(x19 + 0x88));
            L_1ED8414:
            if (this.scenarioData == 0) goto L_1ED84EC;
            if (MEM8(this.scenarioData + 0x48) == 0) goto L_1ED84D8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1ED843C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1ED843C:
            if (*(0x3B07B16) != 0) goto L_1ED845C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1ED845C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1ED8470;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1ED8470:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1ED84EC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1ED84EC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x180);
                goto L_1ED84A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x180);
            L_1ED84A0:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.ModUnit(x19, x20);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.AddUnitEquipment(x19, x20, 0);
            if (x19 == 0) goto L_1ED84EC;
            if (MEM64(x19 + 0x88) == 0) {
                x0 = MEM64(x19 + 0x88);
                goto L_1ED84EC;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.FullyRechargeComponents(MEM64(x19 + 0x88));
            L_1ED84D8:
            return x19;
            L_1ED84EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED7E5C Offset: 0x1ED7E5C
        private Person CreateNpcPerson(Faction faction)
        {
            if ((*(0x3B0A8CD) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1ED7EA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<Person>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A8CD) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1ED7EA4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.AIPilotPrefab;
                x21 = &slot(methodof(UnityEngine.Object.Instantiate<Person>()));
                goto L_1ED7EC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.AIPilotPrefab;
            x21 = &slot(methodof(UnityEngine.Object.Instantiate<Person>()));
            L_1ED7EC0:
            t1 = UnityEngine.Object.Instantiate<object>(x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_1ED7F44;
            }
            Pixelfactor.IP.Engine.Person.Init(t1);
            Pixelfactor.IP.Engine.Person.set_Faction(t1, faction);
            MEM8(t1 + 0x70) = 1;
            Pixelfactor.IP.Engine.Person.RandomizeNameAndPersonalityAndAssignDialog(t1);
            Pixelfactor.IP.Engine.Person.AssignFirstPilotRankIfNull(t1);
            t2 = UnityEngine.Random.get_value();
            t3 = Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            MEM32(t1 + 0x98) = t3;
            return t1;
            L_1ED7F44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED7F48 Offset: 0x1ED7F48
        private NpcPilot CreateNpcPilot(Person npcPerson)
        {
            if ((*(0x3B0A8CE) & 1) != 0) {
                x0 = this;
                x1 = npcPerson;
                x19 = this;
                x20 = npcPerson;
                goto L_1ED7F78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<NpcPilot>()));
            *(0x3B0A8CE) = 1;
            L_1ED7F78:
            if (npcPerson == 0) goto L_1ED8014;
            t1 = UnityEngine.Component.GetComponent<object>(npcPerson);
            if (t1 == 0) {
                x0 = t1;
                goto L_1ED8014;
            }
            Pixelfactor.IP.Engine.NpcPilot.Init(t1);
            if (MEM64(t1 + 0xE0) == 0) goto L_1ED8014;
            MEM8(MEM64(t1 + 0xE0) + 0x25) = 0;
            t2 = UnityEngine.Random.get_value();
            MEM32(MEM64(t1 + 0xE0) + 0x18) = (t2 >= 0 ? ((min(t2, ?) * *(0x2B42324)) + *(0x2ADDBE0)) : *(0x2ADDBE0));
            t3 = UnityEngine.Random.Range(0, x1);
            if (MEM64(t1 + 0xE0) == 0) goto L_1ED8014;
            MEM32(MEM64(t1 + 0xE0) + 0x1C) = t3;
            MEM8(t1 + 0x44) = 1;
            return t1;
            L_1ED8014:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED746C Offset: 0x1ED746C
        private void PopulatePlayerCompatibleCargoClasses()
        {
            if ((*(0x3B0A8CF) & 1) != 0) {
                x19 = this;
                goto L_1ED7508;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, ProjectileClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, ProjectileClass>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, ProjectileClass>.ContainsKey()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ProjectileClass>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            *(0x3B0A8CF) = 1;
            L_1ED7508:
            if (this.playerCompatibleCargoClasses == 0) {
                x0 = this.playerCompatibleCargoClasses;
                goto L_1ED76E8;
            }
            System.Collections.Generic.Dictionary<object, object>.Clear(this.playerCompatibleCargoClasses);
            if (MEM64(this + 0xE0) == 0) {
                x0 = MEM64(this + 0xE0);
                goto L_1ED76E8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(this + 0xE0));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_1ED7550;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x26 = &slot(typeof(UnityEngine.Object));
            L_1ED7550:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1ED76EC;
            if (MEM64(this + 0xE0) == 0) {
                x0 = t2;
                goto L_1ED76E8;
            }
            if (MEM64(MEM64(this + 0xE0) + 0x4B0) == 0) {
                x0 = t2;
                goto L_1ED76E8;
            }
            if (MEM64(MEM64(MEM64(this + 0xE0) + 0x4B0) + 0x48) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0xE0) + 0x4B0) + 0x48);
                goto L_1ED76E8;
            }
            t3 = Pixelfactor.IP.Engine.Person.get_IsPilot(MEM64(MEM64(MEM64(this + 0xE0) + 0x4B0) + 0x48));
            if ((t3 & 1) == 0) goto L_1ED76EC;
            if (x20 == 0) {
                x0 = t3;
                goto L_1ED76E8;
            }
            if (MEM64(x20 + 0x88) == 0) {
                x0 = t3;
                goto L_1ED76E8;
            }
            x21 = 0;
            x27 = &slot(methodof(System.Collections.Generic.Dictionary<CargoClass, ProjectileClass>.Add()));
            x28 = &slot(methodof(System.Collections.Generic.Dictionary<CargoClass, ProjectileClass>.ContainsKey()));
            x8 = MEM64(x20 + 0x88);
            L_1ED75B0:
            if (MEM64(x8 + 0x178) == 0) {
                x0 = MEM64(x8 + 0x178);
                goto L_1ED76E8;
            }
            if (x21 >= MEM32(MEM64(x8 + 0x178) + 0x18)) goto L_1ED76EC;
            t4 = System.Collections.Generic.List<object>.get_Item(MEM64(x8 + 0x178), x21);
            if (t4 == 0) goto L_1ED75FC;
            if (MEM8(MEM64(t4) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C)) {
                x0 = t4;
                x10 = MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C);
                x8 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent);
                x9 = MEM64(t4);
                goto L_1ED7604;
            }
            L_1ED75FC:
            x22 = 0;
            goto L_1ED7618;
            L_1ED7604:
            x22 = (MEM64((MEM64(x9 + 0xC8) + x10) - 0x8) == x8 ? x0 : 0);
            L_1ED7618:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1ED7628;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1ED7628:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1ED76DC;
            }
            if (x22 == 0) {
                x0 = t5;
                goto L_1ED76E8;
            }
            if (MEM64(x22 + 0x88) == 0) {
                x0 = t5;
                goto L_1ED76E8;
            }
            x23 = 0;
            x8 = MEM64(x22 + 0x88);
            L_1ED764C:
            if (MEM64(x8 + 0x108) == 0) {
                x0 = MEM64(x8 + 0x108);
                goto L_1ED76E8;
            }
            if (x23 >= MEM32(MEM64(x8 + 0x108) + 0x18)) {
                x0 = MEM64(x8 + 0x108);
                goto L_1ED76DC;
            }
            t6 = System.Collections.Generic.List<object>.get_Item(MEM64(x8 + 0x108), x23);
            if (t6 == 0) {
                x0 = t6;
                goto L_1ED76E8;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = t6;
                x25 = MEM64(t6 + 0x38);
                goto L_1ED7688;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = t6;
            x25 = MEM64(t6 + 0x38);
            L_1ED7688:
            t7 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1ED76CC;
            }
            if (this.playerCompatibleCargoClasses == 0) {
                x0 = this.playerCompatibleCargoClasses;
                goto L_1ED76E8;
            }
            t8 = System.Collections.Generic.Dictionary<object, object>.ContainsKey(this.playerCompatibleCargoClasses, MEM64(x24 + 0x38));
            if ((t8 & 1) != 0) {
                x0 = t8;
                goto L_1ED76CC;
            }
            if (this.playerCompatibleCargoClasses == 0) {
                x0 = this.playerCompatibleCargoClasses;
                goto L_1ED76E8;
            }
            System.Collections.Generic.Dictionary<object, object>.Add(this.playerCompatibleCargoClasses, MEM64(x24 + 0x38), x24);
            L_1ED76CC:
            if (MEM64(x22 + 0x88) != 0) {
                x23 = (x23 + 1);
                x8 = MEM64(x22 + 0x88);
                goto L_1ED764C;
            }
            goto L_1ED76E8;
            L_1ED76DC:
            if (MEM64(x20 + 0x88) != 0) {
                x21 = (x21 + 1);
                x8 = MEM64(x20 + 0x88);
                goto L_1ED75B0;
            }
            L_1ED76E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED76EC:
            return;
        }

        // RVA: 0x1ED84F0 Offset: 0x1ED84F0
        public override void OnPlayerUnitChanged(EngineASX engineASX, Unit oldUnit)
        {
            if ((*(0x3B0A8D0) & 1) != 0) {
                x19 = oldUnit;
                x20 = this;
                x21 = engineASX;
                x22 = 0x3b0a000;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1ED8570;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Person>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Person>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Person>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A8D0) = 1;
            x22 = 0x3b0a000;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1ED8570:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            Pixelfactor.IP.Engine.WorldBase.OnPlayerUnitChanged(this, engineASX, oldUnit);
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1ED859C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1ED859C:
            t1 = UnityEngine.Object.op_Inequality(oldUnit, 0);
            if ((t1 & 1) == 0) goto L_1ED86E0;
            if (oldUnit == 0) {
                x0 = t1;
                goto L_1ED86F4;
            }
            if (MEM8(oldUnit + 0x30) == 0) goto L_1ED86E0;
            if (MEM64(oldUnit + 0x88) == 0) {
                x0 = t1;
                goto L_1ED86F4;
            }
            if (MEM64(MEM64(oldUnit + 0x88) + 0xE0) == 0) {
                x0 = MEM64(MEM64(oldUnit + 0x88) + 0xE0);
                goto L_1ED86F4;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(oldUnit + 0x88) + 0xE0));
            local_20 = local_8;
            local_30 = local_18;
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Person>.Dispose()));
                goto L_1ED86D4;
            }
            if (MEM64(oldUnit + 0x88) == 0) {
                x0 = MEM64(oldUnit + 0x88);
                x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Person>.Dispose()));
                goto L_1ED86F8;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotPerson(MEM64(oldUnit + 0x88), local_18);
            if (MEM64(oldUnit + 0x88) == 0) {
                x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Person>.Dispose()));
                goto L_1ED86FC;
            }
            if (MEM64(MEM64(oldUnit + 0x88) + 0x140) == 0) {
                x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Person>.Dispose()));
                goto L_1ED8700;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(oldUnit + 0x88) + 0x140) + 0x58);
                x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Person>.Dispose()));
                goto L_1ED8648;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(MEM64(oldUnit + 0x88) + 0x140) + 0x58);
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Person>.Dispose()));
            L_1ED8648:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1ED8688;
            }
            if (MEM64(oldUnit + 0x88) == 0) {
                x0 = t4;
                goto L_1ED8714;
            }
            t5 = Pixelfactor.IP.Scenarios.SkirmishWorld.CreateNpcPilot(this, MEM64(MEM64(oldUnit + 0x88) + 0x140));
            if (MEM64(MEM64(oldUnit + 0x88) + 0x140) == 0) {
                x0 = t5;
                x1 = t5;
                goto L_1ED8718;
            }
            MEM64(MEM64(MEM64(oldUnit + 0x88) + 0x140) + 0x58) = t5;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(oldUnit + 0x88) + 0x140) + 0x58), t5);
            L_1ED8688:
            if (MEM64(oldUnit + 0x88) == 0) goto L_1ED8704;
            if (MEM64(MEM64(oldUnit + 0x88) + 0x140) == 0) goto L_1ED8708;
            if (MEM64(MEM64(MEM64(oldUnit + 0x88) + 0x140) + 0x58) == 0) goto L_1ED870C;
            t6 = Pixelfactor.IP.Engine.NpcPilot.get_Faction(MEM64(MEM64(MEM64(oldUnit + 0x88) + 0x140) + 0x58));
            if (t6 == 0) {
                x0 = t6;
                goto L_1ED8710;
            }
            t7 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(t6 + 0x1A8));
            Pixelfactor.IP.Engine.NpcPilot.set_Fleet(MEM64(MEM64(MEM64(oldUnit + 0x88) + 0x140) + 0x58), t7);
            L_1ED86D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1ED86E0:
            return;
            L_1ED86F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED86F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED86FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED8700:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED8704:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED8708:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED870C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED8710:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED8714:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED8718:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ED874C;
            L_1ED874C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1ED8780;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_1ED86E0;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_1ED8780:
            x20 = 0;
            goto L_1ED878C;
            L_1ED878C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1ED87A4;
            _Unwind_Resume(x19);
            L_1ED87A4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1ED87B0 Offset: 0x1ED87B0
        public override void OnPlayerFleetCreated(Fleet fleet)
        {
            Pixelfactor.IP.Engine.WorldBase.OnPlayerFleetCreated(this, fleet);
            if (fleet == 0) goto L_1ED87E8;
            if (MEM64(fleet + 0xC8) == 0) goto L_1ED87E8;
            MEM32(MEM64(fleet + 0xC8) + 0x28) = 0x7f7fffff;
            MEM64(MEM64(fleet + 0xC8) + 0x20) = *(0x2B42350);
            return;
            L_1ED87E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED87EC Offset: 0x1ED87EC
        public void .ctor()
        {
            if ((*(0x3B0A8D1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<Faction>));
                goto L_1ED8850;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CargoClass, ProjectileClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<CargoClass, ProjectileClass>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Faction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldBase));
            *(0x3B0A8D1) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Faction>));
            L_1ED8850:
            this.MaxNpcRestrictedWeaponUsage = 0x3f000000;
            this.PlayerUnitFudgePosition = *(0x2B423B0);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1ED8918;
            System.Collections.Generic.List<object>.ctor(x0);
            this.activeAIFactions = x0;
            IL2CPP_WRITE_BARRIER((this + 0x198), x0);
            this.MaxShipLootCount = *(0x2B423C0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<CargoClass, ProjectileClass>));
            if (x0 == 0) goto L_1ED8918;
            System.Collections.Generic.Dictionary<object, object>.ctor(x0);
            this.playerCompatibleCargoClasses = x0;
            IL2CPP_WRITE_BARRIER((this + 0x1d0), x0);
            this.ShipLootProbability = 0x3e800000;
            this.TeamDistanceFromOrigin = *(0x2B42358);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldBase) + 0xE0) != 0) goto L_1ED8904;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldBase));
            L_1ED8904:
            Pixelfactor.IP.Engine.WorldBase.ctor(this); // tail call
            return;
            L_1ED8918:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
