// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1419
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class StationDistanceCache : MonoBehaviour
    {
        // ---- Fields ----
        private Dictionary<ulong, float> cachedDistances; // 0x18

        // ---- Methods ----

        // RVA: 0x1FE4BD0 Offset: 0x1FE4BD0
        public void Clear()
        {
            if ((*(0x3B0B357) & 1) != 0) {
                x19 = this;
                goto L_1FE4BFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ulong, float>.Clear()));
            *(0x3B0B357) = 1;
            L_1FE4BFC:
            if (this.cachedDistances == 0) {
                x0 = this.cachedDistances;
                goto L_1FE4C1C;
            }
            System.Collections.Generic.Dictionary<ulong, float>.Clear(this.cachedDistances); // tail call
            return;
            L_1FE4C1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE4C20 Offset: 0x1FE4C20
        public Nullable<float> GetCachedDistance(Unit unit1, Unit unit2)
        {
            if ((*(0x3B0B358) & 1) != 0) {
                x0 = this;
                x1 = unit1;
                x19 = this;
                x2 = unit2;
                x20 = unit2;
                x21 = unit1;
                goto L_1FE4C74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ulong, float>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0B358) = 1;
            L_1FE4C74:
            local_c = 0;
            if (unit1 == 0) goto L_1FE4D1C;
            if (unit2 == 0) goto L_1FE4D1C;
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x20 = MEM32(unit2 + 0xD8);
                x21 = MEM32(unit1 + 0xD8);
                goto L_1FE4CA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x20 = MEM32(unit2 + 0xD8);
            x21 = MEM32(unit1 + 0xD8);
            L_1FE4CA0:
            t1 = Pixelfactor.IP.Helper.PairId(x21, x20);
            local_c = 0;
            if (this.cachedDistances == 0) {
                x0 = t1;
                goto L_1FE4D1C;
            }
            t2 = System.Collections.Generic.Dictionary<ulong, float>.TryGetValue(this.cachedDistances, t1, (sp + 12));
            if ((t2 & 1) == 0) goto L_1FE4D00;
            local_18 = 0;
            System.Nullable<float>.ctor((sp + 0x18), methodof(System.Nullable<float>..ctor()));
            x0 = 0;
            goto L_1FE4D08;
            L_1FE4D00:
            local_18 = 0;
            x0 = 0;
            L_1FE4D08:
            return x0;
            L_1FE4D1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE4D20 Offset: 0x1FE4D20
        public void CacheDistance(Unit unit1, Unit unit2, float distance)
        {
            if ((*(0x3B0B359) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = unit1;
                x19 = this;
                x2 = unit2;
                x20 = unit2;
                x21 = unit1;
                x3 = distance;
                goto L_1FE4D6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ulong, float>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            *(0x3B0B359) = 1;
            f8 = f0;
            L_1FE4D6C:
            if (unit1 == 0) goto L_1FE4DD8;
            if (unit2 == 0) goto L_1FE4DD8;
            if (MEM32(typeof(Pixelfactor.IP.Helper) + 0xE0) != 0) {
                x20 = MEM32(unit2 + 0xD8);
                x21 = MEM32(unit1 + 0xD8);
                goto L_1FE4D94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Helper));
            x20 = MEM32(unit2 + 0xD8);
            x21 = MEM32(unit1 + 0xD8);
            L_1FE4D94:
            t1 = Pixelfactor.IP.Helper.PairId(x21, x20);
            if (this.cachedDistances == 0) {
                x0 = t1;
                goto L_1FE4DD8;
            }
            System.Collections.Generic.Dictionary<ulong, float>.set_Item(this.cachedDistances, t1, methodof(System.Collections.Generic.Dictionary<ulong, float>.set_Item())); // tail call
            return;
            L_1FE4DD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FE4DDC Offset: 0x1FE4DDC
        public void .ctor()
        {
            if ((*(0x3B0B35A) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<ulong, float>));
                goto L_1FE4E1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<ulong, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<ulong, float>));
            *(0x3B0B35A) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<ulong, float>));
            L_1FE4E1C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FE4E60;
            System.Collections.Generic.Dictionary<ulong, float>.ctor(x0);
            this.cachedDistances = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FE4E60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
