// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1340
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class PassengerManager : MonoBehaviour
    {
        // ---- Fields ----
        private static List<PassengerManager.PassengerGroupDestination> destinationCache; // 0x0
        private Unit currentCheckUnit; // 0x18
        private int currentCheckSectorIndex; // 0x20
        private int currentCheckUnitIndex; // 0x24
        private Sector currentCheckSector; // 0x28
        private float nextUpdateTime; // 0x30
        private static List<PassengerGroup> destructionCache; // 0x8
        public int MaxJumpDistance; // 0x34
        private PassengerManagerDestinationSearch destinationSearch; // 0x38
        private List<Unit> stationList; // 0x40

        // ---- Methods ----

        // RVA: 0x1FBBD40 Offset: 0x1FBBD40
        public bool get_IsSearchingForDestination()
        {
            return (this.destinationSearch != 0 ? 1 : 0);
        }

        // RVA: 0x1FBBD50 Offset: 0x1FBBD50
        public static Unit GetInstantDestination(Unit currentUnit)
        {
            if ((*(0x3B0B1FC) & 1) != 0) {
                x19 = currentUnit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch));
                goto L_1FBBD90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PassengerManager));
            *(0x3B0B1FC) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch));
            L_1FBBD90:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FBBDE8;
            Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.PassengerManager) + 0xE0) != 0) {
                x20 = x0;
                goto L_1FBBDC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PassengerManager));
            x20 = x0;
            L_1FBBDC0:
            Pixelfactor.IP.Engine.PassengerManager.InitDestinationSearch(currentUnit, x20);
            Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch.ProcessUntilCompletion(x20);
            return MEM64(x20 + 0x30);
            L_1FBBDE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBBDEC Offset: 0x1FBBDEC
        private static void InitDestinationSearch(Unit currentUnit, PassengerManagerDestinationSearch search)
        {
            if ((*(0x3B0B1FD) & 1) != 0) {
                x1 = search;
                x19 = search;
                x20 = currentUnit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FBBE2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B1FD) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FBBE2C:
            t1 = UnityEngine.Random.get_value();
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = t1;
                x0 = MEM64(x21);
                goto L_1FBBE48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = t1;
            L_1FBBE48:
            if (*(0x3B07B16) != 0) {
                x23 = 0x3b07000;
                goto L_1FBBE68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x23 = 0x3b07000;
            L_1FBBE68:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x22 = MEM64(x21);
                goto L_1FBBE80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x22 = MEM64(x21);
            L_1FBBE80:
            if (MEM64(MEM64(x22 + 0xB8) + 0x8) == 0) goto L_1FBBF84;
            if (MEM64(MEM64(MEM64(x22 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FBBF84;
            if (MEM64(MEM64(MEM64(MEM64(x22 + 0xB8) + 0x8) + 0x268) + 0xB8) == 0) goto L_1FBBF84;
            t2 = powf(f8, MEM32(MEM64(MEM64(MEM64(MEM64(x22 + 0xB8) + 0x8) + 0x268) + 0xB8) + 0x1C));
            if (MEM8(x23 + 0xB16) != 0) {
                f8 = t2;
                goto L_1FBBEC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x23 + 0xB16) = 1;
            f8 = t2;
            x22 = MEM64(x21);
            L_1FBBEC8:
            if (MEM32(x22 + 0xE0) != 0) goto L_1FBBEDC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x22);
            x22 = MEM64(x21);
            L_1FBBEDC:
            if (MEM64(MEM64(x22 + 0xB8) + 0x8) == 0) goto L_1FBBF84;
            if (MEM64(MEM64(MEM64(x22 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FBBF84;
            if (MEM64(MEM64(MEM64(MEM64(x22 + 0xB8) + 0x8) + 0x268) + 0xB8) == 0) goto L_1FBBF84;
            if (*(0x3B0729D) != 0) {
                f9 = MEM32(MEM64(MEM64(MEM64(MEM64(x22 + 0xB8) + 0x8) + 0x268) + 0xB8) + 0x18);
                goto L_1FBBF1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f9 = MEM32(MEM64(MEM64(MEM64(MEM64(x22 + 0xB8) + 0x8) + 0x268) + 0xB8) + 0x18);
            L_1FBBF1C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_1FBBF34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1FBBF34:
            if (search == 0) goto L_1FBBF84;
            Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch.Initialise(search, currentUnit);
            MEM32(search + 0x40) = (((int)((f8 * (float)(f9)))) == 0x7f800000 ? -0x80000000 : ((int)(((int)((f8 * (float)(f9)))))));
            return;
            L_1FBBF84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBBF88 Offset: 0x1FBBF88
        public static int CreatePassengerGroup(Unit unit, Unit destination, bool initialSeed)
        {
            if ((*(0x3B0B1FE) & 1) != 0) {
                x1 = destination;
                x2 = initialSeed;
                x20 = initialSeed;
                x21 = destination;
                x22 = unit;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.PassengerGroup));
                goto L_1FBBFE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PassengerGroup));
            *(0x3B0B1FE) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.PassengerGroup));
            L_1FBBFE4:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1FBC16C;
            MEM32(x0 + 0x48) = -1;
            System.Object.ctor(x0);
            Pixelfactor.IP.Engine.PassengerGroup.Init(x0);
            Pixelfactor.IP.Engine.PassengerGroup.SetCurrentUnit(x0, unit);
            MEM64(x0 + 0x40) = MEM64(x0 + 0x18);
            IL2CPP_WRITE_BARRIER((x0 + 0x40), MEM64(x0 + 0x18));
            MEM64(x0 + 0x20) = destination;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), destination);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FBC050;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FBC050:
            if (*(0x3B067FB) != 0) goto L_1FBC070;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FBC070:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FBC084;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FBC084:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FBC16C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FBC0AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FBC0AC:
            if (*(0x3B07B16) != 0) goto L_1FBC0CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FBC0CC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FBC0E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FBC0E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FBC16C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FBC16C;
            if ((initialSeed & 1) == 0) {
                f9 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x494);
                goto L_1FBC108;
            }
            t1 = UnityEngine.Random.get_value();
            f9 = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x494) * t1);
            L_1FBC108:
            MEM64(x19 + 0x30) = (f8 + ((int)(f9)));
            t2 = UnityEngine.Random.Range(0, 2);
            if (t2 == 0) goto L_1FBC130;
            x20 = 1;
            goto L_1FBC144;
            L_1FBC130:
            t3 = UnityEngine.Random.Range(2, 10);
            x20 = t3;
            L_1FBC144:
            MEM32(x19 + 0x3C) = x20;
            t4 = Pixelfactor.IP.Engine.PassengerGroup.CalculateRevenue(x19);
            MEM64(x19 + 0x10) = t4;
            return x20;
            L_1FBC16C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBC170 Offset: 0x1FBC170
        public static bool ShouldCreatePassengersAtUnit(Unit unit)
        {
            if ((*(0x3B0B1FF) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1FBC1A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PassengerManager));
            *(0x3B0B1FF) = 1;
            L_1FBC1A8:
            if (unit == 0) goto L_1FBC2B4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FBC1C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FBC1C8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1FBC2A4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(unit + 0xA8);
                goto L_1FBC1F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(unit + 0xA8);
            L_1FBC1F0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FBC2A4;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = t2;
                goto L_1FBC2B4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0xA8) + 0x68);
                goto L_1FBC220;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(unit + 0xA8) + 0x68);
            L_1FBC220:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FBC2A4;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = t3;
                goto L_1FBC2B4;
            }
            if (MEM64(MEM64(unit + 0xA8) + 0x68) == 0) {
                x0 = t3;
                goto L_1FBC2B4;
            }
            if (MEM8(MEM64(MEM64(unit + 0xA8) + 0x68) + 0x20) == 0) goto L_1FBC2A4;
            t4 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t4 != 2) goto L_1FBC2A4;
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t4;
                goto L_1FBC2B4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.PassengerManager) + 0xE0) != 0) {
                x20 = MEM32(MEM64(unit + 0xE0) + 0x38);
                goto L_1FBC284;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PassengerManager));
            x20 = MEM32(MEM64(unit + 0xE0) + 0x38);
            L_1FBC284:
            t5 = Pixelfactor.IP.Engine.PassengerManager.ShouldCreatePassengersAtStationPurpose(x20);
            if ((t5 & 1) == 0) goto L_1FBC2A4;
            return Pixelfactor.IP.Engine.Unit.get_IsDockable(unit); // tail call
            L_1FBC2A4:
            return 0;
            L_1FBC2B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBC2B8 Offset: 0x1FBC2B8
        public static bool ShouldCreatePassengersAtStationPurpose(StationPurpose stationPurpose)
        {
            if (stationPurpose > 0x10) {
                x8 = stationPurpose;
                goto L_1FBC2EC;
            }
            if (stationPurpose > 4) goto L_1FBC30C;
            if ((stationPurpose - 1) >= 4) goto L_1FBC340;
            return ((11 >> ((stationPurpose - 1) & 15)) & 1);
            L_1FBC2EC:
            if (x8 > 0x200) goto L_1FBC324;
            if (x8 == 0x20) {
                x0 = 1;
                goto L_1FBC344;
            }
            if (x8 == 0x200) {
                x0 = 1;
                goto L_1FBC344;
            }
            goto L_1FBC340;
            L_1FBC30C:
            if (x8 == 8) {
                x0 = 1;
                goto L_1FBC344;
            }
            if (x8 == 0x10) {
                x0 = 1;
                goto L_1FBC344;
            }
            goto L_1FBC340;
            L_1FBC324:
            if (x8 == 0x400) {
                x0 = 1;
                goto L_1FBC344;
            }
            if (x8 == 0x800) {
                x0 = 1;
                goto L_1FBC344;
            }
            if (x8 == 1) {
                x0 = 1;
                goto L_1FBC344;
            }
            L_1FBC340:
            x0 = 0;
            L_1FBC344:
            return x0;
        }

        // RVA: 0x1FBC348 Offset: 0x1FBC348
        public static bool CanUnitBeDestination(Unit currentUnit, Unit destination)
        {
            if ((*(0x3B0B200) & 1) != 0) {
                x1 = destination;
                x19 = destination;
                x20 = currentUnit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FBC384;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B200) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FBC384:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FBC394;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FBC394:
            t1 = UnityEngine.Object.op_Inequality(currentUnit, destination);
            if ((t1 & 1) == 0) goto L_1FBC418;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FBC3B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FBC3B8:
            t2 = UnityEngine.Object.op_Inequality(destination, 0);
            if ((t2 & 1) == 0) goto L_1FBC418;
            if (destination == 0) {
                x0 = t2;
                goto L_1FBC42C;
            }
            if (MEM8(destination + 0x30) == 0) goto L_1FBC418;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(destination + 0x88);
                goto L_1FBC3EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(destination + 0x88);
            L_1FBC3EC:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1FBC418;
            return Pixelfactor.IP.Engine.Unit.get_IsDockable(destination); // tail call
            L_1FBC418:
            return 0;
            L_1FBC42C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBC430 Offset: 0x1FBC430
        public static bool CanUnitBeDestinationForFaction(Faction faction, Unit destinationUnit)
        {
            if ((*(0x3B0B201) & 1) != 0) {
                x0 = faction;
                x1 = destinationUnit;
                x19 = destinationUnit;
                x20 = faction;
                goto L_1FBC464;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B201) = 1;
            L_1FBC464:
            if (destinationUnit == 0) goto L_1FBC568;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(destinationUnit + 0xA8);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1FBC484;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(destinationUnit + 0xA8);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1FBC484:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1FBC538;
            }
            if (MEM64(destinationUnit + 0xA8) == 0) {
                x0 = t1;
                goto L_1FBC568;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(destinationUnit + 0xA8) + 0x68);
                goto L_1FBC4B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(destinationUnit + 0xA8) + 0x68);
            L_1FBC4B4:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FBC538;
            }
            if (MEM64(destinationUnit + 0xA8) == 0) {
                x0 = t2;
                goto L_1FBC568;
            }
            if (MEM64(MEM64(destinationUnit + 0xA8) + 0x68) == 0) {
                x0 = t2;
                goto L_1FBC568;
            }
            if (MEM8(MEM64(MEM64(destinationUnit + 0xA8) + 0x68) + 0x21) == 0) {
                x0 = t2;
                x8 = MEM8(MEM64(MEM64(destinationUnit + 0xA8) + 0x68) + 0x21);
                goto L_1FBC53C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1FBC4F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FBC4F0:
            t3 = UnityEngine.Object.op_Inequality(faction, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1FBC538;
            }
            if (faction == 0) {
                x0 = t3;
                goto L_1FBC568;
            }
            if (MEM64(faction + 0xA0) == 0) {
                x0 = MEM64(faction + 0xA0);
                goto L_1FBC568;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscoveredOrOwned(MEM64(faction + 0xA0), destinationUnit, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FBC538;
            }
            t5 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(destinationUnit, faction);
            if ((t5 & 1) == 0) goto L_1FBC550;
            x0 = t5;
            L_1FBC538:
            x8 = 0;
            L_1FBC53C:
            return (x8 & 1);
            L_1FBC550:
            t6 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(faction, destinationUnit);
            x0 = t6;
            x8 = (t6 ^ 1);
            goto L_1FBC53C;
            L_1FBC568:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBC56C Offset: 0x1FBC56C
        private void Update()
        {
            if ((*(0x3B0B202) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FBC600;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PassengerManager));
            *(0x3B0B202) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FBC600:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FBC614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FBC614:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FBC6D0;
            if (MEM32(x0 + 0xE0) != 0) goto L_1FBC62C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1FBC62C:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_1FBC64C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_1FBC64C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FBC660;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FBC660:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FBCB40;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_1FBCB40;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18) == 0) goto L_1FBC6D0;
            if (MEM32(x0 + 0xE0) != 0) goto L_1FBC688;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1FBC688:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FBC6A4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1FBC6A4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FBC6B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FBC6B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FBCB40;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_IsPaused(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if ((t1 & 1) == 0) goto L_1FBC6E8;
            L_1FBC6D0:
            return;
            L_1FBC6E8:
            if (this.destinationSearch == 0) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1FBC908;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = (this + 0x18);
                x21 = (this + 0x38);
                x22 = this.currentCheckUnit;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1FBC710;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = (this + 0x18);
            x21 = (this + 0x38);
            x22 = this.currentCheckUnit;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1FBC710:
            t2 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t2 & 1) != 0) goto L_1FBC8D4;
            if (MEM64(x19) == 0) {
                x0 = t2;
                goto L_1FBCB40;
            }
            if (MEM8(MEM64(x19) + 0x30) == 0) goto L_1FBC8D4;
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_1FBCB40;
            }
            t3 = Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch.get_HasFinished(MEM64(x21));
            if (MEM64(x21) == 0) {
                x0 = t3;
                goto L_1FBCB40;
            }
            if ((t3 & 1) == 0) {
                x8 = MEM64(x21);
                goto L_1FBCB20;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x21) + 0x30);
                goto L_1FBC764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(MEM64(x21) + 0x30);
            L_1FBC764:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_1FBC8E4;
            if (MEM64(x21) == 0) {
                x0 = t4;
                goto L_1FBCB40;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.PassengerManager) + 0xE0) != 0) {
                x22 = MEM64(x19);
                x23 = MEM64(MEM64(x21) + 0x30);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.PassengerManager));
                goto L_1FBC7A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PassengerManager));
            x22 = MEM64(x19);
            x23 = MEM64(MEM64(x21) + 0x30);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.PassengerManager));
            L_1FBC7A0:
            t5 = Pixelfactor.IP.Engine.PassengerManager.CanUnitBeDestination(x22, x23);
            if ((t5 & 1) == 0) goto L_1FBC8E4;
            if (MEM64(x19) == 0) {
                x0 = t5;
                goto L_1FBCB40;
            }
            if (MEM64(x21) == 0) {
                x0 = t5;
                goto L_1FBCB40;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x19) + 0xA8);
                x23 = MEM64(MEM64(x21) + 0x30);
                goto L_1FBC7D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(MEM64(x19) + 0xA8);
            x23 = MEM64(MEM64(x21) + 0x30);
            L_1FBC7D8:
            t6 = Pixelfactor.IP.Engine.PassengerManager.CanUnitBeDestinationForFaction(x22, x23);
            if ((t6 & 1) == 0) goto L_1FBC8E4;
            if (MEM64(x21) == 0) {
                x0 = t6;
                goto L_1FBCB40;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x19 = MEM64(x19);
                x22 = MEM64(MEM64(x21) + 0x30);
                goto L_1FBC808;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x19 = MEM64(x19);
            x22 = MEM64(MEM64(x21) + 0x30);
            L_1FBC808:
            t7 = Pixelfactor.IP.Engine.PassengerManager.CreatePassengerGroup(x19, x22, 0);
            if (t7 < 1) goto L_1FBC8E4;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t7;
                goto L_1FBC834;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t7;
            L_1FBC834:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FBC850;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1FBC850:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FBC864;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FBC864:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FBCB40;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_1FBCB40;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xD4) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xD4) + 1);
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FBC8A0;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x24 + 0x7FB) = 1;
            x0 = MEM64(x20);
            L_1FBC8A0:
            if (MEM32(x0 + 0xE0) != 0) goto L_1FBC8B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1FBC8B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FBCB40;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_1FBCB40;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xD8) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xD8) + x19);
            goto L_1FBC8E4;
            L_1FBC8D4:
            MEM64(x19) = 0;
            IL2CPP_WRITE_BARRIER(x19, 0);
            L_1FBC8E4:
            MEM64(x21) = 0;
            IL2CPP_WRITE_BARRIER(x21, 0); // tail call
            return;
            L_1FBC908:
            t8 = UnityEngine.Time.get_time();
            if (t8 <= MEM32(x19 + 0x30)) goto L_1FBC6D0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (x19 + 0x28);
                x22 = MEM64(x19 + 0x28);
                goto L_1FBC934;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (x19 + 0x28);
            x22 = MEM64(x19 + 0x28);
            L_1FBC934:
            t9 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t9 & 1) != 0) goto L_1FBCA94;
            MEM32(x19 + 0x20) = (MEM32(x19 + 0x20) + 1);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x22 = (MEM32(x19 + 0x20) + 1);
                goto L_1FBC964;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x22 = (MEM32(x19 + 0x20) + 1);
            L_1FBC964:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FBC980;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1FBC980:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FBC994;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FBC994:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FBCB40;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_1FBCB40;
            if (x22 < MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18)) goto L_1FBC9B8;
            MEM32(x19 + 0x20) = 0;
            L_1FBC9B8:
            if (MEM32(x0 + 0xE0) != 0) goto L_1FBC9C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1FBC9C4:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1FBC9E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1FBC9E0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FBC9F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FBC9F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FBCB40;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FBCB40;
            }
            t10 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8), MEM32(x19 + 0x20));
            MEM64(x19 + 0x28) = t10;
            IL2CPP_WRITE_BARRIER(x21, t10);
            MEM32(x19 + 0x24) = -1;
            if (MEM64(x19 + 0x40) == 0) goto L_1FBCB40;
            MEM32(MEM64(x19 + 0x40) + 0x18) = 0;
            MEM32(MEM64(x19 + 0x40) + 0x1C) = (MEM32(MEM64(x19 + 0x40) + 0x1C) + 1);
            if (MEM32(MEM64(x19 + 0x40) + 0x18) < 1) {
                x2 = MEM32(MEM64(x19 + 0x40) + 0x18);
                goto L_1FBCA60;
            }
            System.Array.Clear(MEM64(MEM64(x19 + 0x40) + 0x10), 0, MEM32(MEM64(x19 + 0x40) + 0x18));
            L_1FBCA60:
            if (MEM64(x21) == 0) {
                x0 = MEM64(x21);
                goto L_1FBCB40;
            }
            t11 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(MEM64(x21), 2);
            if (t11 == 0) goto L_1FBCA94;
            if (MEM64(x19 + 0x40) == 0) {
                x0 = MEM64(x19 + 0x40);
                x1 = t11;
                goto L_1FBCB40;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x19 + 0x40), t11);
            L_1FBCA94:
            Pixelfactor.IP.Engine.PassengerManager.UpdatePassengerGroupsInSector(x19);
            t12 = UnityEngine.Time.get_time();
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = t12;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FBCAC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = t12;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FBCAC0:
            if (*(0x3B07B16) != 0) goto L_1FBCAE0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FBCAE0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FBCAF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FBCAF4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FBCB40;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FBCB40;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200) == 0) goto L_1FBCB40;
            MEM32(x19 + 0x30) = (f8 + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x200) + 0x34));
            goto L_1FBC6D0;
            L_1FBCB20:
            Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch.Process(x8); // tail call
            return;
            L_1FBCB40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBCB50 Offset: 0x1FBCB50
        private void UpdatePassengerGroupsInSector()
        {
            if ((*(0x3B0B203) & 1) != 0) {
                x19 = this;
                goto L_1FBCBBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PassengerManager));
            *(0x3B0B203) = 1;
            L_1FBCBBC:
            if (this.stationList == 0) goto L_1FBCD20;
            this.currentCheckUnitIndex = (this.currentCheckUnitIndex + 1);
            if ((this.currentCheckUnitIndex + 1) >= MEM32(this.stationList + 0x18)) goto L_1FBCD20;
            t1 = System.Collections.Generic.List<object>.get_Item(this.stationList, (this.currentCheckUnitIndex + 1));
            this.currentCheckUnit = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = (this + 0x18);
                x21 = MEM64((this + 0x18));
                goto L_1FBCC1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = (this + 0x18);
            x21 = MEM64((this + 0x18));
            L_1FBCC1C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1FBCD3C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PassengerManager) + 0xE0) != 0) {
                x21 = MEM64(x20);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.PassengerManager));
                goto L_1FBCC4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PassengerManager));
            x21 = MEM64(x20);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.PassengerManager));
            L_1FBCC4C:
            t3 = Pixelfactor.IP.Engine.PassengerManager.ShouldCreatePassengersAtUnit(x21);
            if ((t3 & 1) == 0) goto L_1FBCCF8;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1FBCD4C;
            }
            if (MEM64(MEM64(x20) + 0x88) == 0) {
                x0 = MEM64(x20);
                goto L_1FBCD4C;
            }
            if (MEM64(MEM64(MEM64(x20) + 0x88) + 0x130) == 0) {
                x0 = MEM64(x20);
                goto L_1FBCD4C;
            }
            t4 = Pixelfactor.IP.Engine.PasssengerGroupHelper.GetMaxPassengerGroupCountAtUnit(MEM64(x20));
            if (MEM32(MEM64(MEM64(MEM64(x20) + 0x88) + 0x130) + 0x18) >= t4) goto L_1FBCCF8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FBCC98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FBCC98:
            if (*(0x3B067FB) != 0) goto L_1FBCCB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FBCCB8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FBCCCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FBCCCC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FBCD4C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_1FBCD4C;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xD0) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xD0) + 1);
            Pixelfactor.IP.Engine.PassengerManager.StartSearchForDestination(this, this.currentCheckUnit);
            L_1FBCCF8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(x20);
                goto L_1FBCD0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(x20);
            L_1FBCD0C:
            Pixelfactor.IP.Engine.PassengerManager.RemoveInvalidOrExpiredPassengerGroupsAtUnit(x19); // tail call
            return;
            L_1FBCD20:
            MEM64(x19 + 0x28) = 0;
            IL2CPP_WRITE_BARRIER((x19 + 0x28), 0); // tail call
            return;
            L_1FBCD3C:
            return;
            L_1FBCD4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBD2A4 Offset: 0x1FBD2A4
        public void InvalidateAllWaitingPassengerGroups()
        {
            if ((*(0x3B0B204) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FBD314;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<PassengerGroup>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>.GetEnumerator()));
            *(0x3B0B204) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FBD314:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FBD32C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FBD32C:
            if (*(0x3B067FB) != 0) {
                x20 = 0x3b06000;
                goto L_1FBD34C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x20 = 0x3b06000;
            L_1FBD34C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FBD360;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FBD360:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FBD408;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PassengerGroups(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t2 = System.Linq.Enumerable.ToList<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FBD408;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(t2);
            x0 = t3;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.MoveNext()));
            L_1FBD3AC:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FBD3EC;
            }
            if (&slot(methodof(System.Linq.Enumerable.ToList<PassengerGroup>())) == 0) {
                x0 = t4;
                goto L_1FBD3AC;
            }
            t5 = Pixelfactor.IP.Engine.PassengerGroup.get_IsWaitingForPickup(methodof(System.Linq.Enumerable.ToList<PassengerGroup>()));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1FBD3AC;
            }
            Pixelfactor.IP.Engine.PassengerGroup.SetCurrentUnit(methodof(System.Linq.Enumerable.ToList<PassengerGroup>()), 0);
            Pixelfactor.IP.Engine.PassengerGroup.set_Engine(methodof(System.Linq.Enumerable.ToList<PassengerGroup>()), 0);
            goto L_1FBD3AC;
            L_1FBD3EC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FBD3F8:
            return;
            L_1FBD408:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FBD414;
            L_1FBD414:
            if (x1 != 1) {
                x19 = x0;
                x21 = x20;
                goto L_1FBD44C;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t6) == 0) goto L_1FBD3F8;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x19 = x0;
            x21 = x20;
            L_1FBD44C:
            x20 = 0;
            goto L_1FBD458;
            L_1FBD458:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FBD470;
            _Unwind_Resume(x19);
            L_1FBD470:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FBCB44 Offset: 0x1FBCB44
        private void CancelDestinationSearch()
        {
            this.destinationSearch = 0;
            IL2CPP_WRITE_BARRIER((this + 0x38), 0); // tail call
            return;
        }

        // RVA: 0x1FBCE64 Offset: 0x1FBCE64
        public void StartSearchForDestination(Unit currentUnit)
        {
            if ((*(0x3B0B205) & 1) != 0) {
                x1 = currentUnit;
                x19 = currentUnit;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch));
                goto L_1FBCEAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PassengerManager));
            *(0x3B0B205) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch));
            L_1FBCEAC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FBCF08;
            Pixelfactor.IP.Engine.PassengerGroups.PassengerManagerDestinationSearch.ctor(x0);
            this.destinationSearch = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.PassengerManager) + 0xE0) != 0) {
                x20 = MEM64((this + 0x38));
                goto L_1FBCEF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PassengerManager));
            x20 = MEM64((this + 0x38));
            L_1FBCEF0:
            Pixelfactor.IP.Engine.PassengerManager.InitDestinationSearch(currentUnit, x20); // tail call
            return;
            L_1FBCF08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBCF0C Offset: 0x1FBCF0C
        public static void RemoveInvalidOrExpiredPassengerGroupsAtUnit(Unit unit)
        {
            if ((*(0x3B0B206) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1FBCFB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PassengerManager));
            *(0x3B0B206) = 1;
            L_1FBCFB0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (unit == 0) goto L_1FBD21C;
            if (MEM64(unit + 0x88) == 0) goto L_1FBD21C;
            if (MEM64(MEM64(unit + 0x88) + 0x130) == 0) goto L_1FBD21C;
            if (MEM32(MEM64(MEM64(unit + 0x88) + 0x130) + 0x18) == 0) goto L_1FBD204;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PassengerManager) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.PassengerManager);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.PassengerManager));
                x23 = MEM32(MEM64(MEM64(unit + 0x88) + 0x130) + 0x18);
                goto L_1FBCFF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PassengerManager));
            x0 = typeof(Pixelfactor.IP.Engine.PassengerManager);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.PassengerManager));
            x23 = MEM32(MEM64(MEM64(unit + 0x88) + 0x130) + 0x18);
            L_1FBCFF0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FBD21C;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18);
                goto L_1FBD020;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18));
            L_1FBD020:
            if (x23 < 1) goto L_1FBD108;
            x20 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List<PassengerGroup>.get_Item()));
            x25 = &slot(methodof(System.Collections.Generic.List<PassengerGroup>.Add()));
            L_1FBD03C:
            if (MEM64(unit + 0x88) == 0) goto L_1FBD21C;
            if (MEM64(MEM64(unit + 0x88) + 0x130) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x130);
                goto L_1FBD21C;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(unit + 0x88) + 0x130), x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FBD21C;
            }
            t2 = Pixelfactor.IP.Engine.PassengerGroup.get_IsValid(t1);
            if ((t2 & 1) == 0) {
                x21 = t1;
                goto L_1FBD080;
            }
            t3 = Pixelfactor.IP.Engine.PassengerGroup.get_IsWaitingForPickup(t1);
            if ((t3 & 1) == 0) {
                x0 = t3;
                x21 = t1;
                goto L_1FBD0FC;
            }
            t4 = Pixelfactor.IP.Engine.PassengerGroup.get_WaitTimeExpired(t1);
            if ((t4 & 1) == 0) {
                x0 = t4;
                x21 = t1;
                goto L_1FBD0FC;
            }
            x21 = t1;
            L_1FBD080:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FBD094;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FBD094:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FBD21C;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FBD21C;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                x9 = MEM64(x25);
                goto L_1FBD0E8;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18)) + 0x20), x21);
            goto L_1FBD0FC;
            L_1FBD0E8:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_1FBD0FC:
            if (x23 != (x20 + 1)) {
                x20 = (x20 + 1);
                goto L_1FBD03C;
            }
            L_1FBD108:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FBD11C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FBD11C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FBD21C;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x0 + 0xB8) + 0x8));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<PassengerGroup>.MoveNext()));
            x23 = 0x3b06000;
            x24 = 1;
            L_1FBD16C:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1FBD1F8;
            }
            if ((x20 + 1) == 0) {
                x0 = t6;
                goto L_1FBD220;
            }
            Pixelfactor.IP.Engine.PassengerGroup.SetCurrentUnit((x20 + 1), 0);
            Pixelfactor.IP.Engine.PassengerGroup.set_Engine((x20 + 1), 0);
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1FBD1AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1FBD1AC:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1FBD1C0;
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = x24;
            L_1FBD1C0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1FBD1D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1FBD1D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FBD224;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_1FBD228;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xE4) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xE4) + 1);
            goto L_1FBD16C;
            L_1FBD1F8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1FBD204:
            return;
            L_1FBD21C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FBD220:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FBD224:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FBD228:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FBD240;
            L_1FBD240:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FBD274;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_1FBD204;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_1FBD274:
            x20 = 0;
            goto L_1FBD280;
            L_1FBD280:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1FBD298;
            _Unwind_Resume(x19);
            L_1FBD298:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FBD47C Offset: 0x1FBD47C
        public void PickupPassengers(PassengerGroup passengerGroup, Unit taxiUnit)
        {
            if ((*(0x3B0B207) & 1) != 0) {
                x0 = this;
                x1 = passengerGroup;
                x19 = taxiUnit;
                x2 = taxiUnit;
                x20 = passengerGroup;
                goto L_1FBD4B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B207) = 1;
            L_1FBD4B4:
            if (passengerGroup == 0) goto L_1FBD5E0;
            if (MEM64(passengerGroup + 0x18) == 0) goto L_1FBD5E0;
            Pixelfactor.IP.Engine.PassengerGroup.SetCurrentUnit(passengerGroup, taxiUnit);
            if (taxiUnit == 0) goto L_1FBD5E0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(MEM64(passengerGroup + 0x18) + 0x20);
                x22 = MEM64(MEM64(passengerGroup + 0x18) + 0xA8);
                x23 = MEM64(taxiUnit + 0xA8);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1FBD4F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(MEM64(passengerGroup + 0x18) + 0x20);
            x22 = MEM64(MEM64(passengerGroup + 0x18) + 0xA8);
            x23 = MEM64(taxiUnit + 0xA8);
            x24 = &slot(typeof(UnityEngine.Object));
            L_1FBD4F4:
            t1 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t1 & 1) == 0) goto L_1FBD5CC;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1FBD518;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1FBD518:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1FBD5CC;
            if (x22 == 0) {
                x0 = t2;
                goto L_1FBD5E0;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0xA0);
                goto L_1FBD544;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(x22 + 0xA0);
            L_1FBD544:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) goto L_1FBD5CC;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(taxiUnit + 0xA8);
                goto L_1FBD56C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(taxiUnit + 0xA8);
            L_1FBD56C:
            t4 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t4 & 1) == 0) goto L_1FBD5CC;
            if (MEM64(passengerGroup + 0x20) == 0) {
                x0 = t4;
                goto L_1FBD5E0;
            }
            if (MEM64(x22 + 0xA0) == 0) {
                x0 = MEM64(x22 + 0xA0);
                goto L_1FBD5E0;
            }
            t5 = Pixelfactor.IP.Engine.Factions.FactionIntel.TrySharePathWithFaction(MEM64(x22 + 0xA0), x21, MEM64(MEM64(passengerGroup + 0x20) + 0x20), MEM64(taxiUnit + 0xA8));
            if (MEM64(taxiUnit + 0xA8) == 0) {
                x0 = t5;
                goto L_1FBD5E0;
            }
            if (MEM64(MEM64(taxiUnit + 0xA8) + 0xA0) == 0) {
                x0 = MEM64(MEM64(taxiUnit + 0xA8) + 0xA0);
                goto L_1FBD5E0;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.ClearCachedUniversePaths(MEM64(MEM64(taxiUnit + 0xA8) + 0xA0)); // tail call
            return;
            L_1FBD5CC:
            return;
            L_1FBD5E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBD5E4 Offset: 0x1FBD5E4
        public void .ctor()
        {
            if ((*(0x3B0B208) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<Unit>));
                goto L_1FBD624;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            *(0x3B0B208) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Unit>));
            L_1FBD624:
            this.currentCheckSectorIndex = f0;
            this.MaxJumpDistance = -1;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FBD67C;
            System.Collections.Generic.List<object>.ctor(x0, 0x14);
            this.stationList = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FBD67C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBD680 Offset: 0x1FBD680
        private static void .cctor()
        {
            if ((*(0x3B0B209) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<PassengerManager.PassengerGroupDestination>));
                goto L_1FBD6E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerManager.PassengerGroupDestination>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PassengerGroup>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<PassengerGroup>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<PassengerManager.PassengerGroupDestination>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PassengerManager));
            *(0x3B0B209) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<PassengerManager.PassengerGroupDestination>));
            L_1FBD6E0:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FBD770;
            System.Collections.Generic.List<PassengerManager.PassengerGroupDestination>.ctor(x0, 0x1e);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.PassengerManager) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.PassengerManager) + 0xB8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<PassengerGroup>));
            if (x0 == 0) goto L_1FBD770;
            System.Collections.Generic.List<object>.ctor(x0, 0x14);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.PassengerManager) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.PassengerManager) + 0xB8) + 0x8), x0); // tail call
            return;
            L_1FBD770:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
