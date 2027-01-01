// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1887
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveExploreSectorOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        public ExploreSectorOrder ExploreSectorOrder; // 0x50
        private Nullable<Vector3> currentTargetSectorPosition; // 0x58
        private const float cellSize = 1000;
        private Queue<Vector3> sectorPositionsToExplore; // 0x68
        private static HashSet<int> cellsAdded; // 0x0

        // ---- Methods ----

        // RVA: 0x2095998 Offset: 0x2095998
        public Queue<Vector3> get_SectorPositionsToExplore()
        {
            return this.sectorPositionsToExplore;
        }

        // RVA: 0x20959A0 Offset: 0x20959A0
        protected override void onInit()
        {
        }

        // RVA: 0x20959A4 Offset: 0x20959A4
        private void QueueCellsToExplore()
        {
            if ((*(0x3B0B881) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreSectorOrder));
                goto L_2095A28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreSectorOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Vector3>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Vector3>.Enqueue()));
            *(0x3B0B881) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreSectorOrder));
            L_2095A28:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2095A3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2095A3C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_2095C30;
            }
            System.Collections.Generic.HashSet<int>.Clear(MEM64(MEM64(x0 + 0xB8)));
            if (this.sectorPositionsToExplore == 0) {
                x0 = this.sectorPositionsToExplore;
                goto L_2095C30;
            }
            System.Collections.Generic.Queue<Vector3>.Clear(this.sectorPositionsToExplore);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2095A88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2095A88:
            if (*(0x3B07B16) != 0) goto L_2095AA8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2095AA8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2095ABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2095ABC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2095C30;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2095C30;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) == 0) goto L_2095C30;
            if (this.ExploreSectorOrder == 0) goto L_2095C30;
            if (((((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000) == 0x7f800000 ? -0x80000000 : ((int)(((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000)))) * (((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000) == 0x7f800000 ? -0x80000000 : ((int)(((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000))))) < 1) goto L_2095C0C;
            if (((MEM32(this.ExploreSectorOrder + 0x60) * (float)(((((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000) == 0x7f800000 ? -0x80000000 : ((int)(((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000)))) * (((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000) == 0x7f800000 ? -0x80000000 : ((int)(((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000))))))) == 0x7f800000 ? -0x80000000 : ((int)((MEM32(this.ExploreSectorOrder + 0x60) * (float)(((((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000) == 0x7f800000 ? -0x80000000 : ((int)(((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000)))) * (((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000) == 0x7f800000 ? -0x80000000 : ((int)(((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000)))))))))) < 1) goto L_2095C0C;
            f8 = ((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / (float)((((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000) == 0x7f800000 ? -0x80000000 : ((int)(((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000))))));
            f9 = ((((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / (float)((((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000) == 0x7f800000 ? -0x80000000 : ((int)(((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000)))))) * ?) - MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C));
            x20 = (((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000) == 0x7f800000 ? -0x80000000 : ((int)(((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000))));
            x24 = ((((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000) == 0x7f800000 ? -0x80000000 : ((int)(((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000)))) * (((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000) == 0x7f800000 ? -0x80000000 : ((int)(((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000)))));
            x25 = ((MEM32(this.ExploreSectorOrder + 0x60) * (float)(((((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000) == 0x7f800000 ? -0x80000000 : ((int)(((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000)))) * (((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000) == 0x7f800000 ? -0x80000000 : ((int)(((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000))))))) == 0x7f800000 ? -0x80000000 : ((int)((MEM32(this.ExploreSectorOrder + 0x60) * (float)(((((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000) == 0x7f800000 ? -0x80000000 : ((int)(((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000)))) * (((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000) == 0x7f800000 ? -0x80000000 : ((int)(((MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C) + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x1C)) / 0x447a0000))))))))));
            x26 = 0;
            x27 = &slot(methodof(System.Collections.Generic.HashSet<int>.Add()));
            x28 = &slot(methodof(System.Collections.Generic.Queue<Vector3>.Enqueue()));
            L_2095B6C:
            t1 = UnityEngine.Random.Range(0, x20);
            t2 = UnityEngine.Random.Range(0, x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t1;
                x22 = t2;
                x8 = MEM64(x23);
                goto L_2095BAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t1;
            x22 = t2;
            x8 = MEM64(x23);
            L_2095BAC:
            if (MEM64(MEM64(x8 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x8 + 0xB8));
                goto L_2095C30;
            }
            t3 = System.Collections.Generic.HashSet<int>.Add(MEM64(MEM64(x8 + 0xB8)), (x21 + (x22 * x20)));
            if ((t3 & 1) == 0) goto L_2095BF8;
            if (this.sectorPositionsToExplore == 0) {
                x0 = this.sectorPositionsToExplore;
                goto L_2095C30;
            }
            System.Collections.Generic.Queue<Vector3>.Enqueue(this.sectorPositionsToExplore, MEM64(x28));
            x26 = (x26 + 1);
            L_2095BF8:
            if (x29 >= x24) goto L_2095C0C;
            if (x26 < x25) goto L_2095B6C;
            L_2095C0C:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreSectorOrder.OnFindNewExplorationCell(this); // tail call
            return;
            L_2095C30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2095CF0 Offset: 0x2095CF0
        protected override void onFleetReachedTarget()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreSectorOrder.OnFindNewExplorationCell(this); // tail call
            return;
        }

        // RVA: 0x2095C34 Offset: 0x2095C34
        private void OnFindNewExplorationCell()
        {
            if ((*(0x3B0B882) & 1) != 0) {
                x19 = this;
                goto L_2095C70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Vector3>.TryDequeue()));
            *(0x3B0B882) = 1;
            L_2095C70:
            local_18 = 0;
            local_10 = 0;
            if (this.sectorPositionsToExplore == 0) {
                x0 = this.sectorPositionsToExplore;
                goto L_2095CEC;
            }
            t1 = System.Collections.Generic.Queue<Vector3>.TryDequeue(this.sectorPositionsToExplore, (sp + 0x10));
            if ((t1 & 1) == 0) goto L_2095CC4;
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector3>.ctor(sp, methodof(System.Nullable<Vector3>..ctor()));
            this.currentTargetSectorPosition = 0;
            goto L_2095CDC;
            L_2095CC4:
            t2 = INDIRECT_CALL(MEM64(this.cellsAdded + 0x258))(this, 0, MEM64(this.cellsAdded + 0x260), x3, x4, x5, x6, x7);
            L_2095CDC:
            return;
            L_2095CEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2095CF4 Offset: 0x2095CF4
        protected override void resetTargetPosition()
        {
            if ((*(0x3B0B883) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2095D38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B883) = 1;
            L_2095D38:
            if (this.ExploreSectorOrder == 0) goto L_2095DC8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.ExploreSectorOrder + 0x58);
                goto L_2095D5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.ExploreSectorOrder + 0x58);
            L_2095D5C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2095DBC;
            if (this.currentTargetSectorPosition == 0) goto L_2095DBC;
            if (this.ExploreSectorOrder == 0) {
                x0 = (this + 0x58);
                goto L_2095DC8;
            }
            t2 = System.Nullable<Vector3>.get_Value((this + 0x58));
            if (MEM64(this + 0x38) == 0) {
                x0 = t2;
                goto L_2095DC8;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToSectorPosition(MEM64(this + 0x38), this, MEM64(this.ExploreSectorOrder + 0x58), 0); // tail call
            return;
            L_2095DBC:
            return;
            L_2095DC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2095DCC Offset: 0x2095DCC
        public override void OnFleetFailedToFindPathToTarget()
        {
            this.currentTargetSectorPosition = 0;
            MEM64(this + 0x60) = 0;
            return;
        }

        // RVA: 0x2095DD4 Offset: 0x2095DD4
        private void ClearExplorationTarget()
        {
            this.currentTargetSectorPosition = 0;
            MEM64(this + 0x60) = 0;
            return;
        }

        // RVA: 0x2095DDC Offset: 0x2095DDC
        public override float get_BaseTargetInterceptionScoreMultiplier()
        {
            return this;
        }

        // RVA: 0x2095DE8 Offset: 0x2095DE8
        public Nullable<Vector3> get_CurrentTargetSectorPosition()
        {
            return this.currentTargetSectorPosition;
        }

        // RVA: 0x2095DF4 Offset: 0x2095DF4
        public void set_CurrentTargetSectorPosition(Nullable<Vector3> value)
        {
            this.currentTargetSectorPosition = value;
            MEM64(this + 0x60) = x2;
            return;
        }

        // RVA: 0x2095DFC Offset: 0x2095DFC
        public void .ctor()
        {
            if ((*(0x3B0B884) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Queue<Vector3>));
                goto L_2095E3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<Vector3>));
            *(0x3B0B884) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Queue<Vector3>));
            L_2095E3C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2095E84;
            System.Collections.Generic.Queue<Vector3>.ctor(x0, 0x14);
            this.sectorPositionsToExplore = x0;
            IL2CPP_WRITE_BARRIER((this + 0x68), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2095E84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2095E88 Offset: 0x2095E88
        private static void .cctor()
        {
            if ((*(0x3B0B885) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.HashSet<int>));
                goto L_2095ED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreSectorOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.HashSet<int>));
            *(0x3B0B885) = 1;
            x20 = &slot(typeof(System.Collections.Generic.HashSet<int>));
            L_2095ED0:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2095F20;
            System.Collections.Generic.HashSet<int>.ctor(x0, 0x40);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreSectorOrder) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveExploreSectorOrder) + 0xB8), x0); // tail call
            return;
            L_2095F20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
