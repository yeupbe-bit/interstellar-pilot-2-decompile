// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.BuildMode
// TypeDefIndex: 863
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.BuildMode
{
    public static class BuildStationValidator
    {
        // ---- Fields ----
        public static float MaxDistanceFromSourcePosition; // 0x0
        private static UnitType[] unitTypesToCheck; // 0x8

        // ---- Methods ----

        // RVA: 0x1EA571C Offset: 0x1EA571C
        public static bool CanBuildConsideringSourcePosition(Sector buildSector, Vector3 buildSectorPosition, Sector sourceSector, Vector3 sourceSectorPosition, out string errorMessage)
        {
            if ((*(0x3B0A713) & 1) != 0) {
                f10 = f3;
                f11 = f2;
                f12 = f1;
                f13 = f0;
                f8 = f5;
                f9 = f4;
                x19 = sourceSector;
                x2 = sourceSector;
                x20 = buildSectorPosition;
                x21 = buildSector;
                x22 = &slot(typeof(UnityEngine.Object));
                x3 = sourceSectorPosition;
                x4 = errorMessage;
                goto L_1EA57A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot build in a different sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot build - too far away" /* string literal */);
            *(0x3B0A713) = 1;
            f10 = f3;
            f11 = f2;
            f12 = f1;
            f13 = f0;
            f8 = f5;
            f9 = f4;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1EA57A4:
            MEM64(sourceSector) = 0;
            IL2CPP_WRITE_BARRIER(sourceSector, 0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1EA57C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1EA57C4:
            t1 = UnityEngine.Object.op_Inequality(buildSector, buildSectorPosition);
            if ((t1 & 1) == 0) goto L_1EA57E4;
            x8 = &slot("Cannot build in a different sector" /* string literal */);
            goto L_1EA5874;
            L_1EA57E4:
            if (*(0x3B06710) != 0) goto L_1EA5804;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            L_1EA5804:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f13 - f10);
                f8 = (f11 - f8);
                f9 = (f12 - f9);
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
                goto L_1EA5830;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f13 - f10);
            f8 = (f11 - f8);
            f9 = (f12 - f9);
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
            L_1EA5830:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = sqrt(((f8 * f8) + ((f10 * f10) + (f9 * f9))));
                x0 = MEM64(x20);
                goto L_1EA585C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = sqrt(((f8 * f8) + ((f10 * f10) + (f9 * f9))));
            x0 = MEM64(x20);
            L_1EA585C:
            if (f8 <= MEM32(MEM64(x0 + 0xB8))) goto L_1EA5890;
            x8 = &slot("Cannot build - too far away" /* string literal */);
            L_1EA5874:
            MEM64(sourceSector) = MEM64(x8);
            IL2CPP_WRITE_BARRIER(sourceSector, MEM64(x8));
            x0 = 0;
            goto L_1EA5894;
            L_1EA5890:
            x0 = 1;
            L_1EA5894:
            return x0;
        }

        // RVA: 0x1EA5544 Offset: 0x1EA5544
        public static bool CanBuild(UnitClass unitClass, Sector sector, Vector3 sectorPosition, out string errorMessage)
        {
            if ((*(0x3B0A714) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x19 = sectorPosition;
                x2 = sectorPosition;
                x20 = sector;
                x21 = unitClass;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
                x3 = errorMessage;
                goto L_1EA55C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot build - too close to objects" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Cannot build - too close to \"{0}\"" /* string literal */);
            *(0x3B0A714) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
            L_1EA55C8:
            local_8 = 0;
            MEM64(sectorPosition) = 0;
            IL2CPP_WRITE_BARRIER(sectorPosition, 0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1EA55EC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1EA55EC:
            t1 = Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator.CanBuildInSector(unitClass, sector, sectorPosition);
            if ((t1 & 1) == 0) goto L_1EA5700;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EA5610;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1EA5610:
            t2 = Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator.CanBuildAtPosition(x0, x1, sectorPosition, x3);
            if ((t2 & 1) == 0) goto L_1EA5700;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1EA5638;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1EA5638:
            t3 = Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator.CheckBlockingUnits(unitClass, sector, (sp + 8), x3);
            if ((t3 & 1) == 0) goto L_1EA5660;
            x0 = 1;
            goto L_1EA5704;
            L_1EA5660:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_1EA567C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_1EA567C:
            t4 = UnityEngine.Object.op_Inequality(sector, 0);
            if ((t4 & 1) == 0) goto L_1EA56E4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = &slot("Cannot build - too close to \"{0}\"" /* string literal */);
                goto L_1EA56B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = &slot("Cannot build - too close to \"{0}\"" /* string literal */);
            L_1EA56B4:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(sector, 0);
            t6 = System.String.Format(MEM64(x21), t5);
            MEM64(sectorPosition) = t6;
            x1 = t6;
            goto L_1EA56F8;
            L_1EA56E4:
            MEM64(sectorPosition) = "Cannot build - too close to objects" /* string literal */;
            x1 = "Cannot build - too close to objects" /* string literal */;
            L_1EA56F8:
            IL2CPP_WRITE_BARRIER(sectorPosition, x1);
            L_1EA5700:
            x0 = 0;
            L_1EA5704:
            return x0;
        }

        // RVA: 0x1EA7ED8 Offset: 0x1EA7ED8
        public static bool CanBuildAtPosition(UnitClass unitClass, Sector sector, Vector3 sectorPosition, out string errorMessage)
        {
            if ((*(0x3B0A715) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x19 = sectorPosition;
                x2 = sectorPosition;
                x3 = errorMessage;
                goto L_1EA7F18;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Build position is out of sector bounds" /* string literal */);
            *(0x3B0A715) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_1EA7F18:
            MEM64(sectorPosition) = 0;
            IL2CPP_WRITE_BARRIER(sectorPosition, 0);
            t1 = Pixelfactor.IP.Engine.UnitOutOfBoundsValidator.IsLocalPositionWithinLowerBounds(0);
            if ((t1 & 1) == 0) goto L_1EA7F48;
            x0 = 1;
            goto L_1EA7F68;
            L_1EA7F48:
            MEM64(sectorPosition) = "Build position is out of sector bounds" /* string literal */;
            IL2CPP_WRITE_BARRIER(sectorPosition, "Build position is out of sector bounds" /* string literal */);
            x0 = 0;
            L_1EA7F68:
            return x0;
        }

        // RVA: 0x1EA5A68 Offset: 0x1EA5A68
        public static bool CanBuildInSector(UnitClass unitClass, Sector sector, out string errorMessage)
        {
            if ((*(0x3B0A716) & 1) != 0) {
                x19 = errorMessage;
                x2 = errorMessage;
                x20 = sector;
                x21 = unitClass;
                goto L_1EA5ADC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Sector HQ cannot be constructed because the sector is already controlled by \"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Sector HQ cannot be constructed because the sector already contains a Sector HQ" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Sector HQ cannot be constructed because you already control this sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\"" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Trade station can only be built in a Planet sector" /* string literal */);
            *(0x3B0A716) = 1;
            L_1EA5ADC:
            MEM64(errorMessage) = 0;
            IL2CPP_WRITE_BARRIER(errorMessage, 0);
            if (unitClass == 0) goto L_1EA5C04;
            if (MEM32(unitClass + 0xE0) != 2) goto L_1EA5BB8;
            if (MEM32(unitClass + 0x38) == 0x400) goto L_1EA5B28;
            if (MEM32(unitClass + 0x38) != 2) goto L_1EA5BB8;
            if (sector == 0) goto L_1EA5C04;
            if (MEM8(sector + 0x118) != 0) goto L_1EA5BB8;
            x8 = &slot("Trade station can only be built in a Planet sector" /* string literal */);
            goto L_1EA5B4C;
            L_1EA5B28:
            if (sector == 0) goto L_1EA5C04;
            t1 = Pixelfactor.IP.Engine.Sector.GetCountOfStationPurpose(sector, 0x400);
            if (t1 < 1) goto L_1EA5B68;
            x8 = &slot("Sector HQ cannot be constructed because the sector already contains a Sector HQ" /* string literal */);
            L_1EA5B4C:
            MEM64(errorMessage) = MEM64(x8);
            x1 = MEM64(x8);
            L_1EA5B58:
            IL2CPP_WRITE_BARRIER(errorMessage, x1);
            x0 = 0;
            goto L_1EA5BBC;
            L_1EA5B68:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(sector + 0x110);
                goto L_1EA5B84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(sector + 0x110);
            L_1EA5B84:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1EA5BB8;
            if (MEM64(sector + 0x110) == 0) {
                x0 = MEM64(sector + 0x110);
                goto L_1EA5C04;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsPlayerFaction(MEM64(sector + 0x110));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1EA5BCC;
            }
            x8 = &slot("Sector HQ cannot be constructed because you already control this sector" /* string literal */);
            goto L_1EA5B4C;
            L_1EA5BB8:
            x0 = 1;
            L_1EA5BBC:
            return x0;
            L_1EA5BCC:
            if (MEM64(sector + 0x110) == 0) goto L_1EA5C04;
            t4 = System.String.Concat("Sector HQ cannot be constructed because the sector is already controlled by \"" /* string literal */, MEM64(MEM64(sector + 0x110) + 0x1C0), "\"" /* string literal */);
            MEM64(errorMessage) = t4;
            x1 = t4;
            goto L_1EA5B58;
            L_1EA5C04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA7F7C Offset: 0x1EA7F7C
        public static bool CheckBlockingUnits(UnitClass unitClass, Sector sector, Vector3 sectorPosition, out Unit blockingUnit)
        {
            if ((*(0x3B0A717) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x0 = unitClass;
                x1 = sector;
                x19 = sectorPosition;
                x2 = sectorPosition;
                x20 = sector;
                x21 = unitClass;
                x22 = 0x3b0a000;
                x3 = blockingUnit;
                goto L_1EA800C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            *(0x3B0A717) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x22 = 0x3b0a000;
            L_1EA800C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (unitClass == 0) goto L_1EA81F8;
            if (MEM64(unitClass + 0x40) == 0) goto L_1EA81F8;
            MEM64(sectorPosition) = 0;
            IL2CPP_WRITE_BARRIER(sectorPosition, 0);
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator) + 0xE0) != 0) {
                f11 = MEM32(MEM64(unitClass + 0x40) + 0x34);
                f12 = MEM32(MEM64(unitClass + 0x40) + 0x6C);
                x0 = typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator);
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
                goto L_1EA8054;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
            f11 = MEM32(MEM64(unitClass + 0x40) + 0x34);
            f12 = MEM32(MEM64(unitClass + 0x40) + 0x6C);
            x0 = typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator);
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
            L_1EA8054:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1EA81F8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18) < 1) goto L_1EA81C8;
            f11 = (f11 + f12);
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x26 = MEM64(MEM64(x0 + 0xB8) + 0x8);
            x27 = 0;
            x28 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x8 = (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x18) & 0xffffffff);
            L_1EA8090:
            if (x27 >= x8) goto L_1EA81FC;
            if (sector == 0) goto L_1EA81F8;
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(sector, MEM32((x26 + x27) + 0x20));
            if (t1 == 0) {
                x0 = t1;
                goto L_1EA815C;
            }
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            L_1EA80D0:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1EA8150;
            }
            t4 = Pixelfactor.IP.Engine.UnitClass.IsMinorStation(unitClass);
            if ((t4 & 1) == 0) goto L_1EA80FC;
            x23 = 1;
            goto L_1EA8108;
            L_1EA80FC:
            x23 = (MEM32(unitClass + 0xE0) == 1 ? 1 : 0);
            L_1EA8108:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1EA8118;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1EA8118:
            t5 = Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator.IsUnitBlockingDeployment(sector, x22, x23, x3, x4);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1EA80D0;
            }
            MEM64(sectorPosition) = x22;
            IL2CPP_WRITE_BARRIER(sectorPosition, x22);
            goto L_1EA81B4;
            L_1EA8150:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_1EA815C:
            if ((x27 + 1) < MEM32(x26 + 0x18)) {
                x27 = (x27 + 1);
                x8 = MEM32(x26 + 0x18);
                goto L_1EA8090;
            }
            goto L_1EA81C8;
            L_1EA81B4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            x0 = 0;
            goto L_1EA81CC;
            L_1EA81C8:
            x0 = 1;
            L_1EA81CC:
            return x0;
            L_1EA81F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EA81FC:
            il2cpp_helper_0xB0EBC8(x0);
            x23 = 0;
            goto L_1EA820C;
            L_1EA820C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x23 != 0) goto L_1EA8224;
            _Unwind_Resume(x22);
            L_1EA8224:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1EA8230 Offset: 0x1EA8230
        private static bool IsUnitBlockingDeployment(Sector deploymentSector, Vector3 deploymentSectorPosition, Unit unit, float requiredDistance, bool isDeployingMinorStation)
        {
            if ((*(0x3B0A718) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f8 = f3;
                f9 = f2;
                x0 = deploymentSector;
                x1 = deploymentSectorPosition;
                x19 = deploymentSectorPosition;
                x2 = unit;
                x20 = unit;
                x21 = deploymentSector;
                x3 = requiredDistance;
                x4 = isDeployingMinorStation;
                goto L_1EA8294;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A718) = 1;
            f10 = f1;
            f11 = f0;
            f8 = f3;
            f9 = f2;
            L_1EA8294:
            if (deploymentSectorPosition == 0) goto L_1EA83E0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = MEM64(deploymentSectorPosition + 0x20);
                goto L_1EA82B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = MEM64(deploymentSectorPosition + 0x20);
            L_1EA82B4:
            t1 = UnityEngine.Object.op_Inequality(deploymentSector, x22);
            if ((t1 & 1) == 0) goto L_1EA82D0;
            x0 = 0;
            goto L_1EA83C0;
            L_1EA82D0:
            t2 = INDIRECT_CALL(MEM64(MEM64(deploymentSectorPosition) + 0x1B8))(deploymentSectorPosition, MEM64(MEM64(deploymentSectorPosition) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06710) != 0) {
                f12 = f0;
                f13 = f1;
                f14 = f2;
                goto L_1EA830C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f12 = f0;
            f13 = f1;
            f14 = f2;
            L_1EA830C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_1EA8324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1EA8324:
            if (MEM64(deploymentSectorPosition + 0xE0) == 0) goto L_1EA83E0;
            if (MEM64(MEM64(deploymentSectorPosition + 0xE0) + 0x40) == 0) goto L_1EA83E0;
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(deploymentSectorPosition);
            if (t3 == 8) {
                f9 = (sqrt((((f14 - f9) * (f14 - f9)) + (((f12 - f11) * (f12 - f11)) + ((f13 - f10) * (f13 - f10))))) - MEM32(MEM64(MEM64(deploymentSectorPosition + 0xE0) + 0x40) + 0x34));
                x0 = t3;
                goto L_1EA83A0;
            }
            if ((unit & 1) != 0) {
                f9 = (sqrt((((f14 - f9) * (f14 - f9)) + (((f12 - f11) * (f12 - f11)) + ((f13 - f10) * (f13 - f10))))) - MEM32(MEM64(MEM64(deploymentSectorPosition + 0xE0) + 0x40) + 0x34));
                goto L_1EA83B8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                f9 = (sqrt((((f14 - f9) * (f14 - f9)) + (((f12 - f11) * (f12 - f11)) + ((f13 - f10) * (f13 - f10))))) - MEM32(MEM64(MEM64(deploymentSectorPosition + 0xE0) + 0x40) + 0x34));
                goto L_1EA8390;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            f9 = (sqrt((((f14 - f9) * (f14 - f9)) + (((f12 - f11) * (f12 - f11)) + ((f13 - f10) * (f13 - f10))))) - MEM32(MEM64(MEM64(deploymentSectorPosition + 0xE0) + 0x40) + 0x34));
            L_1EA8390:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.IsMinorStation(deploymentSectorPosition);
            if ((t4 & 1) != 0) goto L_1EA83B8;
            x0 = t4;
            L_1EA83A0:
            if (MEM64(deploymentSectorPosition + 0xE0) == 0) goto L_1EA83E0;
            if (MEM64(MEM64(deploymentSectorPosition + 0xE0) + 0x40) == 0) goto L_1EA83E0;
            f9 = (f9 - MEM32(MEM64(MEM64(deploymentSectorPosition + 0xE0) + 0x40) + 0x6C));
            L_1EA83B8:
            x0 = (f9 < 0 ? 1 : 0);
            L_1EA83C0:
            return x0;
            L_1EA83E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EA83E4 Offset: 0x1EA83E4
        private static void .cctor()
        {
            if ((*(0x3B0A719) & 1) != 0) {
                x19 = &slot(metadata(Field$<PrivateImplementationDetails>.E661A6B4DD1A1B40FCE6757103A2BFCBA662A93C63D74E04E648F57AA377B766));
                x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitType[]));
                goto L_1EA8440;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
            IL2CPP_RUNTIME_CLASS_INIT(metadata(Field$<PrivateImplementationDetails>.E661A6B4DD1A1B40FCE6757103A2BFCBA662A93C63D74E04E648F57AA377B766));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitType[]));
            *(0x3B0A719) = 1;
            x19 = &slot(metadata(Field$<PrivateImplementationDetails>.E661A6B4DD1A1B40FCE6757103A2BFCBA662A93C63D74E04E648F57AA377B766));
            x20 = &slot(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitType[]));
            L_1EA8440:
            MEM32(MEM64(MEM64(x20) + 0xB8)) = 0x449c;
            il2cpp_helper_0xB0E9F0(MEM64(x21));
            System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(x0, MEM64(x19));
            MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x20) + 0xB8) + 0x8), x0); // tail call
            return;
        }
    }
}
