// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions.StationBuilding
// TypeDefIndex: 2028
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions.StationBuilding
{
    public class FactionStationBuildRequestProcessor
    {
        // ---- Fields ----
        public const int MaxConcurrentBuildStationRequestsHardLimit = 3;
        private List<FactionAIBuildStationRequest> buildStationRequests; // 0x10
        private readonly FactionAIBase factionAI; // 0x18
        public const float CombatRatingRequiredForSectorControl = 10;
        public const float CombatRatingRequiredForMajorStation = 8;
        public const float CombatRatingRequiredForGeneralStation = 5;
        public const float CombatRatingRequiredForMinorStation = 2;
        private const float BuildStationOrderPriority = 0.6;
        private FactionStationBuildRequestProcessor.RequestFleetSearch currentFleetSearch; // 0x20

        // ---- Methods ----

        // RVA: 0x210A0C8 Offset: 0x210A0C8
        private bool get_IsSearchingForFleet()
        {
            return (this.currentFleetSearch != 0 ? 1 : 0);
        }

        // RVA: 0x210A0D8 Offset: 0x210A0D8
        public void .ctor(FactionAIBase factionAI)
        {
            if ((*(0x3B0BCB7) & 1) != 0) {
                x1 = factionAI;
                x19 = factionAI;
                x20 = this;
                x22 = &slot(typeof(System.Collections.Generic.List<FactionAIBuildStationRequest>));
                goto L_210A120;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAIBuildStationRequest>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionAIBuildStationRequest>));
            *(0x3B0BCB7) = 1;
            x22 = &slot(typeof(System.Collections.Generic.List<FactionAIBuildStationRequest>));
            L_210A120:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_210A17C;
            System.Collections.Generic.List<FactionAIBuildStationRequest>.ctor(x0, 4);
            this.buildStationRequests = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this);
            this.factionAI = factionAI;
            IL2CPP_WRITE_BARRIER((this + 0x18), factionAI); // tail call
            return;
            L_210A17C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210A180 Offset: 0x210A180
        public void ClearRequests()
        {
            if ((*(0x3B0BCB8) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_210A1AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAIBuildStationRequest>.Clear()));
            *(0x3B0BCB8) = 1;
            L_210A1AC:
            if (this.buildStationRequests == 0) goto L_210A1F0;
            MEM32(this.buildStationRequests + 0x18) = 0;
            MEM32(this.buildStationRequests + 0x1C) = (MEM32(this.buildStationRequests + 0x1C) + 1);
            if (MEM32(this.buildStationRequests + 0x18) < 1) goto L_210A1D8;
            System.Array.Clear(MEM64(this.buildStationRequests + 0x10), 0, MEM32(this.buildStationRequests + 0x18));
            L_210A1D8:
            this.currentFleetSearch = 0;
            IL2CPP_WRITE_BARRIER((this + 0x20), 0); // tail call
            return;
            L_210A1F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210A1F4 Offset: 0x210A1F4
        public void Tick()
        {
            if ((*(0x3B0BCB9) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_210A220;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAIBuildStationRequest>.get_Count()));
            *(0x3B0BCB9) = 1;
            L_210A220:
            if (this.currentFleetSearch == 0) goto L_210A238;
            Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuildRequestProcessor.ProcessFleetSearch(this); // tail call
            return;
            L_210A238:
            if (this.buildStationRequests == 0) goto L_210A268;
            if (MEM32(this.buildStationRequests + 0x18) < 1) goto L_210A25C;
            Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuildRequestProcessor.ProcessQueue(this); // tail call
            return;
            L_210A25C:
            return;
            L_210A268:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210A26C Offset: 0x210A26C
        private void ProcessFleetSearch()
        {
            if ((*(0x3B0BCBA) & 1) != 0) {
                x0 = this;
                x20 = this;
                goto L_210A2B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCBA) = 1;
            L_210A2B4:
            local_c = 0;
            if (this.currentFleetSearch == 0) goto L_210A400;
            if (this.factionAI == 0) goto L_210A400;
            if (MEM64(this.factionAI + 0xA8) == 0) goto L_210A400;
            if (MEM64(MEM64(this.factionAI + 0xA8) + 0x1A8) == 0) {
                x0 = MEM64(MEM64(this.factionAI + 0xA8) + 0x1A8);
                goto L_210A400;
            }
            if (MEM32(this.currentFleetSearch + 0x20) >= MEM32(MEM64(MEM64(this.factionAI + 0xA8) + 0x1A8) + 0x18)) {
                x1 = MEM32(this.currentFleetSearch + 0x20);
                x19 = (this + 0x20);
                goto L_210A38C;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(this.factionAI + 0xA8) + 0x1A8), MEM32(this.currentFleetSearch + 0x20));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = (this + 0x20);
                x21 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_210A31C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = (this + 0x20);
            x21 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_210A31C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_210A3DC;
            }
            if (MEM64(x19) == 0) {
                x0 = t2;
                goto L_210A400;
            }
            t3 = Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuildRequestProcessor.CanOrderFleetToBuildStation(this, x21, MEM64(MEM64(x19) + 0x28), MEM64(MEM64(x19) + 0x30), (sp + 12), x5);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_210A3DC;
            }
            if (MEM64(x19) == 0) {
                x0 = t3;
                goto L_210A400;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x19) + 0x18);
                goto L_210A36C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(x19) + 0x18);
            L_210A36C:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                x8 = MEM64(x19);
                goto L_210A3A8;
            }
            if (MEM64(x19) != 0) {
                x8 = MEM64(x19);
                goto L_210A3BC;
            }
            x0 = t4;
            goto L_210A400;
            L_210A38C:
            Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuildRequestProcessor.OnFleetSearchFinished(x20);
            MEM64(x20 + 0x20) = 0;
            IL2CPP_WRITE_BARRIER(x19, 0);
            goto L_210A3F0;
            L_210A3A8:
            if (x8 == 0) goto L_210A400;
            if (0 <= MEM32(x8 + 0x10)) goto L_210A3DC;
            L_210A3BC:
            MEM64(x8 + 0x18) = x21;
            IL2CPP_WRITE_BARRIER((x8 + 0x18), x21);
            if (MEM64(x19) == 0) goto L_210A400;
            MEM32(MEM64(x19) + 0x10) = 0;
            L_210A3DC:
            if (MEM64(x19) == 0) goto L_210A400;
            MEM32(MEM64(x19) + 0x20) = (MEM32(MEM64(x19) + 0x20) + 1);
            L_210A3F0:
            return;
            L_210A400:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210A8AC Offset: 0x210A8AC
        private void OnFleetSearchFinished()
        {
            if ((*(0x3B0BCBB) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_210A918;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAIBuildStationRequest>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCBB) = 1;
            L_210A918:
            local_c8 = 0;
            local_50 = 0;
            local_30 = f0;
            local_38 = f0;
            if (this.currentFleetSearch == 0) goto L_210AB94;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.currentFleetSearch + 0x18);
                goto L_210A94C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.currentFleetSearch + 0x18);
            L_210A94C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_210AA20;
            }
            if (this.currentFleetSearch == 0) {
                x0 = t1;
                goto L_210AB94;
            }
            t2 = Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuildRequestProcessor.CanOrderFleetToBuildStationConsideringCurrentOrders(this, MEM64(this.currentFleetSearch + 0x18));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_210AA20;
            }
            if (this.currentFleetSearch == 0) {
                x0 = t2;
                goto L_210AB94;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator) + 0xE0) != 0) {
                f10 = MEM32(this.currentFleetSearch + 0x38);
                f8 = MEM32(this.currentFleetSearch + 0x3C);
                f9 = MEM32(this.currentFleetSearch + 0x40);
                x20 = MEM64(this.currentFleetSearch + 0x30);
                x21 = MEM64(this.currentFleetSearch + 0x28);
                goto L_210A9A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
            f10 = MEM32(this.currentFleetSearch + 0x38);
            f8 = MEM32(this.currentFleetSearch + 0x3C);
            f9 = MEM32(this.currentFleetSearch + 0x40);
            x20 = MEM64(this.currentFleetSearch + 0x30);
            x21 = MEM64(this.currentFleetSearch + 0x28);
            L_210A9A4:
            t3 = Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator.CanBuild(x21, x20, (sp + 0xc8), 0);
            if ((t3 & 1) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_210AAEC;
            }
            if (this.factionAI == 0) {
                x0 = t3;
                goto L_210AB94;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_210AB94;
            }
            if (MEM64(this.factionAI + 0xA8) == 0) {
                x0 = MEM64(this.factionAI + 0xA8);
                goto L_210AB94;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.IsAffordableConsideringReserve(MEM64(this.factionAI + 0xA8), MEM32(x21 + 0xC0));
            if ((t4 & 1) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_210AAEC;
            }
            if (this.currentFleetSearch == 0) {
                x0 = t4;
                goto L_210AB94;
            }
            Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuildRequestProcessor.OrderFleetToBuildStation(this, MEM64(this.currentFleetSearch + 0x18), x21, x20, x4);
            goto L_210AB78;
            L_210AA20:
            if (this.factionAI == 0) goto L_210AB94;
            if (MEM64(this.factionAI + 0xA8) == 0) goto L_210AB94;
            if (MEM64(MEM64(this.factionAI + 0xA8) + 0x1A8) == 0) goto L_210AB94;
            if (MEM32(MEM64(MEM64(this.factionAI + 0xA8) + 0x1A8) + 0x18) < 1) goto L_210AB78;
            t5 = Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuildRequestProcessor.CanRequestToBuildNewStations(this);
            if ((t5 & 1) == 0) goto L_210AB78;
            if (this.currentFleetSearch == 0) {
                x0 = t5;
                goto L_210AB94;
            }
            local_50 = MEM64(this.currentFleetSearch + 0x48);
            local_30 = MEM64(this.currentFleetSearch + 0x28);
            local_38 = MEM64(this.currentFleetSearch + 0x38);
            local_0 = MEM64(this.currentFleetSearch + 0x28);
            local_8 = MEM64(this.currentFleetSearch + 0x38);
            local_20 = MEM64(this.currentFleetSearch + 0x48);
            if (this.buildStationRequests == 0) {
                x0 = this.buildStationRequests;
                goto L_210AB94;
            }
            local_60 = MEM64(this.currentFleetSearch + 0x28);
            local_68 = MEM64(this.currentFleetSearch + 0x38);
            local_80 = MEM64(this.currentFleetSearch + 0x48);
            MEM32(this.buildStationRequests + 0x1C) = (MEM32(this.buildStationRequests + 0x1C) + 1);
            if (MEM64(this.buildStationRequests + 0x10) == 0) {
                x0 = this.buildStationRequests;
                goto L_210AB94;
            }
            if (MEM64(this.buildStationRequests + 0x18) >= MEM32(MEM64(this.buildStationRequests + 0x10) + 0x18)) {
                x0 = this.buildStationRequests;
                x10 = methodof(System.Collections.Generic.List<FactionAIBuildStationRequest>.Add());
                goto L_210AB54;
            }
            MEM32(this.buildStationRequests + 0x18) = (MEM64(this.buildStationRequests + 0x18) + 1);
            MEM64((MEM64(this.buildStationRequests + 0x10) + (MEM64(this.buildStationRequests + 0x18) * 0x28)) + 0x40) = MEM64(this.currentFleetSearch + 0x48);
            MEM64((MEM64(this.buildStationRequests + 0x10) + (MEM64(this.buildStationRequests + 0x18) * 0x28)) + 0x20) = MEM64(this.currentFleetSearch + 0x28);
            MEM64((MEM64(this.buildStationRequests + 0x10) + (MEM64(this.buildStationRequests + 0x18) * 0x28)) + 0x28) = MEM64(this.currentFleetSearch + 0x38);
            IL2CPP_WRITE_BARRIER(((MEM64(this.buildStationRequests + 0x10) + (MEM64(this.buildStationRequests + 0x18) * 0x28)) + 0x20), 0);
            goto L_210AB78;
            L_210AAEC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_210AAFC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_210AAFC:
            if (*(0x3B067FB) != 0) goto L_210AB1C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_210AB1C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_210AB30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_210AB30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_210AB94;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_210AB94;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x158) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x158) + 1);
            goto L_210AB78;
            L_210AB54:
            local_90 = MEM64(this.currentFleetSearch + 0x28);
            local_98 = MEM64(this.currentFleetSearch + 0x38);
            local_b0 = MEM64(this.currentFleetSearch + 0x48);
            System.Collections.Generic.List<FactionAIBuildStationRequest>.AddWithResize(x0, (sp + 0x90));
            L_210AB78:
            return;
            L_210AB94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210A404 Offset: 0x210A404
        private void ProcessQueue()
        {
            if ((*(0x3B0BCBC) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0b000;
                goto L_210A4B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveBuildStationOrder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Fleet>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAIBuildStationRequest>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAIBuildStationRequest>.get_Item()));
            *(0x3B0BCBC) = 1;
            x20 = 0x3b0b000;
            L_210A4B8:
            local_98 = 0;
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            if (this.buildStationRequests == 0) {
                x0 = this.buildStationRequests;
                goto L_210A820;
            }
            System.Collections.Generic.List<FactionAIBuildStationRequest>.get_Item(this.buildStationRequests, 0);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator) + 0xE0) != 0) {
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_210A518;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_210A518:
            t1 = Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator.CanBuild(x20, x21, (sp + 0x98), 0);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t1;
                goto L_210A550;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t1;
            L_210A550:
            if (*(0x3B067FB) != 0) {
                x26 = 0x3b06000;
                goto L_210A570;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x26 = 0x3b06000;
            L_210A570:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_210A584;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_210A584:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_210A820;
            if ((x22 & 1) == 0) {
                x8 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_210A7C4;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) <= (f11 + 0x404e000000000000)) goto L_210A60C;
            if (MEM32(x0 + 0xE0) != 0) goto L_210A5B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_210A5B8:
            if (MEM8(x26 + 0x7FB) != 0) goto L_210A5D4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_210A5D4:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_210A5E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_210A5E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_210A820;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_210A820;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x15C) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x15C) + 1);
            goto L_210A7D8;
            L_210A60C:
            if (this.factionAI == 0) goto L_210A820;
            if (x20 == 0) goto L_210A820;
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x22 = MEM64(this.factionAI + 0xA8);
                x23 = MEM32(x20 + 0x38);
                goto L_210A638;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x22 = MEM64(this.factionAI + 0xA8);
            x23 = MEM32(x20 + 0x38);
            L_210A638:
            t2 = Pixelfactor.IP.Engine.FactionExtensions.GetCountOfStationPurpose(x22, x23);
            if (this.factionAI == 0) {
                x0 = t2;
                goto L_210A820;
            }
            if (MEM64(this.factionAI + 0xA8) == 0) {
                x0 = t2;
                goto L_210A820;
            }
            if (MEM64(MEM64(this.factionAI + 0xA8) + 0x1A8) == 0) {
                x0 = MEM64(MEM64(this.factionAI + 0xA8) + 0x1A8);
                x22 = t2;
                goto L_210A820;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this.factionAI + 0xA8) + 0x1A8));
            local_50 = local_28;
            local_60 = local_38;
            x0 = t3;
            x22 = t2;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Fleet>.MoveNext()));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveBuildStationOrder));
            L_210A6A0:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x50));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_210A710;
            }
            if (local_38 == 0) {
                x0 = t4;
                goto L_210A81C;
            }
            if (MEM64(local_38 + 0x110) == 0) {
                x0 = t4;
                goto L_210A6A0;
            }
            if (MEM8(MEM64(MEM64(local_38 + 0x110)) + 0x12C) < MEM8(MEM64(x28) + 0x12C)) {
                x0 = t4;
                goto L_210A6A0;
            }
            if (MEM64((MEM64(MEM64(MEM64(local_38 + 0x110)) + 0xC8) + MEM8(MEM64(x28) + 0x12C)) - 0x8) != MEM64(x28)) {
                x0 = t4;
                goto L_210A6A0;
            }
            if (MEM64(MEM64(local_38 + 0x110) + 0x50) == 0) {
                x0 = t4;
                goto L_210A824;
            }
            if (MEM64(MEM64(MEM64(local_38 + 0x110) + 0x50) + 0x58) == 0) {
                x0 = t4;
                goto L_210A828;
            }
            x0 = t4;
            x22 = (MEM32(MEM64(MEM64(MEM64(local_38 + 0x110) + 0x50) + 0x58) + 0x38) == MEM32(x20 + 0x38) ? (x22 + 1) : x22);
            goto L_210A6A0;
            L_210A710:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            L_210A71C:
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                goto L_210A820;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.factionAI) + 0x318))(this.factionAI, x20, MEM64(MEM64(this.factionAI) + 0x320), x3, x4, x5, x6, x7);
            if (x22 >= t5) goto L_210A778;
            local_0 = x20;
            local_8 = x21;
            local_10 = f8;
            local_18 = f9;
            local_18 = f10;
            local_1c = x27;
            local_20 = f11;
            t6 = Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuildRequestProcessor.RequestFleetSearch.Start(sp);
            this.currentFleetSearch = t6;
            IL2CPP_WRITE_BARRIER((this + 0x20), t6);
            if (MEM64((this + 0x20) - 0x10) != 0) {
                x0 = MEM64((this + 0x20) - 0x10);
                goto L_210A7E0;
            }
            x0 = MEM64((this + 0x20) - 0x10);
            x19 = (this + 0x20);
            goto L_210A820;
            L_210A778:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_210A788;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_210A788:
            if (MEM8(x26 + 0x7FB) != 0) goto L_210A7A4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_210A7A4:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_210A7B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_210A7B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_210A820;
            x8 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_210A7C4:
            if (MEM64(x8 + 0x158) == 0) goto L_210A820;
            MEM32(MEM64(x8 + 0x158) + 0x158) = (MEM32(MEM64(x8 + 0x158) + 0x158) + 1);
            L_210A7D8:
            if (MEM64(x19 + 0x10) == 0) {
                x0 = MEM64(x19 + 0x10);
                goto L_210A820;
            }
            x0 = MEM64(x19 + 0x10);
            L_210A7E0:
            System.Collections.Generic.List<FactionAIBuildStationRequest>.RemoveAt(x0, 0);
            return;
            L_210A81C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210A820:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210A824:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210A828:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210A838;
            L_210A838:
            if (x1 != 1) {
                x23 = x0;
                goto L_210A874;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (MEM64(t7) == 0) goto L_210A71C;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x23 = x0;
            L_210A874:
            x24 = 0;
            goto L_210A880;
            L_210A880:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x50));
            if (x24 != 0) goto L_210A8A0;
            _Unwind_Resume(x23);
            L_210A8A0:
            il2cpp_helper_0xAF5570(x24);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x210AD88 Offset: 0x210AD88
        public void OrderFleetToBuildStation(Fleet fleet, UnitClass unitClass, Sector sector, Vector3 sectorPosition)
        {
            if ((*(0x3B0BCBD) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = this;
                x1 = fleet;
                x19 = fleet;
                x2 = unitClass;
                x20 = this;
                x21 = unitClass;
                x24 = sector;
                x3 = sector;
                x4 = sectorPosition;
                goto L_210ADEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<BuildStationOrder>()));
            *(0x3B0BCBD) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_210ADEC:
            if (fleet == 0) goto L_210AF90;
            if (MEM64(fleet + 0x148) == 0) goto L_210AF90;
            if (MEM64(MEM64(fleet + 0x148) + 0xA0) == 0) {
                x0 = MEM64(MEM64(fleet + 0x148) + 0xA0);
                goto L_210AF90;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetUniversePath(MEM64(MEM64(fleet + 0x148) + 0xA0), MEM64(fleet + 0x20), sector);
            if (t1 == 0) goto L_210AF70;
            t2 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t2 == 0) {
                x0 = t2;
                goto L_210AF90;
            }
            MEM64(t2 + 0x58) = unitClass;
            IL2CPP_WRITE_BARRIER((t2 + 0x58), unitClass);
            MEM64(t2 + 0x68) = sector;
            IL2CPP_WRITE_BARRIER((t2 + 0x68), sector);
            MEM64((t2 + 0x68) + 0x8) = f10;
            MEM64((t2 + 0x68) + 0x10) = f9;
            MEM32((t2 + 0x68) + 0x10) = f8;
            MEM32((t2 + 0x68) - 0x14) = 1;
            if (unitClass == 0) goto L_210AF90;
            Pixelfactor.IP.Engine.Fleets.FleetOrders.FleetOrder.SetCreditsAndSetAsRestrictedSpend(t2, fleet, MEM32(unitClass + 0xC0));
            Pixelfactor.IP.Engine.Fleet.SetOrder(fleet, t2);
            t3 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(fleet);
            if (MEM64(fleet + 0x148) == 0) {
                x0 = t3;
                goto L_210AF90;
            }
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(MEM64(fleet + 0x148), (-MEM32(unitClass + 0xC0)), 0x11, 0, t3, 0, 0, 0);
            MEM32(t2 + 0x30) = (((float)(MEM32(t1 + 0x10)) * 0x44160000) + 0x44160000);
            MEM32(t2 + 0x2C) = 0x43340000;
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                goto L_210AF90;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnFleetOrdered(this.factionAI, fleet);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_210AF1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_210AF1C:
            if (*(0x3B067FB) != 0) goto L_210AF3C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_210AF3C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_210AF50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_210AF50:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_210AF90;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_210AF90;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x154) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x154) + 1);
            L_210AF70:
            return;
            L_210AF90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210B074 Offset: 0x210B074
        public bool RequestToBuildNewStation(UnitClass unitClass, Sector sector, Vector3 sectorPosition)
        {
            if ((*(0x3B0BCBE) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = unitClass;
                x19 = sector;
                x2 = sector;
                x20 = unitClass;
                x21 = this;
                x3 = sectorPosition;
                goto L_210B124;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAIBuildStationRequest>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAIBuildStationRequest>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAIBuildStationRequest>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAIBuildStationRequest>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAIBuildStationRequest>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT("Faction AI {0} has approved request to build new {1} in {2}" /* string literal */);
            *(0x3B0BCBE) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_210B124:
            local_b0 = 0;
            local_90 = f0;
            local_98 = f0;
            local_80 = f0;
            t1 = Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuildRequestProcessor.CanRequestToBuildNewStations(this);
            if ((t1 & 1) == 0) goto L_210B200;
            if (this.currentFleetSearch == 0) goto L_210B164;
            if (MEM64(this.currentFleetSearch + 0x28) == 0) {
                x0 = t1;
                goto L_210B3E8;
            }
            if (unitClass == 0) {
                x0 = t1;
                goto L_210B3E8;
            }
            if (MEM32(MEM64(this.currentFleetSearch + 0x28) + 0x38) == MEM32(unitClass + 0x38)) goto L_210B200;
            L_210B164:
            if (this.buildStationRequests == 0) {
                x0 = this.buildStationRequests;
                goto L_210B3E8;
            }
            t2 = System.Collections.Generic.List<FactionAIBuildStationRequest>.GetEnumerator(this.buildStationRequests);
            local_80 = local_40;
            local_88 = local_48;
            local_a0 = local_60;
            local_b0 = local_70;
            x0 = t2;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAIBuildStationRequest>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAIBuildStationRequest>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List<FactionAIBuildStationRequest>.Add()));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x26 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            x27 = &slot("Faction AI {0} has approved request to build new {1} in {2}" /* string literal */);
            L_210B1C8:
            t3 = System.Collections.Generic.List.Enumerator<FactionAIBuildStationRequest>.MoveNext((sp + 0x80));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_210B22C;
            }
            if (f0 == 0) {
                x0 = t3;
                goto L_210B3E0;
            }
            if (unitClass == 0) {
                x0 = t3;
                goto L_210B3E4;
            }
            if (MEM32(f0 + 0x38) != MEM32(unitClass + 0x38)) {
                x0 = t3;
                goto L_210B1C8;
            }
            System.Collections.Generic.List.Enumerator<FactionAIBuildStationRequest>.Dispose((sp + 0x80));
            L_210B200:
            x0 = 0;
            L_210B204:
            return x0;
            L_210B22C:
            System.Collections.Generic.List.Enumerator<FactionAIBuildStationRequest>.Dispose((sp + 0x80));
            L_210B238:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_210B248;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_210B248:
            t4 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t4 & 1) == 0) goto L_210B2C0;
            if (this.factionAI == 0) {
                x0 = t4;
                goto L_210B3E8;
            }
            if (unitClass == 0) {
                x0 = t4;
                goto L_210B3E8;
            }
            t5 = Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(unitClass, 0);
            t6 = System.String.Format(MEM64(x27), MEM64(this.factionAI + 0xA8), t5, sector);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = this.factionAI;
                x23 = t6;
                goto L_210B2AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = this.factionAI;
            x23 = t6;
            L_210B2AC:
            Pixelfactor.IP.LogWrapper.Log(x23, x22, 1);
            L_210B2C0:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = this.buildStationRequests;
                goto L_210B2D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = this.buildStationRequests;
            L_210B2D4:
            if (*(0x3B067FB) != 0) goto L_210B2F4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_210B2F4:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_210B308;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_210B308:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_210B3E8;
            local_10 = f0;
            local_18 = f0;
            local_30 = 0;
            Pixelfactor.IP.Engine.Factions.FactionAIBuildStationRequest.ctor((sp + 0x10), unitClass, sector, 0, x4);
            if (x21 == 0) goto L_210B3E8;
            local_c0 = f0;
            local_c8 = f0;
            local_e0 = 0;
            MEM32(x21 + 0x1C) = (MEM32(x21 + 0x1C) + 1);
            if (MEM64(x21 + 0x10) == 0) goto L_210B3E8;
            if (MEM64(x21 + 0x18) >= MEM32(MEM64(x21 + 0x10) + 0x18)) {
                x10 = MEM64(x24);
                goto L_210B3B0;
            }
            MEM32(x21 + 0x18) = (MEM64(x21 + 0x18) + 1);
            MEM64((MEM64(x21 + 0x10) + (MEM64(x21 + 0x18) * 0x28)) + 0x40) = 0;
            MEM64((MEM64(x21 + 0x10) + (MEM64(x21 + 0x18) * 0x28)) + 0x20) = f0;
            MEM64((MEM64(x21 + 0x10) + (MEM64(x21 + 0x18) * 0x28)) + 0x28) = f0;
            IL2CPP_WRITE_BARRIER(((MEM64(x21 + 0x10) + (MEM64(x21 + 0x18) * 0x28)) + 0x20), 0);
            goto L_210B3D8;
            L_210B3B0:
            local_40 = f0;
            local_48 = f0;
            local_60 = 0;
            System.Collections.Generic.List<FactionAIBuildStationRequest>.AddWithResize(x21, (sp + 0x40));
            L_210B3D8:
            x0 = 1;
            goto L_210B204;
            L_210B3E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210B3E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210B3E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_210B3F4;
            L_210B3F4:
            if (x1 != 1) {
                x22 = x0;
                goto L_210B430;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<FactionAIBuildStationRequest>.Dispose((sp + 0x80));
            if (MEM64(t7) == 0) goto L_210B238;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x22 = x0;
            L_210B430:
            x23 = 0;
            goto L_210B43C;
            L_210B43C:
            System.Collections.Generic.List.Enumerator<FactionAIBuildStationRequest>.Dispose((sp + 0x80));
            if (x23 != 0) goto L_210B45C;
            _Unwind_Resume(x22);
            L_210B45C:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x210ACEC Offset: 0x210ACEC
        private bool CanOrderFleetToBuildStationConsideringCurrentOrders(Fleet fleet)
        {
            if ((*(0x3B0BCBF) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_210AD28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            *(0x3B0BCBF) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_210AD28:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_210AD38;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_210AD38:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOrderFleet(fleet);
            if ((t1 & 1) == 0) goto L_210AD70;
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                goto L_210AD84;
            }
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOverrideFleetOrder(this.factionAI, fleet, 0); // tail call
            L_210AD70:
            return 0;
            L_210AD84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210AB98 Offset: 0x210AB98
        private bool CanOrderFleetToBuildStation(Fleet fleet, UnitClass unitClass, Sector sector, Vector3 sectorPosition, out float score)
        {
            if ((*(0x3B0BCC0) & 1) != 0) {
                x19 = sectorPosition;
                x2 = unitClass;
                x20 = sector;
                x21 = fleet;
                x22 = unitClass;
                x23 = this;
                x3 = sector;
                x4 = sectorPosition;
                x5 = score;
                goto L_210ABDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveBuildStationOrder));
            *(0x3B0BCC0) = 1;
            L_210ABDC:
            MEM32(sectorPosition) = 0;
            t1 = Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuildRequestProcessor.CanOrderFleetToBuildStationConsideringCurrentOrders(this, fleet);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_210ACD4;
            }
            if (fleet == 0) {
                x0 = 0;
                goto L_210ACE8;
            }
            if (MEM64(fleet + 0x110) == 0) goto L_210AC38;
            if (MEM8(MEM64(MEM64(fleet + 0x110)) + 0x12C) < MEM8(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveBuildStationOrder) + 0x12C)) goto L_210AC38;
            if (MEM64((MEM64(MEM64(MEM64(fleet + 0x110)) + 0xC8) + MEM8(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveBuildStationOrder) + 0x12C)) - 0x8) == typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveBuildStationOrder)) goto L_210ACD0;
            L_210AC38:
            t2 = Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuildRequestProcessor.GetFleetCombatRatingRequiredToBuildStation(unitClass);
            MEM32(sectorPosition) = 0;
            if (MEM32(fleet + 0x178) >= 0) {
                f0 = t2;
                f1 = MEM32(fleet + 0x178);
                goto L_210AC68;
            }
            if (MEM32(fleet + 0x178) < 0) goto L_210ACD0;
            f0 = (t2 - MEM32(fleet + 0x178));
            goto L_210AC78;
            L_210AC68:
            if (f1 <= (f0 + f0)) goto L_210ACA4;
            f0 = (f1 - f0);
            L_210AC78:
            MEM32(sectorPosition) = ((f0 / ?) >= 0 ? ((min((f0 / ?), ?) * ?) + 0) : 0);
            L_210ACA4:
            if (MEM64(fleet + 0x20) == 0) {
                x0 = MEM64(fleet + 0x20);
                goto L_210ACE8;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(MEM64(fleet + 0x20), sector);
            MEM32(sectorPosition) = (MEM32(sectorPosition) - (float)(t3));
            x0 = 1;
            goto L_210ACD4;
            L_210ACD0:
            x0 = 0;
            L_210ACD4:
            return x0;
            L_210ACE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210B468 Offset: 0x210B468
        private static float GetFleetCombatRatingRequiredToBuildStation(UnitClass unitClass)
        {
            if (unitClass == 0) {
                x0 = unitClass;
                goto L_210B50C;
            }
            if (MEM32(unitClass + 0x38) <= 0x10) {
                x8 = MEM32(unitClass + 0x38);
                goto L_210B49C;
            }
            if (MEM32(unitClass + 0x38) <= 0x400) {
                x8 = MEM32(unitClass + 0x38);
                goto L_210B4C0;
            }
            if (MEM32(unitClass + 0x38) == 0x800) goto L_210B504;
            if (MEM32(unitClass + 0x38) == 1) goto L_210B504;
            goto L_210B4F8;
            L_210B49C:
            if (x8 <= 4) goto L_210B4DC;
            f0 = (x8 == 0x10 ? ? : ?);
            f1 = ?;
            goto L_210B4D4;
            L_210B4C0:
            f0 = (x8 == 8 ? ? : ?);
            f1 = ?;
            L_210B4D4:
            goto L_210B504;
            L_210B4DC:
            if ((x8 - 1) < 2) goto L_210B500;
            if (x8 != 4) goto L_210B4F8;
            goto L_210B504;
            L_210B4F8:
            goto L_210B504;
            L_210B500:
            L_210B504:
            return unitClass;
            L_210B50C:
            IL2CPP_THROW_NULL_REFERENCE(unitClass);
        }

        // RVA: 0x210B510 Offset: 0x210B510
        public int get_MaxConcurrentBuildStationRequests()
        {
            if ((*(0x3B0BCC1) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_210B53C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            *(0x3B0BCC1) = 1;
            L_210B53C:
            if (this.factionAI == 0) goto L_210B594;
            if (MEM64(this.factionAI + 0xA8) == 0) {
                x0 = MEM64(this.factionAI + 0xA8);
                goto L_210B594;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(MEM64(this.factionAI + 0xA8));
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_210B560;
            }
            x0 = 1;
            goto L_210B588;
            L_210B560:
            if (this.factionAI == 0) goto L_210B594;
            if (MEM64(this.factionAI + 0xA8) == 0) goto L_210B594;
            if (MEM64(MEM64(this.factionAI + 0xA8) + 0x1A8) == 0) goto L_210B594;
            x0 = (MEM32(MEM64(MEM64(this.factionAI + 0xA8) + 0x1A8) + 0x18) < 3 ? MEM32(MEM64(MEM64(this.factionAI + 0xA8) + 0x1A8) + 0x18) : 3);
            L_210B588:
            return x0;
            L_210B594:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210AF94 Offset: 0x210AF94
        public bool CanRequestToBuildNewStations()
        {
            if ((*(0x3B0BCC2) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_210AFC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAIBuildStationRequest>.get_Count()));
            *(0x3B0BCC2) = 1;
            L_210AFC0:
            if (this.buildStationRequests == 0) goto L_210AFE8;
            t1 = Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuildRequestProcessor.get_MaxConcurrentBuildStationRequests(this);
            return (MEM32(this.buildStationRequests + 0x18) < t1 ? 1 : 0);
            L_210AFE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
