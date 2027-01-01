// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Testing.Jobs
// TypeDefIndex: 966
// ============================================================================
namespace Pixelfactor.IP.Testing.Jobs
{
    public static class JobUtils
    {
        // ---- Methods ----

        // RVA: 0x1ECE9BC Offset: 0x1ECE9BC
        public static void RecalculateAllJobRewards()
        {
            if ((*(0x3B0A88E) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ECEA44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<MissionSpec>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<MissionSpec>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A88E) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ECEA44:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1ECEA54;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1ECEA54:
            if (*(0x3B067FB) != 0) goto L_1ECEA74;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1ECEA74:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1ECEA88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1ECEA88:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ECED4C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_Jobs(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1ECED4C;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<MissionSpec>);
                x19 = t1;
                goto L_1ECEADC;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<MissionSpec>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1ECEAC4:
            if (MEM64(x10 - 0x8) == x1) goto L_1ECEAEC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1ECEAC4;
            }
            L_1ECEADC:
            il2cpp_helper_0xB00148(x19);
            goto L_1ECEAF8;
            L_1ECEAEC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1ECEAF8:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x22 = &slot(typeof(System.IDisposable));
                goto L_1ECED50;
            }
            x0 = t2;
            x19 = t2;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<MissionSpec>));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = 0x3b07000;
            x27 = 1;
            L_1ECEB3C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1ECEB6C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1ECEB54:
            if (MEM64(x10 - 0x8) == x1) goto L_1ECEB7C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1ECEB54;
            }
            L_1ECEB6C:
            il2cpp_helper_0xB00148(x19);
            goto L_1ECEB88;
            L_1ECEB7C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1ECEB88:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1ECECBC;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1ECEBC8;
            }
            x0 = t3;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1ECEBB0:
            if (MEM64(x10 - 0x8) == x1) goto L_1ECEBD8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1ECEBB0;
            }
            L_1ECEBC8:
            il2cpp_helper_0xB00148(x19);
            goto L_1ECEBE4;
            L_1ECEBD8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1ECEBE4:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t4;
                goto L_1ECEC04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t4;
            L_1ECEC04:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1ECEB3C;
            }
            t6 = UnityEngine.Random.get_value();
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = t6;
                goto L_1ECEC34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = t6;
            L_1ECEC34:
            if (MEM8(x26 + 0xB16) != 0) goto L_1ECEC48;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x26 + 0xB16) = x27;
            L_1ECEC48:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1ECEC5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1ECEC5C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1ECED3C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1ECED40;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) == 0) goto L_1ECED44;
            t7 = powf(f8, MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x30));
            if (x21 == 0) goto L_1ECED48;
            t8 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x198))(x21, MEM64(MEM64(x21) + 0x1A0), x2, x3, x4, x5, x6, x7);
            MEM32(x21 + 0x44) = t8;
            t9 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x188))(x21, MEM64(MEM64(x21) + 0x190), x2, x3, x4, x5, x6, x7);
            MEM32(x21 + 0x40) = t9;
            x0 = t9;
            goto L_1ECEB3C;
            L_1ECECBC:
            x21 = 0;
            L_1ECECC0:
            if (x19 == 0) goto L_1ECED1C;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1ECECF4;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1ECECDC:
            if (MEM64(x10 - 0x8) == x1) goto L_1ECED04;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1ECECDC;
            }
            L_1ECECF4:
            il2cpp_helper_0xB00148(x19);
            goto L_1ECED10;
            L_1ECED04:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1ECED10:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1ECED1C:
            if (x21 != 0) goto L_1ECED54;
            return;
            L_1ECED3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ECED40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ECED44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ECED48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ECED4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ECED50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ECED54:
            il2cpp_helper_0xAF5570(x21);
            goto L_1ECED8C;
            L_1ECED8C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1ECEDAC;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            x0 = t12;
            x21 = MEM64(t11);
            goto L_1ECECC0;
            L_1ECEDAC:
            if (x19 == 0) {
                x21 = 0;
                goto L_1ECEE0C;
            }
            x21 = 0;
            L_1ECEDB4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1ECEDE4;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1ECEDCC:
            if (MEM64(x10 - 0x8) == x1) goto L_1ECEDF4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1ECEDCC;
            }
            L_1ECEDE4:
            il2cpp_helper_0xB00148(x19);
            goto L_1ECEE00;
            L_1ECEDF4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1ECEE00:
            t13 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1ECEE0C:
            if (x21 != 0) goto L_1ECEE18;
            _Unwind_Resume(x20);
            L_1ECEE18:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_1ECEDB4;
            }
            x20 = x0;
            goto L_1ECEE0C;
        }

        // RVA: 0x1ECEE30 Offset: 0x1ECEE30
        public static void RecalculateAllJobRewardsLowProfit()
        {
            if ((*(0x3B0A88F) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ECEEA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<MissionSpec>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<MissionSpec>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A88F) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ECEEA4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1ECEEB4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1ECEEB4:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_1ECEED4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_1ECEED4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1ECEEE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1ECEEE8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ECF11C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_Jobs(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1ECF11C;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<MissionSpec>);
                x19 = t1;
                goto L_1ECEF3C;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<MissionSpec>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1ECEF24:
            if (MEM64(x10 - 0x8) == x1) goto L_1ECEF4C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1ECEF24;
            }
            L_1ECEF3C:
            il2cpp_helper_0xB00148(x19);
            goto L_1ECEF58;
            L_1ECEF4C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1ECEF58:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x21 = &slot(typeof(System.IDisposable));
                goto L_1ECF120;
            }
            x0 = t2;
            x19 = t2;
            x21 = &slot(typeof(System.IDisposable));
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x23 = &slot(typeof(System.Collections.Generic.IEnumerator<MissionSpec>));
            x24 = &slot(typeof(UnityEngine.Object));
            L_1ECEF8C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1ECEFBC;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1ECEFA4:
            if (MEM64(x10 - 0x8) == x1) goto L_1ECEFCC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1ECEFA4;
            }
            L_1ECEFBC:
            il2cpp_helper_0xB00148(x19);
            goto L_1ECEFD8;
            L_1ECEFCC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1ECEFD8:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1ECF0A0;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1ECF018;
            }
            x0 = t3;
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1ECF000:
            if (MEM64(x10 - 0x8) == x1) goto L_1ECF028;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1ECF000;
            }
            L_1ECF018:
            il2cpp_helper_0xB00148(x19);
            goto L_1ECF034;
            L_1ECF028:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1ECF034:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t4;
                goto L_1ECF054;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t4;
            L_1ECF054:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1ECEF8C;
            }
            if (x20 == 0) {
                x0 = t5;
                goto L_1ECF118;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x198))(x20, MEM64(MEM64(x20) + 0x1A0), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x44) = t6;
            t7 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x188))(x20, MEM64(MEM64(x20) + 0x190), x2, x3, x4, x5, x6, x7);
            MEM32(x20 + 0x40) = t7;
            x0 = t7;
            goto L_1ECEF8C;
            L_1ECF0A0:
            x20 = 0;
            L_1ECF0A4:
            if (x19 == 0) goto L_1ECF100;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1ECF0D8;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1ECF0C0:
            if (MEM64(x10 - 0x8) == x1) goto L_1ECF0E8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1ECF0C0;
            }
            L_1ECF0D8:
            il2cpp_helper_0xB00148(x19);
            goto L_1ECF0F4;
            L_1ECF0E8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1ECF0F4:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1ECF100:
            if (x20 != 0) goto L_1ECF124;
            return;
            L_1ECF118:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ECF11C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ECF120:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ECF124:
            il2cpp_helper_0xAF5570(x20);
            goto L_1ECF148;
            L_1ECF148:
            if (x1 != 1) goto L_1ECF160;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            x0 = t10;
            x20 = MEM64(t9);
            goto L_1ECF0A4;
            L_1ECF160:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1ECF1C4;
            }
            x20 = 0;
            L_1ECF16C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1ECF19C;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1ECF184:
            if (MEM64(x10 - 0x8) == x1) goto L_1ECF1AC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1ECF184;
            }
            L_1ECF19C:
            il2cpp_helper_0xB00148(x19);
            goto L_1ECF1B8;
            L_1ECF1AC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1ECF1B8:
            t11 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1ECF1C4:
            if (x20 != 0) goto L_1ECF1D0;
            _Unwind_Resume(x0);
            L_1ECF1D0:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1ECF16C;
            goto L_1ECF1C4;
        }
    }
}
