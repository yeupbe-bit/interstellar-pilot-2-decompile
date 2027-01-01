// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1960
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAttitudeSetupGlobal : FactionAttitudeSetup
    {
        // ---- Methods ----

        // RVA: 0x20EEE48 Offset: 0x20EEE48
        protected override void apply(EngineASX engine, Faction sourceFaction, bool forceTwoWay)
        {
            if ((*(0x3B0BBC8) & 1) != 0) {
                x1 = engine;
                x19 = sourceFaction;
                x2 = sourceFaction;
                x20 = engine;
                x21 = this;
                x22 = forceTwoWay;
                x23 = &slot(typeof(UnityEngine.Object));
                x3 = forceTwoWay;
                goto L_20EEEDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot applying global faction attitude. Source faction is null. Source FactionClass: " /* string literal */);
            *(0x3B0BBC8) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20EEEDC:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20EEEF4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20EEEF4:
            t1 = UnityEngine.Object.op_Inequality(sourceFaction, 0);
            if ((t1 & 1) == 0) goto L_20EEFE4;
            if (engine == 0) {
                x0 = t1;
                goto L_20EEFA8;
            }
            if (MEM64(engine + 0x458) == 0) {
                x0 = MEM64(engine + 0x458);
                goto L_20EEFA8;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(engine + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x22 = (forceTwoWay & 1);
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            L_20EEF4C:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20EEF90;
            }
            if (local_18 == 0) {
                x0 = t3;
                x3 = local_18;
                goto L_20EEFA0;
            }
            if (sourceFaction == 0) {
                x0 = t3;
                x3 = local_18;
                goto L_20EEFA4;
            }
            if (MEM32(local_18 + 0x1F4) == MEM32(sourceFaction + 0x1F4)) {
                x0 = t3;
                x3 = local_18;
                goto L_20EEF4C;
            }
            Pixelfactor.IP.Engine.Factions.FactionAttitudeSetup.ApplyToFaction(this, engine, sourceFaction, local_18, x22);
            goto L_20EEF4C;
            L_20EEF90:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_20EF048;
            L_20EEFA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EEFA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EEFA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20EEFB8;
            L_20EEFB8:
            if (x1 != 1) {
                x20 = x0;
                goto L_20EF060;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) != 0) {
                x21 = MEM64(t4);
                goto L_20EF068;
            }
            L_20EEFE4:
            if (sourceFaction == 0) {
                x20 = "Cannot applying global faction attitude. Source faction is null. Source FactionClass: " /* string literal */;
                x21 = &slot(typeof(UnityEngine.Debug));
                goto L_20EF014;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(sourceFaction) + 0x168))(sourceFaction, MEM64(MEM64(sourceFaction) + 0x170), x2, x3, x4, x5, x6, x7);
            x1 = t6;
            x20 = "Cannot applying global faction attitude. Source faction is null. Source FactionClass: " /* string literal */;
            x21 = &slot(typeof(UnityEngine.Debug));
            goto L_20EF018;
            L_20EF014:
            x1 = 0;
            L_20EF018:
            t7 = System.String.Concat(x20, x1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t7;
                goto L_20EF03C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t7;
            L_20EF03C:
            UnityEngine.Debug.LogWarning(x19);
            L_20EF048:
            return;
            L_20EF060:
            x21 = 0;
            goto L_20EF074;
            L_20EF068:
            il2cpp_helper_0xAF5570(x21);
            x20 = x0;
            L_20EF074:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20EF08C;
            _Unwind_Resume(x20);
            L_20EF08C:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20EF098 Offset: 0x20EF098
        public void .ctor()
        {
            MEM32(this + 0x18) = 0x3f000000;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
