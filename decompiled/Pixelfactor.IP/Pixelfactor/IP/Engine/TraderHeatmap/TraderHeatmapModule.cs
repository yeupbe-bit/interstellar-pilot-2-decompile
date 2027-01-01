// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.TraderHeatmap
// TypeDefIndex: 1635
// ============================================================================
namespace Pixelfactor.IP.Engine.TraderHeatmap
{
    public class TraderHeatmapModule
    {
        // ---- Fields ----
        private List<TraderHeatmapTarget> potentialTargets; // 0x10
        private float nextFindRandomFleetTime; // 0x18

        // ---- Methods ----

        // RVA: 0x2024F24 Offset: 0x2024F24
        public void Update()
        {
            t1 = UnityEngine.Time.get_time();
            if (t1 >= 0) {
                x19 = this;
                goto L_2024F48;
            }
            return;
            L_2024F48:
        }

        // RVA: 0x2024F54 Offset: 0x2024F54
        private void ConsiderFleetRandomly()
        {
            if ((*(0x3B0B50A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2024FC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B50A) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2024FC8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2024FD8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2024FD8:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_2024FF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_2024FF8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_202500C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_202500C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202519C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_202519C;
            t1 = UnityEngine.Time.get_time();
            this.nextFindRandomFleetTime = (t1 + (((float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18)) * 0x3b800000) >= 0 ? ((min(((float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18)) * 0x3b800000), ?) * *(0x2B42998)) + ?) : ?));
            if (MEM8(x21 + 0x7FB) != 0) goto L_2025080;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_2025080:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2025094;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2025094:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202519C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_202519C;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18) < 1) goto L_202518C;
            if (MEM32(x0 + 0xE0) != 0) goto L_20250C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_20250C0:
            if (MEM8(x21 + 0x7FB) != 0) goto L_20250DC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_20250DC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20250F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20250F0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_202519C;
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            if (t2 == 0) {
                x0 = t2;
                goto L_202519C;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(t2, 1);
            if (t3 == 0) goto L_202518C;
            if (MEM32(t3 + 0x20) < 1) goto L_202518C;
            t4 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t3);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t4;
                goto L_2025160;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t4;
            L_2025160:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_202518C;
            Pixelfactor.IP.Engine.TraderHeatmap.TraderHeatmapModule.ConsiderShip(this, x20); // tail call
            return;
            L_202518C:
            return;
            L_202519C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20251A0 Offset: 0x20251A0
        public void ConsiderShip(Unit ship)
        {
            if ((*(0x3B0B50B) & 1) != 0) {
                x1 = ship;
                x19 = this;
                x20 = ship;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20251E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B50B) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20251E8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2025200;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot(typeof(UnityEngine.Object));
            L_2025200:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(ship);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_2025224;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_2025224:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2025250;
            Pixelfactor.IP.Engine.TraderHeatmap.TraderHeatmapModule.ConsiderFleet(this, x20); // tail call
            return;
            L_2025250:
            return;
        }

        // RVA: 0x2025260 Offset: 0x2025260
        public void ConsiderFleet(Fleet fleet)
        {
            if ((*(0x3B0B50C) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = this;
                x20 = fleet;
                goto L_20252F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TraderHeatmapTarget>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TraderHeatmapTarget>.RemoveRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TraderHeatmapTarget>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B50C) = 1;
            L_20252F8:
            local_20 = f0;
            local_28 = f0;
            if (fleet == 0) goto L_20256E8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(fleet + 0x148);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_2025320;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(fleet + 0x148);
            x25 = &slot(typeof(UnityEngine.Object));
            L_2025320:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) != 0) goto L_20256C8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x21 = MEM64(fleet + 0x148);
                goto L_2025350;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x21 = MEM64(fleet + 0x148);
            L_2025350:
            t2 = Pixelfactor.IP.Engine.FactionExtensions.IsBanditOrOutlaw(x21);
            if ((t2 & 1) != 0) goto L_20256C8;
            t3 = Pixelfactor.IP.Engine.Fleet.GetCachedTradableCargoValue(fleet);
            if (t3 <= 0x447a0000) goto L_20256C8;
            t4 = INDIRECT_CALL(MEM64(MEM64(fleet) + 0x1B8))(fleet, MEM64(MEM64(fleet) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM64(fleet + 0x20) == 0) {
                x0 = t4;
                goto L_20256E8;
            }
            Pixelfactor.IP.Engine.Sector.ToWorldPosition(MEM64(fleet + 0x20), 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = f1;
                f11 = f2;
                f8 = t3;
                f9 = f0;
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20253D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = f1;
            f11 = f2;
            f8 = t3;
            f9 = f0;
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20253D4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8));
                goto L_20253F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(x0 + 0xB8));
            L_20253F0:
            if (*(0x3B07B16) != 0) {
                x24 = 0x3b07000;
                goto L_2025410;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x24 = 0x3b07000;
            L_2025410:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2025424;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2025424:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20256E8;
            t5 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2CC));
            t6 = UnityEngine.Physics.OverlapSphereNonAlloc(x21, t5, 2, 0, x4);
            if (t6 > 0) goto L_20256C8;
            if (MEM64(fleet + 0x20) == 0) {
                x0 = t6;
                goto L_20256E8;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                f8 = (((f8 / *(0x2B3EFCC)) >= 0 ? min((f8 / *(0x2B3EFCC)), ?) : 0) + (MEM32(MEM64(fleet + 0x20) + 0xC0) * *(0x2B4258C)));
                x21 = MEM64(MEM64(fleet + 0x20) + 0x110);
                goto L_20254BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            f8 = (((f8 / *(0x2B3EFCC)) >= 0 ? min((f8 / *(0x2B3EFCC)), ?) : 0) + (MEM32(MEM64(fleet + 0x20) + 0xC0) * *(0x2B4258C)));
            x21 = MEM64(MEM64(fleet + 0x20) + 0x110);
            L_20254BC:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if (MEM64(fleet + 0x20) == 0) {
                x0 = t7;
                x1 = MEM64(fleet + 0x20);
                goto L_20256E8;
            }
            local_30 = 0;
            local_38 = 0;
            local_20 = MEM64(fleet + 0x20);
            local_28 = 0;
            IL2CPP_WRITE_BARRIER((sp + 0x20), MEM64(fleet + 0x20));
            t8 = INDIRECT_CALL(MEM64(MEM64(fleet) + 0x1B8))(fleet, MEM64(MEM64(fleet) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_28 = f0;
            local_30 = f1;
            local_30 = f2;
            local_38 = (MEM8(MEM64(fleet + 0x20) + 0x119) == 0 ? ((t7 & 1) != 0 ? (f8 + *(0x2B429A0)) : f8) : (((t7 & 1) != 0 ? (f8 + *(0x2B429A0)) : f8) + *(0x2B421DC)));
            local_38 = MEM64(fleet + 0x148);
            IL2CPP_WRITE_BARRIER(((sp + 0x20) + 0x18), MEM64(fleet + 0x148));
            local_0 = MEM64(fleet + 0x20);
            local_8 = f0;
            if (this.potentialTargets == 0) goto L_20256E8;
            local_40 = MEM64(fleet + 0x20);
            local_48 = f0;
            MEM32(this.potentialTargets + 0x1C) = (MEM32(this.potentialTargets + 0x1C) + 1);
            if (MEM64(this.potentialTargets + 0x10) == 0) goto L_20256E8;
            if (MEM64(this.potentialTargets + 0x18) >= MEM32(MEM64(this.potentialTargets + 0x10) + 0x18)) {
                x10 = methodof(System.Collections.Generic.List<TraderHeatmapTarget>.Add());
                x21 = this.potentialTargets;
                goto L_20255A8;
            }
            MEM32(this.potentialTargets + 0x18) = (MEM64(this.potentialTargets + 0x18) + 1);
            MEM64((MEM64(this.potentialTargets + 0x10) + MEM64(this.potentialTargets + 0x18)) + 0x20) = MEM64(fleet + 0x20);
            MEM64((MEM64(this.potentialTargets + 0x10) + MEM64(this.potentialTargets + 0x18)) + 0x28) = f0;
            IL2CPP_WRITE_BARRIER(((MEM64(this.potentialTargets + 0x10) + MEM64(this.potentialTargets + 0x18)) + 0x20), 0);
            goto L_20255C8;
            L_20255A8:
            local_60 = MEM64(fleet + 0x20);
            local_68 = f0;
            System.Collections.Generic.List<TraderHeatmapTarget>.AddWithResize(x21, (sp + 0x60));
            L_20255C8:
            if (this.potentialTargets == 0) goto L_20256E8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM32(this.potentialTargets + 0x18);
                goto L_20255E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM32(this.potentialTargets + 0x18);
            L_20255E4:
            if (MEM8(x24 + 0xB16) != 0) goto L_2025600;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_2025600:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2025614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2025614:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20256E8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20256E8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x18) == 0) goto L_20256E8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x18) + 0x18);
                goto L_2025644;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x18) + 0x18);
            L_2025644:
            if (*(0x3B067FB) != 0) goto L_2025664;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2025664:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2025678;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2025678:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20256E8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_20256E8;
            if (x20 <= (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18) * x21)) goto L_20256C8;
            if (this.potentialTargets == 0) {
                x0 = this.potentialTargets;
                goto L_20256E8;
            }
            System.Collections.Generic.List<TraderHeatmapTarget>.RemoveRange(this.potentialTargets, 0, ((MEM32(this.potentialTargets + 0x18) < 0 ? (MEM32(this.potentialTargets + 0x18) + 1) : MEM32(this.potentialTargets + 0x18)) >>s 1));
            L_20256C8:
            return;
            L_20256E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20256EC Offset: 0x20256EC
        public List<TraderHeatmapTarget> get_Targets()
        {
            return this.potentialTargets;
        }

        // RVA: 0x20256F4 Offset: 0x20256F4
        public void .ctor()
        {
            if ((*(0x3B0B50D) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<TraderHeatmapTarget>));
                goto L_2025734;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TraderHeatmapTarget>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<TraderHeatmapTarget>));
            *(0x3B0B50D) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<TraderHeatmapTarget>));
            L_2025734:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_202577C;
            System.Collections.Generic.List<TraderHeatmapTarget>.ctor(x0, 0x32);
            this.potentialTargets = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_202577C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
