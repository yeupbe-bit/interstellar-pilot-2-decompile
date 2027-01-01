// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1355
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class EnginePooler : MonoBehaviour
    {
        // ---- Fields ----
        private Dictionary<int, GameObject> activePoolObjects; // 0x18
        private Dictionary<int, List<GameObject>> pooledObjects; // 0x20
        private Dictionary<int, int> poolInstanceToPrefabMap; // 0x28
        private List<AudioSource> fadeOutAudioSources; // 0x30

        // ---- Methods ----

        // RVA: 0x1FC06E8 Offset: 0x1FC06E8
        public void CreatePool(string path, int instanceCount)
        {
            if ((*(0x3B0B233) & 1) != 0) {
                x19 = path;
                x2 = instanceCount;
                x20 = instanceCount;
                x21 = this;
                x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<GameObject>()));
                goto L_1FC0788;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<GameObject>>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<GameObject>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<GameObject>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GameObject>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<GameObject>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<GameObject>()));
            *(0x3B0B233) = 1;
            x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<GameObject>()));
            L_1FC0788:
            t1 = Pixelfactor.IP.UnityObjectHelper.LoadAll<object>(path);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FC09EC;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<GameObject>);
                x19 = t1;
                goto L_1FC07D4;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<GameObject>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1FC07BC:
            if (MEM64(x10 - 0x8) == x1) goto L_1FC07E4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FC07BC;
            }
            L_1FC07D4:
            il2cpp_helper_0xB00148(x19);
            goto L_1FC07F0;
            L_1FC07E4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FC07F0:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                goto L_1FC09F0;
            }
            x0 = t2;
            x19 = t2;
            x25 = &slot(methodof(System.Collections.Generic.Dictionary<int, List<GameObject>>.Add()));
            x26 = &slot(typeof(System.Collections.IEnumerator));
            x27 = &slot(typeof(System.Collections.Generic.IEnumerator<GameObject>));
            x28 = &slot(typeof(System.Collections.Generic.List<GameObject>));
            L_1FC082C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_1FC085C;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FC0844:
            if (MEM64(x10 - 0x8) == x1) goto L_1FC086C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FC0844;
            }
            L_1FC085C:
            il2cpp_helper_0xB00148(x19);
            goto L_1FC0878;
            L_1FC086C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FC0878:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FC0958;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_1FC08B8;
            }
            x0 = t3;
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FC08A0:
            if (MEM64(x10 - 0x8) == x1) goto L_1FC08C8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FC08A0;
            }
            L_1FC08B8:
            il2cpp_helper_0xB00148(x19);
            goto L_1FC08D4;
            L_1FC08C8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FC08D4:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_1FC09E0;
            }
            t5 = UnityEngine.Object.GetInstanceID(t4);
            il2cpp_helper_0xB0EBB0(MEM64(x28));
            if (x0 == 0) goto L_1FC09E4;
            System.Collections.Generic.List<object>.ctor(x0, 0x14);
            if (this.pooledObjects == 0) {
                x0 = this.pooledObjects;
                goto L_1FC09E8;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.pooledObjects, t5, x0);
            if (instanceCount < 1) goto L_1FC082C;
            x22 = t4;
            x23 = instanceCount;
            L_1FC093C:
            t6 = Pixelfactor.IP.Engine.EnginePooler.AddNewToPoolFromPrefab(this, x22, 1);
            if (instanceCount != 1) {
                x23 = (instanceCount - 1);
                goto L_1FC093C;
            }
            x0 = t6;
            goto L_1FC082C;
            L_1FC0958:
            x20 = 0;
            L_1FC095C:
            if (x19 == 0) goto L_1FC09C0;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1FC0998;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FC0980:
            if (MEM64(x10 - 0x8) == x1) goto L_1FC09A8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FC0980;
            }
            L_1FC0998:
            il2cpp_helper_0xB00148(x19);
            goto L_1FC09B4;
            L_1FC09A8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FC09B4:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FC09C0:
            if (x20 != 0) goto L_1FC09F4;
            return;
            L_1FC09E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC09E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC09E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC09EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC09F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FC09F4:
            il2cpp_helper_0xAF5570(x20);
            goto L_1FC0A20;
            L_1FC0A20:
            if (x1 != 1) {
                x21 = x0;
                goto L_1FC0A40;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            x0 = t9;
            x20 = MEM64(t8);
            goto L_1FC095C;
            L_1FC0A40:
            if (x19 == 0) {
                x20 = 0;
                goto L_1FC0AA8;
            }
            x20 = 0;
            L_1FC0A48:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1FC0A80;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FC0A68:
            if (MEM64(x10 - 0x8) == x1) goto L_1FC0A90;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FC0A68;
            }
            L_1FC0A80:
            il2cpp_helper_0xB00148(x19);
            goto L_1FC0A9C;
            L_1FC0A90:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FC0A9C:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FC0AA8:
            if (x20 != 0) goto L_1FC0AB4;
            _Unwind_Resume(x21);
            L_1FC0AB4:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_1FC0A48;
            }
            x21 = x0;
            goto L_1FC0AA8;
        }

        // RVA: 0x1FC0C04 Offset: 0x1FC0C04
        private void Update()
        {
            if ((*(0x3B0B234) & 1) != 0) {
                x19 = this;
                goto L_1FC0C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AudioSource>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AudioSource>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AudioSource>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B234) = 1;
            L_1FC0C60:
            if (this.fadeOutAudioSources == 0) {
                x0 = this.fadeOutAudioSources;
                goto L_1FC0D6C;
            }
            if (MEM32(this.fadeOutAudioSources + 0x18) < 1) goto L_1FC0D54;
            f9 = 0;
            x0 = this.fadeOutAudioSources;
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<AudioSource>.get_Item()));
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = &slot(methodof(System.Collections.Generic.List<AudioSource>.RemoveAt()));
            L_1FC0C94:
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t1;
                goto L_1FC0CB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t1;
            L_1FC0CB8:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1FC0D24;
            if (x21 == 0) {
                x0 = t2;
                goto L_1FC0D6C;
            }
            t3 = UnityEngine.AudioSource.get_volume(x21);
            if (t3 <= 0) goto L_1FC0D0C;
            t4 = RealTime.get_deltaTime();
            UnityEngine.AudioSource.set_volume(x21, 0);
            goto L_1FC0D3C;
            L_1FC0D0C:
            t5 = UnityEngine.Component.get_gameObject(x21);
            Pixelfactor.IP.Engine.EnginePooler.RecyclePoolObject(this, t5);
            L_1FC0D24:
            if (this.fadeOutAudioSources == 0) {
                x0 = this.fadeOutAudioSources;
                goto L_1FC0D6C;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.fadeOutAudioSources, x20);
            x20 = (x20 - 1);
            L_1FC0D3C:
            if (this.fadeOutAudioSources == 0) {
                x0 = this.fadeOutAudioSources;
                goto L_1FC0D6C;
            }
            if ((x20 + 1) < MEM32(this.fadeOutAudioSources + 0x18)) {
                x0 = this.fadeOutAudioSources;
                x20 = (x20 + 1);
                goto L_1FC0C94;
            }
            L_1FC0D54:
            return;
            L_1FC0D6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC0380 Offset: 0x1FC0380
        public void RecyclePoolObject(GameObject g)
        {
            if ((*(0x3B0B235) & 1) != 0) {
                x1 = g;
                x19 = g;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FC0408;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, int>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<GameObject>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.TryGetComponent<AudioSource>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot recycle object. Unknown prefab id." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot recycle object. Unknown instance id." /* string literal */);
            *(0x3B0B235) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FC0408:
            local_1c = 0;
            local_0 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FC0420;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FC0420:
            t1 = UnityEngine.Object.op_Inequality(g, 0);
            if ((t1 & 1) == 0) goto L_1FC0570;
            if (g == 0) {
                x0 = t1;
                goto L_1FC0584;
            }
            t2 = UnityEngine.Object.GetInstanceID(g);
            local_1c = -1;
            t3 = UnityEngine.GameObject.TryGetComponent<object>(g, (sp + 8));
            if ((t3 & 1) == 0) {
                x21 = t2;
                goto L_1FC0498;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1FC0584;
            }
            t4 = UnityEngine.AudioSource.get_volume(0);
            if (t4 <= 0) {
                x21 = t2;
                goto L_1FC0498;
            }
            Pixelfactor.IP.Engine.EnginePooler.StartAudioFadeOut(this, g, 0);
            goto L_1FC0570;
            L_1FC0498:
            UnityEngine.GameObject.SetActive(g, 0);
            if (this.poolInstanceToPrefabMap == 0) {
                x0 = this.poolInstanceToPrefabMap;
                goto L_1FC0584;
            }
            t5 = System.Collections.Generic.Dictionary<int, int>.TryGetValue(this.poolInstanceToPrefabMap, x21, (sp + 0x1c));
            if ((t5 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1FC0510;
            }
            local_0 = 0;
            if (this.pooledObjects == 0) {
                x0 = this.pooledObjects;
                goto L_1FC0584;
            }
            t6 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.pooledObjects, -1, sp);
            if ((t6 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_1FC0520;
            }
            Pixelfactor.IP.Engine.EnginePooler.ReturnObjectToPool(this, 0, g);
            goto L_1FC0570;
            L_1FC0510:
            x8 = MEM64(g);
            x9 = &slot("Cannot recycle object. Unknown instance id." /* string literal */);
            goto L_1FC052C;
            L_1FC0520:
            x8 = MEM64(g);
            x9 = &slot("Cannot recycle object. Unknown prefab id." /* string literal */);
            L_1FC052C:
            t7 = INDIRECT_CALL(MEM64(x8 + 0x168))(g, MEM64(x8 + 0x170), x2, x3, x4, x5, x6, x7);
            t8 = System.String.Concat(MEM64(x9), t7);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t8;
                goto L_1FC0564;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t8;
            L_1FC0564:
            UnityEngine.Debug.LogWarning(x19);
            L_1FC0570:
            return;
            L_1FC0584:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC0D70 Offset: 0x1FC0D70
        private void StartAudioFadeOut(GameObject g, AudioSource audioSource)
        {
            if ((*(0x3B0B236) & 1) != 0) {
                x0 = this;
                x1 = g;
                x19 = audioSource;
                x2 = audioSource;
                x20 = this;
                x21 = g;
                goto L_1FC0DB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AudioSource>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AudioSource>.Contains()));
            *(0x3B0B236) = 1;
            L_1FC0DB4:
            if (g == 0) goto L_1FC0EA4;
            t1 = UnityEngine.GameObject.get_transform(g);
            t2 = UnityEngine.Component.get_gameObject(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FC0EA4;
            }
            t3 = UnityEngine.GameObject.get_transform(t2);
            if (t1 == 0) {
                x0 = t3;
                goto L_1FC0EA4;
            }
            UnityEngine.Transform.SetParent(t1, t3);
            if (this.fadeOutAudioSources == 0) {
                x0 = this.fadeOutAudioSources;
                goto L_1FC0EA4;
            }
            t4 = System.Collections.Generic.List<object>.Contains(this.fadeOutAudioSources, audioSource);
            if ((t4 & 1) == 0) goto L_1FC0E24;
            return;
            L_1FC0E24:
            if (this.fadeOutAudioSources == 0) {
                x0 = this.fadeOutAudioSources;
                goto L_1FC0EA4;
            }
            MEM32(this.fadeOutAudioSources + 0x1C) = (MEM32(this.fadeOutAudioSources + 0x1C) + 1);
            if (MEM64(this.fadeOutAudioSources + 0x10) == 0) {
                x0 = this.fadeOutAudioSources;
                goto L_1FC0EA4;
            }
            if (MEM64(this.fadeOutAudioSources + 0x18) >= MEM32(MEM64(this.fadeOutAudioSources + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<AudioSource>.Add());
                goto L_1FC0E84;
            }
            MEM32(this.fadeOutAudioSources + 0x18) = (MEM64(this.fadeOutAudioSources + 0x18) + 1);
            MEM64((MEM64(this.fadeOutAudioSources + 0x10) + MEM64(this.fadeOutAudioSources + 0x18)) + 0x20) = audioSource;
            IL2CPP_WRITE_BARRIER(((MEM64(this.fadeOutAudioSources + 0x10) + MEM64(this.fadeOutAudioSources + 0x18)) + 0x20), audioSource); // tail call
            return;
            L_1FC0E84:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(this.fadeOutAudioSources + 0x10) + MEM64(this.fadeOutAudioSources + 0x18)) + 0x20), audioSource); // tail call
            return;
            L_1FC0EA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC10E8 Offset: 0x1FC10E8
        public GameObject GetPooledObjectOrCreate(GameObject prefab)
        {
            if ((*(0x3B0B237) & 1) != 0) {
                x0 = this;
                x1 = prefab;
                x19 = this;
                x20 = prefab;
                goto L_1FC114C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<GameObject>>.ContainsKey()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, GameObject>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("There is no pool for prefab: " /* string literal */);
            *(0x3B0B237) = 1;
            L_1FC114C:
            if (prefab == 0) goto L_1FC1280;
            t1 = UnityEngine.Object.GetInstanceID(prefab);
            if (this.pooledObjects == 0) {
                x0 = t1;
                goto L_1FC1280;
            }
            t2 = System.Collections.Generic.Dictionary<int, object>.ContainsKey(this.pooledObjects, t1);
            if ((t2 & 1) == 0) goto L_1FC120C;
            t3 = Pixelfactor.IP.Engine.EnginePooler.GetPooledObject(this, prefab);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t3;
                goto L_1FC11AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t3;
            L_1FC11AC:
            t4 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FC11D4;
            }
            t5 = Pixelfactor.IP.Engine.EnginePooler.AddNewToPoolFromPrefab(this, prefab, 0);
            x0 = t5;
            x21 = t5;
            L_1FC11D4:
            if (x21 == 0) goto L_1FC1280;
            t6 = UnityEngine.Object.GetInstanceID(x21);
            if (this.activePoolObjects == 0) {
                x0 = t6;
                goto L_1FC1280;
            }
            System.Collections.Generic.Dictionary<int, object>.set_Item(this.activePoolObjects, t6, x21);
            goto L_1FC126C;
            L_1FC120C:
            t7 = INDIRECT_CALL(MEM64(MEM64(prefab) + 0x168))(prefab, MEM64(MEM64(prefab) + 0x170), x2, x3, x4, x5, x6, x7);
            t8 = System.String.Concat("There is no pool for prefab: " /* string literal */, t7);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = t8;
                goto L_1FC1258;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = t8;
            L_1FC1258:
            UnityEngine.Debug.LogWarning(x20, x19);
            x21 = 0;
            L_1FC126C:
            return x21;
            L_1FC1280:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC1284 Offset: 0x1FC1284
        public GameObject GetPooledObject(GameObject prefab)
        {
            if ((*(0x3B0B238) & 1) != 0) {
                x0 = this;
                x1 = prefab;
                x19 = this;
                x20 = prefab;
                goto L_1FC12DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<GameObject>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GameObject>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GameObject>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GameObject>.get_Item()));
            *(0x3B0B238) = 1;
            L_1FC12DC:
            local_8 = 0;
            if (prefab == 0) goto L_1FC1384;
            t1 = UnityEngine.Object.GetInstanceID(prefab);
            local_8 = 0;
            if (this.pooledObjects == 0) {
                x0 = t1;
                goto L_1FC1384;
            }
            t2 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.pooledObjects, t1, (sp + 8));
            if ((t2 & 1) == 0) goto L_1FC136C;
            if (0 == 0) {
                x0 = 0;
                goto L_1FC1384;
            }
            if (cond_LT) goto L_1FC136C;
            t3 = System.Collections.Generic.List<object>.get_Item(0, (*(0x18) - 1));
            if (0 == 0) {
                x0 = t3;
                goto L_1FC1384;
            }
            System.Collections.Generic.List<object>.RemoveAt(0, (*(0x18) - 1));
            x19 = t3;
            goto L_1FC1370;
            L_1FC136C:
            x19 = 0;
            L_1FC1370:
            return x19;
            L_1FC1384:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC1388 Offset: 0x1FC1388
        public void ReturnAllObjectsToPool()
        {
            if ((*(0x3B0B239) & 1) != 0) {
                x19 = this;
                goto L_1FC13C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, GameObject>.get_Values()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<GameObject>()));
            *(0x3B0B239) = 1;
            L_1FC13C4:
            if (this.activePoolObjects == 0) {
                x0 = this.activePoolObjects;
                goto L_1FC1444;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.get_Values(this.activePoolObjects);
            t2 = System.Linq.Enumerable.ToArray<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FC1444;
            }
            if (MEM64(t2 + 0x18) < 1) goto L_1FC1430;
            x0 = t2;
            x20 = t2;
            x21 = 0;
            x22 = (t2 + 0x20);
            x8 = (MEM64(t2 + 0x18) & 0xffffffff);
            L_1FC140C:
            if (x21 >= x8) goto L_1FC1440;
            Pixelfactor.IP.Engine.EnginePooler.RecyclePoolObject(this, MEM64(x22[x21]));
            if ((x21 + 1) < MEM32(x20 + 0x18)) {
                x21 = (x21 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1FC140C;
            }
            L_1FC1430:
            return;
            L_1FC1440:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FC1444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC0ACC Offset: 0x1FC0ACC
        private GameObject AddNewToPoolFromPrefab(GameObject prefab, bool keepPooled)
        {
            if ((*(0x3B0B23A) & 1) != 0) {
                x1 = prefab;
                x19 = this;
                x2 = keepPooled;
                x20 = keepPooled;
                x21 = prefab;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FC0B34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<GameObject>>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B23A) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FC0B34:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_1FC0B4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_1FC0B4C:
            t1 = UnityEngine.Object.Instantiate<object>(prefab);
            if (prefab == 0) {
                x0 = t1;
                goto L_1FC0C00;
            }
            t2 = UnityEngine.Object.GetInstanceID(prefab);
            if (this.pooledObjects == 0) {
                x0 = t2;
                goto L_1FC0C00;
            }
            t3 = System.Collections.Generic.Dictionary<int, object>.get_Item(this.pooledObjects, t2);
            if (t1 == 0) {
                x0 = t3;
                goto L_1FC0C00;
            }
            t4 = UnityEngine.Object.GetInstanceID(t1);
            t5 = UnityEngine.Object.GetInstanceID(prefab);
            if (this.poolInstanceToPrefabMap == 0) {
                x0 = t5;
                goto L_1FC0C00;
            }
            System.Collections.Generic.Dictionary<int, int>.Add(this.poolInstanceToPrefabMap, t4, t5);
            if ((keepPooled & 1) == 0) {
                x22 = t1;
                goto L_1FC0BE8;
            }
            Pixelfactor.IP.Engine.EnginePooler.ReturnObjectToPool(this, t3, t1);
            x22 = t1;
            L_1FC0BE8:
            return x22;
            L_1FC0C00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC0EA8 Offset: 0x1FC0EA8
        private void ReturnObjectToPool(List<GameObject> pool, GameObject g)
        {
            if ((*(0x3B0B23B) & 1) != 0) {
                x1 = pool;
                x19 = g;
                x2 = g;
                x20 = pool;
                x21 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FC0F1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, GameObject>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.TryGetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GameObject>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GameObject>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B23B) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FC0F1C:
            local_8 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FC0F30;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FC0F30:
            t1 = UnityEngine.Object.op_Inequality(g, 0);
            if ((t1 & 1) == 0) goto L_1FC10D0;
            if (g == 0) {
                x0 = t1;
                goto L_1FC10E4;
            }
            t2 = UnityEngine.GameObject.TryGetComponent<object>(g, (sp + 8));
            if ((t2 & 1) == 0) goto L_1FC0F7C;
            if (0 == 0) {
                x0 = 0;
                goto L_1FC10E4;
            }
            if (((*(0xD8) >> 31) & 1) != 0) goto L_1FC0F7C;
            Pixelfactor.IP.Engine.Unit.CleanupUnit(0);
            L_1FC0F7C:
            t3 = UnityEngine.Object.GetInstanceID(g);
            if (this.activePoolObjects == 0) {
                x0 = t3;
                goto L_1FC10E4;
            }
            System.Collections.Generic.Dictionary<int, object>.Remove(this.activePoolObjects, t3);
            t4 = UnityEngine.GameObject.get_transform(g);
            t5 = UnityEngine.Component.get_gameObject(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FC10E4;
            }
            t6 = UnityEngine.GameObject.get_transform(t5);
            if (t4 == 0) {
                x0 = t6;
                goto L_1FC10E4;
            }
            UnityEngine.Transform.SetParent(t4, t6);
            t7 = UnityEngine.GameObject.get_transform(g);
            if (*(0x3B0666F) != 0) {
                x0 = t7;
                x21 = t7;
                goto L_1FC1014;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x21 = t7;
            L_1FC1014:
            if (x21 == 0) goto L_1FC10E4;
            UnityEngine.Transform.set_localPosition(x21, 0);
            UnityEngine.GameObject.SetActive(g, 0);
            if (pool == 0) goto L_1FC10E4;
            t8 = System.Collections.Generic.List<object>.Contains(pool, g);
            if ((t8 & 1) != 0) goto L_1FC10D0;
            MEM32(pool + 0x1C) = (MEM32(pool + 0x1C) + 1);
            if (MEM64(pool + 0x10) == 0) {
                x0 = t8;
                goto L_1FC10E4;
            }
            if (MEM64(pool + 0x18) >= MEM32(MEM64(pool + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<GameObject>.Add());
                goto L_1FC10B8;
            }
            MEM32(pool + 0x18) = (MEM64(pool + 0x18) + 1);
            MEM64((MEM64(pool + 0x10) + MEM64(pool + 0x18)) + 0x20) = g;
            IL2CPP_WRITE_BARRIER(((MEM64(pool + 0x10) + MEM64(pool + 0x18)) + 0x20), g);
            goto L_1FC10D0;
            L_1FC10B8:
            System.Collections.Generic.List<object>.AddWithResize(pool, g);
            L_1FC10D0:
            return;
            L_1FC10E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FC1448 Offset: 0x1FC1448
        public void .ctor()
        {
            if ((*(0x3B0B23C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, GameObject>));
                goto L_1FC14D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<GameObject>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, GameObject>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, GameObject>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, List<GameObject>>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AudioSource>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<AudioSource>));
            *(0x3B0B23C) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, GameObject>));
            L_1FC14D0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FC15BC;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.activePoolObjects = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, List<GameObject>>));
            if (x0 == 0) goto L_1FC15BC;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.pooledObjects = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, int>));
            if (x0 == 0) goto L_1FC15BC;
            System.Collections.Generic.Dictionary<int, int>.ctor(x0);
            this.poolInstanceToPrefabMap = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<AudioSource>));
            if (x0 == 0) goto L_1FC15BC;
            System.Collections.Generic.List<object>.ctor(x0);
            this.fadeOutAudioSources = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FC15BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
