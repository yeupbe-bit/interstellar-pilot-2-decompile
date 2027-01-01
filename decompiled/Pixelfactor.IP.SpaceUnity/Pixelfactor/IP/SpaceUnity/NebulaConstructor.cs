// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SpaceUnity.dll
// Namespace: Pixelfactor.IP.SpaceUnity
// TypeDefIndex: 11659
// ============================================================================
namespace Pixelfactor.IP.SpaceUnity
{
    public static class NebulaConstructor
    {
        // ---- Methods ----

        // RVA: 0x1E61120 Offset: 0x1E61120
        public static void InstantiateNebulas(List<string> nebulaAssetPaths, Transform _nebulaParent, GameObject _nebulaPrefab, int nebulaCount, int maxPossibleTextureCount, Random rand)
        {
            if ((*(0x3B0A3D8) & 1) != 0) {
                x19 = rand;
                x20 = nebulaCount;
                x21 = _nebulaPrefab;
                x22 = _nebulaParent;
                x23 = maxPossibleTextureCount;
                x24 = nebulaAssetPaths;
                x3 = nebulaCount;
                x4 = maxPossibleTextureCount;
                x5 = rand;
                goto L_1E611B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Renderer>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Resources.Load<Material>()));
            *(0x3B0A3D8) = 1;
            L_1E611B4:
            t1 = Pixelfactor.IP.SpaceUnity.NebulaConstructor.LimitedRandomList(nebulaAssetPaths, maxPossibleTextureCount, rand);
            if (nebulaCount < 1) goto L_1E61374;
            x23 = t1;
            x28 = 0;
            L_1E611D8:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_1E611F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_1E611F0:
            t2 = UnityEngine.Object.Instantiate<object>(_nebulaPrefab);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E61398;
            }
            t3 = UnityEngine.GameObject.get_transform(t2);
            if (_nebulaParent == 0) {
                x0 = t3;
                goto L_1E61398;
            }
            t4 = UnityEngine.Component.get_transform(_nebulaParent);
            if (t3 == 0) {
                x0 = t4;
                goto L_1E61398;
            }
            UnityEngine.Transform.set_parent(t3, t4);
            if (x23 == 0) goto L_1E61398;
            if (rand == 0) goto L_1E61398;
            t5 = INDIRECT_CALL(MEM64(MEM64(rand) + 0x198))(rand, 0, MEM32(x23 + 0x18), MEM64(MEM64(rand) + 0x1A0), x4, x5, x6, x7);
            t6 = System.Collections.Generic.List<object>.get_Item(x23, t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_1E61398;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(t6) + 0x168))(t6, MEM64(MEM64(t6) + 0x170), x2, x3, x4, x5, x6, x7);
            t8 = UnityEngine.Resources.Load<object>(t7);
            t9 = UnityEngine.Object.op_Equality(t8, 0);
            if ((t9 & 1) != 0) {
                x27 = t7;
                goto L_1E6139C;
            }
            if (((t9 & 1) != 0 ? x28 : t2) == 0) {
                x0 = t9;
                x27 = t7;
                goto L_1E61398;
            }
            t10 = UnityEngine.GameObject.GetComponent<object>(((t9 & 1) != 0 ? x28 : t2));
            if (t10 == 0) {
                x0 = t10;
                x27 = t7;
                goto L_1E61398;
            }
            UnityEngine.Renderer.set_material(t10, t8);
            t11 = UnityEngine.GameObject.get_transform(((t9 & 1) != 0 ? x28 : t2));
            t12 = Pixelfactor.Unity.Utils.RandExtensions.NextFloat(rand, 0, x2);
            t13 = Pixelfactor.Unity.Utils.RandExtensions.NextFloat(rand, 0, x2);
            t14 = Pixelfactor.Unity.Utils.RandExtensions.NextFloat(rand, 0, x2);
            if (t11 == 0) {
                x27 = t7;
                goto L_1E61398;
            }
            UnityEngine.Transform.set_eulerAngles(t11, 0);
            UnityEngine.GameObject.set_isStatic(((t9 & 1) != 0 ? x28 : t2), 1);
            if (x29 <= nebulaCount) {
                x27 = t7;
                x28 = t2;
                goto L_1E611D8;
            }
            L_1E61374:
            return;
            L_1E61398:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E6139C:
            il2cpp_helper_0xB0E95C("Could not load nebula material at path: " /* string literal */);
            t15 = System.String.Concat(x0, x27);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.Exception.ctor(x0, t15);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SpaceUnity.NebulaConstructor.InstantiateNebulas()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1E613F8 Offset: 0x1E613F8
        private static List<string> LimitedRandomList(List<string> _list, int _maxEntries, Random rand)
        {
            if ((*(0x3B0A3D9) & 1) != 0) {
                x1 = _maxEntries;
                x19 = rand;
                x2 = rand;
                x20 = _list;
                x22 = _maxEntries;
                x23 = &slot(typeof(System.Collections.Generic.List<string>));
                goto L_1E6148C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<string>));
            IL2CPP_RUNTIME_CLASS_INIT("" /* string literal */);
            *(0x3B0A3D9) = 1;
            x23 = &slot(typeof(System.Collections.Generic.List<string>));
            L_1E6148C:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E615D0;
            System.Collections.Generic.List<object>.ctor(x0);
            if (_list == 0) goto L_1E615D0;
            if ((MEM32(_list + 0x18) < _maxEntries ? MEM32(_list + 0x18) : _maxEntries) < 1) {
                x21 = x0;
                goto L_1E615B0;
            }
            x21 = x0;
            x23 = (MEM32(_list + 0x18) < _maxEntries ? MEM32(_list + 0x18) : _maxEntries);
            x24 = 0;
            x25 = &slot("" /* string literal */);
            x26 = &slot(methodof(System.Collections.Generic.List<string>.get_Item()));
            x27 = &slot(methodof(System.Collections.Generic.List<string>.Add()));
            x28 = &slot(methodof(System.Collections.Generic.List<string>.Contains()));
            L_1E614E8:
            x22 = MEM64(x25);
            L_1E614F0:
            if (x22 == 0) goto L_1E615D0;
            if (MEM32(x22 + 0x10) == 0) goto L_1E61510;
            t1 = System.Collections.Generic.List<object>.Contains(x21, x22);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1E61548;
            }
            x0 = t1;
            L_1E61510:
            if (rand == 0) goto L_1E615D0;
            t2 = INDIRECT_CALL(MEM64(MEM64(rand) + 0x198))(rand, 0, MEM32(_list + 0x18), MEM64(MEM64(rand) + 0x1A0), x4, x5, x6, x7);
            t3 = System.Collections.Generic.List<object>.get_Item(_list, t2);
            if ((MEM32(_list + 0x18) < _maxEntries ? MEM32(_list + 0x18) : _maxEntries) != 1) {
                x0 = t3;
                x22 = t3;
                goto L_1E614F0;
            }
            x0 = t3;
            x22 = t3;
            L_1E61548:
            MEM32(x21 + 0x1C) = (MEM32(x21 + 0x1C) + 1);
            if (MEM64(x21 + 0x10) == 0) goto L_1E615D0;
            if (MEM64(x21 + 0x18) >= MEM32(MEM64(x21 + 0x10) + 0x18)) {
                x9 = MEM64(x27);
                goto L_1E6158C;
            }
            MEM32(x21 + 0x18) = (MEM64(x21 + 0x18) + 1);
            MEM64((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20), x22);
            goto L_1E615A4;
            L_1E6158C:
            System.Collections.Generic.List<object>.AddWithResize(x21, x22);
            L_1E615A4:
            if ((x24 + 1) < x23) {
                x24 = (x24 + 1);
                goto L_1E614E8;
            }
            L_1E615B0:
            return x21;
            L_1E615D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
