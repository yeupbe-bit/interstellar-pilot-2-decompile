// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1200
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class UnitCompass : MonoBehaviour
    {
        // ---- Fields ----
        public Sprite DefaultArrowSprite; // 0x18
        public Canvas Canvas; // 0x20
        public UnitCompassItem CompassItemPrefab; // 0x28
        public bool AlwaysShowHostiles; // 0x30
        public List<UnitCompassPoint> CompassPoints; // 0x38
        private PriorityQueue<Unit, float> compassPointQueue; // 0x40
        public Vector3 CompassPointScale; // 0x48
        public float CompassPointScalingMultiplier; // 0x54
        public Vector3 CurrentTargetScaleMultiplier; // 0x58
        public float ManualOffsetFromUnit; // 0x64
        public float DefaultUnitRadius; // 0x68
        private EngineASX engine; // 0x70
        public int MaxPoints; // 0x78
        public float RefreshFrequency; // 0x7C
        public Vector3 OffsetFromUnit; // 0x80
        public Unit TargetUnit; // 0x90
        public float UnitShieldRingRadiusMultiplier; // 0x98
        private List<UnitCompassItem> activeCompassItems; // 0xA0

        // ---- Methods ----

        // RVA: 0x1F4C5F4 Offset: 0x1F4C5F4
        public bool get_CompassPointsBelowMax()
        {
            if ((*(0x3B0AD6B) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F4C620;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitCompassPoint>.get_Count()));
            *(0x3B0AD6B) = 1;
            L_1F4C620:
            if (this.CompassPoints == 0) goto L_1F4C644;
            return (MEM32(this.CompassPoints + 0x18) < this.MaxPoints ? 1 : 0);
            L_1F4C644:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4C648 Offset: 0x1F4C648
        private void Start()
        {
            if ((*(0x3B0AD6C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F4C67C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AD6C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F4C67C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F4C68C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F4C68C:
            if (*(0x3B067FB) != 0) goto L_1F4C6AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F4C6AC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F4C6C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F4C6C0:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x70), MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
        }

        // RVA: 0x1F4C6DC Offset: 0x1F4C6DC
        private bool AddPointForWaypoint(ref Vector3 scale, PlayerWaypointPath path, bool isMissionPath, out SectorObject sceneObject)
        {
            if ((*(0x3B0AD6D) & 1) != 0) {
                x19 = this;
                x2 = path;
                x20 = path;
                x21 = isMissionPath;
                x22 = scale;
                x23 = sceneObject;
                x26 = (sp + 0x50);
                x3 = isMissionPath;
                x4 = sceneObject;
                goto L_1F4C758;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitCompassPoint>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit));
            *(0x3B0AD6D) = 1;
            x26 = (sp + 0x50);
            L_1F4C758:
            local_90 = 0;
            local_70 = f0;
            local_78 = f0;
            local_50 = f0;
            local_58 = f0;
            MEM64(sceneObject) = 0;
            IL2CPP_WRITE_BARRIER(sceneObject, 0);
            local_c0 = 0;
            MEM64(x26 + 0x50) = f0;
            MEM64(x26 + 0x58) = f0;
            if (path == 0) goto L_1F4CACC;
            t1 = Pixelfactor.IP.Engine.PlayerWaypointPath.GetFirstWaypoint(path, (sp + 0xa0));
            if ((t1 & 1) == 0) goto L_1F4C9B8;
            MEM64(sceneObject) = local_b8;
            IL2CPP_WRITE_BARRIER(sceneObject, local_b8);
            if (this.TargetUnit == 0) goto L_1F4CACC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x24 = MEM64(this.TargetUnit + 0x20);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_1F4C7D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x24 = MEM64(this.TargetUnit + 0x20);
            x25 = &slot(typeof(UnityEngine.Object));
            L_1F4C7D4:
            t2 = UnityEngine.Object.op_Equality(sceneObject, x24);
            if ((t2 & 1) == 0) goto L_1F4CA80;
            if (local_b8 == 0) goto L_1F4C824;
            if (MEM8(MEM64(local_b8) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C)) goto L_1F4C824;
            if (MEM64((MEM64(MEM64(local_b8) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.Unit)) {
                x0 = t2;
                x8 = local_b8;
                goto L_1F4CAA8;
            }
            L_1F4C824:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F4CACC;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(this.engine, 0);
            x0 = t3;
            L_1F4C838:
            t4 = Pixelfactor.IP.Engine.WorldNavpoint.GetTargetWorldPosition((sp + 0xa0));
            local_50 = f0;
            local_54 = 0;
            local_58 = f2;
            local_60 = f0;
            local_60 = f1;
            local_68 = f2;
            local_68 = f3;
            local_6c = MEM64(scale);
            local_78 = f0;
            local_74 = MEM32(scale + 0x8);
            MEM64(x26 + 0x38) = f0;
            local_80 = (isMissionPath & 1);
            local_81 = ((-isMissionPath) & 1);
            local_78 = path;
            IL2CPP_WRITE_BARRIER(((sp + 0x50) + 0x28), path);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F4C8C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F4C8C4:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1F4C8E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1F4C8E4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F4C8F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F4C8F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F4CACC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_1F4CACC;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                goto L_1F4C920;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            L_1F4C920:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F4C9C0;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F4C948;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F4C948:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1F4C964;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1F4C964:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F4C978;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F4C978:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F4CACC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_1F4CACC;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                goto L_1F4C9A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            L_1F4C9A0:
            t6 = UnityEngine.Object.op_Equality(x20, x21);
            x0 = t6;
            x8 = (t6 & 1);
            goto L_1F4C9C4;
            L_1F4C9B8:
            x0 = 0;
            goto L_1F4CA84;
            L_1F4C9C0:
            x8 = 0;
            L_1F4C9C4:
            local_91 = x8;
            memcpy((sp + 8), (sp + 0x50), 0x48);
            if (this.CompassPoints == 0) goto L_1F4CACC;
            memcpy((sp + 0xd0), (sp + 8), 0x48);
            MEM32(this.CompassPoints + 0x1C) = (MEM32(this.CompassPoints + 0x1C) + 1);
            if (MEM64(this.CompassPoints + 0x10) == 0) goto L_1F4CACC;
            if (MEM64(this.CompassPoints + 0x18) >= MEM32(MEM64(this.CompassPoints + 0x10) + 0x18)) {
                x19 = this.CompassPoints;
                x20 = methodof(System.Collections.Generic.List<UnitCompassPoint>.Add());
                goto L_1F4CA54;
            }
            MEM32(this.CompassPoints + 0x18) = (MEM64(this.CompassPoints + 0x18) + 1);
            memcpy(((MEM64(this.CompassPoints + 0x10) + (MEM64(this.CompassPoints + 0x18) * 0x48)) + 0x20), (sp + 0xd0), 0x48);
            IL2CPP_WRITE_BARRIER(((MEM64(this.CompassPoints + 0x10) + (MEM64(this.CompassPoints + 0x18) * 0x48)) + 0x48), 0);
            goto L_1F4CA80;
            L_1F4CA54:
            memcpy((sp + 0x118), (sp + 0xd0), 0x48);
            System.Collections.Generic.List<UnitCompassPoint>.AddWithResize(x19, (sp + 0x118));
            L_1F4CA80:
            x0 = 1;
            L_1F4CA84:
            return x0;
            L_1F4CAA8:
            if (MEM64(x19 + 0x90) == 0) goto L_1F4CACC;
            if (MEM64(x19 + 0x70) == 0) {
                x0 = MEM64(x19 + 0x70);
                goto L_1F4CACC;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(MEM64(x19 + 0x70), MEM64(x8 + 0xA8), MEM64(MEM64(x19 + 0x90) + 0xA8));
            x0 = t7;
            goto L_1F4C838;
            L_1F4CACC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4CAD0 Offset: 0x1F4CAD0
        private void Update()
        {
            if ((*(0x3B0AD6E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F4CB60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitCompassPoint>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypointPath>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Clear()));
            *(0x3B0AD6E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F4CB60:
            local_28 = 0;
            local_18 = 0;
            local_20 = 0;
            local_8 = 0;
            local_10 = 0;
            local_30 = 0;
            local_38 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F4CB80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F4CB80:
            if (*(0x3B07B16) != 0) goto L_1F4CBA0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F4CBA0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F4CBB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F4CBB4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F4CE6C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F4CBDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F4CBDC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F4CE58;
            if (this.CompassPoints == 0) {
                x0 = t1;
                goto L_1F4CE6C;
            }
            MEM32(this.CompassPoints + 0x18) = 0;
            MEM32(this.CompassPoints + 0x1C) = (MEM32(this.CompassPoints + 0x1C) + 1);
            if (MEM32(this.CompassPoints + 0x18) < 1) {
                x2 = MEM32(this.CompassPoints + 0x18);
                goto L_1F4CC1C;
            }
            System.Array.Clear(MEM64(this.CompassPoints + 0x10), 0, MEM32(this.CompassPoints + 0x18));
            L_1F4CC1C:
            if (this.compassPointQueue == 0) {
                x0 = this.compassPointQueue;
                goto L_1F4CE6C;
            }
            Pixelfactor.IP.PriorityQueue<object, float>.Clear(this.compassPointQueue);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.TargetUnit;
                goto L_1F4CC48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.TargetUnit;
            L_1F4CC48:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F4CE58;
            if (this.TargetUnit == 0) {
                x0 = t2;
                goto L_1F4CE6C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.TargetUnit + 0x20);
                goto L_1F4CC78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.TargetUnit + 0x20);
            L_1F4CC78:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F4CE58;
            if (this.engine == 0) {
                x0 = t3;
                goto L_1F4CE6C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.engine + 0x480);
                goto L_1F4CCA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.engine + 0x480);
            L_1F4CCA8:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F4CE50;
            if (this.Canvas == 0) {
                x0 = this.Canvas;
                goto L_1F4CE6C;
            }
            t5 = UnityEngine.Component.get_transform(this.Canvas);
            if (this.TargetUnit == 0) {
                x0 = t5;
                goto L_1F4CE6C;
            }
            t6 = UnityEngine.Component.get_transform(this.TargetUnit);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F4CE6C;
            }
            t7 = UnityEngine.Transform.TransformPoint(t6, 0);
            if (t5 == 0) {
                x0 = t7;
                goto L_1F4CE6C;
            }
            UnityEngine.Transform.set_position(t5, 0);
            if (*(0x3B07B17) != 0) goto L_1F4CD28;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B07B17) = 1;
            L_1F4CD28:
            if (this.TargetUnit == 0) goto L_1F4CE6C;
            if (MEM64(this.TargetUnit + 0xE0) == 0) {
                x0 = MEM64(this.TargetUnit + 0xE0);
                goto L_1F4CE6C;
            }
            t8 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(this.TargetUnit + 0xE0));
            local_20 = ((MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0xC) + (MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0xC) * ((t8 / this.DefaultUnitRadius) * this.CompassPointScalingMultiplier))) * this.CurrentTargetScaleMultiplier);
            local_28 = ((MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x14) + (MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x14) * ((t8 / this.DefaultUnitRadius) * this.CompassPointScalingMultiplier))) * MEM32(this + 0x60));
            if (this.engine == 0) goto L_1F4CE6C;
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                goto L_1F4CE6C;
            }
            t9 = Pixelfactor.IP.Engine.GamePlayer.get_WaypointController(MEM64(this.engine + 0x4B0));
            if (t9 == 0) {
                x0 = t9;
                goto L_1F4CE6C;
            }
            t10 = Pixelfactor.IP.Engine.UnitCompass.AddPointForWaypoint(this, (sp + 0x20), MEM64(t9 + 0x18), 0, (sp + 0x38));
            if (this.engine == 0) {
                x0 = t10;
                goto L_1F4CE6C;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                goto L_1F4CE6C;
            }
            t11 = Pixelfactor.IP.Engine.GamePlayer.get_WaypointController(MEM64(this.engine + 0x4B0));
            if (t11 == 0) {
                x0 = t11;
                goto L_1F4CE6C;
            }
            if (MEM64(t11 + 0x30) == 0) {
                x0 = MEM64(t11 + 0x30);
                goto L_1F4CE6C;
            }
            t12 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(t11 + 0x30));
            x0 = t12;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.MoveNext()));
            L_1F4CE0C:
            t13 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_1F4CE38;
            }
            t14 = Pixelfactor.IP.Engine.UnitCompass.AddPointForWaypoint(this, (sp + 0x20), 0, 1, (sp + 0x30));
            x0 = t14;
            goto L_1F4CE0C;
            L_1F4CE38:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F4CE44:
            Pixelfactor.IP.Engine.UnitCompass.AddScannedTargets(this, 0, 0, x3, x4);
            L_1F4CE50:
            Pixelfactor.IP.Engine.UnitCompass.RefreshImages(this);
            L_1F4CE58:
            return;
            L_1F4CE6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4CE74:
            if (x1 != 1) {
                x21 = x0;
                goto L_1F4CEB0;
            }
            t15 = __cxa_begin_catch(x0);
            t16 = __cxa_end_catch(t15);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t15) == 0) goto L_1F4CE44;
            il2cpp_helper_0xAF5570(MEM64(t15));
            x21 = x0;
            L_1F4CEB0:
            x20 = 0;
            goto L_1F4CEBC;
            L_1F4CEBC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F4CEDC;
            _Unwind_Resume(x21);
            L_1F4CEDC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F4CEE8 Offset: 0x1F4CEE8
        private void AddScannedTargets(SectorObject missionPathSceneObject, SectorObject customPathSceneObject, Vector3 defaultScale, Vector3 currentTargetScale)
        {
            if ((*(0x3B0AD6F) & 1) != 0) {
                x0 = this;
                x1 = missionPathSceneObject;
                x19 = this;
                x2 = customPathSceneObject;
                x20 = 0x3b0a000;
                x21 = customPathSceneObject;
                x22 = missionPathSceneObject;
                x3 = defaultScale;
                x4 = currentTargetScale;
                goto L_1F4CFB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Missile>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Missile>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Missile>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudScannerUnit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Missile>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Missile>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Enqueue()));
            *(0x3B0AD6F) = 1;
            x20 = 0x3b0a000;
            L_1F4CFB4:
            local_3c = 0;
            local_28 = 0;
            local_30 = 0;
            local_40 = f0;
            local_48 = f0;
            local_20 = 0;
            if (this.engine == 0) goto L_1F4D274;
            if (MEM64(this.engine + 0x480) == 0) goto L_1F4D274;
            if (MEM64(MEM64(this.engine + 0x480) + 0x128) == 0) goto L_1F4D274;
            if (MEM64(MEM64(MEM64(this.engine + 0x480) + 0x128) + 0x18) == 0) {
                x0 = MEM64(MEM64(MEM64(this.engine + 0x480) + 0x128) + 0x18);
                goto L_1F4D274;
            }
            t1 = System.Collections.Generic.List<HudScannerUnit>.GetEnumerator(MEM64(MEM64(MEM64(this.engine + 0x480) + 0x128) + 0x18));
            local_40 = local_0;
            local_48 = local_8;
            x0 = t1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Enqueue()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Missile>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose()));
            L_1F4D034:
            t2 = System.Collections.Generic.List.Enumerator<HudScannerUnit>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F4D0EC;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1F4D05C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1F4D05C:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F4D034;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1F4D080;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1F4D080:
            t4 = UnityEngine.Object.op_Inequality(x23, missionPathSceneObject);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F4D034;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1F4D0A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1F4D0A4:
            t5 = UnityEngine.Object.op_Inequality(x23, customPathSceneObject);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F4D034;
            }
            t6 = Pixelfactor.IP.Engine.UnitCompass.ShouldShowCompassPointForUnit(this, x23, (sp + 0x3c), x3);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F4D034;
            }
            if (this.compassPointQueue == 0) {
                x0 = this.compassPointQueue;
                goto L_1F4D280;
            }
            Pixelfactor.IP.PriorityQueue<object, float>.Enqueue(this.compassPointQueue, x23, MEM64(x25));
            goto L_1F4D034;
            L_1F4D0EC:
            System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose((sp + 0x40));
            L_1F4D0F8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F4D108;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F4D108:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1F4D128;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1F4D128:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F4D13C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F4D13C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F4D274;
            if (MEM8(x22 + 0x7FB) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x6F8);
                goto L_1F4D168;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x20);
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x6F8);
            L_1F4D168:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F4D178;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1F4D178:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F4D274;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x21 == 0) {
                x0 = t7;
                goto L_1F4D274;
            }
            t8 = Pixelfactor.IP.Engine.MissileLockController.GetMissileLocks(x21, t7);
            if (t8 == 0) goto L_1F4D248;
            if (MEM32(t8 + 0x18) < 1) goto L_1F4D248;
            t9 = System.Collections.Generic.List<object>.GetEnumerator(t8);
            local_20 = local_0;
            local_30 = local_10;
            x0 = t9;
            x20 = 0x447a0000;
            L_1F4D1D8:
            t10 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1F4D234;
            }
            if (x21 == 0) {
                x0 = t10;
                goto L_1F4D268;
            }
            if (MEM64(x21 + 0x40) == 0) {
                x0 = t10;
                goto L_1F4D26C;
            }
            if (MEM64(MEM64(x21 + 0x40) + 0x70) == 0) {
                x0 = MEM64(MEM64(x21 + 0x40) + 0x70);
                goto L_1F4D270;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(x21 + 0x40) + 0x70)) + 0x1C8))(MEM64(MEM64(x21 + 0x40) + 0x70), MEM64(MEM64(MEM64(MEM64(x21 + 0x40) + 0x70)) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_1F4D1D8;
            }
            if (MEM64(x21 + 0x40) == 0) {
                x0 = t11;
                goto L_1F4D278;
            }
            if (this.compassPointQueue == 0) {
                x0 = this.compassPointQueue;
                goto L_1F4D27C;
            }
            Pixelfactor.IP.PriorityQueue<object, float>.Enqueue(this.compassPointQueue, MEM64(MEM64(x21 + 0x40) + 0x70), MEM64(x25));
            goto L_1F4D1D8;
            L_1F4D234:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F4D248:
            return;
            L_1F4D268:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4D26C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4D270:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4D274:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4D278:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4D27C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4D280:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F4D32C;
            L_1F4D32C:
            if (x1 != 1) {
                x21 = x0;
                goto L_1F4D360;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose((sp + 0x40));
            if (MEM64(t12) == 0) goto L_1F4D0F8;
            il2cpp_helper_0xAF5570(MEM64(t12));
            x21 = x0;
            L_1F4D360:
            x22 = 0;
            goto L_1F4D36C;
            L_1F4D36C:
            System.Collections.Generic.List.Enumerator<HudScannerUnit>.Dispose((sp + 0x40));
            if (x22 != 0) goto L_1F4D384;
            _Unwind_Resume(x21);
            L_1F4D384:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F4E110 Offset: 0x1F4E110
        private void ShowCompassPointForUnit(Vector3 defaultScale, Vector3 currentTargetScale, Unit unit)
        {
            if ((*(0x3B0AD70) & 1) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f3;
                f13 = f1;
                f8 = f5;
                f9 = f4;
                x1 = defaultScale;
                x19 = this;
                x2 = currentTargetScale;
                x20 = defaultScale;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x3 = unit;
                goto L_1F4E194;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitCompassPoint>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD70) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f3;
            f13 = f1;
            f8 = f5;
            f9 = f4;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F4E194:
            local_90 = 0;
            local_70 = f0;
            local_78 = f0;
            local_50 = f0;
            local_58 = f0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F4E1B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F4E1B4:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1F4E1D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1F4E1D4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F4E1E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F4E1E8:
            if (defaultScale == 0) goto L_1F4E444;
            if (this.TargetUnit == 0) goto L_1F4E444;
            local_0 = f10;
            local_8 = f8;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F4E444;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(defaultScale + 0xA8), MEM64(this.TargetUnit + 0xA8));
            if (this.engine == 0) {
                x0 = t1;
                goto L_1F4E444;
            }
            if (MEM64(this.engine + 0x480) == 0) {
                x0 = t1;
                goto L_1F4E444;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f10 = f9;
                f14 = f1;
                f15 = f0;
                f8 = f2;
                f9 = f3;
                x21 = MEM64(MEM64(this.engine + 0x480) + 0x178);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1F4E254;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f10 = f9;
            f14 = f1;
            f15 = f0;
            f8 = f2;
            f9 = f3;
            x21 = MEM64(MEM64(this.engine + 0x480) + 0x178);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F4E254:
            t2 = UnityEngine.Object.op_Equality(defaultScale, x21);
            t3 = UnityEngine.Component.get_transform(defaultScale);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F4E444;
            }
            t4 = UnityEngine.Transform.get_position(t3);
            local_50 = f0;
            local_54 = 0;
            local_58 = f2;
            local_60 = f15;
            local_60 = f14;
            local_68 = f8;
            local_68 = f9;
            local_70 = ((t2 & 1) != 0 ? f12 : f11);
            local_70 = ((t2 & 1) != 0 ? f10 : f13);
            local_78 = ((t2 & 1) != 0 ? local_4 : f10);
            local_78 = f0;
            local_88 = f0;
            local_88 = MEM64(defaultScale + 0xE0);
            IL2CPP_WRITE_BARRIER(((sp + 0x50) + 0x38), MEM64(defaultScale + 0xE0));
            t5 = Pixelfactor.IP.Engine.UnitCompass.UnitIsSpeaking(this, defaultScale);
            local_90 = (t5 & 1);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F4E2F4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F4E2F4:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1F4E310;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1F4E310:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F4E324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F4E324:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F4E444;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_1F4E444;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                goto L_1F4E34C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            L_1F4E34C:
            t6 = UnityEngine.Object.op_Equality(x21, defaultScale);
            local_91 = (t6 & 1);
            memcpy((sp + 8), (sp + 0x50), 0x48);
            if (this.CompassPoints == 0) goto L_1F4E444;
            memcpy((sp + 0xa0), (sp + 8), 0x48);
            MEM32(this.CompassPoints + 0x1C) = (MEM32(this.CompassPoints + 0x1C) + 1);
            if (MEM64(this.CompassPoints + 0x10) == 0) goto L_1F4E444;
            if (MEM64(this.CompassPoints + 0x18) >= MEM32(MEM64(this.CompassPoints + 0x10) + 0x18)) {
                x19 = this.CompassPoints;
                x20 = methodof(System.Collections.Generic.List<UnitCompassPoint>.Add());
                goto L_1F4E3F0;
            }
            MEM32(this.CompassPoints + 0x18) = (MEM64(this.CompassPoints + 0x18) + 1);
            memcpy(((MEM64(this.CompassPoints + 0x10) + (MEM64(this.CompassPoints + 0x18) * 0x48)) + 0x20), (sp + 0xa0), 0x48);
            IL2CPP_WRITE_BARRIER(((MEM64(this.CompassPoints + 0x10) + (MEM64(this.CompassPoints + 0x18) * 0x48)) + 0x48), 0);
            goto L_1F4E41C;
            L_1F4E3F0:
            memcpy((sp + 0xe8), (sp + 0xa0), 0x48);
            System.Collections.Generic.List<UnitCompassPoint>.AddWithResize(x19, (sp + 0xe8));
            L_1F4E41C:
            return;
            L_1F4E444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4E554 Offset: 0x1F4E554
        public float GetDistanceFromUnit(UnitClass unitClass)
        {
            if (unitClass == 0) {
                x0 = this;
                x1 = unitClass;
                goto L_1F4E5A8;
            }
            t1 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(unitClass);
            if (MEM64(unitClass + 0x40) == 0) goto L_1F4E5A8;
            return x0;
            L_1F4E5A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4E5AC Offset: 0x1F4E5AC
        private Sprite GetPointSprite(UnitClass unitClass)
        {
            if ((*(0x3B0AD71) & 1) != 0) {
                x1 = unitClass;
                x19 = this;
                x20 = unitClass;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F4E5E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD71) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F4E5E8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F4E5F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F4E5F8:
            t1 = UnityEngine.Object.op_Equality(unitClass, 0);
            if ((t1 & 1) != 0) goto L_1F4E648;
            if (unitClass == 0) {
                x0 = t1;
                goto L_1F4E660;
            }
            t2 = Pixelfactor.IP.Engine.UnitClass.GetThumbnailIconSprite(unitClass);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F4E634;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_1F4E634:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) != 0) goto L_1F4E64C;
            L_1F4E648:
            x20 = this.DefaultArrowSprite;
            L_1F4E64C:
            return x20;
            L_1F4E660:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4D390 Offset: 0x1F4D390
        private void RefreshImages()
        {
            if ((*(0x3B0AD72) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F4D47C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitCompassPoint>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitCompassPoint>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitCompassPoint>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitCompassItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitCompassPoint>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitCompassPoint>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitCompassItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitCompassItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueueItem<Unit, float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Dequeue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<UnitCompassItem>()));
            *(0x3B0AD72) = 1;
            L_1F4D47C:
            local_f0 = 0;
            MEM64((sp + 0xa0) + 0x30) = f0;
            MEM64((sp + 0xa0) + 0x38) = f0;
            local_b0 = f0;
            local_b8 = f0;
            local_a0 = f0;
            if (*(0x3B07B17) != 0) goto L_1F4D4B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B07B17) = 1;
            L_1F4D4B4:
            if (this.TargetUnit == 0) goto L_1F4DB28;
            if (MEM64(this.TargetUnit + 0xE0) == 0) {
                x0 = MEM64(this.TargetUnit + 0xE0);
                goto L_1F4DB28;
            }
            t1 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(this.TargetUnit + 0xE0));
            if (this.CompassPoints == 0) {
                x0 = this.CompassPoints;
                goto L_1F4DB28;
            }
            local_20 = (this.CurrentTargetScaleMultiplier * (MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0xC) + (MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0xC) * ((t1 / this.DefaultUnitRadius) * this.CompassPointScalingMultiplier))));
            local_28 = (MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0xC) + (MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0xC) * ((t1 / this.DefaultUnitRadius) * this.CompassPointScalingMultiplier)));
            f10 = (MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0xC) + (MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0xC) * ((t1 / this.DefaultUnitRadius) * this.CompassPointScalingMultiplier)));
            f11 = (this.CurrentTargetScaleMultiplier * (MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0xC) + (MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0xC) * ((t1 / this.DefaultUnitRadius) * this.CompassPointScalingMultiplier))));
            f8 = (MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x14) + (MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x14) * ((t1 / this.DefaultUnitRadius) * this.CompassPointScalingMultiplier)));
            f9 = (MEM32(this + 0x60) * (MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x14) + (MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x14) * ((t1 / this.DefaultUnitRadius) * this.CompassPointScalingMultiplier))));
            x0 = this.CompassPoints;
            x20 = &slot(methodof(System.Collections.Generic.List<UnitCompassPoint>.GetEnumerator()));
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>.Dequeue()));
            L_1F4D540:
            if (MEM32(x0 + 0x18) >= this.MaxPoints) {
                x8 = MEM32(x0 + 0x18);
                goto L_1F4D59C;
            }
            if (this.compassPointQueue == 0) goto L_1F4DB28;
            if (MEM32(this.compassPointQueue + 0x28) <= 0) {
                x8 = this.compassPointQueue;
                goto L_1F4D59C;
            }
            t2 = Pixelfactor.IP.PriorityQueue<object, float>.Dequeue(this.compassPointQueue);
            Pixelfactor.IP.Engine.UnitCompass.ShowCompassPointForUnit(this, t2, x2, x3);
            if (this.CompassPoints != 0) {
                x0 = this.CompassPoints;
                goto L_1F4D540;
            }
            x0 = this.CompassPoints;
            goto L_1F4DB28;
            L_1F4D59C:
            t3 = System.Collections.Generic.List<UnitCompassPoint>.GetEnumerator(x0);
            memcpy((sp + 0xa0), (sp + 0x48), 0x58);
            local_18 = *(0x2ADDC54);
            local_14 = *(0x2ADDBE8);
            local_10 = *(0x2ADE790);
            x20 = 0;
            x23 = &slot(typeof(System.Math));
            L_1F4D5E8:
            t4 = System.Collections.Generic.List.Enumerator<UnitCompassPoint>.MoveNext((sp + 0xa0));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F4DAD8;
            }
            if (this.activeCompassItems == 0) {
                x0 = t4;
                goto L_1F4DB5C;
            }
            local_30 = local_bc;
            local_20 = local_c4;
            local_1c = local_c0;
            if (x20 >= MEM32(this.activeCompassItems + 0x18)) {
                f10 = f0;
                f12 = local_c8;
                f13 = MEM64((sp + 0xa0) + 0x2C);
                goto L_1F4D670;
            }
            t5 = System.Collections.Generic.List<object>.get_Item(this.activeCompassItems, x20);
            if (t5 != 0) {
                f10 = f0;
                f12 = local_c8;
                f13 = MEM64((sp + 0xa0) + 0x2C);
                x24 = t5;
                goto L_1F4D740;
            }
            x0 = t5;
            goto L_1F4DB60;
            L_1F4D670:
            t6 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(this.CompassItemPrefab, 0);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F4DBC4;
            }
            t7 = UnityEngine.Component.get_transform(t6);
            if (this.Canvas == 0) {
                x0 = this.Canvas;
                goto L_1F4DBC0;
            }
            t8 = UnityEngine.Component.get_transform(this.Canvas);
            if (t7 == 0) {
                x0 = t8;
                x1 = t8;
                goto L_1F4DBA8;
            }
            UnityEngine.Transform.SetParent(t7, t8, 1);
            Pixelfactor.IP.Engine.UnitCompassItem.Deactivate(t6);
            if (this.activeCompassItems == 0) {
                x0 = this.activeCompassItems;
                goto L_1F4DBA4;
            }
            MEM32(this.activeCompassItems + 0x1C) = (MEM32(this.activeCompassItems + 0x1C) + 1);
            if (MEM64(this.activeCompassItems + 0x10) == 0) {
                x0 = this.activeCompassItems;
                goto L_1F4DBC8;
            }
            if (MEM64(this.activeCompassItems + 0x18) >= MEM32(MEM64(this.activeCompassItems + 0x10) + 0x18)) {
                x0 = this.activeCompassItems;
                x24 = t6;
                x9 = methodof(System.Collections.Generic.List<UnitCompassItem>.Add());
                goto L_1F4D728;
            }
            MEM32(this.activeCompassItems + 0x18) = (MEM64(this.activeCompassItems + 0x18) + 1);
            MEM64((MEM64(this.activeCompassItems + 0x10) + MEM64(this.activeCompassItems + 0x18)) + 0x20) = t6;
            IL2CPP_WRITE_BARRIER(((MEM64(this.activeCompassItems + 0x10) + MEM64(this.activeCompassItems + 0x18)) + 0x20), t6);
            x24 = t6;
            goto L_1F4D73C;
            L_1F4D728:
            System.Collections.Generic.List<object>.AddWithResize(x0, x24);
            L_1F4D73C:
            if (x24 == 0) goto L_1F4DB60;
            L_1F4D740:
            t9 = UnityEngine.Component.get_transform(x24);
            if (t9 == 0) {
                x0 = t9;
                goto L_1F4DB64;
            }
            UnityEngine.Transform.set_localScale(t9, 0);
            if (this.Canvas == 0) {
                x0 = this.Canvas;
                goto L_1F4DB68;
            }
            t10 = UnityEngine.Component.get_transform(this.Canvas);
            if (t10 == 0) {
                x0 = t10;
                goto L_1F4DB6C;
            }
            UnityEngine.Transform.get_position(t10);
            if (*(0x3B0670F) != 0) {
                f13 = f1;
                f14 = f2;
                f8 = f0;
                goto L_1F4D7B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            *(0x3B0670F) = 1;
            f13 = f1;
            f14 = f2;
            f8 = f0;
            L_1F4D7B4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F4D7C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F4D7C4:
            if (sqrt((((f10 - f14) * (f10 - f14)) + (((f9 - f8) * (f9 - f8)) + ((f15 - f13) * (f15 - f13))))) <= *(0x2ADDC54)) goto L_1F4D804;
            f13 = ((f9 - f8) / sqrt((((f10 - f14) * (f10 - f14)) + (((f9 - f8) * (f9 - f8)) + ((f15 - f13) * (f15 - f13))))));
            f14 = ((f15 - f13) / sqrt((((f10 - f14) * (f10 - f14)) + (((f9 - f8) * (f9 - f8)) + ((f15 - f13) * (f15 - f13))))));
            f15 = ((f10 - f14) / sqrt((((f10 - f14) * (f10 - f14)) + (((f9 - f8) * (f9 - f8)) + ((f15 - f13) * (f15 - f13))))));
            goto L_1F4D840;
            L_1F4D804:
            if (*(0x3B0666F) != 0) goto L_1F4D828;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F4D828:
            f13 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f14 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            f15 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            L_1F4D840:
            if (this.TargetUnit == 0) goto L_1F4DB70;
            t11 = Pixelfactor.IP.Engine.UnitCompass.GetDistanceFromUnit(this, MEM64(this.TargetUnit + 0xE0));
            if (this.TargetUnit == 0) goto L_1F4DB88;
            if (MEM64(this.TargetUnit + 0xE0) == 0) goto L_1F4DB74;
            if (MEM64(MEM64(this.TargetUnit + 0xE0) + 0x40) == 0) goto L_1F4DB8C;
            t12 = UnityEngine.Component.get_transform(x24);
            if (t12 == 0) {
                x0 = t12;
                goto L_1F4DB78;
            }
            UnityEngine.Transform.set_localPosition(t12, 0);
            t13 = UnityEngine.Component.get_transform(x24);
            t14 = Pixelfactor.IP.Engine.Unit.GetYBearing(0);
            t15 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t13 == 0) {
                x0 = t15;
                goto L_1F4DB90;
            }
            UnityEngine.Transform.set_rotation(t13, 0);
            if (MEM64(x24 + 0x28) == 0) {
                x0 = MEM64(x24 + 0x28);
                goto L_1F4DB7C;
            }
            UnityEngine.Behaviour.set_enabled(MEM64(x24 + 0x28), ((x29 & 1) == 0 ? (x28 & 1) : (0 + 1)));
            if (MEM64(x24 + 0x30) == 0) {
                x0 = MEM64(x24 + 0x30);
                goto L_1F4DB80;
            }
            UnityEngine.Behaviour.set_enabled(MEM64(x24 + 0x30), ((x22 >> 8) & 0x1));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x27 = ((x29 & 1) == 0 ? (x28 & 1) : (0 + 1));
                x28 = MEM64(x24 + 0x20);
                goto L_1F4D93C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x27 = ((x29 & 1) == 0 ? (x28 & 1) : (0 + 1));
            x28 = MEM64(x24 + 0x20);
            L_1F4D93C:
            t16 = UnityEngine.Object.op_Inequality(x26, 0);
            if (x28 == 0) {
                x0 = t16;
                goto L_1F4DB84;
            }
            UnityEngine.Behaviour.set_enabled(x28, (t16 & 1));
            t17 = UnityEngine.Object.op_Inequality(x26, 0);
            if ((t17 & 1) == 0) {
                x0 = t17;
                x28 = MEM64(x24 + 0x38);
                goto L_1F4D990;
            }
            if (x26 == 0) {
                x0 = t17;
                goto L_1F4DBAC;
            }
            if (MEM64(x24 + 0x38) != 0) {
                x1 = (MEM32(x26 + 0xE0) == 0x80 ? 1 : 0);
                x28 = MEM64(x24 + 0x38);
                goto L_1F4D998;
            }
            x0 = t17;
            x1 = (MEM32(x26 + 0xE0) == 0x80 ? 1 : 0);
            goto L_1F4DB94;
            L_1F4D990:
            if (x28 == 0) {
                x1 = 0;
                goto L_1F4DB94;
            }
            x1 = 0;
            L_1F4D998:
            UnityEngine.Behaviour.set_enabled(x28, x1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F4D9B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F4D9B4:
            t18 = UnityEngine.Object.op_Inequality(x26, 0);
            if ((t18 & 1) == 0) {
                x0 = t18;
                goto L_1F4DA84;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x28 = MEM64(x24 + 0x20);
                goto L_1F4D9E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x28 = MEM64(x24 + 0x20);
            L_1F4D9E4:
            if (*(0x3B067FB) != 0) goto L_1F4DA08;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F4DA08:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                goto L_1F4DA2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            L_1F4DA2C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F4DBB0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1F4DBB4;
            }
            t19 = Pixelfactor.IP.Engine.EngineResources.GetUnitClassThumbnailIconSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), x26);
            if (x28 == 0) {
                x0 = t19;
                x1 = t19;
                goto L_1F4DBB8;
            }
            UnityEngine.UI.Image.set_sprite(x28, t19);
            if (MEM64(x24 + 0x20) == 0) {
                x0 = MEM64(x24 + 0x20);
                goto L_1F4DBBC;
            }
            t20 = INDIRECT_CALL(MEM64(MEM64(MEM64(x24 + 0x20)) + 0x2A8))(MEM64(x24 + 0x20), MEM64(MEM64(MEM64(x24 + 0x20)) + 0x2B0), x2, x3, x4, x5, x6, x7);
            x0 = t20;
            L_1F4DA84:
            if (x27 == 0) goto L_1F4DAB4;
            if (x25 == 0) goto L_1F4DB9C;
            t21 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_WaypointColor(x25);
            if (MEM64(x24 + 0x28) == 0) {
                x0 = t21;
                goto L_1F4DBA0;
            }
            t22 = INDIRECT_CALL(MEM64(MEM64(MEM64(x24 + 0x28)) + 0x2A8))(MEM64(x24 + 0x28), MEM64(MEM64(MEM64(x24 + 0x28)) + 0x2B0), x2, x3, x4, x5, x6, x7);
            L_1F4DAB4:
            if (MEM64(x24 + 0x18) == 0) {
                x0 = MEM64(x24 + 0x18);
                goto L_1F4DB98;
            }
            UnityEngine.Behaviour.set_enabled(MEM64(x24 + 0x18), (x22 & (x27 == 0 ? 1 : 0)));
            x20 = (x20 + 1);
            goto L_1F4D5E8;
            L_1F4DAD8:
            System.Collections.Generic.List.Enumerator<UnitCompassPoint>.Dispose((sp + 0xa0));
            x23 = &slot(methodof(System.Collections.Generic.List<UnitCompassItem>.get_Item()));
            L_1F4DAF4:
            if (this.activeCompassItems == 0) {
                x0 = this.activeCompassItems;
                goto L_1F4DB28;
            }
            x0 = this.activeCompassItems;
            L_1F4DAFC:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F4DB2C;
            t23 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t23 == 0) {
                x0 = t23;
                goto L_1F4DB28;
            }
            Pixelfactor.IP.Engine.UnitCompassItem.Deactivate(t23);
            if (this.activeCompassItems != 0) {
                x0 = this.activeCompassItems;
                x20 = (x20 + 1);
                goto L_1F4DAFC;
            }
            x0 = this.activeCompassItems;
            L_1F4DB28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DB2C:
            return;
            L_1F4DB5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DB60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DB64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DB68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DB6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DB70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DB74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DB78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DB7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DB80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DB84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DB88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DB8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DB90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DB94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DB98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DB9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DBA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DBA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DBA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DBAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DBB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DBB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DBB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DBBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DBC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DBC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F4DBC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F4DCB4;
            L_1F4DCB4:
            if (x1 != 1) {
                x21 = x0;
                goto L_1F4DCF8;
            }
            t24 = __cxa_begin_catch(x0);
            t25 = __cxa_end_catch(t24);
            System.Collections.Generic.List.Enumerator<UnitCompassPoint>.Dispose((sp + 0xa0));
            if (MEM64(t24) == 0) {
                x23 = &slot(methodof(System.Collections.Generic.List<UnitCompassItem>.get_Item()));
                goto L_1F4DAF4;
            }
            il2cpp_helper_0xAF5570(MEM64(t24));
            x21 = x0;
            L_1F4DCF8:
            x22 = 0;
            goto L_1F4DD04;
            L_1F4DD04:
            System.Collections.Generic.List.Enumerator<UnitCompassPoint>.Dispose((sp + 0xa0));
            if (x22 != 0) goto L_1F4DD24;
            _Unwind_Resume(x21);
            L_1F4DD24:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F4E448 Offset: 0x1F4E448
        private bool UnitIsSpeaking(Unit u)
        {
            if ((*(0x3B0AD73) & 1) != 0) {
                x0 = this;
                x1 = u;
                x19 = u;
                x20 = this;
                goto L_1F4E47C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AD73) = 1;
            L_1F4E47C:
            if (u == 0) goto L_1F4E550;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(u + 0x88);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F4E49C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(u + 0x88);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F4E49C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F4E53C;
            if (MEM64(u + 0x88) == 0) {
                x0 = t1;
                goto L_1F4E550;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(u + 0x88) + 0x140);
                goto L_1F4E4CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(u + 0x88) + 0x140);
            L_1F4E4CC:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F4E53C;
            if (this.engine == 0) {
                x0 = t2;
                goto L_1F4E550;
            }
            if (MEM64(this.engine + 0x480) == 0) {
                x0 = t2;
                goto L_1F4E550;
            }
            if (MEM64(MEM64(this.engine + 0x480) + 0x258) == 0) {
                x0 = t2;
                goto L_1F4E550;
            }
            if (MEM64(MEM64(MEM64(this.engine + 0x480) + 0x258) + 0x18) == 0) goto L_1F4E53C;
            if (MEM64(u + 0x88) == 0) {
                x0 = t2;
                goto L_1F4E550;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(MEM64(this.engine + 0x480) + 0x258) + 0x18) + 0x30);
                x20 = MEM64(MEM64(u + 0x88) + 0x140);
                goto L_1F4E520;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(MEM64(MEM64(MEM64(this.engine + 0x480) + 0x258) + 0x18) + 0x30);
            x20 = MEM64(MEM64(u + 0x88) + 0x140);
            L_1F4E520:
            return UnityEngine.Object.op_Equality(x19, x20); // tail call
            L_1F4E53C:
            return 0;
            L_1F4E550:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4DD30 Offset: 0x1F4DD30
        private bool ShouldShowCompassPointForUnit(Unit unit, float distance, out float priority)
        {
            if ((*(0x3B0AD74) & 1) != 0) {
                f8 = f0;
                x1 = unit;
                x19 = distance;
                x2 = distance;
                x20 = unit;
                x21 = this;
                x25 = &slot(typeof(UnityEngine.Object));
                x3 = priority;
                goto L_1F4DDC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<double>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AD74) = 1;
            f8 = f0;
            x25 = &slot(typeof(UnityEngine.Object));
            L_1F4DDC0:
            MEM32(distance) = 0;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = this.TargetUnit;
                goto L_1F4DDD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = this.TargetUnit;
            L_1F4DDD8:
            t1 = UnityEngine.Object.op_Inequality(unit, x22);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F4E0E4;
            }
            if (this.TargetUnit == 0) {
                x0 = t1;
                goto L_1F4E10C;
            }
            if (unit == 0) {
                x0 = t1;
                goto L_1F4E10C;
            }
            t2 = Pixelfactor.IP.Engine.Unit.IsTargettable(unit, MEM64(this.TargetUnit + 0xA8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F4E0E4;
            }
            if (this.TargetUnit == 0) {
                x0 = t2;
                goto L_1F4E10C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(unit + 0x20);
                x23 = MEM64(this.TargetUnit + 0x20);
                goto L_1F4DE2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(unit + 0x20);
            x23 = MEM64(this.TargetUnit + 0x20);
            L_1F4DE2C:
            t3 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F4E0E4;
            }
            if (this.engine == 0) {
                x0 = t3;
                goto L_1F4E10C;
            }
            if (MEM64(this.engine + 0x480) == 0) {
                x0 = t3;
                goto L_1F4E10C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(MEM64(this.engine + 0x480) + 0x178);
                goto L_1F4DE64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(MEM64(this.engine + 0x480) + 0x178);
            L_1F4DE64:
            t4 = UnityEngine.Object.op_Equality(x22, unit);
            t5 = UnityEngine.Object.op_Inequality(MEM64(unit + 0xA8), 0);
            if ((t5 & 1) == 0) {
                x23 = t4;
                goto L_1F4DEC0;
            }
            t6 = Pixelfactor.IP.Engine.Unit.IsHostileTo(unit, this.TargetUnit);
            t7 = Pixelfactor.IP.Engine.Unit.get_IsArmed(unit);
            if ((t4 & 1) != 0) {
                x0 = t7;
                goto L_1F4DED0;
            }
            x22 = t7;
            x26 = (t6 ^ 1);
            goto L_1F4DEF0;
            L_1F4DEC0:
            t8 = Pixelfactor.IP.Engine.Unit.get_IsArmed(unit);
            if ((x23 & 1) == 0) {
                x0 = t8;
                goto L_1F4DEE8;
            }
            x0 = t8;
            L_1F4DED0:
            MEM32(distance) = 0x42c80000;
            t9 = Pixelfactor.IP.Engine.UnitCompass.IsInScreen(x0, unit);
            x0 = t9;
            x8 = (t9 ^ 1);
            goto L_1F4E0E8;
            L_1F4DEE8:
            x22 = x0;
            x26 = 1;
            L_1F4DEF0:
            t10 = Pixelfactor.IP.Engine.UnitCompass.UnitIsSpeaking(this, unit);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1F4DF0C;
            }
            x0 = t10;
            x8 = 0x42480000;
            L_1F4DF04:
            MEM32(distance) = x8;
            goto L_1F4DFD8;
            L_1F4DF0C:
            if ((x26 & 1) != 0) {
                x23 = 0x2b42000;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F4DF70;
            }
            if ((x22 & 1) == 0) {
                x23 = 0x2b42000;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F4DF30;
            }
            if (f8 < 0) {
                x23 = 0x2b42000;
                goto L_1F4DF58;
            }
            x23 = 0x2b42000;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            goto L_1F4DF70;
            L_1F4DF30:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1F4DF40;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1F4DF40:
            t11 = Pixelfactor.IP.Engine.UnitExtensions.IsMajorStation(unit);
            if (f8 >= 0) goto L_1F4DF70;
            if ((t11 & 1) == 0) goto L_1F4DF70;
            x0 = t11;
            L_1F4DF58:
            f0 = (f8 / MEM32(x23 + 0x990));
            f1 = ?;
            f2 = 0x42480000;
            goto L_1F4DFC0;
            L_1F4DF70:
            t12 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(unit);
            if ((t12 & 1) == 0) goto L_1F4DFE0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1F4DF90;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1F4DF90:
            t13 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(unit);
            if ((t13 & 1) == 0) goto L_1F4DFE0;
            t14 = Pixelfactor.IP.Engine.UnitCompass.IsInScreen(t13, unit);
            if (f8 >= 0) goto L_1F4DFE0;
            if ((t14 & 1) != 0) goto L_1F4DFE0;
            f0 = (f8 / MEM32(x23 + 0x990));
            f1 = ?;
            f2 = ?;
            x0 = t14;
            L_1F4DFC0:
            MEM32(distance) = (f0 >= 0 ? (f2 - (min(f0, f1) * f2)) : f2);
            L_1F4DFD8:
            x8 = 1;
            goto L_1F4E0E8;
            L_1F4DFE0:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(unit + 0xB8);
                goto L_1F4DFF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(unit + 0xB8);
            L_1F4DFF4:
            t15 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_1F4E0E4;
            }
            if (this.engine == 0) {
                x0 = t15;
                goto L_1F4E10C;
            }
            if (MEM64(this.engine + 0x4B0) == 0) {
                x0 = MEM64(this.engine + 0x4B0);
                goto L_1F4E10C;
            }
            t16 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(this.engine + 0x4B0));
            if (t16 == 0) {
                x0 = t16;
                goto L_1F4E10C;
            }
            if (MEM64(t16 + 0xA0) == 0) {
                x0 = MEM64(t16 + 0xA0);
                goto L_1F4E10C;
            }
            t17 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetScenarioTimeOfDiscovery(MEM64(t16 + 0xA0), unit);
            if ((t17 & 0xff) == 0) {
                x0 = t17;
                goto L_1F4E0E4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = x1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F4E05C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = x1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F4E05C:
            if (*(0x3B067FB) != 0) goto L_1F4E07C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F4E07C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F4E090;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F4E090:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F4E10C;
            local_0 = 0;
            local_8 = 0;
            System.Nullable<double>.ctor(sp, methodof(System.Nullable<double>..ctor()));
            if (0 == 0) {
                x8 = 0;
                goto L_1F4E0E8;
            }
            if (0 >= 0) {
                x8 = 0;
                goto L_1F4E0E8;
            }
            x8 = 0x41200000;
            goto L_1F4DF04;
            L_1F4E0E4:
            x8 = 0;
            L_1F4E0E8:
            return (x8 & 1);
            L_1F4E10C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4E6DC Offset: 0x1F4E6DC
        private bool IsInScreen(Unit unit)
        {
            if ((*(0x3B0AD75) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F4E718;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0AD75) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F4E718:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F4E728;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F4E728:
            if (*(0x3B07B16) != 0) goto L_1F4E748;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F4E748:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F4E75C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F4E75C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F4E804;
            if (unit == 0) goto L_1F4E804;
            t1 = UnityEngine.Component.get_transform(unit);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F4E804;
            }
            t2 = UnityEngine.Transform.get_position(t1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = t2;
                goto L_1F4E804;
            }
            UnityEngine.Camera.WorldToScreenPoint(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0), 0);
            if (f0 <= 0) goto L_1F4E7EC;
            t3 = UnityEngine.Screen.get_width();
            if (f1 <= 0) goto L_1F4E7EC;
            if (f0 >= 0) goto L_1F4E7EC;
            t4 = UnityEngine.Screen.get_height();
            x0 = ((f2 > 0 ? 1 : 0) & (f1 < 0 ? 1 : 0));
            goto L_1F4E7F0;
            L_1F4E7EC:
            x0 = 0;
            L_1F4E7F0:
            return x0;
            L_1F4E804:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4E894 Offset: 0x1F4E894
        public void .ctor()
        {
            if ((*(0x3B0AD76) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<UnitCompassPoint>));
                goto L_1F4E908;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitCompassPoint>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitCompassItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitCompassPoint>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitCompassItem>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.PriorityQueue<Unit, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.PriorityQueue<Unit, float>));
            *(0x3B0AD76) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<UnitCompassPoint>));
            L_1F4E908:
            this.AlwaysShowHostiles = 1;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F4EA4C;
            System.Collections.Generic.List<UnitCompassPoint>.ctor(x0, 0x14);
            this.CompassPoints = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.PriorityQueue<Unit, float>));
            if (x0 == 0) goto L_1F4EA4C;
            Pixelfactor.IP.PriorityQueue<object, float>.ctor(x0, 0x40);
            this.compassPointQueue = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            MEM32((this + 0x40) + 0x28) = 0x40e9;
            MEM64((this + 0x40) + 0x38) = 0x3f80;
            MEM64((this + 0x40) + 0x8) = *(0x2B429B0);
            MEM64((this + 0x40) + 0x18) = *(0x2B429C0);
            if (*(0x3B0666F) != 0) {
                x22 = &slot(typeof(System.Collections.Generic.List<UnitCompassItem>));
                goto L_1F4E9DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x22 = &slot(typeof(System.Collections.Generic.List<UnitCompassItem>));
            L_1F4E9DC:
            this.UnitShieldRingRadiusMultiplier = 0x3fc00000;
            this.OffsetFromUnit = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x88) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F4EA4C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.activeCompassItems = x0;
            IL2CPP_WRITE_BARRIER((this + 0xA0), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F4EA4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
