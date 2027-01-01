// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1053
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class AsteroidFieldInstantiator
    {
        // ---- Methods ----

        // RVA: 0x1F06978 Offset: 0x1F06978
        public static void Instantiate(AsteroidCluster asteroidCluster, Vector3 position, Transform parent, AsteroidFieldPrefabSettings prefabSettings, AsteroidFieldPlacementSettings placementSettings, Random random)
        {
            if ((*(0x3B0AAC4) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = asteroidCluster;
                x1 = position;
                x19 = position;
                x2 = parent;
                x20 = placementSettings;
                x21 = prefabSettings;
                x22 = parent;
                x23 = asteroidCluster;
                x3 = prefabSettings;
                x4 = placementSettings;
                x5 = random;
                goto L_1F06A0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GameObject>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GameObject>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<GameObject>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.StaticBatchingUtility));
            *(0x3B0AAC4) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_1F06A0C:
            local_18 = 0;
            local_10 = 0;
            local_8 = 0;
            local_0 = 0;
            if (asteroidCluster == 0) goto L_1F06CC0;
            if (MEM64(asteroidCluster + 0x18) == 0) goto L_1F06CC0;
            if (prefabSettings == 0) goto L_1F06CC0;
            if (*(0x3B0729D) != 0) {
                f11 = MEM32(MEM64(asteroidCluster + 0x18) + 0x60);
                f12 = MEM32(prefabSettings + 0x18);
                f13 = MEM32(prefabSettings + 0x1C);
                goto L_1F06A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f11 = MEM32(MEM64(asteroidCluster + 0x18) + 0x60);
            f12 = MEM32(prefabSettings + 0x18);
            f13 = MEM32(prefabSettings + 0x1C);
            L_1F06A54:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x24 = &slot(typeof(System.Collections.Generic.List<GameObject>));
                goto L_1F06A74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x24 = &slot(typeof(System.Collections.Generic.List<GameObject>));
            L_1F06A74:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1F06CC0;
            System.Collections.Generic.List<object>.ctor(x0, (((int)(((f11 / f13) * (float)(f12)))) == 0x7f800000 ? -0x80000000 : ((int)(((int)(((f11 / f13) * (float)(f12))))))));
            if (MEM32(prefabSettings + 0x18) < 1) goto L_1F06BEC;
            x24 = x0;
            x26 = 0;
            x27 = &slot(methodof(System.Collections.Generic.List<GameObject>.Add()));
            L_1F06AD4:
            Pixelfactor.IP.Engine.AsteroidFieldInstantiator.GetSafeSpawnPosition(asteroidCluster, prefabSettings, x24, placementSettings, (sp + 0x10), sp, x6);
            Pixelfactor.Unity.Utils.RandExtensions.RandomQuaternion(placementSettings);
            t1 = Pixelfactor.IP.Engine.AsteroidFieldInstantiator.InstantiateAsteroid(parent, position, placementSettings, x3, x4);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F06CC0;
            }
            t2 = UnityEngine.GameObject.get_transform(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F06CC0;
            }
            UnityEngine.Transform.set_localScale(t2, 0);
            UnityEngine.GameObject.set_isStatic(t1, 1);
            MEM32(x24 + 0x1C) = (MEM32(x24 + 0x1C) + 1);
            if (MEM64(x24 + 0x10) == 0) goto L_1F06CC0;
            if (MEM64(x24 + 0x18) >= MEM32(MEM64(x24 + 0x10) + 0x18)) {
                x25 = t1;
                x9 = MEM64(x27);
                goto L_1F06BC4;
            }
            MEM32(x24 + 0x18) = (MEM64(x24 + 0x18) + 1);
            MEM64((MEM64(x24 + 0x10) + MEM64(x24 + 0x18)) + 0x20) = t1;
            IL2CPP_WRITE_BARRIER(((MEM64(x24 + 0x10) + MEM64(x24 + 0x18)) + 0x20), t1);
            goto L_1F06BDC;
            L_1F06BC4:
            System.Collections.Generic.List<object>.AddWithResize(x24, x25);
            L_1F06BDC:
            if ((x26 + 1) < MEM32(prefabSettings + 0x18)) {
                x26 = (x26 + 1);
                goto L_1F06AD4;
            }
            L_1F06BEC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F06C04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F06C04:
            if (*(0x3B07B16) != 0) goto L_1F06C24;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F06C24:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F06C38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F06C38:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F06CC0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F06CC0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) == 0) goto L_1F06CC0;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) + 0x24) == 0) goto L_1F06C98;
            if (position == 0) goto L_1F06CC0;
            t3 = UnityEngine.Component.get_gameObject(position);
            if (MEM32(typeof(UnityEngine.StaticBatchingUtility) + 0xE0) != 0) {
                x19 = t3;
                goto L_1F06C8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.StaticBatchingUtility));
            x19 = t3;
            L_1F06C8C:
            UnityEngine.StaticBatchingUtility.Combine(x19);
            L_1F06C98:
            return;
            L_1F06CC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F07018 Offset: 0x1F07018
        public static GameObject InstantiateAsteroid(AsteroidFieldPrefabSettings prefabSettings, Vector3 position, Quaternion rotation, Transform parent, Random random)
        {
            if ((*(0x3B0AAC5) & 1) != 0) {
                f10 = f4;
                f11 = f3;
                f12 = f2;
                f13 = f1;
                f14 = f0;
                f8 = f6;
                f9 = f5;
                x0 = prefabSettings;
                x1 = position;
                x19 = position;
                x2 = rotation;
                x20 = rotation;
                x21 = prefabSettings;
                x3 = parent;
                x4 = random;
                goto L_1F07094;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AAC5) = 1;
            f10 = f4;
            f11 = f3;
            f12 = f2;
            f13 = f1;
            f14 = f0;
            f8 = f6;
            f9 = f5;
            L_1F07094:
            if (prefabSettings == 0) goto L_1F07120;
            t1 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(prefabSettings + 0x18), rotation);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_1F070D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_1F070D8:
            return UnityEngine.Object.Instantiate<object>(x20, position, MEM64(x21), x3); // tail call
            L_1F07120:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F07124 Offset: 0x1F07124
        public static Vector3 GetRandomScale(AsteroidFieldPlacementSettings settings, float dist, float asteroidFieldRadius, Random random)
        {
            if (settings == 0) {
                x0 = settings;
                x1 = dist;
                x2 = asteroidFieldRadius;
                x3 = random;
                goto L_1F0718C;
            }
            Pixelfactor.Unity.Utils.RandExtensions.NextFloat(dist);
            t1 = powf(f0, MEM32(settings + 0x28));
            return x0;
            L_1F0718C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F06CC4 Offset: 0x1F06CC4
        public static void GetSafeSpawnPosition(AsteroidCluster asteroidCluster, Vector3 basePosition, AsteroidFieldPlacementSettings settings, List<GameObject> instances, Random random, out Vector3 randomPosition, out Vector3 scale)
        {
            local_18 = f1;
            local_20 = f2;
            local_14 = f0;
            if ((*(0x3B0AAC6) & 1) != 0) {
                x0 = asteroidCluster;
                x1 = basePosition;
                x19 = randomPosition;
                x2 = settings;
                x20 = random;
                x21 = instances;
                x22 = settings;
                x23 = basePosition;
                x25 = asteroidCluster;
                x3 = instances;
                x4 = random;
                x5 = randomPosition;
                x6 = scale;
                goto L_1F06D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GameObject>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GameObject>.get_Item()));
            *(0x3B0AAC6) = 1;
            L_1F06D3C:
            if (asteroidCluster == 0) goto L_1F07014;
            if (MEM64(asteroidCluster + 0x18) == 0) goto L_1F07014;
            if (basePosition == 0) goto L_1F07014;
            local_8 = asteroidCluster;
            if (*(0x3B0666F) != 0) {
                f8 = MEM32(MEM64(asteroidCluster + 0x18) + 0x60);
                f9 = MEM32(basePosition + 0x38);
                goto L_1F06D78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            f8 = MEM32(MEM64(asteroidCluster + 0x18) + 0x60);
            f9 = MEM32(basePosition + 0x38);
            L_1F06D78:
            MEM64(random) = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(random + 0x8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            local_4 = (f8 * f9);
            MEM64(randomPosition) = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(randomPosition + 0x8) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            x24 = 0x3b06000;
            x25 = 1;
            x26 = &slot(typeof(System.Math));
            x28 = 0;
            L_1F06DD4:
            if (MEM64(asteroidCluster + 0x18) == 0) goto L_1F07014;
            Pixelfactor.IP.Engine.AsteroidFieldInstantiator.GetRandomScale(basePosition, instances, x2, x3);
            MEM64(randomPosition) = f0;
            MEM64(randomPosition + 0x8) = f1;
            MEM32(randomPosition + 0x8) = f2;
            Pixelfactor.Unity.Utils.RandExtensions.RandomQuaternion(instances);
            if (*(0x3B0666E) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f14 = f3;
                goto L_1F06E34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = x25;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f14 = f3;
            L_1F06E34:
            t1 = Pixelfactor.Unity.Utils.RandExtensions.NextFloat(instances);
            t2 = UnityEngine.Quaternion.op_Multiply(0, x1);
            MEM64(random) = (f0 + f0);
            MEM64(random + 0x8) = (f1 + f1);
            MEM32(random + 0x8) = (local_1c + f2);
            if ((abs((f1 + f1)) - MEM32(randomPosition + 0x4)) >= 0) {
                x0 = t2;
                goto L_1F06EEC;
            }
            MEM32(random + 0x4) = (((f1 + f1) >= 0 ? ? : ?) * (MEM32(basePosition + 0x34) + abs(MEM32(randomPosition + 0x4))));
            x0 = t2;
            L_1F06EEC:
            if (settings == 0) goto L_1F07014;
            x27 = 0;
            L_1F06EF4:
            if (x27 >= MEM32(settings + 0x18)) goto L_1F06FE4;
            t3 = System.Collections.Generic.List<object>.get_Item(settings, x27);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F07014;
            }
            t4 = UnityEngine.GameObject.get_transform(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F07014;
            }
            UnityEngine.Transform.get_position(t4);
            if (MEM8(x24 + 0x710) != 0) {
                f10 = MEM32(random + 0x8);
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f14 = MEM32(random);
                f9 = MEM32(random + 0x4);
                goto L_1F06F50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x26);
            MEM8(x24 + 0x710) = x25;
            f10 = MEM32(random + 0x8);
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f14 = MEM32(random);
            f9 = MEM32(random + 0x4);
            L_1F06F50:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1F06F60;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1F06F60:
            t5 = System.Collections.Generic.List<object>.get_Item(settings, x27);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F07014;
            }
            t6 = UnityEngine.GameObject.get_transform(t5);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F07014;
            }
            t7 = UnityEngine.Transform.get_localScale(t6);
            if (sqrt((((f10 - f13) * (f10 - f13)) + (((f14 - f11) * (f14 - f11)) + ((f9 - f12) * (f9 - f12))))) >= 0) {
                x27 = (x27 + 1);
                goto L_1F06EF4;
            }
            if ((x28 + 1) != 0x14) {
                x0 = t7;
                x28 = (x28 + 1);
                goto L_1F06DD4;
            }
            L_1F06FE4:
            return;
            L_1F07014:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
