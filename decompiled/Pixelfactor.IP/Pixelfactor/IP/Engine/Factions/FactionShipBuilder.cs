// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 2001
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionShipBuilder
    {
        // ---- Fields ----
        public const float TimeoutBuildSeconds = 5000;
        private FactionAIBase factionAI; // 0x10
        protected Nullable<FactionAIShipBuildItem> bestBuildItem; // 0x18
        private FactionAIBuildOrder nextBuildOrder; // 0x40
        private static List<Sector> shipBuildSectorCache; // 0x0
        public List<FactionShipBuilder.ShipBuildLocationItem> ShipBuildLocationCache; // 0x48
        private float lastCachedShipBuildLocationTime; // 0x50

        // ---- Methods ----

        // RVA: 0x20FFAC4 Offset: 0x20FFAC4
        public FactionAIBase get_FactionAI()
        {
            return this.factionAI;
        }

        // RVA: 0x20FFACC Offset: 0x20FFACC
        public void set_FactionAI(FactionAIBase value)
        {
            this.factionAI = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x20FFAD4 Offset: 0x20FFAD4
        public bool BuildShips(float rpMultiplier, int buildCap, bool includeUnaffordableFromCredits, bool includeUnaffordableFromRp)
        {
            if ((*(0x3B0BC66) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x1 = rpMultiplier;
                x19 = this;
                x2 = buildCap;
                x20 = includeUnaffordableFromCredits;
                x21 = buildCap;
                x22 = rpMultiplier;
                x3 = includeUnaffordableFromCredits;
                x4 = includeUnaffordableFromRp;
                goto L_20FFB30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot build ships without determining strategy" /* string literal */);
            *(0x3B0BC66) = 1;
            f8 = f0;
            L_20FFB30:
            local_3c = 0;
            if (this.factionAI == 0) goto L_20FFD3C;
            if (MEM64(this.factionAI + 0x48) != 0) {
                x23 = this.factionAI;
                goto L_20FFB7C;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x23 = this.factionAI;
                x24 = &slot("Cannot build ships without determining strategy" /* string literal */);
                goto L_20FFB64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x23 = this.factionAI;
            x24 = &slot("Cannot build ships without determining strategy" /* string literal */);
            L_20FFB64:
            UnityEngine.Debug.LogError(MEM64(x24), x23);
            if (this.factionAI == 0) goto L_20FFD3C;
            x23 = this.factionAI;
            L_20FFB7C:
            if (MEM64(x23 + 0xA8) == 0) {
                x0 = MEM64(x23 + 0xA8);
                goto L_20FFD3C;
            }
            Pixelfactor.IP.Engine.Factions.Faction.FindAndPickHomeSectorIfNull(MEM64(x23 + 0xA8));
            t1 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.CanBuildShips(this, (sp + 0x3c));
            if ((t1 & 1) == 0) goto L_20FFD10;
            local_3c = (0 < rpMultiplier ? 0 : rpMultiplier);
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                goto L_20FFD3C;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CalculateAvailableRp(this.factionAI, 0);
            if (this.nextBuildOrder == 0) {
                x22 = (this + 0x40);
                x23 = t2;
                x25 = (0 < rpMultiplier ? 0 : rpMultiplier);
                x8 = this.nextBuildOrder;
                goto L_20FFBEC;
            }
            if (this.factionAI == 0) {
                x0 = t2;
                goto L_20FFD3C;
            }
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIBuildOrder.IsValid(this.nextBuildOrder, MEM64(this.factionAI + 0xA8));
            if ((t3 & 1) != 0) {
                x22 = (this + 0x40);
                x23 = t2;
                x25 = (0 < rpMultiplier ? 0 : rpMultiplier);
                goto L_20FFC30;
            }
            x22 = (this + 0x40);
            x23 = t2;
            x25 = (0 < rpMultiplier ? 0 : rpMultiplier);
            L_20FFBEC:
            t4 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.FindBestShipBuildItem(this, x23, (buildCap & 1), (includeUnaffordableFromCredits & 1));
            MEM64(this + 0x38) = local_28;
            MEM64(this + 0x28) = local_18;
            this.bestBuildItem = local_8;
            IL2CPP_WRITE_BARRIER((this + 0x20), 0);
            Pixelfactor.IP.Engine.Factions.FactionShipBuilder.UpdateNextBuildOrder(this);
            L_20FFC30:
            t5 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.CanBuildNextBuildOrder(this, x23);
            if ((t5 & 1) == 0) {
                x1 = this.nextBuildOrder;
                x26 = 0;
                goto L_20FFCE4;
            }
            if (x25 < 1) {
                x1 = this.nextBuildOrder;
                x26 = 0;
                goto L_20FFCE4;
            }
            x1 = this.nextBuildOrder;
            x24 = (this + 0x20);
            x26 = 0;
            x27 = (this + 0x18);
            L_20FFC5C:
            Pixelfactor.IP.Engine.Factions.FactionShipBuilder.ExecuteBuildOrder(this, x1);
            if (this.nextBuildOrder == 0) goto L_20FFD3C;
            this.nextBuildOrder = 0;
            IL2CPP_WRITE_BARRIER(x22, 0);
            Pixelfactor.IP.Engine.Factions.FactionShipBuilder.FindBestShipBuildItem(this, (x23 - MEM32(this.nextBuildOrder + 0x18)), (buildCap & 1), (includeUnaffordableFromCredits & 1));
            MEM64(x27 + 0x20) = local_28;
            MEM64(x27) = local_8;
            MEM64(x27 + 0x8) = local_18;
            IL2CPP_WRITE_BARRIER(x24, 0);
            Pixelfactor.IP.Engine.Factions.FactionShipBuilder.UpdateNextBuildOrder(this);
            t6 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.CanBuildNextBuildOrder(this, (x23 - MEM32(this.nextBuildOrder + 0x18)));
            if ((t6 & 1) == 0) {
                x1 = this.nextBuildOrder;
                x26 = (x26 + 1);
                goto L_20FFCE4;
            }
            if ((x26 + 1) < x25) {
                x1 = this.nextBuildOrder;
                x23 = (x23 - MEM32(this.nextBuildOrder + 0x18));
                x26 = (x26 + 1);
                goto L_20FFC5C;
            }
            x1 = this.nextBuildOrder;
            x26 = (x26 + 1);
            L_20FFCE4:
            if (x1 == 0) goto L_20FFD14;
            t7 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.IsBuildOrderTimedOut(this);
            if ((t7 & 1) == 0) goto L_20FFD14;
            if (MEM64(x22) == 0) goto L_20FFD14;
            MEM64(x22) = 0;
            IL2CPP_WRITE_BARRIER(x22, 0);
            goto L_20FFD14;
            L_20FFD10:
            x26 = 0;
            L_20FFD14:
            return (x26 > 0 ? 1 : 0);
            L_20FFD3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210029C Offset: 0x210029C
        public bool CanBuildNextBuildOrder(int availableRp)
        {
            t1 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.IsBuildOrderValid(this, this.nextBuildOrder, availableRp);
            if ((t1 & 1) == 0) goto L_21002D4;
            if (this.nextBuildOrder == 0) goto L_21002D4;
            if (MEM32(this.nextBuildOrder + 0x18) <= availableRp) {
                x19 = this;
                x8 = this.nextBuildOrder;
                goto L_21002E4;
            }
            L_21002D4:
            return 0;
            L_21002E4:
            return Pixelfactor.IP.Engine.Factions.FactionShipBuilder.IsAffordableFromCredits(this, MEM32(x8 + 0x30)); // tail call
        }

        // RVA: 0x20FFD40 Offset: 0x20FFD40
        public bool CanBuildShips(out int maxBuildable)
        {
            if ((*(0x3B0BC67) & 1) != 0) {
                x1 = maxBuildable;
                x19 = maxBuildable;
                x20 = this;
                goto L_20FFD80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC67) = 1;
            L_20FFD80:
            MEM32(maxBuildable) = 0;
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                goto L_20FFE68;
            }
            if (MEM64(this.factionAI + 0xE0) == 0) {
                x0 = this.factionAI;
                goto L_20FFE68;
            }
            if (MEM8(MEM64(this.factionAI + 0xE0) + 0x35) == 0) goto L_20FFDD8;
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_HomeSector(this.factionAI);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                goto L_20FFDC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            L_20FFDC4:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) == 0) goto L_20FFDEC;
            L_20FFDD8:
            return 0;
            L_20FFDEC:
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                goto L_20FFE68;
            }
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_FactionTypeInfo(this.factionAI);
            if (this.factionAI == 0) {
                x0 = t3;
                goto L_20FFE68;
            }
            if (MEM64(this.factionAI + 0xE0) == 0) {
                x0 = t3;
                goto L_20FFE68;
            }
            if (MEM64(this.factionAI + 0xA8) == 0) {
                x0 = MEM64(this.factionAI + 0xA8);
                goto L_20FFE68;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetCountOfUnitType(MEM64(this.factionAI + 0xA8), 1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder) + 0xE0) != 0) {
                x20 = t3;
                x21 = MEM32(MEM64(this.factionAI + 0xE0) + 0x6C);
                x22 = t4;
                goto L_20FFE48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder));
            x20 = t3;
            x21 = MEM32(MEM64(this.factionAI + 0xE0) + 0x6C);
            x22 = t4;
            L_20FFE48:
            return Pixelfactor.IP.Engine.Factions.FactionShipBuilder.ShipCountWithinCapacity(x20, x21, x22, maxBuildable); // tail call
            L_20FFE68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210045C Offset: 0x210045C
        public static bool ShipCountWithinCapacity(FactionTypeInfo factionType, int fixedShipCount, int currentShipCount, out int maxBuildable)
        {
            if ((*(0x3B0BC68) & 1) != 0) {
                x1 = fixedShipCount;
                x19 = maxBuildable;
                x2 = currentShipCount;
                x20 = factionType;
                x21 = currentShipCount;
                x22 = fixedShipCount;
                x3 = maxBuildable;
                goto L_2100498;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BC68) = 1;
            L_2100498:
            MEM32(maxBuildable) = 10;
            if (((fixedShipCount >> 31) & 1) != 0) goto L_21004B4;
            x8 = ((fixedShipCount - currentShipCount) < 10 ? (fixedShipCount - currentShipCount) : 10);
            x9 = (fixedShipCount - currentShipCount);
            goto L_210057C;
            L_21004B4:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21004CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21004CC:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_21004EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_21004EC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2100500;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2100500:
            if (factionType == 0) goto L_2100598;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2100598;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetShipCountByFactionType(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM32(factionType + 0x28));
            if (MEM8(x23 + 0x7FB) != 0) {
                x21 = t1;
                goto L_210053C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x21 = t1;
            L_210053C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2100550;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2100550:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2100598;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetFactionTypeShipCap(MEM64(MEM64(x0 + 0xB8) + 0x10), factionType);
            x8 = (MEM32(maxBuildable) < (t2 - x21) ? MEM32(maxBuildable) : (t2 - x21));
            x9 = (MEM32(maxBuildable) < (t2 - x21) ? MEM32(maxBuildable) : (t2 - x21));
            L_210057C:
            MEM32(maxBuildable) = x8;
            return (x9 > 0 ? 1 : 0);
            L_2100598:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21003B0 Offset: 0x21003B0
        private bool IsBuildOrderValid(FactionAIBuildOrder nextBuildOrder, int availableRp)
        {
            if (nextBuildOrder == 0) goto L_2100428;
            if (this.factionAI == 0) {
                x0 = this;
                x1 = nextBuildOrder;
                x2 = availableRp;
                goto L_210043C;
            }
            if (MEM64(this.factionAI + 0xA8) == 0) {
                x0 = MEM64(this.factionAI + 0xA8);
                goto L_210043C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.EstimateNonMinorShipAndStationCount(MEM64(this.factionAI + 0xA8));
            if (this.factionAI == 0) {
                x0 = t1;
                goto L_210043C;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBuildOrder.IsValid(nextBuildOrder, MEM64(this.factionAI + 0xA8));
            if ((t2 & 1) == 0) goto L_2100428;
            t3 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.IsBuildOrderAffordable(this, nextBuildOrder, availableRp);
            x0 = (((t1 > 0 ? 1 : 0) | t3) & 1);
            goto L_210042C;
            L_2100428:
            x0 = 0;
            L_210042C:
            return x0;
            L_210043C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21002F8 Offset: 0x21002F8
        private bool IsBuildOrderTimedOut()
        {
            if ((*(0x3B0BC69) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_210032C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BC69) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_210032C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_210033C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_210033C:
            if (*(0x3B067FB) != 0) goto L_210035C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_210035C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2100370;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2100370:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21003AC;
            if (this.nextBuildOrder == 0) goto L_21003AC;
            return (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) > (MEM64(this.nextBuildOrder + 0x10) + *(0x2B44B20)) ? 1 : 0);
            L_21003AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2100440 Offset: 0x2100440
        public bool CanBuild(int availableRp)
        {
            if (this.nextBuildOrder == 0) goto L_2100454;
            return Pixelfactor.IP.Engine.Factions.FactionShipBuilder.IsBuildOrderAffordable(this, this.nextBuildOrder, availableRp); // tail call
            L_2100454:
            return 0;
        }

        // RVA: 0x210059C Offset: 0x210059C
        private bool IsBuildOrderAffordable(FactionAIBuildOrder buildOrder, int availableRp)
        {
            if (buildOrder == 0) {
                x0 = this;
                x1 = buildOrder;
                x2 = availableRp;
                goto L_21005C8;
            }
            if (MEM32(buildOrder + 0x18) <= availableRp) goto L_21005BC;
            return 0;
            L_21005BC:
            return Pixelfactor.IP.Engine.Factions.FactionShipBuilder.IsAffordableFromCredits(0, MEM32(buildOrder + 0x30)); // tail call
            L_21005C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21005E0 Offset: 0x21005E0
        public bool IsAffordableFromCredits(int creditsCost)
        {
            if (this.factionAI == 0) {
                x0 = this;
                x1 = creditsCost;
                goto L_210064C;
            }
            if (MEM64(this.factionAI + 0xE0) == 0) goto L_210064C;
            if (MEM8(MEM64(this.factionAI + 0xE0) + 0x30) == 0) {
                x19 = creditsCost;
                x8 = this.factionAI;
                goto L_210060C;
            }
            x0 = 0;
            x8 = this.factionAI;
            goto L_2100628;
            L_210060C:
            if (MEM64(x8 + 0xA8) == 0) {
                x0 = MEM64(x8 + 0xA8);
                goto L_210064C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_CreditsReserve(MEM64(x8 + 0xA8));
            if (MEM64(x0 + 0x10) == 0) {
                x0 = t1;
                goto L_210064C;
            }
            x0 = t1;
            x8 = MEM64(x0 + 0x10);
            L_2100628:
            if (MEM64(x8 + 0xA8) == 0) goto L_210064C;
            return ((MEM32(MEM64(x8 + 0xA8) + 0x160) - x0) >= creditsCost ? 1 : 0);
            L_210064C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21005CC Offset: 0x21005CC
        private bool IsAffordable(int creditsCost, int rpCost, int availableRp)
        {
            if (availableRp >= rpCost) goto L_21005DC;
            return 0;
            L_21005DC:
        }

        // RVA: 0x2100650 Offset: 0x2100650
        public void GetShipBuildSectorsNonAlloc(List<Sector> sectors)
        {
            if ((*(0x3B0BC6A) & 1) != 0) {
                x1 = sectors;
                x19 = sectors;
                x20 = this;
                goto L_21006F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<SectorFinder.SectorResult, Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder.<GetShipBuildSectorsNonAlloc>b__17_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<SectorFinder.SectorResult, Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder.<>c.<GetShipBuildSectorsNonAlloc>b__17_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder.<>c));
            *(0x3B0BC6A) = 1;
            L_21006F8:
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                goto L_21008D8;
            }
            if (MEM32(this.factionAI + 0xC0) == 0) {
                x0 = this.factionAI;
                x24 = &slot(methodof(System.Collections.Generic.List<Sector>.AddRange()));
                goto L_21008B0;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_HomeSector(this.factionAI);
            if (this.factionAI == 0) {
                x0 = t1;
                goto L_21008D8;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.factionAI) + 0x178))(this.factionAI, MEM64(MEM64(this.factionAI) + 0x180), x2, x3, x4, x5, x6, x7);
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), t2);
            if (this.factionAI == 0) goto L_21008D8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.SectorFinder) + 0xE0) != 0) {
                x21 = t1;
                x22 = MEM64(this.factionAI + 0xA8);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
                x24 = &slot(methodof(System.Collections.Generic.List<Sector>.AddRange()));
                x25 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder.<>c));
                goto L_210077C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SectorFinder));
            x21 = t1;
            x22 = MEM64(this.factionAI + 0xA8);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.SectorFinder));
            x24 = &slot(methodof(System.Collections.Generic.List<Sector>.AddRange()));
            x25 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder.<>c));
            L_210077C:
            Pixelfactor.IP.Engine.SectorFinder.FindNavigableDiscoveredSectorsWithinJumpDistanceOf(x21, 0, x22, 0);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                x21 = MEM64(MEM64(MEM64(x23) + 0xB8));
                goto L_21007B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            x21 = MEM64(MEM64(MEM64(x23) + 0xB8));
            L_21007B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_210081C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<SectorFinder.SectorResult, Sector>));
                goto L_21007D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x25);
            x22 = &slot(typeof(System.Func<SectorFinder.SectorResult, Sector>));
            L_21007D8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21008D8;
            System.Func<SectorFinder.SectorResult, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder.<>c.<GetShipBuildSectorsNonAlloc>b__17_0()));
            MEM64(MEM64(MEM64(x25) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x25) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_210081C:
            t3 = System.Linq.Enumerable.Select<SectorFinder.SectorResult, object>(x21, x22);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Sector, bool>));
            if (x0 == 0) goto L_21008D8;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder.<GetShipBuildSectorsNonAlloc>b__17_1()));
            t4 = System.Linq.Enumerable.Where<object>(t3, x0);
            if (sectors == 0) {
                x0 = t4;
                goto L_21008D8;
            }
            System.Collections.Generic.List<object>.AddRange(sectors, t4);
            return;
            L_21008B0:
            if (sectors == 0) goto L_21008D8;
            System.Collections.Generic.List<object>.AddRange(sectors, MEM64(x0 + 0xC8)); // tail call
            return;
            L_21008D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21008F8 Offset: 0x21008F8
        public void CacheShipBuildLocationCache(FactionShipBuildSettings buildSettings)
        {
            if ((*(0x3B0BC6B) & 1) != 0) {
                x1 = buildSettings;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder));
                x20 = this;
                x21 = 0x3b0b000;
                x22 = buildSettings;
                goto L_2100A30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitShipTraderItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitShipTraderItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitShipTraderItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionShipBuilder.ShipBuildLocationItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionShipBuilder.ShipBuildLocationItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitShipTraderItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC6B) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder));
            x21 = 0x3b0b000;
            L_2100A30:
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2100A5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2100A5C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_2101104;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_2100A8C;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_2100A8C:
            if (this.ShipBuildLocationCache == 0) goto L_2101104;
            MEM32(this.ShipBuildLocationCache + 0x18) = 0;
            MEM32(this.ShipBuildLocationCache + 0x1C) = (MEM32(this.ShipBuildLocationCache + 0x1C) + 1);
            if (MEM32(this.ShipBuildLocationCache + 0x18) < 1) {
                x2 = MEM32(this.ShipBuildLocationCache + 0x18);
                goto L_2100AB8;
            }
            System.Array.Clear(MEM64(this.ShipBuildLocationCache + 0x10), 0, MEM32(this.ShipBuildLocationCache + 0x18));
            L_2100AB8:
            t1 = UnityEngine.Time.get_time();
            this.lastCachedShipBuildLocationTime = t1;
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                goto L_2101104;
            }
            if (MEM64(this.factionAI + 0x58) == 0) {
                x0 = this.factionAI;
                goto L_2101104;
            }
            if (MEM32(MEM64(this.factionAI + 0x58) + 0x20) != 0) {
                x0 = this.factionAI;
                goto L_2100AEC;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.CacheBuildableShipUnitClasses(this.factionAI);
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                goto L_2101104;
            }
            x0 = this.factionAI;
            L_2100AEC:
            if (MEM64(x0 + 0x58) == 0) goto L_2101104;
            if (MEM32(MEM64(x0 + 0x58) + 0x20) == 0) goto L_21010AC;
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2100B10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2100B10:
            local_c8 = buildSettings;
            Pixelfactor.IP.Engine.Factions.FactionShipBuilder.GetShipBuildSectorsNonAlloc(this, MEM64(MEM64(x0 + 0xB8)));
            if (MEM64(MEM64(MEM64(x19) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x19) + 0xB8));
                goto L_2101104;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x19) + 0xB8)));
            local_60 = MEM64((sp + 0xa0));
            local_70 = local_b0;
            f9 = 0;
            x0 = t2;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitShipTraderItem>.MoveNext()));
            x21 = ((sp + 8) + 8);
            x26 = &slot(typeof(UnityEngine.Object));
            x27 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            L_2100B90:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2101098;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_2100BBC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_2100BBC:
            t4 = UnityEngine.Object.op_Inequality(buildSettings, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2100B90;
            }
            if (buildSettings == 0) {
                x0 = t4;
                goto L_2101100;
            }
            t5 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(buildSettings, 2);
            if (t5 == 0) {
                x0 = t5;
                goto L_2100B90;
            }
            if (MEM32(t5 + 0x20) == 0) {
                x0 = t5;
                goto L_2100B90;
            }
            if (this.factionAI == 0) {
                x0 = t5;
                goto L_2101110;
            }
            if (MEM64(this.factionAI + 0xA8) == 0) {
                x0 = t5;
                goto L_2101114;
            }
            t6 = Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.GetSectorPreference(buildSettings, MEM64(MEM64(this.factionAI + 0xA8) + 0x68));
            t7 = System.Collections.Generic.HashSet<object>.GetEnumerator(t5);
            local_40 = local_8;
            local_50 = local_18;
            f8 = t6;
            x0 = t7;
            L_2100C40:
            t8 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_2100F54;
            }
            if (this.factionAI == 0) {
                x0 = t8;
                goto L_2100FB4;
            }
            if (MEM64(this.factionAI + 0xA8) == 0) {
                x0 = t8;
                goto L_2100FBC;
            }
            if (MEM64(MEM64(this.factionAI + 0xA8) + 0xA0) == 0) {
                x0 = MEM64(MEM64(this.factionAI + 0xA8) + 0xA0);
                goto L_2100FC4;
            }
            t9 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscoveredOrOwned(MEM64(MEM64(this.factionAI + 0xA8) + 0xA0), buildSettings, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_2100C40;
            }
            t10 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.IsValidBuildLocation(t9, buildSettings);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_2100C40;
            }
            if (buildSettings == 0) {
                x0 = t10;
                goto L_2100FCC;
            }
            if (MEM64(buildSettings + 0x88) == 0) {
                x0 = MEM64(buildSettings + 0x88);
                goto L_2100FD4;
            }
            t11 = Pixelfactor.IP.Engine.UnitComponentHolder.get_IsDockable(MEM64(buildSettings + 0x88));
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_2100C40;
            }
            t12 = Pixelfactor.IP.Engine.Unit.get_ShipTrader(buildSettings);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = t12;
                goto L_2100CC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = t12;
            L_2100CC4:
            t13 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_2100C40;
            }
            if (this.factionAI == 0) {
                x0 = t13;
                goto L_2100FDC;
            }
            if (MEM8(this.factionAI + 0xC4) == 0) {
                x24 = MEM64(buildSettings + 0xA8);
                goto L_2100D14;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = MEM64(buildSettings + 0xA8);
                x25 = MEM64(this.factionAI + 0xA8);
                goto L_2100D00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = MEM64(buildSettings + 0xA8);
            x25 = MEM64(this.factionAI + 0xA8);
            L_2100D00:
            t14 = UnityEngine.Object.op_Equality(x24, x25);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_2100C40;
            }
            L_2100D14:
            t15 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.CanBuildAtDockOwnedBy(this, x24);
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_2100C40;
            }
            if (this.factionAI == 0) {
                x0 = t15;
                goto L_2100FE4;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x25 = MEM64(this.factionAI + 0xA8);
                goto L_2100D40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x25 = MEM64(this.factionAI + 0xA8);
            L_2100D40:
            t16 = UnityEngine.Object.op_Equality(x24, x25);
            if ((t16 & 1) == 0) {
                f10 = 0;
                x0 = t16;
                goto L_2100D68;
            }
            if (buildSettings == 0) {
                x0 = t16;
                goto L_2100FEC;
            }
            f10 = (MEM32(buildSettings + 0x20) + f9);
            x0 = t16;
            L_2100D68:
            if (x23 == 0) goto L_2100FF4;
            t17 = Pixelfactor.IP.Engine.UnitShipTrader.GetShipItems(x23);
            if (t17 == 0) {
                x0 = t17;
                goto L_2100FFC;
            }
            t18 = System.Collections.Generic.List<object>.GetEnumerator(t17);
            local_20 = local_8;
            local_30 = local_18;
            f10 = (f8 + f10);
            x0 = t18;
            L_2100DA4:
            t19 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t19 & 1) == 0) {
                x0 = t19;
                goto L_2100EB0;
            }
            if (this.factionAI == 0) {
                x0 = t19;
                goto L_2100EE0;
            }
            if (x24 == 0) {
                x0 = t19;
                goto L_2100EE8;
            }
            if (MEM64(x24 + 0x18) == 0) {
                x0 = t19;
                goto L_2100EF0;
            }
            if (MEM64(this.factionAI + 0x58) == 0) {
                x0 = MEM64(this.factionAI + 0x58);
                goto L_2100EF8;
            }
            t20 = System.Collections.Generic.HashSet<int>.Contains(MEM64(this.factionAI + 0x58), MEM32(MEM64(x24 + 0x18) + 0xC4));
            if ((t20 & 1) == 0) {
                x0 = t20;
                goto L_2100DA4;
            }
            local_8 = 0;
            local_10 = buildSettings;
            local_18 = 0;
            IL2CPP_WRITE_BARRIER(x21, buildSettings);
            local_8 = MEM64(x24 + 0x18);
            IL2CPP_WRITE_BARRIER((sp + 8), MEM64(x24 + 0x18));
            local_18 = f10;
            if (this.ShipBuildLocationCache == 0) goto L_2100F00;
            local_80 = MEM64(x24 + 0x18);
            local_90 = f10;
            MEM32(this.ShipBuildLocationCache + 0x1C) = (MEM32(this.ShipBuildLocationCache + 0x1C) + 1);
            if (MEM64(this.ShipBuildLocationCache + 0x10) == 0) goto L_2100F08;
            if (MEM64(this.ShipBuildLocationCache + 0x18) >= MEM32(MEM64(this.ShipBuildLocationCache + 0x10) + 0x18)) {
                x10 = local_b0;
                x23 = this.ShipBuildLocationCache;
                goto L_2100E80;
            }
            MEM32(this.ShipBuildLocationCache + 0x18) = (MEM64(this.ShipBuildLocationCache + 0x18) + 1);
            MEM64((MEM64(this.ShipBuildLocationCache + 0x10) + (MEM64(this.ShipBuildLocationCache + 0x18) * 0x18)) + 0x30) = f10;
            MEM64((MEM64(this.ShipBuildLocationCache + 0x10) + (MEM64(this.ShipBuildLocationCache + 0x18) * 0x18)) + 0x20) = MEM64(x24 + 0x18);
            IL2CPP_WRITE_BARRIER(((MEM64(this.ShipBuildLocationCache + 0x10) + (MEM64(this.ShipBuildLocationCache + 0x18) * 0x18)) + 0x20), 0);
            goto L_2100DA4;
            L_2100E80:
            MEM64((sp + 0xa0)) = MEM64(x24 + 0x18);
            local_b0 = f10;
            System.Collections.Generic.List<FactionShipBuilder.ShipBuildLocationItem>.AddWithResize(x23, (sp + 0xa0));
            goto L_2100DA4;
            L_2100EB0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (0 != 0) {
                x22 = 0;
                goto L_2101004;
            }
            if (6 == 6) {
                x22 = 0;
                goto L_2100C40;
            }
            if (6 == 0) {
                x22 = 0;
                goto L_2100C40;
            }
            x23 = 6;
            goto L_2100F84;
            L_2100EE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2101100;
            L_2100EE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2101100;
            L_2100EF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2101100;
            L_2100EF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2101100;
            L_2100F00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2101100;
            L_2100F08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2101100;
            L_2100F54:
            x22 = 0;
            x23 = 4;
            L_2100F5C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x40));
            if (x22 != 0) goto L_2101108;
            if ((x23 | 4) == 4) goto L_2100B90;
            goto L_2101098;
            L_2100F84:
            x22 = 0;
            goto L_2100F5C;
            L_2100FB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2101100;
            L_2100FBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2101100;
            L_2100FC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2101100;
            L_2100FCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2101100;
            L_2100FD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2101100;
            L_2100FDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2101108;
            L_2100FE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2101108;
            L_2100FEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2101108;
            L_2100FF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2101108;
            L_2100FFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2101108;
            L_2101004:
            il2cpp_helper_0xAF5570(x22);
            goto L_2101108;
            L_2101098:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            L_21010AC:
            return;
            L_2101100:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2101104:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2101108:
            il2cpp_helper_0xAF5570(x22);
            L_2101110:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2101114:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            il2cpp_helper_0xAF5570(x22);
            goto L_2101154;
            L_2101154:
            if (x1 != 1) {
                x19 = x0;
                goto L_2101194;
            }
            t21 = __cxa_begin_catch(x0);
            t22 = __cxa_end_catch(t21);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t21) == 0) goto L_21010AC;
            il2cpp_helper_0xAF5570(MEM64(t21));
            x19 = x0;
            L_2101194:
            x20 = 0;
            goto L_21011A0;
            L_21011A0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (x20 != 0) goto L_21011C0;
            _Unwind_Resume(x19);
            L_21011C0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x210138C Offset: 0x210138C
        public FactionStrategy GetNextBuildItemStrategy()
        {
            if ((*(0x3B0BC6C) & 1) != 0) {
                x0 = this;
                x19 = 0x3b0b000;
                x20 = this;
                goto L_21013E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAIStrategyItem>.GetEnumerator()));
            *(0x3B0BC6C) = 1;
            x19 = 0x3b0b000;
            L_21013E8:
            local_20 = f0;
            local_28 = f0;
            if (this.factionAI == 0) goto L_210151C;
            if (MEM64(this.factionAI + 0x48) == 0) goto L_210151C;
            if (MEM64(MEM64(this.factionAI + 0x48) + 0x30) == 0) {
                x0 = MEM64(MEM64(this.factionAI + 0x48) + 0x30);
                goto L_210151C;
            }
            t1 = System.Collections.Generic.List<FactionAIStrategyItem>.GetEnumerator(MEM64(MEM64(this.factionAI + 0x48) + 0x30));
            local_20 = local_0;
            local_28 = local_8;
            f8 = 0;
            x0 = t1;
            x19 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.MoveNext()));
            L_210143C:
            t2 = System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21014E4;
            }
            if (this.factionAI == 0) {
                x0 = t2;
                goto L_210150C;
            }
            if (MEM64(this.factionAI + 0xE0) == 0) {
                x0 = t2;
                goto L_2101510;
            }
            if (x21 != 0x10) {
                x0 = t2;
                x8 = this.factionAI;
                goto L_2101480;
            }
            if (((MEM32(MEM64(this.factionAI + 0xE0) + 0x6C) >> 31) & 1) == 0) {
                x0 = t2;
                x8 = this.factionAI;
                goto L_2101480;
            }
            if (MEM64(this.factionAI + 0xA8) == 0) {
                x0 = t2;
                goto L_2101518;
            }
            if (MEM8(MEM64(this.factionAI + 0xA8) + 0xB8) == 0) {
                x0 = t2;
                goto L_210143C;
            }
            x0 = t2;
            x8 = this.factionAI;
            L_2101480:
            if (MEM64(x8 + 0x48) == 0) goto L_2101514;
            if (((x21 >> 32) / MEM32(MEM64(x8 + 0x48) + 0x20)) <= 0) goto L_210143C;
            if (MEM64(x8 + 0xA8) == 0) goto L_2101520;
            if (MEM64(MEM64(x8 + 0xA8) + 0x48) == 0) {
                x0 = MEM64(MEM64(x8 + 0xA8) + 0x48);
                goto L_2101524;
            }
            t3 = Pixelfactor.IP.Engine.Factions.FactionFleetComposition.GetPercentageOf(MEM64(MEM64(x8 + 0xA8) + 0x48), x21);
            f8 = (((x19 == 0 ? 1 : 0) | ((((x21 >> 32) / MEM32(MEM64(x8 + 0x48) + 0x20)) - t3) > f8 ? 1 : 0)) != 0 ? (((x21 >> 32) / MEM32(MEM64(x8 + 0x48) + 0x20)) - t3) : f8);
            x19 = (((x19 == 0 ? 1 : 0) | ((((x21 >> 32) / MEM32(MEM64(x8 + 0x48) + 0x20)) - t3) > f8 ? 1 : 0)) != 0 ? x21 : x19);
            goto L_210143C;
            L_21014E4:
            System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.Dispose((sp + 0x20));
            L_21014F0:
            return x19;
            L_210150C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2101510:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2101514:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2101518:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210151C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2101520:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2101524:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2101544;
            L_2101544:
            if (x1 != 1) {
                x20 = x0;
                goto L_2101578;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_21014F0;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_2101578:
            x21 = 0;
            goto L_2101584;
            L_2101584:
            System.Collections.Generic.List.Enumerator<FactionAIStrategyItem>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_210159C;
            _Unwind_Resume(x20);
            L_210159C:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20FFE6C Offset: 0x20FFE6C
        public Nullable<FactionAIShipBuildItem> FindBestShipBuildItem(int availableRp, bool includeUnaffordableFromCredits, bool includeUnaffordableFromRp)
        {
            if ((*(0x3B0BC6D) & 1) != 0) {
                x0 = this;
                x1 = availableRp;
                x19 = x8;
                x2 = includeUnaffordableFromCredits;
                x20 = availableRp;
                x21 = this;
                x22 = includeUnaffordableFromRp;
                x23 = includeUnaffordableFromCredits;
                x3 = includeUnaffordableFromRp;
                goto L_20FFEC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionShipBuilder.ShipBuildLocationItem>.get_Count()));
            *(0x3B0BC6D) = 1;
            x19 = x8;
            L_20FFEC0:
            if (this.ShipBuildLocationCache == 0) goto L_20FFF88;
            if (MEM32(this.ShipBuildLocationCache + 0x18) == 0) goto L_20FFEF0;
            t1 = UnityEngine.Time.get_time();
            if ((t1 - this.lastCachedShipBuildLocationTime) <= 0x42f00000) goto L_20FFF20;
            L_20FFEF0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder);
                goto L_20FFF08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder));
            L_20FFF08:
            t2 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_DefaultBuildSettings();
            Pixelfactor.IP.Engine.Factions.FactionShipBuilder.CacheShipBuildLocationCache(this, t2);
            x3 = 1;
            goto L_20FFF24;
            L_20FFF20:
            x3 = 0;
            L_20FFF24:
            if (this.ShipBuildLocationCache == 0) {
                x2 = this.ShipBuildLocationCache;
                goto L_20FFF88;
            }
            if (MEM32(this.ShipBuildLocationCache + 0x18) == 0) goto L_20FFF64;
            t3 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.FindBestShipBuildItem(this, availableRp, this.ShipBuildLocationCache, x3, (includeUnaffordableFromCredits & 1), (includeUnaffordableFromRp & 1));
            MEM64(x19 + 0x20) = local_28;
            MEM64(x19) = local_8;
            MEM64(x19 + 0x8) = local_18;
            x0 = t3;
            goto L_20FFF70;
            L_20FFF64:
            MEM64(x19 + 0x20) = 0;
            MEM64(x19) = local_18;
            MEM64(x19 + 0x8) = local_18;
            L_20FFF70:
            return x0;
            L_20FFF88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21015A8 Offset: 0x21015A8
        public static FactionShipBuildSettings get_DefaultBuildSettings()
        {
            if ((*(0x3B0BC6E) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21015D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BC6E) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21015D8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21015E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21015E8:
            if (*(0x3B07B16) != 0) goto L_2101608;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2101608:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_210161C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_210161C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2101648;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2101648;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) == 0) goto L_2101648;
            return MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x2D0) + 0x40);
            L_2101648:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210164C Offset: 0x210164C
        public Nullable<FactionAIShipBuildItem> FindBestShipBuildItem(int availableRp, IEnumerable<FactionShipBuilder.ShipBuildLocationItem> buildLocationItems, bool trustBuildLocationsAreValid, bool includeUnaffordableFromCredits, bool includeUnaffordableFromRp)
        {
            local_28 = availableRp;
            local_2c = trustBuildLocationsAreValid;
            if ((*(0x3B0BC6F) & 1) != 0) {
                x1 = availableRp;
                x19 = buildLocationItems;
                x2 = buildLocationItems;
                x20 = 0x3b0b000;
                x21 = this;
                x22 = includeUnaffordableFromRp;
                x23 = includeUnaffordableFromCredits;
                x24 = x8;
                x3 = trustBuildLocationsAreValid;
                x4 = includeUnaffordableFromCredits;
                x5 = includeUnaffordableFromRp;
                goto L_2101720;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<FactionShipBuilder.ShipBuildLocationItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<FactionShipBuilder.ShipBuildLocationItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionAIShipBuildItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionAIShipBuildItem>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionAIShipBuildItem>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT("Faction ({0}) ship builder could not determine a type of ship to build" /* string literal */);
            *(0x3B0BC6F) = 1;
            x20 = 0x3b0b000;
            x24 = x8;
            L_2101720:
            local_60 = f0;
            local_68 = f0;
            local_80 = f0;
            local_88 = f0;
            local_a0 = 0;
            t1 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.GetNextBuildItemStrategy(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_210178C;
            }
            if (buildLocationItems == 0) {
                x0 = t1;
                goto L_2101BC4;
            }
            if (MEM16(MEM64(buildLocationItems) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<FactionShipBuilder.ShipBuildLocationItem>);
                x26 = t1;
                goto L_210177C;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<FactionShipBuilder.ShipBuildLocationItem>);
            x10 = (MEM64(MEM64(buildLocationItems) + 0xB0) + 8);
            x26 = t1;
            x8 = MEM64(buildLocationItems);
            x9 = MEM16(MEM64(buildLocationItems) + 0x12A);
            L_2101764:
            if (MEM64(x10 - 0x8) == x1) goto L_21017F0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2101764;
            }
            L_210177C:
            il2cpp_helper_0xB00148(buildLocationItems);
            goto L_21017FC;
            L_210178C:
            if (this.factionAI == 0) goto L_2101BC4;
            t2 = System.String.Format("Faction ({0}) ship builder could not determine a type of ship to build" /* string literal */, MEM64(this.factionAI + 0xA8));
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = this.factionAI;
                x20 = t2;
                goto L_21017D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = this.factionAI;
            x20 = t2;
            L_21017D0:
            UnityEngine.Debug.LogError(x20, x19);
            MEM64(x24 + 0x20) = 0;
            MEM64(x24) = f0;
            MEM64(x24 + 0x8) = f0;
            goto L_2101B84;
            L_21017F0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21017FC:
            local_10 = x24;
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x20 = t3;
                goto L_2101BC8;
            }
            local_18 = ((sp + 0x60) + 0x10);
            local_20 = ((sp + 0x60) | 8);
            f8 = ?;
            x0 = t3;
            x20 = t3;
            x24 = 0x3b06000;
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<FactionShipBuilder.ShipBuildLocationItem>));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2101844:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_2101874;
            }
            x1 = local_b0;
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_210185C:
            if (MEM64(x10 - 0x8) == x1) goto L_2101884;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_210185C;
            }
            L_2101874:
            il2cpp_helper_0xB00148(x20);
            goto L_2101890;
            L_2101884:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2101890:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2101AF4;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_21018D0;
            }
            x0 = t4;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21018B8:
            if (MEM64(x10 - 0x8) == x1) goto L_21018E0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21018B8;
            }
            L_21018D0:
            il2cpp_helper_0xB00148(x20);
            goto L_21018EC;
            L_21018E0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            x8 = (x8 + MEM64(x10));
            L_21018EC:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x27) + 0xE0) != 0) goto L_2101914;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            L_2101914:
            if (MEM8(x24 + 0x7FB) != 0) goto L_210192C;
            IL2CPP_RUNTIME_CLASS_INIT(x27);
            MEM8(x24 + 0x7FB) = 1;
            L_210192C:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_2101940;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x0 = MEM64(x27);
            L_2101940:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2101BAC;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.GetUnitClassShipStrategyFlags(MEM64(MEM64(x0 + 0xB8) + 0x10), x19);
            if ((t6 & x26) == 0) {
                x0 = t6;
                goto L_2101844;
            }
            if ((includeUnaffordableFromRp & 1) != 0) {
                x0 = t6;
                goto L_2101978;
            }
            if (x19 == 0) {
                x0 = t6;
                goto L_2101BB0;
            }
            if (MEM32(x19 + 0xBC) > availableRp) {
                x0 = t6;
                goto L_2101844;
            }
            x0 = t6;
            L_2101978:
            if ((includeUnaffordableFromCredits & 1) != 0) goto L_21019A0;
            if (x28 == 0) goto L_2101BB4;
            t7 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.GetCreditsCostOfUnit(this, MEM64(x28 + 0xA8), x19);
            t8 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.IsAffordableFromCredits(this, t7);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_2101844;
            }
            x0 = t8;
            L_21019A0:
            if ((trustBuildLocationsAreValid & 1) == 0) goto L_2101AD4;
            L_21019A8:
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder);
                goto L_21019C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder));
            L_21019C0:
            t9 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_DefaultBuildSettings();
            t10 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.GetShipPreference(this, x19, x26, t9, x4, x5);
            t11 = UnityEngine.Random.get_value();
            t12 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_DefaultBuildSettings();
            if (t12 == 0) {
                x0 = t12;
                goto L_2101BB8;
            }
            if (x19 == 0) {
                x0 = t12;
                goto L_2101BBC;
            }
            if (f0 == 0) {
                f9 = (MEM32(x19 + 0x28) * ((f11 + t10) + (t11 * MEM32(t12 + 0x18))));
                goto L_2101A48;
            }
            t13 = System.Nullable<FactionAIShipBuildItem>.get_Value((sp + 0x80));
            local_60 = local_30;
            local_68 = local_38;
            if ((MEM32(x19 + 0x28) * ((f11 + t10) + (t11 * MEM32(t12 + 0x18)))) <= local_78) {
                x0 = t13;
                goto L_2101844;
            }
            f9 = (MEM32(x19 + 0x28) * ((f11 + t10) + (t11 * MEM32(t12 + 0x18))));
            L_2101A48:
            local_60 = local_78;
            local_68 = local_78;
            local_68 = x28;
            IL2CPP_WRITE_BARRIER(((sp + 0x60) | 8), x28);
            if (x28 == 0) goto L_2101BC0;
            t14 = Pixelfactor.IP.Engine.Unit.get_ShipTrader(x28);
            local_60 = t14;
            IL2CPP_WRITE_BARRIER((sp + 0x60), t14);
            local_70 = x19;
            IL2CPP_WRITE_BARRIER(((sp + 0x60) + 0x10), x19);
            local_78 = f9;
            local_50 = 0;
            local_30 = f2;
            local_38 = f2;
            local_b0 = t14;
            local_b8 = x28;
            System.Nullable<FactionAIShipBuildItem>.ctor((sp + 0x30), (sp + 0xb0));
            local_80 = f2;
            local_88 = f2;
            local_a0 = 0;
            goto L_2101844;
            L_2101AD4:
            t15 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.IsValidBuildLocation(x0, x28);
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_2101844;
            }
            t16 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.IsValidBuildLocationForOurFaction(this, x28);
            if ((t16 & 1) == 0) {
                x0 = t16;
                goto L_2101844;
            }
            goto L_21019A8;
            L_2101AF4:
            x19 = 9;
            x21 = 0;
            L_2101AFC:
            if (x20 == 0) goto L_2101B64;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_2101B3C;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_2101B24:
            if (MEM64(x10 - 0x8) == x1) goto L_2101B4C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2101B24;
            }
            L_2101B3C:
            il2cpp_helper_0xB00148(x20);
            goto L_2101B58;
            L_2101B4C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2101B58:
            t17 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t17;
            L_2101B64:
            if (x21 != 0) goto L_2101BCC;
            if (x19 == 9) goto L_2101B74;
            if (x19 != 0) goto L_2101B84;
            L_2101B74:
            MEM64(includeUnaffordableFromRp + 0x20) = 0;
            MEM64(includeUnaffordableFromRp) = f2;
            MEM64(includeUnaffordableFromRp + 0x8) = f2;
            L_2101B84:
            return x0;
            L_2101BAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2101BB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2101BB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2101BB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2101BBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2101BC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2101BC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2101BC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2101BCC:
            il2cpp_helper_0xAF5570(x21);
            goto L_2101C38;
            L_2101C38:
            if (x1 != 1) {
                x19 = x0;
                goto L_2101C60;
            }
            t18 = __cxa_begin_catch(x0);
            t19 = __cxa_end_catch(t18);
            x0 = t19;
            x19 = 0;
            x21 = MEM64(t18);
            goto L_2101AFC;
            L_2101C60:
            if (x20 == 0) {
                x21 = 0;
                goto L_2101CC8;
            }
            x21 = 0;
            L_2101C68:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_2101CA0;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_2101C88:
            if (MEM64(x10 - 0x8) == x1) goto L_2101CB0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2101C88;
            }
            L_2101CA0:
            il2cpp_helper_0xB00148(x20);
            goto L_2101CBC;
            L_2101CB0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2101CBC:
            t20 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2101CC8:
            if (x21 != 0) goto L_2101CD4;
            _Unwind_Resume(x19);
            L_2101CD4:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x19 = x0;
                goto L_2101C68;
            }
            x19 = x0;
            goto L_2101CC8;
        }

        // RVA: 0x21011CC Offset: 0x21011CC
        public bool IsValidBuildLocation(Unit dock)
        {
            if ((*(0x3B0BC70) & 1) != 0) {
                x1 = dock;
                x19 = dock;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2101200;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC70) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2101200:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2101210;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2101210:
            t1 = UnityEngine.Object.op_Inequality(dock, 0);
            if ((t1 & 1) == 0) goto L_2101264;
            if (dock == 0) {
                x0 = t1;
                goto L_2101274;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDockable(dock);
            if ((t2 & 1) == 0) goto L_2101264;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = MEM64(dock + 0xA8);
                goto L_210124C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = MEM64(dock + 0xA8);
            L_210124C:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_2101264:
            return 0;
            L_2101274:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2101E68 Offset: 0x2101E68
        private bool IsValidBuildLocationForOurFaction(Unit dock)
        {
            if ((*(0x3B0BC71) & 1) != 0) {
                x0 = this;
                x1 = dock;
                x19 = dock;
                x20 = this;
                goto L_2101E9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC71) = 1;
            L_2101E9C:
            if (this.factionAI == 0) goto L_2101F14;
            if (MEM8(this.factionAI + 0xC4) == 0) goto L_2101EF8;
            if (dock == 0) goto L_2101F14;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(dock + 0xA8);
                x22 = MEM64(this.factionAI + 0xA8);
                goto L_2101ED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(dock + 0xA8);
            x22 = MEM64(this.factionAI + 0xA8);
            L_2101ED0:
            t1 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t1 & 1) != 0) goto L_2101EFC;
            return 0;
            L_2101EF8:
            if (dock == 0) goto L_2101F14;
            L_2101EFC:
            return Pixelfactor.IP.Engine.Factions.FactionShipBuilder.CanBuildAtDockOwnedBy(this, MEM64(dock + 0xA8)); // tail call
            L_2101F14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21008DC Offset: 0x21008DC
        public Faction get_Faction()
        {
            if (this.factionAI == 0) {
                x0 = this;
                goto L_21008F4;
            }
            return MEM64(this.factionAI + 0xA8);
            L_21008F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2102160 Offset: 0x2102160
        private void ApplyBuildOrderTransaction(FactionAIBuildOrder buildOrder)
        {
            if ((*(0x3B0BC72) & 1) != 0) {
                x0 = this;
                x1 = buildOrder;
                x19 = buildOrder;
                x20 = this;
                goto L_2102198;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC72) = 1;
            L_2102198:
            if (this.factionAI == 0) goto L_2102278;
            if (buildOrder == 0) goto L_2102278;
            if (MEM64(buildOrder + 0x28) == 0) goto L_2102278;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(this.factionAI + 0xA8);
                x22 = MEM64(MEM64(buildOrder + 0x28) + 0xA8);
                goto L_21021CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(this.factionAI + 0xA8);
            x22 = MEM64(MEM64(buildOrder + 0x28) + 0xA8);
            L_21021CC:
            t1 = UnityEngine.Object.op_Inequality(x21, x22);
            if (this.factionAI == 0) {
                x0 = t1;
                goto L_2102278;
            }
            if ((t1 & 1) == 0) {
                x0 = MEM64(this.factionAI + 0xA8);
                goto L_2102234;
            }
            if (MEM64(buildOrder + 0x28) == 0) {
                x0 = MEM64(this.factionAI + 0xA8);
                x1 = MEM64(buildOrder + 0x28);
                goto L_2102278;
            }
            if (MEM64(this.factionAI + 0xA8) == 0) {
                x0 = MEM64(this.factionAI + 0xA8);
                x1 = MEM64(buildOrder + 0x28);
                goto L_2102278;
            }
            Pixelfactor.IP.Engine.Factions.Faction.RegisterTaxedTradeWithFaction(MEM64(this.factionAI + 0xA8), MEM64(buildOrder + 0x28), MEM64(MEM64(buildOrder + 0x28) + 0xA8), 2, 0, MEM64(buildOrder + 0x38), 0, 0); // tail call
            return;
            L_2102234:
            if (x0 == 0) goto L_2102278;
            local_0 = 0;
            local_8 = 0;
            local_10 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(x0, (-MEM32(buildOrder + 0x30)), 2, 0, MEM64(buildOrder + 0x28), 0, 0, 0);
            return;
            L_2102278:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210227C Offset: 0x210227C
        public void CreateUnitFromBuildOrder(FactionAIBuildOrder buildOrder)
        {
            if (buildOrder == 0) {
                x0 = this;
                x1 = buildOrder;
                goto L_2102294;
            }
            Pixelfactor.IP.Engine.Factions.FactionShipBuilder.CreateUnit(this, MEM64(buildOrder + 0x38), MEM64(buildOrder + 0x28)); // tail call
            return;
            L_2102294:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x2100018 Offset: 0x2100018
        public void ExecuteBuildOrder(FactionAIBuildOrder buildOrder)
        {
            if ((*(0x3B0BC73) & 1) != 0) {
                x1 = buildOrder;
                x19 = buildOrder;
                x20 = this;
                goto L_2100088;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Can't create group. Faction does not have build info" /* string literal */);
            *(0x3B0BC73) = 1;
            L_2100088:
            t1 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_IsBuilding(this);
            if ((t1 & 1) == 0) goto L_2100234;
            Pixelfactor.IP.Engine.Factions.FactionShipBuilder.CreateUnitFromBuildOrder(this, buildOrder);
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                goto L_2100280;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.SetLastBuiltUnitTimeToCurrent(this.factionAI);
            Pixelfactor.IP.Engine.Factions.FactionShipBuilder.ApplyBuildOrderTransaction(this, buildOrder);
            if (this.factionAI == 0) goto L_2100280;
            if (MEM64(this.factionAI + 0xA8) == 0) {
                x0 = MEM64(this.factionAI + 0xA8);
                goto L_2100280;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(MEM64(this.factionAI + 0xA8));
            if ((t2 & 1) == 0) goto L_21000F4;
            if (this.factionAI == 0) {
                x0 = t2;
                goto L_2100280;
            }
            if (buildOrder == 0) {
                x0 = t2;
                goto L_2100280;
            }
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.CreateShipsSeeder.ImproveFixedShipFactionRelationsWithDockFaction(MEM64(this.factionAI + 0xA8), MEM64(buildOrder + 0x28));
            L_21000F4:
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                goto L_2100280;
            }
            if (MEM64(this.factionAI + 0xA8) == 0) {
                x0 = this.factionAI;
                goto L_2100280;
            }
            if (MEM8(MEM64(this.factionAI + 0xA8) + 0x78) != 0) goto L_2100218;
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_HomeSector(this.factionAI);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t3;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2100134;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t3;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2100134:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_2100218;
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                goto L_2100280;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_HomeSector(this.factionAI);
            if (buildOrder == 0) {
                x0 = t5;
                goto L_2100280;
            }
            if (MEM64(buildOrder + 0x28) == 0) {
                x0 = t5;
                goto L_2100280;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t5;
                x22 = MEM64(MEM64(buildOrder + 0x28) + 0x20);
                goto L_210017C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t5;
            x22 = MEM64(MEM64(buildOrder + 0x28) + 0x20);
            L_210017C:
            t6 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t6 & 1) == 0) goto L_2100218;
            if (this.factionAI == 0) {
                x0 = t6;
                goto L_2100280;
            }
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            t7 = UnityEngine.Random.Range(0, x1);
            if (MEM64(buildOrder + 0x28) == 0) {
                x0 = MEM64(buildOrder + 0x28);
                goto L_2100280;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(MEM64(buildOrder + 0x28)) + 0x1B8))(MEM64(buildOrder + 0x28), MEM64(MEM64(MEM64(buildOrder + 0x28)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector3>.ctor(sp, methodof(System.Nullable<Vector3>..ctor()));
            if (MEM64(this.factionAI + 0xA8) == 0) goto L_2100280;
            MEM64(MEM64(this.factionAI + 0xA8) + 0x78) = 0;
            L_2100218:
            return;
            L_2100234:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = MEM64(x20 + 0x10);
                x20 = &slot("Can't create group. Faction does not have build info" /* string literal */);
                goto L_2100258;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = MEM64(x20 + 0x10);
            x20 = &slot("Can't create group. Faction does not have build info" /* string literal */);
            L_2100258:
            UnityEngine.Debug.LogError(MEM64(x20), x19); // tail call
            return;
            L_2100280:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2102298 Offset: 0x2102298
        public void CreateUnit(UnitClass unitClass, Unit spawnDock)
        {
            if ((*(0x3B0BC74) & 1) != 0) {
                x0 = this;
                x1 = unitClass;
                x19 = spawnDock;
                x2 = spawnDock;
                x20 = this;
                x22 = unitClass;
                goto L_21022F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0BC74) = 1;
            L_21022F8:
            if (spawnDock == 0) goto L_21024AC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x21 = MEM64(spawnDock + 0x20);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2102318;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x21 = MEM64(spawnDock + 0x20);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2102318:
            if (*(0x3B07B16) != 0) goto L_2102338;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2102338:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_210234C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_210234C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21024AC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21024AC;
            if (unitClass == 0) goto L_21024AC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x22 = MEM64(spawnDock + 0x20);
                x23 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x180);
                x24 = MEM64(unitClass + 0xC8);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
                goto L_2102390;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x22 = MEM64(spawnDock + 0x20);
            x23 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x180);
            x24 = MEM64(unitClass + 0xC8);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            L_2102390:
            t1 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnitAndInstallComponents(x24, x22, 0, 0);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t1;
                goto L_21023C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t1;
            L_21023C0:
            t2 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.ShouldModUnitRandomly(x22, x23);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2102410;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_21023E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_21023E4:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.ModUnit(x22, x23);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.AddUnitEquipment(x22, x23, 0);
            if (x22 != 0) goto L_2102424;
            goto L_21024AC;
            L_2102410:
            if (x22 == 0) goto L_21024AC;
            if (MEM64(x22 + 0x88) == 0) {
                x0 = MEM64(x22 + 0x88);
                goto L_21024AC;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.AddDefaultCargoLoadout(MEM64(x22 + 0x88));
            L_2102424:
            Pixelfactor.IP.Engine.SectorObject.set_Sector(x22, x21);
            if (this.factionAI == 0) goto L_21024AC;
            Pixelfactor.IP.Engine.Unit.set_Faction(x22, MEM64(this.factionAI + 0xA8));
            if (MEM64(spawnDock + 0x88) == 0) goto L_21024AC;
            if (MEM64(x22 + 0x88) == 0) {
                x0 = MEM64(x22 + 0x88);
                goto L_21024AC;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.TryDockInHangar(MEM64(x22 + 0x88), MEM64(MEM64(spawnDock + 0x88) + 0x110));
            if ((t3 & 1) != 0) goto L_2102490;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder) + 0xE0) != 0) goto L_2102484;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder));
            L_2102484:
            Pixelfactor.IP.Engine.Factions.FactionShipBuilder.OnFailedToSpawnAtHangar(spawnDock, x22);
            L_2102490:
            Pixelfactor.IP.Engine.Unit.UpdateGasCloud(x22); // tail call
            return;
            L_21024AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2102528 Offset: 0x2102528
        private static void OnFailedToSpawnAtHangar(Unit spawnDock, Unit unit)
        {
            if ((*(0x3B0BC75) & 1) != 0) {
                x0 = spawnDock;
                x1 = unit;
                x19 = unit;
                x20 = spawnDock;
                goto L_2102558;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BC75) = 1;
            L_2102558:
            if (unit == 0) goto L_21025E4;
            t1 = UnityEngine.Component.get_transform(unit);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = t1;
                goto L_2102588;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = t1;
            L_2102588:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetSafeUndockSectorPosition(spawnDock, unit, 0);
            if (x21 == 0) {
                x0 = t2;
                goto L_21025E4;
            }
            UnityEngine.Transform.set_localPosition(x21, 0);
            t3 = UnityEngine.Component.get_transform(unit);
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetUndockRotation(spawnDock, unit);
            if (t3 == 0) {
                x0 = t4;
                goto L_21025E4;
            }
            UnityEngine.Transform.set_localRotation(t3, 0); // tail call
            return;
            L_21025E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21024B0 Offset: 0x21024B0
        public bool get_IsBuilding()
        {
            if ((*(0x3B0BC76) & 1) != 0) {
                x19 = this;
                goto L_21024DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC76) = 1;
            L_21024DC:
            if (this.nextBuildOrder == 0) goto L_2102518;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(this.nextBuildOrder + 0x38);
                goto L_2102500;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(this.nextBuildOrder + 0x38);
            L_2102500:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_2102518:
            return 0;
        }

        // RVA: 0x21025E8 Offset: 0x21025E8
        public FactionAIBuildOrder get_NextBuildOrder()
        {
            return this.nextBuildOrder;
        }

        // RVA: 0x2100284 Offset: 0x2100284
        public void set_NextBuildOrder(FactionAIBuildOrder value)
        {
            if (this.nextBuildOrder == value) goto L_2100298;
            MEM64((this + 0x40)) = value;
            IL2CPP_WRITE_BARRIER((this + 0x40), value); // tail call
            return;
            L_2100298:
            return;
        }

        // RVA: 0x20FFF8C Offset: 0x20FFF8C
        public void UpdateNextBuildOrder()
        {
            t1 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.get_IsBuilding(this);
            if ((t1 & 1) != 0) goto L_210000C;
            if (this.factionAI == 0) {
                x0 = t1;
                goto L_2100014;
            }
            if (MEM64(this.factionAI + 0xA8) == 0) {
                x0 = t1;
                goto L_2100014;
            }
            if (MEM64(MEM64(this.factionAI + 0xA8) + 0x110) == 0) {
                x0 = MEM64(MEM64(this.factionAI + 0xA8) + 0x110);
                goto L_2100014;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionAISettings.get_PreferSingleShip(MEM64(MEM64(this.factionAI + 0xA8) + 0x110));
            if ((t2 & 1) == 0) {
                x19 = this;
                goto L_20FFFE4;
            }
            if (this.factionAI == 0) {
                x0 = t2;
                goto L_2100014;
            }
            if (MEM64(this.factionAI + 0xA8) == 0) {
                x0 = MEM64(this.factionAI + 0xA8);
                goto L_2100014;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetCountOfUnitType(MEM64(this.factionAI + 0xA8), 1);
            if (t3 > 0) goto L_210000C;
            L_20FFFE4:
            t4 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.GetNextBuildOrder(this);
            if (this.nextBuildOrder == t4) goto L_210000C;
            MEM64((this + 0x40)) = t4;
            IL2CPP_WRITE_BARRIER((this + 0x40), t4); // tail call
            return;
            L_210000C:
            return;
            L_2100014:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21025F0 Offset: 0x21025F0
        public FactionAIBuildOrder GetNextBuildOrder()
        {
            if ((*(0x3B0BC77) & 1) != 0) {
                x19 = this;
                goto L_2102650;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionAIShipBuildItem>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionAIShipBuildItem>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC77) = 1;
            L_2102650:
            if (this.bestBuildItem == 0) goto L_21027B8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = (this + 0x18);
                goto L_2102674;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = (this + 0x18);
            L_2102674:
            if (*(0x3B067FB) != 0) goto L_2102694;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2102694:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x22 = &slot(methodof(System.Nullable<FactionAIShipBuildItem>.get_Value()));
                goto L_21026B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x22 = &slot(methodof(System.Nullable<FactionAIShipBuildItem>.get_Value()));
            L_21026B0:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBuildOrder.Create(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t2 = System.Nullable<FactionAIShipBuildItem>.get_Value(x21);
            if (t1 == 0) {
                x0 = t2;
                goto L_21027DC;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x24 = (t1 + 0x28);
                x25 = MEM64(t1 + 0x28);
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_2102700;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x24 = (t1 + 0x28);
            x25 = MEM64(t1 + 0x28);
            x26 = &slot(typeof(UnityEngine.Object));
            L_2102700:
            t3 = UnityEngine.Object.op_Equality(x25, 0);
            if ((t3 & 1) == 0) goto L_2102734;
            MEM64(x20 + 0x28) = x22;
            IL2CPP_WRITE_BARRIER(x24, x22);
            MEM64(x20 + 0x20) = x23;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x23);
            L_2102734:
            MEM64(x20 + 0x38) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x38), x21);
            if (x21 == 0) goto L_21027DC;
            MEM32(x20 + 0x18) = (MEM32(x21 + 0xBC) + MEM32(x20 + 0x18));
            if (x22 == 0) goto L_21027DC;
            if (this.factionAI == 0) goto L_21027DC;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x23 = MEM32(x21 + 0xC0);
                x24 = MEM64(x22 + 0xA8);
                x25 = MEM64(this.factionAI + 0xA8);
                goto L_2102780;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x23 = MEM32(x21 + 0xC0);
            x24 = MEM64(x22 + 0xA8);
            x25 = MEM64(this.factionAI + 0xA8);
            L_2102780:
            t4 = UnityEngine.Object.op_Inequality(x24, x25);
            if ((t4 & 1) == 0) goto L_21027A8;
            t5 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.GetCreditsCostOfUnit(this, MEM64(x22 + 0xA8), x21);
            x23 = t5;
            L_21027A8:
            MEM32(x20 + 0x30) = (MEM32(x20 + 0x30) + x23);
            goto L_21027BC;
            L_21027B8:
            x20 = 0;
            L_21027BC:
            return x20;
            L_21027DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2101CEC Offset: 0x2101CEC
        private int GetCreditsCostOfUnit(Faction sellingFaction, UnitClass unitClass)
        {
            if ((*(0x3B0BC78) & 1) != 0) {
                x1 = sellingFaction;
                x19 = sellingFaction;
                x2 = unitClass;
                x20 = this;
                x21 = unitClass;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2101D30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC78) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2101D30:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2101D40;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2101D40:
            t1 = UnityEngine.Object.op_Equality(sellingFaction, 0);
            if (unitClass == 0) {
                x0 = t1;
                goto L_2101E64;
            }
            if ((t1 & 1) == 0) {
                x0 = t1;
                x21 = MEM32(unitClass + 0xC0);
                goto L_2101DC4;
            }
            if (*(0x3B06C10) != 0) {
                x21 = MEM32(unitClass + 0xC0);
                goto L_2101D7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            x21 = MEM32(unitClass + 0xC0);
            L_2101D7C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (float)(x21);
                x0 = typeof(System.Math);
                goto L_2101D98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (float)(x21);
            L_2101D98:
            modf((sp + 8));
            if (((x21 >> 31) & 1) != 0) {
                f8 = ((int)(f8));
                goto L_2101DFC;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f8));
                goto L_2101E24;
            }
            f0 = local_8;
            f1 = ?;
            goto L_2101E10;
            L_2101DC4:
            if (this.factionAI == 0) goto L_2101E64;
            if (x19 == 0) goto L_2101E64;
            return Pixelfactor.IP.Engine.Factions.Faction.GetMarkedUpPriceAfterOpinionChange(x19, -1, MEM64(this.factionAI + 0xA8), 0, x4); // tail call
            L_2101DFC:
            if (f0 != ?) {
                f1 = ?;
                goto L_2101E30;
            }
            f0 = local_8;
            f1 = ?;
            L_2101E10:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_2101E38;
            L_2101E24:
            f0 = ((int)((f8 + f1)));
            goto L_2101E38;
            L_2101E30:
            f0 = ((int)((f8 + f1)));
            L_2101E38:
            return (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            L_2101E64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2101F18 Offset: 0x2101F18
        public float GetShipPreference(UnitClass unitClass, FactionStrategy desiredStrategy, FactionShipBuildSettings shipBuildSettings, float purposeScoreMultiplier = 1, float sizeScoreMultiplier = 1)
        {
            if ((*(0x3B0BC79) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x0 = this;
                x1 = unitClass;
                x19 = shipBuildSettings;
                x2 = desiredStrategy;
                x20 = unitClass;
                x21 = this;
                x22 = desiredStrategy;
                x3 = shipBuildSettings;
                x4 = purposeScoreMultiplier;
                x5 = sizeScoreMultiplier;
                goto L_2101F6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BC79) = 1;
            f8 = f1;
            f9 = f0;
            L_2101F6C:
            if (unitClass == 0) goto L_210215C;
            t1 = Pixelfactor.IP.Engine.UnitClass.GetEffectivenessAtStrategy(unitClass, desiredStrategy);
            if (shipBuildSettings == 0) goto L_210215C;
            t2 = UnityEngine.Random.Range(0, x1);
            if (this.factionAI == 0) goto L_210215C;
            if (MEM64(this.factionAI + 0xA8) == 0) {
                x0 = MEM64(this.factionAI + 0xA8);
                goto L_210215C;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(MEM64(this.factionAI + 0xA8));
            if ((t3 & 1) == 0) {
                f10 = (MEM32(unitClass + 0x18) * t2);
                f9 = ((t1 * MEM32(shipBuildSettings + 0x2C)) * f9);
                x0 = t3;
                x8 = this.factionAI;
                goto L_2101FFC;
            }
            if (this.factionAI == 0) {
                x0 = t3;
                goto L_210215C;
            }
            if (MEM64(this.factionAI + 0xE0) == 0) {
                x0 = t3;
                goto L_210215C;
            }
            f8 = (((t1 * MEM32(shipBuildSettings + 0x2C)) * f9) + ((((MEM32(unitClass + 0x18) * t2) * MEM32(MEM64(this.factionAI + 0xE0) + 0x40)) * MEM32(shipBuildSettings + 0x28)) * f8));
            x0 = t3;
            x8 = this.factionAI;
            goto L_2102110;
            L_2101FFC:
            if (x8 == 0) goto L_210215C;
            if (MEM64(x8 + 0xA8) == 0) goto L_210215C;
            if (MEM64(MEM64(x8 + 0xA8) + 0x48) == 0) goto L_210215C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f11 = MEM32(MEM64(MEM64(x8 + 0xA8) + 0x48) + 0x24);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x23 = MEM32(MEM64(MEM64(x8 + 0xA8) + 0x48) + 0x28);
                goto L_2102030;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f11 = MEM32(MEM64(MEM64(x8 + 0xA8) + 0x48) + 0x24);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x23 = MEM32(MEM64(MEM64(x8 + 0xA8) + 0x48) + 0x28);
            L_2102030:
            if (*(0x3B07B16) != 0) {
                x24 = 0x3b07000;
                goto L_2102050;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x24 = 0x3b07000;
            L_2102050:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2102064;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2102064:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_210215C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_210215C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_210215C;
            if (MEM8(x24 + 0xB16) != 0) {
                f12 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x94);
                goto L_21020A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x24 + 0xB16) = 1;
            f12 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x94);
            x0 = MEM64(x22);
            L_21020A0:
            if (MEM32(x0 + 0xE0) != 0) goto L_21020B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            L_21020B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_210215C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_210215C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_210215C;
            if (this.factionAI == 0) goto L_210215C;
            if (MEM64(this.factionAI + 0xE0) == 0) goto L_210215C;
            f8 = (f9 - ((MEM32(shipBuildSettings + 0x28) * (((f11 * f12) + (f10 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x94))) / (float)((x23 + 1)))) * f8));
            x8 = this.factionAI;
            L_2102110:
            if (MEM8(unitClass + 0x4C) == 0) goto L_2102138;
            t4 = INDIRECT_CALL(MEM64(MEM64(x8) + 0x4A8))(x8, MEM64(MEM64(x8) + 0x4B0), x2, x3, x4, x5, x6, x7);
            f8 = (f8 + (f0 * MEM32(shipBuildSettings + 0x24)));
            x0 = t4;
            L_2102138:
            return x0;
            L_210215C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2101278 Offset: 0x2101278
        public bool CanBuildAtDockOwnedBy(Faction dockFaction)
        {
            if ((*(0x3B0BC7A) & 1) != 0) {
                x1 = dockFaction;
                x19 = dockFaction;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21012B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC7A) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21012B4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21012C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21012C4:
            t1 = UnityEngine.Object.op_Inequality(dockFaction, 0);
            if ((t1 & 1) == 0) goto L_2101310;
            if (this.factionAI == 0) {
                x0 = t1;
                goto L_210133C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(this.factionAI + 0xA8);
                goto L_21012F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(this.factionAI + 0xA8);
            L_21012F4:
            t2 = UnityEngine.Object.op_Equality(dockFaction, x21);
            if ((t2 & 1) == 0) goto L_2101324;
            x0 = 1;
            goto L_2101314;
            L_2101310:
            x0 = 0;
            L_2101314:
            return x0;
            L_2101324:
            return Pixelfactor.IP.Engine.Factions.FactionShipBuilder.CanBuildAtForeignDock(this, dockFaction); // tail call
            L_210133C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21027E0 Offset: 0x21027E0
        public bool CanBuildAtForeignDock(Faction dockFaction)
        {
            if ((*(0x3B0BC7B) & 1) != 0) {
                x0 = this;
                x1 = dockFaction;
                x19 = dockFaction;
                x20 = this;
                goto L_2102810;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC7B) = 1;
            L_2102810:
            if (this.factionAI == 0) goto L_2102890;
            if (dockFaction == 0) goto L_2102890;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileToOrAlwaysHostileTo(dockFaction, MEM64(this.factionAI + 0xA8));
            if ((t1 & 1) == 0) goto L_2102838;
            x0 = 0;
            goto L_2102884;
            L_2102838:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(dockFaction + 0x110);
                goto L_2102854;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(dockFaction + 0x110);
            L_2102854:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2102870;
            }
            x0 = 1;
            goto L_2102884;
            L_2102870:
            if (MEM64(dockFaction + 0x110) == 0) goto L_2102890;
            x0 = (MEM8(MEM64(dockFaction + 0x110) + 0x31) != 0 ? 1 : 0);
            L_2102884:
            return x0;
            L_2102890:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2102894 Offset: 0x2102894
        private bool ShipTraderSellsValidShip(UnitShipTrader shipTrader)
        {
            if ((*(0x3B0BC7C) & 1) != 0) {
                x0 = this;
                x1 = shipTrader;
                x19 = this;
                x20 = shipTrader;
                goto L_21028EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitShipTraderItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitShipTraderItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitShipTraderItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitShipTraderItem>.GetEnumerator()));
            *(0x3B0BC7C) = 1;
            L_21028EC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (shipTrader == 0) goto L_21029A0;
            t1 = Pixelfactor.IP.Engine.UnitShipTrader.GetShipItems(shipTrader);
            if (t1 == 0) {
                x0 = t1;
                goto L_21029A0;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            x0 = t2;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitShipTraderItem>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitShipTraderItem>.MoveNext()));
            L_210292C:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2102968;
            }
            if (0 == 0) {
                x0 = t3;
                goto L_2102998;
            }
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                goto L_210299C;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIBase.IsShipUnitClassValidForBuilding(this.factionAI, *(0x18));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_210292C;
            }
            x0 = t4;
            x19 = 1;
            x21 = 4;
            goto L_2102970;
            L_2102968:
            x19 = 0;
            x21 = 5;
            L_2102970:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_210297C:
            return ((x21 == 4 ? 1 : 0) & x19);
            L_2102998:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210299C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21029A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21029B0;
            L_21029B0:
            if (x1 != 1) {
                x19 = x0;
                goto L_21029F0;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_21029F8;
            }
            x19 = 0;
            x21 = 0;
            goto L_210297C;
            L_21029F0:
            x20 = 0;
            goto L_2102A04;
            L_21029F8:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_2102A04:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_2102A24;
            _Unwind_Resume(x19);
            L_2102A24:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2102A30 Offset: 0x2102A30
        public void .ctor()
        {
            if ((*(0x3B0BC7D) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<FactionShipBuilder.ShipBuildLocationItem>));
                goto L_2102A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionShipBuilder.ShipBuildLocationItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionShipBuilder.ShipBuildLocationItem>));
            *(0x3B0BC7D) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<FactionShipBuilder.ShipBuildLocationItem>));
            L_2102A70:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2102AB8;
            System.Collections.Generic.List<FactionShipBuilder.ShipBuildLocationItem>.ctor(x0, 0x1e);
            this.ShipBuildLocationCache = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            System.Object.ctor(this); // tail call
            return;
            L_2102AB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2102ABC Offset: 0x2102ABC
        private static void .cctor()
        {
            if ((*(0x3B0BC7E) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<Sector>));
                goto L_2102B04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Sector>));
            *(0x3B0BC7E) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Sector>));
            L_2102B04:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2102B54;
            System.Collections.Generic.List<object>.ctor(x0, 0x14);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder) + 0xB8), x0); // tail call
            return;
            L_2102B54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2102B58 Offset: 0x2102B58
        private bool <GetShipBuildSectorsNonAlloc>b__17_1(Sector e)
        {
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                x1 = e;
                goto L_2102B78;
            }
            goto MEM64(MEM64(this.factionAI) + 0x218); // indirect jump / switch
            L_2102B78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
