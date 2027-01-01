// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Heatmaps
// TypeDefIndex: 1781
// ============================================================================
namespace Pixelfactor.IP.Engine.Heatmaps
{
    public class FactionHeatmapDissipator
    {
        // ---- Fields ----
        private readonly FactionHeatmap factionHeatmap; // 0x10
        private int curSectorIndex; // 0x18
        private bool isUpdating; // 0x1C
        private float lastSectorUpdateTime; // 0x20
        private List<HeatmapCell> cellQueue; // 0x28

        // ---- Methods ----

        // RVA: 0x207A3B4 Offset: 0x207A3B4
        public void .ctor(FactionHeatmap factionHeatmap)
        {
            if ((*(0x3B0B75B) & 1) != 0) {
                x1 = factionHeatmap;
                x19 = factionHeatmap;
                x20 = this;
                x22 = &slot(typeof(System.Collections.Generic.List<HeatmapCell>));
                goto L_207A3FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HeatmapCell>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<HeatmapCell>));
            *(0x3B0B75B) = 1;
            x22 = &slot(typeof(System.Collections.Generic.List<HeatmapCell>));
            L_207A3FC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_207A458;
            System.Collections.Generic.List<object>.ctor(x0, 0x64);
            this.cellQueue = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            System.Object.ctor(this);
            this.factionHeatmap = factionHeatmap;
            IL2CPP_WRITE_BARRIER((this + 0x10), factionHeatmap); // tail call
            return;
            L_207A458:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207A4E4 Offset: 0x207A4E4
        public void Update()
        {
            if ((*(0x3B0B75C) & 1) != 0) {
                x19 = this;
                goto L_207A558;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HeatmapCell>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HeatmapCell>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HeatmapCell>.get_Item()));
            *(0x3B0B75C) = 1;
            L_207A558:
            if (this.isUpdating == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_207A7D4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_207A580;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_207A580:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_207A5A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_207A5A0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_207A5B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_207A5B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207A880;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_207A880;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8), this.curSectorIndex);
            if (this.cellQueue == 0) {
                x0 = t1;
                goto L_207A880;
            }
            if (MEM8(x24 + 0x7FB) != 0) {
                x20 = t1;
                x22 = MEM32(this.cellQueue + 0x18);
                goto L_207A608;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            x20 = t1;
            x22 = MEM32(this.cellQueue + 0x18);
            L_207A608:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_207A61C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_207A61C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_207A880;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PerformanceSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_207A880;
            }
            t3 = UnityEngine.Time.get_deltaTime();
            if (*(0x3B0729D) != 0) {
                f8 = t3;
                f9 = (float)(MEM32(t2 + 0x78));
                goto L_207A668;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = t3;
            f9 = (float)(MEM32(t2 + 0x78));
            L_207A668:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f8 * f9);
                goto L_207A684;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f8 * f9);
            L_207A684:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x22 = (x22 < (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) ? x22 : (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9));
                goto L_207A6B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x22 = (x22 < (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) ? x22 : (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9));
            L_207A6B8:
            if (*(0x3B07B16) != 0) goto L_207A6D8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_207A6D8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_207A6EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_207A6EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207A880;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_207A880;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xF8) == 0) goto L_207A880;
            if (this.cellQueue == 0) {
                x0 = this.cellQueue;
                goto L_207A880;
            }
            f8 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xF8) + 0x20);
            x0 = this.cellQueue;
            x23 = &slot(methodof(System.Collections.Generic.List<HeatmapCell>.get_Item()));
            x24 = &slot(methodof(System.Collections.Generic.List<HeatmapCell>.RemoveAt()));
            x25 = -1;
            L_207A728:
            if ((x25 + 1) >= x22) {
                x8 = MEM32(x0 + 0x18);
                goto L_207A7C8;
            }
            t4 = System.Collections.Generic.List<object>.get_Item(x0, (MEM32(x0 + 0x18) - 1));
            if (this.cellQueue == 0) {
                x0 = t4;
                goto L_207A880;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.cellQueue, (MEM32(this.cellQueue + 0x18) - 1));
            if (t4 == 0) goto L_207A880;
            if (MEM8(t4 + 0x18) == 0) {
                x25 = (x25 + 1);
                goto L_207A7BC;
            }
            t5 = UnityEngine.Time.get_time();
            if ((MEM32(t4 + 0x10) - (f8 * (t5 - MEM32(t4 + 0x1C)))) <= 0) {
                x21 = t4;
                x25 = (x25 + 1);
                goto L_207A7A8;
            }
            t6 = UnityEngine.Time.get_time();
            MEM32(t4 + 0x1C) = t6;
            MEM32(t4 + 0x10) = (MEM32(t4 + 0x10) - (f8 * (t5 - MEM32(t4 + 0x1C))));
            x25 = (x25 + 1);
            goto L_207A7BC;
            L_207A7A8:
            if (this.factionHeatmap == 0) {
                x0 = this.factionHeatmap;
                goto L_207A880;
            }
            Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.Remove(this.factionHeatmap, x20, MEM32(x21 + 0x14));
            L_207A7BC:
            if (this.cellQueue != 0) {
                x0 = this.cellQueue;
                goto L_207A728;
            }
            x0 = this.cellQueue;
            goto L_207A880;
            L_207A7C8:
            if (x8 != 0) goto L_207A868;
            this.isUpdating = 0;
            goto L_207A868;
            L_207A7D4:
            t7 = UnityEngine.Time.get_time();
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = t7;
                f9 = this.lastSectorUpdateTime;
                goto L_207A7F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = t7;
            f9 = this.lastSectorUpdateTime;
            L_207A7F4:
            if (*(0x3B07B16) != 0) goto L_207A814;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_207A814:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_207A828;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_207A828:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207A880;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_207A880;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200) == 0) goto L_207A880;
            if ((f8 - f9) <= MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200) + 0x7C)) goto L_207A868;
            Pixelfactor.IP.Engine.Heatmaps.FactionHeatmapDissipator.StartUpdate(this);
            t8 = UnityEngine.Time.get_time();
            this.lastSectorUpdateTime = t8;
            L_207A868:
            return;
            L_207A880:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207B71C Offset: 0x207B71C
        private void StartUpdate()
        {
            if ((*(0x3B0B75D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_207B784;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HeatmapCell>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HeatmapCell>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Item()));
            *(0x3B0B75D) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_207B784:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_207B794;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_207B794:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_207B7B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_207B7B4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207B7C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207B7C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207B910;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_207B910;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18) < 1) goto L_207B900;
            this.curSectorIndex = (this.curSectorIndex + 1);
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = (this.curSectorIndex + 1);
                goto L_207B800;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x22 = (this.curSectorIndex + 1);
            L_207B800:
            if (MEM8(x21 + 0x7FB) != 0) goto L_207B81C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_207B81C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207B830;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207B830:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207B910;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_207B910;
            if (x22 < MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18)) goto L_207B854;
            this.curSectorIndex = 0;
            L_207B854:
            if (MEM32(x0 + 0xE0) != 0) goto L_207B860;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_207B860:
            if (MEM8(x21 + 0x7FB) != 0) goto L_207B87C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_207B87C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_207B890;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_207B890:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_207B910;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_207B910;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8), this.curSectorIndex);
            if (this.factionHeatmap == 0) {
                x0 = t1;
                goto L_207B910;
            }
            t2 = Pixelfactor.IP.Engine.Heatmaps.FactionHeatmap.GetSectorCells(this.factionHeatmap, t1);
            if (t2 == 0) goto L_207B8F8;
            if (MEM32(t2 + 0x18) < 1) goto L_207B8F8;
            if (this.cellQueue == 0) {
                x0 = this.cellQueue;
                x1 = t2;
                goto L_207B910;
            }
            System.Collections.Generic.List<object>.AddRange(this.cellQueue, t2);
            L_207B8F8:
            this.isUpdating = 1;
            L_207B900:
            return;
            L_207B910:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
