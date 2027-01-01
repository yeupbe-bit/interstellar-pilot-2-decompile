// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SkirmishUniverseGenerator
// TypeDefIndex: 1526
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SkirmishUniverseGenerator
{
    public class SkirmishUniverseGeneratorSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public SkirmishUniverseGeneratorSeederSettings SkirmishUniverseGeneratorSeederSettings; // 0x18

        // ---- Methods ----

        // RVA: 0x2007AF0 Offset: 0x2007AF0
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B437) & 1) != 0) {
                x1 = world;
                x19 = world;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_2007B74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<AsteroidType>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorBlueprint>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.SectorBlueprint));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.WorldBlueprint));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding scenario options..." /* string literal */);
            *(0x3B0B437) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_2007B74:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2007B84;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2007B84:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2007BBC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding scenario options..." /* string literal */);
                goto L_2007BA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding scenario options..." /* string literal */);
            L_2007BA8:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_2007BBC:
            if (world == 0) goto L_2007D90;
            if (MEM64(world + 0x70) == 0) goto L_2007D90;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_2007D90;
            this.SkirmishUniverseGeneratorSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x38);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x38));
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.WorldBlueprint));
            if (x0 == 0) goto L_2007D90;
            Pixelfactor.IP.Engine.WorldGeneration.Models.WorldBlueprint.ctor(x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.SectorBlueprint));
            if (x0 == 0) goto L_2007D90;
            Pixelfactor.IP.Engine.WorldGeneration.Models.SectorBlueprint.ctor(x0);
            t2 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.GetRandomSectorName(MEM64(world + 0x170), 0);
            MEM64(x0 + 0x40) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x40), t2);
            MEM32((x0 + 0x40) + 0x8) = 0x3f000000;
            t3 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.SkirmishUniverseGenerator.SkirmishUniverseGeneratorSeeder.GetRandomSectorType(this);
            MEM32((x0 + 0x40) - 0x10) = t3;
            if (((t3 >> 2) & 1) == 0) {
                x21 = x0;
                x22 = x0;
                goto L_2007C90;
            }
            if (MEM64(world + 0x70) == 0) {
                x0 = t3;
                goto L_2007D90;
            }
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) {
                x0 = t3;
                goto L_2007D90;
            }
            if (MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x68) == 0) {
                x0 = t3;
                goto L_2007D90;
            }
            t4 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x68) + 0x60));
            MEM64(x0 + 0x38) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x38), t4);
            x21 = x0;
            x22 = x0;
            L_2007C90:
            if (MEM64(x21 + 0x10) == 0) {
                x0 = MEM64(x21 + 0x10);
                goto L_2007D90;
            }
            MEM32(MEM64(x21 + 0x10) + 0x1C) = (MEM32(MEM64(x21 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x21 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x21 + 0x10);
                goto L_2007D90;
            }
            if (MEM64(MEM64(x21 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x21 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x21 + 0x10);
                x9 = methodof(System.Collections.Generic.List<SectorBlueprint>.Add());
                goto L_2007CE8;
            }
            MEM32(MEM64(x21 + 0x10) + 0x18) = (MEM64(MEM64(x21 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x21 + 0x10) + 0x10) + MEM64(MEM64(x21 + 0x10) + 0x18)) + 0x20), x22);
            goto L_2007CFC;
            L_2007CE8:
            System.Collections.Generic.List<object>.AddWithResize(x0, x22);
            L_2007CFC:
            if (MEM64(world + 0x70) == 0) goto L_2007D90;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_2007D90;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = MEM64(x21 + 0x10);
                x20 = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x80);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2007D2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = MEM64(x21 + 0x10);
            x20 = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x80);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2007D2C:
            if (*(0x3B067FB) != 0) goto L_2007D4C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2007D4C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2007D60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2007D60:
            if (x20 == 0) goto L_2007D90;
            Pixelfactor.IP.Engine.WorldPopulation.SectorCreator.CreateSectorsAndWormholes(0, x19, MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(x20 + 0x28), MEM64(x20 + 0x18), MEM64(x20 + 0x30), x6); // tail call
            return;
            L_2007D90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2007FF4 Offset: 0x2007FF4
        private SectorType GetRandomSectorType()
        {
            if ((*(0x3B0B438) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_200802C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B438) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_200802C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_200803C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_200803C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_200805C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_200805C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2008070;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2008070:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2008130;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_2008130;
            t1 = Pixelfactor.Unity.Utils.RandExtensions.NextFloat(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x170));
            if (this.SkirmishUniverseGeneratorSeederSettings == 0) goto L_2008130;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x22 = (t1 < 0 ? 1 : 0);
                goto L_20080B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x22 = (t1 < 0 ? 1 : 0);
            L_20080B4:
            if (MEM8(x21 + 0x7FB) != 0) goto L_20080D0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_20080D0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20080E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20080E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2008130;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_2008130;
            t2 = Pixelfactor.Unity.Utils.RandExtensions.NextFloat(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x170));
            if (this.SkirmishUniverseGeneratorSeederSettings == 0) goto L_2008130;
            return (t2 < 0 ? ((x22 << 1) | 4) : (x22 << 1));
            L_2008130:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x200917C Offset: 0x200917C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
