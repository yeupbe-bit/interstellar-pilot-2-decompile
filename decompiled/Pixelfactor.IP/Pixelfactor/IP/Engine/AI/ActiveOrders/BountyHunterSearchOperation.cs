// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1907
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class BountyHunterSearchOperation
    {
        // ---- Fields ----
        private FactionBountyItem bestBountyBoardItem; // 0x10
        private float bestTargetScore; // 0x18
        private bool hasFinished; // 0x1C
        private Fleet fleet; // 0x20
        private List<BountyHunterSearchOperationItem> searchItems; // 0x28
        private ActiveBountyHunterOrder order; // 0x30
        private double ourNetWorth; // 0x38
        private Faction ourFaction; // 0x40

        // ---- Methods ----

        // RVA: 0x20BBD7C Offset: 0x20BBD7C
        public void Initialise(ActiveBountyHunterOrder order)
        {
            if ((*(0x3B0BA03) & 1) != 0) {
                x19 = this;
                x20 = order;
                goto L_20BBDAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<BountyHunterSearchOperationItem>.get_Count()));
            *(0x3B0BA03) = 1;
            L_20BBDAC:
            this.hasFinished = 0;
            this.bestBountyBoardItem = 0;
            IL2CPP_WRITE_BARRIER((this + 0x10), 0);
            this.order = order;
            MEM32((this + 0x30) - 0x18) = -0x800001;
            IL2CPP_WRITE_BARRIER((this + 0x30), order);
            if (MEM64((this + 0x30)) == 0) goto L_20BBE80;
            this.fleet = MEM64(MEM64((this + 0x30)) + 0x38);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(MEM64((this + 0x30)) + 0x38));
            if (MEM64((this + 0x20)) == 0) goto L_20BBE80;
            this.ourFaction = MEM64(MEM64((this + 0x20)) + 0x148);
            IL2CPP_WRITE_BARRIER((this + 0x40), MEM64(MEM64((this + 0x20)) + 0x148));
            if (MEM64((this + 0x40) - 0x20) == 0) goto L_20BBE80;
            if (MEM64(MEM64((this + 0x40) - 0x20) + 0x148) == 0) {
                x0 = MEM64(MEM64((this + 0x40) - 0x20) + 0x148);
                goto L_20BBE80;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetCachedNetWorth(MEM64(MEM64((this + 0x40) - 0x20) + 0x148));
            if (MEM64((this + 0x20)) == 0) {
                x0 = t1;
                goto L_20BBE80;
            }
            if (MEM64(MEM64((this + 0x20)) + 0x148) == 0) {
                x0 = t1;
                goto L_20BBE80;
            }
            this.ourNetWorth = ((((int)(MEM32(MEM64(MEM64((this + 0x20)) + 0x148) + 0x14C))) + ?) * (float)(t1));
            Pixelfactor.IP.Engine.AI.ActiveOrders.BountyHunterSearchOperation.PopulateSearchItems(this);
            if (this.searchItems == 0) goto L_20BBE80;
            if (MEM32(this.searchItems + 0x18) != 0) goto L_20BBE74;
            this.hasFinished = 1;
            L_20BBE74:
            return;
            L_20BBE80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BBED8 Offset: 0x20BBED8
        private void PopulateSearchItems()
        {
            if ((*(0x3B0BA04) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20BBF64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<BountyHunterSearchOperationItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<BountyHunterSearchOperationItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA04) = 1;
            L_20BBF64:
            local_28 = 0;
            local_30 = 0;
            local_18 = 0;
            local_20 = 0;
            if (this.searchItems == 0) goto L_20BC134;
            MEM32(this.searchItems + 0x18) = 0;
            MEM32(this.searchItems + 0x1C) = (MEM32(this.searchItems + 0x1C) + 1);
            if (MEM32(this.searchItems + 0x18) < 1) {
                x2 = MEM32(this.searchItems + 0x18);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20BBFA0;
            }
            System.Array.Clear(MEM64(this.searchItems + 0x10), 0, MEM32(this.searchItems + 0x18));
            x23 = &slot(typeof(UnityEngine.Object));
            L_20BBFA0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.ourFaction;
                goto L_20BBFB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.ourFaction;
            L_20BBFB4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20BC104;
            if (this.fleet == 0) {
                x0 = t1;
                goto L_20BC134;
            }
            if (MEM64(this.fleet + 0x148) == 0) {
                x0 = t1;
                goto L_20BC134;
            }
            if (MEM64(MEM64(this.fleet + 0x148) + 0x170) == 0) {
                x0 = MEM64(MEM64(this.fleet + 0x148) + 0x170);
                goto L_20BC134;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this.fleet + 0x148) + 0x170));
            local_20 = local_0;
            local_30 = local_10;
            x0 = t2;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<BountyHunterSearchOperationItem>.Add()));
            L_20BC01C:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20BC0F8;
            }
            if (local_10 == 0) {
                x0 = t3;
                goto L_20BC11C;
            }
            if (MEM64(local_10 + 0x28) == 0) {
                x0 = t3;
                goto L_20BC120;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(local_10 + 0x28);
                x21 = MEM64(MEM64(local_10 + 0x28) + 0x108);
                goto L_20BC050;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(local_10 + 0x28);
            x21 = MEM64(MEM64(local_10 + 0x28) + 0x108);
            L_20BC050:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20BC01C;
            }
            if (MEM64(x20 + 0x108) == 0) {
                x0 = t4;
                goto L_20BC124;
            }
            if (MEM64(MEM64(x20 + 0x108) + 0x28) == 0) {
                x0 = t4;
                goto L_20BC128;
            }
            if (MEM32(MEM64(MEM64(x20 + 0x108) + 0x28) + 0x18) < 1) {
                x0 = t4;
                goto L_20BC01C;
            }
            local_18 = x20;
            IL2CPP_WRITE_BARRIER((sp + 0x18), x20);
            if (this.searchItems == 0) goto L_20BC12C;
            MEM32(this.searchItems + 0x1C) = (MEM32(this.searchItems + 0x1C) + 1);
            if (MEM64(this.searchItems + 0x10) == 0) {
                x1 = x20;
                goto L_20BC130;
            }
            if (MEM64(this.searchItems + 0x18) >= MEM32(MEM64(this.searchItems + 0x10) + 0x18)) {
                x1 = x20;
                x21 = this.searchItems;
                x9 = MEM64(x25);
                goto L_20BC0E0;
            }
            MEM32(this.searchItems + 0x18) = (MEM64(this.searchItems + 0x18) + 1);
            MEM64((MEM64(this.searchItems + 0x10) + MEM64(this.searchItems + 0x18)) + 0x20) = x20;
            IL2CPP_WRITE_BARRIER(((MEM64(this.searchItems + 0x10) + MEM64(this.searchItems + 0x18)) + 0x20), 0);
            goto L_20BC01C;
            L_20BC0E0:
            System.Collections.Generic.List<BountyHunterSearchOperationItem>.AddWithResize(x21, x1);
            goto L_20BC01C;
            L_20BC0F8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20BC104:
            return;
            L_20BC11C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BC120:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BC124:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BC128:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BC12C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BC130:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BC134:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20BC15C;
            L_20BC15C:
            if (x1 != 1) {
                x19 = x0;
                goto L_20BC190;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_20BC104;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_20BC190:
            x20 = 0;
            goto L_20BC19C;
            L_20BC19C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20BC1B4;
            _Unwind_Resume(x19);
            L_20BC1B4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20BC1C0 Offset: 0x20BC1C0
        public void ProcessUntilCompletion()
        {
            if (this.hasFinished != 0) goto L_20BC1F0;
            f8 = *(0x2ADDD84);
            x19 = this;
            L_20BC1DC:
            Pixelfactor.IP.Engine.AI.ActiveOrders.BountyHunterSearchOperation.Process(this, x1);
            if (this.hasFinished == 0) goto L_20BC1DC;
            L_20BC1F0:
            return;
        }

        // RVA: 0x20BC1FC Offset: 0x20BC1FC
        public void Process(float elapsedTime)
        {
            if ((*(0x3B0BA05) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = elapsedTime;
                x19 = this;
                goto L_20BC230;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<BountyHunterSearchOperationItem>.get_Count()));
            *(0x3B0BA05) = 1;
            f8 = f0;
            L_20BC230:
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.BountyHunterSearchOperation.GetTradeSearchesPerFrame(x0, x1);
            if (t1 < 1) goto L_20BC274;
            x0 = t1;
            x20 = t1;
            L_20BC244:
            if (this.searchItems == 0) goto L_20BC284;
            if (MEM32(this.searchItems + 0x18) < 1) goto L_20BC26C;
            Pixelfactor.IP.Engine.AI.ActiveOrders.BountyHunterSearchOperation.ProcessNextItem(this);
            if (MEM32(this.searchItems + 0x18) != 1) {
                x20 = (x20 - 1);
                goto L_20BC244;
            }
            goto L_20BC274;
            L_20BC26C:
            this.hasFinished = 1;
            L_20BC274:
            return;
            L_20BC284:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BC288 Offset: 0x20BC288
        private int GetTradeSearchesPerFrame(float elapsedTime)
        {
            if ((*(0x3B0BA06) & 1) != 0) {
                f8 = f0;
                x1 = elapsedTime;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20BC2C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BA06) = 1;
            f8 = f0;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20BC2C0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_20BC2D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_20BC2D0:
            if (*(0x3B067FB) != 0) goto L_20BC2F0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20BC2F0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20BC304;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20BC304:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20BC388;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PerformanceSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_20BC388;
            }
            if (*(0x3B0729D) != 0) {
                f9 = MEM32(t1 + 0x3C);
                goto L_20BC340;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f9 = MEM32(t1 + 0x3C);
            L_20BC340:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f9 * f8);
                goto L_20BC35C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f9 * f8);
            L_20BC35C:
            return (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
            L_20BC388:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BC38C Offset: 0x20BC38C
        private void ProcessNextItem()
        {
            if ((*(0x3B0BA07) & 1) != 0) {
                x19 = this;
                goto L_20BC410;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionBountyItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<BountyHunterSearchOperationItem>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<BountyHunterSearchOperationItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA07) = 1;
            L_20BC410:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            local_1c = 0;
            if (this.searchItems == 0) {
                x0 = this.searchItems;
                goto L_20BC5FC;
            }
            t1 = System.Collections.Generic.List<BountyHunterSearchOperationItem>.get_Item(this.searchItems, 0);
            if (this.searchItems == 0) {
                x0 = t1;
                goto L_20BC5FC;
            }
            System.Collections.Generic.List<BountyHunterSearchOperationItem>.RemoveAt(this.searchItems, 0);
            if (this.fleet == 0) goto L_20BC5FC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(this.fleet + 0x148);
                goto L_20BC480;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = MEM64(this.fleet + 0x148);
            L_20BC480:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) != 0) goto L_20BC5D8;
            if (x20 == 0) {
                x0 = t2;
                goto L_20BC5FC;
            }
            if (MEM64(x20 + 0x108) == 0) {
                x0 = t2;
                goto L_20BC5FC;
            }
            if (MEM64(MEM64(x20 + 0x108) + 0x28) == 0) {
                x0 = MEM64(MEM64(x20 + 0x108) + 0x28);
                goto L_20BC5FC;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x20 + 0x108) + 0x28));
            local_20 = local_0;
            local_30 = local_10;
            x0 = t3;
            x20 = (this + 0x10);
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionBountyItem>.MoveNext()));
            L_20BC4E0:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20BC5CC;
            }
            if (x21 == 0) {
                x0 = t4;
                goto L_20BC5F4;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Bounty.FactionBountyItem.get_IsValid(x21);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20BC4E0;
            }
            if (this.order == 0) {
                x0 = this.order;
                goto L_20BC5F8;
            }
            t6 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder.IsTargetPilotValid(this.order, MEM64(x21 + 0x18));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20BC4E0;
            }
            t7 = Pixelfactor.IP.Engine.AI.ActiveOrders.BountyHunterSearchOperation.CanHuntBounty(this, x21, (sp + 0x1c));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20BC4E0;
            }
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_20BC600;
            }
            if (MEM64(this.fleet + 0x148) == 0) {
                x0 = this.fleet;
                goto L_20BC604;
            }
            t8 = Pixelfactor.IP.Engine.Fleet.GetHomeSectorOrCurrent(this.fleet);
            if (MEM64(MEM64(this.fleet + 0x148) + 0xA0) == 0) {
                x0 = t8;
                x1 = t8;
                goto L_20BC608;
            }
            t9 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetUniversePath(MEM64(MEM64(this.fleet + 0x148) + 0xA0), t8, MEM64(x21 + 0x28));
            if (t9 == 0) {
                x0 = t9;
                goto L_20BC4E0;
            }
            if (((MEM32(t9 + 0x10) >> 31) & 1) != 0) {
                x0 = t9;
                goto L_20BC4E0;
            }
            if (this.order == 0) {
                x0 = this.order;
                goto L_20BC60C;
            }
            t10 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetActualMaxJumpDist(this.order);
            if (MEM32(t9 + 0x10) >= t10) {
                x0 = t10;
                goto L_20BC4E0;
            }
            t11 = Pixelfactor.IP.Engine.AI.ActiveOrders.BountyHunterSearchOperation.GetBountyScore(this, x21, x2);
            if (MEM64(x20) == 0) {
                f8 = t11;
                goto L_20BC5B4;
            }
            if (t11 <= this.bestTargetScore) goto L_20BC4E0;
            f8 = t11;
            L_20BC5B4:
            MEM64(x20) = x21;
            IL2CPP_WRITE_BARRIER(x20, x21);
            this.bestTargetScore = f8;
            goto L_20BC4E0;
            L_20BC5CC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20BC5D8:
            return;
            L_20BC5F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BC5F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BC5FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BC600:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BC604:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BC608:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20BC60C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20BC648;
            L_20BC648:
            if (x1 != 1) {
                x19 = x0;
                goto L_20BC67C;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t12) == 0) goto L_20BC5D8;
            il2cpp_helper_0xAF5570(MEM64(t12));
            x19 = x0;
            L_20BC67C:
            x20 = 0;
            goto L_20BC688;
            L_20BC688:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20BC6A0;
            _Unwind_Resume(x19);
            L_20BC6A0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20BC6B8 Offset: 0x20BC6B8
        private bool CanHuntBounty(FactionBountyItem bountyBoardItem, out float odds)
        {
            if ((*(0x3B0BA08) & 1) != 0) {
                x0 = this;
                x1 = bountyBoardItem;
                x19 = odds;
                x2 = odds;
                x20 = this;
                x21 = bountyBoardItem;
                goto L_20BC6F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA08) = 1;
            L_20BC6F4:
            MEM32(odds) = 0;
            if (bountyBoardItem == 0) goto L_20BC8A4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(bountyBoardItem + 0x10);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20BC718;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(bountyBoardItem + 0x10);
            x24 = &slot(typeof(UnityEngine.Object));
            L_20BC718:
            t1 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t1 & 1) != 0) goto L_20BC81C;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(bountyBoardItem + 0x10);
                x23 = this.ourFaction;
                goto L_20BC744;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(bountyBoardItem + 0x10);
            x23 = this.ourFaction;
            L_20BC744:
            t2 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t2 & 1) != 0) goto L_20BC81C;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(bountyBoardItem + 0x28);
                goto L_20BC76C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(bountyBoardItem + 0x28);
            L_20BC76C:
            t3 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t3 & 1) != 0) goto L_20BC81C;
            if (this.ourFaction == 0) {
                x0 = this.ourFaction;
                goto L_20BC8A4;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(this.ourFaction, MEM64(bountyBoardItem + 0x10));
            if (t4 == 0) {
                x0 = t4;
                goto L_20BC7A8;
            }
            if (MEM32(t4 + 0x1C) < 0) goto L_20BC81C;
            x0 = t4;
            L_20BC7A8:
            if (MEM64(bountyBoardItem + 0x18) == 0) goto L_20BC8A4;
            if (this.ourFaction == 0) goto L_20BC8A4;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(MEM64(bountyBoardItem + 0x18) + 0x88);
                x23 = MEM64(this.ourFaction + 0x70);
                goto L_20BC7D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(MEM64(bountyBoardItem + 0x18) + 0x88);
            x23 = MEM64(this.ourFaction + 0x70);
            L_20BC7D0:
            t5 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t5 & 1) == 0) goto L_20BC834;
            if (this.ourFaction == 0) {
                x0 = t5;
                goto L_20BC8A4;
            }
            if (MEM64(this.ourFaction + 0x70) == 0) {
                x0 = t5;
                goto L_20BC8A4;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(MEM64(this.ourFaction + 0x70) + 0x110);
                goto L_20BC808;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(MEM64(this.ourFaction + 0x70) + 0x110);
            L_20BC808:
            t6 = UnityEngine.Object.op_Equality(x23, x22);
            if ((t6 & 1) == 0) goto L_20BC834;
            L_20BC81C:
            x0 = 0;
            L_20BC820:
            return x0;
            L_20BC834:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(bountyBoardItem + 0x40);
                goto L_20BC848;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(bountyBoardItem + 0x40);
            L_20BC848:
            t7 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t7 & 1) == 0) goto L_20BC89C;
            t8 = Pixelfactor.IP.Engine.AICombatProbabilityCalculator.GetSimpleFleetProbabilityAgainstUnitOrUnitFleet(this.fleet, MEM64(bountyBoardItem + 0x40));
            MEM32(odds) = t8;
            if (this.ourFaction == 0) goto L_20BC8A4;
            x0 = ((t8 + (MEM32(this.ourFaction + 0x14C) * *(0x2B421D8))) > ? ? 1 : 0);
            goto L_20BC820;
            L_20BC89C:
            x0 = 1;
            goto L_20BC820;
            L_20BC8A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BC6AC Offset: 0x20BC6AC
        private void OnNoMoreSearchItems()
        {
            this.hasFinished = 1;
            return;
        }

        // RVA: 0x20BC8A8 Offset: 0x20BC8A8
        private float GetBountyScore(FactionBountyItem bounty, float odds)
        {
            if (this.fleet == 0) {
                x0 = this;
                x1 = bounty;
                x2 = odds;
                goto L_20BC984;
            }
            if (bounty == 0) goto L_20BC984;
            if (MEM64(bounty + 0x18) == 0) goto L_20BC984;
            if (MEM64(MEM64(bounty + 0x18) + 0x68) == 0) goto L_20BC984;
            if (MEM64(this.fleet + 0x20) == 0) {
                x0 = MEM64(this.fleet + 0x20);
                goto L_20BC984;
            }
            t1 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(MEM64(this.fleet + 0x20), MEM64(MEM64(MEM64(bounty + 0x18) + 0x68) + 0x20));
            if (this.fleet == 0) {
                x0 = t1;
                goto L_20BC984;
            }
            if (MEM64(this.fleet + 0x148) == 0) {
                x0 = t1;
                goto L_20BC984;
            }
            return t1;
            L_20BC984:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BC9A8 Offset: 0x20BC9A8
        public static float GetBountyScore(float bounty, float odds, float jumpDist, float greed)
        {
            return bounty;
        }

        // RVA: 0x20BCA10 Offset: 0x20BCA10
        public FactionBountyItem get_Result()
        {
            return this.bestBountyBoardItem;
        }

        // RVA: 0x20BCA18 Offset: 0x20BCA18
        public bool get_HasFinished()
        {
            return this.hasFinished;
        }

        // RVA: 0x20BCA20 Offset: 0x20BCA20
        public void .ctor()
        {
            if ((*(0x3B0BA09) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<BountyHunterSearchOperationItem>));
                goto L_20BCA60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<BountyHunterSearchOperationItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<BountyHunterSearchOperationItem>));
            *(0x3B0BA09) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<BountyHunterSearchOperationItem>));
            L_20BCA60:
            this.bestTargetScore = -0x800001;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20BCAB0;
            System.Collections.Generic.List<BountyHunterSearchOperationItem>.ctor(x0, 0x64);
            this.searchItems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            System.Object.ctor(this); // tail call
            return;
            L_20BCAB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
