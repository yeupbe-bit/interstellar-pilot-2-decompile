// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1882
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveCollectCargoOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        public CollectCargoOrder CollectCargoObjective; // 0x50

        // ---- Methods ----

        // RVA: 0x2093F7C Offset: 0x2093F7C
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B86C) & 1) != 0) {
                x0 = this;
                x1 = elapsedTime;
                x19 = this;
                goto L_2093FB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("No free cargo space" /* string literal */);
            *(0x3B0B86C) = 1;
            L_2093FB8:
            if (this.CollectCargoObjective == 0) goto L_20940CC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.CollectCargoObjective + 0x58);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2093FDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.CollectCargoObjective + 0x58);
            x21 = &slot(typeof(UnityEngine.Object));
            L_2093FDC:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_20940A4;
            if (this.CollectCargoObjective == 0) {
                x0 = t1;
                goto L_20940CC;
            }
            if (MEM64(this.CollectCargoObjective + 0x58) == 0) {
                x0 = t1;
                goto L_20940CC;
            }
            if (MEM8(MEM64(this.CollectCargoObjective + 0x58) + 0x30) == 0) goto L_20940A4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.CollectCargoObjective + 0x58) + 0x80);
                goto L_209401C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this.CollectCargoObjective + 0x58) + 0x80);
            L_209401C:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) != 0) goto L_20940A4;
            if (this.CollectCargoObjective == 0) {
                x0 = t2;
                goto L_20940CC;
            }
            if (MEM64(this.CollectCargoObjective + 0x58) == 0) {
                x0 = t2;
                goto L_20940CC;
            }
            if (MEM64(MEM64(this.CollectCargoObjective + 0x58) + 0x80) == 0) {
                x0 = t2;
                goto L_20940CC;
            }
            if (MEM32(MEM64(MEM64(this.CollectCargoObjective + 0x58) + 0x80) + 0x38) == 0) goto L_20940A4;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_20940CC;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.GetCachedFreeCargoSpace(MEM64(this + 0x38));
            if (this.CollectCargoObjective == 0) goto L_20940CC;
            if (MEM64(this.CollectCargoObjective + 0x58) == 0) goto L_20940CC;
            if (MEM64(MEM64(this.CollectCargoObjective + 0x58) + 0x80) == 0) {
                x0 = MEM64(MEM64(this.CollectCargoObjective + 0x58) + 0x80);
                goto L_20940CC;
            }
            t4 = Pixelfactor.IP.Engine.Cargo.get_Volume(MEM64(MEM64(this.CollectCargoObjective + 0x58) + 0x80));
            if ((t3 / t4) != 0) goto L_20940BC;
            goto L_20940AC;
            L_20940A4:
            L_20940AC:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(this, 0); // tail call
            return;
            L_20940BC:
            return;
            L_20940CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20941AC Offset: 0x20941AC
        protected override void resetTargetPosition()
        {
            if ((*(0x3B0B86D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20941D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B86D) = 1;
            L_20941D8:
            if (this.CollectCargoObjective == 0) goto L_2094260;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.CollectCargoObjective + 0x58);
                goto L_20941FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.CollectCargoObjective + 0x58);
            L_20941FC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2094254;
            if (this.CollectCargoObjective == 0) {
                x0 = t1;
                goto L_2094260;
            }
            if (MEM64(this.CollectCargoObjective + 0x58) == 0) {
                x0 = t1;
                x2 = MEM64(this.CollectCargoObjective + 0x58);
                goto L_2094260;
            }
            if (MEM8(MEM64(this.CollectCargoObjective + 0x58) + 0x30) == 0) goto L_2094254;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                x2 = MEM64(this.CollectCargoObjective + 0x58);
                goto L_2094260;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToUnit(MEM64(this + 0x38), this, MEM64(this.CollectCargoObjective + 0x58));
            if (MEM64(this + 0x38) == 0) goto L_2094260;
            if (MEM64(MEM64(this + 0x38) + 0x190) == 0) goto L_2094260;
            MEM32(MEM64(MEM64(this + 0x38) + 0x190) + 0x18) = 0x42480000;
            L_2094254:
            return;
            L_2094260:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2094268 Offset: 0x2094268
        public override void OnCargoCollectedByShip(Unit collectingUnit, Cargo cargo)
        {
            if ((*(0x3B0B86E) & 1) != 0) {
                x1 = collectingUnit;
                x19 = this;
                x2 = cargo;
                x20 = cargo;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20942A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B86E) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20942A4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20942B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20942B4:
            t1 = UnityEngine.Object.op_Inequality(cargo, 0);
            if ((t1 & 1) == 0) goto L_2094324;
            if (cargo == 0) {
                x0 = t1;
                goto L_2094334;
            }
            if (this.CollectCargoObjective == 0) {
                x0 = t1;
                goto L_2094334;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(cargo + 0x40);
                x21 = MEM64(this.CollectCargoObjective + 0x58);
                goto L_20942EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(cargo + 0x40);
            x21 = MEM64(this.CollectCargoObjective + 0x58);
            L_20942EC:
            t2 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t2 & 1) == 0) goto L_2094324;
            goto MEM64(MEM64(this) + 0x258); // indirect jump / switch
            L_2094324:
            return;
            L_2094334:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209433C Offset: 0x209433C
        public override float ScoreCargoToCollect(NpcPilot aIUnitController, Unit cargoUnit, CargoClass cargoClass, int availableQuantity, CargoOwnership cargoOwnership)
        {
            if ((*(0x3B0B86F) & 1) != 0) {
                x0 = this;
                x1 = aIUnitController;
                x19 = cargoUnit;
                x2 = cargoUnit;
                x20 = this;
                x3 = cargoClass;
                x4 = availableQuantity;
                x5 = cargoOwnership;
                goto L_209436C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B86F) = 1;
            L_209436C:
            if (this.CollectCargoObjective == 0) goto L_20943C4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.CollectCargoObjective + 0x58);
                goto L_2094390;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.CollectCargoObjective + 0x58);
            L_2094390:
            t1 = UnityEngine.Object.op_Inequality(cargoUnit, x20);
            return t1;
            L_20943C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20943C8 Offset: 0x20943C8
        public override FleetOrderCloakPreference GetCloakPreference()
        {
            if ((*(0x3B0B870) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20943F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B870) = 1;
            L_20943F4:
            if (this.CollectCargoObjective == 0) goto L_2094488;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.CollectCargoObjective + 0x58);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2094418;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.CollectCargoObjective + 0x58);
            x21 = &slot(typeof(UnityEngine.Object));
            L_2094418:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2094478;
            if (this.CollectCargoObjective == 0) {
                x0 = t1;
                goto L_2094488;
            }
            if (MEM64(this.CollectCargoObjective + 0x58) == 0) {
                x0 = t1;
                goto L_2094488;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_2094488;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(this.CollectCargoObjective + 0x58) + 0x20);
                x20 = MEM64(MEM64(this + 0x38) + 0x20);
                goto L_209445C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(this.CollectCargoObjective + 0x58) + 0x20);
            x20 = MEM64(MEM64(this + 0x38) + 0x20);
            L_209445C:
            t2 = UnityEngine.Object.op_Inequality(x19, x20);
            if ((t2 & 1) == 0) goto L_2094478;
            x0 = 0;
            goto L_209447C;
            L_2094478:
            x0 = 1;
            L_209447C:
            return x0;
            L_2094488:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209448C Offset: 0x209448C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
