// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Heatmaps
// TypeDefIndex: 1780
// ============================================================================
namespace Pixelfactor.IP.Engine.Heatmaps
{
    public class FactionHeatmap : MonoBehaviour
    {
        // ---- Fields ----
        private int heatmapCellSize; // 0x18
        private int cellsAcross; // 0x1C
        private Vector3 mapPositionOffset; // 0x20
        private Dictionary<int, List<HeatmapCell>> cellListsBySectorId; // 0x30
        private Dictionary<int, Dictionary<int, HeatmapCell>> cellsBySectorId; // 0x38
        private FactionHeatmapDissipator updater; // 0x40
        private int updateRange; // 0x48

        // ---- Methods ----

        // RVA: 0x207A104 Offset: 0x207A104
        public void Init()
        {
            if ((*(0x3B0B74F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_207A144;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Heatmaps.FactionHeatmapDissipator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B74F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_207A144:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_207A154;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_207A154:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_207A174;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_207A174:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207A188;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207A188:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207A29C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_207A29C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xF8) == 0) goto L_207A29C;
            this.heatmapCellSize = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xF8) + 0x18);
            Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.GetMapPositionOffset();
            this.mapPositionOffset = f0;
            MEM64(this + 0x28) = f1;
            MEM32(this + 0x28) = f2;
            if (MEM8(x21 + 0xB16) != 0) goto L_207A1D4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_207A1D4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207A1E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207A1E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207A29C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_207A29C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) == 0) goto L_207A29C;
            this.cellsAcross = (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) + 0x18) / this.heatmapCellSize);
            if (MEM8(x21 + 0xB16) != 0) goto L_207A230;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0xB16) = 1;
            x0 = MEM64(x20);
            L_207A230:
            if (MEM32(x0 + 0xE0) != 0) goto L_207A240;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_207A240:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207A29C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_207A29C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xF8) == 0) goto L_207A29C;
            this.updateRange = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xF8) + 0x24);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Heatmaps.FactionHeatmapDissipator));
            if (x0 == 0) goto L_207A29C;
            Pixelfactor.IP.Engine.Heatmaps.FactionHeatmapDissipator.ctor(x0, this);
            this.updater = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0); // tail call
            return;
            L_207A29C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207A45C Offset: 0x207A45C
        public int get_CellsAcross()
        {
            return this.cellsAcross;
        }

        // RVA: 0x207A464 Offset: 0x207A464
        public int get_CellSize()
        {
            return this.heatmapCellSize;
        }

        // RVA: 0x207A2A0 Offset: 0x207A2A0
        public static Vector3 GetMapPositionOffset()
        {
            if ((*(0x3B0B750) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_207A2D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B750) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_207A2D4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_207A2E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_207A2E4:
            if (*(0x3B07B16) != 0) {
                x20 = 0x3b07000;
                goto L_207A304;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x20 = 0x3b07000;
            L_207A304:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_207A318;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_207A318:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207A3B0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_207A3B0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8);
                goto L_207A3B0;
            }
            t1 = Pixelfactor.IP.Engine.UniverseBoundsSettings.get_SectorSizeOverTwo(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8));
            if (MEM8(x20 + 0xB16) != 0) {
                f8 = t1;
                goto L_207A35C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x20 + 0xB16) = 1;
            f8 = t1;
            L_207A35C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_207A370;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_207A370:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207A3B0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_207A3B0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8);
                goto L_207A3B0;
            }
            t2 = Pixelfactor.IP.Engine.UniverseBoundsSettings.get_SectorSizeOverTwo(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1E8));
            return x0;
            L_207A3B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207A46C Offset: 0x207A46C
        public void Update()
        {
            if ((*(0x3B0B751) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_207A4A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B751) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_207A4A0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207A4B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207A4B4:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207A4D4;
            if (this.updater == 0) {
                x0 = this.updater;
                goto L_207A4E0;
            }
            Pixelfactor.IP.Engine.Heatmaps.FactionHeatmapDissipator.Update(this.updater); // tail call
            return;
            L_207A4D4:
            return;
            L_207A4E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207A884 Offset: 0x207A884
        public void UpdateHeatmapWithHostileUnit(Unit unit)
        {
            if ((*(0x3B0B752) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x20 = unit;
                goto L_207A8CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B752) = 1;
            L_207A8CC:
            if (unit == 0) goto L_207AA20;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x20);
                goto L_207A8EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0x20);
            L_207A8EC:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) != 0) goto L_207AA08;
            t2 = Pixelfactor.IP.Engine.Unit.get_CombatRating(unit);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = t2;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_207A928;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = t2;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_207A928:
            if (*(0x3B07B16) != 0) goto L_207A948;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_207A948:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_207A95C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_207A95C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207AA20;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_207AA20;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xF8) == 0) goto L_207AA20;
            if ((f8 / MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xF8) + 0x1C)) < 0) goto L_207AA08;
            if (min((f8 / MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xF8) + 0x1C)), ?) == 0) goto L_207AA08;
            t3 = UnityEngine.Component.get_transform(unit);
            if (t3 == 0) {
                x0 = t3;
                goto L_207AA20;
            }
            UnityEngine.Transform.get_position(t3);
            t4 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x178))(unit, MEM64(MEM64(unit) + 0x180), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.UpdateHeatmapHeat(this, MEM64(unit + 0x20), ((-t4) & 1), x3, x4); // tail call
            return;
            L_207AA08:
            return;
            L_207AA20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207AA24 Offset: 0x207AA24
        public void UpdateHeatmapHeat(Sector sector, Vector3 worldPosition, float heat, bool expires)
        {
            local_8 = 0;
            Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.GetClampedSectorCoordinatesFromWorldPosition(this, sector, (sp + 12), (sp + 8), expires);
            Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.UpdateHeatmap(this, sector, local_c, 0, (worldPosition & 1), x5); // tail call
            return;
        }

        // RVA: 0x207AAE8 Offset: 0x207AAE8
        public void UpdateHeatmap(Sector sector, int x, int z, float heat, bool expires)
        {
            local_c = x;
            if ((x - this.updateRange) > (this.updateRange + x)) goto L_207AC48;
            f8 = f0;
            x1 = sector;
            x19 = z;
            x2 = x;
            x21 = this;
            x22 = (x - this.updateRange);
            x23 = sector;
            x24 = &slot(typeof(System.Math));
            x25 = (heat & 1);
            x27 = this.updateRange;
            x28 = 0x3b09000;
            x3 = z;
            x4 = heat;
            x5 = expires;
            x8 = (this.updateRange + x);
            L_207AB3C:
            if ((z - x27) <= (x27 + z)) {
                x26 = (z - x27);
                goto L_207AB54;
            }
            x26 = (z - x27);
            x8 = x27;
            goto L_207AC30;
            L_207AB54:
            x8 = x27;
            L_207AB64:
            if (((x22 >> 31) & 1) != 0) goto L_207AC1C;
            if (this.cellsAcross <= x22) {
                x9 = this.cellsAcross;
                goto L_207AC1C;
            }
            if (((x26 >> 31) & 1) != 0) {
                x9 = this.cellsAcross;
                goto L_207AC1C;
            }
            if (this.cellsAcross <= x26) {
                x9 = this.cellsAcross;
                goto L_207AC1C;
            }
            if (MEM8(x28 + 0xD98) != 0) goto L_207AB98;
            IL2CPP_RUNTIME_CLASS_INIT(x24);
            MEM8(x28 + 0xD98) = 1;
            L_207AB98:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = x27;
                goto L_207ABC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            if (MEM8(x28 + 0xD98) != 0) {
                x20 = (z - x26);
                goto L_207ABC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x24);
            MEM8(x28 + 0xD98) = 1;
            x20 = (z - x26);
            L_207ABC8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_207ABD8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_207ABD8:
            Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.UpdateWithHeat(this, sector, x22, x26, x25, x5);
            x8 = this.updateRange;
            L_207AC1C:
            if ((x26 + 1) <= (x8 + z)) {
                x26 = (x26 + 1);
                x27 = (x27 - 1);
                x9 = (x8 + z);
                goto L_207AB64;
            }
            x26 = (x26 + 1);
            L_207AC30:
            if ((x22 + 1) <= (x8 + x)) {
                x22 = (x22 + 1);
                x27 = x8;
                x9 = (x8 + x);
                goto L_207AB3C;
            }
            L_207AC48:
            return;
        }

        // RVA: 0x207AC98 Offset: 0x207AC98
        private void UpdateWithHeat(Sector sector, int x, int z, float heat, bool expires)
        {
            if ((*(0x3B0B753) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = sector;
                x19 = heat;
                x2 = x;
                x20 = z;
                x21 = x;
                x22 = sector;
                x23 = this;
                x3 = z;
                x4 = heat;
                x5 = expires;
                goto L_207AD70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<HeatmapCell>>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Dictionary<int, HeatmapCell>>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, HeatmapCell>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Dictionary<int, HeatmapCell>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, HeatmapCell>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<HeatmapCell>>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, HeatmapCell>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, HeatmapCell>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Heatmaps.HeatmapCell));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HeatmapCell>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HeatmapCell>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<HeatmapCell>));
            *(0x3B0B753) = 1;
            f8 = f0;
            L_207AD70:
            local_0 = 0;
            local_8 = 0;
            if (sector == 0) goto L_207AF90;
            local_0 = 0;
            local_8 = 0;
            if (this.cellsBySectorId == 0) {
                x0 = this.cellsBySectorId;
                goto L_207AF90;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.cellsBySectorId, MEM32(sector + 0x70), sp);
            if ((t1 & 1) == 0) {
                x24 = MEM32(sector + 0x70);
                x26 = this.cellsAcross;
                goto L_207ADCC;
            }
            if (this.cellListsBySectorId == 0) {
                x0 = this.cellListsBySectorId;
                goto L_207AF90;
            }
            t2 = System.Collections.Generic.Dictionary<int, object>.get_Item(this.cellListsBySectorId, MEM32(sector + 0x70));
            x22 = t2;
            x26 = this.cellsAcross;
            goto L_207AE68;
            L_207ADCC:
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<HeatmapCell>));
            if (x0 == 0) goto L_207AF90;
            System.Collections.Generic.List<object>.ctor(x0, 0x32);
            if (this.cellListsBySectorId == 0) {
                x0 = this.cellListsBySectorId;
                goto L_207AF90;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.cellListsBySectorId, x24, x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, HeatmapCell>));
            if (x0 == 0) goto L_207AF90;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x32);
            local_0 = x0;
            if (this.cellsBySectorId == 0) {
                x0 = this.cellsBySectorId;
                goto L_207AF90;
            }
            System.Collections.Generic.Dictionary<int, object>.Add(this.cellsBySectorId, x24, x0);
            x22 = x0;
            L_207AE68:
            if (x0 == 0) goto L_207AF90;
            t3 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(x0, (x + (x26 * z)), (sp + 8));
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_207AF3C;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Heatmaps.HeatmapCell));
            if (x0 == 0) goto L_207AF90;
            System.Object.ctor(x0);
            MEM32(x0 + 0x14) = (x + (x26 * z));
            local_8 = x0;
            if (x0 == 0) goto L_207AF90;
            System.Collections.Generic.Dictionary<int, object>.set_Item(x0, (x + (x26 * z)), x0);
            if (x22 == 0) goto L_207AF90;
            MEM32(x22 + 0x1C) = (MEM32(x22 + 0x1C) + 1);
            if (MEM64(x22 + 0x10) == 0) {
                x1 = x0;
                goto L_207AF90;
            }
            if (MEM64(x22 + 0x18) >= MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x1 = x0;
                x9 = methodof(System.Collections.Generic.List<HeatmapCell>.Add());
                goto L_207AF28;
            }
            MEM32(x22 + 0x18) = (MEM64(x22 + 0x18) + 1);
            MEM64((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20), x0);
            goto L_207AF3C;
            L_207AF28:
            System.Collections.Generic.List<object>.AddWithResize(x22, x1);
            L_207AF3C:
            if ((x + (x26 * z)) == 0) goto L_207AF90;
            MEM32((x + (x26 * z)) + 0x10) = (MEM32((x + (x26 * z)) + 0x10) > f8 ? MEM32((x + (x26 * z)) + 0x10) : f8);
            MEM8((x + (x26 * z)) + 0x18) = (MEM8((x + (x26 * z)) + 0x18) | (heat & 1));
            t4 = UnityEngine.Time.get_time();
            MEM32((x + (x26 * z)) + 0x1C) = t4;
            return;
            L_207AF90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207AFA8 Offset: 0x207AFA8
        public bool HasHeatForSector(Sector sector)
        {
            if ((*(0x3B0B754) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                x20 = this;
                goto L_207AFD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Dictionary<int, HeatmapCell>>.ContainsKey()));
            *(0x3B0B754) = 1;
            L_207AFD8:
            if (sector == 0) goto L_207B000;
            if (this.cellsBySectorId == 0) {
                x0 = this.cellsBySectorId;
                goto L_207B000;
            }
            return System.Collections.Generic.Dictionary<int, object>.ContainsKey(this.cellsBySectorId, MEM32(sector + 0x70)); // tail call
            L_207B000:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207B004 Offset: 0x207B004
        public void ExpandSectorCellId(int cellId, out int x, out int z)
        {
            MEM32(z) = (cellId / this.cellsAcross);
            MEM32(x) = (cellId - (this.cellsAcross * (cellId / this.cellsAcross)));
            return;
        }

        // RVA: 0x207AF94 Offset: 0x207AF94
        public int GetSectorCellId(int x, int z)
        {
            return (x + (this.cellsAcross * z));
        }

        // RVA: 0x207B020 Offset: 0x207B020
        public float GetHeat(Sector sector, Vector3 worldPosition)
        {
            if ((*(0x3B0B755) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = this;
                x1 = sector;
                x19 = this;
                x2 = worldPosition;
                x20 = sector;
                goto L_207B074;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, HeatmapCell>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Dictionary<int, HeatmapCell>>.TryGetValue()));
            *(0x3B0B755) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_207B074:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (sector == 0) goto L_207B11C;
            if (this.cellsBySectorId == 0) {
                x0 = this.cellsBySectorId;
                goto L_207B11C;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.cellsBySectorId, MEM32(sector + 0x70), (sp + 0x18));
            if ((t1 & 1) == 0) {
                f11 = 0;
                x0 = t1;
                goto L_207B100;
            }
            Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.GetClampedSectorCoordinatesFromWorldPosition(this, sector, (sp + 0x14), (sp + 0x10), x4);
            if (0 == 0) {
                x0 = 0;
                goto L_207B11C;
            }
            t2 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(0, (local_14 + (0 * this.cellsAcross)), (sp + 8));
            if ((t2 & 1) == 0) {
                f11 = 0;
                x0 = t2;
                goto L_207B100;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_207B11C;
            }
            f11 = *(0x10);
            x0 = t2;
            L_207B100:
            return x0;
            L_207B11C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207B120 Offset: 0x207B120
        public float GetHeat(Sector sector, int cellX, int cellY)
        {
            if ((*(0x3B0B756) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = cellY;
                x2 = cellX;
                x20 = cellX;
                x21 = this;
                x22 = sector;
                x3 = cellY;
                goto L_207B170;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, HeatmapCell>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Dictionary<int, HeatmapCell>>.TryGetValue()));
            *(0x3B0B756) = 1;
            L_207B170:
            local_18 = 0;
            local_8 = 0;
            if (sector == 0) goto L_207B1F4;
            if (this.cellsBySectorId == 0) {
                x0 = this.cellsBySectorId;
                goto L_207B1F4;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.cellsBySectorId, MEM32(sector + 0x70), (sp + 0x18));
            if ((t1 & 1) == 0) {
                f8 = 0;
                x0 = t1;
                goto L_207B1D8;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_207B1F4;
            }
            t2 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(0, (cellX + (this.cellsAcross * cellY)), (sp + 8));
            if ((t2 & 1) == 0) {
                f8 = 0;
                x0 = t2;
                goto L_207B1D8;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_207B1F4;
            }
            f8 = *(0x10);
            x0 = t2;
            L_207B1D8:
            return x0;
            L_207B1F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207B1F8 Offset: 0x207B1F8
        public void RemoveHeat(Sector sector, HeatmapCell cell)
        {
            if (cell == 0) {
                x0 = this;
                x1 = sector;
                x2 = cell;
                goto L_207B20C;
            }
            Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.Remove(this, sector, MEM32(cell + 0x14)); // tail call
            return;
            L_207B20C:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x207B3A8 Offset: 0x207B3A8
        public void RemoveHeat(Sector sector, int x, int z)
        {
            Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.Remove(this, sector, (x + (this.cellsAcross * z))); // tail call
            return;
        }

        // RVA: 0x207B210 Offset: 0x207B210
        private void Remove(Sector sector, int cellId)
        {
            if ((*(0x3B0B757) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                x2 = cellId;
                x20 = this;
                x21 = cellId;
                goto L_207B2A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, HeatmapCell>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<HeatmapCell>>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Dictionary<int, HeatmapCell>>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<HeatmapCell>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, HeatmapCell>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, HeatmapCell>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Dictionary<int, HeatmapCell>>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HeatmapCell>.Remove()));
            *(0x3B0B757) = 1;
            L_207B2A0:
            local_8 = 0;
            if (sector == 0) goto L_207B3A4;
            if (this.cellListsBySectorId == 0) {
                x0 = this.cellListsBySectorId;
                goto L_207B3A4;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.cellListsBySectorId, MEM32(sector + 0x70), (sp + 8));
            if ((t1 & 1) == 0) goto L_207B390;
            if (this.cellsBySectorId == 0) {
                x0 = this.cellsBySectorId;
                goto L_207B3A4;
            }
            t2 = System.Collections.Generic.Dictionary<int, object>.get_Item(this.cellsBySectorId, MEM32(sector + 0x70));
            if (t2 == 0) {
                x0 = t2;
                goto L_207B3A4;
            }
            t3 = System.Collections.Generic.Dictionary<int, object>.get_Item(t2, cellId);
            if (t3 == 0) {
                x0 = t3;
                goto L_207B3A4;
            }
            System.Collections.Generic.Dictionary<int, object>.Remove(t2, MEM32(t3 + 0x14));
            if (0 == 0) {
                x0 = 0;
                goto L_207B3A4;
            }
            System.Collections.Generic.List<object>.Remove(0, t3);
            t4 = System.Collections.Generic.Dictionary<int, object>.get_Count(t2);
            if (t4 != 0) goto L_207B390;
            if (this.cellListsBySectorId == 0) {
                x0 = this.cellListsBySectorId;
                goto L_207B3A4;
            }
            System.Collections.Generic.Dictionary<int, object>.Remove(this.cellListsBySectorId, MEM32(sector + 0x70));
            if (this.cellsBySectorId == 0) {
                x0 = this.cellsBySectorId;
                goto L_207B3A4;
            }
            System.Collections.Generic.Dictionary<int, object>.Remove(this.cellsBySectorId, MEM32(sector + 0x70));
            L_207B390:
            return;
            L_207B3A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207B3B4 Offset: 0x207B3B4
        public void Clear()
        {
            if ((*(0x3B0B758) & 1) != 0) {
                x19 = this;
                goto L_207B3EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<HeatmapCell>>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Dictionary<int, HeatmapCell>>.Clear()));
            *(0x3B0B758) = 1;
            L_207B3EC:
            if (this.cellListsBySectorId == 0) {
                x0 = this.cellListsBySectorId;
                goto L_207B424;
            }
            System.Collections.Generic.Dictionary<int, object>.Clear(this.cellListsBySectorId);
            if (this.cellsBySectorId == 0) {
                x0 = this.cellsBySectorId;
                goto L_207B424;
            }
            System.Collections.Generic.Dictionary<int, object>.Clear(this.cellsBySectorId); // tail call
            return;
            L_207B424:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207AA74 Offset: 0x207AA74
        public void GetClampedSectorCoordinatesFromWorldPosition(Sector sector, Vector3 worldPosition, out int x, out int z)
        {
            if (sector == 0) {
                x0 = this;
                x1 = sector;
                x2 = worldPosition;
                x3 = x;
                x4 = z;
                goto L_207AAE4;
            }
            t1 = UnityEngine.Component.get_transform(sector);
            if (t1 == 0) {
                x0 = t1;
                goto L_207AAE4;
            }
            UnityEngine.Transform.get_position(t1);
            Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.GetSectorCoordinatesFromLocalPosition(this, worldPosition, x, x3); // tail call
            return;
            L_207AAE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207B428 Offset: 0x207B428
        public void GetSectorCoordinatesFromLocalPosition(Vector3 localPosition, out int x, out int z)
        {
            MEM32(localPosition) = (((f0 + this.mapPositionOffset) / (float)(this.heatmapCellSize)) == 0x7f800000 ? -0x80000000 : ((int)(((f0 + this.mapPositionOffset) / (float)(this.heatmapCellSize)))));
            MEM32(x) = (((f2 + MEM32(this + 0x28)) / (float)(this.heatmapCellSize)) == 0x7f800000 ? -0x80000000 : ((int)(((f2 + MEM32(this + 0x28)) / (float)(this.heatmapCellSize)))));
            if (((MEM32(localPosition) >> 31) & 1) != 0) {
                x0 = this;
                x1 = localPosition;
                x2 = x;
                goto L_207B498;
            }
            if (MEM32(localPosition) < this.cellsAcross) goto L_207B4A0;
            x8 = (this.cellsAcross - 1);
            goto L_207B49C;
            L_207B498:
            x8 = 0;
            L_207B49C:
            MEM32(localPosition) = x8;
            L_207B4A0:
            if (((MEM32(x) >> 31) & 1) != 0) goto L_207B4BC;
            if (MEM32(x) < this.cellsAcross) goto L_207B4C4;
            x8 = (this.cellsAcross - 1);
            goto L_207B4C0;
            L_207B4BC:
            x8 = 0;
            L_207B4C0:
            MEM32(x) = x8;
            L_207B4C4:
            return;
        }

        // RVA: 0x207B4C8 Offset: 0x207B4C8
        public Vector3 GetCellCenterWorldPosition(Sector sector, int cellX, int cellZ)
        {
            if (sector == 0) {
                x0 = this;
                x1 = sector;
                x2 = cellX;
                x3 = cellZ;
                goto L_207B53C;
            }
            t1 = UnityEngine.Component.get_transform(sector);
            if (t1 == 0) {
                x0 = t1;
                goto L_207B53C;
            }
            UnityEngine.Transform.get_position(t1);
            t2 = Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.GetCellCenterLocalPosition(this, cellX, cellZ);
            return t2;
            L_207B53C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207B540 Offset: 0x207B540
        public Vector3 GetCellCenterLocalPosition(int cellX, int cellZ)
        {
            t1 = Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.GetMapPositionOffset();
            return t1;
        }

        // RVA: 0x207AC68 Offset: 0x207AC68
        public bool AreCoordinatesValid(int x, int z)
        {
            if (((x >> 31) & 1) != 0) goto L_207AC90;
            if (this.cellsAcross <= x) goto L_207AC90;
            return ((z >= 0 ? 1 : 0) & (this.cellsAcross > z ? 1 : 0));
            L_207AC90:
            return 0;
        }

        // RVA: 0x207B5B8 Offset: 0x207B5B8
        public List<HeatmapCell> GetSectorCells(Sector sector)
        {
            if ((*(0x3B0B759) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                x20 = this;
                goto L_207B5EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<HeatmapCell>>.TryGetValue()));
            *(0x3B0B759) = 1;
            L_207B5EC:
            local_8 = 0;
            if (sector == 0) goto L_207B630;
            if (this.cellListsBySectorId == 0) {
                x0 = this.cellListsBySectorId;
                goto L_207B630;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.cellListsBySectorId, MEM32(sector + 0x70), (sp + 8));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_207B630:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207B59C Offset: 0x207B59C
        public Vector3 GetCellSizeOverTwo()
        {
            return this;
        }

        // RVA: 0x207B634 Offset: 0x207B634
        public void .ctor()
        {
            if ((*(0x3B0B75A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.Dictionary<int, List<HeatmapCell>>));
                goto L_207B68C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Dictionary<int, HeatmapCell>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<HeatmapCell>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, List<HeatmapCell>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, Dictionary<int, HeatmapCell>>));
            *(0x3B0B75A) = 1;
            x20 = &slot(typeof(System.Collections.Generic.Dictionary<int, List<HeatmapCell>>));
            L_207B68C:
            this.heatmapCellSize = f0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_207B718;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.cellListsBySectorId = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, Dictionary<int, HeatmapCell>>));
            if (x0 == 0) goto L_207B718;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.cellsBySectorId = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            this.updateRange = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_207B718:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
