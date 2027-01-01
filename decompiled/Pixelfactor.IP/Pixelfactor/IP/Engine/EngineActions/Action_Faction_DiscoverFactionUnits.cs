// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2051
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Faction_DiscoverFactionUnits : EngineAction
    {
        // ---- Fields ----
        public Faction SourceFaction; // 0x18
        public List<Faction> TargetFactions; // 0x20

        // ---- Methods ----

        // RVA: 0x210FEE0 Offset: 0x210FEE0
        public override ActionType get_Type()
        {
            return 0xa028;
        }

        // RVA: 0x210FEE8 Offset: 0x210FEE8
        public override void Execute()
        {
            if ((*(0x3B0BCE2) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_210FF74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCE2) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_210FF74:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.SourceFaction;
                goto L_210FF9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.SourceFaction;
            L_210FF9C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2110138;
            if (this.TargetFactions == 0) {
                x0 = t1;
                goto L_2110154;
            }
            x20 = 0;
            x23 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List<Faction>.get_Item()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x8 = this.TargetFactions;
            L_210FFDC:
            if (x20 >= MEM32(x8 + 0x18)) goto L_2110138;
            t2 = System.Collections.Generic.List<object>.get_Item(x8, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t2;
                goto L_2110010;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t2;
            L_2110010:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21100C8;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_2110154;
            }
            if (MEM64(x21 + 0x1F8) == 0) {
                x0 = MEM64(x21 + 0x1F8);
                goto L_2110154;
            }
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(x21 + 0x1F8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_211004C:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_21100BC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2110070;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2110070:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_211004C;
            }
            if (x21 == 0) {
                x0 = t6;
                goto L_21100D8;
            }
            t7 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(x21);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_211004C;
            }
            if (this.SourceFaction == 0) {
                x0 = t7;
                goto L_21100E0;
            }
            if (MEM64(this.SourceFaction + 0xA0) == 0) {
                x0 = MEM64(this.SourceFaction + 0xA0);
                goto L_21100E8;
            }
            t8 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(this.SourceFaction + 0xA0), x21, 1);
            x0 = t8;
            goto L_211004C;
            L_21100BC:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_21100C8:
            if (this.TargetFactions != 0) {
                x20 = (x20 + 1);
                x8 = this.TargetFactions;
                goto L_210FFDC;
            }
            goto L_2110154;
            L_21100D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2110154;
            L_21100E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2110154;
            L_21100E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2110154;
            L_2110138:
            return;
            L_2110154:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x19 = x0;
            x21 = 0;
            goto L_2110168;
            L_2110168:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_2110180;
            _Unwind_Resume(x19);
            L_2110180:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x211018C Offset: 0x211018C
        public void .ctor()
        {
            if ((*(0x3B0BCE3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<Faction>));
                goto L_21101CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Faction>));
            *(0x3B0BCE3) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<Faction>));
            L_21101CC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2110210;
            System.Collections.Generic.List<object>.ctor(x0);
            this.TargetFactions = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
            L_2110210:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
