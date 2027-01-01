// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1481
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class FactionIntelSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public List<Unit> Exclusions; // 0x18
        public FactionIntelSeederSettings FactionIntelSeederSettings; // 0x20
        public List<FactionType> ExcludeFactionTypes; // 0x28
        public float IntelMultiplier; // 0x30

        // ---- Methods ----

        // RVA: 0x1FF80DC Offset: 0x1FF80DC
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B3CC) & 1) != 0) {
                x1 = world;
                x19 = world;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FF8124;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding faction intel of other units" /* string literal */);
            *(0x3B0B3CC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FF8124:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FF8134;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FF8134:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FF816C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding faction intel of other units" /* string literal */);
                goto L_1FF8158;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding faction intel of other units" /* string literal */);
            L_1FF8158:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FF816C:
            if (world == 0) goto L_1FF81A8;
            if (MEM64(world + 0x70) == 0) goto L_1FF81A8;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FF81A8;
            this.FactionIntelSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA0);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA0));
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionIntelSeeder.SeedFactionIntel(this, world); // tail call
            return;
            L_1FF81A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFA0F4 Offset: 0x1FFA0F4
        private void SeedFactionIntel(WorldBase world)
        {
            if ((*(0x3B0B3CD) & 1) != 0) {
                x0 = this;
                x1 = world;
                x19 = this;
                x20 = world;
                goto L_1FFA16C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionType>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B3CD) = 1;
            L_1FFA16C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (world == 0) goto L_1FFA260;
            if (MEM64(world + 0xE0) == 0) goto L_1FFA260;
            if (MEM64(MEM64(world + 0xE0) + 0x458) == 0) {
                x0 = MEM64(MEM64(world + 0xE0) + 0x458);
                goto L_1FFA260;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(world + 0xE0) + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(System.Collections.Generic.List<FactionType>.Contains()));
            L_1FFA1CC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FFA234;
            }
            if (world == 0) {
                x0 = t2;
                goto L_1FFA258;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(world + 0x1A0);
                goto L_1FFA1F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(world + 0x1A0);
            L_1FFA1F8:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FFA1CC;
            }
            if (this.ExcludeFactionTypes == 0) {
                x0 = this.ExcludeFactionTypes;
                goto L_1FFA25C;
            }
            t4 = System.Collections.Generic.List<Int32Enum>.Contains(this.ExcludeFactionTypes, MEM32(world + 0x1B4));
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_1FFA1CC;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.FactionIntelSeeder.SeedFactionIntel(this, x1, world);
            goto L_1FFA1CC;
            L_1FFA234:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FFA240:
            return;
            L_1FFA258:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFA25C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FFA260:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FFA27C;
            L_1FFA27C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FFA2B0;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_1FFA240;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_1FFA2B0:
            x20 = 0;
            goto L_1FFA2BC;
            L_1FFA2BC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FFA2D4;
            _Unwind_Resume(x19);
            L_1FFA2D4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FFA2E0 Offset: 0x1FFA2E0
        private void SeedFactionIntel(WorldBase world, Faction faction)
        {
            if ((*(0x3B0B3CE) & 1) != 0) {
                x1 = world;
                x19 = faction;
                x2 = faction;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
                goto L_1FFA31C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            *(0x3B0B3CE) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            L_1FFA31C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FFA32C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FFA32C:
            Pixelfactor.IP.Engine.FactionExtensions.DiscoverOwnUnits(faction);
            if (faction == 0) goto L_1FFA37C;
            Pixelfactor.IP.Engine.Factions.Faction.FindAndPickHomeSectorIfNull(faction);
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = MEM64(faction + 0x1A0);
                goto L_1FFA37C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_HomeSector(MEM64(faction + 0x1A0));
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeederUnitDiscovery.SeedFactionUnitIntel(faction, t1, this.FactionIntelSeederSettings, this.Exclusions, 0); // tail call
            return;
            L_1FFA37C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FFA380 Offset: 0x1FFA380
        public void .ctor()
        {
            if ((*(0x3B0B3CF) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<FactionType>));
                goto L_1FFA3C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionType>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionType>));
            *(0x3B0B3CF) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<FactionType>));
            L_1FFA3C0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FFA40C;
            System.Collections.Generic.List<Int32Enum>.ctor(x0);
            this.ExcludeFactionTypes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            this.IntelMultiplier = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FFA40C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
