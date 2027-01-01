// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1937
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAIMercenary : FactionAIBase
    {
        // ---- Fields ----
        private static List<Faction> tempFactionCache; // 0x0
        private UnitSearchOperation searchForFriendlyStationOperation; // 0x118
        private float lastTimeRaisedSalesPitchDialog; // 0x120
        public const int DefaultHireHours = 3;

        // ---- Methods ----

        // RVA: 0x20E5284 Offset: 0x20E5284
        public override FactionAIType get_AIType()
        {
            return 7;
        }

        // RVA: 0x20E528C Offset: 0x20E528C
        protected override void AssignOrdersToWarFleet(Fleet fleet)
        {
            if ((*(0x3B0BB76) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x20 = this;
                goto L_20E52FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Fleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<WaitOrder>()));
            *(0x3B0BB76) = 1;
            L_20E52FC:
            if (MEM64(this + 0x60) == 0) goto L_20E53F8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this + 0x60) + 0x10);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20E5320;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(MEM64(this + 0x60) + 0x10);
            x22 = &slot(typeof(UnityEngine.Object));
            L_20E5320:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20E5400;
            if (x21 == 0) {
                x0 = t1;
                goto L_20E54B0;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIMercenary.TryAssignFleetToProtectHiringPerson(this, fleet, MEM64(x21 + 0x88));
            if ((t2 & 1) != 0) goto L_20E5400;
            if (MEM64(x21 + 0x1A8) == 0) {
                x0 = MEM64(x21 + 0x1A8);
                goto L_20E54B0;
            }
            if (MEM32(MEM64(x21 + 0x1A8) + 0x18) < 1) goto L_20E5400;
            t3 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(x21 + 0x1A8));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t3;
                goto L_20E5388;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t3;
            L_20E5388:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_20E5400;
            if (x21 == 0) {
                x0 = t4;
                goto L_20E54B0;
            }
            t5 = Pixelfactor.IP.Engine.Fleet.get_IsMobile(x21);
            if ((t5 & 1) == 0) goto L_20E5400;
            if (MEM64(x21 + 0x128) == 0) {
                x0 = MEM64(x21 + 0x128);
                goto L_20E54B0;
            }
            if (MEM32(MEM64(x21 + 0x128) + 0x18) < 1) goto L_20E5400;
            t6 = System.Collections.Generic.List<object>.get_Item(MEM64(x21 + 0x128), 0);
            if (t6 == 0) {
                x0 = t6;
                goto L_20E54B0;
            }
            return Pixelfactor.IP.Engine.Factions.FactionAIMercenary.TryAssignFleetToProtectHiringPerson(this, fleet, MEM64(t6 + 0x140)); // tail call
            L_20E53F8:
            if (this.searchForFriendlyStationOperation == 0) goto L_20E5410;
            L_20E5400:
            return;
            L_20E5410:
            t7 = UnityEngine.Random.get_value();
            if (t7 >= 0) goto L_20E543C;
            Pixelfactor.IP.Engine.Factions.FactionAIMercenary.StartSearchForFriendlyStation(this, fleet); // tail call
            return;
            L_20E543C:
            t8 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            t9 = UnityEngine.Random.Range(0, x1);
            if (t8 == 0) goto L_20E54B0;
            MEM32(t8 + 0x54) = t9;
            if (fleet == 0) goto L_20E54B0;
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(fleet, t8, 1);
            Pixelfactor.IP.Engine.Fleet.AssignNextOrder(fleet);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnFleetOrdered(this, fleet); // tail call
            return;
            L_20E54B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E57A4 Offset: 0x20E57A4
        public override void SetFleetSettings(Fleet fleet)
        {
            Pixelfactor.IP.Engine.Factions.FactionAIBase.SetFleetSettings(this, fleet);
            if (MEM64(this + 0x60) != 0) goto L_20E57D4;
            if (fleet == 0) goto L_20E57E0;
            if (MEM64(fleet + 0xC8) == 0) goto L_20E57E0;
            MEM8(MEM64(fleet + 0xC8) + 0x2C) = 0;
            L_20E57D4:
            return;
            L_20E57E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E57E4 Offset: 0x20E57E4
        protected override bool CanClaimUnit(Unit scanned)
        {
            return (MEM64(this + 0x60) == 0 ? 1 : 0);
        }

        // RVA: 0x20E54B4 Offset: 0x20E54B4
        public bool TryAssignFleetToProtectHiringPerson(Fleet mercenaryFleet, Person hiringPerson)
        {
            if ((*(0x3B0BB77) & 1) != 0) {
                x1 = mercenaryFleet;
                x19 = mercenaryFleet;
                x2 = hiringPerson;
                x20 = hiringPerson;
                x21 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20E550C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorTarget));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ProtectOrder>()));
            *(0x3B0BB77) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20E550C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20E551C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20E551C:
            t1 = UnityEngine.Object.op_Equality(hiringPerson, 0);
            if ((t1 & 1) != 0) goto L_20E55BC;
            if (hiringPerson == 0) {
                x0 = t1;
                goto L_20E5664;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(hiringPerson + 0x68);
                goto L_20E5548;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(hiringPerson + 0x68);
            L_20E5548:
            t2 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t2 & 1) != 0) goto L_20E55BC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(this + 0xA8);
                x22 = MEM64(hiringPerson + 0x88);
                goto L_20E5574;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(this + 0xA8);
            x22 = MEM64(hiringPerson + 0x88);
            L_20E5574:
            t3 = UnityEngine.Object.op_Equality(x22, x21);
            if ((t3 & 1) != 0) goto L_20E55BC;
            if (MEM64(hiringPerson + 0x68) == 0) {
                x0 = t3;
                goto L_20E5664;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(hiringPerson + 0x68) + 0xA8);
                x22 = MEM64(hiringPerson + 0x88);
                goto L_20E55A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(hiringPerson + 0x68) + 0xA8);
            x22 = MEM64(hiringPerson + 0x88);
            L_20E55A8:
            t4 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20E55D4;
            }
            L_20E55BC:
            x20 = 0;
            L_20E55C0:
            return x20;
            L_20E55D4:
            if (mercenaryFleet == 0) goto L_20E5664;
            Pixelfactor.IP.Engine.Fleet.ClearOrders(mercenaryFleet);
            t5 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t5 == 0) {
                x0 = t5;
                goto L_20E5664;
            }
            MEM32(t5 + 0x48) = -1;
            MEM8(t5 + 0x28) = 0;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.SectorTarget));
            if (x0 == 0) goto L_20E5664;
            Pixelfactor.IP.Engine.SectorTarget.ctor(x0);
            MEM64(x0 + 0x40) = MEM64(x20 + 0x68);
            IL2CPP_WRITE_BARRIER((x0 + 0x40), MEM64(x20 + 0x68));
            MEM64(t5 + 0x70) = x0;
            IL2CPP_WRITE_BARRIER((t5 + 0x70), x0);
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(mercenaryFleet, t5, 1);
            x20 = 1;
            goto L_20E55C0;
            L_20E5664:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E57F4 Offset: 0x20E57F4
        protected override void updateHeavy()
        {
            if ((*(0x3B0BB78) & 1) != 0) {
                x19 = this;
                goto L_20E5830;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB78) = 1;
            L_20E5830:
            local_8 = 0;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.updateHeavy(this);
            if (MEM64(this + 0x60) == 0) goto L_20E5860;
            Pixelfactor.IP.Engine.Factions.FactionAIMercenary.UpdateWhenHired(this);
            L_20E5850:
            return;
            L_20E5860:
            t1 = UnityEngine.Random.get_value();
            if (t1 >= 0) {
                f0 = t1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20E5938;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIMercenary.GetFirstValidOrderableFleet(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20E58A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20E58A4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_20E5850;
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIMercenary.CheckForNearbyMercenaries(t3, x20);
            if ((t4 & 1) == 0) goto L_20E5850;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20E58D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20E58D4:
            if (*(0x3B067FB) != 0) goto L_20E58F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20E58F4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20E5908;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20E5908:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20E5A64;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20E5A68;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x1BC) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x1BC) + 1);
            Pixelfactor.IP.Engine.Factions.FactionAIMercenary.StartSearchForFriendlyStation(this, x20);
            goto L_20E5850;
            L_20E5938:
            if (f0 <= *(0x2B42588)) goto L_20E5850;
            t5 = Pixelfactor.IP.Engine.Factions.FactionAIMercenary.GetFirstValidOrderableFleet(this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t5;
                goto L_20E5964;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t5;
            L_20E5964:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_20E5850;
            if (x20 == 0) {
                x0 = t6;
                goto L_20E5A60;
            }
            if (MEM8(x20 + 0x160) != 0) goto L_20E5850;
            t7 = Pixelfactor.IP.Engine.Factions.FactionAIMercenary.TryOfferServices(this, x20, (sp + 8));
            if ((t7 & 1) == 0) goto L_20E5850;
            t8 = Pixelfactor.IP.Engine.Factions.FactionAIMercenary.TryAssignFleetToProtectHiringPerson(this, x20, 0);
            if ((t8 & 1) == 0) goto L_20E5850;
            if (0 == 0) {
                x0 = t8;
                goto L_20E5A6C;
            }
            if (*(0x88) == 0) {
                x0 = t8;
                goto L_20E5A70;
            }
            if (MEM64(*(0x88) + 0x1A0) == 0) {
                x0 = MEM64(*(0x88) + 0x1A0);
                goto L_20E5A74;
            }
            t9 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetHiredMercenaryHours(MEM64(*(0x88) + 0x1A0), x20, this);
            if (t9 <= 0) goto L_20E5850;
            if (0 == 0) {
                x0 = t9;
                goto L_20E5A78;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIMercenary.OnHired(this, x20, *(0x88), x3);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20E5A08;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20E5A08:
            if (*(0x3B067FB) != 0) goto L_20E5A28;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20E5A28:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20E5A3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20E5A3C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20E5A7C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20E5A80;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x1C0) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x1C0) + 1);
            goto L_20E5850;
            L_20E5A60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E5A64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E5A68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E5A6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E5A70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E5A74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E5A78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E5A7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E5A80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20E5AD0;
            L_20E5AD0:
            if (x1 != 1) {
                x20 = x0;
                goto L_20E5BF4;
            }
            t10 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(object));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x20 = t10;
                goto L_20E5B2C;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) goto L_20E5B20;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_20E5B20:
            x0 = &slot("Mercenary failed to offer services" /* string literal */);
            goto L_20E5BB8;
            L_20E5B2C:
            t11 = __cxa_allocate_exception(8);
            MEM64(t11) = MEM64(x20);
            t12 = __cxa_throw(t11);
            x0 = t12;
            goto L_20E5BEC;
            L_20E5BB8:
            il2cpp_helper_0xB0E95C(x0);
            UnityEngine.Debug.LogError(x0, this);
            goto L_20E5850;
            L_20E5BEC:
            __cxa_end_catch(x0);
            x20 = x0;
            L_20E5BF4:
            t13 = _Unwind_Resume(x20);
            il2cpp_helper_0x8B290C(t13);
        }

        // RVA: 0x20E6788 Offset: 0x20E6788
        public void OnHired(Fleet mercenaryFleet, float numHours, Faction hiringFaction)
        {
            if ((*(0x3B0BB79) & 1) != 0) {
                f8 = f0;
                x1 = mercenaryFleet;
                x19 = mercenaryFleet;
                x2 = numHours;
                x20 = numHours;
                x21 = this;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Factions.MercenaryHireInfo));
                x3 = hiringFaction;
                goto L_20E680C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.MercenaryHireInfo));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BB79) = 1;
            f8 = f0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Factions.MercenaryHireInfo));
            L_20E680C:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_20E6C70;
            Pixelfactor.IP.Engine.Factions.MercenaryHireInfo.ctor(x0);
            MEM64(x0 + 0x10) = numHours;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), numHours);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = x0;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20E684C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = x0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20E684C:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_20E686C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_20E686C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20E6880;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20E6880:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20E6C70;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f9 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20E68A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f9 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20E68A8:
            if (*(0x3B07B16) != 0) goto L_20E68C8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20E68C8:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_20E68DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_20E68DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20E6C70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20E6C70;
            MEM64(x22 + 0x18) = (f9 + ((int)((((f8 * 0x42700000) * 0x42700000) / MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2E4)))));
            Pixelfactor.IP.Engine.Factions.FactionAIBase.set_MercenaryHireInfo(this, x22);
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIMercenary.GetHourlyRate(this, mercenaryFleet, numHours);
            if (*(0x3B06C10) != 0) {
                f9 = (float)(t1);
                goto L_20E6958;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f9 = (float)(t1);
            L_20E6958:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f9 * f8);
                x0 = typeof(System.Math);
                goto L_20E6974;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f9 * f8);
            L_20E6974:
            t2 = modf((sp + 0x38));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                x0 = t2;
                goto L_20E69A4;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                x0 = t2;
                goto L_20E69CC;
            }
            f0 = local_38;
            f1 = ?;
            x0 = t2;
            goto L_20E69B8;
            L_20E69A4:
            if (f0 != ?) {
                f1 = ?;
                goto L_20E69D8;
            }
            f0 = local_38;
            f1 = ?;
            L_20E69B8:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_20E69E0;
            L_20E69CC:
            f0 = ((int)((f8 + f1)));
            goto L_20E69E0;
            L_20E69D8:
            f0 = ((int)((f8 + f1)));
            L_20E69E0:
            if (numHours == 0) goto L_20E6C70;
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(numHours);
            if ((t3 & 1) == 0) {
                x22 = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
                goto L_20E6A78;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
                goto L_20E6A1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            L_20E6A1C:
            if (MEM8(x24 + 0x7FB) != 0) goto L_20E6A38;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_20E6A38:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20E6A4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20E6A4C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20E6C70;
            }
            Pixelfactor.IP.Engine.EngineASX.AddCreditsToPlayerFactionWithMsg(MEM64(MEM64(x0 + 0xB8) + 0x10), (-x22), 9, MEM64(this + 0xA8), 0, 0);
            goto L_20E6AA4;
            L_20E6A78:
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(numHours, (-x22), 9, MEM64(this + 0xA8), 0, 0, 0, 0);
            L_20E6AA4:
            if (MEM64(this + 0xA8) == 0) {
                x0 = MEM64(this + 0xA8);
                goto L_20E6C70;
            }
            Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(MEM64(this + 0xA8), numHours);
            Pixelfactor.IP.Engine.Factions.Faction.GetOrCreateAttitude(numHours, MEM64(this + 0xA8));
            UnityEngine.Random.Range(0, x1);
            if (MEM64(this + 0xA8) == 0) goto L_20E6C70;
            Pixelfactor.IP.Engine.Factions.Faction.ChangeOpinion(MEM64(this + 0xA8), numHours, 0);
            if (MEM64(this + 0xA8) == 0) {
                x0 = MEM64(this + 0xA8);
                goto L_20E6C70;
            }
            Pixelfactor.IP.Engine.Factions.Faction.RemoveRecentDamageFrom(MEM64(this + 0xA8), numHours);
            Pixelfactor.IP.Engine.Factions.Faction.RemoveRecentDamageFrom(numHours, MEM64(this + 0xA8));
            if (MEM64(this + 0xA8) == 0) {
                x0 = MEM64(this + 0xA8);
                goto L_20E6C70;
            }
            Pixelfactor.IP.Engine.Factions.Faction.SetNeutralityWith(MEM64(this + 0xA8), numHours, 1);
            Pixelfactor.IP.Engine.Factions.Faction.SetNeutralityWith(numHours, MEM64(this + 0xA8), 1);
            if (mercenaryFleet == 0) goto L_20E6C70;
            if (MEM8(mercenaryFleet + 0x18) == 0) goto L_20E6C50;
            t4 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(mercenaryFleet);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t4;
                goto L_20E6B80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t4;
            L_20E6B80:
            t5 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t5 & 1) == 0) goto L_20E6C50;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_20E6BAC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20E6BAC:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(x19);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = t6;
                goto L_20E6BD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = t6;
            L_20E6BD0:
            if (MEM8(x24 + 0x7FB) != 0) goto L_20E6BEC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_20E6BEC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20E6C00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20E6C00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20E6C70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) == 0) goto L_20E6C70;
            if (x19 == 0) goto L_20E6C70;
            Pixelfactor.IP.Engine.Person.RaiseDialogEvent(x19, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) + 0xF8), 0, 0); // tail call
            return;
            L_20E6C50:
            return;
            L_20E6C70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E5EA8 Offset: 0x20E5EA8
        private Fleet GetFirstValidOrderableFleet()
        {
            if ((*(0x3B0BB7A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20E5EF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB7A) = 1;
            L_20E5EF8:
            if (MEM64(this + 0xA8) == 0) goto L_20E5F98;
            if (MEM64(MEM64(this + 0xA8) + 0x1A8) == 0) {
                x0 = MEM64(MEM64(this + 0xA8) + 0x1A8);
                goto L_20E5F98;
            }
            if (MEM32(MEM64(MEM64(this + 0xA8) + 0x1A8) + 0x18) < 1) goto L_20E5F84;
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(this + 0xA8) + 0x1A8), 0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_20E5F48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_20E5F48:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_20E5F84;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xE0) != 0) goto L_20E5F74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20E5F74:
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOrderFleet(x19);
            if ((t3 & 1) != 0) goto L_20E5F88;
            L_20E5F84:
            x19 = 0;
            L_20E5F88:
            return x19;
            L_20E5F98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E6E20 Offset: 0x20E6E20
        protected override void UpdateLight()
        {
            if ((*(0x3B0BB7B) & 1) != 0) {
                x19 = 0x3b0b000;
                x20 = this;
                goto L_20E6EA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MoveToOrder>()));
            *(0x3B0BB7B) = 1;
            x19 = 0x3b0b000;
            L_20E6EA4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.UpdateLight(this);
            if (this.searchForFriendlyStationOperation == 0) goto L_20E7034;
            if (MEM8(this.searchForFriendlyStationOperation + 0x18) == 0) {
                x21 = this.searchForFriendlyStationOperation;
                goto L_20E7000;
            }
            if (MEM64(this + 0x60) != 0) {
                x19 = (this + 0x118);
                goto L_20E7024;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = (this + 0x118);
                x21 = MEM64(this.searchForFriendlyStationOperation + 0x20);
                goto L_20E6EF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = (this + 0x118);
            x21 = MEM64(this.searchForFriendlyStationOperation + 0x20);
            L_20E6EF0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20E7024;
            if (MEM64(this + 0xA8) == 0) {
                x0 = t1;
                goto L_20E705C;
            }
            if (MEM64(MEM64(this + 0xA8) + 0x1A8) == 0) {
                x0 = MEM64(MEM64(this + 0xA8) + 0x1A8);
                goto L_20E705C;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this + 0xA8) + 0x1A8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            x26 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MoveToOrder>()));
            x27 = 1;
            L_20E6F5C:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20E7018;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20E6F80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20E6F80:
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOrderFleet(x21);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20E6F5C;
            }
            t5 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (MEM64(x19) == 0) {
                x0 = t5;
                goto L_20E7050;
            }
            t6 = Pixelfactor.IP.Engine.SectorTarget.FromUnit(MEM64(MEM64(x19) + 0x20));
            if (t5 == 0) {
                x0 = t6;
                x1 = t6;
                goto L_20E7054;
            }
            MEM64(t5 + 0x70) = t6;
            IL2CPP_WRITE_BARRIER((t5 + 0x70), t6);
            MEM8(t5 + 0x58) = x27;
            if (x21 == 0) goto L_20E7058;
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(x21, t5, 1);
            Pixelfactor.IP.Engine.Fleet.AssignNextOrder(x21);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnFleetOrdered(this, x21);
            goto L_20E6F5C;
            L_20E7000:
            UnityEngine.Time.get_deltaTime();
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.Process(x21, 0);
            goto L_20E7034;
            L_20E7018:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20E7024:
            MEM64(x19) = 0;
            IL2CPP_WRITE_BARRIER(x19, 0);
            L_20E7034:
            return;
            L_20E7050:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E7054:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E7058:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E705C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20E7088;
            L_20E7088:
            if (x1 != 1) {
                x20 = x0;
                goto L_20E70BC;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_20E7024;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x20 = x0;
            L_20E70BC:
            x21 = 0;
            goto L_20E70C8;
            L_20E70C8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20E70E0;
            _Unwind_Resume(x20);
            L_20E70E0:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20E5668 Offset: 0x20E5668
        private void StartSearchForFriendlyStation(Fleet fleet)
        {
            if ((*(0x3B0BB7C) & 1) != 0) {
                x1 = fleet;
                x19 = this;
                x20 = fleet;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation));
                goto L_20E56BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary.<StartSearchForFriendlyStation>b__12_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, float, Nullable<float>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation));
            *(0x3B0BB7C) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation));
            L_20E56BC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20E57A0;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.ctor(x0);
            this.searchForFriendlyStationOperation = x0;
            IL2CPP_WRITE_BARRIER((this + 0x118), x0);
            if (this.searchForFriendlyStationOperation == 0) goto L_20E57A0;
            MEM8(this.searchForFriendlyStationOperation + 0xA0) = 1;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, float, Nullable<float>>));
            if (x0 == 0) goto L_20E57A0;
            System.Func<object, float, Nullable<float>>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary.<StartSearchForFriendlyStation>b__12_0()));
            MEM64(this.searchForFriendlyStationOperation + 0x98) = x0;
            IL2CPP_WRITE_BARRIER((this.searchForFriendlyStationOperation + 0x98), x0);
            if (fleet == 0) goto L_20E57A0;
            t1 = Pixelfactor.IP.Engine.Fleet.get_HomeSector(fleet);
            t2 = INDIRECT_CALL(MEM64(MEM64(fleet) + 0x1B8))(fleet, MEM64(MEM64(fleet) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM64(fleet + 0xC8) == 0) {
                x0 = t2;
                goto L_20E57A0;
            }
            if (this.searchForFriendlyStationOperation == 0) {
                x0 = t2;
                goto L_20E57A0;
            }
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.InitialiseAndStartSearch(this.searchForFriendlyStationOperation, MEM64(fleet + 0x20), t1, MEM64(this + 0xA8), (MEM32(MEM64(fleet + 0xC8) + 0x34) < 3 ? MEM32(MEM64(fleet + 0xC8) + 0x34) : 3), 0); // tail call
            return;
            L_20E57A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E70EC Offset: 0x20E70EC
        private bool CanMercenaryBeHiredByNpcFaction(Fleet ourFleet, Fleet targetFleet, Faction faction)
        {
            if (faction == 0) {
                x0 = this;
                x1 = ourFleet;
                x2 = targetFleet;
                x3 = faction;
                goto L_20E7158;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsAIFactionType(faction);
            if ((t1 & 1) == 0) goto L_20E7144;
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = MEM64(faction + 0x1A0);
                goto L_20E7158;
            }
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.RequestHireMercenary(MEM64(faction + 0x1A0), ourFleet, targetFleet, this); // tail call
            L_20E7144:
            return 0;
            L_20E7158:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E627C Offset: 0x20E627C
        private bool TryOfferServices(Fleet ourFleet, out Person hiringPerson)
        {
            if ((*(0x3B0BB7D) & 1) != 0) {
                x19 = hiringPerson;
                x2 = hiringPerson;
                x20 = ourFleet;
                x21 = this;
                goto L_20E6300;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BB7D) = 1;
            L_20E6300:
            MEM64(hiringPerson) = 0;
            IL2CPP_WRITE_BARRIER(hiringPerson, 0);
            if (ourFleet == 0) goto L_20E6780;
            t1 = UnityEngine.Component.get_transform(ourFleet);
            if (t1 == 0) {
                x0 = t1;
                goto L_20E6780;
            }
            UnityEngine.Transform.get_position(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20E635C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20E635C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8));
                goto L_20E6378;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(MEM64(x0 + 0xB8));
            L_20E6378:
            if (*(0x3B07B16) != 0) goto L_20E6398;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20E6398:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20E63AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20E63AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20E6780;
            t2 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2AC));
            t3 = UnityEngine.Physics.OverlapSphereNonAlloc(x22, t2, 2, 0, x4);
            if (t3 < 2) goto L_20E675C;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x22 = t3;
                goto L_20E640C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            x22 = t3;
            L_20E640C:
            t4 = UnityEngine.Random.Range(0, x22);
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = t4;
                goto L_20E6780;
            }
            if (t4 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) {
                x0 = t4;
                goto L_20E6784;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64((MEM64(MEM64(x0 + 0xB8)) + t4) + 0x20);
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_20E6458;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64((MEM64(MEM64(x0 + 0xB8)) + t4) + 0x20);
            x26 = &slot(typeof(UnityEngine.Object));
            L_20E6458:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) goto L_20E675C;
            if (x22 == 0) {
                x0 = t5;
                goto L_20E6780;
            }
            t6 = UnityEngine.Component.GetComponent<object>(x22);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t6;
                goto L_20E649C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t6;
            L_20E649C:
            t7 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t7 & 1) == 0) goto L_20E675C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x27 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20E64C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20E64C8:
            t8 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(x22);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t8;
                goto L_20E64EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t8;
            L_20E64EC:
            t9 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t9 & 1) == 0) goto L_20E675C;
            if (x22 == 0) {
                x0 = t9;
                goto L_20E6780;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0x88);
                goto L_20E6518;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = MEM64(x22 + 0x88);
            L_20E6518:
            t10 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t10 & 1) == 0) goto L_20E675C;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0x88);
                x24 = MEM64(this + 0xA8);
                goto L_20E6544;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = MEM64(x22 + 0x88);
            x24 = MEM64(this + 0xA8);
            L_20E6544:
            t11 = UnityEngine.Object.op_Inequality(x23, x24);
            if ((t11 & 1) == 0) goto L_20E675C;
            if (MEM64(x22 + 0x88) == 0) {
                x0 = MEM64(x22 + 0x88);
                goto L_20E6780;
            }
            t12 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(x22 + 0x88), MEM64(this + 0xA8));
            if ((t12 & 1) != 0) goto L_20E675C;
            t13 = Pixelfactor.IP.Engine.PersonExtensions.GetFleet(x22);
            if (MEM8(ourFleet + 0x18) == 0) {
                x23 = t13;
                goto L_20E6684;
            }
            t14 = UnityEngine.Time.get_time();
            if (t14 <= (this.lastTimeRaisedSalesPitchDialog + ?)) {
                x23 = t13;
                goto L_20E6684;
            }
            t15 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(ourFleet);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = t13;
                x24 = t15;
                goto L_20E65C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = t13;
            x24 = t15;
            L_20E65C8:
            t16 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t16 & 1) == 0) goto L_20E6684;
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_20E65EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_20E65EC:
            t17 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(x24);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = t17;
                goto L_20E6610;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = t17;
            L_20E6610:
            if (*(0x3B067FB) != 0) goto L_20E6630;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20E6630:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_20E6644;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_20E6644:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20E6780;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) == 0) goto L_20E6780;
            if (x24 == 0) goto L_20E6780;
            Pixelfactor.IP.Engine.Person.RaiseDialogEvent(x24, MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2B8) + 0xF0), 0, 0);
            t18 = UnityEngine.Time.get_time();
            this.lastTimeRaisedSalesPitchDialog = t18;
            L_20E6684:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_20E6694;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_20E6694:
            t19 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t19 & 1) == 0) goto L_20E675C;
            if (x23 == 0) {
                x0 = t19;
                goto L_20E6780;
            }
            t20 = Pixelfactor.IP.Engine.Fleet.GetCachedMinMoveSpeed(x23);
            t21 = Pixelfactor.IP.Engine.Fleet.GetCachedMinMoveSpeed(ourFleet);
            if (t20 >= 0) goto L_20E675C;
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_20E66EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_20E66EC:
            t22 = UnityEngine.Object.op_Inequality(x23, ourFleet);
            if ((t22 & 1) == 0) goto L_20E675C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary) + 0xE0) != 0) goto L_20E6718;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary));
            L_20E6718:
            t23 = Pixelfactor.IP.Engine.Factions.FactionAIMercenary.CanFleetBeHiredAsMercenaryByPerson(this, ourFleet, x22);
            if ((t23 & 1) == 0) goto L_20E675C;
            t24 = Pixelfactor.IP.Engine.Factions.FactionAIMercenary.CanMercenaryBeHiredByNpcFaction(this, ourFleet, x23, MEM64(x22 + 0x88));
            if ((t24 & 1) == 0) goto L_20E675C;
            MEM64(hiringPerson) = x22;
            IL2CPP_WRITE_BARRIER(hiringPerson, x22);
            x0 = 1;
            goto L_20E6760;
            L_20E675C:
            x0 = 0;
            L_20E6760:
            return x0;
            L_20E6780:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E6784:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x20E5F9C Offset: 0x20E5F9C
        private bool CheckForNearbyMercenaries(Fleet fleet)
        {
            if ((*(0x3B0BB7E) & 1) != 0) {
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                goto L_20E6010;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BB7E) = 1;
            L_20E6010:
            if (fleet == 0) goto L_20E6274;
            t1 = UnityEngine.Component.get_transform(fleet);
            if (t1 == 0) {
                x0 = t1;
                goto L_20E6274;
            }
            UnityEngine.Transform.get_position(t1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20E605C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20E605C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8));
                goto L_20E6078;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8));
            L_20E6078:
            if (*(0x3B07B16) != 0) goto L_20E6098;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20E6098:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20E60AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20E60AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20E6274;
            t2 = UnityEngine.LayerMask.op_Implicit(MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2AC));
            t3 = UnityEngine.Physics.OverlapSphereNonAlloc(x20, t2, 2, 0, x4);
            if (t3 < 1) goto L_20E6244;
            x20 = t3;
            x25 = 0;
            x26 = &slot(methodof(UnityEngine.Component.GetComponent<Unit>()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20E6114:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20E6128;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20E6128:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_20E6274;
            if (x25 >= MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) goto L_20E6278;
            if (MEM64((MEM64(MEM64(x0 + 0xB8)) + x25) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(x0 + 0xB8)) + x25) + 0x20);
                goto L_20E6274;
            }
            t4 = UnityEngine.Component.GetComponent<object>(MEM64((MEM64(MEM64(x0 + 0xB8)) + x25) + 0x20));
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x21 = t4;
                goto L_20E616C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x21 = t4;
            L_20E616C:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_20E6238;
            if (x21 == 0) {
                x0 = t5;
                goto L_20E6274;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x20);
                x23 = MEM64(fleet + 0x20);
                goto L_20E619C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = MEM64(x21 + 0x20);
            x23 = MEM64(fleet + 0x20);
            L_20E619C:
            t6 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t6 & 1) == 0) goto L_20E6238;
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_20E61C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_20E61C0:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x21);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t7;
                goto L_20E61E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t7;
            L_20E61E4:
            t8 = UnityEngine.Object.op_Inequality(x22, fleet);
            if ((t8 & 1) == 0) goto L_20E6238;
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_20E6208;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_20E6208:
            t9 = Pixelfactor.IP.Engine.UnitExtensions.IsMercenary(x21);
            if ((t9 & 1) == 0) goto L_20E6238;
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_20E6228;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_20E6228:
            t10 = Pixelfactor.IP.Engine.UnitExtensions.HasNoFleetOrders(x21);
            if ((t10 & 1) != 0) goto L_20E626C;
            L_20E6238:
            if (x20 != (x25 + 1)) {
                x25 = (x25 + 1);
                goto L_20E6114;
            }
            L_20E6244:
            x0 = 0;
            L_20E6248:
            return x0;
            L_20E626C:
            x0 = 1;
            goto L_20E6248;
            L_20E6274:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E6278:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x20E5C00 Offset: 0x20E5C00
        private void UpdateWhenHired()
        {
            if ((*(0x3B0BB7F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20E5C74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB7F) = 1;
            L_20E5C74:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM64(this + 0x60) == 0) goto L_20E5E28;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x60) + 0x10);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary));
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20E5CA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x60) + 0x10);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary));
            x22 = &slot(typeof(UnityEngine.Object));
            L_20E5CA8:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if (MEM32(MEM64(x21) + 0xE0) == 0) {
                x20 = t1;
                x8 = MEM64(x21);
                goto L_20E5CD0;
            }
            if ((t1 & 1) == 0) goto L_20E5CDC;
            goto L_20E5CF8;
            L_20E5CD0:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            if ((x20 & 1) != 0) goto L_20E5CF8;
            L_20E5CDC:
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIMercenary.IsHostileWithMercenaryHirer(this);
            if (MEM32(MEM64(x21) + 0xE0) == 0) {
                x20 = t2;
                x8 = MEM64(x21);
                goto L_20E5D20;
            }
            if ((t2 & 1) == 0) goto L_20E5D2C;
            L_20E5CF8:
            Pixelfactor.IP.Engine.Factions.FactionAIMercenary.ClearMercenaryHireInfo(this);
            Pixelfactor.IP.Engine.Factions.FactionAIMercenary.OrderMercenaryAfterHire(this);
            L_20E5D08:
            return;
            L_20E5D20:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            if ((x20 & 1) != 0) goto L_20E5CF8;
            L_20E5D2C:
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIMercenary.MercenaryHireTimeExpired(this);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20E5D60;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20E5D48;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20E5D48:
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIMercenary.CanTimeoutMercenaryHire(this);
            if ((t4 & 1) == 0) goto L_20E5D08;
            Pixelfactor.IP.Engine.Factions.FactionAIMercenary.OnMercenaryHireTimeExpired(this);
            goto L_20E5D08;
            L_20E5D60:
            if (MEM64(this + 0x60) == 0) goto L_20E5E28;
            if (MEM64(MEM64(this + 0x60) + 0x10) == 0) goto L_20E5E28;
            if (MEM64(MEM64(MEM64(this + 0x60) + 0x10) + 0x170) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x60) + 0x10) + 0x170);
                goto L_20E5E28;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(this + 0x60) + 0x10) + 0x170));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            L_20E5DAC:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20E5E14;
            }
            if (x24 == 0) {
                x0 = t6;
                goto L_20E5E24;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(x24 + 0x28);
                goto L_20E5DD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(x24 + 0x28);
            L_20E5DD8:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20E5DAC;
            }
            if (MEM32(x24 + 0x18) != 1) {
                x0 = t7;
                goto L_20E5DAC;
            }
            if (MEM64(this + 0xA8) == 0) {
                x0 = MEM64(this + 0xA8);
                goto L_20E5E2C;
            }
            Pixelfactor.IP.Engine.Factions.Faction.SetNeutralityWith(MEM64(this + 0xA8), MEM64(x24 + 0x28), -1);
            goto L_20E5DAC;
            L_20E5E14:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_20E5D08;
            L_20E5E24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E5E28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E5E2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20E5E44;
            L_20E5E44:
            if (x1 != 1) {
                x19 = x0;
                goto L_20E5E78;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_20E5D08;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_20E5E78:
            x20 = 0;
            goto L_20E5E84;
            L_20E5E84:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20E5E9C;
            _Unwind_Resume(x19);
            L_20E5E9C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20E775C Offset: 0x20E775C
        private static bool IsHostileWithMercenaryHirer(FactionAIBase factionAI)
        {
            if (factionAI == 0) {
                x0 = factionAI;
                goto L_20E7784;
            }
            if (MEM64(factionAI + 0x60) == 0) goto L_20E7784;
            if (MEM64(factionAI + 0xA8) == 0) {
                x0 = MEM64(factionAI + 0xA8);
                goto L_20E7784;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(factionAI + 0xA8), MEM64(MEM64(factionAI + 0x60) + 0x10)); // tail call
            L_20E7784:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E7788 Offset: 0x20E7788
        private static bool MercenaryHireTimeExpired(FactionAIBase factionAI)
        {
            if ((*(0x3B0BB80) & 1) != 0) {
                x19 = factionAI;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20E77BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BB80) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20E77BC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20E77CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20E77CC:
            if (*(0x3B067FB) != 0) goto L_20E77EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20E77EC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20E7800;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20E7800:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20E7834;
            if (factionAI == 0) goto L_20E7834;
            if (MEM64(factionAI + 0x60) == 0) goto L_20E7834;
            return (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) > MEM64(MEM64(factionAI + 0x60) + 0x18) ? 1 : 0);
            L_20E7834:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E74C0 Offset: 0x20E74C0
        public static void ClearMercenaryHireInfo(FactionAIBase factionAI)
        {
            if ((*(0x3B0BB81) & 1) != 0) {
                x0 = factionAI;
                x19 = factionAI;
                goto L_20E74EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary));
            *(0x3B0BB81) = 1;
            L_20E74EC:
            if (factionAI == 0) goto L_20E7528;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.set_MercenaryHireInfo(factionAI, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary) + 0xE0) != 0) goto L_20E7518;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary));
            L_20E7518:
            Pixelfactor.IP.Engine.Factions.FactionAIMercenary.OnMercenaryHireFactionChanged(factionAI); // tail call
            return;
            L_20E7528:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E752C Offset: 0x20E752C
        public static void OrderMercenaryAfterHire(FactionAIBase factionAI)
        {
            if ((*(0x3B0BB82) & 1) != 0) {
                x0 = factionAI;
                x19 = factionAI;
                goto L_20E75A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MoveToNearestFriendlyStationOrder>()));
            *(0x3B0BB82) = 1;
            L_20E75A0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (factionAI == 0) goto L_20E76CC;
            if (MEM64(factionAI + 0xA8) == 0) goto L_20E76CC;
            if (MEM64(MEM64(factionAI + 0xA8) + 0x1A8) == 0) {
                x0 = MEM64(MEM64(factionAI + 0xA8) + 0x1A8);
                goto L_20E76CC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(factionAI + 0xA8) + 0x1A8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            x24 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<MoveToNearestFriendlyStationOrder>()));
            L_20E7600:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20E76A4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = 0x3b0b000;
                goto L_20E7624;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = 0x3b0b000;
            L_20E7624:
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOrderFleet(x20);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20E7600;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIRepairer.EvaluateFleetNeedsRepair(MEM64(factionAI + 0xA8), x20);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20E7658;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionAIRepairer.RepairFleet(x20, factionAI, 0);
            x0 = t5;
            goto L_20E7600;
            L_20E7658:
            if (x20 == 0) goto L_20E76C8;
            Pixelfactor.IP.Engine.Fleet.ClearOrders(x20);
            t6 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(x20, t6, 1);
            Pixelfactor.IP.Engine.Fleet.AssignNextOrder(x20);
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnFleetOrdered(factionAI, x20);
            goto L_20E7600;
            L_20E76A4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20E76B0:
            return;
            L_20E76C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E76CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20E76F8;
            L_20E76F8:
            if (x1 != 1) {
                x19 = x0;
                goto L_20E772C;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_20E76B0;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_20E772C:
            x20 = 0;
            goto L_20E7738;
            L_20E7738:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20E7750;
            _Unwind_Resume(x19);
            L_20E7750:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20E7A00 Offset: 0x20E7A00
        public static void OnMercenaryHireFactionChanged(FactionAIBase factionAI)
        {
            if ((*(0x3B0BB83) & 1) != 0) {
                x0 = factionAI;
                x19 = factionAI;
                goto L_20E7A2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary));
            *(0x3B0BB83) = 1;
            L_20E7A2C:
            if (factionAI == 0) goto L_20E7A74;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.BreakAllAlliances(factionAI);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary) + 0xE0) != 0) goto L_20E7A54;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary));
            L_20E7A54:
            Pixelfactor.IP.Engine.Factions.FactionAIMercenary.ForceEnemiesToMakePeace(factionAI);
            Pixelfactor.IP.Engine.Factions.FactionAIMercenary.MakePeaceWithAIEnemiesOneWay(factionAI);
            Pixelfactor.IP.Engine.Factions.FactionAIMercenary.InvalidateProtectObjectives(factionAI); // tail call
            return;
            L_20E7A74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E82A0 Offset: 0x20E82A0
        public static void MakePeaceWithAIEnemiesOneWay(FactionAIBase factionAI)
        {
            if ((*(0x3B0BB84) & 1) != 0) {
                x19 = factionAI;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary));
                goto L_20E836C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB84) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary));
            L_20E836C:
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_18 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20E838C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20E838C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_20E85EC;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_20E83BC;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_20E83BC:
            if (factionAI == 0) goto L_20E85EC;
            if (MEM64(factionAI + 0xA8) == 0) goto L_20E85EC;
            if (MEM64(MEM64(factionAI + 0xA8) + 0x170) == 0) {
                x0 = MEM64(MEM64(factionAI + 0xA8) + 0x170);
                goto L_20E85EC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(factionAI + 0xA8) + 0x170));
            local_30 = local_0;
            local_40 = local_10;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAttitude>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = &slot(methodof(System.Collections.Generic.List<Faction>.Add()));
            L_20E842C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20E854C;
            }
            if (x29 == 0) {
                x0 = t2;
                goto L_20E85DC;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = local_b28;
                goto L_20E8458;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = local_b28;
            L_20E8458:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20E842C;
            }
            if (local_b18 != 1) {
                x0 = t3;
                goto L_20E842C;
            }
            if (local_b28 == 0) {
                x0 = t3;
                goto L_20E85E4;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x20 = MEM64(local_b28 + 0x1A0);
                goto L_20E8494;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x20 = MEM64(local_b28 + 0x1A0);
            L_20E8494:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20E842C;
            }
            if (local_b28 == 0) {
                x0 = t4;
                goto L_20E85F8;
            }
            if (MEM64(local_b28 + 0x1A0) == 0) {
                x0 = MEM64(local_b28 + 0x1A0);
                goto L_20E85F0;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(MEM64(local_b28 + 0x1A0)) + 0x488))(MEM64(local_b28 + 0x1A0), MEM64(factionAI + 0xA8), MEM64(MEM64(MEM64(local_b28 + 0x1A0)) + 0x490), x3, x4, x5, x6, x7);
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_20E842C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20E84E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20E84E4:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_20E8600;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                x1 = local_b28;
                goto L_20E8608;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                x1 = local_b28;
                x9 = MEM64(x28);
                goto L_20E8538;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20) = local_b28;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), local_b28);
            goto L_20E842C;
            L_20E8538:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            goto L_20E842C;
            L_20E854C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_20E8558:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20E856C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20E856C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_20E85EC;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x0 + 0xB8)));
            x0 = t6;
            L_20E8584:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x18));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20E85AC;
            }
            if (MEM64(factionAI + 0xA8) == 0) {
                x0 = MEM64(factionAI + 0xA8);
                goto L_20E85D8;
            }
            Pixelfactor.IP.Engine.Factions.Faction.MakePeace(MEM64(factionAI + 0xA8), 0);
            goto L_20E8584;
            L_20E85AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            L_20E85B8:
            return;
            L_20E85D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E85DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E85E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E85EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E85F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E85F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E8600:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E8608:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x26 = x21;
            goto L_20E864C;
            L_20E864C:
            if (x1 != 1) {
                x20 = x0;
                goto L_20E8680;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t8) == 0) {
                x21 = MEM64(t8);
                goto L_20E8558;
            }
            il2cpp_helper_0xAF5570(MEM64(t8));
            x20 = x0;
            L_20E8680:
            x21 = 0;
            goto L_20E868C;
            L_20E868C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x21 == 0) goto L_20E86F4;
            il2cpp_helper_0xAF5570(x21);
            if (x1 != 1) {
                x20 = x0;
                goto L_20E86D8;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            if (MEM64(t10) == 0) goto L_20E85B8;
            il2cpp_helper_0xAF5570(MEM64(t10));
            x20 = x0;
            L_20E86D8:
            x19 = 0;
            goto L_20E86E4;
            L_20E86E4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            if (x19 != 0) goto L_20E86FC;
            L_20E86F4:
            _Unwind_Resume(x20);
            L_20E86FC:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20E8708 Offset: 0x20E8708
        private static void InvalidateProtectObjectives(FactionAIBase factionAI)
        {
            if ((*(0x3B0BB85) & 1) != 0) {
                x0 = factionAI;
                x19 = factionAI;
                goto L_20E8788;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveProtectOrder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB85) = 1;
            L_20E8788:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (factionAI == 0) goto L_20E88D4;
            if (MEM64(factionAI + 0xA8) == 0) goto L_20E88D4;
            if (MEM64(MEM64(factionAI + 0xA8) + 0x1A8) == 0) {
                x0 = MEM64(MEM64(factionAI + 0xA8) + 0x1A8);
                goto L_20E88D4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(factionAI + 0xA8) + 0x1A8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveProtectOrder));
            x24 = &slot(typeof(UnityEngine.Object));
            L_20E87F0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20E88A0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20E8814;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20E8814:
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanUseFleet(factionAI);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20E87F0;
            }
            if (factionAI == 0) {
                x0 = t3;
                goto L_20E88C4;
            }
            if (MEM64(factionAI + 0x110) == 0) goto L_20E8848;
            if (MEM8(MEM64(MEM64(factionAI + 0x110)) + 0x12C) >= MEM8(MEM64(x23) + 0x12C)) {
                x10 = MEM64(MEM64(factionAI + 0x110));
                x11 = MEM8(MEM64(x23) + 0x12C);
                x8 = MEM64(factionAI + 0x110);
                x9 = MEM64(x23);
                goto L_20E8850;
            }
            L_20E8848:
            x19 = 0;
            goto L_20E8864;
            L_20E8850:
            x19 = (MEM64((MEM64(x10 + 0xC8) + x11) - 0x8) == x9 ? x8 : 0);
            L_20E8864:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20E8874;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20E8874:
            t4 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20E87F0;
            }
            if (x19 == 0) {
                x0 = t4;
                goto L_20E88CC;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(x19, 0);
            goto L_20E87F0;
            L_20E88A0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20E88AC:
            return;
            L_20E88C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E88CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x21 = x20;
            L_20E88D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20E88F8;
            L_20E88F8:
            if (x1 != 1) {
                x19 = x0;
                goto L_20E892C;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_20E88AC;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_20E892C:
            x20 = 0;
            goto L_20E8938;
            L_20E8938:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20E8950;
            _Unwind_Resume(x19);
            L_20E8950:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20E8014 Offset: 0x20E8014
        private static void ForceEnemiesToMakePeace(FactionAIBase factionAI)
        {
            if ((*(0x3B0BB86) & 1) != 0) {
                x19 = factionAI;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20E8090;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB86) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20E8090:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20E80A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20E80A8:
            if (*(0x3B067FB) != 0) goto L_20E80C8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20E80C8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20E80DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20E80DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20E8210;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_20E8210;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_20E812C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20E81E0;
            }
            if (factionAI == 0) {
                x0 = t2;
                goto L_20E8204;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(factionAI + 0xA8);
                goto L_20E8158;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(factionAI + 0xA8);
            L_20E8158:
            t3 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20E812C;
            }
            if (x20 == 0) {
                x0 = t3;
                goto L_20E8208;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x1A0);
                goto L_20E8184;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x20 + 0x1A0);
            L_20E8184:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20E812C;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(x20, MEM64(factionAI + 0xA8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20E812C;
            }
            if (MEM64(x20 + 0x1A0) == 0) {
                x0 = MEM64(x20 + 0x1A0);
                goto L_20E820C;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(MEM64(x20 + 0x1A0)) + 0x488))(MEM64(x20 + 0x1A0), MEM64(factionAI + 0xA8), MEM64(MEM64(MEM64(x20 + 0x1A0)) + 0x490), x3, x4, x5, x6, x7);
            if ((t6 & 1) != 0) {
                x0 = t6;
                goto L_20E812C;
            }
            Pixelfactor.IP.Engine.Factions.Faction.MakePeace(x20, MEM64(factionAI + 0xA8));
            goto L_20E812C;
            L_20E81E0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20E81EC:
            return;
            L_20E8204:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E8208:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E820C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20E8210:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20E823C;
            L_20E823C:
            if (x1 != 1) {
                x19 = x0;
                goto L_20E8270;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_20E81EC;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_20E8270:
            x20 = 0;
            goto L_20E827C;
            L_20E827C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_20E8294;
            _Unwind_Resume(x19);
            L_20E8294:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20E7838 Offset: 0x20E7838
        private static bool CanTimeoutMercenaryHire(FactionAIBase factionAI)
        {
            if ((*(0x3B0BB87) & 1) != 0) {
                x19 = factionAI;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary));
                goto L_20E7878;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB87) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary));
            L_20E7878:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20E7890;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(typeof(UnityEngine.Object));
            L_20E7890:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIMercenary.GetFirstUsableGroup(factionAI);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_20E78B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_20E78B0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20E78F4;
            if (x20 == 0) {
                x0 = t2;
                goto L_20E7904;
            }
            if (MEM8(x20 + 0x160) == 0) goto L_20E78F4;
            if (factionAI == 0) {
                x0 = t2;
                goto L_20E7904;
            }
            if (MEM64(factionAI + 0xA8) == 0) {
                x0 = t2;
                goto L_20E7904;
            }
            x0 = (MEM32(MEM64(factionAI + 0xA8) + 0x154) > *(0x2ADDD78) ? 1 : 0);
            goto L_20E78F8;
            L_20E78F4:
            x0 = 1;
            L_20E78F8:
            return x0;
            L_20E7904:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E895C Offset: 0x20E895C
        private static Fleet GetFirstUsableGroup(FactionAIBase factionAI)
        {
            if ((*(0x3B0BB88) & 1) != 0) {
                x0 = factionAI;
                x19 = factionAI;
                goto L_20E89C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            *(0x3B0BB88) = 1;
            L_20E89C0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (factionAI == 0) goto L_20E8A74;
            if (MEM64(factionAI + 0xA8) == 0) goto L_20E8A74;
            if (MEM64(MEM64(factionAI + 0xA8) + 0x1A8) == 0) {
                x0 = MEM64(MEM64(factionAI + 0xA8) + 0x1A8);
                goto L_20E8A74;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(factionAI + 0xA8) + 0x1A8));
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20E8A08:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20E8A44;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20E8A2C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20E8A2C:
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOrderFleet(factionAI);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20E8A08;
            }
            x0 = t3;
            x21 = 4;
            goto L_20E8A4C;
            L_20E8A44:
            x19 = 0;
            x21 = 5;
            L_20E8A4C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_20E8A58:
            return (x21 == 4 ? x19 : 0);
            L_20E8A74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20E8A80;
            L_20E8A80:
            if (x1 != 1) {
                x19 = x0;
                goto L_20E8AC0;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) != 0) {
                x20 = MEM64(t4);
                goto L_20E8AC8;
            }
            x19 = 0;
            x21 = 0;
            goto L_20E8A58;
            L_20E8AC0:
            x20 = 0;
            goto L_20E8AD4;
            L_20E8AC8:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_20E8AD4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_20E8AF4;
            _Unwind_Resume(x19);
            L_20E8AF4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20E7908 Offset: 0x20E7908
        private void OnMercenaryHireTimeExpired()
        {
            if ((*(0x3B0BB89) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20E7940;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB89) = 1;
            L_20E7940:
            if (MEM64(this + 0xA8) == 0) goto L_20E79FC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0xA8) + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20E7964;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0xA8) + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_20E7964:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20E79CC;
            if (MEM64(this + 0x60) == 0) goto L_20E79CC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x60) + 0x10);
                goto L_20E7994;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this + 0x60) + 0x10);
            L_20E7994:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20E79CC;
            if (MEM64(this + 0x60) == 0) {
                x0 = t2;
                goto L_20E79FC;
            }
            if (MEM64(MEM64(this + 0x60) + 0x10) == 0) {
                x0 = MEM64(MEM64(this + 0x60) + 0x10);
                goto L_20E79FC;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(MEM64(MEM64(this + 0x60) + 0x10));
            if ((t3 & 1) == 0) goto L_20E79CC;
            Pixelfactor.IP.Engine.Factions.FactionAIMercenary.RaiseMercenaryHiredByPlayerExpired(this);
            L_20E79CC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary) + 0xE0) != 0) goto L_20E79E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary));
            L_20E79E4:
            Pixelfactor.IP.Engine.Factions.FactionAIMercenary.ClearMercenaryHireInfo(this);
            Pixelfactor.IP.Engine.Factions.FactionAIMercenary.OrderMercenaryAfterHire(this); // tail call
            return;
            L_20E79FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E8B00 Offset: 0x20E8B00
        private void RaiseMercenaryHiredByPlayerExpired()
        {
            if ((*(0x3B0BB8A) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
                goto L_20E8B58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            IL2CPP_RUNTIME_CLASS_INIT("Hired mercenary moving on" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("The time you hired me for has passed. You can hire me again if you have the credits. Nice doing business with you." /* string literal */);
            *(0x3B0BB8A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.PlayerActiveMessage));
            L_20E8B58:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20E8C70;
            Pixelfactor.IP.Engine.PlayerActiveMessage.ctor(x0);
            MEM64(x0 + 0x60) = "Hired mercenary moving on" /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x60), "Hired mercenary moving on" /* string literal */);
            if (MEM64(this + 0xA8) == 0) goto L_20E8C70;
            if (MEM64(MEM64(this + 0xA8) + 0x88) == 0) {
                x0 = MEM64(MEM64(this + 0xA8) + 0x88);
                goto L_20E8C70;
            }
            t1 = Pixelfactor.IP.Engine.Person.get_FullNameWithFullRank(MEM64(MEM64(this + 0xA8) + 0x88));
            MEM64(x0 + 0x20) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t1);
            MEM64(x0 + 0x30) = "The time you hired me for has passed. You can hire me again if you have the credits. Nice doing business with you." /* string literal */;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), "The time you hired me for has passed. You can hire me again if you have the credits. Nice doing business with you." /* string literal */);
            MEM8((x0 + 0x30) - 0x20) = 1;
            if (MEM64(this + 0xA8) == 0) goto L_20E8C70;
            if (MEM64(MEM64(this + 0xA8) + 0x88) == 0) goto L_20E8C70;
            Pixelfactor.IP.Engine.PlayerActiveMessage.SetSenderUnitAndPosition(x0, MEM64(MEM64(MEM64(this + 0xA8) + 0x88) + 0x68));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20E8C0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20E8C0C:
            if (*(0x3B067FB) != 0) goto L_20E8C2C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20E8C2C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20E8C40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20E8C40:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20E8C70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_20E8C70;
            }
            Pixelfactor.IP.Engine.GamePlayer.AddMessage(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0), x19, 1, 0); // tail call
            return;
            L_20E8C70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E715C Offset: 0x20E715C
        public static bool CanFleetBeHiredAsMercenaryByPerson(FactionAIBase factionAI, Fleet mercenaryGroup, Person person)
        {
            if ((*(0x3B0BB8B) & 1) != 0) {
                x0 = factionAI;
                x1 = mercenaryGroup;
                x19 = mercenaryGroup;
                x2 = person;
                x20 = factionAI;
                x21 = person;
                goto L_20E71E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMoveToNearestFriendlyStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMoveToOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveWaitOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BB8B) = 1;
            L_20E71E0:
            if (person == 0) goto L_20E74BC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(person + 0x68);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20E7200;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(person + 0x68);
            x24 = &slot(typeof(UnityEngine.Object));
            L_20E7200:
            t1 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t1 & 1) != 0) goto L_20E74A4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x22 = MEM64(person + 0x68);
                goto L_20E7230;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x22 = MEM64(person + 0x68);
            L_20E7230:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.IsNormalShip(x22);
            if ((t2 & 1) == 0) goto L_20E74A4;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20E7250;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20E7250:
            t3 = UnityEngine.Object.op_Equality(mercenaryGroup, 0);
            if ((t3 & 1) != 0) goto L_20E74A4;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(person + 0x88);
                goto L_20E7278;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(person + 0x88);
            L_20E7278:
            t4 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t4 & 1) != 0) goto L_20E74A4;
            if (factionAI == 0) {
                x0 = t4;
                goto L_20E74BC;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(person + 0x88);
                x23 = MEM64(factionAI + 0xA8);
                goto L_20E72A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(person + 0x88);
            x23 = MEM64(factionAI + 0xA8);
            L_20E72A8:
            t5 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t5 & 1) != 0) goto L_20E74A4;
            t6 = Pixelfactor.IP.Engine.Person.get_Sector(person);
            if (mercenaryGroup == 0) {
                x0 = t6;
                goto L_20E74BC;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t6;
                x23 = MEM64(mercenaryGroup + 0x20);
                goto L_20E72E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t6;
            x23 = MEM64(mercenaryGroup + 0x20);
            L_20E72E4:
            t7 = UnityEngine.Object.op_Inequality(x22, x23);
            if ((t7 & 1) != 0) goto L_20E74A4;
            if (MEM64(person + 0x68) == 0) {
                x0 = t7;
                goto L_20E74BC;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(MEM64(person + 0x68) + 0xA8);
                x23 = MEM64(person + 0x88);
                goto L_20E7318;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(MEM64(person + 0x68) + 0xA8);
            x23 = MEM64(person + 0x88);
            L_20E7318:
            t8 = UnityEngine.Object.op_Inequality(x22, x23);
            if ((t8 & 1) != 0) goto L_20E74A4;
            if (MEM64(factionAI + 0xA8) == 0) {
                x0 = MEM64(factionAI + 0xA8);
                goto L_20E74BC;
            }
            t9 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(factionAI + 0xA8), person);
            if ((t9 & 1) != 0) goto L_20E74A4;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(person + 0x88);
                goto L_20E7358;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(person + 0x88);
            L_20E7358:
            t10 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t10 & 1) == 0) goto L_20E74A4;
            if (MEM64(person + 0x88) == 0) {
                x0 = t10;
                goto L_20E74BC;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(person + 0x88) + 0x88);
                goto L_20E7388;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(person + 0x88) + 0x88);
            L_20E7388:
            t11 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t11 & 1) == 0) goto L_20E74A4;
            t12 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_FactionTypeInfo(factionAI);
            if (t12 == 0) {
                x0 = t12;
                goto L_20E74BC;
            }
            if (MEM32(t12 + 0x28) != 0x400) goto L_20E74A4;
            if (MEM64(factionAI + 0x60) != 0) goto L_20E74A4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xE0) != 0) goto L_20E73D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20E73D8:
            t13 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanUseFleet(mercenaryGroup);
            if ((t13 & 1) == 0) goto L_20E74A4;
            t14 = Pixelfactor.IP.Engine.Fleet.get_IdleAndNoObjectives(mercenaryGroup);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_20E7410;
            }
            x0 = t14;
            L_20E73F8:
            if (MEM64(mercenaryGroup + 0x120) == 0) goto L_20E74BC;
            x0 = (MEM32(MEM64(mercenaryGroup + 0x120) + 0x18) > 0 ? 1 : 0);
            goto L_20E74A8;
            L_20E7410:
            if (MEM64(mercenaryGroup + 0x110) == 0) goto L_20E74A4;
            if (MEM8(MEM64(MEM64(mercenaryGroup + 0x110)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveWaitOrder) + 0x12C)) {
                x8 = MEM64(MEM64(mercenaryGroup + 0x110));
                x9 = MEM8(MEM64(MEM64(mercenaryGroup + 0x110)) + 0x12C);
                goto L_20E744C;
            }
            if (MEM64((MEM64(MEM64(MEM64(mercenaryGroup + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveWaitOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveWaitOrder)) goto L_20E73F8;
            x8 = MEM64(MEM64(mercenaryGroup + 0x110));
            x9 = MEM8(MEM64(MEM64(mercenaryGroup + 0x110)) + 0x12C);
            L_20E744C:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMoveToNearestFriendlyStationOrder) + 0x12C)) goto L_20E7478;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMoveToNearestFriendlyStationOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMoveToNearestFriendlyStationOrder)) goto L_20E73F8;
            L_20E7478:
            if (x9 < MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMoveToOrder) + 0x12C)) goto L_20E74A4;
            if (MEM64((MEM64(x8 + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMoveToOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMoveToOrder)) goto L_20E73F8;
            L_20E74A4:
            x0 = 0;
            L_20E74A8:
            return x0;
            L_20E74BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E6C74 Offset: 0x20E6C74
        public int GetHourlyRate(Fleet mercenaryFleet, Faction hiringFaction)
        {
            if ((*(0x3B0BB8C) & 1) != 0) {
                x1 = mercenaryFleet;
                x19 = hiringFaction;
                x2 = hiringFaction;
                x20 = mercenaryFleet;
                x21 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20E6CCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BB8C) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20E6CCC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20E6CDC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20E6CDC:
            t1 = UnityEngine.Object.op_Inequality(mercenaryFleet, 0);
            if ((t1 & 1) == 0) goto L_20E6E08;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20E6D08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20E6D08:
            if (*(0x3B07B16) != 0) goto L_20E6D28;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20E6D28:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_20E6D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_20E6D3C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20E6E1C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20E6E1C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x188) == 0) goto L_20E6E1C;
            if (mercenaryFleet == 0) goto L_20E6E1C;
            if (MEM64(this + 0xA8) == 0) {
                x0 = MEM64(this + 0xA8);
                goto L_20E6E1C;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetMarkedUpPriceAfterOpinionChange(MEM64(this + 0xA8), -1, hiringFaction, 0, x4);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = t2;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20E6DA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = t2;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20E6DA4:
            if (*(0x3B067FB) != 0) goto L_20E6DC4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20E6DC4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20E6DD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20E6DD8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20E6E1C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) == 0) goto L_20E6E1C;
            return Pixelfactor.Maths.RoundUpToInt(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) + 0x2C), 0); // tail call
            L_20E6E08:
            return 0x3e8;
            L_20E6E1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E8C74 Offset: 0x20E8C74
        public override bool RequestCapture(Unit unit)
        {
            if (MEM64(this + 0x60) == 0) goto L_20E8C84;
            return 0;
            L_20E8C84:
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.RequestCapture(0, unit); // tail call
        }

        // RVA: 0x20E8C8C Offset: 0x20E8C8C
        public override bool RequestStealCargo(Faction ownerFaction, CargoOwnership cargoOwnership)
        {
            if ((*(0x3B0BB8D) & 1) != 0) {
                x1 = ownerFaction;
                x19 = cargoOwnership;
                x2 = cargoOwnership;
                x20 = ownerFaction;
                x21 = this;
                goto L_20E8CD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            *(0x3B0BB8D) = 1;
            L_20E8CD0:
            if (cargoOwnership != 1) goto L_20E8CF8;
            L_20E8CD8:
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.RequestStealCargo(this, ownerFaction, cargoOwnership); // tail call
            L_20E8CF8:
            if (MEM64(this + 0xA8) == 0) {
                x0 = MEM64(this + 0xA8);
                goto L_20E8D3C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetEffectiveOpinionOrNull(MEM64(this + 0xA8), ownerFaction);
            if ((t1 & 0xff) == 0) goto L_20E8CD8;
            if ((t1 >> 32) <= ?) goto L_20E8CD8;
            return 0;
            L_20E8D3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E8D40 Offset: 0x20E8D40
        public void .ctor()
        {
            if ((*(0x3B0BB8E) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20E8D74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            *(0x3B0BB8E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20E8D74:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20E8D84;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20E8D84:
            Pixelfactor.IP.Engine.Factions.FactionAIBase.ctor(this); // tail call
            return;
        }

        // RVA: 0x20E8D98 Offset: 0x20E8D98
        private static void .cctor()
        {
            if ((*(0x3B0BB8F) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<Faction>));
                goto L_20E8DE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Faction>));
            *(0x3B0BB8F) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Faction>));
            L_20E8DE0:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20E8E2C;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.Factions.FactionAIMercenary) + 0xB8), x0); // tail call
            return;
            L_20E8E2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E8E30 Offset: 0x20E8E30
        private Nullable<float> <StartSearchForFriendlyStation>b__12_0(Unit unit, float distance)
        {
            if ((*(0x3B0BB90) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x2 = distance;
                x20 = this;
                goto L_20E8E68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B0BB90) = 1;
            L_20E8E68:
            if (unit == 0) goto L_20E8F34;
            t1 = Pixelfactor.IP.Engine.Unit.get_IsDockable(unit);
            if ((t1 & 1) == 0) goto L_20E8F18;
            t2 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(unit, MEM64(this + 0xA8));
            if ((t2 & 1) != 0) goto L_20E8F18;
            if (MEM64(this + 0xA8) == 0) {
                x0 = MEM64(this + 0xA8);
                goto L_20E8F34;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetOpinion(MEM64(this + 0xA8), MEM64(unit + 0xA8));
            if (t3 <= ?) goto L_20E8F18;
            if (MEM64(unit + 0xE0) == 0) goto L_20E8F34;
            t4 = UnityEngine.Random.get_value();
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            x0 = 0;
            goto L_20E8F20;
            L_20E8F18:
            local_8 = 0;
            x0 = 0;
            L_20E8F20:
            return x0;
            L_20E8F34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
