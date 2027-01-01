// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UniverseBlueprint
// TypeDefIndex: 390
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UniverseBlueprint
{
    public class UniverseBlueprintDrawer : MonoBehaviour
    {
        // ---- Fields ----
        public float ConnectionRotationZFudge; // 0x18
        public Vector3 DefaultLabelOffset; // 0x1C
        public Color DefaultSceneColor; // 0x28
        public Color DefaultSceneConnectionColor; // 0x38
        public float GutterSize; // 0x48
        public RectTransform ItemHolder; // 0x50
        public UniverseBlueprintMapItem ItemPrefab; // 0x58
        private List<UniverseBlueprintMapItem> items; // 0x60
        public ScrollRect MapScrollView; // 0x68
        public GameObject SceneConnectionPrefab; // 0x70
        public float SceneConnectionWidthScale; // 0x78
        public float ScenePositionScaleFactor; // 0x7C
        public bool UseSecurityColors; // 0x80
        private Vector3 worldCenterMapPosition; // 0x84
        public CreateBlueprintSectorsSeederSettings CreateBlueprintSectorsSeederSettings; // 0x90

        // ---- Methods ----

        // RVA: 0x21852A8 Offset: 0x21852A8
        public Vector3 GetSectorLocalPosition(SectorBlueprint sector)
        {
            t1 = Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.GetSectorMapPosition(this, sector);
            return t1;
        }

        // RVA: 0x21852DC Offset: 0x21852DC
        private Vector3 GetSectorMapPosition(SectorBlueprint sector)
        {
            if (sector == 0) {
                x0 = this;
                x1 = sector;
                goto L_218530C;
            }
            if (this.CreateBlueprintSectorsSeederSettings == 0) goto L_218530C;
            return this;
            L_218530C:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x2185334 Offset: 0x2185334
        private Vector3 GetSectorMapPosition(Vector3 position)
        {
            if (this.CreateBlueprintSectorsSeederSettings == 0) {
                x0 = this;
                x1 = position;
                goto L_2185358;
            }
            return this;
            L_2185358:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x2185310 Offset: 0x2185310
        public Vector3 GetLocalPosition(Vector3 universePosition)
        {
            return this;
        }

        // RVA: 0x218535C Offset: 0x218535C
        public void CenterOnMapPosition(Vector3 position)
        {
            if (this.ItemHolder == 0) {
                x0 = this.ItemHolder;
                x1 = position;
                goto L_21853B8;
            }
            t1 = UnityEngine.Component.get_transform(this.ItemHolder);
            if (t1 == 0) {
                x0 = t1;
                goto L_21853B8;
            }
            UnityEngine.Transform.set_localPosition(t1, 0); // tail call
            return;
            L_21853B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218529C Offset: 0x218529C
        public void Refresh(WorldBlueprint worldBlueprint)
        {
            Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.PopulateSceneItems(this, worldBlueprint); // tail call
            return;
        }

        // RVA: 0x21854D0 Offset: 0x21854D0
        private void UpdateWorldCenter(WorldBlueprint worldBlueprint)
        {
            if ((*(0x3B0C180) & 1) != 0) {
                x0 = this;
                x1 = worldBlueprint;
                x19 = this;
                x20 = worldBlueprint;
                goto L_2185548;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<SectorBlueprint, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorBlueprint, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.<UpdateWorldCenter>b__21_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.<UpdateWorldCenter>b__21_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.<UpdateWorldCenter>b__21_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.<UpdateWorldCenter>b__21_3()));
            *(0x3B0C180) = 1;
            L_2185548:
            if (worldBlueprint == 0) goto L_21856AC;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SectorBlueprint, float>));
            if (x0 == 0) goto L_21856AC;
            System.Func<object, float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.<UpdateWorldCenter>b__21_0()));
            t1 = System.Linq.Enumerable.Select<object, float>(MEM64(worldBlueprint + 0x10), x0);
            t2 = System.Linq.Enumerable.Min(t1);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SectorBlueprint, float>));
            if (x0 == 0) goto L_21856AC;
            System.Func<object, float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.<UpdateWorldCenter>b__21_1()));
            t3 = System.Linq.Enumerable.Select<object, float>(MEM64(worldBlueprint + 0x10), x0);
            t4 = System.Linq.Enumerable.Max(t3);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SectorBlueprint, float>));
            if (x0 == 0) goto L_21856AC;
            System.Func<object, float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.<UpdateWorldCenter>b__21_2()));
            t5 = System.Linq.Enumerable.Select<object, float>(MEM64(worldBlueprint + 0x10), x0);
            t6 = System.Linq.Enumerable.Min(t5);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<SectorBlueprint, float>));
            if (x0 == 0) goto L_21856AC;
            System.Func<object, float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.<UpdateWorldCenter>b__21_3()));
            t7 = System.Linq.Enumerable.Select<object, float>(MEM64(worldBlueprint + 0x10), x0);
            t8 = System.Linq.Enumerable.Max(t7);
            MEM32(this + 0x88) = 0;
            this.worldCenterMapPosition = (t2 + ((t4 - t2) * ?));
            MEM32(this + 0x8C) = (t6 + ((t8 - t6) * ?));
            return;
            L_21856AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21856B0 Offset: 0x21856B0
        private void Clear()
        {
            if ((*(0x3B0C181) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21856E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseBlueprintMapItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C181) = 1;
            L_21856E8:
            if (this.items == 0) goto L_2185774;
            MEM32(this.items + 0x18) = 0;
            MEM32(this.items + 0x1C) = (MEM32(this.items + 0x1C) + 1);
            if (MEM32(this.items + 0x18) < 1) {
                x2 = MEM32(this.items + 0x18);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_218571C;
            }
            System.Array.Clear(MEM64(this.items + 0x10), 0, MEM32(this.items + 0x18));
            x20 = &slot(typeof(UnityEngine.Object));
            L_218571C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.ItemHolder;
                goto L_2185730;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.ItemHolder;
            L_2185730:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2185768;
            if (this.ItemHolder == 0) {
                x0 = this.ItemHolder;
                goto L_2185774;
            }
            UnityEngine.Component.get_gameObject(this.ItemHolder);
            Pixelfactor.IP.UnityObjectHelper.DestroyChildren(x0, 1); // tail call
            return;
            L_2185768:
            return;
            L_2185774:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21853BC Offset: 0x21853BC
        private void PopulateSceneItems(WorldBlueprint worldBlueprint)
        {
            if ((*(0x3B0C182) & 1) != 0) {
                x1 = worldBlueprint;
                x19 = worldBlueprint;
                x20 = this;
                goto L_2185408;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseBlueprintMapItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UniverseBlueprintMapItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C182) = 1;
            L_2185408:
            if (this.items != 0) goto L_218544C;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<UniverseBlueprintMapItem>));
            if (x0 == 0) goto L_21854CC;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64((this + 0x60)) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x60), x0);
            L_218544C:
            Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.Clear(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = this.ItemHolder;
                goto L_2185470;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = this.ItemHolder;
            L_2185470:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_21854BC;
            Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.UpdateWorldCenter(this, worldBlueprint);
            Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.CreateSectorConnections(this, worldBlueprint);
            Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.CreateSectorItems(this, worldBlueprint);
            Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.UpdateItemHolderSize(this); // tail call
            return;
            L_21854BC:
            return;
            L_21854CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2185778 Offset: 0x2185778
        private void CreateSectorConnections(WorldBlueprint worldBlueprint)
        {
            if ((*(0x3B0C183) & 1) != 0) {
                x1 = worldBlueprint;
                x19 = worldBlueprint;
                x20 = this;
                x21 = &slot(typeof(System.Collections.Generic.HashSet<ulong>));
                goto L_2185888;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorConnection>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorConnection>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorConnection>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Graphic>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<ulong>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<ulong>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<ulong>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<ulong>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Helper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorConnection>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorBlueprint>.IndexOf()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorBlueprint>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorBlueprint>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0} to {1}" /* string literal */);
            *(0x3B0C183) = 1;
            x21 = &slot(typeof(System.Collections.Generic.HashSet<ulong>));
            L_2185888:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2185DDC;
            System.Collections.Generic.HashSet<ulong>.ctor(x0);
            if (worldBlueprint == 0) goto L_2185DDC;
            if (MEM64(worldBlueprint + 0x10) == 0) goto L_2185DDC;
            local_c = *(0x2ADDC48);
            local_8 = *(0x2ADDBE8);
            x21 = x0;
            x22 = 0;
            x23 = &slot(typeof(Pixelfactor.IP.Helper));
            x28 = &slot(methodof(System.Collections.Generic.HashSet<ulong>.Contains()));
            x8 = MEM64(worldBlueprint + 0x10);
            L_21858F0:
            if (x22 >= MEM32(x8 + 0x18)) goto L_2185DAC;
            t1 = System.Collections.Generic.List<object>.get_Item(x8, x22);
            if (t1 == 0) {
                x0 = t1;
                goto L_2185DDC;
            }
            if (MEM64(t1 + 0x28) == 0) {
                x0 = MEM64(t1 + 0x28);
                x24 = t1;
                goto L_2185DDC;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(t1 + 0x28));
            local_30 = local_18;
            local_40 = local_28;
            x0 = t2;
            x24 = t1;
            L_2185948:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2185C58;
            }
            if (x25 == 0) {
                x0 = t3;
                goto L_2185C7C;
            }
            if (MEM64(worldBlueprint + 0x10) == 0) {
                x0 = MEM64(worldBlueprint + 0x10);
                goto L_2185C84;
            }
            t4 = System.Collections.Generic.List<object>.IndexOf(MEM64(worldBlueprint + 0x10), MEM64(x25 + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x26 = t4;
                goto L_2185990;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x26 = t4;
            L_2185990:
            t5 = Pixelfactor.IP.Helper.PairId(x22, x26);
            t6 = System.Collections.Generic.HashSet<ulong>.Contains(x21, t5);
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_2185948;
            }
            System.Collections.Generic.HashSet<ulong>.Add(x21, t5);
            Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.GetSectorMapPosition(this, x24);
            Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.GetSectorMapPosition(this, MEM64(x25 + 0x10));
            local_10 = this.worldCenterMapPosition;
            local_14 = MEM32(this + 0x8C);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f10 = f0;
                f11 = f2;
                f12 = this.ScenePositionScaleFactor;
                f13 = this.worldCenterMapPosition;
                f14 = MEM32(this + 0x8C);
                f15 = this.ScenePositionScaleFactor;
                f8 = f0;
                f9 = f2;
                x26 = this.SceneConnectionPrefab;
                goto L_2185A34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f10 = f0;
            f11 = f2;
            f12 = this.ScenePositionScaleFactor;
            f13 = this.worldCenterMapPosition;
            f14 = MEM32(this + 0x8C);
            f15 = this.ScenePositionScaleFactor;
            f8 = f0;
            f9 = f2;
            x26 = this.SceneConnectionPrefab;
            L_2185A34:
            t7 = UnityEngine.Object.Instantiate<object>(x26);
            if (t7 == 0) {
                x0 = t7;
                goto L_2185C8C;
            }
            t8 = UnityEngine.GameObject.get_transform(t7);
            if (this.ItemHolder == 0) {
                x0 = this.ItemHolder;
                goto L_2185C94;
            }
            t9 = UnityEngine.Component.get_transform(this.ItemHolder);
            if (t8 == 0) {
                x0 = t9;
                x1 = t9;
                goto L_2185C9C;
            }
            UnityEngine.Transform.SetParent(t8, t9);
            t10 = UnityEngine.GameObject.get_transform(t7);
            if (t10 == 0) {
                x0 = t10;
                goto L_2185CA4;
            }
            UnityEngine.Transform.set_localPosition(t10, 0);
            t11 = UnityEngine.GameObject.get_transform(t7);
            t12 = atan2f((((f11 - MEM32(this + 0x8C)) * f12) - ((f9 - f14) * f15)), (((f10 - this.worldCenterMapPosition) * f12) - ((f8 - f13) * f15)));
            t13 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t11 == 0) {
                x0 = t13;
                goto L_2185CAC;
            }
            UnityEngine.Transform.set_localRotation(t11, 0);
            t14 = UnityEngine.GameObject.get_transform(t7);
            if (*(0x3B07B17) != 0) {
                f10 = ((f10 - this.worldCenterMapPosition) * f12);
                f11 = ((f11 - MEM32(this + 0x8C)) * f12);
                f8 = ((f8 - f13) * f15);
                f9 = ((f9 - f14) * f15);
                x0 = t14;
                x26 = t7;
                x27 = t14;
                goto L_2185B54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B07B17) = 1;
            f10 = ((f10 - this.worldCenterMapPosition) * f12);
            f11 = ((f11 - MEM32(this + 0x8C)) * f12);
            f8 = ((f8 - f13) * f15);
            f9 = ((f9 - f14) * f15);
            x26 = t7;
            x27 = t14;
            L_2185B54:
            if (x27 == 0) goto L_2185CB4;
            UnityEngine.Transform.set_localScale(x27, 0);
            t15 = Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.GetSectorGameObjectName(x0, x24);
            t16 = Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.GetSectorGameObjectName(t15, MEM64(x25 + 0x10));
            t17 = System.String.Format("{0} to {1}" /* string literal */, t15, t16);
            UnityEngine.Object.set_name(x26, t17);
            t18 = UnityEngine.GameObject.GetComponent<object>(x26);
            if (t18 == 0) {
                x0 = t18;
                goto L_2185CBC;
            }
            t19 = UnityEngine.UI.Graphic.get_rectTransform(t18);
            if (t19 == 0) {
                x0 = t19;
                goto L_2185CC4;
            }
            UnityEngine.Transform.get_localPosition(t19);
            t20 = UnityEngine.UI.Graphic.get_rectTransform(t18);
            if (t20 == 0) {
                x0 = t20;
                goto L_2185CCC;
            }
            UnityEngine.Transform.set_localPosition(t20, 0);
            Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.SetConnectionColor(this, x24, x25, t18);
            Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.SetConnectionScale(this, t18, x2, x3);
            goto L_2185948;
            L_2185C58:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(worldBlueprint + 0x10) != 0) {
                x22 = (x22 + 1);
                x8 = MEM64(worldBlueprint + 0x10);
                goto L_21858F0;
            }
            goto L_2185DDC;
            L_2185C7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2185DDC;
            L_2185C84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2185DDC;
            L_2185C8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2185DDC;
            L_2185C94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2185DDC;
            L_2185C9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2185DDC;
            L_2185CA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2185DDC;
            L_2185CAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2185DDC;
            L_2185CB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2185DDC;
            L_2185CBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2185DDC;
            L_2185CC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2185DDC;
            L_2185CCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2185DDC;
            L_2185DAC:
            return;
            L_2185DDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x25 = 0;
            goto L_2185DEC;
            L_2185DEC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x25 != 0) goto L_2185E0C;
            _Unwind_Resume(x24);
            L_2185E0C:
            il2cpp_helper_0xAF5570(x25);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21863CC Offset: 0x21863CC
        private string GetSectorGameObjectName(SectorBlueprint sector)
        {
            if ((*(0x3B0C184) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                goto L_2186404;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Sector_" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unnamed" /* string literal */);
            *(0x3B0C184) = 1;
            L_2186404:
            if (sector == 0) goto L_2186448;
            t1 = System.String.IsNullOrWhiteSpace(MEM64(sector + 0x40));
            return System.String.Concat("Sector_" /* string literal */, MEM64(((t1 & 1) != 0 ? &slot("Unnamed" /* string literal */) : (sector + 0x40)))); // tail call
            L_2186448:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21864AC Offset: 0x21864AC
        private void SetConnectionScale(Vector3 p1, Vector3 p2, Graphic graphic)
        {
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f3;
                f12 = f1;
                f13 = f0;
                f8 = f5;
                f9 = f4;
                x1 = p1;
                x19 = p1;
                x2 = p2;
                x20 = this;
                x3 = graphic;
                goto L_2186504;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f3;
            f12 = f1;
            f13 = f0;
            f8 = f5;
            f9 = f4;
            L_2186504:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                x21 = &slot(typeof(System.Math));
                goto L_218651C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x21 = &slot(typeof(System.Math));
            L_218651C:
            if (p1 == 0) goto L_218670C;
            t1 = UnityEngine.UI.Graphic.get_rectTransform(p1);
            if (*(0x3B06C10) != 0) {
                f8 = (((f10 - f8) * (f10 - f8)) + (((f13 - f11) * (f13 - f11)) + ((f12 - f9) * (f12 - f9))));
                f9 = this.SceneConnectionWidthScale;
                x20 = t1;
                x22 = 0x3b06000;
                goto L_2186574;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = (((f10 - f8) * (f10 - f8)) + (((f13 - f11) * (f13 - f11)) + ((f12 - f9) * (f12 - f9))));
            f9 = this.SceneConnectionWidthScale;
            x20 = t1;
            x22 = 0x3b06000;
            L_2186574:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f10 = sqrt(f8);
                x0 = MEM64(x21);
                goto L_2186588;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f10 = sqrt(f8);
            L_2186588:
            modf((sp + 0x38));
            if (f10 >= 0) {
                f10 = ?;
                f11 = ?;
                f12 = ?;
                f13 = ?;
                f8 = ((int)(f10));
                goto L_21865C8;
            }
            if (f0 != ?) {
                f10 = ?;
                f11 = ?;
                f12 = ?;
                f13 = ?;
                f8 = ((int)(f10));
                goto L_21865E8;
            }
            f0 = local_38;
            f1 = (local_38 + ?);
            f10 = ?;
            f11 = ?;
            f12 = ?;
            f13 = ?;
            x8 = ((int)(local_38));
            goto L_21865DC;
            L_21865C8:
            if (f0 != f11) goto L_21865F4;
            f0 = local_38;
            f1 = (local_38 + f10);
            x8 = ((int)(local_38));
            L_21865DC:
            f0 = ((x8 & 1) == 0 ? f0 : f1);
            goto L_21865FC;
            L_21865E8:
            f0 = ((int)((f8 + f13)));
            goto L_21865FC;
            L_21865F4:
            f0 = ((int)((f8 + f11)));
            L_21865FC:
            Pixelfactor.IP.UI.Extensions.RectTransformExtensions.SetWidth(x20, 0);
            t2 = UnityEngine.UI.Graphic.get_rectTransform(p1);
            if (MEM8(x22 + 0xC10) != 0) {
                x19 = t2;
                goto L_2186654;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            MEM8(x22 + 0xC10) = 1;
            x19 = t2;
            L_2186654:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2186664;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2186664:
            modf((sp + 0x38));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_2186694;
            }
            if (f0 != f13) {
                f8 = ((int)(f9));
                goto L_21866B4;
            }
            f0 = local_38;
            f1 = (local_38 + f12);
            x8 = ((int)(local_38));
            goto L_21866A8;
            L_2186694:
            if (f0 != f11) goto L_21866C0;
            f0 = local_38;
            f1 = (local_38 + f10);
            x8 = ((int)(local_38));
            L_21866A8:
            f0 = ((x8 & 1) == 0 ? f0 : f1);
            goto L_21866C8;
            L_21866B4:
            f0 = ((int)((f8 + f13)));
            goto L_21866C8;
            L_21866C0:
            f0 = ((int)((f8 + f11)));
            L_21866C8:
            Pixelfactor.IP.UI.Extensions.RectTransformExtensions.SetHeight(x19, 0); // tail call
            return;
            L_218670C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218644C Offset: 0x218644C
        private void SetConnectionColor(SectorBlueprint scene, SectorConnection neighbor, Graphic graphic)
        {
            if (scene == 0) {
                x0 = this;
                x1 = scene;
                x2 = neighbor;
                x3 = graphic;
                goto L_21864A8;
            }
            if (neighbor == 0) goto L_21864A8;
            if (MEM64(neighbor + 0x10) == 0) goto L_21864A8;
            if (this.UseSecurityColors == 0) {
                x19 = graphic;
                goto L_218649C;
            }
            t1 = Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.GetConnectionColor(this, scene);
            if (graphic == 0) {
                x0 = t1;
                goto L_21864A8;
            }
            L_2186484:
            goto MEM64(MEM64(graphic) + 0x2A8); // indirect jump / switch
            L_218649C:
            if (graphic != 0) goto L_2186484;
            L_21864A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2185E18 Offset: 0x2185E18
        private void CreateSectorItems(WorldBlueprint worldBlueprint)
        {
            if ((*(0x3B0C185) & 1) != 0) {
                x1 = worldBlueprint;
                x19 = this;
                x20 = worldBlueprint;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2185EB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorBlueprint>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorBlueprint>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorBlueprint>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseBlueprintMapItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorBlueprint>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot create scene items. ItemPrefab not assigned" /* string literal */);
            *(0x3B0C185) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2185EB8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.ItemPrefab;
                goto L_2185ED4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.ItemPrefab;
            L_2185ED4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_218614C;
            if (worldBlueprint == 0) {
                x0 = t1;
                goto L_21860D4;
            }
            if (MEM64(worldBlueprint + 0x10) == 0) {
                x0 = MEM64(worldBlueprint + 0x10);
                goto L_21860D4;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(worldBlueprint + 0x10));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x20 = &slot(typeof(UnityEngine.Vector3));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorBlueprint>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorBlueprint>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.List<UniverseBlueprintMapItem>.Add()));
            x27 = 1;
            x28 = 0x3b07000;
            L_2185F40:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21860A4;
            }
            t4 = Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.CreateItem(this, 0x3b0c000);
            t5 = Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.GetSectorGameObjectName(t4, 0x3b0c000);
            if (t4 == 0) {
                x0 = t5;
                x1 = t5;
                goto L_21860B4;
            }
            UnityEngine.Object.set_name(t4, t5);
            t6 = UnityEngine.Component.get_transform(t4);
            if (this.ItemHolder == 0) {
                x0 = this.ItemHolder;
                goto L_21860B8;
            }
            t7 = UnityEngine.Component.get_transform(this.ItemHolder);
            if (t6 == 0) {
                x0 = t7;
                x1 = t7;
                goto L_21860BC;
            }
            UnityEngine.Transform.SetParent(t6, t7, 1);
            t8 = UnityEngine.Component.get_transform(t4);
            if (MEM8(x28 + 0xB17) != 0) {
                x0 = t8;
                x21 = t4;
                x22 = 0x3b0c000;
                x23 = t8;
                goto L_2185FDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x28 + 0xB17) = x27;
            x21 = t4;
            x22 = 0x3b0c000;
            x23 = t8;
            L_2185FDC:
            if (x23 == 0) goto L_21860C0;
            UnityEngine.Transform.set_localScale(x23, 0);
            Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintMapItem.Refresh(x21);
            if (this.UseSecurityColors == 0) goto L_218601C;
            if (x22 == 0) goto L_21860D0;
            Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.GetConnectionColor(x0, x1);
            goto L_2186024;
            L_218601C:
            L_2186024:
            if (MEM64(x21 + 0x30) == 0) {
                x0 = MEM64(x21 + 0x30);
                goto L_21860C4;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(MEM64(x21 + 0x30)) + 0x2A8))(MEM64(x21 + 0x30), MEM64(MEM64(MEM64(x21 + 0x30)) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (this.items == 0) {
                x0 = this.items;
                goto L_21860C8;
            }
            MEM32(this.items + 0x1C) = (MEM32(this.items + 0x1C) + 1);
            if (MEM64(this.items + 0x10) == 0) {
                x0 = this.items;
                goto L_21860CC;
            }
            if (MEM64(this.items + 0x18) >= MEM32(MEM64(this.items + 0x10) + 0x18)) {
                x0 = this.items;
                x9 = MEM64(x26);
                goto L_218608C;
            }
            MEM32(this.items + 0x18) = (MEM64(this.items + 0x18) + 1);
            MEM64((MEM64(this.items + 0x10) + MEM64(this.items + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(this.items + 0x10) + MEM64(this.items + 0x18)) + 0x20), x21);
            goto L_2185F40;
            L_218608C:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            goto L_2185F40;
            L_21860A4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_2186178;
            L_21860B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21860B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21860BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21860C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21860C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21860C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21860CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21860D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21860D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2186120;
            L_2186120:
            if (x1 != 1) {
                x19 = x0;
                goto L_2186198;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t10) != 0) {
                x20 = MEM64(t10);
                goto L_21861A0;
            }
            L_218614C:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Cannot create scene items. ItemPrefab not assigned" /* string literal */);
                goto L_218616C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Cannot create scene items. ItemPrefab not assigned" /* string literal */);
            L_218616C:
            UnityEngine.Debug.LogError(MEM64(x19));
            L_2186178:
            return;
            L_2186198:
            x20 = 0;
            goto L_21861AC;
            L_21861A0:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_21861AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_21861C4;
            _Unwind_Resume(x19);
            L_21861C4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21861D0 Offset: 0x21861D0
        private void UpdateItemHolderSize()
        {
            if ((*(0x3B0C186) & 1) != 0) {
                x19 = this;
                goto L_218622C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseBlueprintMapItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseBlueprintMapItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseBlueprintMapItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseBlueprintMapItem>.GetEnumerator()));
            *(0x3B0C186) = 1;
            L_218622C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.items == 0) {
                x0 = this.items;
                goto L_2186344;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.items);
            local_20 = local_8;
            local_30 = local_18;
            f8 = 0;
            f9 = 0;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseBlueprintMapItem>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseBlueprintMapItem>.MoveNext()));
            L_2186278:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21862E4;
            }
            if (0x3b0c000 == 0) {
                x0 = t2;
                goto L_218633C;
            }
            t3 = UnityEngine.Component.get_transform(0x3b0c000);
            if (t3 == 0) {
                x0 = t3;
                goto L_2186340;
            }
            UnityEngine.Transform.get_localPosition(t3);
            t4 = UnityEngine.Component.get_transform(0x3b0c000);
            if (t4 == 0) {
                f9 = (f9 > (abs(f0) + abs(f0)) ? f9 : (abs(f0) + abs(f0)));
                x0 = t4;
                goto L_2186338;
            }
            t5 = UnityEngine.Transform.get_localPosition(t4);
            f8 = (f8 > (abs(f1) + abs(f1)) ? f8 : (abs(f1) + abs(f1)));
            f9 = (f9 > (abs(f0) + abs(f0)) ? f9 : (abs(f0) + abs(f0)));
            x0 = t5;
            goto L_2186278;
            L_21862E4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_21862F0:
            Pixelfactor.IP.UI.Extensions.RectTransformExtensions.SetWidth(this.ItemHolder, 0);
            Pixelfactor.IP.UI.Extensions.RectTransformExtensions.SetHeight(this.ItemHolder, 0);
            return;
            L_2186338:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_218633C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2186340:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2186344:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2186364;
            L_2186364:
            if (x1 != 1) goto L_2186394;
            t6 = __cxa_begin_catch(x0);
            local_58 = MEM64(t6);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_21862F0;
            il2cpp_helper_0xAF5570(MEM64(t6));
            L_2186394:
            local_58 = 0;
            x19 = x0;
            goto L_21863A4;
            L_21863A4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) goto L_21863C0;
            _Unwind_Resume(x19);
            L_21863C0:
            il2cpp_helper_0xAF5570(0);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2186710 Offset: 0x2186710
        private Color GetConnectionColor(float securityLevel)
        {
            if ((*(0x3B0C187) & 1) != 0) {
                f8 = f0;
                x1 = securityLevel;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2186748;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C187) = 1;
            f8 = f0;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2186748:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2186758;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2186758:
            if (*(0x3B067FB) != 0) goto L_2186778;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2186778:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_218678C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_218678C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21867B0;
            }
            return Pixelfactor.IP.Engine.EngineASX.GetSecurityColor(MEM64(MEM64(x0 + 0xB8) + 0x10), 0); // tail call
            L_21867B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21867B4 Offset: 0x21867B4
        private UniverseBlueprintMapItem CreateItem(SectorBlueprint s)
        {
            if ((*(0x3B0C188) & 1) != 0) {
                x1 = s;
                x19 = s;
                x20 = this;
                goto L_2186800;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<UniverseBlueprintMapItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C188) = 1;
            L_2186800:
            if (this.ItemPrefab == 0) {
                x0 = this.ItemPrefab;
                goto L_2186898;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ItemPrefab);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_2186838;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_2186838:
            t2 = UnityEngine.Object.Instantiate<object>(x21);
            if (t2 == 0) {
                x0 = t2;
                goto L_2186898;
            }
            t3 = UnityEngine.GameObject.GetComponent<object>(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_2186898;
            }
            MEM64(t3 + 0x38) = this;
            IL2CPP_WRITE_BARRIER((t3 + 0x38), this);
            MEM64(t3 + 0x28) = s;
            IL2CPP_WRITE_BARRIER((t3 + 0x28), s);
            Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintMapItem.Refresh(t3);
            return t3;
            L_2186898:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2186970 Offset: 0x2186970
        public void .ctor()
        {
            if ((*(0x3B0C189) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<UniverseBlueprintMapItem>));
                goto L_21869B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseBlueprintMapItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UniverseBlueprintMapItem>));
            *(0x3B0C189) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<UniverseBlueprintMapItem>));
            L_21869B0:
            MEM64(this + 0x2C) = ?;
            this.DefaultLabelOffset = *(0x2B453C0);
            MEM64(this + 0x3C) = *(0x2B453D0);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2186A68;
            System.Collections.Generic.List<object>.ctor(x0);
            this.items = x0;
            IL2CPP_WRITE_BARRIER((this + 0x60), x0);
            MEM8((this + 0x60) + 0x20) = 1;
            MEM64((this + 0x60) + 0x18) = *(0x2B45398);
            if (*(0x3B0666F) != 0) goto L_2186A34;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_2186A34:
            this.worldCenterMapPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x8C) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2186A68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2186A6C Offset: 0x2186A6C
        private float <UpdateWorldCenter>b__21_0(SectorBlueprint e)
        {
            return Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.GetSectorMapPosition(this, e); // tail call
        }

        // RVA: 0x2186A70 Offset: 0x2186A70
        private float <UpdateWorldCenter>b__21_1(SectorBlueprint e)
        {
            return Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.GetSectorMapPosition(this, e); // tail call
        }

        // RVA: 0x2186A74 Offset: 0x2186A74
        private float <UpdateWorldCenter>b__21_2(SectorBlueprint e)
        {
            t1 = Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.GetSectorMapPosition(this, e);
            return t1;
        }

        // RVA: 0x2186A88 Offset: 0x2186A88
        private float <UpdateWorldCenter>b__21_3(SectorBlueprint e)
        {
            t1 = Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintDrawer.GetSectorMapPosition(this, e);
            return t1;
        }
    }
}
