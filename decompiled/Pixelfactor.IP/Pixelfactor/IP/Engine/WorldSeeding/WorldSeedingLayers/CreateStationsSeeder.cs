// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1475
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class CreateStationsSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public CreateStationsSeederSettings CreateStationsSeederSettings; // 0x18
        public List<FactionType> SpecificFactionTypes; // 0x20
        public List<FactionType> ExcludeSpecificFactionTypes; // 0x28

        // ---- Methods ----

        // RVA: 0x1FF5648 Offset: 0x1FF5648
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B3C3) & 1) != 0) {
                x1 = world;
                x19 = world;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FF5690;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding stations..." /* string literal */);
            *(0x3B0B3C3) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FF5690:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FF56A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FF56A0:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FF56D8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding stations..." /* string literal */);
                goto L_1FF56C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding stations..." /* string literal */);
            L_1FF56C4:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FF56D8:
            if (world == 0) goto L_1FF5724;
            if (MEM64(world + 0x70) == 0) goto L_1FF5724;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FF5724;
            this.CreateStationsSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x98);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x98));
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateStationsSeeder.SeedStations(this, MEM64((this + 0x18)));
            Pixelfactor.IP.Engine.WorldBase.CacheAllFactionValidTraders(world); // tail call
            return;
            L_1FF5724:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FF5728 Offset: 0x1FF5728
        public void SeedStations(CreateStationsSeederSettings settings)
        {
            if ((*(0x3B0B3C4) & 1) != 0) {
                x1 = settings;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FF57E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<FactionType>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionType>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B3C4) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FF57E0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FF57F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FF57F8:
            if (*(0x3B067FB) != 0) goto L_1FF5818;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FF5818:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FF582C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FF582C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FF5C64;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_1FF5C64;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_30 = local_18;
            local_20 = local_8;
            f11 = ?;
            f12 = ?;
            f13 = ?;
            f14 = ?;
            f8 = *(0x2ADDD88);
            f9 = ?;
            x0 = t1;
            x20 = 0x106;
            x24 = 1;
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x26 = &slot(typeof(UnityEngine.Object));
            L_1FF58A0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FF5BE0;
            }
            if (0x3b06000 == 0) {
                x0 = t2;
                goto L_1FF5C4C;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x21 = 0x3b06000;
                x22 = *(0x3B061A0);
                goto L_1FF58CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x21 = 0x3b06000;
            x22 = *(0x3B061A0);
            L_1FF58CC:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FF58A0;
            }
            t4 = System.Linq.Enumerable.Any<Int32Enum>(this.SpecificFactionTypes);
            if ((t4 & 1) == 0) goto L_1FF5918;
            if (this.SpecificFactionTypes == 0) {
                x0 = this.SpecificFactionTypes;
                goto L_1FF5C50;
            }
            t5 = System.Collections.Generic.List<Int32Enum>.Contains(this.SpecificFactionTypes, MEM32(x21 + 0x1B4));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FF58A0;
            }
            L_1FF5918:
            t6 = System.Linq.Enumerable.Any<Int32Enum>(this.ExcludeSpecificFactionTypes);
            if ((t6 & 1) == 0) goto L_1FF5950;
            if (this.ExcludeSpecificFactionTypes == 0) {
                x0 = this.ExcludeSpecificFactionTypes;
                goto L_1FF5C58;
            }
            t7 = System.Collections.Generic.List<Int32Enum>.Contains(this.ExcludeSpecificFactionTypes, MEM32(x21 + 0x1B4));
            if ((t7 & 1) != 0) {
                x0 = t7;
                goto L_1FF58A0;
            }
            L_1FF5950:
            if (MEM64(x21 + 0x110) == 0) {
                x0 = MEM64(x21 + 0x110);
                goto L_1FF5C54;
            }
            t8 = Pixelfactor.IP.Engine.Factions.FactionAISettings.get_PreferSingleShip(MEM64(x21 + 0x110));
            if ((t8 & 1) != 0) {
                x0 = t8;
                goto L_1FF58A0;
            }
            t9 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateStationsSeeder.GetMaxCreditsSpendOnStationsMultiplier(x21, x1);
            if (*(0x3B06C10) != 0) {
                f10 = t9;
                x22 = MEM32(x21 + 0x160);
                goto L_1FF5994;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = x24;
            f10 = t9;
            x22 = MEM32(x21 + 0x160);
            L_1FF5994:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_1FF59AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1FF59AC:
            modf((sp + 8));
            if ((f10 * (float)(x22)) >= 0) {
                f10 = ((int)((f10 * (float)(x22))));
                goto L_1FF59E4;
            }
            if (f0 != f11) {
                f10 = ((int)((f10 * (float)(x22))));
                goto L_1FF5A04;
            }
            f0 = local_8;
            f1 = (local_8 + f12);
            x8 = ((int)(local_8));
            goto L_1FF59F8;
            L_1FF59E4:
            if (f0 != f13) goto L_1FF5A10;
            f0 = local_8;
            f1 = (local_8 + f14);
            x8 = ((int)(local_8));
            L_1FF59F8:
            f0 = ((x8 & 1) == 0 ? f0 : f1);
            goto L_1FF5A18;
            L_1FF5A04:
            f0 = ((int)((f10 + f11)));
            goto L_1FF5A18;
            L_1FF5A10:
            f0 = ((int)((f10 + f13)));
            L_1FF5A18:
            if (MEM64(x21 + 0x1A0) == 0) {
                x0 = MEM64(x21 + 0x1A0);
                goto L_1FF5C5C;
            }
            t10 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_StationBuilder(MEM64(x21 + 0x1A0));
            t11 = Pixelfactor.IP.Engine.Factions.Faction.get_CreditsReserve(x21);
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), ((f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0))) - t11));
            if (t10 == 0) goto L_1FF5C60;
            t12 = Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuilder.GetNextStationBuild(t10, 0, 0);
            x0 = t12;
            x28 = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            L_1FF5A7C:
            if (x0 == 0) goto L_1FF58A0;
            if (MEM64(x21 + 0x1A0) == 0) {
                x0 = MEM64(x21 + 0x1A0);
                goto L_1FF5C24;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.SetLastBuiltUnitTimeToCurrent(MEM64(x21 + 0x1A0));
            if (MEM64(x0 + 0x28) == 0) goto L_1FF5C28;
            if (MEM32(MEM64(x0 + 0x28) + 0x38) > 8) {
                x23 = x0;
                goto L_1FF5ABC;
            }
            if (((x24 << MEM32(MEM64(x0 + 0x28) + 0x38)) & x20) == 0) {
                x23 = x0;
                goto L_1FF5ABC;
            }
            x2 = 0;
            x23 = x0;
            goto L_1FF5ACC;
            L_1FF5ABC:
            t13 = UnityEngine.Random.get_value();
            x2 = (t13 < 0 ? 1 : 0);
            L_1FF5ACC:
            t14 = Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuilder.BuildStation(x23, 1, x2);
            if (MEM64(x23 + 0x28) == 0) {
                x0 = t14;
                goto L_1FF5C2C;
            }
            Pixelfactor.IP.Engine.Factions.Faction.set_Credits(x21, (MEM32(x21 + 0x160) - MEM32(MEM64(x23 + 0x28) + 0xC0)));
            if (t14 == 0) goto L_1FF5C30;
            t15 = Pixelfactor.IP.Engine.Unit.get_IsUnderConstruction(t14);
            if ((t15 & 1) == 0) {
                x22 = t14;
                x27 = MEM32(MEM64(x23 + 0x28) + 0xC0);
                goto L_1FF5B68;
            }
            UnityEngine.Random.Range(0, x1);
            if (MEM64(t14 + 0x88) == 0) goto L_1FF5C40;
            Pixelfactor.IP.Engine.UnitComponentHolder.set_ConstructionProgress(MEM64(t14 + 0x88), 0);
            if (MEM64(t14 + 0x88) == 0) {
                x0 = MEM64(t14 + 0x88);
                goto L_1FF5C44;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.SetHealthForConstructionProgress(MEM64(t14 + 0x88));
            if (MEM64(x21 + 0x1A0) == 0) {
                x0 = MEM64(x21 + 0x1A0);
                goto L_1FF5C48;
            }
            t16 = INDIRECT_CALL(MEM64(MEM64(MEM64(x21 + 0x1A0)) + 0x448))(MEM64(x21 + 0x1A0), t14, MEM64(MEM64(MEM64(x21 + 0x1A0)) + 0x450), x3, x4, x5, x6, x7);
            x27 = MEM32(MEM64(x23 + 0x28) + 0xC0);
            goto L_1FF5B80;
            L_1FF5B68:
            if (MEM64(x21 + 0x1A0) == 0) {
                x0 = MEM64(x21 + 0x1A0);
                goto L_1FF5C3C;
            }
            t17 = INDIRECT_CALL(MEM64(MEM64(MEM64(x21 + 0x1A0)) + 0x1D8))(MEM64(x21 + 0x1A0), x22, MEM64(MEM64(MEM64(x21 + 0x1A0)) + 0x1E0), x3, x4, x5, x6, x7);
            L_1FF5B80:
            Pixelfactor.IP.Engine.Factions.Faction.FindAndPickHomeSectorIfNull(x21);
            if (MEM64(x21 + 0x1A0) == 0) {
                x0 = MEM64(x21 + 0x1A0);
                goto L_1FF5C34;
            }
            t18 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_StationBuilder(MEM64(x21 + 0x1A0));
            t19 = Pixelfactor.IP.Engine.Factions.Faction.get_CreditsReserve(x21);
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), ((x28 - x27) - t19));
            if (t18 == 0) goto L_1FF5C38;
            t20 = Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuilder.GetNextStationBuild(t18, 0, 0);
            x0 = t20;
            x28 = (x28 - x27);
            goto L_1FF5A7C;
            L_1FF5BE0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FF5BF4:
            return;
            L_1FF5C24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF5C28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF5C2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF5C30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF5C34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF5C38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF5C3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF5C40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF5C44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF5C48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF5C4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF5C50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF5C54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF5C58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF5C5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF5C60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF5C64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF5D14;
            L_1FF5D14:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FF5D54;
            }
            t21 = __cxa_begin_catch(x0);
            t22 = __cxa_end_catch(t21);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t21) == 0) goto L_1FF5BF4;
            il2cpp_helper_0xAF5570(MEM64(t21));
            x19 = x0;
            L_1FF5D54:
            x20 = 0;
            goto L_1FF5D60;
            L_1FF5D60:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FF5D80;
            _Unwind_Resume(x19);
            L_1FF5D80:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FF5D8C Offset: 0x1FF5D8C
        private static float GetMaxCreditsSpendOnStationsMultiplier(Faction faction, CreateStationsSeederSettings settings)
        {
            if ((*(0x3B0B3C5) & 1) != 0) {
                x0 = faction;
                x1 = settings;
                x19 = faction;
                goto L_1FF5DB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B3C5) = 1;
            L_1FF5DB8:
            if (faction == 0) goto L_1FF5E0C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(faction + 0x210);
                goto L_1FF5DD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(faction + 0x210);
            L_1FF5DD8:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FF5DF4;
            }
            x0 = t1;
            goto L_1FF5E00;
            L_1FF5DF4:
            if (MEM64(faction + 0x210) == 0) goto L_1FF5E0C;
            L_1FF5E00:
            return x0;
            L_1FF5E0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FF5E10 Offset: 0x1FF5E10
        public void .ctor()
        {
            if ((*(0x3B0B3C6) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<FactionType>));
                goto L_1FF5E54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionType>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionType>));
            *(0x3B0B3C6) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<FactionType>));
            L_1FF5E54:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FF5EC4;
            System.Collections.Generic.List<Int32Enum>.ctor(x0);
            this.SpecificFactionTypes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FF5EC4;
            System.Collections.Generic.List<Int32Enum>.ctor(x0);
            this.ExcludeSpecificFactionTypes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FF5EC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
