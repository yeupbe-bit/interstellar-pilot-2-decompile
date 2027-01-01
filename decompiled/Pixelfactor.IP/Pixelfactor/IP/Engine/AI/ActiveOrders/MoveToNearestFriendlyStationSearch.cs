// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1908
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class MoveToNearestFriendlyStationSearch
    {
        // ---- Fields ----
        private bool isComplete; // 0x10
        private Unit bestUnit; // 0x18
        private float bestDistance; // 0x20
        private List<Sector> queuedSectors; // 0x28
        private Fleet sourceGroup; // 0x30
        private Unit nearestReferenceUnit; // 0x38

        // ---- Methods ----

        // RVA: 0x20BCAB4 Offset: 0x20BCAB4
        public void Init(Fleet sourceGroup, int maxJumpDist)
        {
            if ((*(0x3B0BA0A) & 1) != 0) {
                x19 = this;
                x2 = maxJumpDist;
                x20 = maxJumpDist;
                x21 = sourceGroup;
                goto L_20BCB60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorFinder.SectorResult>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorFinder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0BA0A) = 1;
            L_20BCB60:
            local_30 = f0;
            local_38 = f0;
            this.sourceGroup = sourceGroup;
            IL2CPP_WRITE_BARRIER((this + 0x30), sourceGroup);
            this.bestDistance = 0;
            this.isComplete = 0;
            this.bestUnit = 0;
            IL2CPP_WRITE_BARRIER((this + 0x18), 0);
            this.nearestReferenceUnit = 0;
            IL2CPP_WRITE_BARRIER((this + 0x38), 0);
            if (MEM64((this + 0x38) - 0x10) == 0) goto L_20BCD8C;
            MEM32(MEM64((this + 0x38) - 0x10) + 0x18) = 0;
            MEM32(MEM64((this + 0x38) - 0x10) + 0x1C) = (MEM32(MEM64((this + 0x38) - 0x10) + 0x1C) + 1);
            if (MEM32(MEM64((this + 0x38) - 0x10) + 0x18) < 1) {
                x2 = MEM32(MEM64((this + 0x38) - 0x10) + 0x18);
                x22 = (this + 0x30);
                x23 = (this + 0x38);
                goto L_20BCBD4;
            }
            System.Array.Clear(MEM64(MEM64((this + 0x38) - 0x10) + 0x10), 0, MEM32(MEM64((this + 0x38) - 0x10) + 0x18));
            x22 = (this + 0x30);
            x23 = (this + 0x38);
            L_20BCBD4:
            if (sourceGroup == 0) goto L_20BCD8C;
            t1 = Pixelfactor.IP.Engine.Fleet.GetHomeSectorOrCurrent(sourceGroup);
            Pixelfactor.IP.Engine.Fleet.GetHomeSectorPositionOrCurrent(sourceGroup);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x24 = t1;
                x25 = &slot(methodof(System.Nullable<int>..ctor()));
                goto L_20BCC20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x24 = t1;
            x25 = &slot(methodof(System.Nullable<int>..ctor()));
            L_20BCC20:
            t2 = Pixelfactor.IP.Engine.WorldHelper.FindNearestStationOrWormhole(x24, 0);
            MEM64(x23) = t2;
            IL2CPP_WRITE_BARRIER(x23, t2);
            local_28 = 0;
            System.Nullable<int>.ctor((sp + 0x28), maxJumpDist);
            if (MEM64(x22) == 0) goto L_20BCD8C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x22) + 0x148);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
                goto L_20BCC80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SectorFinder));
            x20 = MEM64(MEM64(x22) + 0x148);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
            L_20BCC80:
            Pixelfactor.IP.Engine.SectorFinder.FindNavigableDiscoveredSectorsWithinJumpDistanceOf(x24, 0, x20, 0);
            if (MEM64(MEM64(MEM64(x21) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x21) + 0xB8));
                goto L_20BCD8C;
            }
            t3 = System.Collections.Generic.List<SectorFinder.SectorResult>.GetEnumerator(MEM64(MEM64(MEM64(x21) + 0xB8)));
            local_30 = local_8;
            local_38 = local_18;
            x0 = t3;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List<Sector>.Add()));
            L_20BCCE0:
            t4 = System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.MoveNext((sp + 0x30));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20BCD54;
            }
            if (this.queuedSectors == 0) {
                x0 = this.queuedSectors;
                goto L_20BCD84;
            }
            MEM32(this.queuedSectors + 0x1C) = (MEM32(this.queuedSectors + 0x1C) + 1);
            if (MEM64(this.queuedSectors + 0x10) == 0) {
                x0 = this.queuedSectors;
                x1 = local_40;
                goto L_20BCD88;
            }
            if (MEM64(this.queuedSectors + 0x18) >= MEM32(MEM64(this.queuedSectors + 0x10) + 0x18)) {
                x0 = this.queuedSectors;
                x1 = local_40;
                x9 = MEM64(x22);
                goto L_20BCD40;
            }
            MEM32(this.queuedSectors + 0x18) = (MEM64(this.queuedSectors + 0x18) + 1);
            MEM64((MEM64(this.queuedSectors + 0x10) + MEM64(this.queuedSectors + 0x18)) + 0x20) = local_40;
            IL2CPP_WRITE_BARRIER(((MEM64(this.queuedSectors + 0x10) + MEM64(this.queuedSectors + 0x18)) + 0x20), local_40);
            goto L_20BCCE0;
            L_20BCD40:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            goto L_20BCCE0;
            L_20BCD54:
            System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose((sp + 0x30));
            L_20BCD60:
            return;
            L_20BCD84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BCD88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BCD8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20BCD98;
            L_20BCD98:
            if (x1 != 1) {
                x19 = x0;
                goto L_20BCDCC;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose((sp + 0x30));
            if (MEM64(t5) == 0) goto L_20BCD60;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_20BCDCC:
            x20 = 0;
            goto L_20BCDD8;
            L_20BCDD8:
            System.Collections.Generic.List.Enumerator<SectorFinder.SectorResult>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_20BCDF0;
            _Unwind_Resume(x19);
            L_20BCDF0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20BCDFC Offset: 0x20BCDFC
        public void Search()
        {
            if ((*(0x3B0BA0B) & 1) != 0) {
                x19 = this;
                goto L_20BCEC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA0B) = 1;
            L_20BCEC4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            local_48 = 0;
            if (this.queuedSectors == 0) {
                x0 = this.queuedSectors;
                goto L_20BD1FC;
            }
            if (MEM32(this.queuedSectors + 0x18) < 1) {
                x0 = this.queuedSectors;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20BD198;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(this.queuedSectors, 0);
            if (this.queuedSectors == 0) {
                x0 = t1;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20BD1FC;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.queuedSectors, 0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = this.sourceGroup;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20BCF38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = this.sourceGroup;
            x24 = &slot(typeof(UnityEngine.Object));
            L_20BCF38:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20BD198;
            }
            if (this.sourceGroup == 0) {
                x0 = t2;
                goto L_20BD1FC;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(this.sourceGroup + 0x148);
                goto L_20BCF68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(this.sourceGroup + 0x148);
            L_20BCF68:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20BD198;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_20BD1FC;
            }
            t4 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x20, 2);
            if (t4 == 0) {
                x0 = t4;
                goto L_20BD198;
            }
            t5 = System.Collections.Generic.HashSet<object>.GetEnumerator(t4);
            local_20 = local_8;
            local_30 = local_18;
            f8 = ?;
            x0 = t5;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = (this + 0x18);
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x27 = &slot(methodof(System.Nullable<float>.get_Value()));
            x28 = 0x3b06000;
            L_20BCFE8:
            t6 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20BD18C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20BD00C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20BD00C:
            t7 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20BCFE8;
            }
            if (x22 == 0) {
                x0 = t7;
                goto L_20BD200;
            }
            if (MEM8(x22 + 0x30) == 0) {
                x0 = t7;
                goto L_20BCFE8;
            }
            if (this.sourceGroup == 0) {
                x0 = t7;
                goto L_20BD204;
            }
            if (MEM64(this.sourceGroup + 0x148) == 0) {
                x0 = t7;
                goto L_20BD208;
            }
            if (MEM64(MEM64(this.sourceGroup + 0x148) + 0xA0) == 0) {
                x0 = MEM64(MEM64(this.sourceGroup + 0x148) + 0xA0);
                goto L_20BD20C;
            }
            t8 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscoveredOrOwned(MEM64(MEM64(this.sourceGroup + 0x148) + 0xA0), x22, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_20BCFE8;
            }
            if (MEM64(x22 + 0xE0) == 0) {
                x0 = t8;
                goto L_20BD210;
            }
            if (MEM32(MEM64(x22 + 0xE0) + 0x38) == 0x40) {
                x0 = t8;
                goto L_20BCFE8;
            }
            t9 = Pixelfactor.IP.Engine.Unit.get_IsDockable(x22);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_20BCFE8;
            }
            if (this.sourceGroup == 0) {
                x0 = t9;
                goto L_20BD214;
            }
            t10 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(x22, MEM64(this.sourceGroup + 0x148));
            if ((t10 & 1) != 0) {
                x0 = t10;
                goto L_20BCFE8;
            }
            if (this.sourceGroup == 0) {
                x0 = t10;
                goto L_20BD218;
            }
            if (MEM64(this.sourceGroup + 0x148) == 0) {
                x0 = MEM64(this.sourceGroup + 0x148);
                goto L_20BD21C;
            }
            t11 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(MEM64(this.sourceGroup + 0x148), MEM64(x22 + 0xA8));
            if (t11 == 0) goto L_20BD0C0;
            if (MEM32(t11 + 0x1C) <= f8) {
                x0 = t11;
                goto L_20BCFE8;
            }
            L_20BD0C0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20BD0D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20BD0D0:
            if (MEM8(x28 + 0x7FB) != 0) goto L_20BD0E4;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x28 + 0x7FB) = x29;
            L_20BD0E4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20BD0F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20BD0F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20BD220;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200);
                goto L_20BD224;
            }
            t12 = Pixelfactor.IP.Engine.StationDistanceCalculator.GetDistance(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200), this.nearestReferenceUnit, x22);
            local_48 = t12;
            if ((t12 & 0xff) == 0) {
                x0 = t12;
                goto L_20BCFE8;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(x21);
                goto L_20BD13C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(x21);
            L_20BD13C:
            t13 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t13 & 1) != 0) goto L_20BD168;
            if (t12 == 0) {
                x0 = t13;
                goto L_20BCFE8;
            }
            if (this.bestDistance <= local_4c) {
                x0 = t13;
                goto L_20BCFE8;
            }
            L_20BD168:
            MEM64(x21) = x22;
            IL2CPP_WRITE_BARRIER(x21, x22);
            t14 = System.Nullable<float>.get_Value((sp + 0x48));
            this.bestDistance = t14;
            goto L_20BCFE8;
            L_20BD18C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_20BD198:
            if (this.queuedSectors == 0) goto L_20BD1FC;
            if (MEM32(this.queuedSectors + 0x18) == 0) goto L_20BD1D0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = this.bestUnit;
                goto L_20BD1BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = this.bestUnit;
            L_20BD1BC:
            t15 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t15 & 1) == 0) goto L_20BD1D8;
            L_20BD1D0:
            this.isComplete = 1;
            L_20BD1D8:
            return;
            L_20BD1FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BD200:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BD204:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BD208:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BD20C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BD210:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BD214:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BD218:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BD21C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BD220:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BD224:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20BD284;
            L_20BD284:
            if (x1 != 1) {
                x20 = x0;
                goto L_20BD2B8;
            }
            t16 = __cxa_begin_catch(x0);
            t17 = __cxa_end_catch(t16);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t16) == 0) goto L_20BD198;
            il2cpp_helper_0xAF5570(MEM64(t16));
            x20 = x0;
            L_20BD2B8:
            x21 = 0;
            goto L_20BD2C4;
            L_20BD2C4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20BD2DC;
            _Unwind_Resume(x20);
            L_20BD2DC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20BD2E8 Offset: 0x20BD2E8
        public Unit get_BestUnit()
        {
            return this.bestUnit;
        }

        // RVA: 0x20BD2F0 Offset: 0x20BD2F0
        public bool get_IsComplete()
        {
            return this.isComplete;
        }

        // RVA: 0x20BD2F8 Offset: 0x20BD2F8
        public void .ctor()
        {
            if ((*(0x3B0BA0C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<Sector>));
                goto L_20BD338;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Sector>));
            *(0x3B0BA0C) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<Sector>));
            L_20BD338:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20BD37C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.queuedSectors = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            System.Object.ctor(this); // tail call
            return;
            L_20BD37C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
