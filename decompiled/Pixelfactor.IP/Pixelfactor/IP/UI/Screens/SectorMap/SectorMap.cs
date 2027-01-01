// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.SectorMap
// TypeDefIndex: 519
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.SectorMap
{
    public class SectorMap : MonoBehaviour
    {
        // ---- Fields ----
        public bool IgnoreIntel; // 0x18
        public float MinTargetSpriteSize; // 0x1C
        public float SelectedUnitSpriteSizeMultiplier; // 0x20
        public float SelectedUnitSpriteSizeFudge; // 0x24
        public Toggle ShowLabelsToggle; // 0x28
        public Sector Sector; // 0x30
        public float UnitSizeMultiplierStations; // 0x38
        public float UnitSizeMultiplierShips; // 0x3C
        public float UnitSizeMultiplierOther; // 0x40
        public float MapAreaBorderDistance; // 0x44
        public RectTransform MapAreaTransform; // 0x48
        private List<SectorMapItem> mapItems; // 0x50
        public ScrollRect MapScrollRect; // 0x58
        public float ShowLabelsZoomLevel; // 0x60
        public float ShowMajorStationsZoomLevel; // 0x64
        public float ShowEverythingZoomLevel; // 0x68
        public Transform OverlayRoot; // 0x70
        public Transform ShipAndStationUnitsRoot; // 0x78
        public Transform WormholesRoot; // 0x80
        public Transform OtherUnitsRoot; // 0x88
        public Transform BackgroundUnitsRoot; // 0x90
        public Transform ScanRangeItemsRoot; // 0x98
        public Transform GridLinesItemsRoot; // 0xA0
        public float WorldToScreenConversion; // 0xA8
        private List<SectorMapItem> itemCache; // 0xB0
        public float MinPlayerUnitDrawSize; // 0xB8
        public float MinDrawSize; // 0xBC
        public SectorMapCurrentTargetController SectorMapCurrentTargetController; // 0xC0
        public Func<Unit, bool> IsUnitImportantHandler; // 0xC8
        public Func<Unit, bool> CustomUnitDisplayFilter; // 0xD0
        public Func<SectorMapUnitItem, Nullable<bool>> CustomUnitLabelDisplayHandler; // 0xD8
        public Func<SectorMapSelectionItem, bool> CustomSelectionFilter; // 0xE0

        // ---- Methods ----

        // RVA: 0x21BA9DC Offset: 0x21BA9DC
        public void OnShown()
        {
            if ((*(0x3B0C379) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21BAA10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C379) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21BAA10:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.SectorMapCurrentTargetController;
                goto L_21BAA24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.SectorMapCurrentTargetController;
            L_21BAA24:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21BAA4C;
            if (this.SectorMapCurrentTargetController == 0) {
                x0 = this.SectorMapCurrentTargetController;
                goto L_21BAA58;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.AutopickHudTarget(this.SectorMapCurrentTargetController); // tail call
            return;
            L_21BAA4C:
            return;
            L_21BAA58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BABA0 Offset: 0x21BABA0
        public bool CanSelectUnit(Unit unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_21BAC28;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            t2 = Pixelfactor.IP.Engine.Unit.UnitTypeIsTargettable(t1);
            if ((t2 & 1) == 0) goto L_21BAC08;
            if (this.CustomSelectionFilter == 0) goto L_21BAC10;
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSelectionItem.FromUnit(unit);
            local_0 = local_20;
            local_8 = local_28;
            local_20 = local_20;
            local_28 = local_28;
            t3 = INDIRECT_CALL(MEM64(this.CustomSelectionFilter + 0x18))(MEM64(this.CustomSelectionFilter + 0x40), (sp + 0x20), MEM64(this.CustomSelectionFilter + 0x28), x3, x4, x5, x6, x7);
            x0 = t3;
            goto L_21BAC14;
            L_21BAC08:
            x0 = 0;
            goto L_21BAC14;
            L_21BAC10:
            x0 = 1;
            L_21BAC14:
            return (x0 & 1);
            L_21BAC28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BAC74 Offset: 0x21BAC74
        public bool CanSelectSectorPosition(Vector3 sectorPosition)
        {
            t1 = Pixelfactor.IP.Engine.UnitOutOfBoundsValidator.IsLocalPositionWithinLowerBounds(0);
            if ((t1 & 1) == 0) goto L_21BACF4;
            if (this.CustomSelectionFilter == 0) goto L_21BACFC;
            local_20 = f0;
            local_28 = f0;
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSelectionItem.ctor((sp + 0x20), 0, this.Sector, x3);
            local_0 = f0;
            local_8 = f0;
            local_20 = f0;
            local_28 = f0;
            t2 = INDIRECT_CALL(MEM64(this.CustomSelectionFilter + 0x18))(MEM64(this.CustomSelectionFilter + 0x40), (sp + 0x20), MEM64(this.CustomSelectionFilter + 0x28), x3, x4, x5, x6, x7);
            x0 = t2;
            goto L_21BAD00;
            L_21BACF4:
            x0 = 0;
            goto L_21BAD00;
            L_21BACFC:
            x0 = 1;
            L_21BAD00:
            return (x0 & 1);
        }

        // RVA: 0x21BAD34 Offset: 0x21BAD34
        public void OnSectorChanged()
        {
            if ((*(0x3B0C37A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21BAD68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C37A) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21BAD68:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.SectorMapCurrentTargetController;
                goto L_21BAD7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.SectorMapCurrentTargetController;
            L_21BAD7C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21BADB8;
            if (this.SectorMapCurrentTargetController == 0) {
                x0 = this.SectorMapCurrentTargetController;
                goto L_21BADC4;
            }
            MEM64(this.SectorMapCurrentTargetController + 0x90) = this.Sector;
            IL2CPP_WRITE_BARRIER((this.SectorMapCurrentTargetController + 0x90), this.Sector);
            if (this.SectorMapCurrentTargetController == 0) {
                x0 = this.SectorMapCurrentTargetController;
                goto L_21BADC4;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.AutopickHudTarget(this.SectorMapCurrentTargetController); // tail call
            return;
            L_21BADB8:
            return;
            L_21BADC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BADC8 Offset: 0x21BADC8
        public Nullable<SectorMapSelectionItem> get_SelectedObject()
        {
            if ((*(0x3B0C37B) & 1) != 0) {
                x19 = x8;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21BAE04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C37B) = 1;
            x19 = x8;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21BAE04:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.SectorMapCurrentTargetController;
                goto L_21BAE18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.SectorMapCurrentTargetController;
            L_21BAE18:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21BAE4C;
            }
            if (this.SectorMapCurrentTargetController == 0) {
                x0 = t1;
                goto L_21BAE68;
            }
            MEM64(x19 + 0x20) = MEM64(this.SectorMapCurrentTargetController + 0xC8);
            MEM64(x19) = MEM64(this.SectorMapCurrentTargetController + 0xA8);
            MEM64(x19 + 0x8) = MEM64(this.SectorMapCurrentTargetController + 0xB8);
            x0 = t1;
            goto L_21BAE58;
            L_21BAE4C:
            MEM64(x19 + 0x20) = 0;
            MEM64(x19) = MEM64(this.SectorMapCurrentTargetController + 0xA8);
            MEM64(x19 + 0x8) = MEM64(this.SectorMapCurrentTargetController + 0xA8);
            L_21BAE58:
            return x0;
            L_21BAE68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BAE6C Offset: 0x21BAE6C
        public void set_SelectedObject(Nullable<SectorMapSelectionItem> value)
        {
            if ((*(0x3B0C37C) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21BAEAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C37C) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21BAEAC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.SectorMapCurrentTargetController;
                goto L_21BAEC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.SectorMapCurrentTargetController;
            L_21BAEC0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_21BAF18;
            local_20 = MEM64(value + 0x20);
            local_0 = MEM64(value);
            local_8 = MEM64(value + 0x8);
            if (this.SectorMapCurrentTargetController == 0) {
                x0 = t1;
                goto L_21BAF2C;
            }
            MEM64(this.SectorMapCurrentTargetController + 0xC8) = MEM64(value + 0x20);
            MEM64(this.SectorMapCurrentTargetController + 0xB8) = MEM64(value + 0x8);
            MEM64(this.SectorMapCurrentTargetController + 0xA8) = MEM64(value);
            IL2CPP_WRITE_BARRIER((this.SectorMapCurrentTargetController + 0xb0), 0);
            if (this.SectorMapCurrentTargetController == 0) {
                x0 = this.SectorMapCurrentTargetController;
                goto L_21BAF2C;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.Refresh(this.SectorMapCurrentTargetController);
            L_21BAF18:
            return;
            L_21BAF2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BAF68 Offset: 0x21BAF68
        internal Transform GetTransformTargetForUnit(Unit unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_21BAFFC;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 <= 8) {
                x0 = t1;
                x19 = this;
                goto L_21BAFA8;
            }
            if (t1 <= 0x20) {
                x0 = t1;
                goto L_21BAFCC;
            }
            if (t1 == 0x40) goto L_21BAFDC;
            if (t1 != 0x800) goto L_21BAFEC;
            x8 = (this + 0x70);
            goto L_21BAFF0;
            L_21BAFA8:
            if ((x0 - 1) < 2) {
                x8 = (x0 - 1);
                goto L_21BAFE4;
            }
            if (x0 == 4) {
                x8 = (x0 - 1);
                goto L_21BAFDC;
            }
            if (x0 != 8) {
                x8 = (x0 - 1);
                goto L_21BAFEC;
            }
            x8 = (this + 0x80);
            goto L_21BAFF0;
            L_21BAFCC:
            if (x0 == 0x10) goto L_21BAFDC;
            if (x0 != 0x20) goto L_21BAFEC;
            L_21BAFDC:
            x8 = (this + 0x88);
            goto L_21BAFF0;
            L_21BAFE4:
            x8 = (this + 0x78);
            goto L_21BAFF0;
            L_21BAFEC:
            x8 = (this + 0x90);
            L_21BAFF0:
            return MEM64(x8);
            L_21BAFFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BB000 Offset: 0x21BB000
        public Unit get_SelectedUnit()
        {
            if ((*(0x3B0C37D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21BB034;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C37D) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21BB034:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.SectorMapCurrentTargetController;
                goto L_21BB048;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.SectorMapCurrentTargetController;
            L_21BB048:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21BB070;
            if (this.SectorMapCurrentTargetController == 0) {
                x0 = this.SectorMapCurrentTargetController;
                goto L_21BB080;
            }
            return Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.get_SelectedUnit(this.SectorMapCurrentTargetController); // tail call
            L_21BB070:
            return 0;
            L_21BB080:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BB124 Offset: 0x21BB124
        public void set_SelectedUnit(Unit value)
        {
            if ((*(0x3B0C37E) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21BB160;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C37E) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21BB160:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.SectorMapCurrentTargetController;
                goto L_21BB174;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.SectorMapCurrentTargetController;
            L_21BB174:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_21BB1B0;
            if (this.SectorMapCurrentTargetController == 0) {
                x0 = this.SectorMapCurrentTargetController;
                goto L_21BB1C0;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.set_SelectedUnit(this.SectorMapCurrentTargetController, value);
            if (this.SectorMapCurrentTargetController == 0) {
                x0 = this.SectorMapCurrentTargetController;
                goto L_21BB1C0;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.Refresh(this.SectorMapCurrentTargetController); // tail call
            return;
            L_21BB1B0:
            return;
            L_21BB1C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BB2D0 Offset: 0x21BB2D0
        public void Refresh()
        {
            if ((*(0x3B0C37F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21BB304;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C37F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21BB304:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.SectorMapCurrentTargetController;
                goto L_21BB318;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.SectorMapCurrentTargetController;
            L_21BB318:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21BB340;
            if (this.SectorMapCurrentTargetController == 0) {
                x0 = this.SectorMapCurrentTargetController;
                goto L_21BB34C;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.Refresh(this.SectorMapCurrentTargetController); // tail call
            return;
            L_21BB340:
            return;
            L_21BB34C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BB350 Offset: 0x21BB350
        public IEnumerable<SectorMapItem> get_Items()
        {
            return this.mapItems;
        }

        // RVA: 0x21BB358 Offset: 0x21BB358
        public void ClearItems()
        {
            if ((*(0x3B0C380) & 1) != 0) {
                x19 = this;
                goto L_21BB3C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorMapItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorMapItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorMapItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorMapItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorMapItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorMapItem>.GetEnumerator()));
            *(0x3B0C380) = 1;
            L_21BB3C8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.mapItems == 0) {
                x0 = this.mapItems;
                goto L_21BB510;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.mapItems);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorMapItem>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorMapItem>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.List<SectorMapItem>.Add()));
            L_21BB414:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21BB4AC;
            }
            if (0x3b0c000 == 0) {
                x0 = t2;
                goto L_21BB500;
            }
            t3 = INDIRECT_CALL(MEM64(*(0x3B0C000) + 0x208))(0x3b0c000, 0, MEM64(*(0x3B0C000) + 0x210), x3, x4, x5, x6, x7);
            if (this.itemCache == 0) {
                x0 = this.itemCache;
                goto L_21BB508;
            }
            MEM32(this.itemCache + 0x1C) = (MEM32(this.itemCache + 0x1C) + 1);
            if (MEM64(this.itemCache + 0x10) == 0) {
                x0 = this.itemCache;
                goto L_21BB4F8;
            }
            if (MEM64(this.itemCache + 0x18) >= MEM32(MEM64(this.itemCache + 0x10) + 0x18)) {
                x0 = this.itemCache;
                x20 = 0x3b0c000;
                x9 = MEM64(x23);
                goto L_21BB494;
            }
            MEM32(this.itemCache + 0x18) = (MEM64(this.itemCache + 0x18) + 1);
            MEM64((MEM64(this.itemCache + 0x10) + MEM64(this.itemCache + 0x18)) + 0x20) = 0x3b0c000;
            IL2CPP_WRITE_BARRIER(((MEM64(this.itemCache + 0x10) + MEM64(this.itemCache + 0x18)) + 0x20), 0x3b0c000);
            goto L_21BB414;
            L_21BB494:
            System.Collections.Generic.List<object>.AddWithResize(x0, x20);
            goto L_21BB414;
            L_21BB4AC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_21BB4B8:
            if (this.mapItems == 0) goto L_21BB510;
            MEM32(this.mapItems + 0x18) = 0;
            MEM32(this.mapItems + 0x1C) = (MEM32(this.mapItems + 0x1C) + 1);
            if (MEM32(this.mapItems + 0x18) < 1) goto L_21BB4E4;
            System.Array.Clear(MEM64(this.mapItems + 0x10), 0, MEM32(this.mapItems + 0x18));
            L_21BB4E4:
            return;
            L_21BB4F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21BB500:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21BB508:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x22 = x21;
            L_21BB510:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21BB528;
            L_21BB528:
            if (x1 != 1) {
                x20 = x0;
                goto L_21BB55C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_21BB4B8;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_21BB55C:
            x21 = 0;
            goto L_21BB568;
            L_21BB568:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_21BB580;
            _Unwind_Resume(x20);
            L_21BB580:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21BB58C Offset: 0x21BB58C
        public void RepositionMapItems()
        {
            if ((*(0x3B0C381) & 1) != 0) {
                x19 = this;
                goto L_21BB5E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorMapItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorMapItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorMapItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorMapItem>.GetEnumerator()));
            *(0x3B0C381) = 1;
            L_21BB5E0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.mapItems == 0) {
                x0 = this.mapItems;
                goto L_21BB654;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.mapItems);
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorMapItem>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorMapItem>.MoveNext()));
            L_21BB614:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21BB634;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_21BB650;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapItem.Reposition(0);
            goto L_21BB614;
            L_21BB634:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_21BB640:
            return;
            L_21BB650:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21BB654:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21BB660;
            L_21BB660:
            if (x1 != 1) {
                x19 = x0;
                goto L_21BB69C;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_21BB640;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_21BB69C:
            x20 = 0;
            goto L_21BB6A8;
            L_21BB6A8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_21BB6C8;
            _Unwind_Resume(x19);
            L_21BB6C8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21BB724 Offset: 0x21BB724
        public void UpdateMapSize()
        {
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.GetMapWorldRadius(this);
            if (this.MapAreaTransform == 0) {
                x0 = this.MapAreaTransform;
                goto L_21BB754;
            }
            UnityEngine.RectTransform.set_sizeDelta(this.MapAreaTransform, 0); // tail call
            return;
            L_21BB754:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BB80C Offset: 0x21BB80C
        public void AddItem(SectorMapItem item)
        {
            if ((*(0x3B0C382) & 1) != 0) {
                x1 = item;
                x19 = item;
                x20 = this;
                goto L_21BB83C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorMapItem>.Add()));
            *(0x3B0C382) = 1;
            L_21BB83C:
            if (this.mapItems == 0) {
                x0 = this.mapItems;
                goto L_21BB8B4;
            }
            MEM32(this.mapItems + 0x1C) = (MEM32(this.mapItems + 0x1C) + 1);
            if (MEM64(this.mapItems + 0x10) == 0) {
                x0 = this.mapItems;
                goto L_21BB8B4;
            }
            if (MEM64(this.mapItems + 0x18) >= MEM32(MEM64(this.mapItems + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<SectorMapItem>.Add());
                goto L_21BB898;
            }
            MEM32(this.mapItems + 0x18) = (MEM64(this.mapItems + 0x18) + 1);
            MEM64((MEM64(this.mapItems + 0x10) + MEM64(this.mapItems + 0x18)) + 0x20) = item;
            IL2CPP_WRITE_BARRIER(((MEM64(this.mapItems + 0x10) + MEM64(this.mapItems + 0x18)) + 0x20), item); // tail call
            return;
            L_21BB898:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(this.mapItems + 0x10) + MEM64(this.mapItems + 0x18)) + 0x20), item); // tail call
            return;
            L_21BB8B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BB8B8 Offset: 0x21BB8B8
        public void SetViewWorldPosition(Vector3 worldPosition)
        {
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.ConvertWorldToScreen(this, worldPosition);
            if (this.MapAreaTransform == 0) {
                x0 = this.MapAreaTransform;
                goto L_21BB8D8;
            }
            UnityEngine.Transform.set_localPosition(this.MapAreaTransform, 0); // tail call
            return;
            L_21BB8D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BB934 Offset: 0x21BB934
        public Vector3 GetViewWorldPosition()
        {
            if (this.MapAreaTransform == 0) {
                x0 = this.MapAreaTransform;
                goto L_21BB958;
            }
            UnityEngine.Transform.get_localPosition(this.MapAreaTransform);
            return Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.ConvertMapAreaLocalPositionToWorld(this, x1); // tail call
            L_21BB958:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BB9C0 Offset: 0x21BB9C0
        public Vector3 ConvertMapAreaLocalSectorPosition(Vector3 screenPosition)
        {
            return this;
        }

        // RVA: 0x21BB95C Offset: 0x21BB95C
        public Vector3 ConvertMapAreaLocalPositionToWorld(Vector3 screenPosition)
        {
            if (this.Sector == 0) {
                x0 = this.Sector;
                x1 = screenPosition;
                goto L_21BB9BC;
            }
            t1 = UnityEngine.Component.get_transform(this.Sector);
            if (t1 == 0) {
                x0 = t1;
                goto L_21BB9BC;
            }
            t2 = UnityEngine.Transform.get_position(t1);
            return t2;
            L_21BB9BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BB8DC Offset: 0x21BB8DC
        public Vector3 ConvertWorldToScreen(Vector3 worldPosition)
        {
            if (this.Sector == 0) {
                x0 = this.Sector;
                x1 = worldPosition;
                goto L_21BB930;
            }
            t1 = UnityEngine.Component.get_transform(this.Sector);
            if (t1 == 0) {
                x0 = t1;
                goto L_21BB930;
            }
            t2 = UnityEngine.Transform.get_position(t1);
            return t2;
            L_21BB930:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public T GetNewItemWidget<T>(T prefab, Transform parent) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: SectorMap.GetNewItemWidget<object>
        // RVA: 0xDC83F0 Offset: 0xDC83F0
        public T GetNewItemWidget<T>(T prefab, Transform parent)
        {
            if (MEM64(x3 + 0x38) != 0) {
                x19 = parent;
                x20 = this;
                x21 = prefab;
                x22 = x3;
                x8 = MEM64(x3 + 0x38);
                goto L_DC8434;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            if (MEM64(x3 + 0x38) != 0) {
                x22 = x3;
                x8 = MEM64(x3 + 0x38);
                goto L_DC8434;
            }
            il2cpp_helper_0xAFFFA8(x3);
            x22 = x3;
            x8 = MEM64(x3 + 0x38);
            L_DC8434:
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.GetMapItemFromCache<object>(this, prefab);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = t1;
                goto L_DC8464;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = t1;
            L_DC8464:
            t2 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_DC84A4;
            }
            t3 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(prefab, 0);
            if (t3 == 0) {
                x0 = t3;
                goto L_DC84DC;
            }
            MEM64(t3 + 0x28) = this;
            IL2CPP_WRITE_BARRIER((t3 + 0x28), this);
            x23 = t3;
            goto L_DC84A8;
            L_DC84A4:
            if (x23 == 0) goto L_DC84DC;
            L_DC84A8:
            t4 = UnityEngine.Component.get_transform(x23);
            if (t4 == 0) {
                x0 = t4;
                goto L_DC84DC;
            }
            UnityEngine.Transform.SetParent(t4, parent, 0);
            return x23;
            L_DC84DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public T CreateAndActivateItemWidget<T>(T prefab, Transform parent) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: SectorMap.CreateAndActivateItemWidget<object>
        // RVA: 0xDC8208 Offset: 0xDC8208
        public T CreateAndActivateItemWidget<T>(T prefab, Transform parent)
        {
            if (MEM64(x3 + 0x38) != 0) {
                x19 = parent;
                x20 = prefab;
                x21 = this;
                x8 = MEM64(x3 + 0x38);
                goto L_DC8238;
            }
            il2cpp_helper_0xAFFFA8(x3);
            x8 = MEM64(x3 + 0x38);
            L_DC8238:
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.GetNewItemWidget<object>(this, prefab, parent);
            if (t1 == 0) {
                x0 = t1;
                goto L_DC827C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x208))(t1, 1, MEM64(MEM64(t1) + 0x210), x3, x4, x5, x6, x7);
            return t1;
            L_DC827C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        private T GetMapItemFromCache<T>(T prefab) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: SectorMap.GetMapItemFromCache<object>
        // RVA: 0xDC8280 Offset: 0xDC8280
        private T GetMapItemFromCache<T>(T prefab)
        {
            if (MEM64(x2 + 0x38) != 0) {
                x1 = prefab;
                x19 = x2;
                x20 = prefab;
                x21 = this;
                goto L_DC82E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorMapItem>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorMapItem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorMapItem>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            if (MEM64(x2 + 0x38) != 0) {
                x19 = x2;
                goto L_DC82E8;
            }
            il2cpp_helper_0xAFFFA8(x2);
            x19 = x2;
            L_DC82E8:
            if (this.itemCache == 0) {
                x0 = this.itemCache;
                goto L_DC8378;
            }
            x0 = this.itemCache;
            x23 = 0;
            x26 = &slot(methodof(System.Collections.Generic.List<SectorMapItem>.get_Item()));
            x27 = &slot(typeof(System.Type));
            L_DC8304:
            if (x23 >= MEM32(x0 + 0x18)) goto L_DC837C;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x23);
            if (t1 == 0) {
                x0 = t1;
                goto L_DC8378;
            }
            t2 = System.Object.GetType(t1);
            if (prefab == 0) {
                x0 = t2;
                goto L_DC8378;
            }
            t3 = System.Object.GetType(prefab);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = t1;
                x24 = t2;
                x25 = t3;
                goto L_DC8358;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = t1;
            x24 = t2;
            x25 = t3;
            L_DC8358:
            t4 = System.Type.op_Equality(x24, x25);
            if ((t4 & 1) != 0) goto L_DC8384;
            if (this.itemCache != 0) {
                x0 = this.itemCache;
                x23 = (x23 + 1);
                goto L_DC8304;
            }
            x0 = this.itemCache;
            L_DC8378:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_DC837C:
            x0 = 0;
            goto L_DC83CC;
            L_DC8384:
            if (this.itemCache == 0) {
                x0 = this.itemCache;
                goto L_DC8378;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.itemCache, x23);
            if ((MEM8(MEM64(MEM64(x19 + 0x38)) + 0x132) & 1) != 0) {
                x19 = MEM64(MEM64(x19 + 0x38));
                goto L_DC83BC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38)));
            x19 = x0;
            L_DC83BC:
            il2cpp_helper_0xB0EA84(x22);
            if (x0 == 0) goto L_DC83E4;
            L_DC83CC:
            return x0;
            L_DC83E4:
            il2cpp_helper_0xB0EE7C(x22);
        }

        // RVA: 0x21BB758 Offset: 0x21BB758
        public float GetMapWorldRadius()
        {
            if ((*(0x3B0C383) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21BB78C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C383) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21BB78C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21BB79C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21BB79C:
            if (*(0x3B067FB) != 0) goto L_21BB7BC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21BB7BC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21BB7D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21BB7D0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21BB808;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_21BB808;
            }
            if (MEM64(t1 + 0x1E8) == 0) {
                x0 = t1;
                goto L_21BB808;
            }
            return t1;
            L_21BB808:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BB9D4 Offset: 0x21BB9D4
        public void CenterOnLocalUnit()
        {
            if ((*(0x3B0C384) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21BBA08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C384) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21BBA08:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21BBA18;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21BBA18:
            if (*(0x3B067FB) != 0) goto L_21BBA38;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21BBA38:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21BBA4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21BBA4C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21BBA74;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CenterOnUnit(this, t1); // tail call
            return;
            L_21BBA74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BBA78 Offset: 0x21BBA78
        public void CenterOnUnit(Unit unit)
        {
            if ((*(0x3B0C385) & 1) != 0) {
                x1 = unit;
                x19 = this;
                x20 = unit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21BBAB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C385) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21BBAB4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21BBAC4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21BBAC4:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_21BBB2C;
            if (unit == 0) {
                x0 = t1;
                goto L_21BBB3C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x20);
                x22 = this.Sector;
                goto L_21BBAF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(unit + 0x20);
            x22 = this.Sector;
            L_21BBAF4:
            t2 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t2 & 1) == 0) goto L_21BBB2C;
            t3 = INDIRECT_CALL(MEM64(MEM64(unit) + 0x1B8))(unit, MEM64(MEM64(unit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CenterOnSectorPosition(this, x1); // tail call
            return;
            L_21BBB2C:
            return;
            L_21BBB3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BBB68 Offset: 0x21BBB68
        public void SelectAndCenterOnSectorPosition(Vector3 sectorPosition)
        {
            local_40 = f0;
            local_48 = f0;
            local_20 = f0;
            local_28 = f0;
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSelectionItem.ctor((sp + 0x20), 0, this.Sector, x3);
            local_40 = f0;
            local_48 = f0;
            local_20 = f0;
            local_28 = f0;
            if (this.SectorMapCurrentTargetController == 0) {
                x0 = this.SectorMapCurrentTargetController;
                goto L_21BBBF4;
            }
            local_0 = f0;
            local_8 = f0;
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.TrySelect(this.SectorMapCurrentTargetController, sp);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CenterOnSectorPosition(this, x1);
            return;
            L_21BBBF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BBB40 Offset: 0x21BBB40
        public void CenterOnSectorPosition(Vector3 sectorPosition)
        {
            if (this.Sector == 0) {
                x0 = this.Sector;
                x1 = sectorPosition;
                goto L_21BBB64;
            }
            Pixelfactor.IP.Engine.Sector.ToWorldPosition(this.Sector, 0);
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CenterOnWorldPosition(this, x1); // tail call
            return;
            L_21BBB64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BBE04 Offset: 0x21BBE04
        public void CenterOnWorldPosition(Vector3 worldPosition)
        {
            if ((*(0x3B0C386) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = worldPosition;
                x19 = this;
                goto L_21BBE64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot center on world position. Position is out of bounds. Sector: {0}. Local Position: {1}" /* string literal */);
            *(0x3B0C386) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_21BBE64:
            if (this.Sector == 0) {
                x0 = this.Sector;
                goto L_21BBFB0;
            }
            Pixelfactor.IP.Engine.Sector.ToLocalPosition(this.Sector, 0);
            t1 = Pixelfactor.IP.Engine.UnitOutOfBoundsValidator.IsLocalPositionWithinBounds(0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21BBF00;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.ConvertWorldToScreen(this, x1);
            if (this.MapAreaTransform == 0) {
                x0 = this.MapAreaTransform;
                goto L_21BBFB0;
            }
            UnityEngine.Transform.set_localPosition(this.MapAreaTransform, 0);
            if (*(0x3B0670E) != 0) {
                x19 = this.MapScrollRect;
                goto L_21BBEE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector2));
            *(0x3B0670E) = 1;
            x19 = this.MapScrollRect;
            L_21BBEE0:
            if (x19 == 0) goto L_21BBFB0;
            MEM64(x19 + 0xB0) = MEM64(MEM64(typeof(UnityEngine.Vector2) + 0xB8));
            goto L_21BBF94;
            L_21BBF00:
            if (MEM64(x19 + 0x30) == 0) goto L_21BBFB0;
            t2 = UnityEngine.Component.get_transform(MEM64(x19 + 0x30));
            if (t2 == 0) {
                x0 = t2;
                goto L_21BBFB0;
            }
            UnityEngine.Transform.get_position(t2);
            local_0 = (f10 - f0);
            local_8 = (f9 - f1);
            local_8 = (f8 - f2);
            il2cpp_helper_0xB0EA88(typeof(UnityEngine.Vector3));
            t3 = System.String.Format("Cannot center on world position. Position is out of bounds. Sector: {0}. Local Position: {1}" /* string literal */, MEM64(x19 + 0x30), x0);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = t3;
                goto L_21BBF88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = t3;
            L_21BBF88:
            UnityEngine.Debug.LogWarning(x19);
            L_21BBF94:
            return;
            L_21BBFB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BBFB4 Offset: 0x21BBFB4
        public bool ShouldShowScanRangeItemForUnit(Unit unit)
        {
            if ((*(0x3B0C387) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21BBFE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C387) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21BBFE8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21BBFF8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21BBFF8:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_21BC068;
            if (unit == 0) {
                x0 = t1;
                goto L_21BC078;
            }
            if (MEM8(unit + 0x30) == 0) goto L_21BC068;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                goto L_21BC02C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(unit + 0x88);
            L_21BC02C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21BC068;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t2;
                goto L_21BC078;
            }
            if (MEM32(MEM64(unit + 0x88) + 0x150) <= 0) goto L_21BC068;
            return Pixelfactor.IP.Engine.Unit.IsPlayerOrAllied(unit); // tail call
            L_21BC068:
            return 0;
            L_21BC078:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BC07C Offset: 0x21BC07C
        public bool ShowUnitAtCurrentZoomLevel(Unit unit)
        {
            if ((*(0x3B0C388) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x20 = unit;
                goto L_21BC0DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C388) = 1;
            L_21BC0DC:
            if (unit == 0) goto L_21BC35C;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 <= 8) {
                x23 = &slot(typeof(UnityEngine.Object));
                x8 = t1;
                goto L_21BC120;
            }
            if (t1 == 0x10) {
                x0 = 1;
                goto L_21BC344;
            }
            if (t1 == 0x400) {
                x0 = 1;
                goto L_21BC344;
            }
            if (t1 != 0x800) {
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21BC290;
            }
            x0 = 1;
            goto L_21BC344;
            L_21BC120:
            if (x8 == 1) goto L_21BC13C;
            if (x8 == 2) goto L_21BC268;
            if (x8 != 8) goto L_21BC290;
            goto L_21BC2C4;
            L_21BC13C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                goto L_21BC150;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(unit + 0xA8);
            L_21BC150:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_21BC290;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21BC180;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = MEM64(unit + 0xA8);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21BC180:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_21BC1A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_21BC1A0:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_21BC1B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_21BC1B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21BC35C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = t3;
                goto L_21BC1E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = t3;
            L_21BC1E0:
            t4 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t4 & 1) == 0) goto L_21BC290;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(unit + 0xA8);
                goto L_21BC208;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(unit + 0xA8);
            L_21BC208:
            if (MEM8(x25 + 0x7FB) != 0) goto L_21BC224;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_21BC224:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_21BC238;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_21BC238:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21BC35C;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x21 == 0) {
                x0 = t5;
                goto L_21BC35C;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileToOrAlwaysHostileTo(x21, t5);
            if ((t6 & 1) == 0) goto L_21BC290;
            goto L_21BC2C4;
            L_21BC268:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_21BC280;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21BC280:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.IsMinorStation(unit);
            if ((t7 & 1) == 0) goto L_21BC2C4;
            L_21BC290:
            t8 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.get_SelectedUnit(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t8;
                goto L_21BC2B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t8;
            L_21BC2B0:
            t9 = UnityEngine.Object.op_Equality(unit, x21);
            if ((t9 & 1) == 0) goto L_21BC2CC;
            L_21BC2C4:
            x0 = 1;
            goto L_21BC344;
            L_21BC2CC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = this.WorldToScreenConversion;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21BC2E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = this.WorldToScreenConversion;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21BC2E8:
            if (*(0x3B07B16) != 0) goto L_21BC308;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21BC308:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21BC31C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21BC31C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21BC35C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21BC35C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1A0) == 0) goto L_21BC35C;
            x0 = (f8 >= MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1A0) + 0x18) ? 1 : 0);
            L_21BC344:
            return x0;
            L_21BC35C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BC360 Offset: 0x21BC360
        public float GetImageDrawSize(float objectRadius, float sizeMultiplier = 1)
        {
            return this;
        }

        // RVA: 0x21BC36C Offset: 0x21BC36C
        private float GetUnitSizeMultiplier(UnitType unitType)
        {
            if (unitType == 1) {
                x0 = this;
                goto L_21BC384;
            }
            if (unitType != 2) goto L_21BC38C;
            x8 = (this + 0x38);
            goto L_21BC390;
            L_21BC384:
            x8 = (this + 0x3c);
            goto L_21BC390;
            L_21BC38C:
            x8 = (this + 0x40);
            L_21BC390:
            return this;
        }

        // RVA: 0x21BC398 Offset: 0x21BC398
        public Vector2 GetUnitDrawSizes(Unit unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_21BC3FC;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 == 1) {
                x0 = t1;
                x19 = unit;
                x20 = this;
                goto L_21BC3D0;
            }
            if (t1 != 2) {
                x0 = t1;
                goto L_21BC3D8;
            }
            x0 = t1;
            x8 = (this + 0x38);
            goto L_21BC3DC;
            L_21BC3D0:
            x8 = (this + 0x3c);
            goto L_21BC3DC;
            L_21BC3D8:
            x8 = (this + 0x40);
            L_21BC3DC:
            return x0;
            L_21BC3FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BC400 Offset: 0x21BC400
        private bool CanShowUnitType(UnitType unitType)
        {
            if (unitType > 8) {
                x1 = unitType;
                goto L_21BC424;
            }
            if ((unitType - 1) >= 8) goto L_21BC440;
            return ((0x8b >> (unitType - 1)) & 1);
            L_21BC424:
            if (unitType == 0x10) {
                x0 = 1;
                goto L_21BC444;
            }
            if (unitType == 0x400) {
                x0 = 1;
                goto L_21BC444;
            }
            if (unitType == 0x800) {
                x0 = 1;
                goto L_21BC444;
            }
            L_21BC440:
            x0 = 0;
            L_21BC444:
            return x0;
        }

        // RVA: 0x21BC448 Offset: 0x21BC448
        public bool ShouldShowUnitOnMap(Unit unit, Sector sector)
        {
            if ((*(0x3B0C389) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x2 = sector;
                x20 = this;
                x21 = sector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21BC4B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C389) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21BC4B0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21BC4C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21BC4C0:
            t1 = UnityEngine.Object.op_Equality(unit, 0);
            if ((t1 & 1) != 0) goto L_21BC518;
            if (unit == 0) {
                x0 = t1;
                goto L_21BC6A4;
            }
            if (MEM8(unit + 0x30) == 0) goto L_21BC518;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = MEM64(unit + 0x20);
                goto L_21BC4F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = MEM64(unit + 0x20);
            L_21BC4F4:
            t2 = UnityEngine.Object.op_Inequality(x22, sector);
            if ((t2 & 1) != 0) goto L_21BC518;
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDocked(unit);
            if ((t3 & 1) == 0) goto L_21BC534;
            L_21BC518:
            x0 = 0;
            L_21BC51C:
            return (x0 & 1);
            L_21BC534:
            t4 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t4 > 8) {
                x8 = t4;
                goto L_21BC570;
            }
            if (t4 > 8) {
                x0 = 0;
                goto L_21BC51C;
            }
            if (((1 << t4) & 0x116) != 0) goto L_21BC588;
            x0 = 0;
            goto L_21BC51C;
            L_21BC570:
            if (x8 == 0x10) goto L_21BC588;
            if (x8 == 0x800) goto L_21BC588;
            if (x8 != 0x400) goto L_21BC518;
            L_21BC588:
            if (this.CustomUnitDisplayFilter == 0) goto L_21BC5A8;
            t5 = INDIRECT_CALL(MEM64(this.CustomUnitDisplayFilter + 0x18))(MEM64(this.CustomUnitDisplayFilter + 0x40), unit, MEM64(this.CustomUnitDisplayFilter + 0x28), x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) goto L_21BC518;
            L_21BC5A8:
            if (this.IgnoreIntel != 0) goto L_21BC69C;
            t6 = Pixelfactor.IP.Engine.Unit.IsPlayerOrAllied(unit);
            if ((t6 & 1) != 0) goto L_21BC69C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_21BC5D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21BC5D8:
            t7 = Pixelfactor.IP.Engine.UnitExtensions.HasSameRootUnitAsPlayer(unit);
            if ((t7 & 1) != 0) goto L_21BC69C;
            t8 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(unit);
            if ((t8 & 1) == 0) goto L_21BC69C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21BC610;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21BC610:
            if (*(0x3B067FB) != 0) goto L_21BC630;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21BC630:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21BC644;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21BC644:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21BC6A4;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t9 == 0) {
                x0 = t9;
                goto L_21BC6A4;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.GetTargetPersistTime(this);
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            if (MEM64(t9 + 0xA0) == 0) goto L_21BC6A4;
            t10 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscoveredOrOwned(MEM64(t9 + 0xA0), unit, 0);
            x0 = t10;
            goto L_21BC51C;
            L_21BC69C:
            x0 = 1;
            goto L_21BC51C;
            L_21BC6A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BC6A8 Offset: 0x21BC6A8
        public float GetTargetPersistTime()
        {
            if ((*(0x3B0C38A) & 1) != 0) {
                x19 = this;
                goto L_21BC6D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C38A) = 1;
            L_21BC6D4:
            if (this.Sector == 0) {
                x0 = this.Sector;
                goto L_21BC778;
            }
            t1 = Pixelfactor.IP.Engine.Sector.get_IsActive(this.Sector);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = t1;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21BC704;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = t1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21BC704:
            if (*(0x3B067FB) != 0) goto L_21BC724;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21BC724:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21BC738;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21BC738:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21BC778;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_21BC778;
            }
            if (MEM64(t2 + 0x120) == 0) {
                x0 = t2;
                goto L_21BC778;
            }
            return t2;
            L_21BC778:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BC77C Offset: 0x21BC77C
        public static bool AlwaysShowUnitOnMap(Unit unit)
        {
            if (unit == 0) {
                x0 = unit;
                goto L_21BC7F4;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 <= 8) {
                x19 = unit;
                x8 = t1;
                goto L_21BC7BC;
            }
            if (t1 == 0x10) {
                x0 = 1;
                goto L_21BC7EC;
            }
            if (t1 == 0x400) {
                x0 = 1;
                goto L_21BC7EC;
            }
            if (t1 != 0x800) goto L_21BC7E8;
            x0 = 1;
            goto L_21BC7EC;
            L_21BC7BC:
            if ((x8 - 1) < 2) goto L_21BC7D8;
            if (x8 != 8) goto L_21BC7E8;
            L_21BC7D0:
            x0 = 1;
            goto L_21BC7EC;
            L_21BC7D8:
            t2 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnitOrRoot(unit);
            if ((t2 & 1) != 0) goto L_21BC7D0;
            L_21BC7E8:
            x0 = 0;
            L_21BC7EC:
            return x0;
            L_21BC7F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BC7F8 Offset: 0x21BC7F8
        public static bool PreferToShowUnitOnMap(Unit unit, NewOrderTarget newOrderTarget)
        {
            if ((*(0x3B0C38B) & 1) != 0) {
                x1 = newOrderTarget;
                x19 = newOrderTarget;
                x20 = unit;
                goto L_21BC828;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0C38B) = 1;
            L_21BC828:
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.AlwaysShowUnitOnMap(unit);
            if ((t1 & 1) != 0) goto L_21BC85C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_21BC84C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21BC84C:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.IsMajorStation(unit);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21BC86C;
            }
            L_21BC85C:
            return 1;
            L_21BC86C:
            if (newOrderTarget == 0) goto L_21BC888;
            return Pixelfactor.IP.UI.Screens.NewFleetOrder.NewOrderTarget.IsUnitOrdered(newOrderTarget, unit); // tail call
            L_21BC888:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BC88C Offset: 0x21BC88C
        public float GetUnitBracketsDrawSize(Unit unit)
        {
            if ((*(0x3B0C38C) & 1) != 0) {
                x1 = unit;
                x19 = this;
                x20 = unit;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_21BC8CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C38C) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_21BC8CC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21BC8DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21BC8DC:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21BC91C;
            }
            if (unit == 0) {
                x0 = t1;
                goto L_21BC948;
            }
            if (MEM64(unit + 0xE0) == 0) {
                x0 = MEM64(unit + 0xE0);
                goto L_21BC948;
            }
            t2 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(unit + 0xE0));
            f0 = (this.SelectedUnitSpriteSizeFudge + ((t2 + t2) * this.SelectedUnitSpriteSizeMultiplier));
            goto L_21BC920;
            L_21BC91C:
            f0 = ?;
            L_21BC920:
            return x0;
            L_21BC948:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BC94C Offset: 0x21BC94C
        public void .ctor()
        {
            if ((*(0x3B0C38D) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(System.Collections.Generic.List<SectorMapItem>));
                goto L_21BC990;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorMapItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<SectorMapItem>));
            *(0x3B0C38D) = 1;
            x22 = &slot(typeof(System.Collections.Generic.List<SectorMapItem>));
            L_21BC990:
            this.SelectedUnitSpriteSizeFudge = 0x4136;
            this.MinTargetSpriteSize = *(0x2B454E0);
            this.UnitSizeMultiplierStations = *(0x2B45500);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21BCA4C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.mapItems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x50), x0);
            MEM64((this + 0x50) + 0x10) = ?;
            MEM32((this + 0x50) + 0x18) = 0x41800000;
            MEM32((this + 0x50) + 0x58) = 0x3f800000;
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_21BCA4C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.itemCache = x0;
            IL2CPP_WRITE_BARRIER((this + 0xB0), x0);
            this.MinPlayerUnitDrawSize = *(0x2B454E8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_21BCA4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
