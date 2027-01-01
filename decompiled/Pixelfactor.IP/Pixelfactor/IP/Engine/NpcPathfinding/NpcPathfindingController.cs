// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.NpcPathfinding
// TypeDefIndex: 1748
// ============================================================================
namespace Pixelfactor.IP.Engine.NpcPathfinding
{
    public class NpcPathfindingController : MonoBehaviour
    {
        // ---- Fields ----
        public float PathfindBaseMoveCost; // 0x18
        public float PathfindDirectionChangeCost; // 0x1C
        public float PathfindWrongDirectionCost; // 0x20
        public float PathfindBlockedCost; // 0x24
        public float BlockingUnitEdgeCost; // 0x28
        public NpcPathfinder NpcPathfinder; // 0x30
        public int CellSize; // 0x38
        public int CellsAcross; // 0x3C
        private NpcPathfindingController.CellInfo[] cells; // 0x40
        private Vector3 gridBottomLeftSectorPosition; // 0x48
        private Vector3 gridSize; // 0x54
        private Vector3 gridSizeOverTwo; // 0x60
        private Vector3 cellSizeOverTwo; // 0x6C
        private Collider[] colliderCache; // 0x78
        public int MaxColliders; // 0x80

        // ---- Methods ----

        // RVA: 0x206E3A0 Offset: 0x206E3A0
        public void Init()
        {
            if ((*(0x3B0B6CB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Collider[]));
                x21 = &slot(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfindingController.CellInfo[]));
                goto L_206E3EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfindingController.CellInfo[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Collider[]));
            *(0x3B0B6CB) = 1;
            x20 = &slot(typeof(UnityEngine.Collider[]));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfindingController.CellInfo[]));
            L_206E3EC:
            il2cpp_helper_0xB0E9F0(MEM64(x21));
            this.cells = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            MEM32(this + 0x58) = 0;
            MEM32(this + 0x70) = 0;
            MEM32(this + 0x64) = 0;
            this.gridSize = (float)((this.CellsAcross * this.CellSize));
            MEM32(this + 0x74) = ((float)(this.CellSize) * ?);
            MEM64(this + 0x68) = ((float)((this.CellsAcross * this.CellSize)) * ?);
            MEM64(this + 0x70) = ((float)(this.CellSize) * ?);
            MEM64(this + 0x5C) = (float)((this.CellsAcross * this.CellSize));
            MEM64(this + 0x64) = ((float)((this.CellsAcross * this.CellSize)) * ?);
            il2cpp_helper_0xB0E9F0(MEM64(x20));
            this.colliderCache = x0;
            IL2CPP_WRITE_BARRIER((this + 0x78), x0); // tail call
            return;
        }

        // RVA: 0x206DB60 Offset: 0x206DB60
        public Vector3 GetCellCenterSectorPosition(int x, int z)
        {
            return this;
        }

        // RVA: 0x206E46C Offset: 0x206E46C
        public Vector3 GetCellBottomLeftSectorPosition(int x, int z)
        {
            return this;
        }

        // RVA: 0x206E49C Offset: 0x206E49C
        public void Rebuild()
        {
            if ((*(0x3B0B6CC) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0b000;
                goto L_206E4FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6CC) = 1;
            x20 = 0x3b0b000;
            L_206E4FC:
            local_90 = 0;
            local_70 = f0;
            local_78 = f0;
            if (this.CellsAcross < 1) goto L_206E638;
            x20 = ((sp + 0x70) + 0x18);
            x21 = &slot(typeof(UnityEngine.Vector3));
            x22 = 0;
            x23 = 0x28;
            x24 = 1;
            x25 = 0x3b06000;
            x8 = this.CellsAcross;
            L_206E534:
            if (x8 < 1) goto L_206E62C;
            x26 = 0;
            L_206E540:
            if (this.cells == 0) goto L_206E924;
            if ((x22 + (x8 * x26)) >= MEM32(this.cells + 0x18)) goto L_206E928;
            local_90 = MEM64((this.cells + ((int)((x22 + (x8 * x26))) * x23)) + 0x40);
            local_70 = MEM64((this.cells + ((int)((x22 + (x8 * x26))) * x23)) + 0x20);
            local_78 = MEM64((this.cells + ((int)((x22 + (x8 * x26))) * x23)) + 0x28);
            local_90 = 0;
            local_94 = x24;
            local_88 = 0;
            IL2CPP_WRITE_BARRIER(x20, 0);
            local_70 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x70), 0);
            if (MEM8(x25 + 0x66F) != 0) {
                x27 = (int)((x22 + (x8 * x26)));
                x28 = (x22 + (x8 * x26));
                goto L_206E5AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x25 + 0x66F) = x24;
            x27 = (int)((x22 + (x8 * x26)));
            x28 = (x22 + (x8 * x26));
            L_206E5AC:
            local_78 = MEM64(MEM64(MEM64(x21) + 0xB8));
            local_80 = MEM32(MEM64(MEM64(x21) + 0xB8) + 0x8);
            local_60 = 0;
            local_40 = 0;
            local_48 = MEM64(MEM64(MEM64(x21) + 0xB8));
            if (this.cells == 0) goto L_206E924;
            local_10 = 0;
            local_18 = MEM64(MEM64(MEM64(x21) + 0xB8));
            local_30 = 0;
            if (x28 >= MEM32(this.cells + 0x18)) goto L_206E928;
            MEM64((this.cells + (x27 * x23)) + 0x40) = 0;
            MEM64((this.cells + (x27 * x23)) + 0x20) = 0;
            MEM64((this.cells + (x27 * x23)) + 0x28) = MEM64(MEM64(MEM64(x21) + 0xB8));
            IL2CPP_WRITE_BARRIER(((this.cells + (x27 * x23)) + 0x20), 0);
            if ((x26 + 1) < this.CellsAcross) {
                x26 = (x26 + 1);
                x8 = this.CellsAcross;
                goto L_206E540;
            }
            x8 = this.CellsAcross;
            L_206E62C:
            if ((x22 + 1) < x8) {
                x22 = (x22 + 1);
                goto L_206E534;
            }
            L_206E638:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_206E650;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_206E650:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_206E670;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_206E670:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_206E684;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_206E684:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_206E924;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_206E6AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_206E6AC:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_206E8FC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_206E6D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_206E6D8:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_206E6F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_206E6F8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_206E70C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_206E70C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_206E924;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_206E924;
            }
            t2 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t2 == 0) {
                x0 = t2;
                goto L_206E924;
            }
            UnityEngine.Transform.get_position(t2);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.CellSize;
                x25 = ((f0 / (float)(this.CellSize)) == 0x7f800000 ? -0x80000000 : ((int)((f0 / (float)(this.CellSize)))));
                x26 = ((f2 / (float)(this.CellSize)) == 0x7f800000 ? -0x80000000 : ((int)((f2 / (float)(this.CellSize)))));
                goto L_206E778;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.CellSize;
            x25 = ((f0 / (float)(this.CellSize)) == 0x7f800000 ? -0x80000000 : ((int)((f0 / (float)(this.CellSize)))));
            x26 = ((f2 / (float)(this.CellSize)) == 0x7f800000 ? -0x80000000 : ((int)((f2 / (float)(this.CellSize)))));
            L_206E778:
            if (MEM8(x24 + 0x7FB) != 0) goto L_206E794;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_206E794:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_206E7A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_206E7A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_206E924;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_206E924;
            }
            Pixelfactor.IP.Engine.Sector.ToLocalPosition(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8), 0);
            this.gridBottomLeftSectorPosition = (f1 - this.gridSizeOverTwo);
            MEM32(this + 0x50) = (f2 - MEM32(this + 0x68));
            if (*(0x3B067AA) != 0) {
                f10 = MEM32(this + 0x5C);
                f11 = this.gridSize;
                f8 = (float)((x25 * x20));
                f9 = (float)((x26 * x20));
                goto L_206E824;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067AA) = 1;
            f10 = MEM32(this + 0x5C);
            f11 = this.gridSize;
            f8 = (float)((x25 * x20));
            f9 = (float)((x26 * x20));
            L_206E824:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_206E83C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_206E83C:
            if (MEM8(x22 + 0xB16) != 0) {
                x20 = this.colliderCache;
                goto L_206E85C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            x20 = this.colliderCache;
            L_206E85C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_206E870;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_206E870:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_206E924;
            t3 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4));
            t4 = UnityEngine.Physics.OverlapSphereNonAlloc(x20, t3, 1, 0, x4);
            if (t4 < 1) goto L_206E8FC;
            x0 = t4;
            x20 = 0;
            x21 = t4;
            L_206E8CC:
            if (this.colliderCache == 0) goto L_206E924;
            if (x20 >= MEM32(this.colliderCache + 0x18)) goto L_206E928;
            Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfindingController.ApplyColliderToGrid(this, MEM64((this.colliderCache + x20) + 0x20));
            if (x21 != (x20 + 1)) {
                x20 = (x20 + 1);
                goto L_206E8CC;
            }
            L_206E8FC:
            return;
            L_206E924:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_206E928:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x206E92C Offset: 0x206E92C
        public void ApplyColliderToGrid(Collider collider)
        {
            if ((*(0x3B0B6CD) & 1) != 0) {
                x0 = this;
                x1 = collider;
                x19 = this;
                x22 = collider;
                goto L_206E998;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B6CD) = 1;
            L_206E998:
            local_d8 = 0;
            local_e0 = 0;
            local_c8 = 0;
            local_d0 = 0;
            local_f8 = 0;
            local_c0 = 0;
            local_a0 = f0;
            local_a8 = f0;
            if (collider == 0) goto L_206ED68;
            t1 = UnityEngine.Component.GetComponent<object>(collider);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_206E9E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_206E9E8:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) != 0) goto L_206ED38;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_206EA14;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_206EA14:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x20);
            local_28 = t3;
            if (x20 == 0) {
                x0 = t3;
                goto L_206ED68;
            }
            if (MEM64(x20 + 0xE0) == 0) {
                x0 = MEM64(x20 + 0xE0);
                goto L_206ED68;
            }
            Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(x20 + 0xE0));
            UnityEngine.Collider.get_bounds(collider);
            local_d0 = local_70;
            local_e0 = local_80;
            t4 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x178))(x20, MEM64(MEM64(x20) + 0x180), x2, x3, x4, x5, x6, x7);
            UnityEngine.Bounds.get_min((sp + 0xd0));
            Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfindingController.GetCellIndicesFromWorldPosition(this, (sp + 0xfc), (sp + 0xf8), x3);
            UnityEngine.Bounds.get_max((sp + 0xd0));
            Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfindingController.GetCellIndicesFromWorldPosition(this, (sp + 0xcc), (sp + 0xc8), x3);
            local_14 = local_cc;
            local_18 = local_fc;
            local_1c = (local_cc + 1);
            if ((local_fc - 1) > (local_cc + 1)) goto L_206ED38;
            local_38 = (t4 ^ 1);
            local_20 = ((sp + 0xa0) + 0x18);
            local_34 = (x27 - 1);
            local_3c = 0;
            f10 = 0;
            f11 = *(0x2B42E14);
            f12 = ?;
            f8 = ?;
            f9 = ?;
            x21 = t4;
            x23 = 0x28;
            x24 = 1;
            x28 = (local_fc - 1);
            L_206EB0C:
            if ((x27 - 1) > x24) goto L_206ED28;
            L_206EB34:
            if (x28 < 1) goto L_206ED1C;
            if (x25 >= this.CellsAcross) goto L_206ED1C;
            if (((x25 >> 31) & 1) != 0) goto L_206ED1C;
            if (x28 >= this.CellsAcross) goto L_206ED1C;
            if (this.cells == 0) goto L_206ED68;
            if ((x28 + (this.CellsAcross * x25)) >= MEM32(this.cells + 0x18)) goto L_206ED6C;
            if ((MEM8((x28 + (this.CellsAcross * x25)) + 0x44) & 1) == 0) goto L_206ED1C;
            if (((x29 | (x25 < x27 ? 1 : 0)) & 1) != 0) {
                f14 = MEM32((x28 + (this.CellsAcross * x25)) + 0x40);
                x8 = (x29 | (x25 < x27 ? 1 : 0));
                goto L_206EBA4;
            }
            if (x25 > 0) {
                f14 = MEM32((x28 + (this.CellsAcross * x25)) + 0x40);
                x8 = 0;
                goto L_206EBA4;
            }
            if ((x21 & 1) == 0) {
                f13 = f8;
                f14 = MEM32((x28 + (this.CellsAcross * x25)) + 0x40);
                x26 = (t4 ^ 1);
                goto L_206EBB0;
            }
            f13 = f8;
            f14 = MEM32((x28 + (this.CellsAcross * x25)) + 0x40);
            x26 = (t4 ^ 1);
            x8 = 0;
            goto L_206EBE0;
            L_206EBA4:
            if ((x21 & 1) != 0) {
                f13 = this.BlockingUnitEdgeCost;
                x26 = 1;
                goto L_206EBE0;
            }
            f13 = this.BlockingUnitEdgeCost;
            x26 = 1;
            L_206EBB0:
            if (MEM64(x20 + 0xE0) == 0) {
                x0 = MEM64(x20 + 0xE0);
                goto L_206ED68;
            }
            t5 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(x20 + 0xE0));
            f13 = (f13 * ((max(((t5 / f9) >= 0 ? min((t5 / f9), f8) : f10), f10) * f11) + f12));
            L_206EBE0:
            if (f13 > f14) goto L_206EBF0;
            if (((x26 ^ 1) & 1) == 0) goto L_206ED1C;
            L_206EBF0:
            local_c0 = 0;
            local_a0 = ((max(((t5 / f9) >= 0 ? min((t5 / f9), f8) : f10), f10) * f11) + f12);
            local_a8 = ((max(((t5 / f9) >= 0 ? min((t5 / f9), f8) : f10), f10) * f11) + f12);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = this.cells;
                x22 = this.CellsAcross;
                x23 = x21;
                goto L_206EC20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = this.cells;
            x22 = this.CellsAcross;
            x23 = x21;
            L_206EC20:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_206EC4C;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x208))(x20, MEM64(MEM64(x20) + 0x210), x2, x3, x4, x5, x6, x7);
            x0 = t7;
            goto L_206EC88;
            L_206EC4C:
            if (*(0x3B0666F) != 0) goto L_206EC70;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_206EC70:
            f0 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f1 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            f2 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            L_206EC88:
            local_a8 = f0;
            local_b0 = f1;
            local_b0 = f2;
            local_a0 = x20;
            IL2CPP_WRITE_BARRIER((sp + 0xa0), x20);
            local_b8 = t3;
            IL2CPP_WRITE_BARRIER(((sp + 0xa0) + 0x18), t3);
            local_c0 = f13;
            local_c4 = (x26 & 1);
            local_70 = x20;
            local_78 = f0;
            local_90 = f13;
            if (x21 == 0) goto L_206ED68;
            local_40 = x20;
            local_48 = f0;
            local_60 = f13;
            if ((x28 + (x22 * x25)) >= MEM32(x21 + 0x18)) goto L_206ED6C;
            MEM64((x21 + ((int)((x28 + (x22 * x25))) * 0x28)) + 0x40) = f13;
            MEM64((x21 + ((int)((x28 + (x22 * x25))) * 0x28)) + 0x20) = x20;
            MEM64((x21 + ((int)((x28 + (x22 * x25))) * 0x28)) + 0x28) = f0;
            IL2CPP_WRITE_BARRIER(((x21 + ((int)((x28 + (x22 * x25))) * 0x28)) + 0x20), 0);
            x21 = x23;
            x23 = 0x28;
            L_206ED1C:
            if ((x25 + 1) <= x24) {
                x25 = (x25 + 1);
                goto L_206EB34;
            }
            L_206ED28:
            if ((x28 + 1) <= (local_cc + 1)) {
                x28 = (x28 + 1);
                goto L_206EB0C;
            }
            L_206ED38:
            return;
            L_206ED68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_206ED6C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x206DE1C Offset: 0x206DE1C
        public bool IsCellPassable(int sx, int sz)
        {
            if (((sx >> 31) & 1) != 0) goto L_206DE60;
            if (this.CellsAcross <= sx) goto L_206DE60;
            if (((sz >> 31) & 1) != 0) {
                x0 = 1;
                goto L_206DE64;
            }
            if (this.CellsAcross <= sz) {
                x0 = 1;
                goto L_206DE64;
            }
            t1 = Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfindingController.GetCellInfo(this, sx, sz);
            x0 = (local_2c & 1);
            goto L_206DE64;
            L_206DE60:
            x0 = 1;
            L_206DE64:
            return x0;
        }

        // RVA: 0x206EEE8 Offset: 0x206EEE8
        public bool IsCellBlocked(int sx, int sz, Unit ourUnit)
        {
            if ((*(0x3B0B6CE) & 1) != 0) {
                x19 = ourUnit;
                x20 = sz;
                x21 = sx;
                x22 = this;
                x3 = ourUnit;
                goto L_206EF28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6CE) = 1;
            L_206EF28:
            if (((sx >> 31) & 1) != 0) goto L_206EFCC;
            if (this.CellsAcross <= sx) goto L_206EFCC;
            if (((sz >> 31) & 1) != 0) {
                x0 = 0;
                goto L_206EFD0;
            }
            if (this.CellsAcross <= sz) {
                x0 = 0;
                goto L_206EFD0;
            }
            Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfindingController.GetCellInfo(this, sx, sz);
            if ((local_2c & 1) != 0) goto L_206EF6C;
            x0 = 1;
            goto L_206EFD0;
            L_206EF6C:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_206EF88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = &slot(typeof(UnityEngine.Object));
            L_206EF88:
            t1 = UnityEngine.Object.op_Inequality(sz, 0);
            if ((t1 & 1) == 0) goto L_206EFCC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_206EFAC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_206EFAC:
            return UnityEngine.Object.op_Inequality(sz, ourUnit); // tail call
            L_206EFCC:
            x0 = 0;
            L_206EFD0:
            return x0;
        }

        // RVA: 0x206DB54 Offset: 0x206DB54
        public int GetCellIndex(int x, int z)
        {
            return (x + (this.CellsAcross * z));
        }

        // RVA: 0x206ED70 Offset: 0x206ED70
        public void GetCellIndicesFromWorldPosition(Vector3 position, out int x, out int z)
        {
            if ((*(0x3B0B6CF) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = position;
                x19 = x;
                x2 = x;
                x20 = position;
                x21 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x3 = z;
                goto L_206EDC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B6CF) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_206EDC4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_206EDD4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_206EDD4:
            if (*(0x3B067FB) != 0) goto L_206EDF4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_206EDF4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_206EE08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_206EE08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_206EE9C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_206EE9C;
            }
            Pixelfactor.IP.Engine.Sector.ToLocalPosition(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8), 0);
            MEM32(position) = (((f0 - this.gridBottomLeftSectorPosition) / (float)(this.CellSize)) == 0x7f800000 ? -0x80000000 : ((int)(((f0 - this.gridBottomLeftSectorPosition) / (float)(this.CellSize)))));
            MEM32(x) = (((f2 - MEM32(this + 0x50)) / (float)(this.CellSize)) == 0x7f800000 ? -0x80000000 : ((int)(((f2 - MEM32(this + 0x50)) / (float)(this.CellSize)))));
            return;
            L_206EE9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206C4B0 Offset: 0x206C4B0
        public void GetCellIndicesFromSectorPosition(Vector3 sectorPosition, out int x, out int z)
        {
            MEM32(sectorPosition) = (((f0 - this.gridBottomLeftSectorPosition) / (float)(this.CellSize)) == 0x7f800000 ? -0x80000000 : ((int)(((f0 - this.gridBottomLeftSectorPosition) / (float)(this.CellSize)))));
            MEM32(x) = (((f2 - MEM32(this + 0x50)) / (float)(this.CellSize)) == 0x7f800000 ? -0x80000000 : ((int)(((f2 - MEM32(this + 0x50)) / (float)(this.CellSize)))));
            return;
        }

        // RVA: 0x206EFE4 Offset: 0x206EFE4
        public Nullable<int> GetCellIndexFromWorldPosition(Vector3 position)
        {
            if ((*(0x3B0B6D0) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = position;
                x19 = this;
                goto L_206F028;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0B6D0) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_206F028:
            local_0 = 0;
            Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfindingController.GetCellIndicesFromWorldPosition(this, (sp + 4), sp, x3);
            if (((local_4 >> 31) & 1) != 0) goto L_206F090;
            if (this.CellsAcross <= local_4) goto L_206F090;
            if (((0 >> 31) & 1) != 0) goto L_206F090;
            if (this.CellsAcross <= 0) goto L_206F090;
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), (local_4 + (this.CellsAcross * 0)));
            x0 = 0;
            goto L_206F098;
            L_206F090:
            local_8 = 0;
            x0 = 0;
            L_206F098:
            return x0;
        }

        // RVA: 0x206EEA0 Offset: 0x206EEA0
        public NpcPathfindingController.CellInfo GetCellInfo(int cellX, int cellZ)
        {
            if (this.cells == 0) {
                x0 = this;
                x1 = cellX;
                x2 = cellZ;
                goto L_206EEE0;
            }
            if ((cellX + (this.CellsAcross * cellZ)) >= MEM32(this.cells + 0x18)) goto L_206EEE4;
            MEM64(x8 + 0x20) = MEM64(this.cells + 0x40);
            MEM64(x8) = MEM64(this.cells + 0x20);
            MEM64(x8 + 0x8) = MEM64(this.cells + 0x28);
            return this;
            L_206EEE0:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_206EEE4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x206C878 Offset: 0x206C878
        public float GetCost(Unit unit, Fleet fleet, int newCellX, int newCellZ, Vector3 directionOfTravel)
        {
            if ((*(0x3B0B6D1) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f9 = f2;
                x0 = this;
                x19 = fleet;
                x20 = unit;
                x21 = newCellZ;
                x22 = newCellX;
                x23 = this;
                x3 = newCellX;
                x4 = newCellZ;
                x5 = directionOfTravel;
                goto L_206C8DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6D1) = 1;
            f10 = f1;
            f11 = f0;
            f9 = f2;
            L_206C8DC:
            if (((newCellX >> 31) & 1) != 0) {
                f8 = 0;
                goto L_206CB3C;
            }
            if (this.CellsAcross <= newCellX) {
                f8 = 0;
                goto L_206CB3C;
            }
            if (((newCellZ >> 31) & 1) != 0) {
                f8 = 0;
                goto L_206CB3C;
            }
            if (this.CellsAcross <= newCellZ) {
                f8 = 0;
                goto L_206CB3C;
            }
            t1 = Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfindingController.GetCellInfo(this, newCellX, newCellZ);
            if ((local_2c & 1) != 0) {
                f8 = 0;
                goto L_206C920;
            }
            f8 = ?;
            x0 = t1;
            goto L_206CB3C;
            L_206C920:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_206C94C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = &slot(typeof(UnityEngine.Object));
            L_206C94C:
            t2 = UnityEngine.Object.op_Inequality(newCellX, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_206CB3C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_206C970;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_206C970:
            t3 = UnityEngine.Object.op_Inequality(unit, newCellX);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_206CB3C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_206C994;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_206C994:
            t4 = UnityEngine.Object.op_Inequality(fleet, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_206C9F4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_206C9B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_206C9B8:
            t5 = UnityEngine.Object.op_Equality(newCellZ, fleet);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_206C9F4;
            }
            if (fleet == 0) {
                x0 = t5;
                goto L_206CB68;
            }
            f8 = (MEM32(fleet + 0x150) <= ? ? (f12 * *(0x2ADDD88)) : 0);
            x0 = t5;
            goto L_206CB3C;
            L_206C9F4:
            if (*(0x3B0666F) != 0) {
                x19 = 0x3b06000;
                goto L_206CA14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x19 = 0x3b06000;
            L_206CA14:
            if ((((f14 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8)) * (f14 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8))) + (((f13 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8))) * (f13 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8)))) + ((f15 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4)) * (f15 - MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4))))) < 0) goto L_206CB38;
            if (*(0x3B0670F) != 0) {
                x20 = &slot(typeof(UnityEngine.Vector3));
                goto L_206CA7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            x20 = &slot(typeof(UnityEngine.Vector3));
            L_206CA7C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_206CA94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_206CA94:
            if (sqrt(((f14 * f14) + ((f13 * f13) + (f15 * f15)))) <= *(0x2ADDC54)) goto L_206CACC;
            f0 = (f14 / sqrt(((f14 * f14) + ((f13 * f13) + (f15 * f15)))));
            f1 = (f13 / sqrt(((f14 * f14) + ((f13 * f13) + (f15 * f15)))));
            f2 = (f15 / sqrt(((f14 * f14) + ((f13 * f13) + (f15 * f15)))));
            goto L_206CAF8;
            L_206CACC:
            if (MEM8(x19 + 0x66F) != 0) goto L_206CAE8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x19 + 0x66F) = 1;
            L_206CAE8:
            f0 = MEM32(MEM64(MEM64(x20) + 0xB8) + 0x8);
            f1 = MEM32(MEM64(MEM64(x20) + 0xB8));
            f2 = MEM32(MEM64(MEM64(x20) + 0xB8) + 0x4);
            L_206CAF8:
            if (abs(((f9 * f0) + ((f11 * f1) + (f10 * f2)))) < 0) goto L_206CB3C;
            if (((f9 * f0) + ((f11 * f1) + (f10 * f2))) <= *(0x2B42320)) goto L_206CB38;
            f8 = (f12 * *(0x2ADDD84));
            goto L_206CB3C;
            L_206CB38:
            f8 = f12;
            L_206CB3C:
            return x0;
            L_206CB68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206F0B0 Offset: 0x206F0B0
        public bool IsCellBlocked(ref NpcPathfindingController.CellInfo cellInfo)
        {
            if ((*(0x3B0B6D2) & 1) != 0) {
                x1 = cellInfo;
                x19 = cellInfo;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_206F0E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6D2) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_206F0E4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(cellInfo);
                goto L_206F0F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(cellInfo);
            L_206F0F8:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x206C508 Offset: 0x206C508
        public bool IsCellIndexInGrid(int x, int z)
        {
            if (((x >> 31) & 1) != 0) goto L_206C530;
            if (this.CellsAcross <= x) goto L_206C530;
            return ((z >= 0 ? 1 : 0) & (this.CellsAcross > z ? 1 : 0));
            L_206C530:
            return 0;
        }

        // RVA: 0x206C824 Offset: 0x206C824
        public void ClampCellIndices(int x, int z, out int resultX, out int resultZ)
        {
            MEM32(resultX) = x;
            MEM32(resultZ) = z;
            if (((MEM32(resultX) >> 31) & 1) == 0) {
                x0 = this;
                x3 = resultX;
                x4 = resultZ;
                x8 = MEM32(resultX);
                goto L_206C83C;
            }
            MEM32(resultX) = 0;
            x8 = 0;
            L_206C83C:
            if (x8 < this.CellsAcross) goto L_206C850;
            MEM32(resultX) = (this.CellsAcross - 1);
            L_206C850:
            if (((MEM32(resultZ) >> 31) & 1) == 0) {
                x8 = MEM32(resultZ);
                goto L_206C860;
            }
            MEM32(resultZ) = 0;
            x8 = 0;
            L_206C860:
            if (x8 < this.CellsAcross) goto L_206C874;
            MEM32(resultZ) = (this.CellsAcross - 1);
            L_206C874:
            return;
        }

        // RVA: 0x206C538 Offset: 0x206C538
        public Nullable<Vector3> GetGridIntersectionSectorPosition(Vector3 sectorPosition1, Vector3 sectorPosition2)
        {
            local_14 = f3;
            if ((*(0x3B0B6D3) & 1) != 0) {
                f11 = f5;
                f8 = f2;
                f9 = f0;
                x1 = sectorPosition1;
                x19 = this;
                x2 = sectorPosition2;
                x20 = 0x3b0b000;
                goto L_206C5AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            *(0x3B0B6D3) = 1;
            f11 = f5;
            f8 = f2;
            f9 = f0;
            x20 = 0x3b0b000;
            L_206C5AC:
            local_8 = this.gridBottomLeftSectorPosition;
            local_10 = (MEM32(this + 0x50) + 0);
            local_4 = MEM32(this + 0x50);
            t1 = Pixelfactor.IP.Engine.WorldGeneration.Models.Line.IntersectionDist(0, x1, x2, x3);
            local_18 = t1;
            local_10 = f8;
            t2 = Pixelfactor.IP.Engine.WorldGeneration.Models.Line.IntersectionDist(0, x1, x2, x3);
            if ((t1 & 0xff) == 0) {
                f10 = (t2 >> 32);
                f13 = f9;
                f14 = (MEM32(this + 0x50) + MEM32(this + 0x5C));
                f15 = (this.gridBottomLeftSectorPosition + this.gridSize);
                f8 = f11;
                x21 = t2;
                goto L_206C668;
            }
            if ((t1 >> 32) <= (t2 >> 32)) {
                f11 = (t1 >> 32);
                f13 = f9;
                f14 = (MEM32(this + 0x50) + MEM32(this + 0x5C));
                f15 = (this.gridBottomLeftSectorPosition + this.gridSize);
                f8 = f11;
                x19 = t1;
                goto L_206C6AC;
            }
            if ((t2 & 0xff) == 0) {
                f11 = (t1 >> 32);
                f13 = f9;
                f14 = (MEM32(this + 0x50) + MEM32(this + 0x5C));
                f15 = (this.gridBottomLeftSectorPosition + this.gridSize);
                f8 = f11;
                x19 = t1;
                goto L_206C6AC;
            }
            if ((t1 & 0xff) == 0) {
                f11 = (t1 >> 32);
                f13 = f9;
                f14 = (MEM32(this + 0x50) + MEM32(this + 0x5C));
                f15 = (this.gridBottomLeftSectorPosition + this.gridSize);
                f8 = f11;
                x19 = t1;
                goto L_206C6AC;
            }
            f10 = (t2 >> 32);
            f13 = f9;
            f14 = (MEM32(this + 0x50) + MEM32(this + 0x5C));
            f15 = (this.gridBottomLeftSectorPosition + this.gridSize);
            f8 = f11;
            x21 = t2;
            L_206C668:
            local_18 = x21;
            t3 = Pixelfactor.IP.Engine.WorldGeneration.Models.Line.IntersectionDist(0, x1, x2, x3);
            if ((x21 & 0xff) == 0) {
                f11 = f8;
                x20 = t3;
                goto L_206C728;
            }
            f11 = f8;
            x19 = x21;
            x20 = t3;
            goto L_206C6E0;
            L_206C6AC:
            t4 = Pixelfactor.IP.Engine.WorldGeneration.Models.Line.IntersectionDist(0, x1, x2, x3);
            f10 = f11;
            f11 = f8;
            x20 = t4;
            L_206C6E0:
            if (f10 <= (x20 >> 32)) goto L_206C700;
            if ((x20 & 0xff) == 0) goto L_206C700;
            if ((x19 & 0xff) != 0) {
                f14 = (x20 >> 32);
                goto L_206C730;
            }
            L_206C700:
            t5 = Pixelfactor.IP.Engine.WorldGeneration.Models.Line.IntersectionDist(0, x1, x2, x3);
            x0 = t5;
            goto L_206C768;
            L_206C728:
            f14 = (x20 >> 32);
            L_206C730:
            local_18 = x20;
            t6 = Pixelfactor.IP.Engine.WorldGeneration.Models.Line.IntersectionDist(0, x1, x2, x3);
            if ((x20 & 0xff) == 0) {
                x0 = t6;
                goto L_206C790;
            }
            f10 = f14;
            x0 = t6;
            x19 = x20;
            L_206C768:
            if (f10 <= (x0 >> 32)) goto L_206C79C;
            if ((x0 & 0xff) == 0) goto L_206C79C;
            if ((x19 & 0xff) == 0) goto L_206C79C;
            local_18 = x0;
            goto L_206C79C;
            L_206C790:
            local_18 = x0;
            if ((x0 & 0xff) == 0) goto L_206C81C;
            L_206C79C:
            t7 = System.Nullable<float>.get_Value((sp + 0x18));
            t8 = System.Nullable<float>.get_Value((sp + 0x18));
            local_20 = 0;
            local_28 = 0;
            System.Nullable<Vector3>.ctor((sp + 0x20), methodof(System.Nullable<Vector3>..ctor()));
            L_206C7F8:
            return 0;
            L_206C81C:
            local_20 = 0;
            local_28 = 0;
            goto L_206C7F8;
        }

        // RVA: 0x206F110 Offset: 0x206F110
        public void .ctor()
        {
            if ((*(0x3B0B6D4) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
                goto L_206F144;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
            *(0x3B0B6D4) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.NpcPathfinding.NpcPathfinder));
            L_206F144:
            this.BlockingUnitEdgeCost = 0x3f000000;
            this.PathfindBaseMoveCost = *(0x2B43F10);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_206F224;
            System.Object.ctor(x0);
            this.NpcPathfinder = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            MEM64((this + 0x30) + 0x8) = f0;
            if (*(0x3B0666F) != 0) goto L_206F1AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_206F1AC:
            this.gridBottomLeftSectorPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x50) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            this.gridSize = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x5C) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            this.gridSizeOverTwo = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x68) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            this.MaxColliders = 0x64;
            this.cellSizeOverTwo = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x74) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_206F224:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
