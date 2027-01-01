// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1484
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class FactionStaticIntelSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public List<Unit> UnitExclusions; // 0x18
        public FactionIntelSeederSettings FactionIntelSeederSettings; // 0x20
        public List<FactionType> SpecificFactionTypes; // 0x28
        public List<FactionType> ExcludeSpecificFactionTypes; // 0x30
        public float IntelMultiplier; // 0x38

        // ---- Methods ----

        // RVA: 0x1FF79AC Offset: 0x1FF79AC
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B3D3) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = world;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                x22 = 0x3b0b000;
                goto L_1FF7A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<FactionType>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionType>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding faction intel of sectors, planets and asteroids..." /* string literal */);
            *(0x3B0B3D3) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            x22 = 0x3b0b000;
            L_1FF7A54:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FF7A6C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FF7A6C:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FF7AA4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding faction intel of sectors, planets and asteroids..." /* string literal */);
                goto L_1FF7A90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding faction intel of sectors, planets and asteroids..." /* string literal */);
            L_1FF7A90:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FF7AA4:
            if (world == 0) goto L_1FF7C60;
            if (MEM64(world + 0x70) == 0) goto L_1FF7C60;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FF7C60;
            this.FactionIntelSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA0);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA0));
            if (MEM64(world + 0xE0) == 0) goto L_1FF7C60;
            if (MEM64(MEM64(world + 0xE0) + 0x458) == 0) {
                x0 = MEM64(MEM64(world + 0xE0) + 0x458);
                goto L_1FF7C60;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(world + 0xE0) + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(System.Linq.Enumerable.Any<FactionType>()));
            x26 = &slot(methodof(System.Collections.Generic.List<FactionType>.Contains()));
            L_1FF7B24:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FF7C24;
            }
            if (world == 0) {
                x0 = t3;
                goto L_1FF7C4C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(world + 0x1A0);
                goto L_1FF7B50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(world + 0x1A0);
            L_1FF7B50:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FF7B24;
            }
            t5 = System.Linq.Enumerable.Any<Int32Enum>(this.SpecificFactionTypes);
            if ((t5 & 1) == 0) goto L_1FF7B8C;
            if (this.SpecificFactionTypes == 0) {
                x0 = this.SpecificFactionTypes;
                goto L_1FF7C50;
            }
            t6 = System.Collections.Generic.List<Int32Enum>.Contains(this.SpecificFactionTypes, MEM32(world + 0x1B4));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1FF7B24;
            }
            L_1FF7B8C:
            t7 = System.Linq.Enumerable.Any<Int32Enum>(this.ExcludeSpecificFactionTypes);
            if ((t7 & 1) == 0) goto L_1FF7BB4;
            if (this.ExcludeSpecificFactionTypes == 0) {
                x0 = this.ExcludeSpecificFactionTypes;
                goto L_1FF7C5C;
            }
            t8 = System.Collections.Generic.List<Int32Enum>.Contains(this.ExcludeSpecificFactionTypes, MEM32(world + 0x1B4));
            if ((t8 & 1) != 0) {
                x0 = t8;
                goto L_1FF7B24;
            }
            L_1FF7BB4:
            if (MEM64(world + 0x1A0) == 0) {
                x0 = MEM64(world + 0x1A0);
                goto L_1FF7C54;
            }
            t9 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_HomeSector(MEM64(world + 0x1A0));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t9;
                goto L_1FF7BD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t9;
            L_1FF7BD8:
            t10 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t10 & 1) == 0) goto L_1FF7BF8;
            Pixelfactor.IP.Engine.Factions.Faction.FindAndPickHomeSectorIfNull(world);
            L_1FF7BF8:
            if (MEM64(world + 0x1A0) == 0) {
                x0 = MEM64(world + 0x1A0);
                goto L_1FF7C58;
            }
            t11 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_HomeSector(MEM64(world + 0x1A0));
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeederUnitDiscovery.SeedFactionStaticIntel(world, t11, this.FactionIntelSeederSettings, this.UnitExclusions, 0);
            goto L_1FF7B24;
            L_1FF7C24:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FF7C30:
            return;
            L_1FF7C4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF7C50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF7C54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF7C58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF7C5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FF7C60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FF7CA4;
            L_1FF7CA4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FF7CD8;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t12) == 0) goto L_1FF7C30;
            il2cpp_helper_0xAF5570(MEM64(t12));
            x19 = x0;
            L_1FF7CD8:
            x20 = 0;
            goto L_1FF7CE4;
            L_1FF7CE4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FF7CFC;
            _Unwind_Resume(x19);
            L_1FF7CFC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFA720 Offset: 0x1FFA720
        public void .ctor()
        {
            if ((*(0x3B0B3D4) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<FactionType>));
                goto L_1FFA764;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionType>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionType>));
            *(0x3B0B3D4) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<FactionType>));
            L_1FFA764:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FFA7DC;
            System.Collections.Generic.List<Int32Enum>.ctor(x0);
            this.SpecificFactionTypes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FFA7DC;
            System.Collections.Generic.List<Int32Enum>.ctor(x0);
            this.ExcludeSpecificFactionTypes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            this.IntelMultiplier = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FFA7DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
