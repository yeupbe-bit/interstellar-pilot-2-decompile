// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldGeneration
// TypeDefIndex: 1578
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldGeneration
{
    public class WorldBlueprintGenerator
    {
        // ---- Methods ----

        // RVA: 0x2018268 Offset: 0x2018268
        public WorldBlueprint Generate(WorldGeneratorSettings worldGeneratorSettings, List<string> customSectorNames)
        {
            if ((*(0x3B0B4A4) & 1) != 0) {
                x0 = this;
                x1 = worldGeneratorSettings;
                x19 = worldGeneratorSettings;
                x2 = customSectorNames;
                x21 = customSectorNames;
                goto L_20182D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Random));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.WorldBlueprint));
            *(0x3B0B4A4) = 1;
            L_20182D0:
            if (worldGeneratorSettings == 0) goto L_201842C;
            il2cpp_helper_0xB0EBB0(typeof(System.Random));
            if (((MEM32(worldGeneratorSettings + 0x28) >> 31) & 1) != 0) {
                x20 = x0;
                goto L_2018308;
            }
            if (x0 == 0) goto L_201842C;
            System.Random.ctor(x0, MEM32(worldGeneratorSettings + 0x28));
            x20 = x0;
            goto L_2018318;
            L_2018308:
            if (x20 == 0) goto L_201842C;
            System.Random.ctor(x20);
            L_2018318:
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.WorldGeneration.Models.WorldBlueprint));
            if (x0 == 0) goto L_201842C;
            Pixelfactor.IP.Engine.WorldGeneration.Models.WorldBlueprint.ctor(x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator));
            if (x0 == 0) goto L_201842C;
            Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.ctor(x0, x20);
            MEM8(x0 + 0x28) = (customSectorNames == 0 ? 1 : 0);
            MEM64(x0 + 0x30) = customSectorNames;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), customSectorNames);
            t1 = Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorGenerator.Generate(x0, worldGeneratorSettings);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator));
            if (x0 == 0) goto L_201842C;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = x20;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x20);
            Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorTypeGenerator.GenerateSectorTypes(x0, MEM64((x0 + 0x10)), worldGeneratorSettings);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator));
            if (x0 == 0) goto L_201842C;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = x20;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x20);
            Pixelfactor.IP.Engine.WorldGeneration.WorldBlueprintSectorAsteroidTypeGenerator.Generate(x0, MEM64(x0 + 0x10), worldGeneratorSettings);
            return x0;
            L_201842C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20191FC Offset: 0x20191FC
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
