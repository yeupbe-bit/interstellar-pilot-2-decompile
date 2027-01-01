// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldGeneration.Models
// TypeDefIndex: 1597
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldGeneration.Models
{
    public class WorldBlueprint
    {
        // ---- Fields ----
        private List<SectorBlueprint> <SectorNodes>k__BackingField; // 0x10

        // ---- Methods ----

        // RVA: 0x201F3C4 Offset: 0x201F3C4
        public List<SectorBlueprint> get_SectorNodes()
        {
            return this.<SectorNodes>k__BackingField;
        }

        // RVA: 0x201F3CC Offset: 0x201F3CC
        public void set_SectorNodes(List<SectorBlueprint> value)
        {
            this.<SectorNodes>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x201F3D4 Offset: 0x201F3D4
        public void .ctor()
        {
            if ((*(0x3B0B4D9) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<SectorBlueprint>));
                goto L_201F414;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorBlueprint>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<SectorBlueprint>));
            *(0x3B0B4D9) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<SectorBlueprint>));
            L_201F414:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_201F45C;
            System.Collections.Generic.List<object>.ctor(x0, 0x10);
            this.<SectorNodes>k__BackingField = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_201F45C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
