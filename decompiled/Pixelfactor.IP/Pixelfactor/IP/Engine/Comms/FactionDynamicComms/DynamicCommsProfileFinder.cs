// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Comms.FactionDynamicComms
// TypeDefIndex: 2228
// ============================================================================
namespace Pixelfactor.IP.Engine.Comms.FactionDynamicComms
{
    public static class DynamicCommsProfileFinder
    {
        // ---- Methods ----

        // RVA: 0x2137744 Offset: 0x2137744
        public static DynamicCommsProfile GetProfile(Faction playerFaction, Faction aiFaction, IEnumerable<DynamicCommsProfile> profiles)
        {
            if ((*(0x3B0BE72) & 1) != 0) {
                x1 = aiFaction;
                x19 = profiles;
                x2 = profiles;
                x20 = aiFaction;
                x21 = playerFaction;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2137784;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BE72) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2137784:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2137794;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2137794:
            if (*(0x3B07B16) != 0) goto L_21377B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21377B4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21377C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21377C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_213781C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_213781C;
            if (aiFaction == 0) goto L_213781C;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(aiFaction, playerFaction);
            t2 = Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsProfileFinder.GetDynamicCommsOpinion(playerFaction, aiFaction);
            return Pixelfactor.IP.Engine.Comms.FactionDynamicComms.DynamicCommsProfileFinder.GetBestProfile(profiles, t1, t2); // tail call
            L_213781C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213788C Offset: 0x213788C
        private static DynamicCommsProfile GetBestProfile(IEnumerable<DynamicCommsProfile> profiles, Neutrality neutrality, DynamicCommsProfileOpinion opinion)
        {
            if ((*(0x3B0BE73) & 1) != 0) {
                x0 = profiles;
                x1 = neutrality;
                x19 = profiles;
                x2 = opinion;
                x21 = opinion;
                x22 = neutrality;
                goto L_2137900;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<DynamicCommsProfile>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<DynamicCommsProfile>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BE73) = 1;
            L_2137900:
            if (profiles == 0) goto L_2137B48;
            if (MEM16(MEM64(profiles) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<DynamicCommsProfile>);
                goto L_213793C;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<DynamicCommsProfile>);
            x10 = (MEM64(MEM64(profiles) + 0xB0) + 8);
            x8 = MEM64(profiles);
            x9 = MEM16(MEM64(profiles) + 0x12A);
            L_2137924:
            if (MEM64(x10 - 0x8) == x1) goto L_213794C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2137924;
            }
            L_213793C:
            il2cpp_helper_0xB00148(profiles);
            goto L_2137958;
            L_213794C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2137958:
            t1 = INDIRECT_CALL(MEM64(x0))(profiles, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                goto L_2137B4C;
            }
            x0 = t1;
            x19 = t1;
            x20 = 0;
            x24 = 0x14;
            x25 = 0;
            x26 = &slot(typeof(System.Collections.IEnumerator));
            x28 = &slot(typeof(UnityEngine.Object));
            L_213798C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_21379BC;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21379A4:
            if (MEM64(x10 - 0x8) == x1) goto L_21379CC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21379A4;
            }
            L_21379BC:
            il2cpp_helper_0xB00148(x19);
            goto L_21379D8;
            L_21379CC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21379D8:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2137AB8;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerator<DynamicCommsProfile>);
                goto L_2137A20;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerator<DynamicCommsProfile>);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2137A08:
            if (MEM64(x10 - 0x8) == x1) goto L_2137A30;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2137A08;
            }
            L_2137A20:
            il2cpp_helper_0xB00148(x19);
            goto L_2137A3C;
            L_2137A30:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2137A3C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                goto L_2137B44;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x23 = t3;
                x27 = (MEM32(t3 + 0x1C) == opinion ? ((MEM32(t3 + 0x18) == neutrality ? x24 : (MEM32(t3 + 0x18) == 0 ? x29 : 0)) + 0x14) : (MEM32(t3 + 0x18) == 0 ? ((MEM32(t3 + 0x18) == neutrality ? x24 : (MEM32(t3 + 0x18) == 0 ? x29 : 0)) + 5) : (MEM32(t3 + 0x18) == neutrality ? x24 : (MEM32(t3 + 0x18) == 0 ? x29 : 0))));
                goto L_2137A8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x23 = t3;
            x27 = (MEM32(t3 + 0x1C) == opinion ? ((MEM32(t3 + 0x18) == neutrality ? x24 : (MEM32(t3 + 0x18) == 0 ? x29 : 0)) + 0x14) : (MEM32(t3 + 0x18) == 0 ? ((MEM32(t3 + 0x18) == neutrality ? x24 : (MEM32(t3 + 0x18) == 0 ? x29 : 0)) + 5) : (MEM32(t3 + 0x18) == neutrality ? x24 : (MEM32(t3 + 0x18) == 0 ? x29 : 0))));
            L_2137A8C:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            x0 = t4;
            x20 = ((((x27 > x25 ? 1 : 0) | t4) & 1) != 0 ? x23 : x20);
            x25 = ((((x27 > x25 ? 1 : 0) | t4) & 1) != 0 ? x27 : x25);
            goto L_213798C;
            L_2137AB8:
            x21 = 0;
            L_2137ABC:
            if (x19 == 0) goto L_2137B20;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_2137AF8;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2137AE0:
            if (MEM64(x10 - 0x8) == x1) goto L_2137B08;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2137AE0;
            }
            L_2137AF8:
            il2cpp_helper_0xB00148(x19);
            goto L_2137B14;
            L_2137B08:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2137B14:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2137B20:
            if (x21 != 0) goto L_2137B50;
            return x20;
            L_2137B44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2137B48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2137B4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2137B50:
            il2cpp_helper_0xAF5570(x21);
            x20 = 0;
            x22 = x0;
            goto L_2137B78;
            L_2137B78:
            if (x1 != 1) goto L_2137B94;
            t6 = __cxa_begin_catch(x22);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x21 = MEM64(t6);
            goto L_2137ABC;
            L_2137B94:
            if (x19 == 0) {
                x21 = 0;
                goto L_2137BFC;
            }
            x21 = 0;
            L_2137B9C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_2137BD4;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2137BBC:
            if (MEM64(x10 - 0x8) == x1) goto L_2137BE4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2137BBC;
            }
            L_2137BD4:
            il2cpp_helper_0xB00148(x19);
            goto L_2137BF0;
            L_2137BE4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2137BF0:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2137BFC:
            if (x21 != 0) goto L_2137C08;
            _Unwind_Resume(x22);
            L_2137C08:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x22 = x0;
                goto L_2137B9C;
            }
            x22 = x0;
            goto L_2137BFC;
        }

        // RVA: 0x2137840 Offset: 0x2137840
        private static DynamicCommsProfileOpinion GetDynamicCommsOpinion(Faction playerFaction, Faction aiFaction)
        {
            if (aiFaction == 0) {
                x0 = playerFaction;
                x1 = aiFaction;
                goto L_2137888;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetOpinion(aiFaction, playerFaction);
            if (t1 >= ?) goto L_213787C;
            x0 = ((t1 <= ? ? 1 : 0) << 1);
            goto L_2137880;
            L_213787C:
            x0 = 1;
            L_2137880:
            return x0;
            L_2137888:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2137820 Offset: 0x2137820
        private static Neutrality GetDynamicCommsNeutrality(Faction playerFaction, Faction aiFaction)
        {
            if (aiFaction == 0) {
                x0 = playerFaction;
                x1 = aiFaction;
                goto L_2137838;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWithInternal(aiFaction, playerFaction); // tail call
            L_2137838:
            local_-10 = x30;
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
