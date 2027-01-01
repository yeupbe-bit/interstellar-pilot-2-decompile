// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions.Bounty
// TypeDefIndex: 2042
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions.Bounty
{
    public static class FactionBountySeeder
    {
        // ---- Fields ----
        private const int maxBountyItemsOnPilot = 2;

        // ---- Methods ----

        // RVA: 0x210F1E4 Offset: 0x210F1E4
        public static void Seed(Faction faction, float probabilityMultiplier = 1)
        {
            if ((*(0x3B0BCDC) & 1) != 0) {
                f8 = f0;
                x0 = faction;
                x1 = probabilityMultiplier;
                x19 = faction;
                goto L_210F2A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCDC) = 1;
            f8 = f0;
            L_210F2A4:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (faction == 0) goto L_210F7AC;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.CalculateNetWorth(faction);
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetNearestBountyBoardToHomeSector(faction);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x21 = t1;
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_210F2F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x21 = t1;
            x26 = &slot(typeof(UnityEngine.Object));
            L_210F2F4:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) != 0) goto L_210F72C;
            if (MEM64(faction + 0x170) == 0) {
                x0 = MEM64(faction + 0x170);
                goto L_210F7AC;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(faction + 0x170));
            local_50 = local_18;
            local_40 = local_8;
            f12 = ((float)(x21) * ?);
            f14 = 0;
            f15 = *(0x2B433BC);
            f9 = *(0x2B421DC);
            x0 = t4;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Person>.MoveNext()));
            x27 = 0x43960000;
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            L_210F370:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_210F718;
            }
            if (x29 == 0) {
                x0 = t5;
                goto L_210F788;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = local_b28;
                goto L_210F39C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = local_b28;
            L_210F39C:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_210F370;
            }
            if (local_b28 == 0) {
                x0 = local_b28;
                goto L_210F78C;
            }
            t7 = Pixelfactor.IP.Engine.Factions.Faction.get_IsAIFactionType(local_b28);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_210F370;
            }
            if (local_b1c >= 0) {
                x0 = t7;
                goto L_210F370;
            }
            if (local_b28 == 0) {
                x0 = t7;
                goto L_210F798;
            }
            if (MEM64(local_b28 + 0x68) == 0) {
                x0 = t7;
                goto L_210F79C;
            }
            if (MEM64(faction + 0x198) == 0) {
                x0 = MEM64(faction + 0x198);
                goto L_210F7A0;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(faction + 0x198));
            if (t8 == 0) {
                x0 = t8;
                goto L_210F7A4;
            }
            if (MEM32(faction + 0x1B4) != 0x20) {
                f13 = (abs(local_b1c) * (((MEM32(MEM64(local_b28 + 0x68) + 0x60) * f8) * MEM32(t8 + 0x26C)) >= 0 ? min(((MEM32(MEM64(local_b28 + 0x68) + 0x60) * f8) * MEM32(t8 + 0x26C)), ?) : f14));
                x0 = t8;
                x8 = local_b28;
                goto L_210F434;
            }
            if (local_b28 != 0) {
                f13 = (abs(local_b1c) * (((MEM32(MEM64(local_b28 + 0x68) + 0x60) * f8) * MEM32(t8 + 0x26C)) >= 0 ? min(((MEM32(MEM64(local_b28 + 0x68) + 0x60) * f8) * MEM32(t8 + 0x26C)), ?) : f14));
                x8 = local_b28;
                goto L_210F44C;
            }
            x0 = t8;
            goto L_210F7B4;
            L_210F434:
            if (x8 == 0) goto L_210F7B0;
            f13 = (MEM32(x8 + 0x1B4) == 0x20 ? (f13 * ?) : f13);
            L_210F44C:
            if (MEM64(x8 + 0x208) == 0) {
                x0 = MEM64(x8 + 0x208);
                goto L_210F7A8;
            }
            t9 = System.Collections.Generic.HashSet<object>.GetEnumerator(MEM64(x8 + 0x208));
            local_20 = local_8;
            local_30 = local_18;
            f10 = ((? / f13) >= 0 ? min((? / f13), ?) : f14);
            x0 = t9;
            L_210F490:
            t10 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_210F638;
            }
            if (x22 == 0) {
                x0 = t10;
                goto L_210F668;
            }
            t11 = Pixelfactor.IP.Engine.Person.get_IsPilot(x22);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_210F490;
            }
            if (MEM64(faction + 0x198) == 0) {
                x0 = MEM64(faction + 0x198);
                goto L_210F670;
            }
            t12 = Pixelfactor.IP.Engine.EngineASX.GetBountyCountOnPilot(MEM64(faction + 0x198), x22);
            if (t12 > 1) {
                x0 = t12;
                goto L_210F490;
            }
            t13 = UnityEngine.Random.get_value();
            if (t13 >= 0) goto L_210F490;
            if (MEM64(x22 + 0x68) == 0) goto L_210F678;
            if (MEM64(MEM64(x22 + 0x68) + 0xE0) == 0) goto L_210F680;
            t14 = Pixelfactor.IP.Engine.Factions.Bounty.FactionBountySeeder.GetBountyValue(MEM32(MEM64(MEM64(x22 + 0x68) + 0xE0) + 0xC0), x1);
            t15 = Pixelfactor.IP.Engine.Person.get_Sector(x22);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = t14;
                x24 = t15;
                goto L_210F524;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = t14;
            x24 = t15;
            L_210F524:
            t16 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t16 & 1) == 0) goto L_210F560;
            t17 = Pixelfactor.IP.Engine.Person.get_Sector(x22);
            if (MEM64(faction + 0xA0) == 0) {
                x0 = t17;
                x1 = t17;
                goto L_210F688;
            }
            t18 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsSectorDiscovered(MEM64(faction + 0xA0), t17);
            if ((t18 & 1) == 0) {
                x0 = t18;
                goto L_210F570;
            }
            L_210F560:
            t19 = UnityEngine.Random.get_value();
            if (t19 >= 0) goto L_210F578;
            L_210F570:
            x24 = 0;
            goto L_210F57C;
            L_210F578:
            x24 = 1;
            L_210F57C:
            if (f12 <= (float)(x23)) goto L_210F490;
            t20 = UnityEngine.Random.Range(0, x1);
            t21 = Pixelfactor.IP.Engine.BountyHelper.AddBountyWithRounding(faction, x20, x22, x24, 0, x5);
            if (local_b28 == 0) {
                x0 = t21;
                goto L_210F690;
            }
            if (MEM32(local_b28 + 0x1B4) != 0x800) {
                x0 = t21;
                goto L_210F490;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_210F5E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_210F5E0:
            if (*(0x3B067FB) != 0) goto L_210F600;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            *(0x3B067FB) = 1;
            L_210F600:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_210F614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_210F614:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_210F698;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_210F6A0;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x138) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x138) + 1);
            goto L_210F490;
            L_210F638:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x22 = 0;
                goto L_210F790;
            }
            if (3 == 3) {
                x22 = 0;
                goto L_210F370;
            }
            if (3 == 0) {
                x22 = 0;
                goto L_210F370;
            }
            goto L_210F718;
            L_210F668:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210F788;
            L_210F670:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210F788;
            L_210F678:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210F790;
            L_210F680:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210F790;
            L_210F688:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210F790;
            L_210F690:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210F790;
            L_210F698:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210F790;
            L_210F6A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210F790;
            L_210F718:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_210F72C:
            return;
            L_210F788:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210F78C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210F790:
            il2cpp_helper_0xAF5570(x22);
            L_210F798:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210F79C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210F7A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210F7A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210F7A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210F7AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210F7B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210F7B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210F804;
            L_210F804:
            if (x1 != 1) {
                x19 = x0;
                goto L_210F844;
            }
            t22 = __cxa_begin_catch(x0);
            t23 = __cxa_end_catch(t22);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t22) == 0) goto L_210F72C;
            il2cpp_helper_0xAF5570(MEM64(t22));
            x19 = x0;
            L_210F844:
            x20 = 0;
            goto L_210F850;
            L_210F850:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_210F870;
            _Unwind_Resume(x19);
            L_210F870:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x210FA68 Offset: 0x210FA68
        public static int GetBountyValueToPlaceOnUnit(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_210FA98;
            }
            if (MEM64(unit + 0xE0) == 0) goto L_210FA98;
            UnityEngine.Random.Range(0, x1);
            return Pixelfactor.IP.Engine.Factions.Bounty.FactionBountySeeder.GetBountyValue(MEM32(MEM64(unit + 0xE0) + 0xC0), x1); // tail call
            L_210FA98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210F87C Offset: 0x210F87C
        public static int GetBountyValue(int bountyRefVBalue, float randomPower)
        {
            if ((*(0x3B0BCDD) & 1) != 0) {
                f8 = f0;
                x1 = randomPower;
                x19 = bountyRefVBalue;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_210F8BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BCDD) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_210F8BC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_210F8CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_210F8CC:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_210F8EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_210F8EC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_210F900;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_210F900:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_210FA64;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_210FA64;
            if (MEM8(x21 + 0xB16) != 0) {
                f9 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x270);
                goto L_210F934;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0xB16) = 1;
            f9 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x270);
            x0 = MEM64(x20);
            L_210F934:
            if (MEM32(x0 + 0xE0) != 0) goto L_210F944;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_210F944:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_210FA64;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_210FA64;
            UnityEngine.Random.get_value();
            t1 = powf(f0, f8);
            if (*(0x3B06C10) != 0) {
                f8 = (f9 + ((MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x274) - f9) * (t1 >= 0 ? min(t1, ?) : 0)));
                f9 = (float)(bountyRefVBalue);
                goto L_210F9B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = (f9 + ((MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x274) - f9) * (t1 >= 0 ? min(t1, ?) : 0)));
            f9 = (float)(bountyRefVBalue);
            L_210F9B0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f8 * f9);
                x0 = typeof(System.Math);
                goto L_210F9CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f8 * f9);
            L_210F9CC:
            modf((sp + 8));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_210F9FC;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_210FA24;
            }
            f0 = local_8;
            f1 = ?;
            goto L_210FA10;
            L_210F9FC:
            if (f0 != ?) {
                f1 = ?;
                goto L_210FA30;
            }
            f0 = local_8;
            f1 = ?;
            L_210FA10:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_210FA38;
            L_210FA24:
            f0 = ((int)((f8 + f1)));
            goto L_210FA38;
            L_210FA30:
            f0 = ((int)((f8 + f1)));
            L_210FA38:
            return (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            L_210FA64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
