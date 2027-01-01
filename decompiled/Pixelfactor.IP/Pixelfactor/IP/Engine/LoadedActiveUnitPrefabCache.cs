// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1116
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class LoadedActiveUnitPrefabCache : MonoBehaviour
    {
        // ---- Fields ----
        private Dictionary<string, ActiveUnit> loadedActiveUnits; // 0x18

        // ---- Methods ----

        // RVA: 0x1F1E428 Offset: 0x1F1E428
        public ActiveUnit GetActiveUnit(EngineASX engine, string className)
        {
            if ((*(0x3B0AB84) & 1) != 0) {
                x1 = engine;
                x19 = className;
                x2 = className;
                x20 = this;
                goto L_1F1E480;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<string, ActiveUnit>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<string, ActiveUnit>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB84) = 1;
            L_1F1E480:
            local_8 = 0;
            if (this.loadedActiveUnits == 0) {
                x0 = this.loadedActiveUnits;
                goto L_1F1E538;
            }
            t1 = System.Collections.Generic.Dictionary<object, object>.TryGetValue(this.loadedActiveUnits, className, (sp + 8));
            if ((t1 & 1) != 0) goto L_1F1E524;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F1E4C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F1E4C8:
            t2 = Pixelfactor.IP.Engine.EngineASX.LoadActiveUnit(className);
            local_8 = t2;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t2;
                goto L_1F1E4F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t2;
            L_1F1E4F0:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F1E524;
            if (this.loadedActiveUnits == 0) {
                x0 = this.loadedActiveUnits;
                goto L_1F1E538;
            }
            System.Collections.Generic.Dictionary<object, object>.set_Item(this.loadedActiveUnits, className, t2);
            L_1F1E524:
            return t2;
            L_1F1E538:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1E53C Offset: 0x1F1E53C
        public void ClearCache()
        {
            if ((*(0x3B0AB85) & 1) != 0) {
                x19 = this;
                goto L_1F1E568;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<string, ActiveUnit>.Clear()));
            *(0x3B0AB85) = 1;
            L_1F1E568:
            if (this.loadedActiveUnits == 0) {
                x0 = this.loadedActiveUnits;
                goto L_1F1E588;
            }
            System.Collections.Generic.Dictionary<object, object>.Clear(this.loadedActiveUnits); // tail call
            return;
            L_1F1E588:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1E58C Offset: 0x1F1E58C
        public void .ctor()
        {
            if ((*(0x3B0AB86) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<string, ActiveUnit>));
                goto L_1F1E5CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<string, ActiveUnit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<string, ActiveUnit>));
            *(0x3B0AB86) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<string, ActiveUnit>));
            L_1F1E5CC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F1E610;
            System.Collections.Generic.Dictionary<object, object>.ctor(x0);
            this.loadedActiveUnits = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F1E610:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
