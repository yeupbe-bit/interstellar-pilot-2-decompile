// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Fleets
// TypeDefIndex: 733
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Fleets
{
    public class FleetListItem : MonoBehaviour
    {
        // ---- Fields ----
        public Graphic HomeGraphic; // 0x18
        public Graphic IdleGraphic; // 0x20
        public Image BountyImage; // 0x28
        public Image HostileTargetsImage; // 0x30
        public FleetListItemShipIcon[] ShipIcons; // 0x38
        public TextMeshProUGUI NameLabel; // 0x40
        public TextMeshProUGUI CurrentOrderLabel; // 0x48
        public CargoUsageSlider CargoUsageSlider; // 0x50
        public TextMeshProUGUI LocationLabel; // 0x58
        public TextMeshProUGUI ShipCountLabel; // 0x60
        public Slider HullSlider; // 0x68
        public Slider ShieldsSlider; // 0x70
        private float lastAutoRefreshTime; // 0x78
        public Transform ShipImagesTransform; // 0x80
        private Fleet <Item>k__BackingField; // 0x88

        // ---- Methods ----

        // RVA: 0x1E7DF68 Offset: 0x1E7DF68
        public Fleet get_Item()
        {
            return this.<Item>k__BackingField;
        }

        // RVA: 0x1E7DF70 Offset: 0x1E7DF70
        public void set_Item(Fleet value)
        {
            this.<Item>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x88), value); // tail call
            return;
        }

        // RVA: 0x1E7DF78 Offset: 0x1E7DF78
        private void Awake()
        {
            if (this.ShipIcons == 0) {
                x0 = this;
                goto L_1E7E044;
            }
            if (MEM32(this.ShipIcons + 0x18) < 1) {
                x19 = this;
                goto L_1E7DFD8;
            }
            x20 = this.ShipIcons;
            x21 = 0;
            x8 = MEM32(this.ShipIcons + 0x18);
            L_1E7DF9C:
            if (x21 >= x8) goto L_1E7E048;
            if (MEM64((x20 + x21) + 0x20) == 0) {
                x0 = MEM64((x20 + x21) + 0x20);
                goto L_1E7E044;
            }
            t1 = UnityEngine.Component.get_gameObject(MEM64((x20 + x21) + 0x20));
            if (t1 == 0) {
                x0 = t1;
                goto L_1E7E044;
            }
            UnityEngine.GameObject.SetActive(t1, 0);
            if ((x21 + 1) < MEM32(x20 + 0x18)) {
                x21 = (x21 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1E7DF9C;
            }
            L_1E7DFD8:
            if (this.BountyImage == 0) {
                x0 = this.BountyImage;
                goto L_1E7E044;
            }
            UnityEngine.Behaviour.set_enabled(this.BountyImage, 0);
            if (this.CurrentOrderLabel == 0) {
                x0 = this.CurrentOrderLabel;
                goto L_1E7E044;
            }
            UnityEngine.Behaviour.set_enabled(this.CurrentOrderLabel, 0);
            if (this.IdleGraphic == 0) {
                x0 = this.IdleGraphic;
                goto L_1E7E044;
            }
            UnityEngine.Behaviour.set_enabled(this.IdleGraphic, 0);
            if (this.HostileTargetsImage == 0) {
                x0 = this.HostileTargetsImage;
                goto L_1E7E044;
            }
            UnityEngine.Behaviour.set_enabled(this.HostileTargetsImage, 0);
            if (this.HomeGraphic == 0) {
                x0 = this.HomeGraphic;
                goto L_1E7E044;
            }
            UnityEngine.Behaviour.set_enabled(this.HomeGraphic, 0); // tail call
            return;
            L_1E7E044:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7E048:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1E7E04C Offset: 0x1E7E04C
        public void Refresh(Fleet fleet)
        {
            if ((*(0x3B0A50E) & 1) != 0) {
                x19 = this;
                x21 = fleet;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E7E088;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A50E) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E7E088:
            this.<Item>k__BackingField = fleet;
            IL2CPP_WRITE_BARRIER((this + 0x88), fleet);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x88);
                x21 = MEM64((this + 0x88));
                goto L_1E7E0B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x88);
            x21 = MEM64((this + 0x88));
            L_1E7E0B0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1E7E0F8;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1E7E108;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(x20)) + 0x1C8))(MEM64(x20), MEM64(MEM64(MEM64(x20)) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_1E7E0F8;
            Pixelfactor.IP.UI.Screens.Fleets.FleetListItem.RefreshNameLabel(this);
            Pixelfactor.IP.UI.Screens.Fleets.FleetListItem.RefreshVolatile(this); // tail call
            return;
            L_1E7E0F8:
            return;
            L_1E7E108:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7E178 Offset: 0x1E7E178
        private void RefreshVolatile()
        {
            Pixelfactor.IP.UI.Screens.Fleets.FleetListItem.RefreshLocationLabel(this);
            Pixelfactor.IP.UI.Screens.Fleets.FleetListItem.RefreshOrderLabel(this);
            Pixelfactor.IP.UI.Screens.Fleets.FleetListItem.RefreshShipImages(this);
            if (this.<Item>k__BackingField == 0) {
                x0 = this.<Item>k__BackingField;
                goto L_1E7E234;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.get_HasHostileTargets(this.<Item>k__BackingField);
            if (this.HostileTargetsImage == 0) {
                x0 = t1;
                goto L_1E7E234;
            }
            UnityEngine.Behaviour.set_enabled(this.HostileTargetsImage, (t1 & 1));
            if (this.<Item>k__BackingField == 0) {
                x0 = this.<Item>k__BackingField;
                goto L_1E7E234;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.GetCachedCargoUsage(this.<Item>k__BackingField);
            if (this.<Item>k__BackingField == 0) {
                x0 = this.<Item>k__BackingField;
                goto L_1E7E234;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.GetCachedTotalCargoCapacity(this.<Item>k__BackingField);
            if (this.CargoUsageSlider == 0) goto L_1E7E234;
            Pixelfactor.IP.UI.CargoUsageSlider.Refresh(this.CargoUsageSlider, 0, x2);
            t4 = Pixelfactor.IP.Engine.Core.FleetExtensions.HasBounty(this.<Item>k__BackingField);
            if (this.BountyImage == 0) {
                x0 = t4;
                goto L_1E7E234;
            }
            UnityEngine.Behaviour.set_enabled(this.BountyImage, (t4 & 1)); // tail call
            return;
            L_1E7E234:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7E4E4 Offset: 0x1E7E4E4
        private void RefreshShipImages()
        {
            if ((*(0x3B0A50F) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = 0x3b0a000;
                goto L_1E7E570;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.RectTransform));
            *(0x3B0A50F) = 1;
            x20 = 0x3b0a000;
            L_1E7E570:
            local_8 = 0;
            local_10 = 0;
            local_18 = 0;
            if (this.<Item>k__BackingField == 0) goto L_1E7E754;
            if (MEM64(this.<Item>k__BackingField + 0x120) == 0) goto L_1E7E754;
            if (this.ShipIcons == 0) goto L_1E7E754;
            if (MEM32(MEM64(this.<Item>k__BackingField + 0x120) + 0x18) < 0) {
                x20 = 0;
                x8 = this.ShipIcons;
                goto L_1E7E6FC;
            }
            x20 = 0;
            x21 = ((MEM32(MEM64(this.<Item>k__BackingField + 0x120) + 0x18) < MEM32(this.ShipIcons + 0x18) ? MEM32(MEM64(this.<Item>k__BackingField + 0x120) + 0x18) : MEM32(this.ShipIcons + 0x18)) - 1);
            x24 = &slot(methodof(System.Collections.Generic.List<NpcPilot>.get_Item()));
            x25 = &slot(typeof(UnityEngine.Object));
            x26 = &slot(methodof(System.Nullable<int>..ctor()));
            x9 = this.<Item>k__BackingField;
            L_1E7E5C4:
            if (MEM64(x9 + 0x120) == 0) {
                x0 = MEM64(x9 + 0x120);
                goto L_1E7E754;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(x9 + 0x120), x21);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = t1;
                goto L_1E7E5F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = t1;
            L_1E7E5F0:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1E7E6E0;
            }
            if (x22 == 0) {
                x0 = t2;
                goto L_1E7E754;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(x22 + 0x20);
                goto L_1E7E61C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(x22 + 0x20);
            L_1E7E61C:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1E7E6E0;
            }
            if (this.ShipIcons == 0) {
                x0 = t3;
                goto L_1E7E754;
            }
            if (x20 >= MEM32(this.ShipIcons + 0x18)) {
                x0 = t3;
                goto L_1E7E860;
            }
            if (MEM64((this.ShipIcons + (int)(x20)) + 0x20) == 0) {
                x0 = MEM64((this.ShipIcons + (int)(x20)) + 0x20);
                goto L_1E7E754;
            }
            t4 = UnityEngine.Component.get_gameObject(MEM64((this.ShipIcons + (int)(x20)) + 0x20));
            if (t4 == 0) {
                x0 = t4;
                goto L_1E7E754;
            }
            UnityEngine.GameObject.SetActive(t4, 1);
            if (this.ShipIcons == 0) goto L_1E7E754;
            if (x20 >= MEM32(this.ShipIcons + 0x18)) goto L_1E7E860;
            if (MEM64((this.ShipIcons + (int)(x20)) + 0x20) == 0) {
                x0 = MEM64((this.ShipIcons + (int)(x20)) + 0x20);
                goto L_1E7E754;
            }
            Pixelfactor.IP.UI.Screens.Fleets.FleetListItemShipIcon.SetUnit(MEM64((this.ShipIcons + (int)(x20)) + 0x20), MEM64(x22 + 0x18));
            if (this.ShipIcons == 0) goto L_1E7E754;
            if (x20 >= MEM32(this.ShipIcons + 0x18)) goto L_1E7E860;
            if (MEM64((this.ShipIcons + (int)(x20)) + 0x20) == 0) {
                x0 = MEM64((this.ShipIcons + (int)(x20)) + 0x20);
                goto L_1E7E754;
            }
            Pixelfactor.IP.UI.Screens.Fleets.FleetListItemShipIcon.Refresh(MEM64((this.ShipIcons + (int)(x20)) + 0x20));
            if (MEM64(x22 + 0x18) == 0) {
                x0 = MEM64(x22 + 0x18);
                goto L_1E7E754;
            }
            t5 = Pixelfactor.IP.Engine.Unit.get_IsPlayerCurrentUnit(MEM64(x22 + 0x18));
            if ((t5 & 1) == 0) {
                x0 = t5;
                x23 = (int)(x20);
                goto L_1E7E6DC;
            }
            System.Nullable<int>.ctor((sp + 0x18), x20);
            x23 = (int)(x20);
            L_1E7E6DC:
            x20 = (x20 + 1);
            L_1E7E6E0:
            if (x20 < 0) {
                x21 = (x21 - 1);
                goto L_1E7E6F4;
            }
            if (this.<Item>k__BackingField != 0) {
                x21 = (x21 - 1);
                x9 = this.<Item>k__BackingField;
                goto L_1E7E5C4;
            }
            x21 = (x21 - 1);
            goto L_1E7E754;
            L_1E7E6F4:
            if (this.ShipIcons == 0) goto L_1E7E754;
            x8 = this.ShipIcons;
            L_1E7E6FC:
            x21 = &slot(methodof(System.Nullable<int>.get_Value()));
            x22 = &slot(typeof(UnityEngine.RectTransform));
            x23 = (((x20 & 0xFFFFFFFF) << 3) + 0x20);
            L_1E7E714:
            if (x20 >= MEM32(x8 + 0x18)) goto L_1E7E758;
            if (x20 >= MEM32(x8 + 0x18)) goto L_1E7E860;
            if (MEM64(x8[x23]) == 0) {
                x0 = MEM64(x8[x23]);
                goto L_1E7E754;
            }
            t6 = UnityEngine.Component.get_gameObject(MEM64(x8[x23]));
            if (t6 == 0) {
                x0 = t6;
                goto L_1E7E754;
            }
            UnityEngine.GameObject.SetActive(t6, 0);
            if (this.ShipIcons != 0) {
                x20 = (x20 + 1);
                x23 = (x23 + 8);
                x8 = this.ShipIcons;
                goto L_1E7E714;
            }
            x20 = (x20 + 1);
            L_1E7E754:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7E758:
            if (this.HomeGraphic == 0) {
                x0 = this.HomeGraphic;
                goto L_1E7E754;
            }
            UnityEngine.Behaviour.set_enabled(this.HomeGraphic, 0);
            if (0 == 0) goto L_1E7E83C;
            if (this.ShipIcons == 0) goto L_1E7E754;
            if (MEM32(this.ShipIcons + 0x18) == 0) goto L_1E7E860;
            if (MEM64(this.ShipIcons + 0x20) == 0) {
                x0 = MEM64(this.ShipIcons + 0x20);
                goto L_1E7E754;
            }
            t7 = UnityEngine.Component.get_transform(MEM64(this.ShipIcons + 0x20));
            if (t7 == 0) {
                x0 = t7;
                goto L_1E7E754;
            }
            if (MEM64(t7) != MEM64(x22)) {
                x1 = MEM64(x22);
                x20 = t7;
                goto L_1E7E864;
            }
            UnityEngine.RectTransform.get_offsetMin(t7);
            if (this.HomeGraphic == 0) {
                x0 = this.HomeGraphic;
                x20 = t7;
                goto L_1E7E754;
            }
            t8 = UnityEngine.UI.Graphic.get_rectTransform(this.HomeGraphic);
            if (t8 == 0) {
                x0 = t8;
                x20 = t7;
                goto L_1E7E754;
            }
            t9 = UnityEngine.RectTransform.get_anchoredPosition(t8);
            t10 = System.Nullable<int>.get_Value((sp + 0x18));
            t11 = UnityEngine.RectTransform.get_rect(t7);
            local_8 = f0;
            local_10 = f1;
            local_10 = f2;
            local_18 = f3;
            t12 = UnityEngine.Rect.get_width((sp + 8));
            if (this.HomeGraphic == 0) {
                x0 = this.HomeGraphic;
                x20 = t7;
                x21 = t10;
                goto L_1E7E754;
            }
            t13 = UnityEngine.UI.Graphic.get_rectTransform(this.HomeGraphic);
            if (t13 == 0) {
                x0 = t13;
                x20 = t7;
                x21 = t10;
                goto L_1E7E754;
            }
            UnityEngine.RectTransform.set_anchoredPosition(t13, 0);
            L_1E7E83C:
            return;
            L_1E7E860:
            il2cpp_helper_0xB0EBC8(x0);
            L_1E7E864:
            il2cpp_helper_0xB0EE7C(x20);
        }

        // RVA: 0x1E7E9F0 Offset: 0x1E7E9F0
        private void Update()
        {
            if ((*(0x3B0A510) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E7EA24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A510) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E7EA24:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.<Item>k__BackingField;
                goto L_1E7EA38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.<Item>k__BackingField;
            L_1E7EA38:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E7EA94;
            if (this.<Item>k__BackingField == 0) {
                x0 = this.<Item>k__BackingField;
                goto L_1E7EAA0;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.<Item>k__BackingField) + 0x1C8))(this.<Item>k__BackingField, MEM64(MEM64(this.<Item>k__BackingField) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_1E7EA94;
            t3 = UnityEngine.Time.get_time();
            if (t3 <= (this.lastAutoRefreshTime + ?)) goto L_1E7EA94;
            Pixelfactor.IP.UI.Screens.Fleets.FleetListItem.RefreshVolatile(this);
            t4 = UnityEngine.Time.get_time();
            this.lastAutoRefreshTime = t4;
            L_1E7EA94:
            return;
            L_1E7EAA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7E10C Offset: 0x1E7E10C
        private void RefreshNameLabel()
        {
            t1 = Pixelfactor.IP.UI.Screens.Fleets.FleetListItem.GetNameText(this);
            if (this.NameLabel == 0) {
                x0 = t1;
                goto L_1E7E174;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.NameLabel) + 0x558))(this.NameLabel, t1, MEM64(MEM64(this.NameLabel) + 0x560), x3, x4, x5, x6, x7);
            if (this.<Item>k__BackingField == 0) {
                x0 = t2;
                goto L_1E7E174;
            }
            if (MEM64(this.<Item>k__BackingField + 0x138) == 0) {
                x0 = t2;
                goto L_1E7E174;
            }
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_1E7E174;
            }
            goto MEM64(MEM64(this.NameLabel) + 0x2A8); // indirect jump / switch
            L_1E7E174:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7EAA4 Offset: 0x1E7EAA4
        private string GetNameText()
        {
            if (this.<Item>k__BackingField == 0) {
                x0 = this.<Item>k__BackingField;
                goto L_1E7EAC0;
            }
            return Pixelfactor.IP.Engine.Fleet.GetFriendlyName(this.<Item>k__BackingField, 1); // tail call
            L_1E7EAC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7E384 Offset: 0x1E7E384
        private void RefreshOrderLabel()
        {
            if ((*(0x3B0A511) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_1E7E3CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0A511) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_1E7E3CC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.<Item>k__BackingField;
                goto L_1E7E3E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.<Item>k__BackingField;
            L_1E7E3E0:
            t1 = Pixelfactor.IP.UI.Screens.OrdersHelper.HasFleetGotStatusToDisplay(x20);
            if (this.CurrentOrderLabel == 0) {
                x0 = t1;
                goto L_1E7E4E0;
            }
            UnityEngine.Behaviour.set_enabled(this.CurrentOrderLabel, (t1 & 1));
            if ((t1 & 1) == 0) {
                x20 = t1;
                goto L_1E7E4B8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = t1;
                x21 = this.CurrentOrderLabel;
                x22 = this.<Item>k__BackingField;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E7E42C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = t1;
            x21 = this.CurrentOrderLabel;
            x22 = this.<Item>k__BackingField;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E7E42C:
            if (*(0x3B067FB) != 0) goto L_1E7E44C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E7E44C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1E7E460;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1E7E460:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E7E4E0;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x23 = t2;
                goto L_1E7E48C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x23 = t2;
            L_1E7E48C:
            t3 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetOrdersTextAndFleetStatus(x22, x23);
            if (x21 == 0) {
                x0 = t3;
                goto L_1E7E4E0;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x558))(x21, t3, MEM64(MEM64(x21) + 0x560), x3, x4, x5, x6, x7);
            L_1E7E4B8:
            if (this.IdleGraphic == 0) {
                x0 = this.IdleGraphic;
                goto L_1E7E4E0;
            }
            UnityEngine.Behaviour.set_enabled(this.IdleGraphic, ((-x20) & 1)); // tail call
            return;
            L_1E7E4E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7E238 Offset: 0x1E7E238
        private void RefreshLocationLabel()
        {
            if ((*(0x3B0A512) & 1) != 0) {
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E7E27C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            *(0x3B0A512) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E7E27C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = this.LocationLabel;
                goto L_1E7E290;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = this.LocationLabel;
            L_1E7E290:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1E7E2B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1E7E2B0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E7E2C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E7E2C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E7E380;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM8(x23 + 0x7FB) != 0) {
                x21 = t1;
                goto L_1E7E2F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x21 = t1;
            L_1E7E2F8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1E7E30C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1E7E30C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E7E380;
            if (this.<Item>k__BackingField == 0) goto L_1E7E380;
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                x22 = MEM64(this.<Item>k__BackingField + 0x20);
                goto L_1E7E340;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            x22 = MEM64(this.<Item>k__BackingField + 0x20);
            L_1E7E340:
            t2 = Pixelfactor.IP.UnitNamer.GetSectorNameAndDistanceForFaction(x21, x20, x22, 0);
            if (x19 == 0) {
                x0 = t2;
                goto L_1E7E380;
            }
            goto MEM64(MEM64(x19) + 0x558); // indirect jump / switch
            L_1E7E380:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7EAC4 Offset: 0x1E7EAC4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
