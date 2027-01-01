// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.FleetOrders
// TypeDefIndex: 1799
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.FleetOrders
{
    public class AIObjectiveTarget
    {
        // ---- Fields ----
        private Nullable<float> maxPilotDistFromNavpoint; // 0x10
        public float ArrivalThreshold; // 0x18
        public bool DockIfTargetUnitDocks; // 0x1C
        public bool HasAttemptedToCalculatedPath; // 0x1D
        public Sector LastPathCalculationTargetSector; // 0x20
        public bool IsActive; // 0x28
        public bool MatchTargetOrienation; // 0x29
        public Vector3 SectorPosition; // 0x2C
        public Vector3 RelativeTargetPosition; // 0x38
        public Sector OriginalSector; // 0x48
        public bool HadTargetSceneObject; // 0x50
        public ActiveFleetOrder SourceOrder; // 0x58
        private SectorObject targetSceneObject; // 0x60
        public WorldNavpointTargetType TargetType; // 0x68
        public bool waitingForLeaderToReachNavPoint; // 0x6C
        public List<WorldNavpoint> waypoints; // 0x70
        public Nullable<Quaternion> Rotation; // 0x78
        public Nullable<float> PreferredMoveSpeedMultiplier; // 0x8C

        // ---- Methods ----

        // RVA: 0x2080D1C Offset: 0x2080D1C
        public SectorObject get_TargetSectorObject()
        {
            return this.targetSceneObject;
        }

        // RVA: 0x2080D24 Offset: 0x2080D24
        public void set_TargetSectorObject(SectorObject value)
        {
            if ((*(0x3B0B785) & 1) != 0) {
                x19 = this;
                x21 = value;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2080D60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B785) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2080D60:
            this.targetSceneObject = value;
            IL2CPP_WRITE_BARRIER((this + 0x60), value);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x60);
                x21 = MEM64((this + 0x60));
                goto L_2080D88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x60);
            x21 = MEM64((this + 0x60));
            L_2080D88:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            this.HadTargetSceneObject = (t1 & 1);
            t2 = UnityEngine.Object.op_Inequality(this.targetSceneObject, 0);
            if ((t2 & 1) == 0) goto L_2080DF0;
            if (MEM64(x20) == 0) {
                x0 = t2;
                goto L_2080E00;
            }
            this.OriginalSector = MEM64(MEM64(x20) + 0x20);
            IL2CPP_WRITE_BARRIER((this + 0x48), MEM64(MEM64(x20) + 0x20));
            if (MEM64((this + 0x48) + 0x18) == 0) {
                x0 = MEM64((this + 0x48) + 0x18);
                goto L_2080E00;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64((this + 0x48) + 0x18)) + 0x1B8))(MEM64((this + 0x48) + 0x18), MEM64(MEM64(MEM64((this + 0x48) + 0x18)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            this.SectorPosition = f0;
            MEM64(this + 0x34) = f1;
            MEM32(this + 0x34) = f2;
            L_2080DF0:
            return;
            L_2080E00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2080E04 Offset: 0x2080E04
        public SectorObject get_TargetRootSceneObject()
        {
            if ((*(0x3B0B786) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2080E44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit));
            *(0x3B0B786) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2080E44:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.targetSceneObject;
                goto L_2080E58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.targetSceneObject;
            L_2080E58:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2080EEC;
            if (this.targetSceneObject == 0) goto L_2080E94;
            if (MEM8(MEM64(this.targetSceneObject) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C)) {
                x10 = MEM64(this.targetSceneObject);
                x11 = MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C);
                x8 = this.targetSceneObject;
                x9 = typeof(Pixelfactor.IP.Engine.Unit);
                goto L_2080E9C;
            }
            L_2080E94:
            x20 = 0;
            goto L_2080EB0;
            L_2080E9C:
            x20 = (MEM64((MEM64(x10 + 0xC8) + x11) - 0x8) == x9 ? x8 : 0);
            L_2080EB0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2080EC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2080EC0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2080EEC;
            if (x20 == 0) {
                x0 = t2;
                goto L_2080EFC;
            }
            return Pixelfactor.IP.Engine.Unit.GetRootUnit(x20); // tail call
            L_2080EEC:
            return this.targetSceneObject;
            L_2080EFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2080F00 Offset: 0x2080F00
        public bool get_IsMovingTarget()
        {
            if ((*(0x3B0B787) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2080F34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B787) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2080F34:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.targetSceneObject;
                goto L_2080F48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.targetSceneObject;
            L_2080F48:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2080F78;
            }
            if (this.targetSceneObject == 0) {
                x0 = this.targetSceneObject;
                goto L_2080F8C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.targetSceneObject) + 0x178))(this.targetSceneObject, MEM64(MEM64(this.targetSceneObject) + 0x180), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            x8 = (t2 ^ 1);
            goto L_2080F7C;
            L_2080F78:
            x8 = 0;
            L_2080F7C:
            return (x8 & 1);
            L_2080F8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2080F90 Offset: 0x2080F90
        public void Reset()
        {
            if ((*(0x3B0B788) & 1) != 0) {
                x19 = this;
                goto L_2080FBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.Clear()));
            *(0x3B0B788) = 1;
            L_2080FBC:
            this.ArrivalThreshold = 0;
            this.HadTargetSceneObject = 0;
            this.PreferredMoveSpeedMultiplier = 0;
            this.OriginalSector = 0;
            IL2CPP_WRITE_BARRIER((this + 0x48), 0);
            Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.set_TargetSectorObject(this, 0);
            this.waitingForLeaderToReachNavPoint = 0;
            this.IsActive = 0;
            this.HasAttemptedToCalculatedPath = 0;
            this.TargetType = 0;
            if (*(0x3B0666F) != 0) goto L_2081014;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_2081014:
            this.SectorPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x34) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            this.LastPathCalculationTargetSector = 0;
            MEM8((this + 0x20) + 0x9) = 0;
            MEM64((this + 0x20) + 0x58) = 0;
            MEM64((this + 0x20) + 0x60) = 0;
            MEM32((this + 0x20) + 0x68) = 0;
            MEM64((this + 0x20) + 0x18) = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32((this + 0x20) + 0x20) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            MEM64((this + 0x20) - 0x10) = 0;
            IL2CPP_WRITE_BARRIER((this + 0x20), 0);
            if (MEM64((this + 0x20) + 0x50) == 0) goto L_20810A8;
            MEM32(MEM64((this + 0x20) + 0x50) + 0x18) = 0;
            MEM32(MEM64((this + 0x20) + 0x50) + 0x1C) = (MEM32(MEM64((this + 0x20) + 0x50) + 0x1C) + 1);
            if (MEM32(MEM64((this + 0x20) + 0x50) + 0x18) < 1) goto L_208109C;
            System.Array.Clear(MEM64(MEM64((this + 0x20) + 0x50) + 0x10), 0, MEM32(MEM64((this + 0x20) + 0x50) + 0x18)); // tail call
            return;
            L_208109C:
            return;
            L_20810A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20810AC Offset: 0x20810AC
        public Vector3 GetTargetWorldPosition()
        {
            t1 = Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.GetTargetSector(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2081108;
            }
            t2 = UnityEngine.Component.get_transform(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2081108;
            }
            UnityEngine.Transform.get_position(t2);
            t3 = Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.GetTargetSectorPosition(this);
            return t3;
            L_2081108:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2081190 Offset: 0x2081190
        public Vector3 GetTargetSectorPosition()
        {
            if ((*(0x3B0B789) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20811CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B789) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20811CC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.targetSceneObject;
                goto L_20811E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.targetSceneObject;
            L_20811E0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2081250;
            }
            if (this.targetSceneObject == 0) {
                x0 = this.targetSceneObject;
                goto L_208126C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.targetSceneObject) + 0x1B8))(this.targetSceneObject, MEM64(MEM64(this.targetSceneObject) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.targetSceneObject == 0) {
                x0 = this.targetSceneObject;
                goto L_208126C;
            }
            t3 = UnityEngine.Component.get_transform(this.targetSceneObject);
            if (t3 == 0) {
                x0 = t3;
                goto L_208126C;
            }
            UnityEngine.Transform.get_localRotation(t3);
            t4 = UnityEngine.Quaternion.op_Multiply(0, x1);
            x0 = t4;
            goto L_2081258;
            L_2081250:
            L_2081258:
            return x0;
            L_208126C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208110C Offset: 0x208110C
        public Sector GetTargetSector()
        {
            if ((*(0x3B0B78A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2081140;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B78A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2081140:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.targetSceneObject;
                goto L_2081154;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.targetSceneObject;
            L_2081154:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2081178;
            if (this.targetSceneObject == 0) {
                x0 = t1;
                goto L_208118C;
            }
            x8 = (this.targetSceneObject + 0x20);
            goto L_208117C;
            L_2081178:
            x8 = (this + 0x48);
            L_208117C:
            return MEM64(x8);
            L_208118C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2081270 Offset: 0x2081270
        public bool HasStalePath()
        {
            if ((*(0x3B0B78B) & 1) != 0) {
                x19 = this;
                goto L_208129C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B78B) = 1;
            L_208129C:
            if (this.HasAttemptedToCalculatedPath == 0) goto L_20812E8;
            t1 = Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.GetTargetSector(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = this.LastPathCalculationTargetSector;
                x20 = t1;
                goto L_20812D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = this.LastPathCalculationTargetSector;
            x20 = t1;
            L_20812D0:
            return UnityEngine.Object.op_Inequality(x20, x19); // tail call
            L_20812E8:
            return 0;
        }

        // RVA: 0x20812F8 Offset: 0x20812F8
        public AIObjectiveTarget.InvalidNavpointResult GetIsValid()
        {
            if ((*(0x3B0B78C) & 1) != 0) {
                x19 = this;
                goto L_2081324;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B78C) = 1;
            L_2081324:
            if (this.HadTargetSceneObject == 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2081374;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.targetSceneObject;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2081348;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.targetSceneObject;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2081348:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_20813EC;
            if (this.targetSceneObject == 0) {
                x0 = this.targetSceneObject;
                goto L_208140C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.targetSceneObject) + 0x1C8))(this.targetSceneObject, MEM64(MEM64(this.targetSceneObject) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_20813EC;
            L_2081374:
            t3 = Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.GetTargetSector(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_2081394;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_2081394:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_20813F4;
            if (this.TargetType == 2) goto L_20813BC;
            if (this.TargetType != 1) goto L_20813FC;
            L_20813BC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.targetSceneObject;
                goto L_20813D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.targetSceneObject;
            L_20813D0:
            t5 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t5 & 1) == 0) goto L_20813FC;
            x0 = 2;
            goto L_2081400;
            L_20813EC:
            x0 = 1;
            goto L_2081400;
            L_20813F4:
            x0 = 4;
            goto L_2081400;
            L_20813FC:
            x0 = 0;
            L_2081400:
            return x0;
            L_208140C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2081410 Offset: 0x2081410
        public Nullable<float> get_MaxPilotDistFromNavpoint()
        {
            return this.maxPilotDistFromNavpoint;
        }

        // RVA: 0x2081418 Offset: 0x2081418
        public void set_MaxPilotDistFromNavpoint(Nullable<float> value)
        {
            this.maxPilotDistFromNavpoint = value;
            return;
        }

        // RVA: 0x2081420 Offset: 0x2081420
        public void .ctor()
        {
            if ((*(0x3B0B78D) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_2081470;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<WorldNavpoint>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0B78D) = 1;
            x20 = &slot(methodof(System.Nullable<float>..ctor()));
            L_2081470:
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x20));
            this.maxPilotDistFromNavpoint = 0;
            if (*(0x3B0666F) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<WorldNavpoint>));
                goto L_20814B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<WorldNavpoint>));
            L_20814B4:
            this.RelativeTargetPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x40) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2081524;
            System.Collections.Generic.List<WorldNavpoint>.ctor(x0, 0x10);
            this.waypoints = x0;
            IL2CPP_WRITE_BARRIER((this + 0x70), x0);
            System.Object.ctor(this);
            return;
            L_2081524:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
