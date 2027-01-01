// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1483
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class FactionOnFactionIntelSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public List<FactionType> ExcludeFactionTypes; // 0x18

        // ---- Methods ----

        // RVA: 0x1FF7D08 Offset: 0x1FF7D08
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B3D0) & 1) != 0) {
                x1 = world;
                x19 = world;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                x22 = 0x3b0b000;
                goto L_1FF7DA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding faction intel of other factions" /* string literal */);
            *(0x3B0B3D0) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            x22 = 0x3b0b000;
            L_1FF7DA8:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FF7DC8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FF7DC8:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FF7E00;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding faction intel of other factions" /* string literal */);
                goto L_1FF7DEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding faction intel of other factions" /* string literal */);
            L_1FF7DEC:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FF7E00:
            if (world == 0) goto L_1FF8044;
            if (MEM64(world + 0xE0) == 0) goto L_1FF8044;
            if (MEM64(MEM64(world + 0xE0) + 0x458) == 0) {
                x0 = MEM64(MEM64(world + 0xE0) + 0x458);
                goto L_1FF8044;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(world + 0xE0) + 0x458));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t2;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = 0x3b06000;
            x28 = 1;
            L_1FF7E60:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FF7FE0;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_1FF8030;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x70);
                goto L_1FF7E8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = MEM64(x21 + 0x70);
            L_1FF7E8C:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FF7E60;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.get_IsAIFactionType(x21);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FF7E60;
            }
            if (MEM64(world + 0xE0) == 0) {
                x0 = t5;
                goto L_1FF8034;
            }
            if (MEM64(MEM64(world + 0xE0) + 0x458) == 0) {
                x0 = MEM64(MEM64(world + 0xE0) + 0x458);
                goto L_1FF8038;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(world + 0xE0) + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            L_1FF7EDC:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1FF7F6C;
            }
            t8 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionOnFactionIntelSeeder.ShouldFactionKnowOfOtherFaction(t7, x21, x22);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1FF7EDC;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FF7F10;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FF7F10:
            if (MEM8(x27 + 0x7FB) != 0) goto L_1FF7F24;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x27 + 0x7FB) = x28;
            L_1FF7F24:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FF7F38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FF7F38:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FF7F94;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_1FF7F9C;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x13C) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x13C) + 1);
            t9 = Pixelfactor.IP.Engine.Factions.Faction.CreateAttitudeIfNone(x21, x22);
            x0 = t9;
            goto L_1FF7EDC;
            L_1FF7F6C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x22 = 0;
                goto L_1FF803C;
            }
            if (3 == 3) {
                x22 = 0;
                goto L_1FF7E60;
            }
            if (3 == 0) {
                x22 = 0;
                goto L_1FF7E60;
            }
            goto L_1FF7FE0;
            L_1FF7F94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF8030;
            L_1FF7F9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF8030;
            L_1FF7FE0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1FF7FEC:
            return;
            L_1FF8030:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF8034:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF8038:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF803C:
            il2cpp_helper_0xAF5570(x22);
            L_1FF8044:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF8078;
            L_1FF8078:
            if (x1 != 1) {
                x21 = x0;
                goto L_1FF80AC;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t10) == 0) goto L_1FF7FEC;
            il2cpp_helper_0xAF5570(MEM64(t10));
            x21 = x0;
            L_1FF80AC:
            x19 = 0;
            goto L_1FF80B8;
            L_1FF80B8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x19 != 0) goto L_1FF80D0;
            _Unwind_Resume(x21);
            L_1FF80D0:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFA44C Offset: 0x1FFA44C
        public bool ShouldFactionKnowOfOtherFaction(Faction f1, Faction f2)
        {
            if ((*(0x3B0B3D1) & 1) != 0) {
                x1 = f1;
                x19 = f2;
                x2 = f2;
                x20 = f1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FFA498;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B3D1) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FFA498:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FFA4A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FFA4A8:
            t1 = UnityEngine.Object.op_Equality(f1, f2);
            if ((t1 & 1) != 0) goto L_1FFA4E8;
            if (f2 == 0) {
                x0 = t1;
                goto L_1FFA694;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(f2 + 0x70);
                goto L_1FFA4D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(f2 + 0x70);
            L_1FFA4D4:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FFA500;
            }
            L_1FFA4E8:
            x0 = 0;
            L_1FFA4EC:
            return x0;
            L_1FFA500:
            if (f1 == 0) goto L_1FFA694;
            if (MEM64(f1 + 0x70) == 0) goto L_1FFA694;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(f1 + 0x70) + 0x110);
                goto L_1FFA520;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(f1 + 0x70) + 0x110);
            L_1FFA520:
            t3 = UnityEngine.Object.op_Equality(x21, f2);
            if ((t3 & 1) != 0) goto L_1FFA63C;
            t4 = Pixelfactor.IP.Engine.Factions.Faction.get_IsCivilianFromFactionType(f1);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FFA580;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) goto L_1FFA55C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            L_1FFA55C:
            t5 = Pixelfactor.IP.Engine.FactionExtensions.IsBanditOrOutlaw(f2);
            f8 = ((t5 & 1) != 0 ? *(0x2B4363C) : ?);
            x0 = t5;
            goto L_1FFA584;
            L_1FFA580:
            f8 = ?;
            L_1FFA584:
            if (MEM64(f2 + 0x70) == 0) goto L_1FFA694;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(f2 + 0x70) + 0x110);
                goto L_1FFA5A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(f2 + 0x70) + 0x110);
            L_1FFA5A0:
            t6 = UnityEngine.Object.op_Equality(x21, f1);
            if ((t6 & 1) == 0) goto L_1FFA5EC;
            t7 = Pixelfactor.IP.Engine.Factions.Faction.get_IsCivilianFromFactionType(f2);
            if ((t7 & 1) != 0) goto L_1FFA63C;
            t8 = Pixelfactor.IP.Engine.Factions.Faction.get_IsMinor(f2);
            t9 = UnityEngine.Random.get_value();
            if ((t8 & 1) != 0) {
                f0 = t9;
                goto L_1FFA630;
            }
            f0 = t9;
            f1 = *(0x2ADE7A0);
            goto L_1FFA634;
            L_1FFA5EC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(x19 + 0x70);
                x22 = MEM64(f1 + 0x70);
                goto L_1FFA604;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(x19 + 0x70);
            x22 = MEM64(f1 + 0x70);
            L_1FFA604:
            t10 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t10 & 1) == 0) goto L_1FFA644;
            t11 = Pixelfactor.IP.Engine.Factions.Faction.get_IsMinor(x19);
            if ((t11 & 1) == 0) goto L_1FFA63C;
            t12 = UnityEngine.Random.get_value();
            f0 = t12;
            L_1FFA630:
            f1 = ?;
            L_1FFA634:
            f1 = (f8 * f1);
            goto L_1FFA688;
            L_1FFA63C:
            x0 = 1;
            goto L_1FFA4EC;
            L_1FFA644:
            if (MEM64(f1 + 0x70) == 0) {
                x0 = MEM64(f1 + 0x70);
                goto L_1FFA694;
            }
            t13 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(MEM64(f1 + 0x70), MEM64(x19 + 0x70));
            if (t13 > 3) goto L_1FFA4E8;
            t14 = UnityEngine.Random.get_value();
            f0 = t14;
            f1 = ((f8 * ?) + ((float)(t13) * *(0x2B433B0)));
            L_1FFA688:
            x0 = (f0 < 0 ? 1 : 0);
            goto L_1FFA4EC;
            L_1FFA694:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFA698 Offset: 0x1FFA698
        public void .ctor()
        {
            if ((*(0x3B0B3D2) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<FactionType>));
                goto L_1FFA6D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionType>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionType>));
            *(0x3B0B3D2) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<FactionType>));
            L_1FFA6D8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FFA71C;
            System.Collections.Generic.List<Int32Enum>.ctor(x0);
            this.ExcludeFactionTypes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FFA71C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
