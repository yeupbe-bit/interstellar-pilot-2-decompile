// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1216
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class UnitExtensions
    {
        // ---- Fields ----
        private static List<UnitComponentHolder> dockedShipCache; // 0x0

        // ---- Methods ----

        // RVA: 0x1F5BE38 Offset: 0x1F5BE38
        public static int GetCountOfStationPurposeWithinRadius(Unit unit, StationPurpose stationPurpose)
        {
            if ((*(0x3B0AE08) & 1) != 0) {
                x1 = stationPurpose;
                x20 = unit;
                x21 = stationPurpose;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions.<>c__DisplayClass0_0));
                goto L_1F5BEAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.UnitExtensions.<>c__DisplayClass0_0.<GetCountOfStationPurposeWithinRadius>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions.<>c__DisplayClass0_0));
            *(0x3B0AE08) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions.<>c__DisplayClass0_0));
            L_1F5BEAC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F5C010;
            System.Object.ctor(x0);
            MEM32(x0 + 0x10) = stationPurpose;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F5BEE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F5BEE0:
            if (*(0x3B067FB) != 0) goto L_1F5BF00;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F5BF00:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F5BF14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F5BF14:
            if (unit == 0) goto L_1F5C010;
            t1 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = MEM32(unit + 0x60);
                f11 = f2;
                f8 = f0;
                f9 = f1;
                x21 = MEM64(unit + 0x20);
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F5BF5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = MEM32(unit + 0x60);
            f11 = f2;
            f8 = f0;
            f9 = f1;
            x21 = MEM64(unit + 0x20);
            x22 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F5BF5C:
            if (*(0x3B07B16) != 0) goto L_1F5BF7C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F5BF7C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1F5BF90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1F5BF90:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F5C010;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_1F5C010;
            System.Func<object, bool>.ctor(x0, x19, methodof(Pixelfactor.IP.Engine.UnitExtensions.<>c__DisplayClass0_0.<GetCountOfStationPurposeWithinRadius>b__0()));
            if (x22 == 0) goto L_1F5C010;
            return Pixelfactor.IP.Engine.EngineASX.CountUnitsInArea(x22, x21, MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2CC), x0, 0, x5); // tail call
            L_1F5C010:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5C01C Offset: 0x1F5C01C
        public static bool IsOwnedByPlayerOrAllied(Unit unit)
        {
            if ((*(0x3B0AE09) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F5C05C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AE09) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F5C05C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F5C06C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F5C06C:
            if (*(0x3B067FB) != 0) goto L_1F5C08C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F5C08C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F5C0A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F5C0A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F5C0E8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F5C0D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = t1;
            L_1F5C0D4:
            return Pixelfactor.IP.Engine.UnitExtensions.IsOwnedByFactionOrAlliedTo(unit, x20); // tail call
            L_1F5C0E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5C0EC Offset: 0x1F5C0EC
        public static bool IsOwnedByFactionOrAlliedTo(Unit unit, Faction faction)
        {
            if ((*(0x3B0AE0A) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = unit;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F5C128;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE0A) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F5C128:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F5C138;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F5C138:
            t1 = UnityEngine.Object.op_Equality(faction, 0);
            if ((t1 & 1) != 0) goto L_1F5C1C0;
            if (unit == 0) {
                x0 = t1;
                goto L_1F5C1D4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                goto L_1F5C164;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(unit + 0xA8);
            L_1F5C164:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F5C1C0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                goto L_1F5C18C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(unit + 0xA8);
            L_1F5C18C:
            t3 = UnityEngine.Object.op_Equality(x21, faction);
            if ((t3 & 1) != 0) goto L_1F5C1B8;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_1F5C1D4;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.IsAlliedTo(MEM64(unit + 0xA8), faction);
            if ((t4 & 1) == 0) goto L_1F5C1C0;
            L_1F5C1B8:
            x0 = 1;
            goto L_1F5C1C4;
            L_1F5C1C0:
            x0 = 0;
            L_1F5C1C4:
            return x0;
            L_1F5C1D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5C1D8 Offset: 0x1F5C1D8
        public static bool CanFitInDockIgnoreOccupancy(Unit unit, Unit dock)
        {
            if ((*(0x3B0AE0B) & 1) != 0) {
                x0 = unit;
                x1 = dock;
                x19 = unit;
                x20 = dock;
                goto L_1F5C218;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AE0B) = 1;
            L_1F5C218:
            if (unit == 0) goto L_1F5C2C8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x88);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F5C238;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0x88);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F5C238:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F5C2B4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1F5C264;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F5C264:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetHangar(dock);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F5C284;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t2;
            L_1F5C284:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F5C2B4;
            if (x20 == 0) {
                x0 = t3;
                goto L_1F5C2C8;
            }
            return Pixelfactor.IP.Engine.UnitHangar.CanUnitFitInHangarIgnoreOccupancy(x20, MEM64(unit + 0x88)); // tail call
            L_1F5C2B4:
            return 0;
            L_1F5C2C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5C300 Offset: 0x1F5C300
        public static bool IsInSameFleetAs(Unit unit, Unit otherUnit)
        {
            if ((*(0x3B0AE0C) & 1) != 0) {
                x1 = otherUnit;
                x19 = unit;
                x20 = otherUnit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F5C348;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AE0C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F5C348:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F5C360;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F5C360:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(unit);
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(otherUnit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t1;
                x20 = t2;
                goto L_1F5C38C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t1;
            x20 = t2;
            L_1F5C38C:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_1F5C3CC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F5C3B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F5C3B0:
            return UnityEngine.Object.op_Equality(x19, x20); // tail call
            L_1F5C3CC:
            return 0;
        }

        // RVA: 0x1F5C47C Offset: 0x1F5C47C
        public static int GetCargoCountOf(Unit unit, CargoClass cargoClass)
        {
            if ((*(0x3B0AE0D) & 1) != 0) {
                x0 = unit;
                x1 = cargoClass;
                x19 = cargoClass;
                x20 = unit;
                goto L_1F5C4AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE0D) = 1;
            L_1F5C4AC:
            if (unit == 0) goto L_1F5C508;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x88);
                goto L_1F5C4CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0x88);
            L_1F5C4CC:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F5C4F8;
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_1F5C508;
            }
            return Pixelfactor.IP.Engine.UnitComponentHolder.GetCargoCountOf(MEM64(unit + 0x88), cargoClass); // tail call
            L_1F5C4F8:
            return 0;
            L_1F5C508:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5C50C Offset: 0x1F5C50C
        public static bool IsWithinDistanceOf(Unit unit, Unit otherUnit, float requiredDistance)
        {
            if ((*(0x3B0AE0E) & 1) != 0) {
                f8 = f0;
                x0 = unit;
                x1 = otherUnit;
                x19 = otherUnit;
                x2 = requiredDistance;
                x20 = unit;
                goto L_1F5C554;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE0E) = 1;
            f8 = f0;
            L_1F5C554:
            if (unit == 0) goto L_1F5C6C0;
            t1 = UnityEngine.Component.get_transform(unit);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F5C6C0;
            }
            t2 = UnityEngine.Transform.get_position(t1);
            if (otherUnit == 0) {
                x0 = t2;
                goto L_1F5C6C0;
            }
            t3 = UnityEngine.Component.get_transform(otherUnit);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F5C6C0;
            }
            UnityEngine.Transform.get_position(t3);
            if (*(0x3B06710) != 0) {
                f10 = f0;
                f11 = f1;
                f12 = f2;
                f13 = f0;
                f14 = f1;
                f9 = f2;
                goto L_1F5C5C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f0;
            f11 = f1;
            f12 = f2;
            f13 = f0;
            f14 = f1;
            f9 = f2;
            L_1F5C5C4:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_1F5C5DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1F5C5DC:
            if (MEM64(unit + 0xE0) == 0) goto L_1F5C6C0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f9 = (((f9 - f12) * (f9 - f12)) + (((f10 - f13) * (f10 - f13)) + ((f11 - f14) * (f11 - f14))));
                x21 = MEM64(MEM64(unit + 0xE0) + 0x40);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F5C620;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f9 = (((f9 - f12) * (f9 - f12)) + (((f10 - f13) * (f10 - f13)) + ((f11 - f14) * (f11 - f14))));
            x21 = MEM64(MEM64(unit + 0xE0) + 0x40);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F5C620:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                f9 = sqrt(f9);
                x0 = t4;
                goto L_1F5C650;
            }
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t4;
                goto L_1F5C6C0;
            }
            if (MEM64(MEM64(unit + 0xE0) + 0x40) == 0) {
                x0 = t4;
                goto L_1F5C6C0;
            }
            f9 = (sqrt(f9) - MEM32(MEM64(MEM64(unit + 0xE0) + 0x40) + 0x34));
            x0 = t4;
            L_1F5C650:
            if (MEM64(otherUnit + 0xE0) == 0) goto L_1F5C6C0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(otherUnit + 0xE0) + 0x40);
                goto L_1F5C66C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(otherUnit + 0xE0) + 0x40);
            L_1F5C66C:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_1F5C698;
            if (MEM64(otherUnit + 0xE0) == 0) {
                x0 = t5;
                goto L_1F5C6C0;
            }
            if (MEM64(MEM64(otherUnit + 0xE0) + 0x40) == 0) {
                x0 = t5;
                goto L_1F5C6C0;
            }
            f9 = (f9 - MEM32(MEM64(MEM64(otherUnit + 0xE0) + 0x40) + 0x34));
            L_1F5C698:
            return (f9 < 0 ? 1 : 0);
            L_1F5C6C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5C6C4 Offset: 0x1F5C6C4
        public static bool IsPilottedByPlayer(Unit unit)
        {
            if ((*(0x3B0AE0F) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F5C6F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE0F) = 1;
            L_1F5C6F0:
            if (unit == 0) goto L_1F5C784;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F5C710;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F5C710:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F5C774;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_1F5C784;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0x140);
                goto L_1F5C740;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(unit + 0x88) + 0x140);
            L_1F5C740:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F5C774;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t2;
                goto L_1F5C784;
            }
            if (MEM64(MEM64(unit + 0x88) + 0x140) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x140);
                goto L_1F5C784;
            }
            return Pixelfactor.IP.Engine.Person.get_IsLocalPlayer(MEM64(MEM64(unit + 0x88) + 0x140)); // tail call
            L_1F5C774:
            return 0;
            L_1F5C784:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5C788 Offset: 0x1F5C788
        public static bool StationShouldShowDesignation(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1F5C7B8;
            }
            if (MEM64(unit + 0xE0) == 0) goto L_1F5C7B8;
            return ((MEM32(MEM64(unit + 0xE0) + 0x38) != 0x200 ? 1 : 0) & (MEM32(MEM64(unit + 0xE0) + 0x38) != 0x400 ? 1 : 0));
            L_1F5C7B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5C7BC Offset: 0x1F5C7BC
        public static bool UnitPilotHasBounty(Unit unit)
        {
            return Pixelfactor.IP.Engine.BountyHelper.IsBountyPlacedOnUnitPilot(unit); // tail call
        }

        // RVA: 0x1F5C7C4 Offset: 0x1F5C7C4
        public static IOrderedEnumerable<Unit> OrderByDistanceFromUnit(IEnumerable<Unit> units, Unit sourceUnit)
        {
            if ((*(0x3B0AE10) & 1) != 0) {
                x0 = units;
                x1 = sourceUnit;
                x19 = units;
                x20 = sourceUnit;
                goto L_1F5C7F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AE10) = 1;
            L_1F5C7F4:
            if (sourceUnit == 0) goto L_1F5C828;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = MEM64(sourceUnit + 0x20);
                goto L_1F5C814;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = MEM64(sourceUnit + 0x20);
            L_1F5C814:
            return Pixelfactor.IP.Engine.UnitExtensions.OrderByDistanceFromSector(units, x20); // tail call
            L_1F5C828:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5C82C Offset: 0x1F5C82C
        public static IOrderedEnumerable<Unit> OrderByDistanceFromSector(IEnumerable<Unit> units, Sector sourceSector)
        {
            if ((*(0x3B0AE11) & 1) != 0) {
                x1 = sourceSector;
                x19 = units;
                x20 = sourceSector;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions.<>c__DisplayClass11_0));
                goto L_1F5C88C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<Unit, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, int>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.UnitExtensions.<>c__DisplayClass11_0.<OrderByDistanceFromSector>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions.<>c__DisplayClass11_0));
            *(0x3B0AE11) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions.<>c__DisplayClass11_0));
            L_1F5C88C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F5C908;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = sourceSector;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), sourceSector);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, int>));
            if (x0 == 0) goto L_1F5C908;
            System.Func<object, int>.ctor(x0, x0, methodof(Pixelfactor.IP.Engine.UnitExtensions.<>c__DisplayClass11_0.<OrderByDistanceFromSector>b__0()));
            return System.Linq.Enumerable.OrderBy<object, int>(units, x0); // tail call
            L_1F5C908:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5C914 Offset: 0x1F5C914
        public static string GetDesignationOrClassAndSeries(Unit unit, bool shortName = False)
        {
            if (unit == 0) {
                x0 = unit;
                x1 = shortName;
                goto L_1F5C97C;
            }
            t1 = System.String.IsNullOrEmpty(MEM64(unit + 0xE8));
            if ((t1 & 1) == 0) {
                x19 = unit;
                x20 = shortName;
                goto L_1F5C950;
            }
            return Pixelfactor.IP.Engine.Unit.GetClassAndSeriesName(unit, (shortName & 1)); // tail call
            L_1F5C950:
            if ((shortName & 1) == 0) goto L_1F5C964;
            t2 = System.String.IsNullOrEmpty(MEM64(unit + 0xF0));
            if ((t2 & 1) == 0) goto L_1F5C96C;
            L_1F5C964:
            x0 = MEM64(unit + 0xE8);
            goto L_1F5C970;
            L_1F5C96C:
            x0 = MEM64(unit + 0xF0);
            L_1F5C970:
            return x0;
            L_1F5C97C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5C980 Offset: 0x1F5C980
        public static void UndockIfDocked(Unit unit)
        {
            if ((*(0x3B0AE12) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F5C9AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE12) = 1;
            L_1F5C9AC:
            if (unit == 0) goto L_1F5CA00;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(unit + 0x88);
                goto L_1F5C9CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(unit + 0x88);
            L_1F5C9CC:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1F5C9F4;
            if (x19 == 0) {
                x0 = t1;
                goto L_1F5CA00;
            }
            return Pixelfactor.IP.Engine.UnitComponentHolder.UndockIfDocked(x19); // tail call
            L_1F5C9F4:
            return;
            L_1F5CA00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5CA04 Offset: 0x1F5CA04
        public static Fleet FindAIGroupFromAnyCrewMember(Unit unit)
        {
            if ((*(0x3B0AE13) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F5CA68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Person>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Person>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Person>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Person>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE13) = 1;
            L_1F5CA68:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (unit == 0) goto L_1F5CB9C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F5CA90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F5CA90:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F5CB84;
            }
            if (MEM64(unit + 0x88) == 0) {
                x0 = 0;
                goto L_1F5CB9C;
            }
            if (MEM64(MEM64(unit + 0x88) + 0xE0) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0xE0);
                goto L_1F5CB9C;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0xE0));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Person>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Person>.MoveNext()));
            L_1F5CAF0:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F5CB68;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F5CB14;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F5CB14:
            t4 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F5CAF0;
            }
            if (unit == 0) {
                x0 = t4;
                goto L_1F5CB98;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x58);
                goto L_1F5CB40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(unit + 0x58);
            L_1F5CB40:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F5CAF0;
            }
            if (MEM64(unit + 0x58) == 0) {
                x0 = t5;
                goto L_1F5CBA0;
            }
            x0 = t5;
            x19 = MEM64(MEM64(unit + 0x58) + 0x98);
            x20 = 5;
            goto L_1F5CB70;
            L_1F5CB68:
            x19 = 0;
            x20 = 2;
            L_1F5CB70:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F5CB7C:
            x0 = (x20 == 5 ? x19 : 0);
            L_1F5CB84:
            return x0;
            L_1F5CB98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F5CB9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F5CBA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F5CBBC;
            L_1F5CBBC:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F5CBF0;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) != 0) {
                x20 = MEM64(t6);
                goto L_1F5CBF8;
            }
            x19 = 0;
            x20 = MEM64(t6);
            goto L_1F5CB7C;
            L_1F5CBF0:
            x20 = 0;
            goto L_1F5CC04;
            L_1F5CBF8:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F5CC04:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F5CC1C;
            _Unwind_Resume(x19);
            L_1F5CC1C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F5CC28 Offset: 0x1F5CC28
        public static bool IsImmediateDockOwnFaction(Unit unit)
        {
            if ((*(0x3B0AE14) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F5CC54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE14) = 1;
            L_1F5CC54:
            if (unit == 0) goto L_1F5CCEC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0xA8);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F5CC74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0xA8);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F5CC74:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F5CCDC;
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDocked(unit);
            if ((t2 & 1) == 0) goto L_1F5CCDC;
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_1F5CCEC;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(unit + 0x88));
            if (t3 == 0) {
                x0 = t3;
                goto L_1F5CCEC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(unit + 0xA8);
                x20 = MEM64(t3 + 0xA8);
                goto L_1F5CCC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(unit + 0xA8);
            x20 = MEM64(t3 + 0xA8);
            L_1F5CCC4:
            return UnityEngine.Object.op_Equality(x20, x19); // tail call
            L_1F5CCDC:
            return 0;
            L_1F5CCEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5CCF0 Offset: 0x1F5CCF0
        public static Unit GetDockUnitOrSelf(Unit unit)
        {
            if ((*(0x3B0AE15) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F5CD1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE15) = 1;
            L_1F5CD1C:
            if (unit == 0) goto L_1F5CDAC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F5CD3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F5CD3C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F5CD9C;
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_1F5CDAC;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(unit + 0x88));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F5CD74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_1F5CD74:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F5CD9C;
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_1F5CDAC;
            }
            return Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(unit + 0x88)); // tail call
            L_1F5CD9C:
            return unit;
            L_1F5CDAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5CDB0 Offset: 0x1F5CDB0
        public static Unit GetDockUnit(Unit unit)
        {
            if ((*(0x3B0AE16) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F5CDDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE16) = 1;
            L_1F5CDDC:
            if (unit == 0) goto L_1F5CE34;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                goto L_1F5CDFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            L_1F5CDFC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F5CE24;
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_1F5CE34;
            }
            return Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(unit + 0x88)); // tail call
            L_1F5CE24:
            return 0;
            L_1F5CE34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5CE38 Offset: 0x1F5CE38
        public static int GetDockLevelOwnFaction(Unit unit)
        {
            if ((*(0x3B0AE17) & 1) != 0) {
                x19 = unit;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F5CE80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AE17) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F5CE80:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1F5CE90;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1F5CE90:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetDockUnit(unit);
            x20 = t1;
            x21 = 0;
            x25 = &slot(typeof(UnityEngine.Object));
            L_1F5CEA8:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_1F5CEB8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_1F5CEB8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F5CF24;
            if (x20 == 0) {
                x0 = t2;
                goto L_1F5CF3C;
            }
            if (unit == 0) {
                x0 = t2;
                goto L_1F5CF3C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(x20 + 0xA8);
                x23 = MEM64(unit + 0xA8);
                goto L_1F5CEEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(x20 + 0xA8);
            x23 = MEM64(unit + 0xA8);
            L_1F5CEEC:
            t3 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t3 & 1) == 0) goto L_1F5CF24;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = (x21 + 1);
                goto L_1F5CF14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = (x21 + 1);
            L_1F5CF14:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetDockUnit(x20);
            x20 = t4;
            goto L_1F5CEA8;
            L_1F5CF24:
            return x21;
            L_1F5CF3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5CF40 Offset: 0x1F5CF40
        public static int GetDockLevel(Unit unit)
        {
            if ((*(0x3B0AE18) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F5CF84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AE18) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F5CF84:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F5CF94;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F5CF94:
            x20 = 0;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F5CFA0:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetDockUnit(unit);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F5CFC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t1;
            L_1F5CFC0:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1F5CFEC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = (x20 + 1);
                goto L_1F5CFA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = (x20 + 1);
            goto L_1F5CFA0;
            L_1F5CFEC:
            return x20;
        }

        // RVA: 0x1F5D000 Offset: 0x1F5D000
        public static bool AtTheSameRootUnitAs(Unit unit, Unit otherUnit)
        {
            if ((*(0x3B0AE19) & 1) != 0) {
                x0 = unit;
                x1 = otherUnit;
                x19 = otherUnit;
                x20 = unit;
                goto L_1F5D034;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE19) = 1;
            L_1F5D034:
            if (unit == 0) goto L_1F5D0F8;
            t1 = Pixelfactor.IP.Engine.Unit.GetRootUnit(unit);
            if (otherUnit == 0) {
                x0 = t1;
                goto L_1F5D0F8;
            }
            t2 = Pixelfactor.IP.Engine.Unit.GetRootUnit(otherUnit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t2;
                x22 = t1;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F5D078;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t2;
            x22 = t1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F5D078:
            t3 = UnityEngine.Object.op_Equality(x22, x21);
            if ((t3 & 1) == 0) goto L_1F5D0B8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F5D09C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F5D09C:
            t4 = UnityEngine.Object.op_Inequality(x22, unit);
            if ((t4 & 1) == 0) goto L_1F5D0CC;
            x0 = 1;
            goto L_1F5D0BC;
            L_1F5D0B8:
            x0 = 0;
            L_1F5D0BC:
            return x0;
            L_1F5D0CC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F5D0DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F5D0DC:
            return UnityEngine.Object.op_Inequality(x21, otherUnit); // tail call
            L_1F5D0F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5D0FC Offset: 0x1F5D0FC
        public static void UndockAllShipsOfFaction(Unit unit, Faction faction)
        {
            if ((*(0x3B0AE1A) & 1) != 0) {
                x0 = unit;
                x1 = faction;
                x19 = faction;
                x20 = unit;
                goto L_1F5D18C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AE1A) = 1;
            L_1F5D18C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (unit == 0) goto L_1F5D330;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 == 1) goto L_1F5D1C0;
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t2 != 2) goto L_1F5D310;
            L_1F5D1C0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F5D1D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F5D1D8:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.HasDockedUnits(unit);
            if ((t3 & 1) == 0) goto L_1F5D310;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F5D1F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1F5D1F8:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1F5D330;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) <= 0) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                x21 = MEM64(MEM64(x0 + 0xB8));
                goto L_1F5D244;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetDockedUnits(unit);
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) != 0) {
                x0 = t4;
                x21 = MEM64(MEM64(MEM64(x22) + 0xB8));
                goto L_1F5D24C;
            }
            x0 = t4;
            goto L_1F5D330;
            L_1F5D244:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.GetDockedUnits(unit);
            x0 = t5;
            L_1F5D24C:
            System.Collections.Generic.List<object>.AddRange(x21, x0);
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x22) + 0xB8));
                goto L_1F5D330;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x22) + 0xB8)));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t6;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<UnitComponentHolder>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_1F5D2B0:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F5D304;
            }
            if (unit == 0) {
                x0 = t7;
                goto L_1F5D328;
            }
            if (MEM64(unit + 0x188) == 0) {
                x0 = t7;
                goto L_1F5D32C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(unit + 0x188) + 0xA8);
                goto L_1F5D2E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(unit + 0x188) + 0xA8);
            L_1F5D2E4:
            t8 = UnityEngine.Object.op_Equality(x21, faction);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1F5D2B0;
            }
            t9 = Pixelfactor.IP.Engine.UnitComponentHolder.UndockIfDocked(unit);
            x0 = t9;
            goto L_1F5D2B0;
            L_1F5D304:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F5D310:
            return;
            L_1F5D328:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F5D32C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F5D330:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F5D348;
            L_1F5D348:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F5D37C;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t10) == 0) goto L_1F5D310;
            il2cpp_helper_0xAF5570(MEM64(t10));
            x19 = x0;
            L_1F5D37C:
            x20 = 0;
            goto L_1F5D388;
            L_1F5D388:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F5D3A0;
            _Unwind_Resume(x19);
            L_1F5D3A0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F5D534 Offset: 0x1F5D534
        public static bool CanShowUnitInfo(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1F5D59C;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 == 1) {
                x0 = t1;
                goto L_1F5D594;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t2 == 2) goto L_1F5D578;
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t3 != 8) {
                x19 = unit;
                goto L_1F5D580;
            }
            L_1F5D578:
            x0 = 1;
            goto L_1F5D594;
            L_1F5D580:
            t4 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            x0 = (t4 == 4 ? 1 : 0);
            L_1F5D594:
            return x0;
            L_1F5D59C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5D3AC Offset: 0x1F5D3AC
        public static bool HasDockedUnits(Unit unit)
        {
            if ((*(0x3B0AE1B) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F5D3D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE1B) = 1;
            L_1F5D3D8:
            if (unit == 0) goto L_1F5D46C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F5D3F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F5D3F8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F5D45C;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_1F5D46C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0x110);
                goto L_1F5D428;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(unit + 0x88) + 0x110);
            L_1F5D428:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F5D45C;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t2;
                goto L_1F5D46C;
            }
            if (MEM64(MEM64(unit + 0x88) + 0x110) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x110);
                goto L_1F5D46C;
            }
            t3 = Pixelfactor.IP.Engine.UnitHangar.get_DockedUnitCount(MEM64(MEM64(unit + 0x88) + 0x110));
            x0 = (t3 > 0 ? 1 : 0);
            goto L_1F5D460;
            L_1F5D45C:
            x0 = 0;
            L_1F5D460:
            return x0;
            L_1F5D46C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5D470 Offset: 0x1F5D470
        public static IEnumerable<UnitComponentHolder> GetDockedUnits(Unit unit)
        {
            if ((*(0x3B0AE1C) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F5D49C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE1C) = 1;
            L_1F5D49C:
            if (unit == 0) goto L_1F5D530;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F5D4BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F5D4BC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F5D524;
            }
            if (MEM64(unit + 0x88) == 0) {
                x0 = 0;
                goto L_1F5D530;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0x110);
                goto L_1F5D4F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(unit + 0x88) + 0x110);
            L_1F5D4F4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_1F5D524;
            }
            if (MEM64(unit + 0x88) == 0) {
                x0 = 0;
                goto L_1F5D530;
            }
            if (MEM64(MEM64(unit + 0x88) + 0x110) == 0) {
                x0 = 0;
                goto L_1F5D530;
            }
            x0 = MEM64(MEM64(MEM64(unit + 0x88) + 0x110) + 0x30);
            L_1F5D524:
            return x0;
            L_1F5D530:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5D5A0 Offset: 0x1F5D5A0
        public static string GetFriendlyName(Unit unit, bool shortName = False)
        {
            if ((*(0x3B0AE1D) & 1) != 0) {
                x0 = unit;
                x1 = shortName;
                x19 = unit;
                x20 = shortName;
                goto L_1F5D610;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Abandoned " /* string literal */);
            *(0x3B0AE1D) = 1;
            L_1F5D610:
            if (unit == 0) goto L_1F5D808;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if ((t1 - 1) > 7) {
                x0 = t1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F5D664;
            }
            goto (0x1f5d64c + MEM8(0x2b429e0[(t1 - 1)])); // indirect jump / switch
            L_1F5D664:
            if (x0 != 0x10) goto L_1F5D748;
            if (MEM64(unit + 0x78) == 0) {
                x0 = MEM64(unit + 0x78);
                goto L_1F5D808;
            }
            return Pixelfactor.IP.Engine.Asteroid.GetFriendlyName(MEM64(unit + 0x78)); // tail call
            L_1F5D748:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F5D758;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F5D758:
            return Pixelfactor.IP.Engine.UnitExtensions.GetDesignationOrClassAndSeries(unit, (shortName & 1)); // tail call
            L_1F5D808:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5D80C Offset: 0x1F5D80C
        public static string GetFriendlyNameForLocalFaction(Unit unit, bool shortName = False)
        {
            if ((*(0x3B0AE1E) & 1) != 0) {
                x1 = shortName;
                x19 = unit;
                x20 = shortName;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F5D854;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AE1E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F5D854:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F5D864;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F5D864:
            if (*(0x3B067FB) != 0) goto L_1F5D884;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F5D884:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F5D898;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F5D898:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F5D8EC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = t1;
                goto L_1F5D8CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = t1;
            L_1F5D8CC:
            return Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyNameForFaction(unit, x21, (shortName & 1), 0); // tail call
            L_1F5D8EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5D8F0 Offset: 0x1F5D8F0
        public static string GetFriendlyNameForFaction(Unit unit, Faction ourFaction, bool shortName = False, bool colourByHostility = False)
        {
            if ((*(0x3B0AE1F) & 1) != 0) {
                x0 = unit;
                x1 = ourFaction;
                x19 = unit;
                x2 = shortName;
                x20 = ourFaction;
                x21 = colourByHostility;
                x22 = shortName;
                x3 = colourByHostility;
                goto L_1F5D944;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            *(0x3B0AE1F) = 1;
            L_1F5D944:
            if (unit == 0) goto L_1F5DAC4;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 == 1) {
                x0 = t1;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F5D9F8;
            }
            if (t1 != 8) goto L_1F5DA68;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F5D97C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F5D97C:
            t2 = UnityEngine.Object.op_Inequality(ourFaction, 0);
            if ((t2 & 1) == 0) goto L_1F5DA68;
            if (ourFaction == 0) {
                x0 = t2;
                goto L_1F5DAC4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x23 = MEM64(ourFaction + 0xA0);
                goto L_1F5D9A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x23 = MEM64(ourFaction + 0xA0);
            L_1F5D9A8:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) goto L_1F5DA68;
            if (MEM64(ourFaction + 0xA0) == 0) {
                x0 = MEM64(ourFaction + 0xA0);
                goto L_1F5DAC4;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.HasWormholeBeenEntered(MEM64(ourFaction + 0xA0), MEM64(unit + 0xB8));
            if (MEM64(unit + 0xB8) == 0) {
                x0 = t4;
                goto L_1F5DAC4;
            }
            if ((t4 & 1) == 0) {
                x8 = MEM64(unit + 0xB8);
                goto L_1F5DAAC;
            }
            return Pixelfactor.IP.Engine.Wormhole.GetFriendlyName(MEM64(unit + 0xB8), (shortName & 1)); // tail call
            L_1F5D9F8:
            if (MEM64(unit + 0xE0) == 0) goto L_1F5DAC4;
            if (MEM32(MEM64(unit + 0xE0) + 0xA0) != 0) goto L_1F5DA68;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x23 = MEM64(unit + 0xA8);
                goto L_1F5DA1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x23 = MEM64(unit + 0xA8);
            L_1F5DA1C:
            t5 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t5 & 1) == 0) goto L_1F5DA68;
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) goto L_1F5DA48;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            L_1F5DA48:
            t6 = Pixelfactor.IP.UnitNamer.GetNameOfFactionlessUnit(unit);
            if ((colourByHostility & 1) != 0) goto L_1F5DA90;
            x0 = t6;
            L_1F5DA58:
            return x0;
            L_1F5DA68:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1F5DA80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F5DA80:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(unit, (shortName & 1));
            if ((colourByHostility & 1) == 0) {
                x0 = t7;
                goto L_1F5DA58;
            }
            L_1F5DA90:
            return Pixelfactor.IP.UnityRichTextHelper.ColorFromOpinion(t7, ourFaction, MEM64(unit + 0xA8)); // tail call
            L_1F5DAAC:
            return Pixelfactor.IP.Engine.Wormhole.GetUnexploredName(x8); // tail call
            L_1F5DAC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5DAC8 Offset: 0x1F5DAC8
        public static string GetFriendlyNameAndFactionShortName(Unit unit)
        {
            if ((*(0x3B0AE20) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F5DB14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("{0} ({1})" /* string literal */);
            *(0x3B0AE20) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F5DB14:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F5DB24;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F5DB24:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(unit, 0);
            if (unit == 0) {
                x0 = t1;
                goto L_1F5DBB0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(unit + 0xA8);
                goto L_1F5DB54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = MEM64(unit + 0xA8);
            L_1F5DB54:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F5DBA0;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_1F5DBB0;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(unit + 0xA8));
            return System.String.Format("{0} ({1})" /* string literal */, x20, t3); // tail call
            L_1F5DBA0:
            return x20;
            L_1F5DBB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5DBB4 Offset: 0x1F5DBB4
        public static bool RequiresRearm(Unit unit, float requiredEquipmentLoad)
        {
            if ((*(0x3B0AE21) & 1) != 0) {
                f8 = f0;
                x0 = unit;
                x1 = requiredEquipmentLoad;
                x19 = unit;
                goto L_1F5DBE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE21) = 1;
            f8 = f0;
            L_1F5DBE8:
            if (unit == 0) goto L_1F5DC88;
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F5DC18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_1F5DC18:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) != 0) goto L_1F5DC50;
            t3 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F5DC88;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_FreeSpace(t3);
            if (t4 >= 0) goto L_1F5DC58;
            L_1F5DC50:
            x0 = 0;
            goto L_1F5DC78;
            L_1F5DC58:
            t5 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F5DC88;
            }
            t6 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_EquipmentLoad01(t5);
            x0 = (t6 < 0 ? 1 : 0);
            L_1F5DC78:
            return x0;
            L_1F5DC88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5DC8C Offset: 0x1F5DC8C
        public static bool RequiresRepair(Unit unit, bool considerShields = True, bool considerComponents = True, float threshold = 1)
        {
            if ((*(0x3B0AE22) & 1) != 0) {
                f8 = f0;
                x0 = unit;
                x1 = considerShields;
                x19 = considerComponents;
                x2 = considerComponents;
                x20 = unit;
                x21 = considerShields;
                x3 = threshold;
                goto L_1F5DD00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentBase>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE22) = 1;
            f8 = f0;
            L_1F5DD00:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (unit == 0) goto L_1F5DE90;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(unit + 0x90);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F5DD28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(unit + 0x90);
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F5DD28:
            t1 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t1 & 1) == 0) goto L_1F5DE50;
            if (MEM64(unit + 0x90) == 0) {
                x0 = MEM64(unit + 0x90);
                goto L_1F5DE90;
            }
            t2 = Pixelfactor.IP.Engine.DestructableUnit.get_HealthNormalized(MEM64(unit + 0x90));
            if (t2 < 0) goto L_1F5DDDC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(unit + 0x88);
                goto L_1F5DD68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(unit + 0x88);
            L_1F5DD68:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_1F5DE50;
            if ((considerShields & 1) == 0) {
                x0 = t3;
                goto L_1F5DDE4;
            }
            if (MEM64(unit + 0x88) == 0) {
                x0 = t3;
                goto L_1F5DE90;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(unit + 0x88) + 0x158);
                goto L_1F5DD9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(unit + 0x88) + 0x158);
            L_1F5DD9C:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F5DDE4;
            }
            if (MEM64(unit + 0x88) == 0) {
                x0 = t4;
                goto L_1F5DE90;
            }
            if (MEM64(MEM64(unit + 0x88) + 0x158) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x158);
                goto L_1F5DE90;
            }
            t5 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetNormalizedShieldCharge(MEM64(MEM64(unit + 0x88) + 0x158));
            if (t5 < 0) {
                x0 = (t5 < 0 ? 1 : 0);
                goto L_1F5DE54;
            }
            if ((considerComponents & 1) != 0) {
                x0 = (t5 < 0 ? 1 : 0);
                goto L_1F5DDE8;
            }
            x0 = (t5 < 0 ? 1 : 0);
            goto L_1F5DE54;
            L_1F5DDDC:
            x0 = 1;
            goto L_1F5DE54;
            L_1F5DDE4:
            if ((considerComponents & 1) == 0) goto L_1F5DE50;
            L_1F5DDE8:
            if (MEM64(unit + 0x88) == 0) goto L_1F5DE90;
            if (MEM64(MEM64(unit + 0x88) + 0x190) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x190);
                goto L_1F5DE90;
            }
            t6 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0x190));
            x0 = t6;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentBase>.Dispose()));
            L_1F5DE1C:
            t7 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F5DE6C;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1F5DE94;
            }
            t8 = Pixelfactor.IP.Engine.UnitComponents.ComponentBase.get_HealthNormalized(0);
            if (t8 >= 0) goto L_1F5DE1C;
            x19 = 1;
            x20 = 7;
            goto L_1F5DE74;
            L_1F5DE50:
            x0 = 0;
            L_1F5DE54:
            return x0;
            L_1F5DE6C:
            x19 = 0;
            x20 = 2;
            L_1F5DE74:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F5DE80:
            x0 = ((x20 == 7 ? 1 : 0) & x19);
            goto L_1F5DE54;
            L_1F5DE90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F5DE94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F5DEA0;
            L_1F5DEA0:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F5DED4;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t9) != 0) {
                x20 = MEM64(t9);
                goto L_1F5DEDC;
            }
            x19 = 0;
            x20 = MEM64(t9);
            goto L_1F5DE80;
            L_1F5DED4:
            x20 = 0;
            goto L_1F5DEE8;
            L_1F5DEDC:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F5DEE8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F5DF00;
            _Unwind_Resume(x19);
            L_1F5DF00:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F5DF0C Offset: 0x1F5DF0C
        public static bool RequiresRepair(Unit unit, float hullConditionThreshold, float componentsConditionThreshold, float shieldConditionThreshold)
        {
            if ((*(0x3B0AE23) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = unit;
                x1 = hullConditionThreshold;
                x19 = unit;
                x2 = componentsConditionThreshold;
                x3 = shieldConditionThreshold;
                goto L_1F5DF4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE23) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_1F5DF4C:
            if (unit == 0) goto L_1F5DFF4;
            if (MEM64(unit + 0x90) == 0) {
                x0 = MEM64(unit + 0x90);
                goto L_1F5DFF4;
            }
            t1 = Pixelfactor.IP.Engine.DestructableUnit.get_HealthNormalized(MEM64(unit + 0x90));
            if (t1 < 0) goto L_1F5DF7C;
            t2 = Pixelfactor.IP.Engine.UnitComponentHolderExtensions.AnyComponentDamaged(MEM64(unit + 0x88), x1);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F5DF94;
            }
            L_1F5DF7C:
            x0 = 1;
            L_1F5DF80:
            return x0;
            L_1F5DF94:
            if (MEM64(unit + 0x88) == 0) goto L_1F5DFF4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0x158);
                goto L_1F5DFB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(unit + 0x88) + 0x158);
            L_1F5DFB8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F5DFEC;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t3;
                goto L_1F5DFF4;
            }
            if (MEM64(MEM64(unit + 0x88) + 0x158) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x158);
                goto L_1F5DFF4;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetNormalizedShieldCharge(MEM64(MEM64(unit + 0x88) + 0x158));
            if (t4 < 0) goto L_1F5DF7C;
            L_1F5DFEC:
            x0 = 0;
            goto L_1F5DF80;
            L_1F5DFF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5DFF8 Offset: 0x1F5DFF8
        public static int GetWeakestOfForwardShield(Unit unit, out float normalizedValue)
        {
            if ((*(0x3B0AE24) & 1) != 0) {
                x0 = unit;
                x1 = normalizedValue;
                x19 = normalizedValue;
                x20 = unit;
                goto L_1F5E03C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE24) = 1;
            L_1F5E03C:
            MEM32(normalizedValue) = 0x7f7fffff;
            if (unit == 0) goto L_1F5E130;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x88);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F5E064;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0x88);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F5E064:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F5E110;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_1F5E130;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0x158);
                goto L_1F5E094;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(unit + 0x88) + 0x158);
            L_1F5E094:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x21 = 0;
                goto L_1F5E118;
            }
            x21 = 0;
            x22 = -1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F5E0B8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1F5E0C8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1F5E0C8:
            t3 = Pixelfactor.IP.Engine.EngineASX.WrapShieldIndex(x22);
            if (x20 == 0) {
                x0 = t3;
                goto L_1F5E130;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetShieldPointNormalized(x20, t3);
            if (t4 >= 0) goto L_1F5E100;
            MEM32(normalizedValue) = t4;
            x21 = t3;
            L_1F5E100:
            if ((x22 + 1) != 2) {
                x22 = (x22 + 1);
                goto L_1F5E0B8;
            }
            goto L_1F5E118;
            L_1F5E110:
            MEM32(normalizedValue) = 0;
            x21 = 0;
            L_1F5E118:
            return x21;
            L_1F5E130:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5E134 Offset: 0x1F5E134
        public static float GetHighestShieldNormalized(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1F5E198;
            }
            if (MEM64(unit + 0x88) == 0) goto L_1F5E198;
            if (MEM64(MEM64(unit + 0x88) + 0x158) == 0) goto L_1F5E198;
            f8 = -0x800001;
            x19 = MEM64(MEM64(unit + 0x88) + 0x158);
            x20 = 0;
            L_1F5E160:
            t1 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetShieldPointNormalized(x19, x20);
            if ((x20 + 1) != 6) {
                f8 = (t1 > f8 ? t1 : f8);
                x20 = (x20 + 1);
                goto L_1F5E160;
            }
            return x0;
            L_1F5E198:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5E19C Offset: 0x1F5E19C
        public static float GetLowestShieldNormalized(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1F5E200;
            }
            if (MEM64(unit + 0x88) == 0) goto L_1F5E200;
            if (MEM64(MEM64(unit + 0x88) + 0x158) == 0) goto L_1F5E200;
            f8 = 0x7f7fffff;
            x19 = MEM64(MEM64(unit + 0x88) + 0x158);
            x20 = 0;
            L_1F5E1C8:
            t1 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetShieldPointNormalized(x19, x20);
            if ((x20 + 1) != 6) {
                f8 = (t1 < 0 ? t1 : f8);
                x20 = (x20 + 1);
                goto L_1F5E1C8;
            }
            return x0;
            L_1F5E200:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5E204 Offset: 0x1F5E204
        public static int GetStrongestShield(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1F5E284;
            }
            if (MEM64(unit + 0x88) == 0) goto L_1F5E284;
            if (MEM64(MEM64(unit + 0x88) + 0x158) == 0) goto L_1F5E284;
            f8 = -0x800001;
            x19 = MEM64(MEM64(unit + 0x88) + 0x158);
            x20 = 0;
            x21 = -1;
            L_1F5E234:
            t1 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetShieldPoints(x19, x20);
            if ((x20 + 1) != 6) {
                f8 = (((x21 < 0 ? 1 : 0) | (t1 > f8 ? 1 : 0)) != 0 ? t1 : f8);
                x20 = (x20 + 1);
                x21 = (((x21 < 0 ? 1 : 0) | (t1 > f8 ? 1 : 0)) != 0 ? x20 : x21);
                goto L_1F5E234;
            }
            return (((x21 < 0 ? 1 : 0) | (t1 > f8 ? 1 : 0)) != 0 ? x20 : x21);
            L_1F5E284:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5E288 Offset: 0x1F5E288
        public static int GetStrongestOfForwardShields(Unit unit, out float normalizedValue)
        {
            if ((*(0x3B0AE25) & 1) != 0) {
                x0 = unit;
                x1 = normalizedValue;
                x19 = normalizedValue;
                x20 = unit;
                goto L_1F5E2CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE25) = 1;
            L_1F5E2CC:
            MEM32(normalizedValue) = -0x800001;
            if (unit == 0) goto L_1F5E3C0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x88);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F5E2F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0x88);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F5E2F4:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F5E3A0;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_1F5E3C0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0x158);
                goto L_1F5E324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(unit + 0x88) + 0x158);
            L_1F5E324:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x21 = 0;
                goto L_1F5E3A8;
            }
            x21 = 0;
            x22 = -1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F5E348:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1F5E358;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1F5E358:
            t3 = Pixelfactor.IP.Engine.EngineASX.WrapShieldIndex(x22);
            if (x20 == 0) {
                x0 = t3;
                goto L_1F5E3C0;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetShieldPointNormalized(x20, t3);
            if (t4 <= MEM32(normalizedValue)) goto L_1F5E390;
            MEM32(normalizedValue) = t4;
            x21 = t3;
            L_1F5E390:
            if ((x22 + 1) != 2) {
                x22 = (x22 + 1);
                goto L_1F5E348;
            }
            goto L_1F5E3A8;
            L_1F5E3A0:
            MEM32(normalizedValue) = 0;
            x21 = 0;
            L_1F5E3A8:
            return x21;
            L_1F5E3C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5E3C4 Offset: 0x1F5E3C4
        public static float GetForwardShieldNormallized(Unit unit)
        {
            if ((*(0x3B0AE26) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F5E3F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE26) = 1;
            L_1F5E3F0:
            if (unit == 0) goto L_1F5E488;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F5E410;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F5E410:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F5E478;
            }
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_1F5E488;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0x158);
                goto L_1F5E440;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(unit + 0x88) + 0x158);
            L_1F5E440:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F5E478;
            }
            if (MEM64(unit + 0x88) == 0) {
                x0 = t2;
                goto L_1F5E488;
            }
            if (MEM64(MEM64(unit + 0x88) + 0x158) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x158);
                goto L_1F5E488;
            }
            return Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetShieldPointNormalized(MEM64(MEM64(unit + 0x88) + 0x158), 0); // tail call
            L_1F5E478:
            return x0;
            L_1F5E488:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5E48C Offset: 0x1F5E48C
        public static bool IsShip(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1F5E4AC;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            return (t1 == 1 ? 1 : 0);
            L_1F5E4AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5E4B0 Offset: 0x1F5E4B0
        public static bool IsNormalShip(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1F5E4F0;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 != 1) goto L_1F5E4E4;
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t1;
                goto L_1F5E4F0;
            }
            x0 = (MEM32(MEM64(unit + 0xE0) + 0xA0) == 0 ? 1 : 0);
            goto L_1F5E4E8;
            L_1F5E4E4:
            x0 = 0;
            L_1F5E4E8:
            return x0;
            L_1F5E4F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5E4F4 Offset: 0x1F5E4F4
        public static bool IsStation(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1F5E514;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            return (t1 == 2 ? 1 : 0);
            L_1F5E514:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5E518 Offset: 0x1F5E518
        public static bool IsTurret(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1F5E558;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 != 2) goto L_1F5E54C;
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t1;
                goto L_1F5E558;
            }
            x0 = (MEM32(MEM64(unit + 0xE0) + 0x38) == 0x40 ? 1 : 0);
            goto L_1F5E550;
            L_1F5E54C:
            x0 = 0;
            L_1F5E550:
            return x0;
            L_1F5E558:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5E55C Offset: 0x1F5E55C
        public static bool IsMinorStation(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1F5E5A8;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 != 2) goto L_1F5E59C;
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t1;
                goto L_1F5E5A8;
            }
            x0 = ((MEM32(MEM64(unit + 0xE0) + 0x38) == 0x100 ? 1 : 0) | (MEM32(MEM64(unit + 0xE0) + 0x38) == 0x40 ? 1 : 0));
            goto L_1F5E5A0;
            L_1F5E59C:
            x0 = 0;
            L_1F5E5A0:
            return x0;
            L_1F5E5A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4E808 Offset: 0x1F4E808
        public static bool IsMajorStation(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1F4E854;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 != 2) goto L_1F4E848;
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t1;
                goto L_1F4E854;
            }
            x0 = ((MEM32(MEM64(unit + 0xE0) + 0x38) != 0x100 ? 1 : 0) & (MEM32(MEM64(unit + 0xE0) + 0x38) != 0x40 ? 1 : 0));
            goto L_1F4E84C;
            L_1F4E848:
            x0 = 0;
            L_1F4E84C:
            return x0;
            L_1F4E854:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F4E858 Offset: 0x1F4E858
        public static bool IsStationOrShip(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1F4E890;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 == 1) {
                x0 = t1;
                goto L_1F4E888;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            x0 = (t2 == 2 ? 1 : 0);
            L_1F4E888:
            return x0;
            L_1F4E890:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5E5AC Offset: 0x1F5E5AC
        public static bool HasHangar(Unit unit)
        {
            if ((*(0x3B0AE27) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F5E5D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE27) = 1;
            L_1F5E5D8:
            if (unit == 0) goto L_1F5E650;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F5E5F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F5E5F8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F5E640;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_1F5E650;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(unit + 0x88) + 0x110);
                goto L_1F5E628;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(unit + 0x88) + 0x110);
            L_1F5E628:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1F5E640:
            return 0;
            L_1F5E650:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5E654 Offset: 0x1F5E654
        public static string CurrentSectorNameOrUnknown(Unit unit)
        {
            if ((*(0x3B0AE28) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F5E68C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("[Unknown]" /* string literal */);
            *(0x3B0AE28) = 1;
            L_1F5E68C:
            if (unit == 0) goto L_1F5E6E8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x20);
                goto L_1F5E6AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x20);
            L_1F5E6AC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F5E6D0;
            if (MEM64(unit + 0x20) == 0) {
                x0 = t1;
                goto L_1F5E6E8;
            }
            x8 = (MEM64(unit + 0x20) + 0xb0);
            goto L_1F5E6D8;
            L_1F5E6D0:
            x8 = &slot("[Unknown]" /* string literal */);
            L_1F5E6D8:
            return MEM64(x8);
            L_1F5E6E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5E6EC Offset: 0x1F5E6EC
        public static string GetSectorLocationText(Vector3 localSectorPosition)
        {
            if ((*(0x3B0AE29) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_1F5E730;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0AE29) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_1F5E730:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1F5E740;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1F5E740:
            return Pixelfactor.IP.Engine.TextFormattingHelper.FormatSectorPosition(0); // tail call
        }

        // RVA: 0x1F5E764 Offset: 0x1F5E764
        public static bool HasMiningLaser(Unit unit)
        {
            if ((*(0x3B0AE2A) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F5E7C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<TurretComponent>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE2A) = 1;
            L_1F5E7C4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (unit == 0) goto L_1F5E8D0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                goto L_1F5E7EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            L_1F5E7EC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F5E88C;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_1F5E8D0;
            }
            if (MEM64(MEM64(unit + 0x88) + 0x178) == 0) {
                x0 = MEM64(MEM64(unit + 0x88) + 0x178);
                goto L_1F5E8D0;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(unit + 0x88) + 0x178));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<TurretComponent>.MoveNext()));
            L_1F5E844:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F5E894;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_1F5E8C8;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(local_18) + 0x178))(local_18, MEM64(MEM64(local_18) + 0x180), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F5E8CC;
            }
            if (MEM64(t4 + 0x38) == 0) {
                x0 = t4;
                goto L_1F5E8C4;
            }
            if (MEM32(MEM64(t4 + 0x38) + 0x20) != 11) {
                x0 = t4;
                goto L_1F5E844;
            }
            x0 = t4;
            x20 = 1;
            x21 = 5;
            goto L_1F5E89C;
            L_1F5E88C:
            x0 = 0;
            goto L_1F5E8B4;
            L_1F5E894:
            x20 = 0;
            x21 = 2;
            L_1F5E89C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F5E8A8:
            x0 = ((x21 == 5 ? 1 : 0) & x20);
            L_1F5E8B4:
            return x0;
            L_1F5E8C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F5E8C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F5E8CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F5E8D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F5E8E4;
            L_1F5E8E4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F5E920;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_1F5E928;
            }
            x20 = MEM64(t5);
            x21 = 0;
            goto L_1F5E8A8;
            L_1F5E920:
            x20 = 0;
            goto L_1F5E934;
            L_1F5E928:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F5E934:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F5E954;
            _Unwind_Resume(x19);
            L_1F5E954:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F5E960 Offset: 0x1F5E960
        public static bool HasTractorBeam(Unit unit)
        {
            if ((*(0x3B0AE2B) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F5E98C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE2B) = 1;
            L_1F5E98C:
            if (unit == 0) goto L_1F5EA04;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F5E9AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F5E9AC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F5E9F4;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_1F5EA04;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(unit + 0x88) + 0x160);
                goto L_1F5E9DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(unit + 0x88) + 0x160);
            L_1F5E9DC:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1F5E9F4:
            return 0;
            L_1F5EA04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5EA08 Offset: 0x1F5EA08
        public static bool HasSameRootUnitAsPlayer(Unit unit)
        {
            if ((*(0x3B0AE2C) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F5EA48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AE2C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F5EA48:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F5EA58;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F5EA58:
            if (*(0x3B067FB) != 0) goto L_1F5EA78;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F5EA78:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F5EA8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F5EA8C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F5EAD4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F5EAC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = t1;
            L_1F5EAC0:
            return Pixelfactor.IP.Engine.UnitExtensions.HasSameRootUnitAs(unit, x20); // tail call
            L_1F5EAD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5EAD8 Offset: 0x1F5EAD8
        public static bool HasSameRootUnitAs(Unit unit, Unit otherUnit)
        {
            if ((*(0x3B0AE2D) & 1) != 0) {
                x1 = otherUnit;
                x19 = otherUnit;
                x20 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F5EB14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE2D) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F5EB14:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F5EB24;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F5EB24:
            t1 = UnityEngine.Object.op_Inequality(otherUnit, 0);
            if ((t1 & 1) == 0) goto L_1F5EB90;
            if (unit == 0) {
                x0 = t1;
                goto L_1F5EBA4;
            }
            t2 = Pixelfactor.IP.Engine.Unit.GetRootUnit(unit);
            if (otherUnit == 0) {
                x0 = t2;
                goto L_1F5EBA4;
            }
            t3 = Pixelfactor.IP.Engine.Unit.GetRootUnit(otherUnit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t3;
                x20 = t2;
                goto L_1F5EB74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t3;
            x20 = t2;
            L_1F5EB74:
            return UnityEngine.Object.op_Equality(x20, x19); // tail call
            L_1F5EB90:
            return 0;
            L_1F5EBA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F50704 Offset: 0x1F50704
        public static Quaternion GetUndockRotation(Unit dockUnit, Unit undockingUnit)
        {
            if ((*(0x3B0AE2E) & 1) != 0) {
                x0 = dockUnit;
                x1 = undockingUnit;
                x19 = undockingUnit;
                goto L_1F50730;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE2E) = 1;
            L_1F50730:
            if (undockingUnit == 0) goto L_1F507D0;
            if (MEM64(undockingUnit + 0x88) == 0) goto L_1F507D0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(MEM64(undockingUnit + 0x88) + 0xF0);
                goto L_1F50758;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(MEM64(undockingUnit + 0x88) + 0xF0);
            L_1F50758:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F5078C;
            }
            if (x19 == 0) {
                x0 = t1;
                goto L_1F507D0;
            }
            t2 = UnityEngine.Component.get_transform(x19);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F507D0;
            }
            t3 = UnityEngine.Transform.get_rotation(t2);
            x0 = t3;
            goto L_1F507C4;
            L_1F5078C:
            if (*(0x3B06670) != 0) goto L_1F507AC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            *(0x3B06670) = 1;
            L_1F507AC:
            L_1F507C4:
            return x0;
            L_1F507D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F56898 Offset: 0x1F56898
        public static UnitHangar GetHangar(Unit unit)
        {
            if ((*(0x3B0AE2F) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F568CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE2F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F568CC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F568DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F568DC:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F56938;
            }
            if (unit == 0) {
                x0 = 0;
                goto L_1F56944;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                goto L_1F56910;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(unit + 0x88);
            L_1F56910:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_1F56938;
            }
            if (MEM64(unit + 0x88) == 0) {
                x0 = 0;
                goto L_1F56944;
            }
            x0 = MEM64(MEM64(unit + 0x88) + 0x110);
            L_1F56938:
            return x0;
            L_1F56944:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F507D4 Offset: 0x1F507D4
        public static Vector3 GetUndockSectorPosition(Unit dockUnit, Unit undockingUnit, float undockedUnitRadius, float distanceMultiplier = 1)
        {
            if ((*(0x3B0AE30) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x0 = dockUnit;
                x1 = undockingUnit;
                x19 = dockUnit;
                x2 = undockedUnitRadius;
                x20 = undockingUnit;
                x3 = distanceMultiplier;
                goto L_1F50828;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE30) = 1;
            f8 = f1;
            f9 = f0;
            L_1F50828:
            if (*(0x3B0666F) != 0) goto L_1F50848;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F50848:
            if (undockingUnit == 0) goto L_1F50A68;
            if (MEM64(undockingUnit + 0x88) == 0) goto L_1F50A68;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(undockingUnit + 0x88) + 0xF0);
                goto L_1F50870;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(undockingUnit + 0x88) + 0xF0);
            L_1F50870:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F5095C;
            }
            if (x20 == 0) {
                x0 = t1;
                goto L_1F50A68;
            }
            t2 = UnityEngine.Component.get_transform(x20);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F50A68;
            }
            UnityEngine.Transform.get_position(t2);
            t3 = UnityEngine.Component.get_transform(x20);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F50A68;
            }
            UnityEngine.Transform.get_forward(t3);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f0;
                f11 = f1;
                f12 = f2;
                f13 = f0;
                f14 = f1;
                f15 = f2;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F508E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f0;
            f11 = f1;
            f12 = f2;
            f13 = f0;
            f14 = f1;
            f15 = f2;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F508E8:
            if (*(0x3B07B16) != 0) goto L_1F50908;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F50908:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F5091C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F5091C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F50A68;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F50A68;
            if (dockUnit == 0) goto L_1F50A68;
            goto L_1F50A40;
            L_1F5095C:
            if (dockUnit == 0) goto L_1F50A68;
            if (MEM64(dockUnit + 0xE0) == 0) {
                x0 = MEM64(dockUnit + 0xE0);
                goto L_1F50A68;
            }
            t4 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(dockUnit + 0xE0));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f10 = t4;
                goto L_1F50984;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f10 = t4;
            L_1F50984:
            if (*(0x3B07B16) != 0) goto L_1F509A4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F509A4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F509B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F509B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F50A68;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1F50A68;
            t5 = UnityEngine.Component.get_transform(dockUnit);
            if (*(0x3B0666E) != 0) {
                f11 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x548);
                x0 = t5;
                x20 = t5;
                goto L_1F50A00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            f11 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x548);
            x20 = t5;
            L_1F50A00:
            if (x20 == 0) goto L_1F50A68;
            UnityEngine.Transform.TransformPoint(x20, 0);
            L_1F50A40:
            if (MEM64(dockUnit + 0x20) == 0) {
                x0 = MEM64(dockUnit + 0x20);
                goto L_1F50A68;
            }
            return Pixelfactor.IP.Engine.Sector.ToLocalPosition(MEM64(dockUnit + 0x20), 0); // tail call
            L_1F50A68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F50568 Offset: 0x1F50568
        public static Vector3 GetSafeUndockSectorPosition(Unit dockUnit, Unit undockingUnit, float distanceMultiplier = 1)
        {
            if ((*(0x3B0AE31) & 1) != 0) {
                f9 = f0;
                x1 = undockingUnit;
                x19 = dockUnit;
                x2 = distanceMultiplier;
                x20 = undockingUnit;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F505D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AE31) = 1;
            f9 = f0;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F505D4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F505E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F505E4:
            t1 = UnityEngine.Object.op_Inequality(undockingUnit, 0);
            if ((t1 & 1) == 0) {
                f8 = 0;
                goto L_1F50614;
            }
            if (undockingUnit == 0) {
                x0 = t1;
                goto L_1F50700;
            }
            if (MEM64(undockingUnit + 0xE0) == 0) {
                x0 = MEM64(undockingUnit + 0xE0);
                goto L_1F50700;
            }
            t2 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(undockingUnit + 0xE0));
            f8 = t2;
            L_1F50614:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1F5062C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F5062C:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetUndockSectorPosition(dockUnit, undockingUnit, x2, x3);
            if (dockUnit == 0) {
                x0 = t3;
                goto L_1F50700;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f1;
                f11 = f2;
                f9 = f0;
                x19 = MEM64(dockUnit + 0x20);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F5066C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f1;
            f11 = f2;
            f9 = f0;
            x19 = MEM64(dockUnit + 0x20);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F5066C:
            if (*(0x3B07B16) != 0) goto L_1F5068C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F5068C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F506A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F506A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F50700;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                x20 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
                goto L_1F506C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            x20 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
            L_1F506C8:
            return Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(x19, x20, 4, 0, x4); // tail call
            L_1F50700:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5EBA8 Offset: 0x1F5EBA8
        public static bool IsPlayerCustomPathTarget(Unit unit)
        {
            if ((*(0x3B0AE32) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F5EBEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE32) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F5EBEC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F5EBFC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F5EBFC:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1F5EC1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1F5EC1C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F5EC30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F5EC30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F5ED10;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F5EC58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F5EC58:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F5ECFC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F5EC7C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F5EC7C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1F5EC98;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1F5EC98:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F5ECAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F5ECAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F5ED10;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_1F5ED10;
            }
            t2 = Pixelfactor.IP.Engine.GamePlayer.get_CustomUnitWaypoint(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F5ECE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t2;
            L_1F5ECE0:
            return UnityEngine.Object.op_Equality(x20, unit); // tail call
            L_1F5ECFC:
            return 0;
            L_1F5ED10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5ED14 Offset: 0x1F5ED14
        public static bool IsPlayerMissionPathTarget(Unit unit)
        {
            if ((*(0x3B0AE33) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F5ED9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypointPath>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE33) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F5ED9C:
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_40 = f0;
            local_48 = f0;
            local_30 = f0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F5EDC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F5EDC0:
            t1 = UnityEngine.Object.op_Equality(unit, 0);
            if ((t1 & 1) != 0) goto L_1F5EF38;
            if (unit == 0) {
                x0 = t1;
                goto L_1F5EF7C;
            }
            if (MEM8(unit + 0x30) == 0) goto L_1F5EF38;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F5EDF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F5EDF8:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1F5EE18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1F5EE18:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F5EE2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F5EE2C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F5EF7C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_1F5EE4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
            L_1F5EE4C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F5EF38;
            if (x20 == 0) {
                x0 = t2;
                goto L_1F5EF7C;
            }
            t3 = Pixelfactor.IP.Engine.GamePlayer.get_WaypointController(x20);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F5EF7C;
            }
            if (MEM64(t3 + 0x30) == 0) {
                x0 = MEM64(t3 + 0x30);
                goto L_1F5EF7C;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(t3 + 0x30));
            local_60 = local_8;
            local_70 = local_18;
            x0 = t4;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.MoveNext()));
            x24 = &slot(methodof(System.Nullable<PlayerWaypoint>.get_Value()));
            L_1F5EEB8:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F5EF54;
            }
            if (x20 == 0) {
                x0 = t5;
                goto L_1F5EF78;
            }
            t6 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_HasValidPath(x20);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F5EEB8;
            }
            local_40 = MEM64(x20 + 0x38);
            local_48 = MEM64(x20 + 0x48);
            local_30 = MEM64(x20 + 0x28);
            System.Nullable<PlayerWaypoint>.get_Value((sp + 0x30));
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F5EF18;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F5EF18:
            t7 = UnityEngine.Object.op_Equality(x20, unit);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F5EEB8;
            }
            x0 = t7;
            x19 = 1;
            x20 = 7;
            goto L_1F5EF5C;
            L_1F5EF38:
            x0 = 0;
            L_1F5EF3C:
            return x0;
            L_1F5EF54:
            x19 = 0;
            x20 = 4;
            L_1F5EF5C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            L_1F5EF68:
            x0 = ((x20 == 7 ? 1 : 0) & x19);
            goto L_1F5EF3C;
            L_1F5EF78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F5EF7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F5EF94;
            L_1F5EF94:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F5EFC8;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t8) != 0) {
                x20 = MEM64(t8);
                goto L_1F5EFD0;
            }
            x19 = 0;
            x20 = MEM64(t8);
            goto L_1F5EF68;
            L_1F5EFC8:
            x20 = 0;
            goto L_1F5EFDC;
            L_1F5EFD0:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F5EFDC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (x20 != 0) goto L_1F5EFF4;
            _Unwind_Resume(x19);
            L_1F5EFF4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F5F000 Offset: 0x1F5F000
        public static bool IsPlayerMissionPathTargetOrFirstWaypoint(Unit unit)
        {
            if ((*(0x3B0AE34) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F5F038;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitWaypoint>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AE34) = 1;
            L_1F5F038:
            if (unit == 0) goto L_1F5F0DC;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 != 0x800) goto L_1F5F080;
            t2 = UnityEngine.Component.GetComponent<object>(unit);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F5F0DC;
            }
            if (MEM64(t2 + 0x20) == 0) goto L_1F5F0CC;
            x0 = (MEM8(MEM64(t2 + 0x20) + 0x74) == 0 ? 1 : 0);
            goto L_1F5F0D0;
            L_1F5F080:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F5F098;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F5F098:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.IsPlayerMissionPathTarget(unit);
            if ((t3 & 1) == 0) goto L_1F5F0AC;
            x0 = 1;
            goto L_1F5F0D0;
            L_1F5F0AC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F5F0BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F5F0BC:
            return Pixelfactor.IP.Engine.UnitExtensions.IsPlayerFirstMissionWaypoint(unit); // tail call
            L_1F5F0CC:
            x0 = 0;
            L_1F5F0D0:
            return x0;
            L_1F5F0DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5F36C Offset: 0x1F5F36C
        public static bool IsPlayerCustomPathMarker(Unit unit)
        {
            if ((*(0x3B0AE35) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F5F398;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitWaypoint>()));
            *(0x3B0AE35) = 1;
            L_1F5F398:
            if (unit == 0) goto L_1F5F3F0;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 != 0x800) goto L_1F5F3E0;
            t2 = UnityEngine.Component.GetComponent<object>(unit);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F5F3F0;
            }
            if (MEM64(t2 + 0x20) == 0) goto L_1F5F3E0;
            x0 = (MEM8(MEM64(t2 + 0x20) + 0x74) != 0 ? 1 : 0);
            goto L_1F5F3E4;
            L_1F5F3E0:
            x0 = 0;
            L_1F5F3E4:
            return x0;
            L_1F5F3F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5F3F4 Offset: 0x1F5F3F4
        public static bool IsPlayerCustomPathTargetOrFirstWaypointOrPathMarker(Unit unit)
        {
            if ((*(0x3B0AE36) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F5F428;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AE36) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F5F428:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F5F438;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F5F438:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.IsPlayerCustomPathMarker(unit);
            if ((t1 & 1) != 0) goto L_1F5F460;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F5F454;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F5F454:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.IsPlayerCustomPathTarget(unit);
            if ((t2 & 1) == 0) goto L_1F5F470;
            L_1F5F460:
            return 1;
            L_1F5F470:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F5F480;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F5F480:
        }

        // RVA: 0x1F5F490 Offset: 0x1F5F490
        public static bool IsPlayerFirstCustomWaypoint(Unit unit)
        {
            if ((*(0x3B0AE37) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F5F4D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE37) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F5F4D4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F5F4E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F5F4E4:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1F5F504;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1F5F504:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F5F518;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F5F518:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F5F5DC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_1F5F540;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
            L_1F5F540:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F5F5C8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F5F564;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F5F564:
            if (MEM8(x22 + 0x7FB) != 0) goto L_1F5F580;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_1F5F580:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F5F594;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F5F594:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F5F5DC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x658) == 0) goto L_1F5F5DC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x658) + 0x18) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x658) + 0x18);
                goto L_1F5F5DC;
            }
            return Pixelfactor.IP.Engine.PlayerWaypointPath.IsFirstNavpoint(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x658) + 0x18), unit); // tail call
            L_1F5F5C8:
            return 0;
            L_1F5F5DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5F0E0 Offset: 0x1F5F0E0
        public static bool IsPlayerFirstMissionWaypoint(Unit unit)
        {
            if ((*(0x3B0AE38) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F5F164;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypointPath>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE38) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F5F164:
            local_70 = 0;
            local_78 = 0;
            local_68 = 0;
            local_40 = f0;
            local_48 = f0;
            local_30 = f0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F5F188;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F5F188:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1F5F1A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1F5F1A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F5F1BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F5F1BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F5F2EC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_1F5F1E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
            L_1F5F1E4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F5F2AC;
            if (x20 == 0) {
                x0 = t1;
                goto L_1F5F2EC;
            }
            t2 = Pixelfactor.IP.Engine.GamePlayer.get_WaypointController(x20);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F5F2EC;
            }
            if (MEM64(t2 + 0x30) == 0) {
                x0 = MEM64(t2 + 0x30);
                goto L_1F5F2EC;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(t2 + 0x30));
            x0 = t3;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.MoveNext()));
            x23 = &slot(methodof(System.Nullable<PlayerWaypoint>.get_Value()));
            L_1F5F240:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x68));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1F5F2B4;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_1F5F2E8;
            }
            t5 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_HasValidPath(x20);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F5F240;
            }
            local_40 = MEM64(x20 + 0x38);
            local_48 = MEM64(x20 + 0x48);
            local_30 = MEM64(x20 + 0x28);
            System.Nullable<PlayerWaypoint>.get_Value((sp + 0x30));
            t6 = Pixelfactor.IP.Engine.PlayerWaypointPath.IsFirstNavpoint(x20, unit);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F5F240;
            }
            x0 = t6;
            x19 = 1;
            x20 = 5;
            goto L_1F5F2BC;
            L_1F5F2AC:
            x0 = 0;
            goto L_1F5F2D4;
            L_1F5F2B4:
            x19 = 0;
            x20 = 2;
            L_1F5F2BC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x68));
            L_1F5F2C8:
            x0 = ((x20 == 5 ? 1 : 0) & x19);
            L_1F5F2D4:
            return x0;
            L_1F5F2E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F5F2EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F5F300;
            L_1F5F300:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F5F334;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x68));
            if (MEM64(t7) != 0) {
                x20 = MEM64(t7);
                goto L_1F5F33C;
            }
            x19 = 0;
            x20 = MEM64(t7);
            goto L_1F5F2C8;
            L_1F5F334:
            x20 = 0;
            goto L_1F5F348;
            L_1F5F33C:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_1F5F348:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x68));
            if (x20 != 0) goto L_1F5F360;
            _Unwind_Resume(x19);
            L_1F5F360:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F5F5E0 Offset: 0x1F5F5E0
        public static void ClearZAndXRotation(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1F5F654;
            }
            t1 = UnityEngine.Component.get_transform(unit);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F5F654;
            }
            UnityEngine.Transform.get_forward(t1);
            t2 = Pixelfactor.IP.Engine.Unit.GetYBearing(0);
            t3 = UnityEngine.Component.get_transform(unit);
            t4 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (t3 == 0) {
                x0 = t4;
                goto L_1F5F654;
            }
            UnityEngine.Transform.set_localRotation(t3, 0); // tail call
            return;
            L_1F5F654:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5F658 Offset: 0x1F5F658
        public static void ClearXRotation(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1F5F6D4;
            }
            t1 = UnityEngine.Component.get_transform(unit);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F5F6D4;
            }
            UnityEngine.Transform.get_localRotation(t1);
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            UnityEngine.Quaternion.Internal_MakePositive(0);
            t2 = UnityEngine.Component.get_transform(unit);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F5F6D4;
            }
            UnityEngine.Transform.set_localEulerAngles(t2, 0); // tail call
            return;
            L_1F5F6D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5F6D8 Offset: 0x1F5F6D8
        public static bool IsSellerOfUnitClass(Unit unit, UnitClass unitClass)
        {
            if ((*(0x3B0AE39) & 1) != 0) {
                x0 = unit;
                x1 = unitClass;
                x19 = unitClass;
                x20 = unit;
                goto L_1F5F708;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE39) = 1;
            L_1F5F708:
            if (unit == 0) goto L_1F5F778;
            t1 = Pixelfactor.IP.Engine.Unit.get_ShipTrader(unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F5F738;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_1F5F738:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F5F768;
            if (x20 == 0) {
                x0 = t2;
                goto L_1F5F778;
            }
            return Pixelfactor.IP.Engine.UnitShipTrader.Sells(x20, unitClass); // tail call
            L_1F5F768:
            return 0;
            L_1F5F778:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5F77C Offset: 0x1F5F77C
        public static bool IsAbandonedShip(Unit unit)
        {
            if ((*(0x3B0AE3A) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F5F7A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE3A) = 1;
            L_1F5F7A8:
            if (unit == 0) goto L_1F5F834;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 != 1) goto L_1F5F824;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0xA8);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F5F7DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0xA8);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F5F7DC:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F5F824;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t2;
                goto L_1F5F834;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(unit + 0x88) + 0x140);
                goto L_1F5F80C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(unit + 0x88) + 0x140);
            L_1F5F80C:
            return UnityEngine.Object.op_Equality(x19, 0); // tail call
            L_1F5F824:
            return 0;
            L_1F5F834:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5C3E0 Offset: 0x1F5C3E0
        public static Fleet GetFleet(Unit unit)
        {
            if ((*(0x3B0AE3B) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F5C40C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE3B) = 1;
            L_1F5C40C:
            if (unit == 0) goto L_1F5C478;
            t1 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F5C43C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_1F5C43C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_1F5C46C;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(unit);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F5C478;
            }
            x0 = MEM64(t3 + 0x98);
            L_1F5C46C:
            return x0;
            L_1F5C478:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5F838 Offset: 0x1F5F838
        public static Person GetPilot(Unit unit)
        {
            if ((*(0x3B0AE3C) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F5F864;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE3C) = 1;
            L_1F5F864:
            if (unit == 0) goto L_1F5F8B8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                goto L_1F5F884;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            L_1F5F884:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F5F8AC;
            }
            if (MEM64(unit + 0x88) == 0) {
                x0 = 0;
                goto L_1F5F8B8;
            }
            x0 = MEM64(MEM64(unit + 0x88) + 0x140);
            L_1F5F8AC:
            return x0;
            L_1F5F8B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5F8BC Offset: 0x1F5F8BC
        public static bool IsInCombat(Unit unit)
        {
            if ((*(0x3B0AE3D) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F5F8E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE3D) = 1;
            L_1F5F8E8:
            if (unit == 0) goto L_1F5F95C;
            t1 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F5F918;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_1F5F918:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F5F94C;
            t3 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(unit);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F5F95C;
            }
            return Pixelfactor.IP.Engine.NpcPilot.get_IsInCombat(t3); // tail call
            L_1F5F94C:
            return 0;
            L_1F5F95C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5F960 Offset: 0x1F5F960
        public static void MoveNearTo(Unit unit, Unit otherUnit)
        {
            if ((*(0x3B0AE3E) & 1) != 0) {
                x0 = unit;
                x1 = otherUnit;
                x19 = otherUnit;
                x20 = unit;
                goto L_1F5F9BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Units are not in the same sector" /* string literal */);
            *(0x3B0AE3E) = 1;
            L_1F5F9BC:
            if (unit == 0) goto L_1F5FAE8;
            if (otherUnit == 0) goto L_1F5FAE8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x20);
                x22 = MEM64(otherUnit + 0x20);
                goto L_1F5F9E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0x20);
            x22 = MEM64(otherUnit + 0x20);
            L_1F5F9E4:
            t1 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t1 & 1) == 0) goto L_1F5FA28;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = &slot("Units are not in the same sector" /* string literal */);
                goto L_1F5FA18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = &slot("Units are not in the same sector" /* string literal */);
            L_1F5FA18:
            UnityEngine.Debug.LogWarning(MEM64(x21), unit);
            L_1F5FA28:
            t2 = UnityEngine.Component.get_transform(unit);
            t3 = UnityEngine.Component.get_transform(otherUnit);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F5FAE8;
            }
            UnityEngine.Transform.get_localPosition(t3);
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            if (MEM64(unit + 0xE0) == 0) {
                x0 = MEM64(unit + 0xE0);
                goto L_1F5FAE8;
            }
            t4 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(unit + 0xE0));
            if (MEM64(otherUnit + 0xE0) == 0) {
                x0 = MEM64(otherUnit + 0xE0);
                goto L_1F5FAE8;
            }
            t5 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(otherUnit + 0xE0));
            if (t2 == 0) goto L_1F5FAE8;
            UnityEngine.Transform.set_localPosition(t2, 0); // tail call
            return;
            L_1F5FAE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5FAEC Offset: 0x1F5FAEC
        public static void LookAt(Unit unit, Unit otherUnit)
        {
            if (otherUnit == 0) {
                x0 = unit;
                x1 = otherUnit;
                goto L_1F5FC74;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(otherUnit) + 0x1B8))(otherUnit, MEM64(MEM64(otherUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (unit == 0) {
                x0 = t1;
                goto L_1F5FC74;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t3 = UnityEngine.Component.get_transform(unit);
            if (*(0x3B0670F) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                x19 = t3;
                goto L_1F5FB78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            x19 = t3;
            L_1F5FB78:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f10 - f13);
                f8 = (f8 - f11);
                f9 = (f9 - f12);
                goto L_1F5FB9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f10 - f13);
            f8 = (f8 - f11);
            f9 = (f9 - f12);
            L_1F5FB9C:
            if (sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))) <= *(0x2ADDC54)) {
                x20 = &slot(typeof(UnityEngine.Vector3));
                goto L_1F5FBDC;
            }
            f10 = (f10 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            f8 = (f8 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            f9 = (f9 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            x20 = &slot(typeof(UnityEngine.Vector3));
            goto L_1F5FC0C;
            L_1F5FBDC:
            if (*(0x3B0666F) != 0) goto L_1F5FBFC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F5FBFC:
            f10 = MEM32(MEM64(MEM64(x20) + 0xB8) + 0x8);
            f8 = MEM32(MEM64(MEM64(x20) + 0xB8));
            f9 = MEM32(MEM64(MEM64(x20) + 0xB8) + 0x4);
            L_1F5FC0C:
            if (*(0x3B06671) != 0) goto L_1F5FC2C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B06671) = 1;
            L_1F5FC2C:
            t4 = UnityEngine.Quaternion.LookRotation(0, x1);
            if (x19 == 0) {
                x0 = t4;
                goto L_1F5FC74;
            }
            UnityEngine.Transform.set_localRotation(x19, 0); // tail call
            return;
            L_1F5FC74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5FC78 Offset: 0x1F5FC78
        public static Vector3 GetRandomSectorPositionWithinRadius(Unit unit, float radiusMultiplier = 0.9)
        {
            if (unit == 0) {
                x0 = unit;
                x1 = radiusMultiplier;
                goto L_1F5FCE8;
            }
            t1 = UnityEngine.Random.Range(0, radiusMultiplier);
            t2 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t3 = Pixelfactor.IP.Geometry.RandomXZUnitVector();
            return t3;
            L_1F5FCE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5FCEC Offset: 0x1F5FCEC
        public static bool IsHostileTo(Unit unit, Fleet fleet)
        {
            if ((*(0x3B0AE3F) & 1) != 0) {
                x0 = unit;
                x1 = fleet;
                x19 = fleet;
                x20 = unit;
                goto L_1F5FD20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE3F) = 1;
            L_1F5FD20:
            if (unit == 0) goto L_1F5FDB4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F5FD40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0xA8);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F5FD40:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F5FDA0;
            if (fleet == 0) {
                x0 = t1;
                goto L_1F5FDB4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(fleet + 0x148);
                goto L_1F5FD6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(fleet + 0x148);
            L_1F5FD6C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F5FDA0;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_1F5FDB4;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(unit + 0xA8), MEM64(fleet + 0x148)); // tail call
            L_1F5FDA0:
            return 0;
            L_1F5FDB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5FDB8 Offset: 0x1F5FDB8
        public static Faction GetFactionControllingSector(Unit unit)
        {
            if ((*(0x3B0AE40) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F5FDE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE40) = 1;
            L_1F5FDE4:
            if (unit == 0) goto L_1F5FE38;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x20);
                goto L_1F5FE04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x20);
            L_1F5FE04:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F5FE2C;
            }
            if (MEM64(unit + 0x20) == 0) {
                x0 = 0;
                goto L_1F5FE38;
            }
            x0 = MEM64(MEM64(unit + 0x20) + 0x110);
            L_1F5FE2C:
            return x0;
            L_1F5FE38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5FE3C Offset: 0x1F5FE3C
        public static bool HasAnyCargo(Unit unit)
        {
            if ((*(0x3B0AE41) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F5FE68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE41) = 1;
            L_1F5FE68:
            if (unit == 0) goto L_1F5FED8;
            t1 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F5FE98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            L_1F5FE98:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F5FEC4;
            }
            if (x19 == 0) {
                x0 = t2;
                goto L_1F5FED8;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_IsEmpty(x19);
            x0 = t3;
            x8 = (t3 ^ 1);
            goto L_1F5FEC8;
            L_1F5FEC4:
            x8 = 0;
            L_1F5FEC8:
            return (x8 & 1);
            L_1F5FED8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5FEDC Offset: 0x1F5FEDC
        public static bool IsMajorBanditStation(Unit unit)
        {
            if ((*(0x3B0AE42) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F5FF1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AE42) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F5FF1C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F5FF2C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F5FF2C:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.IsMajorStation(unit);
            if ((t1 & 1) == 0) goto L_1F5FF84;
            if (unit == 0) {
                x0 = t1;
                goto L_1F5FF94;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0xA8);
                goto L_1F5FF58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0xA8);
            L_1F5FF58:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F5FF84;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = t2;
                goto L_1F5FF94;
            }
            x0 = (MEM32(MEM64(unit + 0xA8) + 0x1B4) == 0x40 ? 1 : 0);
            goto L_1F5FF88;
            L_1F5FF84:
            x0 = 0;
            L_1F5FF88:
            return x0;
            L_1F5FF94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F5FF98 Offset: 0x1F5FF98
        public static bool IsEquipmentTrader(Unit unit)
        {
            if ((*(0x3B0AE43) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F5FFC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE43) = 1;
            L_1F5FFC4:
            if (unit == 0) goto L_1F60060;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F5FFE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F5FFE4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F60050;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_1F60060;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(unit + 0x88) + 0x198);
                goto L_1F60014;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(unit + 0x88) + 0x198);
            L_1F60014:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F60050;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t2;
                goto L_1F60060;
            }
            if (MEM64(MEM64(unit + 0x88) + 0x198) == 0) {
                x0 = t2;
                goto L_1F60060;
            }
            if (MEM64(MEM64(MEM64(unit + 0x88) + 0x198) + 0x28) == 0) {
                x0 = t2;
                goto L_1F60060;
            }
            x0 = (MEM8(MEM64(MEM64(MEM64(unit + 0x88) + 0x198) + 0x28) + 0x18) != 0 ? 1 : 0);
            goto L_1F60054;
            L_1F60050:
            x0 = 0;
            L_1F60054:
            return x0;
            L_1F60060:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F60064 Offset: 0x1F60064
        public static bool CouldBeDismantled(Unit unit)
        {
            if ((*(0x3B0AE44) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F6009C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AE44) = 1;
            L_1F6009C:
            if (unit == 0) goto L_1F60108;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                goto L_1F600BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            L_1F600BC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F600F8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_1F600E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F600E8:
            return Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(unit); // tail call
            L_1F600F8:
            return 0;
            L_1F60108:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6010C Offset: 0x1F6010C
        public static bool CouldBeSelfDestructed(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_1F60140;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if ((t1 - 1) < 2) goto L_1F60134;
            x0 = (t1 == 4 ? 1 : 0);
            goto L_1F60138;
            L_1F60134:
            x0 = 1;
            L_1F60138:
            return x0;
            L_1F60140:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F60144 Offset: 0x1F60144
        public static bool CanDismantleNow(Unit unit, Faction faction)
        {
            if ((*(0x3B0AE45) & 1) != 0) {
                x1 = faction;
                x19 = unit;
                x20 = faction;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F6018C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AE45) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F6018C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F6019C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F6019C:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.CouldBeDismantled(unit);
            if ((t1 & 1) == 0) goto L_1F601DC;
            if (unit == 0) {
                x0 = t1;
                goto L_1F60208;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                goto L_1F601C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0xA8);
            L_1F601C8:
            t2 = UnityEngine.Object.op_Inequality(x21, faction);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F601E4;
            }
            L_1F601DC:
            x0 = 0;
            goto L_1F601F8;
            L_1F601E4:
            if (MEM64(unit + 0x88) == 0) goto L_1F60208;
            x0 = (MEM32(MEM64(unit + 0x88) + 0xA8) < 2 ? 1 : 0);
            L_1F601F8:
            return x0;
            L_1F60208:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6020C Offset: 0x1F6020C
        public static bool UnitHasPassengerCapacity(Unit unit)
        {
            if ((*(0x3B0AE46) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F60238;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE46) = 1;
            L_1F60238:
            if (unit == 0) goto L_1F60298;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                goto L_1F60258;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            L_1F60258:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F60288;
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_1F60298;
            }
            t2 = Pixelfactor.IP.Engine.UnitComponentHolder.get_PassengerCapacity(MEM64(unit + 0x88));
            if (t2 <= 0) goto L_1F60288;
            x0 = 1;
            goto L_1F6028C;
            L_1F60288:
            x0 = 0;
            L_1F6028C:
            return x0;
            L_1F60298:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6029C Offset: 0x1F6029C
        public static bool IsDiscoveredByFaction(Unit unit, Faction faction, float maxAgeOfDiscovery)
        {
            if ((*(0x3B0AE47) & 1) != 0) {
                f8 = f0;
                x1 = faction;
                x19 = unit;
                x2 = maxAgeOfDiscovery;
                x20 = faction;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F602F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE47) = 1;
            f8 = f0;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F602F0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F60300;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F60300:
            t1 = UnityEngine.Object.op_Inequality(faction, 0);
            if ((t1 & 1) == 0) goto L_1F6037C;
            if (faction == 0) {
                x0 = t1;
                goto L_1F6039C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(faction + 0xA0);
                goto L_1F6032C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(faction + 0xA0);
            L_1F6032C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F6037C;
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            if (MEM64(faction + 0xA0) == 0) goto L_1F6039C;
            t3 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscoveredOrOwned(MEM64(faction + 0xA0), unit, 0);
            x0 = t3;
            goto L_1F60380;
            L_1F6037C:
            x0 = 0;
            L_1F60380:
            return (x0 & 1);
            L_1F6039C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F603A0 Offset: 0x1F603A0
        public static bool IsFleetLeader(Unit unit)
        {
            if ((*(0x3B0AE48) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F603E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AE48) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F603E0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F603F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F603F8:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(unit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F60418;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1F60418:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F6046C;
            if (x20 == 0) {
                x0 = t2;
                goto L_1F6047C;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(x20);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_1F60454;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_1F60454:
            return UnityEngine.Object.op_Equality(x20, unit); // tail call
            L_1F6046C:
            return 0;
            L_1F6047C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F60480 Offset: 0x1F60480
        public static bool IsPilottable(Unit unit)
        {
            if ((*(0x3B0AE49) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F604B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE49) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F604B4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F604C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F604C4:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_1F604F4;
            if (unit == 0) {
                x0 = t1;
                goto L_1F60524;
            }
            if (MEM8(unit + 0x30) == 0) goto L_1F604F4;
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t1;
                goto L_1F60524;
            }
            if (MEM32(MEM64(unit + 0xE0) + 0xA0) == 0) {
                x0 = t1;
                x8 = MEM64(unit + 0xE0);
                goto L_1F60504;
            }
            L_1F604F4:
            x0 = 0;
            L_1F604F8:
            return x0;
            L_1F60504:
            if (MEM8(x8 + 0xA7) == 0) goto L_1F604F4;
            if (MEM64(unit + 0x88) == 0) goto L_1F60524;
            x0 = (MEM32(MEM64(unit + 0x88) + 0xA8) == 0 ? 1 : 0);
            goto L_1F604F8;
            L_1F60524:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F60528 Offset: 0x1F60528
        public static ActiveFleetOrder GetActiveFleetOrder(Unit unit)
        {
            if ((*(0x3B0AE4A) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F60568;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AE4A) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F60568:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F60580;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F60580:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(unit);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F605A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1F605A0:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_1F605C4;
            }
            if (x19 == 0) {
                x0 = 0;
                goto L_1F605D0;
            }
            x0 = MEM64(x19 + 0x110);
            L_1F605C4:
            return x0;
            L_1F605D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F605D4 Offset: 0x1F605D4
        public static bool IsHullDamaged(Unit unit)
        {
            if ((*(0x3B0AE4B) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F60600;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE4B) = 1;
            L_1F60600:
            if (unit == 0) goto L_1F6065C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x90);
                goto L_1F60620;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x90);
            L_1F60620:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F6064C;
            if (MEM64(unit + 0x90) == 0) {
                x0 = MEM64(unit + 0x90);
                goto L_1F6065C;
            }
            return Pixelfactor.IP.Engine.DestructableUnit.get_IsHullDamaged(MEM64(unit + 0x90)); // tail call
            L_1F6064C:
            return 0;
            L_1F6065C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F60660 Offset: 0x1F60660
        public static bool IsShieldDamaged(Unit unit)
        {
            if ((*(0x3B0AE4C) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F6068C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE4C) = 1;
            L_1F6068C:
            if (unit == 0) goto L_1F60718;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F606AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F606AC:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) != 0) goto L_1F606F0;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_1F60718;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(unit + 0x88) + 0x158);
                goto L_1F606DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(unit + 0x88) + 0x158);
            L_1F606DC:
            t2 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F60700;
            }
            L_1F606F0:
            return 0;
            L_1F60700:
            if (x19 == 0) goto L_1F60718;
            return Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.IsAnyShieldDamaged(x19); // tail call
            L_1F60718:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6071C Offset: 0x1F6071C
        public static bool IsShieldDisabled(Unit unit)
        {
            if ((*(0x3B0AE4D) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F60748;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE4D) = 1;
            L_1F60748:
            if (unit == 0) goto L_1F607A0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                goto L_1F60768;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            L_1F60768:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F6078C;
            return 0;
            L_1F6078C:
            if (MEM64(unit + 0x88) == 0) {
                x0 = MEM64(unit + 0x88);
                goto L_1F607A0;
            }
            return Pixelfactor.IP.Engine.UnitComponentHolder.get_HasDisabledShield(MEM64(unit + 0x88)); // tail call
            L_1F607A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F607A4 Offset: 0x1F607A4
        public static CapacitorComponent GetCapacitor(Unit unit)
        {
            if ((*(0x3B0AE4E) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F607D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE4E) = 1;
            L_1F607D0:
            if (unit == 0) goto L_1F60824;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                goto L_1F607F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            L_1F607F0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F60818;
            }
            if (MEM64(unit + 0x88) == 0) {
                x0 = 0;
                goto L_1F60824;
            }
            x0 = MEM64(MEM64(unit + 0x88) + 0xC0);
            L_1F60818:
            return x0;
            L_1F60824:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F60828 Offset: 0x1F60828
        public static ComponentBay GetPowerGeneratorBay(Unit unit)
        {
            if ((*(0x3B0AE4F) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F60888;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ComponentBay, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.UnitExtensions.<>c.<GetPowerGeneratorBay>b__91_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions.<>c));
            *(0x3B0AE4F) = 1;
            L_1F60888:
            if (unit == 0) goto L_1F60984;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                goto L_1F608A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            L_1F608A8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F60970;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_1F60984;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.UnitExtensions.<>c);
                x19 = MEM64(MEM64(unit + 0x88) + 0xB8);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions.<>c));
                goto L_1F608E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.UnitExtensions.<>c);
            x19 = MEM64(MEM64(unit + 0x88) + 0xB8);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions.<>c));
            L_1F608E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1F6094C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<ComponentBay, bool>));
                goto L_1F60908;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<ComponentBay, bool>));
            L_1F60908:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F60984;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.UnitExtensions.<>c.<GetPowerGeneratorBay>b__91_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_1F6094C:
            return System.Linq.Enumerable.FirstOrDefault<object>(x19, x20); // tail call
            L_1F60970:
            return 0;
            L_1F60984:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F60988 Offset: 0x1F60988
        public static bool IsPullingUnit(Unit unit)
        {
            if ((*(0x3B0AE50) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F609B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE50) = 1;
            L_1F609B4:
            if (unit == 0) goto L_1F60A40;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F609D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F609D4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F60A30;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t1;
                goto L_1F60A40;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(unit + 0x88) + 0x160);
                goto L_1F60A04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(unit + 0x88) + 0x160);
            L_1F60A04:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1F60A30;
            if (x19 == 0) {
                x0 = t2;
                goto L_1F60A40;
            }
            return Pixelfactor.IP.Engine.UnitComponents.TractorTurretComponent.get_IsPullingUnit(x19); // tail call
            L_1F60A30:
            return 0;
            L_1F60A40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F60A44 Offset: 0x1F60A44
        public static TractorTurretComponent GetTractorTurret(Unit unit)
        {
            if ((*(0x3B0AE51) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F60A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE51) = 1;
            L_1F60A70:
            if (unit == 0) goto L_1F60AC4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                goto L_1F60A90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(unit + 0x88);
            L_1F60A90:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F60AB8;
            }
            if (MEM64(unit + 0x88) == 0) {
                x0 = 0;
                goto L_1F60AC4;
            }
            x0 = MEM64(MEM64(unit + 0x88) + 0x160);
            L_1F60AB8:
            return x0;
            L_1F60AC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F60AC8 Offset: 0x1F60AC8
        public static bool IsMercenary(Unit unit)
        {
            if ((*(0x3B0AE52) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F60AF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE52) = 1;
            L_1F60AF4:
            if (unit == 0) goto L_1F60B88;
            t1 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(unit);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F60B24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F60B24:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F60B78;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(unit + 0xA8);
                goto L_1F60B4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(unit + 0xA8);
            L_1F60B4C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F60B78;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = t3;
                goto L_1F60B88;
            }
            x0 = (MEM32(MEM64(unit + 0xA8) + 0x1B4) == 0x400 ? 1 : 0);
            goto L_1F60B7C;
            L_1F60B78:
            x0 = 0;
            L_1F60B7C:
            return x0;
            L_1F60B88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F60B8C Offset: 0x1F60B8C
        public static bool HasNoFleetOrders(Unit unit)
        {
            if ((*(0x3B0AE53) & 1) != 0) {
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1F60BCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AE53) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1F60BCC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F60BE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F60BE4:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(unit);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t1;
                goto L_1F60C04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1F60C04:
            t2 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F60C20;
            }
            x0 = t2;
            x8 = 1;
            goto L_1F60C34;
            L_1F60C20:
            if (x19 == 0) goto L_1F60C44;
            t3 = Pixelfactor.IP.Engine.Fleet.get_HasAnyOrders(x19);
            x0 = t3;
            x8 = (t3 ^ 1);
            L_1F60C34:
            return (x8 & 1);
            L_1F60C44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F60C48 Offset: 0x1F60C48
        public static float GetClaimRateMultiplier(Unit unit)
        {
            if ((*(0x3B0AE54) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_1F60C74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AE54) = 1;
            L_1F60C74:
            if (unit == 0) goto L_1F60D18;
            if (MEM64(unit + 0xE0) == 0) goto L_1F60D18;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.UnitExtensions);
                x20 = MEM32(MEM64(unit + 0xE0) + 0x9C);
                x8 = MEM64(unit + 0xE0);
                goto L_1F60C9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = MEM32(MEM64(unit + 0xE0) + 0x9C);
            L_1F60C9C:
            if (x20 > 8) goto L_1F60CD0;
            if ((x20 - 1) < 2) goto L_1F60CF0;
            f0 = (x20 == 4 ? ? : (x20 == 8 ? ? : ?));
            goto L_1F60CFC;
            L_1F60CD0:
            if (x20 == 0x10) goto L_1F60CF8;
            if (x20 == 0x20) goto L_1F60CE8;
            if (x20 != 0x40) goto L_1F60CF0;
            L_1F60CE8:
            f0 = ?;
            goto L_1F60CFC;
            L_1F60CF0:
            f0 = ?;
            goto L_1F60CFC;
            L_1F60CF8:
            f0 = ?;
            L_1F60CFC:
            if (MEM64(unit + 0xE0) == 0) goto L_1F60D18;
            return x0;
            L_1F60D18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F60D1C Offset: 0x1F60D1C
        public static float GetClaimRateMultiplierBasedOnHullType(ShipHullType hullType)
        {
            if (hullType > 8) {
                x0 = hullType;
                goto L_1F60D50;
            }
            if ((hullType - 1) < 2) goto L_1F60D70;
            return hullType;
            L_1F60D50:
            if (hullType == 0x10) goto L_1F60D78;
            if (hullType == 0x20) goto L_1F60D68;
            if (hullType != 0x40) goto L_1F60D70;
            L_1F60D68:
            return hullType;
            L_1F60D70:
            return hullType;
            L_1F60D78:
            return hullType;
        }

        // RVA: 0x1F60D80 Offset: 0x1F60D80
        private static void .cctor()
        {
            if ((*(0x3B0AE55) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<UnitComponentHolder>));
                goto L_1F60DC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitComponentHolder>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0AE55) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<UnitComponentHolder>));
            L_1F60DC8:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1F60E14;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xB8), x0); // tail call
            return;
            L_1F60E14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
