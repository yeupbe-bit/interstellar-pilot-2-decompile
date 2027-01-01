// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1894
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveMoveToOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        public MoveToOrder MoveToObjective; // 0x50

        // ---- Methods ----

        // RVA: 0x20997A4 Offset: 0x20997A4
        public override bool get_IsValid()
        {
            if (this.MoveToObjective == 0) {
                x0 = this;
                goto L_20997CC;
            }
            if (MEM64(this.MoveToObjective + 0x70) == 0) {
                x0 = MEM64(this.MoveToObjective + 0x70);
                goto L_20997C4;
            }
            return Pixelfactor.IP.Engine.SectorTarget.IsValid(MEM64(this.MoveToObjective + 0x70)); // tail call
            L_20997C4:
            return x0;
            L_20997CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20997D0 Offset: 0x20997D0
        protected override void onInit()
        {
            if ((*(0x3B0B8AE) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20997FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8AE) = 1;
            L_20997FC:
            if (this.MoveToObjective == 0) goto L_2099874;
            if (MEM64(this.MoveToObjective + 0x70) == 0) goto L_2099868;
            t1 = Pixelfactor.IP.Engine.SectorTarget.get_TargetObject(MEM64(this.MoveToObjective + 0x70));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_2099834;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_2099834:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2099868;
            if (this.MoveToObjective == 0) {
                x0 = t2;
                goto L_2099874;
            }
            if (MEM64(this.MoveToObjective + 0x70) == 0) {
                x0 = t2;
                goto L_2099874;
            }
            if (MEM8(MEM64(this.MoveToObjective + 0x70) + 0x10) != 0) goto L_2099868;
            MEM8(MEM64(this.MoveToObjective + 0x70) + 0x10) = 1;
            L_2099868:
            return;
            L_2099874:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2099878 Offset: 0x2099878
        protected override void onFleetReachedTarget()
        {
            if (this.MoveToObjective == 0) {
                x0 = this;
                goto L_20998AC;
            }
            if (MEM8(this.MoveToObjective + 0x58) == 0) goto L_20998A4;
            goto MEM64(MEM64(this) + 0x258); // indirect jump / switch
            L_20998A4:
            return;
            L_20998AC:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x20998B0 Offset: 0x20998B0
        public override void OnFleetFailedToFindPathToTarget()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnFleetFailedToFindPathToTarget(this);
            if (MEM8(this + 0x28) != 1) {
                x19 = this;
                goto L_20998D0;
            }
            return;
            L_20998D0:
            MEM8(this + 0x28) = 1;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTimeoutTime(this); // tail call
            return;
        }

        // RVA: 0x20998E4 Offset: 0x20998E4
        protected override string GetStatusTextInternal(Faction localFaction)
        {
            if ((*(0x3B0B8AF) & 1) != 0) {
                x0 = this;
                x1 = localFaction;
                x19 = this;
                goto L_209991C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Looking for path" /* string literal */);
            *(0x3B0B8AF) = 1;
            L_209991C:
            if (MEM64(this + 0x38) == 0) goto L_20999B4;
            if (MEM32(MEM64(this + 0x38) + 0x130) != 1) goto L_20999A4;
            if (MEM64(MEM64(this + 0x38) + 0x190) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x190);
                goto L_20999B4;
            }
            if (MEM8(MEM64(MEM64(this + 0x38) + 0x190) + 0x28) == 0) goto L_20999A4;
            if (MEM8(MEM64(MEM64(this + 0x38) + 0x190) + 0x1D) != 0) goto L_20999A4;
            t1 = Pixelfactor.IP.Engine.Fleets.FleetOrders.AIObjectiveTarget.GetTargetSector(MEM64(MEM64(this + 0x38) + 0x190));
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_20999B4;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(MEM64(this + 0x38) + 0x20);
                goto L_2099978;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = MEM64(MEM64(this + 0x38) + 0x20);
            L_2099978:
            t2 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t2 & 1) == 0) goto L_20999A4;
            return "Looking for path" /* string literal */;
            L_20999A4:
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetStatusTextInternal(this, x1); // tail call
            L_20999B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20999B8 Offset: 0x20999B8
        private bool IsTargetSectorExcludedFromNavigation()
        {
            if ((*(0x3B0B8B0) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20999F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.get_Count()));
            *(0x3B0B8B0) = 1;
            L_20999F0:
            if (MEM64(this + 0x38) == 0) goto L_2099A5C;
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) goto L_2099A5C;
            if (MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xF0) == 0) goto L_2099A5C;
            if (MEM32(MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xF0) + 0x20) == 0) goto L_2099A4C;
            if (this.MoveToObjective == 0) goto L_2099A5C;
            if (MEM64(this.MoveToObjective + 0x70) == 0) {
                x0 = MEM64(this.MoveToObjective + 0x70);
                goto L_2099A5C;
            }
            t1 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSector(MEM64(this.MoveToObjective + 0x70));
            if (t1 == 0) {
                x0 = t1;
                goto L_2099A5C;
            }
            return System.Collections.Generic.HashSet<int>.Contains(MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0xF0), MEM32(t1 + 0x70)); // tail call
            L_2099A4C:
            return 0;
            L_2099A5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2099A60 Offset: 0x2099A60
        protected override void resetTargetPosition()
        {
            if ((*(0x3B0B8B1) & 1) != 0) {
                x19 = this;
                goto L_2099A8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8B1) = 1;
            L_2099A8C:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1A8))(this, MEM64(MEM64(this) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_2099BEC;
            if (this.MoveToObjective == 0) {
                x0 = t1;
                goto L_2099BF8;
            }
            if (MEM64(this.MoveToObjective + 0x70) == 0) {
                x0 = MEM64(this.MoveToObjective + 0x70);
                goto L_2099BF8;
            }
            t2 = Pixelfactor.IP.Engine.SectorTarget.get_TargetObject(MEM64(this.MoveToObjective + 0x70));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_2099AD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_2099AD8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2099B5C;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_2099BF8;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1C8))(x20, MEM64(MEM64(x20) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2099B5C;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2099BF8;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToSectorObject(MEM64(this + 0x38), this, x20);
            if (MEM64(this + 0x38) == 0) goto L_2099BF8;
            t5 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMoveToOrder.GetRelativePositionFromTarget(this, x20);
            if (MEM64(MEM64(this + 0x38) + 0x190) == 0) {
                x0 = t5;
                goto L_2099BF8;
            }
            MEM64(MEM64(MEM64(this + 0x38) + 0x190) + 0x38) = f0;
            MEM64(MEM64(MEM64(this + 0x38) + 0x190) + 0x40) = f1;
            MEM32(MEM64(MEM64(this + 0x38) + 0x190) + 0x40) = f2;
            if (MEM64(this + 0x38) == 0) {
                x0 = t5;
                goto L_2099BF8;
            }
            if (MEM64(MEM64(this + 0x38) + 0x190) == 0) {
                x0 = t5;
                goto L_2099BF8;
            }
            MEM8(MEM64(MEM64(this + 0x38) + 0x190) + 0x1C) = 1;
            x0 = t5;
            goto L_2099BAC;
            L_2099B5C:
            if (this.MoveToObjective == 0) goto L_2099BF8;
            if (MEM64(this.MoveToObjective + 0x70) == 0) {
                x0 = MEM64(this.MoveToObjective + 0x70);
                goto L_2099BF8;
            }
            t6 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSector(MEM64(this.MoveToObjective + 0x70));
            if (this.MoveToObjective == 0) {
                x0 = t6;
                goto L_2099BF8;
            }
            if (MEM64(this.MoveToObjective + 0x70) == 0) {
                x0 = MEM64(this.MoveToObjective + 0x70);
                goto L_2099BF8;
            }
            t7 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSectorPosition(MEM64(this.MoveToObjective + 0x70));
            if (MEM64(this + 0x38) == 0) {
                x0 = t7;
                goto L_2099BF8;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToSectorPosition(MEM64(this + 0x38), this, t6, 0);
            L_2099BAC:
            if (this.MoveToObjective == 0) goto L_2099BF8;
            if (MEM32(this.MoveToObjective + 0x54) <= 0) {
                x8 = this.MoveToObjective;
                x9 = MEM64(this + 0x38);
                goto L_2099BD8;
            }
            if (MEM64(this + 0x38) == 0) goto L_2099BF8;
            if (MEM64(MEM64(this + 0x38) + 0x190) == 0) goto L_2099BF8;
            MEM32(MEM64(MEM64(this + 0x38) + 0x190) + 0x18) = MEM32(this.MoveToObjective + 0x54);
            x8 = this.MoveToObjective;
            x9 = MEM64(this + 0x38);
            goto L_2099BDC;
            L_2099BD8:
            if (x9 == 0) goto L_2099BF8;
            L_2099BDC:
            if (MEM64(x9 + 0x190) == 0) goto L_2099BF8;
            MEM8(MEM64(x9 + 0x190) + 0x29) = MEM8(x8 + 0x59);
            L_2099BEC:
            return;
            L_2099BF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2099BFC Offset: 0x2099BFC
        private Vector3 GetRelativePositionFromTarget(SectorObject targetObject)
        {
            if ((*(0x3B0B8B2) & 1) != 0) {
                x1 = targetObject;
                x19 = targetObject;
                x20 = this;
                goto L_2099C74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.DateTime));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Unit));
            *(0x3B0B8B2) = 1;
            L_2099C74:
            local_8 = 0;
            if (*(0x3B0666F) != 0) goto L_2099C98;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_2099C98:
            if (this.MoveToObjective == 0) {
                x0 = this.MoveToObjective;
                goto L_2099F14;
            }
            if (MEM8(this.MoveToObjective + 0x5C) == 0) {
                x0 = (this.MoveToObjective + 0x5C);
                goto L_2099CC8;
            }
            System.Nullable<Vector3>.get_Value((this.MoveToObjective + 0x5C));
            f10 = f2;
            f8 = f1;
            f9 = f0;
            goto L_2099D28;
            L_2099CC8:
            if (MEM64(this + 0x38) == 0) goto L_2099F14;
            UnityEngine.Random.InitState(MEM32(MEM64(this + 0x38) + 0x198));
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            if (MEM32(typeof(System.DateTime) + 0xE0) != 0) {
                f10 = f2;
                f8 = f1;
                f9 = f0;
                goto L_2099D08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.DateTime));
            f10 = f2;
            f8 = f1;
            f9 = f0;
            L_2099D08:
            t1 = System.DateTime.get_Now();
            local_8 = t1;
            t2 = System.DateTime.get_Ticks((sp + 8));
            UnityEngine.Random.InitState(t2);
            L_2099D28:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2099F14;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.VeryBasicFleetRadiusCalculation(MEM64(this + 0x38));
            if (this.MoveToObjective == 0) goto L_2099F14;
            if (MEM64(this.MoveToObjective + 0x70) == 0) {
                x0 = MEM64(this.MoveToObjective + 0x70);
                goto L_2099F14;
            }
            t4 = Pixelfactor.IP.Engine.SectorTarget.GetTargetRadius(MEM64(this.MoveToObjective + 0x70));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f11 = t3;
                f12 = t4;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2099D70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f11 = t3;
            f12 = t4;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2099D70:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_2099D90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_2099D90:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2099DA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2099DA4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2099F14;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t5 == 0) {
                x0 = t5;
                goto L_2099F14;
            }
            if (MEM64(t5 + 0x138) == 0) {
                x0 = t5;
                goto L_2099F14;
            }
            if (targetObject == 0) {
                f11 = (f11 + ((f12 * MEM32(MEM64(t5 + 0x138) + 0x20)) + 0x42960000));
                x0 = t5;
                goto L_2099EF0;
            }
            if (MEM8(MEM64(targetObject) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C)) {
                f11 = (f11 + ((f12 * MEM32(MEM64(t5 + 0x138) + 0x20)) + 0x42960000));
                x0 = t5;
                goto L_2099EF0;
            }
            if (MEM64((MEM64(MEM64(targetObject) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Unit) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.Engine.Unit)) {
                f11 = (f11 + ((f12 * MEM32(MEM64(t5 + 0x138) + 0x20)) + 0x42960000));
                x0 = t5;
                goto L_2099EF0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f11 = (f11 + ((f12 * MEM32(MEM64(t5 + 0x138) + 0x20)) + 0x42960000));
                x19 = MEM64(targetObject + 0xB8);
                goto L_2099E30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f11 = (f11 + ((f12 * MEM32(MEM64(t5 + 0x138) + 0x20)) + 0x42960000));
            x19 = MEM64(targetObject + 0xB8);
            L_2099E30:
            t6 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2099EF0;
            }
            if (*(0x3B0666E) != 0) goto L_2099E64;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            L_2099E64:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x48);
                f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x50);
                f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4C);
                goto L_2099E8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x48);
            f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x50);
            f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4C);
            L_2099E8C:
            if (MEM8(x21 + 0x7FB) != 0) goto L_2099EA8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_2099EA8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2099EBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2099EBC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2099F14;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t7 == 0) {
                x0 = t7;
                goto L_2099F14;
            }
            if (MEM64(t7 + 0x138) == 0) {
                x0 = t7;
                goto L_2099F14;
            }
            x0 = t7;
            goto L_2099EFC;
            L_2099EF0:
            L_2099EFC:
            return x0;
            L_2099F14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2099F18 Offset: 0x2099F18
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
