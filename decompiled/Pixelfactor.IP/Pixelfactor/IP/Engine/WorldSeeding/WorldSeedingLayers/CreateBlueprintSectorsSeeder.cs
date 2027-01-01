// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
// TypeDefIndex: 1454
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers
{
    public class CreateBlueprintSectorsSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public CreateBlueprintSectorsSeederSettings CreateBlueprintSectorsSeederSettings; // 0x18

        // ---- Methods ----

        // RVA: 0x1FEDAB4 Offset: 0x1FEDAB4
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B39A) & 1) != 0) {
                x1 = world;
                x19 = this;
                x20 = world;
                x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FEDB24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintGenerator));
            IL2CPP_RUNTIME_CLASS_INIT("Seeding sectors and wormholes..." /* string literal */);
            *(0x3B0B39A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FEDB24:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FEDB34;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FEDB34:
            t1 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FEDB6C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot("Seeding sectors and wormholes..." /* string literal */);
                goto L_1FEDB58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot("Seeding sectors and wormholes..." /* string literal */);
            L_1FEDB58:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), this, 1);
            L_1FEDB6C:
            if (world == 0) goto L_1FEDDB8;
            if (MEM64(world + 0x70) == 0) goto L_1FEDDB8;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FEDDB8;
            this.CreateBlueprintSectorsSeederSettings = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x80);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x80));
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = (this + 0x18);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FEDBA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = (this + 0x18);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FEDBA8:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_1FEDBC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_1FEDBC8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FEDBDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FEDBDC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FEDDB8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x138) != 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x138);
                goto L_1FEDC88;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintGenerator));
            if (x0 == 0) goto L_1FEDDB8;
            Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintGenerator.ctor(x0);
            if (MEM64(world + 0x70) == 0) goto L_1FEDDB8;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_1FEDDB8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x68);
                x21 = x0;
                goto L_1FEDC34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0x68);
            x21 = x0;
            L_1FEDC34:
            if (MEM8(x23 + 0xB16) != 0) goto L_1FEDC50;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_1FEDC50:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FEDC64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FEDC64:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FEDDB8;
            t2 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintGenerator.Generate(x21, x20, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x70));
            if (t2 == 0) {
                x0 = t2;
                goto L_1FEDDB8;
            }
            x0 = t2;
            L_1FEDC88:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM64(x0 + 0x10);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FEDCA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM64(x0 + 0x10);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FEDCA8:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_1FEDCC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_1FEDCC8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FEDCDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FEDCDC:
            if (MEM64(x19) == 0) goto L_1FEDDB8;
            Pixelfactor.IP.Engine.WorldPopulation.SectorCreator.CreateSectorsAndWormholes(0, x20, MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(MEM64(x19) + 0x28), MEM64(MEM64(x19) + 0x18), MEM64(MEM64(x19) + 0x30), 0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FEDD18;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FEDD18:
            if (MEM8(x23 + 0xB16) != 0) goto L_1FEDD34;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_1FEDD34:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FEDD48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FEDD48:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FEDDB8;
            MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x138) = 0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x138), 0);
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FEDD80;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1FEDD80:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FEDD94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FEDD94:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FEDDB8;
            }
            Pixelfactor.IP.Engine.EngineASX.RefreshSectorDistancesFromUniverseCenter(MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
            L_1FEDDB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FEDDBC Offset: 0x1FEDDBC
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
