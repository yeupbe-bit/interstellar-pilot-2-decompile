// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Testing.MovePlayer
// TypeDefIndex: 963
// ============================================================================
namespace Pixelfactor.IP.Testing.MovePlayer
{
    public static class MovePlayerTestUtils
    {
        // ---- Methods ----

        // RVA: 0x1ECA2D8 Offset: 0x1ECA2D8
        public static void MoveLocalUnitToSectorPosition(Sector sector, Vector3 newSectorPosition, Nullable<Quaternion> rotation)
        {
            if ((*(0x3B0A860) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = newSectorPosition;
                x2 = rotation;
                x21 = newSectorPosition;
                x22 = sector;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ECA364;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Quaternion>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Quaternion>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A860) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ECA364:
            local_8 = 0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1ECA378;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1ECA378:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_1ECA398;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_1ECA398:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1ECA3AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1ECA3AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ECA874;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t2 = Pixelfactor.IP.Testing.MoveUtils.CanMoveUnitToSector(t1, sector, (sp + 8));
            if ((t2 & 1) == 0) goto L_1ECA878;
            if (t1 == 0) {
                x0 = t2;
                goto L_1ECA874;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x19 = t1;
                x20 = MEM64(t1 + 0x20);
                goto L_1ECA3F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x19 = t1;
            x20 = MEM64(t1 + 0x20);
            L_1ECA3F8:
            Pixelfactor.IP.Engine.UnitExtensions.UndockIfDocked(x19);
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1ECA414;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1ECA414:
            if (MEM8(x25 + 0x7FB) != 0) goto L_1ECA430;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_1ECA430:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1ECA444;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1ECA444:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECA874;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_1ECA46C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_1ECA46C:
            t3 = UnityEngine.Object.op_Inequality(sector, x23);
            if ((t3 & 1) == 0) {
                x23 = &slot(typeof(UnityEngine.Quaternion));
                x26 = 0x3b06000;
                goto L_1ECA5A0;
            }
            Pixelfactor.IP.UI.Screens.Test.GodModeUtils.TryResetPauseState();
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = &slot(typeof(UnityEngine.Quaternion));
                x26 = 0x3b06000;
                goto L_1ECA4A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = &slot(typeof(UnityEngine.Quaternion));
            x26 = 0x3b06000;
            L_1ECA4A4:
            if (MEM8(x25 + 0x7FB) != 0) goto L_1ECA4C0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_1ECA4C0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1ECA4D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1ECA4D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ECA874;
            }
            Pixelfactor.IP.Engine.EngineASX.CreateIntroFader(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x25 + 0x7FB) != 0) goto L_1ECA504;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_1ECA504:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1ECA518;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1ECA518:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ECA874;
            }
            Pixelfactor.IP.Engine.EngineASX.set_ActiveSector(MEM64(MEM64(x0 + 0xB8) + 0x10), 0);
            Pixelfactor.IP.Engine.SectorObject.set_Sector(x19, sector);
            t4 = UnityEngine.Component.get_transform(x19);
            if (t4 == 0) {
                x0 = t4;
                goto L_1ECA874;
            }
            UnityEngine.Transform.set_localPosition(t4, 0);
            Pixelfactor.IP.Engine.Unit.RemoveForcesAndControlInputs(x19);
            t5 = UnityEngine.Component.get_transform(x19);
            if (MEM8(newSectorPosition) == 0) {
                x0 = t5;
                x22 = t5;
                goto L_1ECA620;
            }
            if (t5 != 0) {
                x10 = (newSectorPosition + 12);
                x11 = (newSectorPosition + 0x10);
                x22 = t5;
                x8 = (newSectorPosition + 4);
                x9 = (newSectorPosition + 8);
                goto L_1ECA654;
            }
            x0 = t5;
            goto L_1ECA874;
            L_1ECA5A0:
            t6 = UnityEngine.Component.get_transform(x19);
            if (t6 == 0) {
                x0 = t6;
                goto L_1ECA874;
            }
            UnityEngine.Transform.set_localPosition(t6, 0);
            Pixelfactor.IP.Engine.Unit.RemoveForcesAndControlInputs(x19);
            t7 = UnityEngine.Component.get_transform(x19);
            if (MEM8(x26 + 0x670) != 0) {
                x0 = t7;
                x21 = t7;
                goto L_1ECA5FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            MEM8(x26 + 0x670) = 1;
            x21 = t7;
            L_1ECA5FC:
            if (x21 == 0) goto L_1ECA874;
            UnityEngine.Transform.set_rotation(x21, 0);
            goto L_1ECA840;
            L_1ECA620:
            if (MEM8(x26 + 0x670) != 0) goto L_1ECA63C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Quaternion));
            MEM8(x26 + 0x670) = 1;
            L_1ECA63C:
            if (x22 == 0) goto L_1ECA874;
            x10 = (MEM64(MEM64(x23) + 0xB8) + 8);
            x11 = (MEM64(MEM64(x23) + 0xB8) + 12);
            x8 = MEM64(MEM64(x23) + 0xB8);
            x9 = (MEM64(MEM64(x23) + 0xB8) + 4);
            L_1ECA654:
            UnityEngine.Transform.set_rotation(x22, 0);
            if (*(0x3B067FC) != 0) {
                x21 = 0x3b06000;
                goto L_1ECA690;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x21 = 0x3b06000;
            L_1ECA690:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1ECA874;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58);
                goto L_1ECA874;
            }
            Pixelfactor.IP.UI.Screens.ScreenNavigator.RemoveAllInStack(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), 0);
            if (MEM8(x21 + 0x7FC) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                goto L_1ECA6D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x21 + 0x7FC) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            L_1ECA6D8:
            if (MEM64(MEM64(MEM64(x22) + 0xB8)) == 0) goto L_1ECA874;
            if (MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x60);
                goto L_1ECA874;
            }
            Pixelfactor.IP.UI.HudQuickMsg.ClearMessages(MEM64(MEM64(MEM64(MEM64(x22) + 0xB8)) + 0x60));
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1ECA708;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1ECA708:
            if (MEM8(x25 + 0x7FB) != 0) goto L_1ECA724;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_1ECA724:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1ECA738;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1ECA738:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ECA874;
            }
            Pixelfactor.IP.Engine.EngineASX.set_ActiveSector(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(x19 + 0x20));
            if (MEM8(x25 + 0x7FB) != 0) goto L_1ECA76C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_1ECA76C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1ECA780;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1ECA780:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ECA874;
            }
            Pixelfactor.IP.Engine.EngineASX.SetUIFromPlayerStatus(MEM64(MEM64(x0 + 0xB8) + 0x10), 0);
            if (MEM8(x25 + 0x7FB) != 0) goto L_1ECA7B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_1ECA7B4:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1ECA7C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1ECA7C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ECA874;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_HudCamera(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t8 == 0) {
                x0 = t8;
                goto L_1ECA874;
            }
            t9 = UnityEngine.Behaviour.get_isActiveAndEnabled(t8);
            if ((t9 & 1) == 0) goto L_1ECA840;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1ECA7FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1ECA7FC:
            if (MEM8(x25 + 0x7FB) != 0) goto L_1ECA818;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_1ECA818:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1ECA82C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1ECA82C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ECA874;
            }
            Pixelfactor.IP.Engine.EngineASX.SnapHudCameraToTarget(MEM64(MEM64(x0 + 0xB8) + 0x10));
            L_1ECA840:
            Pixelfactor.IP.Testing.MoveUtils.OnUnitMoved(x19, x20);
            return;
            L_1ECA874:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ECA878:
            il2cpp_helper_0xB0E95C("Cannot move: $" /* string literal */);
            t10 = System.String.Concat(x0, x19);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            System.Exception.ctor(x0, t10);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveLocalUnitToSectorPosition()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1ECA8D8 Offset: 0x1ECA8D8
        public static void MoveToNearestStationOfPurpose(StationPurpose stationPurpose)
        {
            if ((*(0x3B0A861) & 1) != 0) {
                x20 = stationPurpose;
                x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass1_0));
                goto L_1ECA95C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass1_0.<MoveToNearestStationOfPurpose>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass1_0.<MoveToNearestStationOfPurpose>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass1_0));
            *(0x3B0A861) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass1_0));
            L_1ECA95C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1ECAB20;
            System.Object.ctor(x0);
            MEM32(x0 + 0x24) = stationPurpose;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ECA990;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ECA990:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_1ECA9B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_1ECA9B0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1ECA9C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1ECA9C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ECAB20;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            MEM64(x19 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x19 + 0x10), t1);
            MEM64(x19 + 0x18) = 0;
            IL2CPP_WRITE_BARRIER((x19 + 0x18), 0);
            MEM32((x19 + 0x18) + 0x8) = 0;
            if (MEM8(x22 + 0x7FB) != 0) {
                x20 = (x19 + 0x18);
                goto L_1ECAA1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            x20 = (x19 + 0x18);
            L_1ECAA1C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x22 = &slot(typeof(System.Action<Unit>));
                goto L_1ECAA38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x22 = &slot(typeof(System.Action<Unit>));
            L_1ECAA38:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1ECAB20;
            System.Action<object>.ctor(x0, x19, methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass1_0.<MoveToNearestStationOfPurpose>b__0()));
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_1ECAB20;
            System.Func<object, bool>.ctor(x0, x19, methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass1_0.<MoveToNearestStationOfPurpose>b__1()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECAB20;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnitsWithPredicate(MEM64(MEM64(x0 + 0xB8) + 0x10), x0, x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(x20);
                goto L_1ECAACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(x20);
            L_1ECAACC:
            t2 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t2 & 1) == 0) goto L_1ECAB0C;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1ECAB20;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(x20)) + 0x1B8))(MEM64(x20), MEM64(MEM64(MEM64(x20)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_8 = 0;
            local_10 = 0;
            local_18 = 0;
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveLocalUnitToSectorPosition(MEM64(MEM64(x20) + 0x20), (sp + 8), x2);
            L_1ECAB0C:
            return;
            L_1ECAB20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECAB2C Offset: 0x1ECAB2C
        public static void MoveToRandomShipUnderAttack()
        {
            if ((*(0x3B0A862) & 1) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
                goto L_1ECAB74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveToRandomShipUnderAttack>b__2_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            *(0x3B0A862) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            L_1ECAB74:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1ECAB88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1ECAB88:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1ECABF0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = &slot(typeof(System.Func<Unit, bool>));
                goto L_1ECABAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            x19 = &slot(typeof(System.Func<Unit, bool>));
            L_1ECABAC:
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1ECAC00;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveToRandomShipUnderAttack>b__2_0()));
            MEM64(MEM64(MEM64(x21) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x21) + 0xB8) + 0x8), x0);
            x19 = x0;
            L_1ECABF0:
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveToRandomUnit(x19); // tail call
            return;
            L_1ECAC00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECAD24 Offset: 0x1ECAD24
        public static void MoveToRandomForeignCloakedShip()
        {
            if ((*(0x3B0A863) & 1) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
                goto L_1ECAD6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveToRandomForeignCloakedShip>b__3_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            *(0x3B0A863) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            L_1ECAD6C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1ECAD80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1ECAD80:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ECADE8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = &slot(typeof(System.Func<Unit, bool>));
                goto L_1ECADA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            x19 = &slot(typeof(System.Func<Unit, bool>));
            L_1ECADA4:
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1ECADF8;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveToRandomForeignCloakedShip>b__3_0()));
            MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x21) + 0xB8) + 0x10), x0);
            x19 = x0;
            L_1ECADE8:
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveToRandomUnit(x19); // tail call
            return;
            L_1ECADF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECADFC Offset: 0x1ECADFC
        public static void MoveToBountyTarget()
        {
            if ((*(0x3B0A864) & 1) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
                goto L_1ECAE44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveToBountyTarget>b__4_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            *(0x3B0A864) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            L_1ECAE44:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1ECAE58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1ECAE58:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                goto L_1ECAEC0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = &slot(typeof(System.Func<Unit, bool>));
                goto L_1ECAE7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            x19 = &slot(typeof(System.Func<Unit, bool>));
            L_1ECAE7C:
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1ECAED0;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveToBountyTarget>b__4_0()));
            MEM64(MEM64(MEM64(x21) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x21) + 0xB8) + 0x18), x0);
            x19 = x0;
            L_1ECAEC0:
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveToRandomUnit(x19); // tail call
            return;
            L_1ECAED0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECAED4 Offset: 0x1ECAED4
        public static void MoveToBountyTargetUnderAttack()
        {
            if ((*(0x3B0A865) & 1) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
                goto L_1ECAF1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveToBountyTargetUnderAttack>b__5_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            *(0x3B0A865) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            L_1ECAF1C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1ECAF30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1ECAF30:
            if (MEM64(MEM64(x0 + 0xB8) + 0x20) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x20);
                goto L_1ECAF98;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = &slot(typeof(System.Func<Unit, bool>));
                goto L_1ECAF54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            x19 = &slot(typeof(System.Func<Unit, bool>));
            L_1ECAF54:
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1ECAFA8;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveToBountyTargetUnderAttack>b__5_0()));
            MEM64(MEM64(MEM64(x21) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x21) + 0xB8) + 0x20), x0);
            x19 = x0;
            L_1ECAF98:
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveToRandomUnit(x19); // tail call
            return;
            L_1ECAFA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECAFAC Offset: 0x1ECAFAC
        public static void MoveToRandomUnitUnderAttack()
        {
            if ((*(0x3B0A866) & 1) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
                goto L_1ECAFF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveToRandomUnitUnderAttack>b__6_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            *(0x3B0A866) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            L_1ECAFF4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1ECB008;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1ECB008:
            if (MEM64(MEM64(x0 + 0xB8) + 0x28) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x28);
                goto L_1ECB070;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = &slot(typeof(System.Func<Unit, bool>));
                goto L_1ECB02C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            x19 = &slot(typeof(System.Func<Unit, bool>));
            L_1ECB02C:
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1ECB080;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveToRandomUnitUnderAttack>b__6_0()));
            MEM64(MEM64(MEM64(x21) + 0xB8) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x21) + 0xB8) + 0x28), x0);
            x19 = x0;
            L_1ECB070:
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveToRandomUnit(x19); // tail call
            return;
            L_1ECB080:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECB084 Offset: 0x1ECB084
        public static void MoveToRandomLab()
        {
            if ((*(0x3B0A867) & 1) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
                goto L_1ECB0CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveToRandomLab>b__7_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            *(0x3B0A867) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            L_1ECB0CC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1ECB0E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1ECB0E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x30) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x30);
                goto L_1ECB148;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = &slot(typeof(System.Func<Unit, bool>));
                goto L_1ECB104;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            x19 = &slot(typeof(System.Func<Unit, bool>));
            L_1ECB104:
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1ECB158;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveToRandomLab>b__7_0()));
            MEM64(MEM64(MEM64(x21) + 0xB8) + 0x30) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x21) + 0xB8) + 0x30), x0);
            x19 = x0;
            L_1ECB148:
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveToRandomUnit(x19); // tail call
            return;
            L_1ECB158:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECB15C Offset: 0x1ECB15C
        public static void MoveToRandomBar()
        {
            if ((*(0x3B0A868) & 1) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
                goto L_1ECB1A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveToRandomBar>b__8_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            *(0x3B0A868) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            L_1ECB1A4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1ECB1B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1ECB1B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x38) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x38);
                goto L_1ECB220;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = &slot(typeof(System.Func<Unit, bool>));
                goto L_1ECB1DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            x19 = &slot(typeof(System.Func<Unit, bool>));
            L_1ECB1DC:
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1ECB230;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveToRandomBar>b__8_0()));
            MEM64(MEM64(MEM64(x21) + 0xB8) + 0x38) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x21) + 0xB8) + 0x38), x0);
            x19 = x0;
            L_1ECB220:
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveToRandomUnit(x19); // tail call
            return;
            L_1ECB230:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECB234 Offset: 0x1ECB234
        public static void MoveToRandomShipOfFactionType(FactionType factionType)
        {
            if ((*(0x3B0A869) & 1) != 0) {
                x19 = factionType;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1ECB274;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A869) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1ECB274:
            t1 = Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.GetRandomShipFromFactionType(factionType, 0);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1ECB298;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1ECB298:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1ECB33C;
            if (x20 == 0) {
                x0 = t2;
                goto L_1ECB354;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1B8))(x20, MEM64(MEM64(x20) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B080F3) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x19 = MEM64(x20 + 0x20);
                goto L_1ECB2F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B080F3) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x19 = MEM64(x20 + 0x20);
            L_1ECB2F0:
            local_8 = 0;
            local_10 = 0;
            local_18 = 0;
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveLocalUnitToSectorPosition(x19, (sp + 8), x2);
            L_1ECB33C:
            return;
            L_1ECB354:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECB7F8 Offset: 0x1ECB7F8
        public static void MoveToUnitUnderConstruction()
        {
            if ((*(0x3B0A86A) & 1) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
                goto L_1ECB840;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveToUnitUnderConstruction>b__10_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            *(0x3B0A86A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            L_1ECB840:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1ECB854;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1ECB854:
            if (MEM64(MEM64(x0 + 0xB8) + 0x40) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x40);
                goto L_1ECB8BC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = &slot(typeof(System.Func<Unit, bool>));
                goto L_1ECB878;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            x19 = &slot(typeof(System.Func<Unit, bool>));
            L_1ECB878:
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1ECB8CC;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveToUnitUnderConstruction>b__10_0()));
            MEM64(MEM64(MEM64(x21) + 0xB8) + 0x40) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x21) + 0xB8) + 0x40), x0);
            x19 = x0;
            L_1ECB8BC:
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveToRandomUnit(x19); // tail call
            return;
            L_1ECB8CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECB8D0 Offset: 0x1ECB8D0
        public static void MoveToRandomNonGenericBanditShip()
        {
            if ((*(0x3B0A86B) & 1) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
                goto L_1ECB930;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveToRandomNonGenericBanditShip>b__11_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            *(0x3B0A86B) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            L_1ECB930:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1ECB944;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1ECB944:
            if (MEM64(MEM64(x0 + 0xB8) + 0x48) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x48);
                goto L_1ECB9AC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = &slot(typeof(System.Func<Unit, bool>));
                goto L_1ECB968;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            x19 = &slot(typeof(System.Func<Unit, bool>));
            L_1ECB968:
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1ECBA94;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveToRandomNonGenericBanditShip>b__11_0()));
            MEM64(MEM64(MEM64(x21) + 0xB8) + 0x48) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x21) + 0xB8) + 0x48), x0);
            x19 = x0;
            L_1ECB9AC:
            t1 = Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.GetRandomShipFromFactionType(0x40, x19);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_1ECB9D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_1ECB9D8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1ECBA7C;
            if (x20 == 0) {
                x0 = t2;
                goto L_1ECBA94;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1B8))(x20, MEM64(MEM64(x20) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B080F3) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x19 = MEM64(x20 + 0x20);
                goto L_1ECBA30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B080F3) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x19 = MEM64(x20 + 0x20);
            L_1ECBA30:
            local_8 = 0;
            local_10 = 0;
            local_18 = 0;
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveLocalUnitToSectorPosition(x19, (sp + 8), x2);
            L_1ECBA7C:
            return;
            L_1ECBA94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECBA98 Offset: 0x1ECBA98
        public static void MoveToRandomShipOfFactionStrategy(FactionStrategy factionStrategy)
        {
            if ((*(0x3B0A86C) & 1) != 0) {
                x19 = factionStrategy;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1ECBAD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A86C) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1ECBAD8:
            t1 = Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.GetRandomShipFromFactionStrategy(factionStrategy);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1ECBAF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1ECBAF8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1ECBB9C;
            if (x20 == 0) {
                x0 = t2;
                goto L_1ECBBB4;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1B8))(x20, MEM64(MEM64(x20) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B080F3) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x19 = MEM64(x20 + 0x20);
                goto L_1ECBB50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B080F3) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x19 = MEM64(x20 + 0x20);
            L_1ECBB50:
            local_8 = 0;
            local_10 = 0;
            local_18 = 0;
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveLocalUnitToSectorPosition(x19, (sp + 8), x2);
            L_1ECBB9C:
            return;
            L_1ECBBB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECC074 Offset: 0x1ECC074
        public static void MoveToRandomUnitOfType(UnitType unitType)
        {
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.GetRandomUnitOfType(unitType);
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MovePlayerToUnit(x0); // tail call
            return;
        }

        // RVA: 0x1ECAC04 Offset: 0x1ECAC04
        public static void MoveToRandomUnit(Func<Unit, bool> predicate)
        {
            if ((*(0x3B0A86D) & 1) != 0) {
                x19 = predicate;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1ECAC44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A86D) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1ECAC44:
            t1 = Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.GetRandomUnit(predicate);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1ECAC64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1ECAC64:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1ECAD08;
            if (x20 == 0) {
                x0 = t2;
                goto L_1ECAD20;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1B8))(x20, MEM64(MEM64(x20) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B080F3) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x19 = MEM64(x20 + 0x20);
                goto L_1ECACBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B080F3) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x19 = MEM64(x20 + 0x20);
            L_1ECACBC:
            local_8 = 0;
            local_10 = 0;
            local_18 = 0;
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveLocalUnitToSectorPosition(x19, (sp + 8), x2);
            L_1ECAD08:
            return;
            L_1ECAD20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECC268 Offset: 0x1ECC268
        public static void MovePlayerToUnit(Unit unit)
        {
            if ((*(0x3B0A86E) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1ECC2B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A86E) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1ECC2B4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1ECC2C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1ECC2C4:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_1ECC3D8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ECC2F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ECC2F0:
            if (*(0x3B067FB) != 0) goto L_1ECC310;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1ECC310:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1ECC324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1ECC324:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ECC3F0;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_1ECC3F0;
            }
            if (unit == 0) {
                x0 = t2;
                goto L_1ECC3F0;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B080F3) != 0) {
                f10 = f2;
                f11 = ((MEM32(t2 + 0x60) + MEM32(unit + 0x60)) + ?);
                f8 = f0;
                f9 = f1;
                x20 = MEM64(unit + 0x20);
                goto L_1ECC394;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B080F3) = 1;
            f10 = f2;
            f11 = ((MEM32(t2 + 0x60) + MEM32(unit + 0x60)) + ?);
            f8 = f0;
            f9 = f1;
            x20 = MEM64(unit + 0x20);
            L_1ECC394:
            local_8 = 0;
            local_10 = 0;
            local_18 = 0;
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveLocalUnitToSectorPosition(x20, (sp + 8), x2);
            L_1ECC3D8:
            return;
            L_1ECC3F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECC5E4 Offset: 0x1ECC5E4
        public static void MoveToAbandonedShip()
        {
            if ((*(0x3B0A86F) & 1) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
                goto L_1ECC62C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveToAbandonedShip>b__16_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            *(0x3B0A86F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            L_1ECC62C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1ECC640;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1ECC640:
            if (MEM64(MEM64(x0 + 0xB8) + 0x50) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x50);
                goto L_1ECC6A8;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = &slot(typeof(System.Func<Unit, bool>));
                goto L_1ECC664;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x21);
            x19 = &slot(typeof(System.Func<Unit, bool>));
            L_1ECC664:
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1ECC6B8;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveToAbandonedShip>b__16_0()));
            MEM64(MEM64(MEM64(x21) + 0xB8) + 0x50) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x21) + 0xB8) + 0x50), x0);
            x19 = x0;
            L_1ECC6A8:
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveToRandomUnit(x19); // tail call
            return;
            L_1ECC6B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECC6BC Offset: 0x1ECC6BC
        public static void MoveToRandomStationPurpose(StationPurpose stationPurpose)
        {
            if ((*(0x3B0A870) & 1) != 0) {
                x19 = stationPurpose;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1ECC6FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A870) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1ECC6FC:
            t1 = Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.GetRandomUnitWithStationPurpose(stationPurpose);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1ECC71C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1ECC71C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1ECC7C0;
            if (x20 == 0) {
                x0 = t2;
                goto L_1ECC7D8;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1B8))(x20, MEM64(MEM64(x20) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B080F3) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x19 = MEM64(x20 + 0x20);
                goto L_1ECC774;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B080F3) = 1;
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x19 = MEM64(x20 + 0x20);
            L_1ECC774:
            local_8 = 0;
            local_10 = 0;
            local_18 = 0;
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveLocalUnitToSectorPosition(x19, (sp + 8), x2);
            L_1ECC7C0:
            return;
            L_1ECC7D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECC9C0 Offset: 0x1ECC9C0
        public static void MoveLocalUnitToCurrentTarget()
        {
            if ((*(0x3B0A871) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ECCA20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInParent<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Wormhole>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A871) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ECCA20:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1ECCA30;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1ECCA30:
            if (*(0x3B067FB) != 0) goto L_1ECCA50;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1ECCA50:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1ECCA64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1ECCA64:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECCBF0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) == 0) goto L_1ECCBF0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1ECCA94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x480) + 0x178);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1ECCA94:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1ECCBD8;
            if (x20 == 0) {
                x0 = t1;
                goto L_1ECCBF0;
            }
            t2 = UnityEngine.Component.GetComponentInParent<object>(x20);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t2;
                goto L_1ECCAD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t2;
            L_1ECCAD8:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_1ECCBD8;
            t4 = UnityEngine.Component.GetComponent<object>(x20);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t4;
                goto L_1ECCB18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t4;
            L_1ECCB18:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            t6 = UnityEngine.Component.get_transform(x20);
            if (t6 == 0) {
                x0 = t6;
                goto L_1ECCBF0;
            }
            t7 = UnityEngine.Transform.get_position(t6);
            if (*(0x3B080F3) != 0) {
                f10 = f2;
                f11 = ((t5 & 1) != 0 ? 0x43960000 : 0x42c80000);
                f8 = f0;
                f9 = f1;
                x0 = t7;
                goto L_1ECCB84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B080F3) = 1;
            f10 = f2;
            f11 = ((t5 & 1) != 0 ? 0x43960000 : 0x42c80000);
            f8 = f0;
            f9 = f1;
            L_1ECCB84:
            if (x19 == 0) goto L_1ECCBF0;
            Pixelfactor.IP.Engine.Sector.ToLocalPosition(x19, 0);
            local_8 = 0;
            local_10 = 0;
            local_18 = 0;
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveLocalUnitToSectorPosition(x19, (sp + 8), x2);
            L_1ECCBD8:
            return;
            L_1ECCBF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECC7DC Offset: 0x1ECC7DC
        public static Unit GetRandomUnitWithStationPurpose(StationPurpose stationPurpose)
        {
            if ((*(0x3B0A872) & 1) != 0) {
                x20 = stationPurpose;
                x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass19_0));
                goto L_1ECC874;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass19_0.<GetRandomUnitWithStationPurpose>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass19_0.<GetRandomUnitWithStationPurpose>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass19_0));
            *(0x3B0A872) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass19_0));
            L_1ECC874:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1ECC9BC;
            System.Object.ctor(x0);
            MEM32(x0 + 0x18) = stationPurpose;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Unit>));
            if (x0 == 0) goto L_1ECC9BC;
            System.Collections.Generic.List<object>.ctor(x0, 0x50);
            MEM64(x0 + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x20 = (x0 + 0x10);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ECC8E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x20 = (x0 + 0x10);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ECC8E8:
            if (*(0x3B067FB) != 0) goto L_1ECC908;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1ECC908:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x23 = &slot(typeof(System.Action<Unit>));
                goto L_1ECC924;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x23 = &slot(typeof(System.Action<Unit>));
            L_1ECC924:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1ECC9BC;
            System.Action<object>.ctor(x0, x19, methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass19_0.<GetRandomUnitWithStationPurpose>b__0()));
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_1ECC9BC;
            System.Func<object, bool>.ctor(x0, x19, methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass19_0.<GetRandomUnitWithStationPurpose>b__1()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECC9BC;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnitsWithPredicate(MEM64(MEM64(x0 + 0xB8) + 0x10), x0, x0);
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(x20)); // tail call
            L_1ECC9BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECC084 Offset: 0x1ECC084
        public static Unit GetRandomUnitOfType(UnitType unitType)
        {
            if ((*(0x3B0A873) & 1) != 0) {
                x20 = unitType;
                x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass20_0));
                goto L_1ECC11C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass20_0.<GetRandomUnitOfType>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass20_0.<GetRandomUnitOfType>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass20_0));
            *(0x3B0A873) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass20_0));
            L_1ECC11C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1ECC264;
            System.Object.ctor(x0);
            MEM32(x0 + 0x18) = unitType;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Unit>));
            if (x0 == 0) goto L_1ECC264;
            System.Collections.Generic.List<object>.ctor(x0, 0x50);
            MEM64(x0 + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x20 = (x0 + 0x10);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ECC190;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x20 = (x0 + 0x10);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ECC190:
            if (*(0x3B067FB) != 0) goto L_1ECC1B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1ECC1B0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x23 = &slot(typeof(System.Action<Unit>));
                goto L_1ECC1CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x23 = &slot(typeof(System.Action<Unit>));
            L_1ECC1CC:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1ECC264;
            System.Action<object>.ctor(x0, x19, methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass20_0.<GetRandomUnitOfType>b__0()));
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_1ECC264;
            System.Func<object, bool>.ctor(x0, x19, methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass20_0.<GetRandomUnitOfType>b__1()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECC264;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnitsWithPredicate(MEM64(MEM64(x0 + 0xB8) + 0x10), x0, x0);
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(x20)); // tail call
            L_1ECC264:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECC3F4 Offset: 0x1ECC3F4
        public static Unit GetRandomUnit(Func<Unit, bool> predicate)
        {
            if ((*(0x3B0A874) & 1) != 0) {
                x20 = predicate;
                x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass21_0));
                goto L_1ECC48C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass21_0.<GetRandomUnit>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass21_0.<GetRandomUnit>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass21_0));
            *(0x3B0A874) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass21_0));
            L_1ECC48C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1ECC5E0;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = predicate;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), predicate);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Unit>));
            if (x0 == 0) goto L_1ECC5E0;
            System.Collections.Generic.List<object>.ctor(x0, 0x50);
            MEM64(x0 + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x20 = (x0 + 0x10);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ECC50C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x20 = (x0 + 0x10);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ECC50C:
            if (*(0x3B067FB) != 0) goto L_1ECC52C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1ECC52C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x23 = &slot(typeof(System.Action<Unit>));
                goto L_1ECC548;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x23 = &slot(typeof(System.Action<Unit>));
            L_1ECC548:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1ECC5E0;
            System.Action<object>.ctor(x0, x19, methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass21_0.<GetRandomUnit>b__0()));
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Unit, bool>));
            if (x0 == 0) goto L_1ECC5E0;
            System.Func<object, bool>.ctor(x0, x19, methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c__DisplayClass21_0.<GetRandomUnit>b__1()));
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECC5E0;
            Pixelfactor.IP.Engine.EngineASX.EnumerateUnitsWithPredicate(MEM64(MEM64(x0 + 0xB8) + 0x10), x0, x0);
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(x20)); // tail call
            L_1ECC5E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECB358 Offset: 0x1ECB358
        public static Unit GetRandomShipFromFactionType(FactionType factionType, Func<Unit, bool> predicate)
        {
            if ((*(0x3B0A875) & 1) != 0) {
                x1 = predicate;
                x19 = 0x3b0a000;
                x20 = predicate;
                x21 = factionType;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ECB440;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A875) = 1;
            x19 = 0x3b0a000;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ECB440:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1ECB460;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1ECB460:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1ECB480;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1ECB480:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1ECB494;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1ECB494:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ECB764;
            }
            Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Unit>));
            if (x0 == 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<Unit>));
                goto L_1ECB764;
            }
            System.Collections.Generic.List<object>.ctor(x0, 0x64);
            if (MEM8(x23 + 0x7FB) != 0) {
                x19 = x0;
                goto L_1ECB4F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x19 = x0;
            L_1ECB4F0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1ECB504;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1ECB504:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECB764;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1ECB764;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(System.Collections.Generic.List<Unit>.Add()));
            x26 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            L_1ECB56C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1ECB6E4;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_1ECB758;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_18, 1);
            if (t3 == 0) {
                x0 = t3;
                goto L_1ECB56C;
            }
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t3);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_1ECB5B0:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1ECB680;
            }
            if (x22 == 0) {
                x0 = t5;
                goto L_1ECB698;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0xA8);
                goto L_1ECB5DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(x22 + 0xA8);
            L_1ECB5DC:
            t6 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1ECB5B0;
            }
            if (MEM64(x22 + 0xA8) == 0) {
                x0 = t6;
                goto L_1ECB6A0;
            }
            if (MEM32(MEM64(x22 + 0xA8) + 0x1B4) != factionType) {
                x0 = t6;
                goto L_1ECB5B0;
            }
            if (predicate == 0) {
                x0 = t6;
                goto L_1ECB620;
            }
            t7 = INDIRECT_CALL(MEM64(predicate + 0x18))(MEM64(predicate + 0x40), x22, MEM64(predicate + 0x28), x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1ECB5B0;
            }
            x0 = t7;
            L_1ECB620:
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) goto L_1ECB6A8;
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x9 = MEM64(x25);
                goto L_1ECB664;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), x22);
            goto L_1ECB5B0;
            L_1ECB664:
            System.Collections.Generic.List<object>.AddWithResize(x19, x22);
            goto L_1ECB5B0;
            L_1ECB680:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x22 = 0;
                goto L_1ECB56C;
            }
            x22 = 0;
            goto L_1ECB75C;
            L_1ECB698:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ECB758;
            L_1ECB6A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ECB758;
            L_1ECB6A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ECB758;
            L_1ECB6E4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1ECB6F8:
            t8 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(x19);
            return t8;
            L_1ECB758:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ECB75C:
            il2cpp_helper_0xAF5570(x22);
            L_1ECB764:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ECB788;
            L_1ECB788:
            if (x1 != 1) goto L_1ECB7BC;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t9) == 0) goto L_1ECB6F8;
            il2cpp_helper_0xAF5570(MEM64(t9));
            L_1ECB7BC:
            x19 = x0;
            x20 = 0;
            goto L_1ECB7CC;
            L_1ECB7CC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_1ECB7EC;
            _Unwind_Resume(x19);
            L_1ECB7EC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1ECBBB8 Offset: 0x1ECBBB8
        public static Unit GetRandomShipFromFactionStrategy(FactionStrategy factionStrategy)
        {
            if ((*(0x3B0A876) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<Unit>));
                x20 = factionStrategy;
                goto L_1ECBCA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A876) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<Unit>));
            L_1ECBCA8:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_1ECBFE0;
            System.Collections.Generic.List<object>.ctor(x0, 0x64);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ECBCF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ECBCF4:
            if (*(0x3B067FB) != 0) goto L_1ECBD14;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1ECBD14:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1ECBD28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1ECBD28:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECBFE0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1ECBFE0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x24 = &slot(methodof(System.Collections.Generic.List<Unit>.Add()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x27 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x28 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_1ECBD98:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1ECBF60;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_1ECBFD4;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_18, 1);
            if (t3 == 0) {
                x0 = t3;
                goto L_1ECBD98;
            }
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t3);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_1ECBDDC:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1ECBEEC;
            }
            if (x21 == 0) {
                x0 = t5;
                goto L_1ECBF04;
            }
            if (MEM32(local_b0 + 0xE0) != 0) {
                x22 = MEM64(x21 + 0xA8);
                goto L_1ECBE08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x22 = MEM64(x21 + 0xA8);
            L_1ECBE08:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1ECBDDC;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1ECBE2C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1ECBE2C:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x21);
            if (MEM32(local_b0 + 0xE0) != 0) {
                x22 = t7;
                goto L_1ECBE4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x22 = t7;
            L_1ECBE4C:
            t8 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1ECBDDC;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1ECBE70;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1ECBE70:
            t9 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x21);
            if (t9 == 0) {
                x0 = t9;
                goto L_1ECBF0C;
            }
            if (MEM32(t9 + 0x40) != factionStrategy) {
                x0 = t9;
                goto L_1ECBDDC;
            }
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x0 = t9;
                goto L_1ECBF14;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x9 = MEM64(x24);
                goto L_1ECBED0;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), x21);
            goto L_1ECBDDC;
            L_1ECBED0:
            System.Collections.Generic.List<object>.AddWithResize(x19, x21);
            goto L_1ECBDDC;
            L_1ECBEEC:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x21 = 0;
                goto L_1ECBD98;
            }
            x21 = 0;
            goto L_1ECBFD8;
            L_1ECBF04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ECBFD4;
            L_1ECBF0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ECBFD4;
            L_1ECBF14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ECBFD4;
            L_1ECBF60:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_1ECBF74:
            t10 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(x19);
            return t10;
            L_1ECBFD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ECBFD8:
            il2cpp_helper_0xAF5570(x21);
            L_1ECBFE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ECC004;
            L_1ECC004:
            if (x1 != 1) goto L_1ECC038;
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t11) == 0) goto L_1ECBF74;
            il2cpp_helper_0xAF5570(MEM64(t11));
            L_1ECC038:
            x19 = x0;
            x20 = 0;
            goto L_1ECC048;
            L_1ECC048:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_1ECC068;
            _Unwind_Resume(x19);
            L_1ECC068:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1ECCC0C Offset: 0x1ECCC0C
        public static void MoveLocalUnitToAnotherSector()
        {
            if ((*(0x3B0A877) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ECCC98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveLocalUnitToAnotherSector>b__24_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("No other sectors were found" /* string literal */);
            *(0x3B0A877) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ECCC98:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1ECCCA8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1ECCCA8:
            if (*(0x3B067FB) != 0) goto L_1ECCCC8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1ECCCC8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1ECCCDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1ECCCDC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECCE84;
            if (MEM32(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c);
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                x22 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
                goto L_1ECCD08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            x0 = typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c);
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
            x22 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            L_1ECCD08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x58) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x58);
                goto L_1ECCD70;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Sector, bool>));
                goto L_1ECCD2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<Sector, bool>));
            L_1ECCD2C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1ECCE84;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveLocalUnitToAnotherSector>b__24_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x58) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x58), x0);
            x20 = x0;
            L_1ECCD70:
            t1 = System.Linq.Enumerable.Where<object>(x19, x20);
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                goto L_1ECCDB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            L_1ECCDB8:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_1ECCE14;
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSafeDeploymentSectorPosition(x19, 0, 0, x3);
            local_8 = 0;
            local_10 = 0;
            local_18 = 0;
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveLocalUnitToSectorPosition(x19, (sp + 8), x2);
            return;
            L_1ECCE14:
            if (*(0x3B067FC) != 0) goto L_1ECCE34;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1ECCE34:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_1ECCE84;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "No other sectors were found" /* string literal */, 1, 0, 1, 0, 0x202); // tail call
            return;
            L_1ECCE84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECCE88 Offset: 0x1ECCE88
        public static void MoveLocalUnitToFringeSector()
        {
            if ((*(0x3B0A878) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ECCF08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveLocalUnitToFringeSector>b__25_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            *(0x3B0A878) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ECCF08:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1ECCF18;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1ECCF18:
            if (*(0x3B067FB) != 0) goto L_1ECCF38;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1ECCF38:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1ECCF4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1ECCF4C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECD084;
            if (MEM32(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c);
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                x22 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
                goto L_1ECCF78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            x0 = typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c);
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
            x22 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            L_1ECCF78:
            if (MEM64(MEM64(x0 + 0xB8) + 0x60) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x60);
                goto L_1ECCFE0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Sector, bool>));
                goto L_1ECCF9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<Sector, bool>));
            L_1ECCF9C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1ECD084;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveLocalUnitToFringeSector>b__25_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x60) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x60), x0);
            x20 = x0;
            L_1ECCFE0:
            t1 = System.Linq.Enumerable.Where<object>(x19, x20);
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                goto L_1ECD028;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            L_1ECD028:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_1ECD088;
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSafeDeploymentSectorPosition(x19, 0, 0, x3);
            local_8 = 0;
            local_10 = 0;
            local_18 = 0;
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveLocalUnitToSectorPosition(x19, (sp + 8), x2);
            return;
            L_1ECD084:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ECD088:
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Couldn't find another sector" /* string literal */);
            System.Exception.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveLocalUnitToFringeSector()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1ECD0D4 Offset: 0x1ECD0D4
        public static void MoveLocalUnitToPlanetSector()
        {
            if ((*(0x3B0A879) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ECD154;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveLocalUnitToPlanetSector>b__26_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            *(0x3B0A879) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ECD154:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1ECD164;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1ECD164:
            if (*(0x3B067FB) != 0) goto L_1ECD184;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1ECD184:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1ECD198;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1ECD198:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ECD2D0;
            if (MEM32(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c);
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                x22 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
                goto L_1ECD1C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            x0 = typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c);
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
            x22 = &slot(typeof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c));
            L_1ECD1C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x68) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x68);
                goto L_1ECD22C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<Sector, bool>));
                goto L_1ECD1E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<Sector, bool>));
            L_1ECD1E8:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1ECD2D0;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.<>c.<MoveLocalUnitToPlanetSector>b__26_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x68) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x68), x0);
            x20 = x0;
            L_1ECD22C:
            t1 = System.Linq.Enumerable.Where<object>(x19, x20);
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t2;
                goto L_1ECD274;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t2;
            L_1ECD274:
            t3 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t3 & 1) == 0) goto L_1ECD2D4;
            Pixelfactor.IP.Engine.SectorExtensions.GetRandomSafeDeploymentSectorPosition(x19, 0, 0, x3);
            local_8 = 0;
            local_10 = 0;
            local_18 = 0;
            Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveLocalUnitToSectorPosition(x19, (sp + 8), x2);
            return;
            L_1ECD2D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ECD2D4:
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Couldn't find another sector" /* string literal */);
            System.Exception.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Testing.MovePlayer.MovePlayerTestUtils.MoveLocalUnitToPlanetSector()));
            il2cpp_helper_0xB0EA70(x0);
        }
    }
}
