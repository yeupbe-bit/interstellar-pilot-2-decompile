// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud
// TypeDefIndex: 696
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud
{
    public class HudScanner : MonoBehaviour
    {
        // ---- Fields ----
        private static List<Unit> units; // 0x0

        // ---- Methods ----

        // RVA: 0x21F144C Offset: 0x21F144C
        public void PopulateSceneUnitCache(LayerMask layerMask, List<HudScannerUnit> unitCache)
        {
            if ((*(0x3B0C5DE) & 1) != 0) {
                x1 = layerMask;
                x19 = unitCache;
                x2 = unitCache;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21F1550;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScanner));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudScannerUnit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudScannerUnit>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C5DE) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21F1550:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21F1570;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21F1570:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21F1590;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21F1590:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21F15A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21F15A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21F1A84;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (unitCache == 0) {
                x0 = t1;
                goto L_21F1A84;
            }
            MEM32(unitCache + 0x18) = 0;
            MEM32(unitCache + 0x1C) = (MEM32(unitCache + 0x1C) + 1);
            if (MEM32(unitCache + 0x18) < 1) {
                x2 = MEM32(unitCache + 0x18);
                x20 = t1;
                x28 = &slot(typeof(UnityEngine.Object));
                goto L_21F15EC;
            }
            System.Array.Clear(MEM64(unitCache + 0x10), 0, MEM32(unitCache + 0x18));
            x20 = t1;
            x28 = &slot(typeof(UnityEngine.Object));
            L_21F15EC:
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_21F15FC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_21F15FC:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) != 0) goto L_21F1A5C;
            if (x20 == 0) {
                x0 = t2;
                goto L_21F1A84;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0xA8);
                goto L_21F1628;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x21 = MEM64(x20 + 0xA8);
            L_21F1628:
            t3 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t3 & 1) != 0) goto L_21F1A5C;
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x20);
                x22 = MEM64(x20 + 0xA8);
                goto L_21F1654;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x21 = MEM64(x20 + 0x20);
            x22 = MEM64(x20 + 0xA8);
            L_21F1654:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_21F1A5C;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScanner) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Hud.HudScanner);
                x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScanner));
                goto L_21F1684;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScanner));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Hud.HudScanner);
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScanner));
            L_21F1684:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_21F1A84;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_21F16B4;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_21F16B4:
            if (x22 == 0) goto L_21F1A84;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x23 = MEM64(MEM64(MEM64(x25) + 0xB8));
                x24 = MEM64(x22 + 0xA0);
                x26 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21F16E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x23 = MEM64(MEM64(MEM64(x25) + 0xB8));
            x24 = MEM64(x22 + 0xA0);
            x26 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21F16E0:
            if (*(0x3B07B16) != 0) {
                x27 = 0x3b07000;
                goto L_21F1700;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x27 = 0x3b07000;
            L_21F1700:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_21F1714;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_21F1714:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21F1A84;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21F1A84;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) == 0) goto L_21F1A84;
            local_68 = 0;
            System.Nullable<float>.ctor((sp + 0x68), methodof(System.Nullable<float>..ctor()));
            if (x24 == 0) goto L_21F1A84;
            Pixelfactor.IP.Engine.Factions.FactionIntel.GetDiscoveredUnitIdsInSectorNonAlloc(x24, x21, x23, 0);
            if (MEM64(MEM64(MEM64(x25) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x25) + 0xB8));
                goto L_21F1A84;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x25) + 0xB8)));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t5;
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List<HudScannerUnit>.Add()));
            x27 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            L_21F17BC:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_21F1920;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_21F17E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_21F17E0:
            t7 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_21F17BC;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_21F1804;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_21F1804:
            t8 = UnityEngine.Object.op_Inequality(x23, x20);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_21F17BC;
            }
            if (x23 == 0) {
                x0 = t8;
                goto L_21F1A90;
            }
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x24 = MEM64(x23 + 0x70);
                goto L_21F1830;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x24 = MEM64(x23 + 0x70);
            L_21F1830:
            t9 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_21F17BC;
            }
            t10 = Pixelfactor.IP.Engine.Unit.IsTargettable(x23, x22);
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_21F17BC;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(x23) + 0x1B8))(x23, MEM64(MEM64(x23) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t12 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1B8))(x20, MEM64(MEM64(x20) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t13 = Pixelfactor.Maths.GetDistanceIgnoreY(0, x1);
            local_8 = x23;
            local_10 = 0;
            IL2CPP_WRITE_BARRIER((sp + 8), x23);
            local_10 = t13;
            MEM32(unitCache + 0x1C) = (MEM32(unitCache + 0x1C) + 1);
            if (MEM64(unitCache + 0x10) == 0) {
                x1 = x23;
                x2 = t13;
                goto L_21F1A94;
            }
            if (MEM64(unitCache + 0x18) >= MEM32(MEM64(unitCache + 0x10) + 0x18)) {
                x1 = x23;
                x2 = t13;
                x9 = MEM64(x26);
                goto L_21F1908;
            }
            MEM32(unitCache + 0x18) = (MEM64(unitCache + 0x18) + 1);
            MEM64((MEM64(unitCache + 0x10) + MEM64(unitCache + 0x18)) + 0x20) = x23;
            MEM64(((MEM64(unitCache + 0x10) + MEM64(unitCache + 0x18)) + 0x20) + 0x8) = t13;
            IL2CPP_WRITE_BARRIER(((MEM64(unitCache + 0x10) + MEM64(unitCache + 0x18)) + 0x20), 0);
            goto L_21F17BC;
            L_21F1908:
            System.Collections.Generic.List<HudScannerUnit>.AddWithResize(unitCache, x1);
            goto L_21F17BC;
            L_21F1920:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_21F192C:
            if (x21 == 0) goto L_21F1A84;
            t14 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(x21, 0x800);
            if (t14 == 0) goto L_21F1A5C;
            t15 = System.Collections.Generic.HashSet<object>.GetEnumerator(t14);
            local_20 = x23;
            local_30 = local_18;
            x0 = t15;
            L_21F1968:
            t16 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t16 & 1) == 0) {
                x0 = t16;
                goto L_21F1A48;
            }
            if (x21 == 0) {
                x0 = t16;
                goto L_21F1A88;
            }
            t17 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x1B8))(x21, MEM64(MEM64(x21) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t18 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1B8))(x20, MEM64(MEM64(x20) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t19 = Pixelfactor.Maths.GetDistanceIgnoreY(0, x1);
            local_8 = x21;
            local_10 = 0;
            IL2CPP_WRITE_BARRIER((sp + 8), x21);
            local_10 = t19;
            MEM32(unitCache + 0x1C) = (MEM32(unitCache + 0x1C) + 1);
            if (MEM64(unitCache + 0x10) == 0) {
                x1 = x21;
                x2 = t19;
                goto L_21F1A8C;
            }
            if (MEM64(unitCache + 0x18) >= MEM32(MEM64(unitCache + 0x10) + 0x18)) {
                x1 = x21;
                x2 = t19;
                x9 = MEM64(x26);
                goto L_21F1A30;
            }
            MEM32(unitCache + 0x18) = (MEM64(unitCache + 0x18) + 1);
            MEM64((MEM64(unitCache + 0x10) + MEM64(unitCache + 0x18)) + 0x20) = x21;
            MEM64(((MEM64(unitCache + 0x10) + MEM64(unitCache + 0x18)) + 0x20) + 0x8) = t19;
            IL2CPP_WRITE_BARRIER(((MEM64(unitCache + 0x10) + MEM64(unitCache + 0x18)) + 0x20), 0);
            goto L_21F1968;
            L_21F1A30:
            System.Collections.Generic.List<HudScannerUnit>.AddWithResize(unitCache, x1);
            goto L_21F1968;
            L_21F1A48:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_21F1A5C:
            return;
            L_21F1A84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21F1A88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21F1A8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21F1A90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21F1A94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21F1AE4;
            L_21F1AE4:
            if (x1 != 1) {
                x22 = x0;
                goto L_21F1B1C;
            }
            t20 = __cxa_begin_catch(x0);
            t21 = __cxa_end_catch(t20);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t20) == 0) goto L_21F192C;
            il2cpp_helper_0xAF5570(MEM64(t20));
            x22 = x0;
            L_21F1B1C:
            x23 = 0;
            goto L_21F1B28;
            L_21F1B28:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x23 == 0) goto L_21F1BA4;
            il2cpp_helper_0xAF5570(x23);
            if (x1 != 1) {
                x22 = x0;
                goto L_21F1B80;
            }
            t22 = __cxa_begin_catch(x0);
            t23 = __cxa_end_catch(t22);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t22) == 0) goto L_21F1A5C;
            il2cpp_helper_0xAF5570(MEM64(t22));
            x22 = x0;
            L_21F1B80:
            x19 = 0;
            goto L_21F1B8C;
            L_21F1B8C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x19 != 0) goto L_21F1BAC;
            L_21F1BA4:
            _Unwind_Resume(x22);
            L_21F1BAC:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21F2544 Offset: 0x21F2544
        private static void AddedOwnedAlliedOrDiscoveredUnitIfNeeded(LayerMask layerMask, List<Unit> unitCache, Unit localUnit, Faction localFaction, Unit targetUnit)
        {
            local_8 = layerMask;
            if ((*(0x3B0C5DF) & 1) != 0) {
                x1 = unitCache;
                x19 = targetUnit;
                x2 = localUnit;
                x20 = unitCache;
                x21 = localFaction;
                x22 = localUnit;
                x23 = &slot(typeof(UnityEngine.Object));
                x3 = localFaction;
                x4 = targetUnit;
                goto L_21F25A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C5DF) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_21F25A8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_21F25B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_21F25B8:
            t1 = UnityEngine.Object.op_Inequality(targetUnit, 0);
            if ((t1 & 1) == 0) goto L_21F2700;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_21F25DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_21F25DC:
            t2 = UnityEngine.Object.op_Inequality(targetUnit, localUnit);
            if ((t2 & 1) == 0) goto L_21F2700;
            if (targetUnit == 0) {
                x0 = t2;
                goto L_21F26E4;
            }
            t3 = UnityEngine.Component.get_gameObject(targetUnit);
            if (t3 == 0) {
                x0 = t3;
                goto L_21F26E4;
            }
            t4 = UnityEngine.GameObject.get_layer(t3);
            t5 = Pixelfactor.IP.UnityObjectHelper.LayerMaskContainsLayer((sp + 8), t4);
            if ((t5 & 1) == 0) goto L_21F2700;
            t6 = Pixelfactor.IP.Engine.Unit.IsTargettable(targetUnit, localFaction);
            if ((t6 & 1) == 0) goto L_21F2700;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_21F264C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21F264C:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.IsOwnedByPlayerOrAllied(targetUnit);
            if ((t7 & 1) == 0) {
                x22 = &slot(methodof(System.Collections.Generic.List<Unit>.Add()));
                goto L_21F26AC;
            }
            if (unitCache == 0) {
                x0 = t7;
                goto L_21F26E4;
            }
            x0 = t7;
            x22 = &slot(methodof(System.Collections.Generic.List<Unit>.Add()));
            L_21F2668:
            MEM32(unitCache + 0x1C) = (MEM32(unitCache + 0x1C) + 1);
            if (MEM64(unitCache + 0x10) == 0) goto L_21F26E4;
            if (MEM64(unitCache + 0x18) >= MEM32(MEM64(unitCache + 0x10) + 0x18)) {
                x9 = MEM64(x22);
                goto L_21F26E8;
            }
            MEM32(unitCache + 0x18) = (MEM64(unitCache + 0x18) + 1);
            MEM64((MEM64(unitCache + 0x10) + MEM64(unitCache + 0x18)) + 0x20) = targetUnit;
            IL2CPP_WRITE_BARRIER(((MEM64(unitCache + 0x10) + MEM64(unitCache + 0x18)) + 0x20), targetUnit);
            goto L_21F2700;
            L_21F26AC:
            t8 = INDIRECT_CALL(MEM64(MEM64(targetUnit) + 0x178))(targetUnit, MEM64(MEM64(targetUnit) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t8 & 1) == 0) goto L_21F2700;
            if (localFaction == 0) {
                x0 = t8;
                goto L_21F26E4;
            }
            if (MEM64(localFaction + 0xA0) == 0) {
                x0 = MEM64(localFaction + 0xA0);
                goto L_21F26E4;
            }
            t9 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscoveredOrOwned(MEM64(localFaction + 0xA0), targetUnit, 0);
            if ((t9 & 1) == 0) goto L_21F2700;
            if (unitCache != 0) {
                x0 = t9;
                goto L_21F2668;
            }
            x0 = t9;
            L_21F26E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21F26E8:
            System.Collections.Generic.List<object>.AddWithResize(unitCache, targetUnit);
            L_21F2700:
            return;
        }

        // RVA: 0x21F2714 Offset: 0x21F2714
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21F271C Offset: 0x21F271C
        private static void .cctor()
        {
            if ((*(0x3B0C5E0) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<Unit>));
                goto L_21F2764;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScanner));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            *(0x3B0C5E0) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Unit>));
            L_21F2764:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21F27B4;
            System.Collections.Generic.List<object>.ctor(x0, 0x1e);
            MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScanner) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.UI.Screens.Hud.HudScanner) + 0xB8), x0); // tail call
            return;
            L_21F27B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
