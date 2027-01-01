// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1901
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveRoamLocationsOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        public AutonomousRoamLocationsOrder AutonomousRoamLocationsObjective; // 0x50
        private Vector3 currentTargetSectorPosition; // 0x58
        private Sector currentTargetSector; // 0x68
        private float nextFindTargetTime; // 0x70

        // ---- Methods ----

        // RVA: 0x209C66C Offset: 0x209C66C
        protected override void onFleetReachedTarget()
        {
        }

        // RVA: 0x209C880 Offset: 0x209C880
        protected override void tick(float elapsedTime)
        {
        }

        // RVA: 0x209C884 Offset: 0x209C884
        private void FindTargetPeriodically()
        {
            if ((*(0x3B0B8D1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_209C8B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8D1) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_209C8B8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentTargetSector;
                goto L_209C8CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentTargetSector;
            L_209C8CC:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_209C910;
            t2 = UnityEngine.Time.get_time();
            if (t2 <= this.nextFindTargetTime) goto L_209C910;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveRoamLocationsOrder.FindNewTarget(this);
            t3 = UnityEngine.Time.get_time();
            this.nextFindTargetTime = (t3 + ?);
            L_209C910:
            return;
        }

        // RVA: 0x209C670 Offset: 0x209C670
        private void FindNewTarget()
        {
            if ((*(0x3B0B8D2) & 1) != 0) {
                x19 = this;
                goto L_209C6DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<SectorFinder.SectorResult>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.SectorResult>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorFinder));
            *(0x3B0B8D2) = 1;
            L_209C6DC:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209C87C;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.GetHomeSectorOrCurrent(MEM64(this + 0x38));
            t2 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetActualMaxJumpDist(this);
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), t2);
            if (MEM64(this + 0x38) == 0) goto L_209C87C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(MEM64(this + 0x38) + 0x148);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
                goto L_209C738;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SectorFinder));
            x20 = t1;
            x21 = MEM64(MEM64(this + 0x38) + 0x148);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
            L_209C738:
            Pixelfactor.IP.Engine.SectorFinder.FindNavigableDiscoveredSectorsWithinJumpDistanceOf(x20, 0, x21, 0);
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) {
                x0 = MEM64(x22);
                goto L_209C87C;
            }
            if (MEM32(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x18) < 1) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_209C7AC;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x20 = &slot(typeof(UnityEngine.Object));
                x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<SectorFinder.SectorResult>()));
                goto L_209C78C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x20 = &slot(typeof(UnityEngine.Object));
            x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<SectorFinder.SectorResult>()));
            L_209C78C:
            t3 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<SectorFinder.SectorResult>(MEM64(MEM64(x0 + 0xB8)));
            this.currentTargetSector = t3;
            x0 = (this + 0x68);
            x1 = t3;
            goto L_209C7B8;
            L_209C7AC:
            this.currentTargetSector = 0;
            x0 = (this + 0x68);
            x1 = 0;
            L_209C7B8:
            IL2CPP_WRITE_BARRIER(x0, x1);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentTargetSector;
                goto L_209C7D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentTargetSector;
            L_209C7D0:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_209C86C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = this.currentTargetSector;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_209C800;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = this.currentTargetSector;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_209C800:
            if (*(0x3B07B16) != 0) goto L_209C820;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_209C820:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_209C834;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_209C834:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_209C87C;
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSafeDeploymentSectorPosition(x20, MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4), 0, x3, x4);
            this.currentTargetSectorPosition = f0;
            MEM64(this + 0x60) = f1;
            MEM32(this + 0x60) = f2;
            L_209C86C:
            return;
            L_209C87C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209C91C Offset: 0x209C91C
        protected override void resetTargetPosition()
        {
            if ((*(0x3B0B8D3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_209C950;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8D3) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_209C950:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.currentTargetSector;
                goto L_209C964;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.currentTargetSector;
            L_209C964:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_209C9A0;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209C9AC;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToSectorPosition(MEM64(this + 0x38), this, this.currentTargetSector, 0); // tail call
            return;
            L_209C9A0:
            return;
            L_209C9AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209C9B0 Offset: 0x209C9B0
        public override void OnFleetFailedToFindPathToTarget()
        {
            this.currentTargetSector = 0;
            IL2CPP_WRITE_BARRIER((this + 0x68), 0); // tail call
            return;
        }

        // RVA: 0x209C9BC Offset: 0x209C9BC
        public Vector3 get_CurrentTargetSectorPosition()
        {
            return this;
        }

        // RVA: 0x209C9C8 Offset: 0x209C9C8
        public void set_CurrentTargetSectorPosition(Vector3 value)
        {
            this.currentTargetSectorPosition = f0;
            MEM64(this + 0x60) = f1;
            MEM32(this + 0x60) = f2;
            return;
        }

        // RVA: 0x209C9D4 Offset: 0x209C9D4
        public Sector get_CurrentTargetSector()
        {
            return this.currentTargetSector;
        }

        // RVA: 0x209C9DC Offset: 0x209C9DC
        public void set_CurrentTargetSector(Sector value)
        {
            this.currentTargetSector = value;
            IL2CPP_WRITE_BARRIER((this + 0x68), value); // tail call
            return;
        }

        // RVA: 0x209C9E4 Offset: 0x209C9E4
        public void .ctor()
        {
            if (*(0x3B0666F) != 0) {
                x19 = this;
                goto L_209CA10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_209CA10:
            this.currentTargetSectorPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x60) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
