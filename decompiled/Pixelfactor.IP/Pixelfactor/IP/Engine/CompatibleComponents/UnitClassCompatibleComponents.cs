// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.CompatibleComponents
// TypeDefIndex: 2206
// ============================================================================
namespace Pixelfactor.IP.Engine.CompatibleComponents
{
    public class UnitClassCompatibleComponents
    {
        // ---- Fields ----
        private Dictionary<int, BayCompatibleComponents> bayComponents; // 0x10

        // ---- Methods ----

        // RVA: 0x2134980 Offset: 0x2134980
        public BayCompatibleComponents GetBayComponents(int bayId)
        {
            if ((*(0x3B0BE4D) & 1) != 0) {
                x19 = bayId;
                x20 = this;
                x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetItemOrDefault<int, BayCompatibleComponents>()));
                goto L_21349BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetItemOrDefault<int, BayCompatibleComponents>()));
            *(0x3B0BE4D) = 1;
            x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetItemOrDefault<int, BayCompatibleComponents>()));
            L_21349BC:
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetItemOrDefault<int, object>(this.bayComponents, bayId); // tail call
        }

        // RVA: 0x2134D5C Offset: 0x2134D5C
        public void SetBayComponents(int bayId, BayCompatibleComponents bayCompatibleComponents)
        {
            if ((*(0x3B0BE4E) & 1) != 0) {
                x1 = bayId;
                x19 = bayCompatibleComponents;
                x2 = bayCompatibleComponents;
                x20 = bayId;
                x21 = this;
                goto L_2134D94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, BayCompatibleComponents>.set_Item()));
            *(0x3B0BE4E) = 1;
            L_2134D94:
            if (this.bayComponents == 0) {
                x0 = this.bayComponents;
                goto L_2134DC0;
            }
            System.Collections.Generic.Dictionary<int, object>.set_Item(this.bayComponents, bayId, bayCompatibleComponents); // tail call
            return;
            L_2134DC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21349D8 Offset: 0x21349D8
        public void .ctor()
        {
            if ((*(0x3B0BE4F) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, BayCompatibleComponents>));
                goto L_2134A18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, BayCompatibleComponents>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, BayCompatibleComponents>));
            *(0x3B0BE4F) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, BayCompatibleComponents>));
            L_2134A18:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2134A5C;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.bayComponents = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_2134A5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
