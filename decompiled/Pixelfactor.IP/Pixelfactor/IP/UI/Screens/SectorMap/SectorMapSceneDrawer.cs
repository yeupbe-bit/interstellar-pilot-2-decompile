// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.SectorMap
// TypeDefIndex: 529
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.SectorMap
{
    public class SectorMapSceneDrawer : MonoBehaviour
    {
        // ---- Fields ----
        public SectorMapGridLineItem MajorGridLinePrefab; // 0x18
        public SectorMapGridLineItem MinorGridLinePrefab; // 0x20
        public SectorMapScanRangeItem ScanRangeItemPrefab; // 0x28
        public Sector Sector; // 0x30
        public SectorMap SectorMap; // 0x38
        public SectorMapUnitItem UnitWidgetPrefab; // 0x40
        private static List<Unit> unitCache; // 0x0

        // ---- Methods ----

        // RVA: 0x21C0E2C Offset: 0x21C0E2C
        public bool get_ShowUnitLabels()
        {
            if (this.SectorMap == 0) {
                x0 = this;
                goto L_21C0E4C;
            }
            if (MEM64(this.SectorMap + 0x28) == 0) goto L_21C0E4C;
            return MEM8(MEM64(this.SectorMap + 0x28) + 0x118);
            L_21C0E4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C0E50 Offset: 0x21C0E50
        public EngineASX get_Eng()
        {
            if ((*(0x3B0C3B9) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21C0E80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C3B9) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21C0E80:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21C0E90;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21C0E90:
            if (*(0x3B067FB) != 0) goto L_21C0EB0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21C0EB0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21C0EC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21C0EC4:
            return MEM64(MEM64(x0 + 0xB8) + 0x10);
        }

        // RVA: 0x21BE878 Offset: 0x21BE878
        public void RebuildMap()
        {
            if ((*(0x3B0C3BA) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0c000;
                goto L_21BE968;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.Engine.UnitType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitType));
            *(0x3B0C3BA) = 1;
            x20 = 0x3b0c000;
            L_21BE968:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21BEF38;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.ClearItems(this.SectorMap);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.CreateGridLines(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.Sector;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21BE9A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.Sector;
            x23 = &slot(typeof(UnityEngine.Object));
            L_21BE9A0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21BEF0C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.SectorMap;
                goto L_21BE9C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.SectorMap;
            L_21BE9C8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21BEF0C;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer);
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer));
                goto L_21BE9F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer));
            x0 = typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer);
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer));
            L_21BE9F8:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_21BEF38;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                goto L_21BEA28;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            L_21BEA28:
            if (this.SectorMap == 0) goto L_21BEF38;
            if (MEM8(this.SectorMap + 0x18) == 0) goto L_21BEC84;
            if (MEM32(typeof(System.Type) + 0xE0) != 0) {
                x20 = typevar(Pixelfactor.IP.Engine.UnitType);
                x21 = &slot(typeof(System.Enum));
                goto L_21BEA64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x20 = typevar(Pixelfactor.IP.Engine.UnitType);
            x21 = &slot(typeof(System.Enum));
            L_21BEA64:
            t3 = System.Type.GetTypeFromHandle(x20);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_21BEA88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_21BEA88:
            t4 = System.Enum.GetValues(x20);
            if (t4 == 0) {
                x0 = t4;
                goto L_21BEF38;
            }
            t5 = System.Array.GetEnumerator(t4);
            if (t5 == 0) {
                x0 = t5;
                x20 = t5;
                x25 = &slot(typeof(System.IDisposable));
                goto L_21BEF50;
            }
            x0 = t5;
            x20 = t5;
            x22 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.IDisposable));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.UnitType));
            x27 = &slot(methodof(System.Collections.Generic.List<Unit>.AddRange()));
            L_21BEAC8:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21BEAF8;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21BEAE0:
            if (MEM64(x10 - 0x8) == x1) goto L_21BEB08;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21BEAE0;
            }
            L_21BEAF8:
            il2cpp_helper_0xB00148(x20);
            goto L_21BEB14;
            L_21BEB08:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21BEB14:
            t6 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t6 & 1) == 0) goto L_21BEC00;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21BEB54;
            }
            x0 = t6;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_21BEB3C:
            if (MEM64(x10 - 0x8) == x1) goto L_21BEB64;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21BEB3C;
            }
            L_21BEB54:
            il2cpp_helper_0xB00148(x20);
            goto L_21BEB74;
            L_21BEB64:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_21BEB74:
            t7 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t7 == 0) {
                x0 = t7;
                goto L_21BEF2C;
            }
            if (MEM64(MEM64(t7) + 0x40) != MEM64(MEM64(x26) + 0x40)) {
                x0 = t7;
                x1 = MEM64(x26);
                goto L_21BEF28;
            }
            il2cpp_helper_0xB0EA8C(t7);
            t8 = Pixelfactor.IP.Engine.Unit.UnitTypeIsDiscoverable(MEM32(x0));
            if ((t8 & 1) == 0) {
                x0 = t8;
                x21 = MEM32(x0);
                goto L_21BEAC8;
            }
            if (this.Sector == 0) {
                x0 = this.Sector;
                x21 = MEM32(x0);
                goto L_21BEF3C;
            }
            t9 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(this.Sector, MEM32(x0));
            if (t9 == 0) {
                x0 = t9;
                x21 = t9;
                goto L_21BEAC8;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                x21 = t9;
                goto L_21BEBE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            x21 = t9;
            L_21BEBE4:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_21BEF48;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(MEM64(x0 + 0xB8)), x21);
            goto L_21BEAC8;
            L_21BEC00:
            x21 = 0;
            x22 = 6;
            L_21BEC08:
            il2cpp_helper_0xB0EA84(x20);
            if (x0 == 0) goto L_21BEC74;
            if (MEM16(MEM64(x0) + 0x12A) == 0) {
                x1 = MEM64(x25);
                x20 = x0;
                goto L_21BEC4C;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x0) + 0xB0) + 8);
            x20 = x0;
            x8 = MEM64(x0);
            x9 = MEM16(MEM64(x0) + 0x12A);
            L_21BEC34:
            if (MEM64(x10 - 0x8) == x1) goto L_21BEC5C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21BEC34;
            }
            L_21BEC4C:
            il2cpp_helper_0xB00148(x20);
            goto L_21BEC68;
            L_21BEC5C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21BEC68:
            t10 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21BEC74:
            if (x21 != 0) goto L_21BEF54;
            if (x22 == 6) goto L_21BED54;
            if (x22 != 0) goto L_21BEF0C;
            L_21BEC84:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21BEC9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21BEC9C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21BECBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21BECBC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21BECD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21BECD0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21BEF38;
            }
            t11 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t11 == 0) {
                x0 = t11;
                goto L_21BEF38;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                x20 = MEM64(t11 + 0xA0);
                x21 = this.Sector;
                goto L_21BED08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            x20 = MEM64(t11 + 0xA0);
            x21 = this.Sector;
            L_21BED08:
            if (this.SectorMap == 0) goto L_21BEF38;
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.GetTargetPersistTime(this.SectorMap);
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            if (x20 == 0) {
                x25 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_21BEF38;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.GetDiscoveredUnitIdsInSectorNonAlloc(x20, x21, MEM64(MEM64(x0 + 0xB8)), 0);
            x25 = &slot(methodof(System.Nullable<float>..ctor()));
            L_21BED54:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_21BED68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_21BED68:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_21BEF38;
            }
            t12 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x0 + 0xB8)));
            local_20 = 0;
            local_30 = local_18;
            x0 = t12;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            L_21BEDA8:
            t13 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t13 & 1) == 0) {
                x0 = t13;
                goto L_21BEE2C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_21BEDCC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_21BEDCC:
            t14 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_21BEDA8;
            }
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21BEF30;
            }
            t15 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.ShouldShowUnitOnMap(this.SectorMap, x20, this.Sector);
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_21BEDA8;
            }
            if (this.SectorMap == 0) {
                x0 = t15;
                goto L_21BEF40;
            }
            t16 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.ShouldShowScanRangeItemForUnit(t15, x20);
            if ((t16 & 1) == 0) {
                x0 = t16;
                goto L_21BEDA8;
            }
            t17 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.CreateScanRangeItem(this, x1, x20);
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                x1 = t17;
                goto L_21BEF4C;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.AddItem(this.SectorMap, t17);
            goto L_21BEDA8;
            L_21BEE2C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_21BEE4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_21BEE4C:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_21BEF38;
            }
            t18 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x0 + 0xB8)));
            local_20 = 0;
            local_30 = local_18;
            x0 = t18;
            L_21BEE74:
            t19 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t19 & 1) == 0) {
                x0 = t19;
                goto L_21BEEE8;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_21BEE98;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_21BEE98:
            t20 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t20 & 1) == 0) {
                x0 = t20;
                goto L_21BEE74;
            }
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21BEF34;
            }
            t21 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.ShouldShowUnitOnMap(this.SectorMap, x20, this.Sector);
            if ((t21 & 1) == 0) {
                x0 = t21;
                goto L_21BEE74;
            }
            t22 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.CreateUnitWidget(this, this.UnitWidgetPrefab, x20);
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                x1 = t22;
                goto L_21BEF44;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.AddItem(this.SectorMap, t22);
            goto L_21BEE74;
            L_21BEEE8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.ShowUndiscoverableUnitType(this, 0x400);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.ShowUndiscoverableUnitType(this, 0x800);
            L_21BEF0C:
            return;
            L_21BEF28:
            il2cpp_helper_0xB0EE7C(x0);
            L_21BEF2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21BEF30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21BEF34:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21BEF38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21BEF3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21BEF40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21BEF44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21BEF48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21BEF4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21BEF50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21BEF54:
            il2cpp_helper_0xAF5570(x21);
            goto L_21BF06C;
            L_21BF06C:
            if (x1 != 1) {
                x22 = x0;
                goto L_21BF090;
            }
            t23 = __cxa_begin_catch(x0);
            __cxa_end_catch(t23);
            x21 = MEM64(t23);
            x22 = 0;
            goto L_21BEC08;
            L_21BF090:
            x21 = 0;
            L_21BF094:
            il2cpp_helper_0xB0EA84(x20);
            if (x0 == 0) goto L_21BF100;
            if (MEM16(MEM64(x0) + 0x12A) == 0) {
                x1 = MEM64(x25);
                x19 = x0;
                goto L_21BF0D8;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x0) + 0xB0) + 8);
            x19 = x0;
            x8 = MEM64(x0);
            x9 = MEM16(MEM64(x0) + 0x12A);
            L_21BF0C0:
            if (MEM64(x10 - 0x8) == x1) goto L_21BF0E8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21BF0C0;
            }
            L_21BF0D8:
            il2cpp_helper_0xB00148(x19);
            goto L_21BF0F4;
            L_21BF0E8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21BF0F4:
            t24 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21BF100:
            if (x21 != 0) goto L_21BF10C;
            _Unwind_Resume(x22);
            L_21BF10C:
            il2cpp_helper_0xAF5570(x21);
            x22 = x0;
            goto L_21BF094;
        }

        // RVA: 0x21C1250 Offset: 0x21C1250
        public void ShowUndiscoverableUnitType(UnitType unitType)
        {
            if ((*(0x3B0C3BB) & 1) != 0) {
                x1 = unitType;
                x19 = this;
                x20 = unitType;
                x21 = 0x3b0c000;
                goto L_21C12B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3BB) = 1;
            x21 = 0x3b0c000;
            L_21C12B8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.Sector == 0) {
                x0 = this.Sector;
                goto L_21C13B0;
            }
            t1 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(this.Sector, unitType);
            if (t1 == 0) goto L_21C1394;
            t2 = System.Collections.Generic.HashSet<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_21C1314:
            t3 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21C1388;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_21C1338;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_21C1338:
            t4 = UnityEngine.Object.op_Inequality(unitType, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21C1314;
            }
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21C13A8;
            }
            t5 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.ShouldShowUnitOnMap(this.SectorMap, unitType, this.Sector);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_21C1314;
            }
            t6 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.CreateUnitWidget(this, this.UnitWidgetPrefab, unitType);
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                x1 = t6;
                goto L_21C13AC;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.AddItem(this.SectorMap, t6);
            goto L_21C1314;
            L_21C1388:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            L_21C1394:
            return;
            L_21C13A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C13AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C13B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21C13D0;
            L_21C13D0:
            if (x1 != 1) {
                x19 = x0;
                goto L_21C1404;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t7) == 0) goto L_21C1394;
            il2cpp_helper_0xAF5570(MEM64(t7));
            x19 = x0;
            L_21C1404:
            x20 = 0;
            goto L_21C1410;
            L_21C1410:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_21C1428;
            _Unwind_Resume(x19);
            L_21C1428:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21C1190 Offset: 0x21C1190
        public SectorMapItem CreateUnitWidget(SectorMapUnitItem prefab, Unit unit)
        {
            if ((*(0x3B0C3BC) & 1) != 0) {
                x1 = prefab;
                x19 = this;
                x2 = unit;
                x20 = unit;
                x21 = prefab;
                goto L_21C11C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CreateAndActivateItemWidget<SectorMapUnitItem>()));
            *(0x3B0C3BC) = 1;
            L_21C11C8:
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21C124C;
            }
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.GetTransformTargetForUnit(this.SectorMap, unit);
            if (this.SectorMap == 0) {
                x0 = t1;
                goto L_21C124C;
            }
            t2 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CreateAndActivateItemWidget<object>(this.SectorMap, prefab, t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_21C124C;
            }
            MEM64(t2 + 0x30) = unit;
            IL2CPP_WRITE_BARRIER((t2 + 0x30), unit);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.RefreshUnitShowSprite(this, t2);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.RefreshUnitShowLabel(this, t2);
            t3 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x178))(t2, MEM64(MEM64(t2) + 0x180), x2, x3, x4, x5, x6, x7);
            return t2;
            L_21C124C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C10E8 Offset: 0x21C10E8
        public SectorMapScanRangeItem CreateScanRangeItem(SectorMapScanRangeItem prefab, Unit unit)
        {
            if ((*(0x3B0C3BD) & 1) != 0) {
                x0 = this;
                x1 = prefab;
                x19 = unit;
                x2 = unit;
                x21 = this;
                goto L_21C111C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CreateAndActivateItemWidget<SectorMapScanRangeItem>()));
            *(0x3B0C3BD) = 1;
            L_21C111C:
            if (this.SectorMap == 0) goto L_21C118C;
            if (MEM64(this.SectorMap + 0x98) == 0) {
                x0 = MEM64(this.SectorMap + 0x98);
                goto L_21C118C;
            }
            t1 = UnityEngine.Component.get_transform(MEM64(this.SectorMap + 0x98));
            t2 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CreateAndActivateItemWidget<object>(this.SectorMap, this.ScanRangeItemPrefab, t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_21C118C;
            }
            MEM64(t2 + 0x30) = unit;
            IL2CPP_WRITE_BARRIER((t2 + 0x30), unit);
            t3 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x178))(t2, MEM64(MEM64(t2) + 0x180), x2, x3, x4, x5, x6, x7);
            return t2;
            L_21C118C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C147C Offset: 0x21C147C
        public void CreateAndAddGridLine(SectorMapGridLineItem prefab, Vector3 localSectorPosition, SectorMapGridLineItem.OrientationMode orientation)
        {
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.CreateGridLine(this, prefab, localSectorPosition, orientation);
            if (this.SectorMap == 0) {
                x0 = t1;
                goto L_21C14A0;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.AddItem(this.SectorMap, t1); // tail call
            return;
            L_21C14A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C14A4 Offset: 0x21C14A4
        public SectorMapGridLineItem CreateGridLine(SectorMapGridLineItem prefab, Vector3 localSectorPosition, SectorMapGridLineItem.OrientationMode orientation)
        {
            if ((*(0x3B0C3BE) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = prefab;
                x19 = localSectorPosition;
                x2 = localSectorPosition;
                x20 = this;
                x21 = prefab;
                x23 = &slot(typeof(UnityEngine.Object));
                x3 = orientation;
                goto L_21C1504;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CreateAndActivateItemWidget<SectorMapGridLineItem>()));
            *(0x3B0C3BE) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_21C1504:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = this.SectorMap;
                goto L_21C1518;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = this.SectorMap;
            L_21C1518:
            t1 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t1 & 1) != 0) goto L_21C15F0;
            if (this.SectorMap == 0) {
                x0 = t1;
                goto L_21C15EC;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(this.SectorMap + 0x30);
                goto L_21C1548;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(this.SectorMap + 0x30);
            L_21C1548:
            t2 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t2 & 1) != 0) goto L_21C1614;
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21C15EC;
            }
            t3 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CreateAndActivateItemWidget<object>(this.SectorMap, prefab, MEM64(this.SectorMap + 0xA0));
            if (this.SectorMap == 0) {
                x0 = t3;
                goto L_21C15EC;
            }
            if (MEM64(this.SectorMap + 0x30) == 0) {
                x0 = MEM64(this.SectorMap + 0x30);
                goto L_21C15EC;
            }
            t4 = UnityEngine.Component.get_transform(MEM64(this.SectorMap + 0x30));
            if (t4 == 0) {
                x0 = t4;
                goto L_21C15EC;
            }
            t5 = UnityEngine.Transform.get_position(t4);
            if (t3 == 0) {
                x0 = t5;
                goto L_21C15EC;
            }
            MEM32(t3 + 0x30) = localSectorPosition;
            MEM64(t3 + 0x34) = (f10 + f0);
            MEM64(t3 + 0x3C) = (f9 + f1);
            MEM32(t3 + 0x3C) = (f8 + f2);
            t6 = INDIRECT_CALL(MEM64(MEM64(t3) + 0x178))(t3, MEM64(MEM64(t3) + 0x180), x2, x3, x4, x5, x6, x7);
            return t3;
            L_21C15EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C15F0:
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("Missing sector map" /* string literal */);
            x19 = x0;
            goto L_21C1634;
            L_21C1614:
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("Missing sector" /* string literal */);
            x19 = x0;
            L_21C1634:
            il2cpp_helper_0xB0E95C(x0);
            System.Exception.ctor(x19, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.CreateGridLine()));
            il2cpp_helper_0xB0EA70(x19);
        }

        // RVA: 0x21BF3F4 Offset: 0x21BF3F4
        public void Tick()
        {
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.RefreshItemVisibility(this); // tail call
            return;
        }

        // RVA: 0x21C1660 Offset: 0x21C1660
        public void RefreshItemVisibility()
        {
            if ((*(0x3B0C3BF) & 1) != 0) {
                x0 = this;
                x19 = 0x3b0c000;
                x20 = this;
                goto L_21C16D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<SectorMapItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<SectorMapItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapUnitItem));
            *(0x3B0C3BF) = 1;
            x19 = 0x3b0c000;
            L_21C16D4:
            if (this.SectorMap == 0) goto L_21C191C;
            if (MEM64(this.SectorMap + 0x50) == 0) {
                x19 = MEM64(this.SectorMap + 0x50);
                goto L_21C191C;
            }
            if (MEM16(MEM64(MEM64(this.SectorMap + 0x50)) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<SectorMapItem>);
                x19 = MEM64(this.SectorMap + 0x50);
                goto L_21C171C;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<SectorMapItem>);
            x10 = (MEM64(MEM64(MEM64(this.SectorMap + 0x50)) + 0xB0) + 8);
            x19 = MEM64(this.SectorMap + 0x50);
            x8 = MEM64(MEM64(this.SectorMap + 0x50));
            x9 = MEM16(MEM64(MEM64(this.SectorMap + 0x50)) + 0x12A);
            L_21C1704:
            if (MEM64(x10 - 0x8) == x1) goto L_21C172C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C1704;
            }
            L_21C171C:
            il2cpp_helper_0xB00148(x19);
            goto L_21C1738;
            L_21C172C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21C1738:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21C1920;
            }
            x0 = t1;
            x19 = t1;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<SectorMapItem>));
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapUnitItem));
            x26 = &slot(typeof(UnityEngine.Object));
            L_21C1774:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21C17A4;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21C178C:
            if (MEM64(x10 - 0x8) == x1) goto L_21C17B4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C178C;
            }
            L_21C17A4:
            il2cpp_helper_0xB00148(x19);
            goto L_21C17C0;
            L_21C17B4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21C17C0:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21C18A0;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21C1800;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21C17E8:
            if (MEM64(x10 - 0x8) == x1) goto L_21C1810;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C17E8;
            }
            L_21C1800:
            il2cpp_helper_0xB00148(x19);
            goto L_21C181C;
            L_21C1810:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21C181C:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) goto L_21C1844;
            if (MEM8(MEM64(t3) + 0x12C) >= MEM8(MEM64(x25) + 0x12C)) {
                x0 = t3;
                x10 = MEM8(MEM64(x25) + 0x12C);
                x8 = MEM64(x25);
                x9 = MEM64(t3);
                goto L_21C184C;
            }
            L_21C1844:
            x21 = 0;
            goto L_21C1860;
            L_21C184C:
            x21 = (MEM64((MEM64(x9 + 0xC8) + x10) - 0x8) == x8 ? x0 : 0);
            L_21C1860:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_21C1870;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_21C1870:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21C1774;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.RefreshUnitShowLabel(this, x21);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.RefreshUnitShowSprite(this, x21);
            goto L_21C1774;
            L_21C18A0:
            x20 = 0;
            L_21C18A4:
            if (x19 == 0) goto L_21C1900;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21C18D8;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21C18C0:
            if (MEM64(x10 - 0x8) == x1) goto L_21C18E8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C18C0;
            }
            L_21C18D8:
            il2cpp_helper_0xB00148(x19);
            goto L_21C18F4;
            L_21C18E8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21C18F4:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21C1900:
            if (x20 != 0) goto L_21C1924;
            return;
            L_21C191C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C1920:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21C1924:
            il2cpp_helper_0xAF5570(x20);
            goto L_21C1944;
            L_21C1944:
            if (x1 != 1) goto L_21C195C;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_21C18A4;
            L_21C195C:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_21C19C0;
            }
            x20 = 0;
            L_21C1968:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21C1998;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21C1980:
            if (MEM64(x10 - 0x8) == x1) goto L_21C19A8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21C1980;
            }
            L_21C1998:
            il2cpp_helper_0xB00148(x19);
            goto L_21C19B4;
            L_21C19A8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21C19B4:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21C19C0:
            if (x20 != 0) goto L_21C19CC;
            _Unwind_Resume(x0);
            L_21C19CC:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_21C1968;
            goto L_21C19C0;
        }

        // RVA: 0x21BE2E8 Offset: 0x21BE2E8
        public void RefreshUnitLabels()
        {
            if ((*(0x3B0C3C0) & 1) != 0) {
                x0 = this;
                x19 = 0x3b0c000;
                x20 = this;
                goto L_21BE35C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<SectorMapItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<SectorMapItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapUnitItem));
            *(0x3B0C3C0) = 1;
            x19 = 0x3b0c000;
            L_21BE35C:
            if (this.SectorMap == 0) goto L_21BE598;
            if (MEM64(this.SectorMap + 0x50) == 0) {
                x19 = MEM64(this.SectorMap + 0x50);
                goto L_21BE598;
            }
            if (MEM16(MEM64(MEM64(this.SectorMap + 0x50)) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<SectorMapItem>);
                x19 = MEM64(this.SectorMap + 0x50);
                goto L_21BE3A4;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<SectorMapItem>);
            x10 = (MEM64(MEM64(MEM64(this.SectorMap + 0x50)) + 0xB0) + 8);
            x19 = MEM64(this.SectorMap + 0x50);
            x8 = MEM64(MEM64(this.SectorMap + 0x50));
            x9 = MEM16(MEM64(MEM64(this.SectorMap + 0x50)) + 0x12A);
            L_21BE38C:
            if (MEM64(x10 - 0x8) == x1) goto L_21BE3B4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21BE38C;
            }
            L_21BE3A4:
            il2cpp_helper_0xB00148(x19);
            goto L_21BE3C0;
            L_21BE3B4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21BE3C0:
            t1 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_21BE59C;
            }
            x0 = t1;
            x19 = t1;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<SectorMapItem>));
            x25 = &slot(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapUnitItem));
            x26 = &slot(typeof(UnityEngine.Object));
            L_21BE3FC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_21BE42C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21BE414:
            if (MEM64(x10 - 0x8) == x1) goto L_21BE43C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21BE414;
            }
            L_21BE42C:
            il2cpp_helper_0xB00148(x19);
            goto L_21BE448;
            L_21BE43C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21BE448:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21BE51C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21BE488;
            }
            x0 = t2;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21BE470:
            if (MEM64(x10 - 0x8) == x1) goto L_21BE498;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21BE470;
            }
            L_21BE488:
            il2cpp_helper_0xB00148(x19);
            goto L_21BE4A4;
            L_21BE498:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21BE4A4:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) goto L_21BE4CC;
            if (MEM8(MEM64(t3) + 0x12C) >= MEM8(MEM64(x25) + 0x12C)) {
                x0 = t3;
                x10 = MEM8(MEM64(x25) + 0x12C);
                x8 = MEM64(x25);
                x9 = MEM64(t3);
                goto L_21BE4D4;
            }
            L_21BE4CC:
            x21 = 0;
            goto L_21BE4E8;
            L_21BE4D4:
            x21 = (MEM64((MEM64(x9 + 0xC8) + x10) - 0x8) == x8 ? x0 : 0);
            L_21BE4E8:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_21BE4F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_21BE4F8:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21BE3FC;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.RefreshUnitShowLabel(this, x21);
            goto L_21BE3FC;
            L_21BE51C:
            x20 = 0;
            L_21BE520:
            if (x19 == 0) goto L_21BE57C;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21BE554;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21BE53C:
            if (MEM64(x10 - 0x8) == x1) goto L_21BE564;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21BE53C;
            }
            L_21BE554:
            il2cpp_helper_0xB00148(x19);
            goto L_21BE570;
            L_21BE564:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21BE570:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21BE57C:
            if (x20 != 0) goto L_21BE5A0;
            return;
            L_21BE598:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21BE59C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21BE5A0:
            il2cpp_helper_0xAF5570(x20);
            goto L_21BE5BC;
            L_21BE5BC:
            if (x1 != 1) goto L_21BE5D4;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            x0 = t7;
            x20 = MEM64(t6);
            goto L_21BE520;
            L_21BE5D4:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_21BE638;
            }
            x20 = 0;
            L_21BE5E0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_21BE610;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21BE5F8:
            if (MEM64(x10 - 0x8) == x1) goto L_21BE620;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21BE5F8;
            }
            L_21BE610:
            il2cpp_helper_0xB00148(x19);
            goto L_21BE62C;
            L_21BE620:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21BE62C:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21BE638:
            if (x20 != 0) goto L_21BE644;
            _Unwind_Resume(x0);
            L_21BE644:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_21BE5E0;
            goto L_21BE638;
        }

        // RVA: 0x21C1434 Offset: 0x21C1434
        private void RefreshUnitShowSprite(SectorMapUnitItem unitItem)
        {
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.ShouldShowUnitSprite(this, unitItem);
            if (unitItem == 0) {
                x0 = t1;
                goto L_21C1454;
            }
            MEM8(unitItem + 0x3A) = (t1 & 1);
            return;
            L_21C1454:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C1458 Offset: 0x21C1458
        private void RefreshUnitShowLabel(SectorMapUnitItem unitItem)
        {
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.ShouldShowUnitLabel(this, unitItem);
            if (unitItem == 0) {
                x0 = t1;
                goto L_21C1478;
            }
            MEM8(unitItem + 0x39) = (t1 & 1);
            return;
            L_21C1478:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C19E4 Offset: 0x21C19E4
        private bool ShouldShowUnitSprite(SectorMapUnitItem unitItem)
        {
            if ((*(0x3B0C3C1) & 1) != 0) {
                x0 = this;
                x1 = unitItem;
                x19 = unitItem;
                x20 = this;
                goto L_21C1A24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C3C1) = 1;
            L_21C1A24:
            if (unitItem == 0) goto L_21C1B4C;
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21C1B4C;
            }
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.ShouldShowUnitOnMap(this.SectorMap, MEM64(unitItem + 0x30), this.Sector);
            if ((t1 & 1) == 0) goto L_21C1B38;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = MEM64(unitItem + 0x30);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_21C1A5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = MEM64(unitItem + 0x30);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21C1A5C:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.HasSameRootUnitAsPlayer(x21);
            if ((t2 & 1) != 0) goto L_21C1AC8;
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21C1B4C;
            }
            t3 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.ShowUnitAtCurrentZoomLevel(this.SectorMap, MEM64(unitItem + 0x30));
            if ((t3 & 1) != 0) goto L_21C1AC8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(unitItem + 0x30);
                goto L_21C1A94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(unitItem + 0x30);
            L_21C1A94:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.IsPlayerMissionPathTargetOrFirstWaypoint(x21);
            if ((t4 & 1) != 0) goto L_21C1AC8;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(unitItem + 0x30);
                goto L_21C1AB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(unitItem + 0x30);
            L_21C1AB8:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.IsPlayerCustomPathTargetOrFirstWaypointOrPathMarker(x21);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_21C1AD0;
            }
            L_21C1AC8:
            x0 = 1;
            goto L_21C1B3C;
            L_21C1AD0:
            if (this.SectorMap == 0) goto L_21C1B4C;
            if (MEM64(this.SectorMap + 0xC8) == 0) goto L_21C1B38;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unitItem + 0x30);
                goto L_21C1AFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unitItem + 0x30);
            L_21C1AFC:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_21C1B38;
            if (this.SectorMap == 0) {
                x0 = t6;
                goto L_21C1B4C;
            }
            if (MEM64(this.SectorMap + 0xC8) == 0) {
                x0 = t6;
                goto L_21C1B4C;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(this.SectorMap + 0xC8) + 0x18))(MEM64(MEM64(this.SectorMap + 0xC8) + 0x40), MEM64(unitItem + 0x30), MEM64(MEM64(this.SectorMap + 0xC8) + 0x28), x3, x4, x5, x6, x7);
            if ((t7 & 1) != 0) goto L_21C1AC8;
            L_21C1B38:
            x0 = 0;
            L_21C1B3C:
            return x0;
            L_21C1B4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C1B50 Offset: 0x21C1B50
        private bool ShouldShowUnitLabel(SectorMapUnitItem unitItem)
        {
            if ((*(0x3B0C3C2) & 1) != 0) {
                x0 = this;
                x1 = unitItem;
                x19 = unitItem;
                x20 = this;
                goto L_21C1BA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C3C2) = 1;
            L_21C1BA8:
            local_c = 0;
            if (unitItem == 0) goto L_21C1D00;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unitItem + 0x30);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21C1BCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unitItem + 0x30);
            x22 = &slot(typeof(UnityEngine.Object));
            L_21C1BCC:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) != 0) goto L_21C1CE8;
            t2 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.get_ShowUnitLabels(this);
            if ((t2 & 1) == 0) goto L_21C1CE8;
            if (this.SectorMap == 0) {
                x0 = t2;
                goto L_21C1D00;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this.SectorMap + 0xC0);
                goto L_21C1C08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this.SectorMap + 0xC0);
            L_21C1C08:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_21C1C60;
            if (this.SectorMap == 0) {
                x0 = t3;
                goto L_21C1D00;
            }
            if (MEM64(this.SectorMap + 0xC0) == 0) {
                x0 = MEM64(this.SectorMap + 0xC0);
                goto L_21C1D00;
            }
            t4 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(MEM64(this.SectorMap + 0xC0));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(unitItem + 0x30);
                x22 = t4;
                goto L_21C1C4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(unitItem + 0x30);
            x22 = t4;
            L_21C1C4C:
            t5 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t5 & 1) != 0) goto L_21C1CB0;
            L_21C1C60:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = MEM64(unitItem + 0x30);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_21C1C7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = MEM64(unitItem + 0x30);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21C1C7C:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.IsPlayerMissionPathTargetOrFirstWaypoint(x21);
            if ((t6 & 1) != 0) goto L_21C1CB0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(unitItem + 0x30);
                goto L_21C1CA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(unitItem + 0x30);
            L_21C1CA0:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.IsPlayerCustomPathTargetOrFirstWaypointOrPathMarker(x21);
            if ((t7 & 1) == 0) goto L_21C1CB8;
            L_21C1CB0:
            x0 = 1;
            goto L_21C1CEC;
            L_21C1CB8:
            t8 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.ShouldShowUnitBasedOnUnitType(this, unitItem);
            local_c = t8;
            if ((t8 & 0xff) == 0) goto L_21C1CE8;
            t9 = System.Nullable<bool>.get_Value((sp + 12));
            x0 = t9;
            goto L_21C1CEC;
            L_21C1CE8:
            x0 = 0;
            L_21C1CEC:
            return (x0 & 1);
            L_21C1D00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C1D04 Offset: 0x21C1D04
        private Nullable<bool> ShouldShowUnitBasedOnUnitType(SectorMapUnitItem unitItem)
        {
            if ((*(0x3B0C3C3) & 1) != 0) {
                x0 = this;
                x1 = unitItem;
                x19 = this;
                x20 = unitItem;
                goto L_21C1D94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitWaypoint>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C3C3) = 1;
            L_21C1D94:
            local_68 = 0;
            local_40 = f0;
            local_48 = f0;
            local_30 = f0;
            if (this.SectorMap == 0) goto L_21C2150;
            if (MEM64(this.SectorMap + 0xD8) == 0) {
                x23 = &slot(methodof(System.Nullable<bool>..ctor()));
                x8 = this.SectorMap;
                goto L_21C1E08;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.SectorMap + 0xD8) + 0x18))(MEM64(MEM64(this.SectorMap + 0xD8) + 0x40), unitItem, MEM64(MEM64(this.SectorMap + 0xD8) + 0x28), x3, x4, x5, x6, x7);
            local_68 = t1;
            if ((t1 & 0xff) == 0) {
                x0 = t1;
                x23 = &slot(methodof(System.Nullable<bool>..ctor()));
                goto L_21C1E00;
            }
            t2 = System.Nullable<bool>.get_Value((sp + 0x68));
            x0 = t2;
            x23 = &slot(methodof(System.Nullable<bool>..ctor()));
            L_21C1DF0:
            local_6c = 0;
            x1 = (x0 & 1);
            x2 = MEM64(x23);
            goto L_21C2124;
            L_21C1E00:
            if (this.SectorMap == 0) goto L_21C2150;
            x8 = this.SectorMap;
            L_21C1E08:
            if (MEM64(x8 + 0xC8) == 0) {
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_21C1E7C;
            }
            if (unitItem == 0) goto L_21C2150;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unitItem + 0x30);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_21C1E30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unitItem + 0x30);
            x24 = &slot(typeof(UnityEngine.Object));
            L_21C1E30:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_21C1E80;
            if (this.SectorMap == 0) {
                x0 = t3;
                goto L_21C2150;
            }
            if (MEM64(this.SectorMap + 0xC8) == 0) {
                x0 = t3;
                goto L_21C2150;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.SectorMap + 0xC8) + 0x18))(MEM64(MEM64(this.SectorMap + 0xC8) + 0x40), MEM64(unitItem + 0x30), MEM64(MEM64(this.SectorMap + 0xC8) + 0x28), x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) goto L_21C1E80;
            x0 = (sp + 0x6c);
            x1 = 1;
            x2 = MEM64(x23);
            goto L_21C20FC;
            L_21C1E7C:
            if (unitItem == 0) goto L_21C2150;
            L_21C1E80:
            if (MEM64(unitItem + 0x30) == 0) {
                x0 = MEM64(unitItem + 0x30);
                goto L_21C2150;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_UnitType(MEM64(unitItem + 0x30));
            if (t5 <= 2) {
                x0 = t5;
                goto L_21C1F60;
            }
            if (t5 == 8) {
                x0 = t5;
                goto L_21C1FB8;
            }
            if (t5 != 0x800) goto L_21C1FB0;
            if (MEM64(unitItem + 0x30) == 0) {
                x0 = MEM64(unitItem + 0x30);
                goto L_21C2150;
            }
            t6 = UnityEngine.Component.GetComponent<object>(MEM64(unitItem + 0x30));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = t6;
                goto L_21C1ED8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x19 = t6;
            L_21C1ED8:
            t7 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_21C20F0;
            }
            if (x19 == 0) {
                x0 = t7;
                goto L_21C2150;
            }
            if (MEM64(x19 + 0x20) == 0) {
                x0 = MEM64(x19 + 0x20);
                goto L_21C1DF0;
            }
            t8 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_HasWaypoint(MEM64(x19 + 0x20));
            if ((t8 & 1) == 0) goto L_21C2148;
            if (MEM64(x19 + 0x20) == 0) {
                x0 = t8;
                goto L_21C2150;
            }
            local_40 = MEM64(MEM64(x19 + 0x20) + 0x38);
            local_48 = MEM64(MEM64(x19 + 0x20) + 0x48);
            local_30 = MEM64(MEM64(x19 + 0x20) + 0x28);
            System.Nullable<PlayerWaypoint>.get_Value((sp + 0x30));
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_21C1F4C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_21C1F4C:
            t9 = UnityEngine.Object.op_Equality(x19, 0);
            x0 = t9;
            goto L_21C1DF0;
            L_21C1F60:
            if (x0 == 1) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_21C1FCC;
            }
            if (x0 != 2) goto L_21C1FB0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = MEM64(unitItem + 0x30);
                goto L_21C1F8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = MEM64(unitItem + 0x30);
            L_21C1F8C:
            t10 = Pixelfactor.IP.Engine.UnitExtensions.IsMajorStation(x20);
            if (MEM64(x19 + 0x38) == 0) {
                x0 = t10;
                goto L_21C2150;
            }
            if ((t10 & 1) == 0) {
                f0 = MEM32(MEM64(x19 + 0x38) + 0xA8);
                x0 = t10;
                x8 = MEM64(x19 + 0x38);
                goto L_21C2110;
            }
            f0 = MEM32(MEM64(x19 + 0x38) + 0xA8);
            f1 = MEM32(MEM64(x19 + 0x38) + 0x64);
            x0 = t10;
            goto L_21C2114;
            L_21C1FB0:
            local_6c = 0;
            goto L_21C212C;
            L_21C1FB8:
            if (MEM64(x19 + 0x38) == 0) goto L_21C2150;
            f0 = MEM32(MEM64(x19 + 0x38) + 0xA8);
            f1 = MEM32(MEM64(x19 + 0x38) + 0x60);
            goto L_21C2114;
            L_21C1FCC:
            if (MEM64(x20 + 0x30) == 0) {
                x0 = MEM64(x20 + 0x30);
                goto L_21C2150;
            }
            t11 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(MEM64(x20 + 0x30));
            if ((t11 & 1) == 0) {
                x0 = t11;
                goto L_21C2104;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x30);
                goto L_21C1FF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(x20 + 0x30);
            L_21C1FF4:
            t12 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x21);
            if (MEM64(x19 + 0x38) == 0) {
                x0 = t12;
                goto L_21C2150;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t12;
                x22 = MEM64(MEM64(x19 + 0x38) + 0xC0);
                goto L_21C2020;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t12;
            x22 = MEM64(MEM64(x19 + 0x38) + 0xC0);
            L_21C2020:
            t13 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t13 & 1) == 0) goto L_21C2098;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_21C2044;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_21C2044:
            t14 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t14 & 1) == 0) goto L_21C2098;
            if (MEM64(x19 + 0x38) == 0) {
                x0 = t14;
                goto L_21C2150;
            }
            if (MEM64(MEM64(x19 + 0x38) + 0xC0) == 0) {
                x0 = MEM64(MEM64(x19 + 0x38) + 0xC0);
                goto L_21C2150;
            }
            t15 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.SelectedFleet(MEM64(MEM64(x19 + 0x38) + 0xC0));
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t15;
                goto L_21C2084;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t15;
            L_21C2084:
            t16 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t16 & 1) != 0) {
                x0 = t16;
                goto L_21C20F0;
            }
            L_21C2098:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_21C20A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_21C20A8:
            t17 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t17 & 1) != 0) {
                x0 = t17;
                goto L_21C20F0;
            }
            if (x21 == 0) {
                x0 = t17;
                goto L_21C2150;
            }
            t18 = Pixelfactor.IP.Engine.Fleet.get_IdleAndNoObjectives(x21);
            if ((t18 & 1) == 0) {
                x0 = t18;
                goto L_21C20E4;
            }
            if (MEM64(x21 + 0x128) == 0) {
                x0 = t18;
                goto L_21C2150;
            }
            if (MEM32(MEM64(x21 + 0x128) + 0x18) <= 1) {
                x0 = t18;
                goto L_21C20F0;
            }
            x0 = t18;
            L_21C20E4:
            t19 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.IsPartOfPlayerFleet(x0, MEM64(x20 + 0x30));
            if ((t19 & 1) == 0) {
                x0 = t19;
                goto L_21C2104;
            }
            x0 = t19;
            L_21C20F0:
            x0 = (sp + 0x6c);
            x1 = 0;
            x2 = MEM64(x23);
            L_21C20FC:
            local_6c = 0;
            goto L_21C2128;
            L_21C2104:
            if (MEM64(x19 + 0x38) == 0) goto L_21C2150;
            f0 = MEM32(MEM64(x19 + 0x38) + 0xA8);
            x8 = MEM64(x19 + 0x38);
            L_21C2110:
            f1 = MEM32(x8 + 0x68);
            L_21C2114:
            local_6c = 0;
            x1 = (f0 >= f1 ? 1 : 0);
            x2 = MEM64(x23);
            L_21C2124:
            x0 = (sp + 0x6c);
            L_21C2128:
            System.Nullable<bool>.ctor(x0, x1);
            L_21C212C:
            return 0;
            L_21C2148:
            x0 = 0;
            goto L_21C1DF0;
            L_21C2150:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C2154 Offset: 0x21C2154
        public bool IsPartOfPlayerFleet(Unit unit)
        {
            if ((*(0x3B0C3C4) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                goto L_21C2198;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitComponentHolder>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C3C4) = 1;
            L_21C2198:
            if (unit == 0) goto L_21C2268;
            t1 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(unit);
            if ((t1 & 1) == 0) goto L_21C2258;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21C21CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = &slot(typeof(UnityEngine.Object));
            L_21C21CC:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(unit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_21C21F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_21C21F0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21C2258;
            if (x20 == 0) {
                x0 = t3;
                goto L_21C2268;
            }
            if (MEM64(x20 + 0x128) == 0) {
                x0 = t3;
                goto L_21C2268;
            }
            if (MEM32(MEM64(x20 + 0x128) + 0x18) < 2) goto L_21C2258;
            t4 = Pixelfactor.IP.Engine.Fleet.get_LeaderUnit(x20);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t4;
                goto L_21C2240;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t4;
            L_21C2240:
            return UnityEngine.Object.op_Inequality(unit, x20); // tail call
            L_21C2258:
            return 0;
            L_21C2268:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C0ED8 Offset: 0x21C0ED8
        private void CreateGridLines()
        {
            if ((*(0x3B0C3C5) & 1) != 0) {
                x19 = this;
                goto L_21C0F10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C3C5) = 1;
            L_21C0F10:
            if (*(0x3B0666F) != 0) {
                x20 = this.MajorGridLinePrefab;
                x22 = 0x3b06000;
                goto L_21C0F34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = this.MajorGridLinePrefab;
            x22 = 0x3b06000;
            L_21C0F34:
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.CreateAndAddGridLine(this, x20, 0, x3);
            if (MEM8(x22 + 0x66F) != 0) {
                x20 = this.MajorGridLinePrefab;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x23 = &slot(typeof(UnityEngine.Vector3));
                goto L_21C0F84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            MEM8(x22 + 0x66F) = 1;
            x20 = this.MajorGridLinePrefab;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x23 = &slot(typeof(UnityEngine.Vector3));
            L_21C0F84:
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.CreateAndAddGridLine(this, x20, 1, x3);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21C0FB4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21C0FB4:
            if (*(0x3B07B16) != 0) goto L_21C0FD4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21C0FD4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21C0FE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21C0FE8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21C10E4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21C10E4;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1A0) == 0) goto L_21C10E4;
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21C10E4;
            }
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.GetMapWorldRadius(this.SectorMap);
            if (((t1 / MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1A0) + 0x1C)) == 0x7f800000 ? -0x7fffffff : (((int)((t1 / MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1A0) + 0x1C)))) + 1)) < 2) goto L_21C10CC;
            f10 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1A0) + 0x1C);
            x20 = ((t1 / MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1A0) + 0x1C)) == 0x7f800000 ? -0x7fffffff : (((int)((t1 / MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1A0) + 0x1C)))) + 1));
            x21 = 1;
            L_21C103C:
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.CreateAndAddGridLine(this, this.MinorGridLinePrefab, 0, x3);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.CreateAndAddGridLine(this, this.MinorGridLinePrefab, 0, x3);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.CreateAndAddGridLine(this, this.MinorGridLinePrefab, 1, x3);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.CreateAndAddGridLine(this, this.MinorGridLinePrefab, 1, x3);
            if ((x21 + 1) != x20) {
                x21 = (x21 + 1);
                goto L_21C103C;
            }
            L_21C10CC:
            return;
            L_21C10E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C226C Offset: 0x21C226C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21C2274 Offset: 0x21C2274
        private static void .cctor()
        {
            if ((*(0x3B0C3C6) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<Unit>));
                goto L_21C22BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer));
            *(0x3B0C3C6) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Unit>));
            L_21C22BC:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21C230C;
            System.Collections.Generic.List<object>.ctor(x0, 0xc8);
            MEM64(MEM64(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer) + 0xB8), x0); // tail call
            return;
            L_21C230C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
