// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scenarios
// TypeDefIndex: 997
// ============================================================================
namespace Pixelfactor.IP.Scenarios
{
    public class UniverseWorld : WorldAdvanced
    {
        // ---- Fields ----
        public UniverseScenarioData DefaultLoadData; // 0x1B0
        public TractorTurretClass ScavengerModeTractorTurretClass; // 0x1B8

        // ---- Methods ----

        // RVA: 0x1ED93E4 Offset: 0x1ED93E4
        public UniverseScenarioData GetUniverseScenarioData()
        {
            if ((*(0x3B0A8DE) & 1) != 0) {
                x19 = this;
                goto L_1ED9410;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UniverseScenarioData));
            *(0x3B0A8DE) = 1;
            L_1ED9410:
            if (MEM64(this + 0x100) == 0) {
                x0 = MEM64(this + 0x100);
                goto L_1ED9474;
            }
            if (MEM8(MEM64(MEM64(this + 0x100)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UniverseScenarioData) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.Engine.UniverseScenarioData);
                goto L_1ED9480;
            }
            if (MEM64((MEM64(MEM64(MEM64(this + 0x100)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UniverseScenarioData) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.UniverseScenarioData)) {
                x1 = typeof(Pixelfactor.IP.Engine.UniverseScenarioData);
                goto L_1ED9480;
            }
            if (MEM8(MEM64(MEM64(this + 0x100)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.UniverseScenarioData) + 0x12C)) {
                x0 = MEM64(this + 0x100);
                x1 = typeof(Pixelfactor.IP.Engine.UniverseScenarioData);
                goto L_1ED94CC;
            }
            if (MEM64((MEM64(MEM64(MEM64(this + 0x100)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.UniverseScenarioData) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.UniverseScenarioData)) {
                x0 = MEM64(this + 0x100);
                x1 = typeof(Pixelfactor.IP.Engine.UniverseScenarioData);
                goto L_1ED94CC;
            }
            x0 = MEM64(this + 0x100);
            L_1ED9474:
            return x0;
            L_1ED9480:
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Ooops.. looks like you are trying to start a new universe game but there is no valid scenario data." /* string literal */);
            System.Exception.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Scenarios.UniverseWorld.GetUniverseScenarioData()));
            il2cpp_helper_0xB0EA70(x0);
            L_1ED94CC:
            il2cpp_helper_0xB0EE7C(x0);
        }

        // RVA: 0x1ED94D0 Offset: 0x1ED94D0
        protected override void OnInit()
        {
            Pixelfactor.IP.Engine.World.OnInit(this);
            if (MEM64(this + 0xE0) == 0) goto L_1ED950C;
            if (MEM64(MEM64(this + 0xE0) + 0x440) == 0) goto L_1ED950C;
            if (MEM8(MEM64(MEM64(this + 0xE0) + 0x440) + 0xCC) == 0) goto L_1ED9504;
            Pixelfactor.IP.Scenarios.UniverseWorld.TrimTraderCargos(this); // tail call
            return;
            L_1ED9504:
            return;
            L_1ED950C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED9510 Offset: 0x1ED9510
        private void TrimTraderCargos()
        {
            if ((*(0x3B0A8DF) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1ED9578;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoTrader>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A8DF) = 1;
            L_1ED9578:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM64(this + 0xE0) == 0) goto L_1ED9674;
            if (MEM64(MEM64(this + 0xE0) + 0x608) == 0) {
                x0 = MEM64(MEM64(this + 0xE0) + 0x608);
                goto L_1ED9674;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this + 0xE0) + 0x608));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<CargoTrader>.MoveNext()));
            x25 = &slot(typeof(UnityEngine.Object));
            L_1ED95CC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1ED9644;
            }
            if (0x3b0a000 == 0) {
                x0 = t2;
                goto L_1ED9668;
            }
            t3 = Pixelfactor.IP.Engine.CargoTrader.get_Unit(0x3b0a000);
            if (t3 == 0) {
                x0 = t3;
                goto L_1ED966C;
            }
            if (MEM64(this + 0xE0) == 0) {
                x0 = t3;
                goto L_1ED9670;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(this + 0xE0));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = 0x3b0a000;
                x21 = MEM64(t3 + 0xA8);
                x22 = t4;
                goto L_1ED9620;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = 0x3b0a000;
            x21 = MEM64(t3 + 0xA8);
            x22 = t4;
            L_1ED9620:
            t5 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1ED95CC;
            }
            t6 = Pixelfactor.IP.Engine.TraderCargoTrimmer.Trim(x20);
            x0 = t6;
            goto L_1ED95CC;
            L_1ED9644:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1ED9650:
            return;
            L_1ED9668:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED966C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED9670:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED9674:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ED9694;
            L_1ED9694:
            if (x1 != 1) {
                x19 = x0;
                goto L_1ED96C8;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_1ED9650;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1ED96C8:
            x20 = 0;
            goto L_1ED96D4;
            L_1ED96D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1ED96EC;
            _Unwind_Resume(x19);
            L_1ED96EC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1ED96F8 Offset: 0x1ED96F8
        protected override ScenarioLoadData CreateDefaultLoadData()
        {
            return this.DefaultLoadData;
        }

        // RVA: 0x1ED9700 Offset: 0x1ED9700
        public void .ctor()
        {
            Pixelfactor.IP.Engine.WorldAdvanced.ctor(this); // tail call
            return;
        }
    }
}
