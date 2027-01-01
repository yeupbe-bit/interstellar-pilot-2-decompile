// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions.StationBuilding
// TypeDefIndex: 2026
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions.StationBuilding
{
    public class FactionStationBuilder
    {
        // ---- Fields ----
        private FactionAIBase factionAI; // 0x10

        // ---- Methods ----

        // RVA: 0x2109758 Offset: 0x2109758
        public FactionAIBase get_FactionAI()
        {
            return this.factionAI;
        }

        // RVA: 0x2109760 Offset: 0x2109760
        public void set_FactionAI(FactionAIBase value)
        {
            this.factionAI = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x2109768 Offset: 0x2109768
        public void BuildStations()
        {
            if ((*(0x3B0BCB2) & 1) != 0) {
                x19 = this;
                goto L_21097B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            *(0x3B0BCB2) = 1;
            L_21097B0:
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                goto L_21098C4;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanRequestToBuildNewStations(this.factionAI);
            if ((t1 & 1) == 0) goto L_21098B4;
            if (this.factionAI == 0) {
                x0 = t1;
                goto L_21098C4;
            }
            if (MEM64(this.factionAI + 0xA8) == 0) {
                x0 = MEM64(this.factionAI + 0xA8);
                goto L_21098C4;
            }
            if (MEM64(MEM64(this.factionAI + 0xA8) + 0x1A8) == 0) {
                x0 = MEM64(this.factionAI + 0xA8);
                goto L_21098C4;
            }
            if (MEM32(MEM64(MEM64(this.factionAI + 0xA8) + 0x1A8) + 0x18) == 0) goto L_21098B4;
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_CreditsReserve(MEM64(this.factionAI + 0xA8));
            local_8 = 0;
            System.Nullable<int>.ctor((sp + 8), (MEM32(MEM64(this.factionAI + 0xA8) + 0x160) - t2));
            t3 = Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuilder.GetNextStationBuild(this, 0, 1);
            if (t3 == 0) goto L_21098B4;
            if (this.factionAI == 0) {
                x0 = t3;
                goto L_21098C4;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIBase.RequestToBuildNewStation(this.factionAI, MEM64(t3 + 0x28), MEM64(t3 + 0x10), 0);
            if ((t4 & 1) != 0) goto L_21098B4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2109860;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2109860:
            if (*(0x3B067FB) != 0) goto L_2109880;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2109880:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2109894;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2109894:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21098C4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_21098C4;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x160) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x160) + 1);
            L_21098B4:
            return;
            L_21098C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21098C8 Offset: 0x21098C8
        public WorldStationSeeder.StationBuild GetNextStationBuild(Nullable<int> availableCredits, bool considerShipRatio)
        {
            if ((*(0x3B0BCB3) & 1) != 0) {
                x1 = availableCredits;
                x19 = availableCredits;
                x2 = considerShipRatio;
                x20 = considerShipRatio;
                x21 = this;
                goto L_2109950;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<StationPurpose>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Cannot determine station to build. Not faction type defined" /* string literal */);
            *(0x3B0BCB3) = 1;
            L_2109950:
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                goto L_2109B40;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_FactionTypeInfo(this.factionAI);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t1;
                goto L_2109980;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t1;
            L_2109980:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_2109AA4;
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                goto L_2109B40;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.factionAI) + 0x208))(this.factionAI, MEM64(MEM64(this.factionAI) + 0x210), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) goto L_2109B24;
            if (this.factionAI == 0) {
                x0 = t3;
                goto L_2109B40;
            }
            if (MEM64(this.factionAI + 0xE0) == 0) {
                x0 = t3;
                goto L_2109B40;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = (MEM32(MEM64(this.factionAI + 0xE0) + 0x70) < MEM32(MEM64(this.factionAI + 0xE0) + 0x64) ? MEM32(MEM64(this.factionAI + 0xE0) + 0x70) : MEM32(MEM64(this.factionAI + 0xE0) + 0x64));
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21099EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = (MEM32(MEM64(this.factionAI + 0xE0) + 0x70) < MEM32(MEM64(this.factionAI + 0xE0) + 0x64) ? MEM32(MEM64(this.factionAI + 0xE0) + 0x70) : MEM32(MEM64(this.factionAI + 0xE0) + 0x64));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21099EC:
            if (*(0x3B067FB) != 0) goto L_2109A0C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2109A0C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2109A20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2109A20:
            if (this.factionAI == 0) goto L_2109B40;
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIBase.get_FactionTypeInfo(this.factionAI);
            if (t4 == 0) {
                x0 = t4;
                goto L_2109B40;
            }
            t5 = Pixelfactor.IP.Scenarios.FactionTypeInfo.get_AllowableStationPurposesFlags(t4);
            local_8 = 0;
            System.Nullable<Int32Enum>.ctor((sp + 8), t5);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x23 = MEM64(this.factionAI + 0xA8);
                goto L_2109A80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder));
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            x23 = MEM64(this.factionAI + 0xA8);
            L_2109A80:
            t6 = Pixelfactor.IP.Engine.WorldPopulation.WorldStationSeeder.GetNewStationBuild(x21, x23, availableCredits, 0, (considerShipRatio & 1), x22);
            x0 = t6;
            goto L_2109B28;
            L_2109AA4:
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (x0 == 0) goto L_2109B40;
            il2cpp_helper_0xB0EA84(x21);
            if (x0 == 0) goto L_2109B44;
            if (MEM32(x0 + 0x18) == 0) goto L_2109B50;
            MEM64(x0 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), x21);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = MEM64(x21 + 0x10);
                x20 = x0;
                x22 = &slot("{0}: Cannot determine station to build. Not faction type defined" /* string literal */);
                goto L_2109B10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = MEM64(x21 + 0x10);
            x20 = x0;
            x22 = &slot("{0}: Cannot determine station to build. Not faction type defined" /* string literal */);
            L_2109B10:
            UnityEngine.Debug.LogErrorFormat(x19, MEM64(x22), x20);
            L_2109B24:
            x0 = 0;
            L_2109B28:
            return x0;
            L_2109B40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2109B44:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_2109B50:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2109B70 Offset: 0x2109B70
        public static Unit BuildStation(WorldStationSeeder.StationBuild stationToBuild, bool cargoLoadout = True, bool underConstruction = True)
        {
            if (stationToBuild == 0) {
                x0 = stationToBuild;
                x1 = cargoLoadout;
                x2 = underConstruction;
                goto L_2109BA4;
            }
            return Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuilder.BuildStation(MEM64(stationToBuild + 0x28), MEM64(stationToBuild + 0x10), MEM64(stationToBuild + 0x30), (cargoLoadout & 1), (underConstruction & 1), x5); // tail call
            L_2109BA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2109BA8 Offset: 0x2109BA8
        public static Unit BuildStation(UnitClass unitClass, Sector sector, Vector3 sectorPosition, Faction faction, bool cargoLoadout = True, bool underConstruction = True)
        {
            if ((*(0x3B0BCB4) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = unitClass;
                x1 = sector;
                x19 = sectorPosition;
                x2 = sectorPosition;
                x20 = cargoLoadout;
                x21 = faction;
                x22 = sector;
                x23 = unitClass;
                x3 = faction;
                x4 = cargoLoadout;
                x5 = underConstruction;
                goto L_2109C00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0BCB4) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_2109C00:
            if (unitClass == 0) goto L_2109CD4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x23 = MEM64(unitClass + 0xC8);
                goto L_2109C20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x23 = MEM64(unitClass + 0xC8);
            L_2109C20:
            t1 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnitAndInstallComponents(x23, sector, (faction & 1), (cargoLoadout & 1));
            if (t1 == 0) {
                x0 = t1;
                goto L_2109CD4;
            }
            t2 = UnityEngine.Component.get_transform(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2109CD4;
            }
            UnityEngine.Transform.set_localPosition(t2, 0);
            Pixelfactor.IP.Engine.Unit.set_Faction(t1, sectorPosition);
            if (sectorPosition == 0) goto L_2109CD4;
            if (MEM32(sectorPosition + 0x1B4) != 2) {
                x20 = t1;
                goto L_2109CB4;
            }
            if (MEM64(t1 + 0xE0) == 0) goto L_2109CD4;
            if (MEM32(MEM64(t1 + 0xE0) + 0x38) != 0x200) {
                x20 = t1;
                goto L_2109CB4;
            }
            MEM64(t1 + 0xE8) = MEM64(sectorPosition + 0x1C0);
            IL2CPP_WRITE_BARRIER((t1 + 0xE8), MEM64(sectorPosition + 0x1C0));
            MEM64(t1 + 0xF0) = MEM64(sectorPosition + 0x1E8);
            IL2CPP_WRITE_BARRIER((t1 + 0xF0), MEM64(sectorPosition + 0x1E8));
            x20 = t1;
            L_2109CB4:
            return x20;
            L_2109CD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2109CD8 Offset: 0x2109CD8
        public void ValidateNewStationBuild(UnitClass unitClass, Sector sector, Vector3 sectorPosition)
        {
            if ((*(0x3B0BCB5) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = this;
                x1 = unitClass;
                x19 = this;
                x2 = sector;
                x20 = sector;
                x21 = unitClass;
                x3 = sectorPosition;
                goto L_2109D7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuilder.<ValidateNewStationBuild>b__8_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT("Faction {0} is building a station that it cannot get to from the home sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Faction {0} is building turret where no station to defend" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("New station build \"{0}\" in {1} for faction {2} out of sector bounds" /* string literal */);
            *(0x3B0BCB5) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_2109D7C:
            if (sector == 0) goto L_210A010;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, 2);
            if (unitClass == 0) {
                x0 = t1;
                goto L_210A010;
            }
            if (t1 == 0) {
                x0 = t1;
                x24 = &slot(typeof(UnityEngine.Debug));
                goto L_2109E48;
            }
            if (MEM32(unitClass + 0x38) != 0x40) {
                x0 = t1;
                x24 = &slot(typeof(UnityEngine.Debug));
                goto L_2109E48;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_210A010;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Factions.StationBuilding.FactionStationBuilder.<ValidateNewStationBuild>b__8_0()));
            t2 = System.Linq.Enumerable.Count<object>(t1, x0);
            if (t2 != 0) {
                x0 = t2;
                x24 = &slot(typeof(UnityEngine.Debug));
                goto L_2109E48;
            }
            if (this.factionAI == 0) {
                x0 = t2;
                goto L_210A010;
            }
            t3 = System.String.Format("Faction {0} is building turret where no station to defend" /* string literal */, MEM64(this.factionAI + 0xA8));
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x22 = this.factionAI;
                x23 = t3;
                x24 = &slot(typeof(UnityEngine.Debug));
                goto L_2109E38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x22 = this.factionAI;
            x23 = t3;
            x24 = &slot(typeof(UnityEngine.Debug));
            L_2109E38:
            UnityEngine.Debug.LogError(x23, x22);
            L_2109E48:
            if (this.factionAI == 0) goto L_210A010;
            if (MEM64(this.factionAI + 0xA8) == 0) goto L_210A010;
            if (MEM64(MEM64(this.factionAI + 0xA8) + 0xA0) == 0) {
                x0 = MEM64(MEM64(this.factionAI + 0xA8) + 0xA0);
                goto L_210A010;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetUniversePath(MEM64(MEM64(this.factionAI + 0xA8) + 0xA0), MEM64(MEM64(this.factionAI + 0xA8) + 0x70), sector);
            if (t4 != 0) goto L_2109EC0;
            if (this.factionAI == 0) {
                x0 = t4;
                goto L_210A010;
            }
            t5 = System.String.Format("Faction {0} is building a station that it cannot get to from the home sector" /* string literal */, MEM64(this.factionAI + 0xA8));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = this.factionAI;
                x23 = t5;
                goto L_2109EB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = this.factionAI;
            x23 = t5;
            L_2109EB0:
            UnityEngine.Debug.LogError(x23, x22);
            L_2109EC0:
            t6 = Pixelfactor.IP.Engine.UnitOutOfBoundsValidator.IsLocalPositionWithinBounds(0);
            if ((t6 & 1) == 0) goto L_2109EF4;
            return;
            L_2109EF4:
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            t7 = UnityEngine.Object.get_name(unitClass);
            if (x0 == 0) {
                x0 = t7;
                goto L_210A010;
            }
            if (t7 == 0) {
                x0 = t7;
                x21 = t7;
                x22 = this.factionAI;
                x23 = x0;
                goto L_2109F3C;
            }
            il2cpp_helper_0xB0EA84(t7);
            if (x0 == 0) goto L_210A018;
            x21 = t7;
            x22 = this.factionAI;
            x23 = x0;
            L_2109F3C:
            if (MEM32(x23 + 0x18) == 0) goto L_210A014;
            MEM64(x23 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x23 + 0x20), x21);
            if (MEM64(sector + 0xB0) == 0) {
                x20 = MEM64(sector + 0xB0);
                goto L_2109F70;
            }
            il2cpp_helper_0xB0EA84(MEM64(sector + 0xB0));
            if (x0 == 0) goto L_210A018;
            x20 = MEM64(sector + 0xB0);
            L_2109F70:
            if (MEM32(x23 + 0x18) <= 1) goto L_210A014;
            MEM64(x23 + 0x28) = x20;
            IL2CPP_WRITE_BARRIER((x23 + 0x28), x20);
            if (this.factionAI == 0) goto L_210A010;
            if (MEM64(this.factionAI + 0xA8) == 0) {
                x19 = MEM64(this.factionAI + 0xA8);
                goto L_2109FB0;
            }
            il2cpp_helper_0xB0EA84(MEM64(this.factionAI + 0xA8));
            if (x0 == 0) goto L_210A018;
            x19 = MEM64(this.factionAI + 0xA8);
            L_2109FB0:
            if (MEM32(x23 + 0x18) <= 2) goto L_210A014;
            MEM64(x23 + 0x30) = x19;
            IL2CPP_WRITE_BARRIER((x23 + 0x30), x19);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = &slot("New station build \"{0}\" in {1} for faction {2} out of sector bounds" /* string literal */);
                goto L_2109FE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = &slot("New station build \"{0}\" in {1} for faction {2} out of sector bounds" /* string literal */);
            L_2109FE4:
            UnityEngine.Debug.LogErrorFormat(x22, MEM64(x20), x23); // tail call
            return;
            L_210A010:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210A014:
            il2cpp_helper_0xB0EBC8(x0);
            L_210A018:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x2109B54 Offset: 0x2109B54
        public Faction get_Faction()
        {
            if (this.factionAI == 0) {
                x0 = this;
                goto L_2109B6C;
            }
            return MEM64(this.factionAI + 0xA8);
            L_2109B6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210A024 Offset: 0x210A024
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }

        // RVA: 0x210A02C Offset: 0x210A02C
        private bool <ValidateNewStationBuild>b__8_0(Unit e)
        {
            if ((*(0x3B0BCB6) & 1) != 0) {
                x0 = this;
                x1 = e;
                x19 = e;
                x20 = this;
                goto L_210A05C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCB6) = 1;
            L_210A05C:
            if (e == 0) goto L_210A0C4;
            if (this.factionAI == 0) goto L_210A0C4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(e + 0xA8);
                x21 = MEM64(this.factionAI + 0xA8);
                goto L_210A088;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(e + 0xA8);
            x21 = MEM64(this.factionAI + 0xA8);
            L_210A088:
            t1 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t1 & 1) == 0) goto L_210A0B4;
            if (MEM64(e + 0xE0) == 0) {
                x0 = t1;
                goto L_210A0C4;
            }
            x0 = (MEM32(MEM64(e + 0xE0) + 0x38) != 0x40 ? 1 : 0);
            goto L_210A0B8;
            L_210A0B4:
            x0 = 0;
            L_210A0B8:
            return x0;
            L_210A0C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
