// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1222
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitLootData : MonoBehaviour
    {
        // ---- Fields ----
        public List<UnitLootItem> LootItems; // 0x18

        // ---- Methods ----

        // RVA: 0x1F633C0 Offset: 0x1F633C0
        public void .ctor()
        {
            if ((*(0x3B0AE74) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<UnitLootItem>));
                goto L_1F63400;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitLootItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitLootItem>));
            *(0x3B0AE74) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<UnitLootItem>));
            L_1F63400:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F63444;
            System.Collections.Generic.List<object>.ctor(x0);
            this.LootItems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F63444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
