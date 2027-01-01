// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions.Intel
// TypeDefIndex: 2038
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions.Intel
{
    public class UniversePath
    {
        // ---- Fields ----
        public int Jumps; // 0x10
        public List<UniversePathNode> Nodes; // 0x18

        // ---- Methods ----

        // RVA: 0x210D71C Offset: 0x210D71C
        public void .ctor()
        {
            if ((*(0x3B0BCCD) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<UniversePathNode>));
                goto L_210D75C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniversePathNode>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UniversePathNode>));
            *(0x3B0BCCD) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<UniversePathNode>));
            L_210D75C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_210D7A4;
            System.Collections.Generic.List<UniversePathNode>.ctor(x0, 0x10);
            this.Nodes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            System.Object.ctor(this); // tail call
            return;
            L_210D7A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
