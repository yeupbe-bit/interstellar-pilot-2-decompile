// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Triggers
// TypeDefIndex: 1624
// ============================================================================
namespace Pixelfactor.IP.Engine.Triggers
{
    public class Trigger_Player_NoHostileFactions : TriggerBase
    {
        // ---- Methods ----

        // RVA: 0x2023D34 Offset: 0x2023D34
        public override TriggerType get_Type()
        {
            return 0x4268;
        }

        // RVA: 0x2023D3C Offset: 0x2023D3C
        protected override bool evaluate(EngineASX engine)
        {
            if ((*(0x3B0B4FC) & 1) != 0) {
                x0 = this;
                x1 = engine;
                x19 = engine;
                goto L_2023DA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B4FC) = 1;
            L_2023DA4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (engine == 0) goto L_2023F28;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(engine + 0x4B0);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2023DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(engine + 0x4B0);
            x23 = &slot(typeof(UnityEngine.Object));
            L_2023DCC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2023EE4;
            if (MEM64(engine + 0x4B0) == 0) {
                x0 = MEM64(engine + 0x4B0);
                goto L_2023F28;
            }
            t2 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(engine + 0x4B0));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t2;
                goto L_2023E08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t2;
            L_2023E08:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2023EE4;
            if (MEM64(engine + 0x458) == 0) {
                x0 = MEM64(engine + 0x458);
                goto L_2023F28;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(engine + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            L_2023E58:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2023EEC;
            }
            if (MEM64(engine + 0x4B0) == 0) {
                x0 = MEM64(engine + 0x4B0);
                goto L_2023F1C;
            }
            t6 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(engine + 0x4B0));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t6;
                goto L_2023E90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t6;
            L_2023E90:
            t7 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_2023E58;
            }
            if (MEM64(engine + 0x4B0) == 0) {
                x0 = MEM64(engine + 0x4B0);
                goto L_2023F24;
            }
            t8 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(engine + 0x4B0));
            if (x20 == 0) {
                x0 = t8;
                x1 = t8;
                goto L_2023F20;
            }
            t9 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(x20, t8);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_2023E58;
            }
            t10 = Pixelfactor.IP.Engine.Factions.Faction.AnyValidShipsAndStations(x20);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_2023E58;
            }
            x0 = t10;
            x19 = 5;
            goto L_2023EF0;
            L_2023EE4:
            x0 = 1;
            goto L_2023F04;
            L_2023EEC:
            x19 = 2;
            L_2023EF0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2023EFC:
            x0 = (x19 != 5 ? 1 : 0);
            L_2023F04:
            return x0;
            L_2023F1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2023F20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2023F24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2023F28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2023F4C;
            L_2023F4C:
            if (x1 != 1) {
                x19 = x0;
                goto L_2023F80;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t11) != 0) {
                x20 = MEM64(t11);
                goto L_2023F88;
            }
            x19 = 0;
            goto L_2023EFC;
            L_2023F80:
            x20 = 0;
            goto L_2023F94;
            L_2023F88:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_2023F94:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2023FAC;
            _Unwind_Resume(x19);
            L_2023FAC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2023FB8 Offset: 0x2023FB8
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
