// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1063
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class ActiveSectorData : MonoBehaviour
    {
        // ---- Fields ----
        public GameObject BackgroundObjectsRoot; // 0x18
        public string BackgroundMusicResourceName; // 0x20
        private EngineASX engine; // 0x28
        public GameObject SpaceFog; // 0x30
        private List<ParticleSystem> spaceFogParticleSystems; // 0x38

        // ---- Methods ----

        // RVA: 0x1F0B3F0 Offset: 0x1F0B3F0
        public void Init(EngineASX engine)
        {
            if ((*(0x3B0AAE9) & 1) != 0) {
                x19 = this;
                x20 = engine;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F0B450;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<ParticleSystem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponentsInChildren<ParticleSystem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.GameObject));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AAE9) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F0B450:
            this.engine = engine;
            IL2CPP_WRITE_BARRIER((this + 0x28), engine);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64((this + 0x28) + 0x8);
                goto L_1F0B478;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64((this + 0x28) + 0x8);
            L_1F0B478:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F0B4AC;
            if (this.SpaceFog == 0) {
                x0 = this.SpaceFog;
                goto L_1F0B5E8;
            }
            t2 = UnityEngine.GameObject.get_gameObject(this.SpaceFog);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F0B5E8;
            }
            UnityEngine.GameObject.SetActive(t2, 0);
            L_1F0B4AC:
            if (this.SpaceFog == 0) {
                x0 = this.SpaceFog;
                goto L_1F0B5E8;
            }
            t3 = UnityEngine.GameObject.GetComponentsInChildren<object>(this.SpaceFog);
            t4 = System.Linq.Enumerable.ToList<object>(t3);
            this.spaceFogParticleSystems = t4;
            IL2CPP_WRITE_BARRIER((this + 0x38), t4);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x18);
                x21 = this.BackgroundObjectsRoot;
                goto L_1F0B4FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x18);
            x21 = this.BackgroundObjectsRoot;
            L_1F0B4FC:
            t5 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t5 & 1) == 0) goto L_1F0B5D8;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.GameObject));
            if (x0 == 0) goto L_1F0B5E8;
            UnityEngine.GameObject.ctor(x0);
            t6 = UnityEngine.GameObject.get_transform(x0);
            t7 = UnityEngine.Component.get_transform(this);
            if (t6 == 0) {
                x0 = t7;
                goto L_1F0B5E8;
            }
            UnityEngine.Transform.SetParent(t6, t7, 0);
            t8 = UnityEngine.GameObject.get_transform(x0);
            if (*(0x3B0666F) != 0) {
                x0 = t8;
                x19 = t8;
                x21 = x0;
                goto L_1F0B594;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x19 = t8;
            x21 = x0;
            L_1F0B594:
            if (x19 == 0) goto L_1F0B5E8;
            UnityEngine.Transform.set_localPosition(x19, 0);
            MEM64(x20) = x21;
            IL2CPP_WRITE_BARRIER(x20, x21); // tail call
            return;
            L_1F0B5D8:
            return;
            L_1F0B5E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0B5EC Offset: 0x1F0B5EC
        public void OnSectorChanged()
        {
            if ((*(0x3B0AAEA) & 1) != 0) {
                x19 = this;
                goto L_1F0B628;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AAEA) = 1;
            L_1F0B628:
            if (this.BackgroundObjectsRoot == 0) {
                x0 = this.BackgroundObjectsRoot;
                goto L_1F0B754;
            }
            t1 = UnityEngine.GameObject.get_transform(this.BackgroundObjectsRoot);
            Pixelfactor.IP.UnityObjectHelper.DestroyChildren(t1, 1);
            Pixelfactor.IP.Engine.ActiveSectorData.ClearParticleSystems(this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F0B664;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F0B664:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1F0B684;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1F0B684:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F0B698;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F0B698:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F0B754;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_1F0B6C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_1F0B6C0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F0B744;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F0B6E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F0B6E4:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1F0B700;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1F0B700:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F0B714;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F0B714:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F0B754;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_1F0B754;
            }
            Pixelfactor.IP.Engine.Sector.GenerateSpaceBackground(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8));
            Pixelfactor.IP.Engine.ActiveSectorData.TryCreateBackgroundObjects(this); // tail call
            return;
            L_1F0B744:
            return;
            L_1F0B754:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0B918 Offset: 0x1F0B918
        private void TryCreateBackgroundObjects()
        {
            if ((*(0x3B0AAEB) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F0B968;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("ActiveSceneData: expecting engine to have ActiveScene" /* string literal */);
            *(0x3B0AAEB) = 1;
            L_1F0B968:
            if (this.engine == 0) goto L_1F0BAB4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.engine + 0x2C8);
                goto L_1F0B98C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.engine + 0x2C8);
            L_1F0B98C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F0BA70;
            if (this.BackgroundObjectsRoot == 0) {
                x0 = this.BackgroundObjectsRoot;
                goto L_1F0BAB4;
            }
            t2 = UnityEngine.GameObject.get_transform(this.BackgroundObjectsRoot);
            if (this.engine == 0) {
                x0 = t2;
                goto L_1F0BAB4;
            }
            if (MEM64(this.engine + 0x2C8) == 0) {
                x0 = MEM64(this.engine + 0x2C8);
                goto L_1F0BAB4;
            }
            t3 = UnityEngine.Component.get_transform(MEM64(this.engine + 0x2C8));
            if (t3 == 0) {
                x0 = t3;
                goto L_1F0BAB4;
            }
            t4 = UnityEngine.Transform.get_position(t3);
            if (t2 == 0) {
                x0 = t4;
                goto L_1F0BAB4;
            }
            UnityEngine.Transform.set_position(t2, 0);
            Pixelfactor.IP.Engine.ActiveSectorData.CreateAsteroidClusterBackgroundObjects(this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F0BA08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F0BA08:
            if (*(0x3B07B16) != 0) goto L_1F0BA28;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F0BA28:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F0BA3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F0BA3C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0BAB4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F0BAB4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) == 0) goto L_1F0BAB4;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) + 0x18) == 0) goto L_1F0BAA8;
            Pixelfactor.IP.Engine.ActiveSectorData.CreateDistantBackgroundObjects(this); // tail call
            return;
            L_1F0BA70:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("ActiveSceneData: expecting engine to have ActiveScene" /* string literal */);
                goto L_1F0BA90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("ActiveSceneData: expecting engine to have ActiveScene" /* string literal */);
            L_1F0BA90:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
            L_1F0BAA8:
            return;
            L_1F0BAB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0BDE0 Offset: 0x1F0BDE0
        private void CreateDistantBackgroundObjects()
        {
            local_8 = this;
            if ((*(0x3B0AAEC) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.HashSet<int>));
                goto L_1F0BEE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<ValueTuple<Sector, int>>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<ValueTuple<Sector, int>>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<ValueTuple<Sector, int>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<ValueTuple<Sector, int>>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<ValueTuple<Sector, int>>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.ValueTuple<Sector, int>..ctor()));
            *(0x3B0AAEC) = 1;
            x19 = &slot(typeof(System.Collections.Generic.HashSet<int>));
            L_1F0BEE8:
            local_30 = f0;
            local_38 = f0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1F0C30C;
            System.Collections.Generic.HashSet<int>.ctor(x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Queue<ValueTuple<Sector, int>>));
            if (x0 == 0) goto L_1F0C30C;
            System.Collections.Generic.Queue<ValueTuple<object, int>>.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = x0;
                x21 = x0;
                x9 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F0BF5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = x0;
            x21 = x0;
            x9 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F0BF5C:
            if (*(0x3B067FB) != 0) goto L_1F0BF88;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x9 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F0BF88:
            if (MEM32(MEM64(x9) + 0xE0) != 0) {
                x0 = MEM64(x9);
                goto L_1F0BFA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x9));
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            L_1F0BFA4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F0C30C;
            local_10 = 0;
            local_18 = 0;
            System.ValueTuple<object, int>.ctor((sp + 0x10), MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8), 0);
            System.Collections.Generic.Queue<ValueTuple<object, int>>.Enqueue(x21, 0);
            if (this.engine == 0) goto L_1F0C30C;
            if (MEM64(this.engine + 0x2C8) == 0) goto L_1F0C30C;
            System.Collections.Generic.HashSet<int>.Add(x20, MEM32(MEM64(this.engine + 0x2C8) + 0x70));
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x27 = &slot(methodof(System.ValueTuple<Sector, int>..ctor()));
                x28 = &slot(methodof(System.Collections.Generic.Queue<ValueTuple<Sector, int>>.Enqueue()));
                goto L_1F0C02C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x27 = &slot(methodof(System.ValueTuple<Sector, int>..ctor()));
            x28 = &slot(methodof(System.Collections.Generic.Queue<ValueTuple<Sector, int>>.Enqueue()));
            L_1F0C02C:
            if (*(0x3B07B16) != 0) {
                x19 = 0x3b07000;
                goto L_1F0C04C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x19 = 0x3b07000;
            L_1F0C04C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F0C060;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F0C060:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0C30C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F0C30C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) == 0) goto L_1F0C30C;
            if (MEM8(x19 + 0xB16) != 0) {
                x22 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) + 0x34);
                goto L_1F0C09C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x19 + 0xB16) = 1;
            x0 = MEM64(x23);
            x22 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) + 0x34);
            L_1F0C09C:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F0C0AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            L_1F0C0AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0C30C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F0C30C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) == 0) goto L_1F0C30C;
            if (MEM32(x21 + 0x20) < 1) goto L_1F0C2EC;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            x26 = (x22 > MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) + 0x38) ? x22 : MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) + 0x38));
            L_1F0C0F0:
            t1 = System.Collections.Generic.Queue<ValueTuple<object, int>>.Dequeue(x21);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = x1;
                x24 = t1;
                x9 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F0C12C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = x1;
            x24 = t1;
            x9 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F0C12C:
            if (*(0x3B067FB) != 0) goto L_1F0C154;
            IL2CPP_RUNTIME_CLASS_INIT(x9);
            *(0x3B067FB) = 1;
            x9 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F0C154:
            if (MEM32(MEM64(x9) + 0xE0) != 0) {
                x0 = MEM64(x9);
                goto L_1F0C170;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x9));
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            L_1F0C170:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F0C30C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x25 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_1F0C198;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x25 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_1F0C198:
            t2 = UnityEngine.Object.op_Inequality(x24, x25);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F0C1BC;
            }
            Pixelfactor.IP.Engine.ActiveSectorData.CreateDistantBackgroundObjectsForSector(this, x24, x23);
            L_1F0C1BC:
            if (x24 == 0) goto L_1F0C30C;
            if (MEM64(x24 + 0xB8) == 0) {
                x0 = MEM64(x24 + 0xB8);
                goto L_1F0C30C;
            }
            t3 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(MEM64(x24 + 0xB8));
            local_30 = 0;
            local_38 = 0;
            x0 = t3;
            x24 = (x23 + 1);
            L_1F0C1E8:
            t4 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x30));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F0C268;
            }
            if (local_48 == 0) {
                x0 = t4;
                goto L_1F0C28C;
            }
            if (x26 < x23) {
                x0 = t4;
                goto L_1F0C1E8;
            }
            if (MEM8(local_48 + 0x30) != 0) {
                x0 = t4;
                goto L_1F0C1E8;
            }
            if (x25 == 0) {
                x0 = t4;
                goto L_1F0C294;
            }
            t5 = System.Collections.Generic.HashSet<int>.Contains(x20, MEM32(x25 + 0x70));
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_1F0C1E8;
            }
            t6 = System.Collections.Generic.HashSet<int>.Add(x20, MEM32(x25 + 0x70));
            local_10 = 0;
            local_18 = 0;
            System.ValueTuple<object, int>.ctor((sp + 0x10), x25, x24);
            System.Collections.Generic.Queue<ValueTuple<object, int>>.Enqueue(x21, 0);
            goto L_1F0C1E8;
            L_1F0C268:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x30));
            if (MEM32(x21 + 0x20) >= 1) goto L_1F0C0F0;
            goto L_1F0C2EC;
            L_1F0C28C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F0C30C;
            L_1F0C294:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F0C30C;
            L_1F0C2EC:
            return;
            L_1F0C30C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x24 = 0;
            goto L_1F0C31C;
            L_1F0C31C:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x30));
            if (x24 != 0) goto L_1F0C33C;
            _Unwind_Resume(x23);
            L_1F0C33C:
            il2cpp_helper_0xAF5570(x24);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F0C348 Offset: 0x1F0C348
        private void CreateDistantBackgroundObjectsForSector(Sector neighbourSector, int jumpDistance)
        {
            local_10 = this;
            if ((*(0x3B0AAED) & 1) != 0) {
                x1 = neighbourSector;
                x19 = neighbourSector;
                x2 = jumpDistance;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x23 = jumpDistance;
                goto L_1F0C408;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ActiveUnitPlanet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitPlanet>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AAED) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F0C408:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F0C420;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F0C420:
            if (*(0x3B07B16) != 0) {
                x28 = 0x3b07000;
                goto L_1F0C440;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x28 = 0x3b07000;
            L_1F0C440:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F0C454;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F0C454:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0CCB0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F0CCB0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) == 0) goto L_1F0CCB0;
            if (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) + 0x34) < jumpDistance) {
                x20 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_1F0C7C4;
            }
            if (neighbourSector == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_1F0CCB0;
            }
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(neighbourSector, 0x100);
            if (t1 == 0) {
                x20 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x27 = &slot(typeof(UnityEngine.Object));
                goto L_1F0C7C4;
            }
            local_c = jumpDistance;
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_30 = local_18;
            local_40 = local_28;
            x0 = t2;
            x20 = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = 0x3b06000;
            x26 = &slot(methodof(UnityEngine.Component.GetComponent<UnitPlanet>()));
            x27 = &slot(typeof(UnityEngine.Object));
            L_1F0C4E4:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F0C7A4;
            }
            if (x24 == 0) {
                x0 = t3;
                goto L_1F0CCA8;
            }
            t4 = UnityEngine.Component.GetComponent<object>(x24);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F0CCAC;
            }
            t5 = Pixelfactor.IP.Engine.Core.Units.UnitPlanet.get_IsMoon(t4);
            if ((t5 & 1) == 0) goto L_1F0C574;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F0C528;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F0C528:
            if (MEM8(x28 + 0xB16) != 0) goto L_1F0C53C;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x28 + 0xB16) = x20;
            L_1F0C53C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F0C550;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F0C550:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0CCBC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F0CCC0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) == 0) goto L_1F0CCC4;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) + 0x30) == 0) goto L_1F0C4E4;
            L_1F0C574:
            t6 = INDIRECT_CALL(MEM64(MEM64(x24) + 0x1B8))(x24, MEM64(MEM64(x24) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t7 = Pixelfactor.IP.Engine.ActiveSectorData.GetDistantCelestialBodyRenderPosition(t6, neighbourSector, x2);
            t8 = Pixelfactor.IP.Engine.ActiveSectorData.ShouldDrawDistantCelestialBody(t7, x1);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1F0C4E4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1F0C5B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            L_1F0C5B0:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1F0C5C4;
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x23 + 0x7FB) = x20;
            L_1F0C5C4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F0C5D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F0C5D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F0CCC8;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.InstantiateActiveUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(x24 + 0xE0));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x24 = t9;
                goto L_1F0C604;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x24 = t9;
            L_1F0C604:
            t10 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1F0C4E4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F0C628;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F0C628:
            if (MEM8(x28 + 0xB16) != 0) goto L_1F0C63C;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x28 + 0xB16) = x20;
            L_1F0C63C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F0C650;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F0C650:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0CCD4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F0CCD8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) == 0) goto L_1F0CCDC;
            if (MEM8(x28 + 0xB16) != 0) {
                f11 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) + 0x20);
                goto L_1F0C688;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x28 + 0xB16) = x20;
            f11 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) + 0x20);
            x0 = MEM64(x21);
            L_1F0C688:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F0C698;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_1F0C698:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0CCE0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F0CCE4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) == 0) goto L_1F0CCE8;
            Pixelfactor.IP.Engine.ActiveSectorData.DrawDistantCelestialBody(this, x24, x2, x3);
            if (MEM8(x28 + 0xB16) != 0) goto L_1F0C6E8;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x28 + 0xB16) = x20;
            L_1F0C6E8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F0C6FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F0C6FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0CCEC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F0CCF0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) == 0) goto L_1F0CCF4;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA8) + 0x54) != 0) goto L_1F0C4E4;
            if (x24 == 0) goto L_1F0CD00;
            t11 = UnityEngine.Component.GetComponent<object>(x24);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x24 = t11;
                goto L_1F0C74C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x24 = t11;
            L_1F0C74C:
            t12 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_1F0C4E4;
            }
            if (x24 == 0) {
                x0 = t12;
                goto L_1F0CD04;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x25 = MEM64(x24 + 0x18);
                goto L_1F0C778;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x25 = MEM64(x24 + 0x18);
            L_1F0C778:
            t13 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_1F0C4E4;
            }
            if (MEM64(x24 + 0x18) == 0) {
                x0 = MEM64(x24 + 0x18);
                goto L_1F0CD08;
            }
            UnityEngine.Renderer.set_enabled(MEM64(x24 + 0x18), 0);
            goto L_1F0C4E4;
            L_1F0C7A4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x30));
            x20 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            L_1F0C7C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F0C7D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F0C7D4:
            if (MEM8(x28 + 0xB16) != 0) goto L_1F0C7F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x28 + 0xB16) = 1;
            L_1F0C7F0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x8 = MEM64(x21);
                goto L_1F0C808;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x8 = MEM64(x21);
            L_1F0C808:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) == 0) goto L_1F0CCB0;
            if (MEM64(MEM64(MEM64(x8 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F0CCB0;
            if (MEM64(MEM64(MEM64(MEM64(x8 + 0xB8) + 0x8) + 0x268) + 0x40) == 0) goto L_1F0CCB0;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x8 + 0xB8) + 0x8) + 0x268) + 0x40) + 0x31) == 0) goto L_1F0CC78;
            if (MEM32(x8 + 0xE0) != 0) goto L_1F0C83C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            L_1F0C83C:
            if (MEM8(x28 + 0xB16) != 0) goto L_1F0C858;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x28 + 0xB16) = 1;
            L_1F0C858:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F0C86C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F0C86C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0CCB0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F0CCB0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) == 0) goto L_1F0CCB0;
            if (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) + 0x38) < x23) goto L_1F0CC78;
            if (neighbourSector == 0) goto L_1F0CCB0;
            t14 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(neighbourSector, 0x200);
            if (t14 == 0) goto L_1F0CC78;
            t15 = System.Collections.Generic.HashSet<object>.GetEnumerator(t14);
            local_30 = local_18;
            local_40 = local_28;
            f13 = *(0x2ADDC48);
            f14 = *(0x2ADDBE8);
            f15 = ?;
            x0 = t15;
            x20 = 1;
            x23 = &slot(typeof(UnityEngine.Vector3));
            L_1F0C8E8:
            t16 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t16 & 1) == 0) {
                x0 = t16;
                goto L_1F0CC64;
            }
            if (x24 == 0) {
                x0 = t16;
                goto L_1F0CCB4;
            }
            if (MEM64(x24 + 0xE0) == 0) {
                x0 = t16;
                goto L_1F0CCB8;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x25 = MEM64(MEM64(x24 + 0xE0) + 0x40);
                goto L_1F0C91C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x25 = MEM64(MEM64(x24 + 0xE0) + 0x40);
            L_1F0C91C:
            t17 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t17 & 1) == 0) {
                x0 = t17;
                goto L_1F0C8E8;
            }
            if (MEM64(x24 + 0xE0) == 0) {
                x0 = t17;
                goto L_1F0CCCC;
            }
            if (MEM64(MEM64(x24 + 0xE0) + 0x40) == 0) {
                x0 = t17;
                goto L_1F0CCD0;
            }
            t18 = System.String.IsNullOrEmpty(MEM64(MEM64(MEM64(x24 + 0xE0) + 0x40) + 0x40));
            if ((t18 & 1) != 0) {
                x0 = t18;
                goto L_1F0C8E8;
            }
            t19 = INDIRECT_CALL(MEM64(MEM64(x24) + 0x1B8))(x24, MEM64(MEM64(x24) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t20 = Pixelfactor.IP.Engine.ActiveSectorData.GetDistantCelestialBodyRenderPosition(t19, neighbourSector, x2);
            t21 = Pixelfactor.IP.Engine.ActiveSectorData.ShouldDrawDistantCelestialBody(t20, x1);
            if ((t21 & 1) == 0) {
                x0 = t21;
                goto L_1F0C8E8;
            }
            if (MEM64(x24 + 0xE0) == 0) {
                x0 = t21;
                goto L_1F0CCF8;
            }
            if (MEM64(MEM64(x24 + 0xE0) + 0x40) == 0) {
                x0 = t21;
                goto L_1F0CCFC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f10 = f1;
                f11 = f2;
                f9 = f0;
                x25 = MEM64(MEM64(MEM64(x24 + 0xE0) + 0x40) + 0x40);
                goto L_1F0C9A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f10 = f1;
            f11 = f2;
            f9 = f0;
            x25 = MEM64(MEM64(MEM64(x24 + 0xE0) + 0x40) + 0x40);
            L_1F0C9A0:
            t22 = Pixelfactor.IP.Engine.EngineASX.LoadAndInstantiateActiveUnit(x25);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x25 = t22;
                goto L_1F0C9C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x25 = t22;
            L_1F0C9C0:
            t23 = UnityEngine.Object.op_Inequality(x25, 0);
            if ((t23 & 1) == 0) {
                x0 = t23;
                goto L_1F0C8E8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = MEM32(x24 + 0x60);
                goto L_1F0C9E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = MEM32(x24 + 0x60);
            L_1F0C9E8:
            if (MEM8(x28 + 0xB16) != 0) goto L_1F0C9FC;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x28 + 0xB16) = x20;
            L_1F0C9FC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F0CA10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F0CA10:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0CD0C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F0CD10;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) == 0) goto L_1F0CD14;
            if (MEM8(x28 + 0xB16) != 0) {
                f12 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) + 0x3C);
                goto L_1F0CA48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x28 + 0xB16) = x20;
            f12 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) + 0x3C);
            x0 = MEM64(x21);
            L_1F0CA48:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F0CA58;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            L_1F0CA58:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0CD18;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F0CD1C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) == 0) goto L_1F0CD20;
            Pixelfactor.IP.Engine.ActiveSectorData.DrawDistantCelestialBody(this, x25, x2, x3);
            if (x25 == 0) goto L_1F0CD24;
            t24 = UnityEngine.Component.get_transform(x25);
            if (t24 == 0) {
                x0 = t24;
                goto L_1F0CD28;
            }
            t25 = UnityEngine.Transform.get_position(t24);
            if (*(0x3B0666F) != 0) {
                f10 = f1;
                f11 = f2;
                f8 = ((f8 * f12) * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) + 0x1C));
                f9 = f0;
                x0 = t25;
                goto L_1F0CAE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            *(0x3B0666F) = x20;
            f10 = f1;
            f11 = f2;
            f8 = ((f8 * f12) * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) + 0x1C));
            f9 = f0;
            L_1F0CAE0:
            Pixelfactor.IP.Misc.FaceCamera.GetRotation(x0, x1);
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            UnityEngine.Quaternion.Internal_MakePositive(0);
            t26 = UnityEngine.Component.get_transform(x25);
            t27 = fmodf((float)(MEM32(x24 + 0x48)), 0x43b40000);
            t28 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t26 == 0) {
                x0 = t28;
                goto L_1F0CD2C;
            }
            UnityEngine.Transform.set_rotation(t26, 0);
            if (MEM8(x28 + 0xB16) != 0) {
                x20 = 1;
                goto L_1F0CB88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x28 + 0xB16) = 1;
            x20 = 1;
            L_1F0CB88:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F0CB9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F0CB9C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0CD30;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F0CD34;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) == 0) goto L_1F0CD38;
            if ((f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) + 0x40)) <= 0) goto L_1F0C8E8;
            t29 = fmodf((float)(MEM32(x24 + 0x48)), (f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) + 0x40)));
            t30 = UnityEngine.Component.get_transform(x25);
            if (t30 == 0) {
                x0 = t30;
                goto L_1F0CD3C;
            }
            UnityEngine.Transform.get_localPosition(t30);
            if (*(0x3B06671) != 0) {
                f10 = f0;
                f11 = f1;
                f12 = f2;
                f8 = (f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) + 0x40));
                f9 = t29;
                x24 = t30;
                goto L_1F0CC24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            *(0x3B06671) = x20;
            f10 = f0;
            f11 = f1;
            f12 = f2;
            f8 = (f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) + 0x40));
            f9 = t29;
            x24 = t30;
            L_1F0CC24:
            UnityEngine.Transform.set_localPosition(x24, 0);
            goto L_1F0C8E8;
            L_1F0CC64:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x30));
            L_1F0CC78:
            return;
            L_1F0CCA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CCAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CCB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CCB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CCB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CCBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CCC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CCC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CCC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CCCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CCD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CCD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CCD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CCDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CCE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CCE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CCE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CCEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CCF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CCF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CCF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CCFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CD00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CD04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CD08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CD0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CD10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CD14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CD18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CD1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CD20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CD24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CD28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CD2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CD30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CD34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CD38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0CD3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F0CE80;
            L_1F0CE80:
            if (x1 != 1) {
                x24 = x0;
                goto L_1F0CEBC;
            }
            t31 = __cxa_begin_catch(x0);
            t32 = __cxa_end_catch(t31);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t31) == 0) goto L_1F0CC78;
            il2cpp_helper_0xAF5570(MEM64(t31));
            x24 = x0;
            L_1F0CEBC:
            x19 = 0;
            goto L_1F0CEC8;
            L_1F0CEC8:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x30));
            if (x19 == 0) goto L_1F0CF68;
            il2cpp_helper_0xAF5570(x19);
            goto L_1F0CEFC;
            L_1F0CEFC:
            if (x1 != 1) {
                x24 = x0;
                goto L_1F0CF44;
            }
            t33 = __cxa_begin_catch(x0);
            t34 = __cxa_end_catch(t33);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t33) == 0) {
                x20 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
                x25 = MEM64(t33);
                goto L_1F0C7C4;
            }
            il2cpp_helper_0xAF5570(MEM64(t33));
            x24 = x0;
            L_1F0CF44:
            x25 = 0;
            goto L_1F0CF50;
            L_1F0CF50:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x30));
            if (x25 != 0) goto L_1F0CF70;
            L_1F0CF68:
            _Unwind_Resume(x24);
            L_1F0CF70:
            il2cpp_helper_0xAF5570(x25);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F0D370 Offset: 0x1F0D370
        private void DrawDistantCelestialBody(Vector3 position, ActiveUnit activeUnit, float scaleMultiplier = 1)
        {
            if (position == 0) {
                x0 = this;
                x1 = position;
                x2 = activeUnit;
                x3 = scaleMultiplier;
                goto L_1F0D42C;
            }
            t1 = UnityEngine.Component.get_transform(position);
            if (this.BackgroundObjectsRoot == 0) {
                x0 = t1;
                goto L_1F0D42C;
            }
            t2 = UnityEngine.GameObject.get_transform(this.BackgroundObjectsRoot);
            if (t1 == 0) {
                x0 = t2;
                goto L_1F0D42C;
            }
            UnityEngine.Transform.SetParent(t1, t2);
            t3 = UnityEngine.Component.get_transform(position);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F0D42C;
            }
            UnityEngine.Transform.set_localScale(t3, 0);
            t4 = UnityEngine.Component.get_transform(position);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F0D42C;
            }
            UnityEngine.Transform.set_localPosition(t4, 0); // tail call
            return;
            L_1F0D42C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0D258 Offset: 0x1F0D258
        private bool ShouldDrawDistantCelestialBody(Vector3 position)
        {
            if ((*(0x3B0AAEE) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = position;
                goto L_1F0D294;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AAEE) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_1F0D294:
            if (*(0x3B067B8) != 0) goto L_1F0D2B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            L_1F0D2B4:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F0D2D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F0D2D4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F0D2E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F0D2E4:
            if (*(0x3B07B16) != 0) goto L_1F0D304;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F0D304:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F0D318;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1F0D318:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0D36C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F0D36C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) == 0) goto L_1F0D36C;
            return (sqrt(((f8 * f8) + ((f10 * f10) + (f9 * f9)))) < 0 ? 1 : 0);
            L_1F0D36C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0CF7C Offset: 0x1F0CF7C
        private Vector3 GetDistantCelestialBodyRenderPosition(Sector sector, Vector3 sectorPosition)
        {
            local_10 = f1;
            local_20 = f0;
            if ((*(0x3B0AAEF) & 1) != 0) {
                f8 = f2;
                x0 = this;
                x1 = sector;
                x19 = sector;
                x2 = sectorPosition;
                goto L_1F0CFD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AAEF) = 1;
            f8 = f2;
            L_1F0CFD0:
            if (sector == 0) goto L_1F0D254;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = MEM32(sector + 0xA8);
                f9 = MEM64(sector + 0xA0);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F0CFF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = MEM32(sector + 0xA8);
            f9 = MEM64(sector + 0xA0);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F0CFF4:
            if (*(0x3B067FB) != 0) goto L_1F0D014;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F0D014:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F0D028;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F0D028:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F0D254;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) goto L_1F0D254;
            if (*(0x3B0670F) != 0) {
                f11 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) + 0xA0);
                f12 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) + 0xA8);
                goto L_1F0D064;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f11 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) + 0xA0);
            f12 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) + 0xA8);
            L_1F0D064:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f10 - f12);
                f9 = (f9 - f11);
                x19 = &slot(typeof(System.Math));
                goto L_1F0D084;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f10 - f12);
            f9 = (f9 - f11);
            x19 = &slot(typeof(System.Math));
            L_1F0D084:
            local_30 = sqrt(((f10 * f10) + (f9 * f9)));
            if (sqrt(((f10 * f10) + (f9 * f9))) <= *(0x2ADDC54)) {
                f2 = sqrt(((f10 * f10) + (f9 * f9)));
                goto L_1F0D0BC;
            }
            f10 = (f10 / sqrt(((f10 * f10) + (f9 * f9))));
            f2 = sqrt(((f10 * f10) + (f9 * f9)));
            f9 = (f9 / ((f10 * f10) + (f9 * f9)));
            goto L_1F0D0F8;
            L_1F0D0BC:
            if (*(0x3B0666F) != 0) goto L_1F0D0E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            f2 = sqrt(((f10 * f10) + (f9 * f9)));
            L_1F0D0E0:
            f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            f9 = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            L_1F0D0F8:
            if (*(0x3B067B8) != 0) goto L_1F0D11C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067B8) = 1;
            f2 = sqrt(((f10 * f10) + (f9 * f9)));
            L_1F0D11C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F0D138;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            f2 = sqrt(((f10 * f10) + (f9 * f9)));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F0D138:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F0D14C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            f2 = sqrt(((f10 * f10) + (f9 * f9)));
            L_1F0D14C:
            if (*(0x3B07B16) != 0) {
                x20 = 0x3b07000;
                goto L_1F0D170;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            f2 = sqrt(((f10 * f10) + (f9 * f9)));
            x20 = 0x3b07000;
            L_1F0D170:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1F0D188;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            f2 = sqrt(((f10 * f10) + (f9 * f9)));
            x0 = MEM64(x19);
            L_1F0D188:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0D254;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F0D254;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) == 0) goto L_1F0D254;
            if (MEM8(x20 + 0xB16) != 0) {
                f5 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) + 0x24);
                goto L_1F0D1D0;
            }
            local_0 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) + 0x24);
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x20 + 0xB16) = 1;
            f2 = sqrt(((f10 * f10) + (f9 * f9)));
            f5 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) + 0x24);
            x0 = MEM64(x19);
            L_1F0D1D0:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F0D1EC;
            local_0 = f5;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            f2 = sqrt(((f10 * f10) + (f9 * f9)));
            x0 = MEM64(x19);
            L_1F0D1EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0D254;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F0D254;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x40) == 0) goto L_1F0D254;
            return x0;
            L_1F0D254:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0D430 Offset: 0x1F0D430
        private Light FindFirstChildDirectionalLight()
        {
            if ((*(0x3B0AAF0) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<Light>()));
                goto L_1F0D464;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<Light>()));
            *(0x3B0AAF0) = 1;
            x21 = &slot(methodof(UnityEngine.Component.GetComponentsInChildren<Light>()));
            L_1F0D464:
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F0D4D8;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_1F0D4C0;
            x0 = t1;
            x19 = t1;
            x21 = 0;
            x8 = MEM32(t1 + 0x18);
            L_1F0D488:
            if (x21 >= x8) goto L_1F0D4D4;
            if (MEM64((x19 + x21) + 0x20) == 0) goto L_1F0D4D8;
            t2 = UnityEngine.Light.get_type(MEM64((x19 + x21) + 0x20));
            if (t2 == 1) {
                x20 = MEM64((x19 + x21) + 0x20);
                goto L_1F0D4C4;
            }
            if ((x21 + 1) < MEM32(x19 + 0x18)) {
                x0 = t2;
                x21 = (x21 + 1);
                x8 = MEM32(x19 + 0x18);
                goto L_1F0D488;
            }
            L_1F0D4C0:
            x20 = 0;
            L_1F0D4C4:
            return x20;
            L_1F0D4D4:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F0D4D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0BAB8 Offset: 0x1F0BAB8
        private void CreateAsteroidClusterBackgroundObjects()
        {
            if ((*(0x3B0AAF1) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F0BB48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<AsteroidCluster>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Random));
            *(0x3B0AAF1) = 1;
            L_1F0BB48:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.engine == 0) goto L_1F0BD28;
            if (MEM64(this.engine + 0x2C8) == 0) {
                x0 = MEM64(this.engine + 0x2C8);
                goto L_1F0BD28;
            }
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(MEM64(this.engine + 0x2C8), 0x200);
            if (t1 == 0) goto L_1F0BCE0;
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x25 = 0x3b07000;
            x26 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x27 = &slot(methodof(UnityEngine.Component.GetComponent<AsteroidCluster>()));
            x28 = &slot(typeof(System.Random));
            L_1F0BBC0:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F0BCCC;
            }
            if (x22 == 0) {
                x0 = t3;
                goto L_1F0BD08;
            }
            t4 = UnityEngine.Component.GetComponent<object>(x22);
            il2cpp_helper_0xB0EBB0(MEM64(x28));
            if (x0 == 0) goto L_1F0BD0C;
            System.Random.ctor(x0, (MEM32(x22 + 0x48) + x29));
            if (t4 == 0) goto L_1F0BD10;
            t5 = UnityEngine.Component.get_transform(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F0BD14;
            }
            UnityEngine.Transform.get_position(t5);
            if (this.BackgroundObjectsRoot == 0) {
                x0 = this.BackgroundObjectsRoot;
                goto L_1F0BD18;
            }
            t6 = UnityEngine.GameObject.get_transform(this.BackgroundObjectsRoot);
            if (MEM64(t4 + 0x20) == 0) {
                x0 = t6;
                goto L_1F0BD1C;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x21 = t4;
                x22 = x0;
                x23 = t6;
                x24 = MEM64(MEM64(t4 + 0x20) + 0x18);
                goto L_1F0BC64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x21 = t4;
            x22 = x0;
            x23 = t6;
            x24 = MEM64(MEM64(t4 + 0x20) + 0x18);
            L_1F0BC64:
            if (MEM8(x25 + 0xB16) != 0) goto L_1F0BC7C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x25 + 0xB16) = 1;
            L_1F0BC7C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F0BC90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F0BC90:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0BD20;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F0BD24;
            Pixelfactor.IP.Engine.AsteroidFieldInstantiator.Instantiate(x21, x23, x24, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E0), x22, x5);
            goto L_1F0BBC0;
            L_1F0BCCC:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_1F0BCE0:
            return;
            L_1F0BD08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0BD0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0BD10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0BD14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0BD18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0BD1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0BD20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0BD24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0BD28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F0BD6C;
            L_1F0BD6C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F0BDA8;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_1F0BCE0;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1F0BDA8:
            x20 = 0;
            goto L_1F0BDB4;
            L_1F0BDB4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F0BDD4;
            _Unwind_Resume(x19);
            L_1F0BDD4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F0D4DC Offset: 0x1F0D4DC
        public void StopParticleSystems()
        {
            if ((*(0x3B0AAF2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F0D544;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ParticleSystem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AAF2) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F0D544:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.SpaceFog;
                goto L_1F0D560;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.SpaceFog;
            L_1F0D560:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F0D5D0;
            if (this.spaceFogParticleSystems == 0) {
                x0 = this.spaceFogParticleSystems;
                goto L_1F0D5E4;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(this.spaceFogParticleSystems);
            x0 = t2;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.MoveNext()));
            L_1F0D5A0:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F0D5C4;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1F0D5E0;
            }
            UnityEngine.ParticleSystem.Stop(0);
            goto L_1F0D5A0;
            L_1F0D5C4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F0D5D0:
            return;
            L_1F0D5E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0D5E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F0D5F0;
            L_1F0D5F0:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F0D62C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1F0D5D0;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1F0D62C:
            x20 = 0;
            goto L_1F0D638;
            L_1F0D638:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F0D658;
            _Unwind_Resume(x19);
            L_1F0D658:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F0B758 Offset: 0x1F0B758
        public void ClearParticleSystems()
        {
            if ((*(0x3B0AAF3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F0B7C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ParticleSystem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AAF3) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F0B7C4:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.SpaceFog;
                goto L_1F0B7E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.SpaceFog;
            L_1F0B7E0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F0B880;
            if (this.spaceFogParticleSystems == 0) {
                x0 = this.spaceFogParticleSystems;
                goto L_1F0B898;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(this.spaceFogParticleSystems);
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.MoveNext()));
            L_1F0B820:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F0B854;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_1F0B894;
            }
            UnityEngine.ParticleSystem.Stop(x20);
            UnityEngine.ParticleSystem.Clear(x20);
            goto L_1F0B820;
            L_1F0B854:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F0B860:
            if (this.SpaceFog == 0) {
                x0 = this.SpaceFog;
                goto L_1F0B898;
            }
            t4 = UnityEngine.GameObject.get_gameObject(this.SpaceFog);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F0B898;
            }
            UnityEngine.GameObject.SetActive(t4, 0);
            L_1F0B880:
            return;
            L_1F0B894:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0B898:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F0B8A4;
            L_1F0B8A4:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F0B8E0;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_1F0B860;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x20 = x0;
            L_1F0B8E0:
            x21 = 0;
            goto L_1F0B8EC;
            L_1F0B8EC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_1F0B90C;
            _Unwind_Resume(x20);
            L_1F0B90C:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F0D664 Offset: 0x1F0D664
        public void PlayParticleSystems(bool prewarm)
        {
            if ((*(0x3B0AAF4) & 1) != 0) {
                x1 = prewarm;
                x19 = prewarm;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F0D6E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ParticleSystem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AAF4) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F0D6E4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.SpaceFog;
                goto L_1F0D700;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.SpaceFog;
            L_1F0D700:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F0D880;
            if (this.SpaceFog == 0) {
                x0 = this.SpaceFog;
                goto L_1F0D8A0;
            }
            t2 = UnityEngine.GameObject.get_gameObject(this.SpaceFog);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F0D8A0;
            }
            t3 = UnityEngine.GameObject.get_transform(t2);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = t3;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F0D750;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = t3;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F0D750:
            if (*(0x3B07B16) != 0) goto L_1F0D770;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F0D770:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F0D784;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F0D784:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F0D8A0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_1F0D8A0;
            }
            t4 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t4 == 0) {
                x0 = t4;
                goto L_1F0D8A0;
            }
            t5 = UnityEngine.Transform.get_position(t4);
            if (x21 == 0) {
                x0 = t5;
                goto L_1F0D8A0;
            }
            UnityEngine.Transform.set_position(x21, 0);
            if (this.SpaceFog == 0) {
                x0 = this.SpaceFog;
                goto L_1F0D8A0;
            }
            t6 = UnityEngine.GameObject.get_gameObject(this.SpaceFog);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F0D8A0;
            }
            UnityEngine.GameObject.SetActive(t6, 1);
            if (this.spaceFogParticleSystems == 0) {
                x0 = this.spaceFogParticleSystems;
                goto L_1F0D8A0;
            }
            t7 = System.Collections.Generic.List<object>.GetEnumerator(this.spaceFogParticleSystems);
            local_20 = local_8;
            local_30 = local_18;
            f8 = ?;
            x0 = t7;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ParticleSystem>.MoveNext()));
            L_1F0D81C:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1F0D874;
            }
            if ((prewarm & 1) == 0) {
                x0 = t8;
                goto L_1F0D860;
            }
            if (this == 0) {
                x0 = t8;
                goto L_1F0D898;
            }
            UnityEngine.ParticleSystem.Clear(this);
            UnityEngine.ParticleSystem.Simulate(this, 1, 0, 0);
            goto L_1F0D864;
            L_1F0D860:
            if (this == 0) goto L_1F0D89C;
            L_1F0D864:
            UnityEngine.ParticleSystem.Play(this);
            goto L_1F0D81C;
            L_1F0D874:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F0D880:
            return;
            L_1F0D898:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0D89C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F0D8A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F0D8B8;
            L_1F0D8B8:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F0D8EC;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) == 0) goto L_1F0D880;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x19 = x0;
            L_1F0D8EC:
            x20 = 0;
            goto L_1F0D8F8;
            L_1F0D8F8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F0D910;
            _Unwind_Resume(x19);
            L_1F0D910:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F0D91C Offset: 0x1F0D91C
        public void .ctor()
        {
            if ((*(0x3B0AAF5) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<ParticleSystem>));
                goto L_1F0D95C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ParticleSystem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ParticleSystem>));
            *(0x3B0AAF5) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ParticleSystem>));
            L_1F0D95C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F0D9A4;
            System.Collections.Generic.List<object>.ctor(x0, 3);
            this.spaceFogParticleSystems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F0D9A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
