// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2052
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Faction_DiscoverUnits : EngineAction
    {
        // ---- Fields ----
        public List<Faction> SourceFactions; // 0x18
        public List<Unit> TargetUnits; // 0x20
        public bool DiscoverWormholeDestinations; // 0x28

        // ---- Methods ----

        // RVA: 0x2110214 Offset: 0x2110214
        public override ActionType get_Type()
        {
            return 0xa410;
        }

        // RVA: 0x211021C Offset: 0x211021C
        public override void Execute()
        {
            if ((*(0x3B0BCE4) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0b000;
                goto L_21102BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCE4) = 1;
            x20 = 0x3b0b000;
            L_21102BC:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (this.SourceFactions == 0) {
                x0 = this.SourceFactions;
                goto L_21104FC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.SourceFactions);
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            L_2110334:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2110498;
            }
            if (this.TargetUnits == 0) {
                x0 = this.TargetUnits;
                goto L_21104F0;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(this.TargetUnits);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            L_211036C:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_211041C;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_2110390;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_2110390:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_211036C;
            }
            if (x20 == 0) {
                x0 = t5;
                goto L_2110434;
            }
            t6 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(x20);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_211036C;
            }
            if (x28 == 0) {
                x0 = t6;
                goto L_211043C;
            }
            if (MEM64(x28 + 0xA0) == 0) {
                x0 = MEM64(x28 + 0xA0);
                goto L_2110444;
            }
            t7 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(x28 + 0xA0), x20, 1);
            if (this.DiscoverWormholeDestinations == 0) {
                x0 = t7;
                goto L_211036C;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0xB8);
                goto L_21103F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = MEM64(x20 + 0xB8);
            L_21103F0:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_211036C;
            }
            if (MEM64(x28 + 0xA0) == 0) {
                x0 = MEM64(x28 + 0xA0);
                goto L_211044C;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.EnterWormhole(MEM64(x28 + 0xA0), MEM64(x20 + 0xB8));
            goto L_211036C;
            L_211041C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x20 = 0;
                goto L_2110334;
            }
            x20 = 0;
            goto L_21104F4;
            L_2110434:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21104F0;
            L_211043C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21104F0;
            L_2110444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21104F0;
            L_211044C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21104F0;
            L_2110498:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_21104A4:
            return;
            L_21104F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21104F4:
            il2cpp_helper_0xAF5570(x20);
            L_21104FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_211051C;
            L_211051C:
            if (x1 != 1) goto L_2110548;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t9) == 0) goto L_21104A4;
            il2cpp_helper_0xAF5570(MEM64(t9));
            L_2110548:
            x19 = 0;
            x20 = x0;
            goto L_2110558;
            L_2110558:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_2110570;
            _Unwind_Resume(x20);
            L_2110570:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x211057C Offset: 0x211057C
        public void .ctor()
        {
            if ((*(0x3B0BCE5) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<Faction>));
                goto L_21105D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Faction>));
            *(0x3B0BCE5) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<Faction>));
            L_21105D4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2110658;
            System.Collections.Generic.List<object>.ctor(x0);
            this.SourceFactions = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Unit>));
            if (x0 == 0) goto L_2110658;
            System.Collections.Generic.List<object>.ctor(x0);
            this.TargetUnits = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            this.DiscoverWormholeDestinations = 1;
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
            L_2110658:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
