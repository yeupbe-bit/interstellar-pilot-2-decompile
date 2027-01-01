// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 2007
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionWarDeclaration
    {
        // ---- Fields ----
        private double <TimeOfDeclaration>k__BackingField; // 0x10
        private Faction <Aggressor>k__BackingField; // 0x18
        private Faction <Defender>k__BackingField; // 0x20
        private FactionWarMotivation <WarMotivation>k__BackingField; // 0x28
        private List<Faction> <DefenderFactionsJoined>k__BackingField; // 0x30
        private List<Faction> <AggressorFactionsJoined>k__BackingField; // 0x38
        private List<Faction> <DefenderFactionsRequestedToJoin>k__BackingField; // 0x40
        private List<Faction> <AggressorFactionsRequestedToJoin>k__BackingField; // 0x48

        // ---- Methods ----

        // RVA: 0x2103C9C Offset: 0x2103C9C
        public double get_TimeOfDeclaration()
        {
            return this;
        }

        // RVA: 0x2103CA4 Offset: 0x2103CA4
        public void set_TimeOfDeclaration(double value)
        {
            this.<TimeOfDeclaration>k__BackingField = f0;
            return;
        }

        // RVA: 0x2103CAC Offset: 0x2103CAC
        public Faction get_Aggressor()
        {
            return this.<Aggressor>k__BackingField;
        }

        // RVA: 0x2103CB4 Offset: 0x2103CB4
        public void set_Aggressor(Faction value)
        {
            this.<Aggressor>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x2103CBC Offset: 0x2103CBC
        public Faction get_Defender()
        {
            return this.<Defender>k__BackingField;
        }

        // RVA: 0x2103CC4 Offset: 0x2103CC4
        public void set_Defender(Faction value)
        {
            this.<Defender>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x2103CCC Offset: 0x2103CCC
        public FactionWarMotivation get_WarMotivation()
        {
            return this.<WarMotivation>k__BackingField;
        }

        // RVA: 0x2103CD4 Offset: 0x2103CD4
        public void set_WarMotivation(FactionWarMotivation value)
        {
            this.<WarMotivation>k__BackingField = value;
            return;
        }

        // RVA: 0x2103CDC Offset: 0x2103CDC
        public List<Faction> get_DefenderFactionsJoined()
        {
            return this.<DefenderFactionsJoined>k__BackingField;
        }

        // RVA: 0x2103CE4 Offset: 0x2103CE4
        public void set_DefenderFactionsJoined(List<Faction> value)
        {
            this.<DefenderFactionsJoined>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x30), value); // tail call
            return;
        }

        // RVA: 0x2103CEC Offset: 0x2103CEC
        public List<Faction> get_AggressorFactionsJoined()
        {
            return this.<AggressorFactionsJoined>k__BackingField;
        }

        // RVA: 0x2103CF4 Offset: 0x2103CF4
        public void set_AggressorFactionsJoined(List<Faction> value)
        {
            this.<AggressorFactionsJoined>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x38), value); // tail call
            return;
        }

        // RVA: 0x2103CFC Offset: 0x2103CFC
        public List<Faction> get_DefenderFactionsRequestedToJoin()
        {
            return this.<DefenderFactionsRequestedToJoin>k__BackingField;
        }

        // RVA: 0x2103D04 Offset: 0x2103D04
        public void set_DefenderFactionsRequestedToJoin(List<Faction> value)
        {
            this.<DefenderFactionsRequestedToJoin>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
        }

        // RVA: 0x2103D0C Offset: 0x2103D0C
        public List<Faction> get_AggressorFactionsRequestedToJoin()
        {
            return this.<AggressorFactionsRequestedToJoin>k__BackingField;
        }

        // RVA: 0x2103D14 Offset: 0x2103D14
        public void set_AggressorFactionsRequestedToJoin(List<Faction> value)
        {
            this.<AggressorFactionsRequestedToJoin>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x48), value); // tail call
            return;
        }

        // RVA: 0x2103D1C Offset: 0x2103D1C
        public IEnumerable<Faction> GetDefendersDeclinedToJoin()
        {
            if ((*(0x3B0BC8A) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Func<Faction, bool>));
                goto L_2103D6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionWarDeclaration.<GetDefendersDeclinedToJoin>b__32_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, bool>));
            *(0x3B0BC8A) = 1;
            x21 = &slot(typeof(System.Func<Faction, bool>));
            L_2103D6C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2103DBC;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Factions.FactionWarDeclaration.<GetDefendersDeclinedToJoin>b__32_0()));
            return System.Linq.Enumerable.Where<object>(this.<DefenderFactionsRequestedToJoin>k__BackingField, x0); // tail call
            L_2103DBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2103DC0 Offset: 0x2103DC0
        public IEnumerable<Faction> GetAggressorsDeclinedToJoin()
        {
            if ((*(0x3B0BC8B) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Func<Faction, bool>));
                goto L_2103E10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionWarDeclaration.<GetAggressorsDeclinedToJoin>b__33_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, bool>));
            *(0x3B0BC8B) = 1;
            x21 = &slot(typeof(System.Func<Faction, bool>));
            L_2103E10:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2103E60;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Factions.FactionWarDeclaration.<GetAggressorsDeclinedToJoin>b__33_0()));
            return System.Linq.Enumerable.Where<object>(this.<AggressorFactionsRequestedToJoin>k__BackingField, x0); // tail call
            L_2103E60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2103E64 Offset: 0x2103E64
        public void Validate()
        {
            if ((*(0x3B0BC8C) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2103F48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Defender faction is null" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Aggressor faction is null" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Faction {0} has joined both sides of the war" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Defender friend faction {0} is the same as defender" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Aggressor friend faction {0} is the same as aggressor" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Defender friend faction {0} is the same as aggressor" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Aggressor friend faction {0} is the same as defender" /* string literal */);
            *(0x3B0BC8C) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2103F48:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.<Aggressor>k__BackingField;
                goto L_2103F64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.<Aggressor>k__BackingField;
            L_2103F64:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x24 = &slot(typeof(UnityEngine.Debug));
                goto L_2103FA4;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Aggressor faction is null" /* string literal */);
                x24 = &slot(typeof(UnityEngine.Debug));
                goto L_2103F98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Aggressor faction is null" /* string literal */);
            x24 = &slot(typeof(UnityEngine.Debug));
            L_2103F98:
            UnityEngine.Debug.LogError(MEM64(x20));
            L_2103FA4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.<Defender>k__BackingField;
                goto L_2103FB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.<Defender>k__BackingField;
            L_2103FB8:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_2103FF0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = &slot("Defender faction is null" /* string literal */);
                goto L_2103FE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = &slot("Defender faction is null" /* string literal */);
            L_2103FE4:
            UnityEngine.Debug.LogError(MEM64(x20));
            L_2103FF0:
            if (this.<DefenderFactionsJoined>k__BackingField == 0) {
                x0 = this.<DefenderFactionsJoined>k__BackingField;
                goto L_21042E8;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(this.<DefenderFactionsJoined>k__BackingField);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x23 = &slot("Defender friend faction {0} is the same as aggressor" /* string literal */);
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.List<Faction>.Contains()));
            x27 = &slot("Faction {0} has joined both sides of the war" /* string literal */);
            x28 = &slot("Defender friend faction {0} is the same as defender" /* string literal */);
            L_210404C:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_210415C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.<Aggressor>k__BackingField;
                goto L_2104074;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.<Aggressor>k__BackingField;
            L_2104074:
            t5 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t5 & 1) == 0) goto L_21040B8;
            t6 = System.String.Format(MEM64(x23), x20);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t6;
                goto L_21040AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t6;
            L_21040AC:
            UnityEngine.Debug.LogError(x21);
            L_21040B8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.<Defender>k__BackingField;
                goto L_21040CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.<Defender>k__BackingField;
            L_21040CC:
            t7 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t7 & 1) == 0) goto L_2104110;
            t8 = System.String.Format(MEM64(x28), x20);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t8;
                goto L_2104104;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t8;
            L_2104104:
            UnityEngine.Debug.LogError(x21);
            L_2104110:
            if (this.<AggressorFactionsJoined>k__BackingField == 0) {
                x0 = this.<AggressorFactionsJoined>k__BackingField;
                goto L_21042E0;
            }
            t9 = System.Collections.Generic.List<object>.Contains(this.<AggressorFactionsJoined>k__BackingField, x20);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_210404C;
            }
            t10 = System.String.Format(MEM64(x27), x20);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t10;
                goto L_210414C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t10;
            L_210414C:
            UnityEngine.Debug.LogError(x20);
            goto L_210404C;
            L_210415C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x28 = &slot("Aggressor friend faction {0} is the same as aggressor" /* string literal */);
            L_2104178:
            if (this.<AggressorFactionsJoined>k__BackingField == 0) {
                x0 = this.<AggressorFactionsJoined>k__BackingField;
                goto L_21042E8;
            }
            t11 = System.Collections.Generic.List<object>.GetEnumerator(this.<AggressorFactionsJoined>k__BackingField);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t11;
            L_21041A4:
            t12 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_21042B4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.<Aggressor>k__BackingField;
                goto L_21041CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.<Aggressor>k__BackingField;
            L_21041CC:
            t13 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t13 & 1) == 0) goto L_2104210;
            t14 = System.String.Format(MEM64(x28), x20);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t14;
                goto L_2104204;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t14;
            L_2104204:
            UnityEngine.Debug.LogError(x21);
            L_2104210:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.<Defender>k__BackingField;
                goto L_2104224;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.<Defender>k__BackingField;
            L_2104224:
            t15 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t15 & 1) == 0) goto L_2104268;
            t16 = System.String.Format(local_b0, x20);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t16;
                goto L_210425C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t16;
            L_210425C:
            UnityEngine.Debug.LogError(x21);
            L_2104268:
            if (this.<DefenderFactionsJoined>k__BackingField == 0) {
                x0 = this.<DefenderFactionsJoined>k__BackingField;
                goto L_21042E4;
            }
            t17 = System.Collections.Generic.List<object>.Contains(this.<DefenderFactionsJoined>k__BackingField, x20);
            if ((t17 & 1) == 0) {
                x0 = t17;
                goto L_21041A4;
            }
            t18 = System.String.Format(MEM64(x27), x20);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t18;
                goto L_21042A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t18;
            L_21042A4:
            UnityEngine.Debug.LogError(x20);
            goto L_21041A4;
            L_21042B4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_21042C0:
            return;
            L_21042E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21042E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21042E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            goto L_2104334;
            L_2104334:
            if (x1 != 1) goto L_210435C;
            t19 = __cxa_begin_catch(x0);
            t20 = __cxa_end_catch(t19);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t19) == 0) goto L_21042C0;
            x20 = MEM64(t19);
            goto L_21043C8;
            L_210435C:
            x19 = x0;
            x20 = 0;
            goto L_210436C;
            L_210436C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 == 0) goto L_21043F8;
            il2cpp_helper_0xAF5570(x20);
            goto L_2104394;
            L_2104394:
            if (x1 != 1) goto L_21043D0;
            t21 = __cxa_begin_catch(x0);
            t22 = __cxa_end_catch(t21);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t21) == 0) {
                x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
                x28 = &slot("Aggressor friend faction {0} is the same as aggressor" /* string literal */);
                goto L_2104178;
            }
            x20 = MEM64(t21);
            L_21043C8:
            il2cpp_helper_0xAF5570(x20);
            L_21043D0:
            x19 = x0;
            x20 = 0;
            goto L_21043E0;
            L_21043E0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2104400;
            L_21043F8:
            _Unwind_Resume(x19);
            L_2104400:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x210440C Offset: 0x210440C
        public void .ctor()
        {
            this.<WarMotivation>k__BackingField = -1;
            System.Object.ctor(this); // tail call
            return;
        }

        // RVA: 0x210441C Offset: 0x210441C
        private bool <GetDefendersDeclinedToJoin>b__32_0(Faction e)
        {
            if ((*(0x3B0BC8D) & 1) != 0) {
                x1 = e;
                x19 = e;
                x20 = this;
                goto L_210444C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.Contains()));
            *(0x3B0BC8D) = 1;
            L_210444C:
            if (this.<DefenderFactionsJoined>k__BackingField == 0) {
                x0 = this.<DefenderFactionsJoined>k__BackingField;
                goto L_210447C;
            }
            t1 = System.Collections.Generic.List<object>.Contains(this.<DefenderFactionsJoined>k__BackingField, e);
            return ((-t1) & 1);
            L_210447C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2104480 Offset: 0x2104480
        private bool <GetAggressorsDeclinedToJoin>b__33_0(Faction e)
        {
            if ((*(0x3B0BC8E) & 1) != 0) {
                x1 = e;
                x19 = e;
                x20 = this;
                goto L_21044B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.Contains()));
            *(0x3B0BC8E) = 1;
            L_21044B0:
            if (this.<AggressorFactionsJoined>k__BackingField == 0) {
                x0 = this.<AggressorFactionsJoined>k__BackingField;
                goto L_21044E0;
            }
            t1 = System.Collections.Generic.List<object>.Contains(this.<AggressorFactionsJoined>k__BackingField, e);
            return ((-t1) & 1);
            L_21044E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
