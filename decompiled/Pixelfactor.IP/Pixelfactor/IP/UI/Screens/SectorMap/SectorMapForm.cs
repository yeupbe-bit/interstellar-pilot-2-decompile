// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.SectorMap
// TypeDefIndex: 522
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.SectorMap
{
    public class SectorMapForm : MonoBehaviour
    {
        // ---- Fields ----
        public Transform StaticTargetInfoTransform; // 0x18
        public float TimeBetweenUnitRefresh; // 0x20
        public bool AutoRefresh; // 0x24
        public Button ConfirmSelectionButton; // 0x28
        public Button CenterOnPlayerButton; // 0x30
        private Sector sector; // 0x38
        public SectorMapSceneDrawer SectorMapDrawer; // 0x40
        public SectorMapLabelDrawer SectorMapLabelDrawer; // 0x48
        public Text TitleLabel; // 0x50
        public SectorMap SectorMap; // 0x58
        public SectorMapZoomer Zoomer; // 0x60
        public bool AllowSelectionConfirm; // 0x68
        public Action<SectorMapForm, SectorMapSelectionItem> SelectedCallback; // 0x70
        public float NextMapAutoRebuildTime; // 0x78

        // ---- Methods ----

        // RVA: 0x21BDFB0 Offset: 0x21BDFB0
        public Sector get_Sector()
        {
            return this.sector;
        }

        // RVA: 0x21BDFB8 Offset: 0x21BDFB8
        public void set_Sector(Sector value)
        {
            if ((*(0x3B0C3A6) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21BDFF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3A6) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_21BDFF4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x38);
                x22 = this.sector;
                goto L_21BE00C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x38);
            x22 = this.sector;
            L_21BE00C:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_21BE0F0;
            this.sector = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.SectorMapDrawer;
                goto L_21BE044;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.SectorMapDrawer;
            L_21BE044:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_21BE06C;
            if (this.SectorMapDrawer == 0) {
                x0 = this.SectorMapDrawer;
                goto L_21BE100;
            }
            MEM64(this.SectorMapDrawer + 0x30) = this.sector;
            IL2CPP_WRITE_BARRIER((this.SectorMapDrawer + 0x30), this.sector);
            L_21BE06C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.SectorMap;
                goto L_21BE080;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.SectorMap;
            L_21BE080:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_21BE0B4;
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21BE100;
            }
            MEM64(this.SectorMap + 0x30) = this.sector;
            IL2CPP_WRITE_BARRIER((this.SectorMap + 0x30), this.sector);
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21BE100;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.OnSectorChanged(this.SectorMap);
            L_21BE0B4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x20);
                goto L_21BE0C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x20);
            L_21BE0C8:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_21BE0F0;
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.SetTitleToSectorName(this); // tail call
            return;
            L_21BE0F0:
            return;
            L_21BE100:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BE17C Offset: 0x21BE17C
        private void Awake()
        {
            if ((*(0x3B0C3A7) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21BE1DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.ConfirmSelectionButtonClicked()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.SectorMapCurrentTargetController_SelectedObjectChanged()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CenterOnLocalUnit()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.SelectedObjectChangedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C3A7) = 1;
            L_21BE1DC:
            if (this.CenterOnPlayerButton == 0) goto L_21BE2CC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21BE2CC;
            UnityEngine.Events.UnityAction.ctor(x0, this.SectorMap, methodof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CenterOnLocalUnit()));
            if (MEM64(this.CenterOnPlayerButton + 0xF8) == 0) goto L_21BE2CC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CenterOnPlayerButton + 0xF8), x0);
            if (this.ConfirmSelectionButton == 0) goto L_21BE2CC;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_21BE2CC;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.ConfirmSelectionButtonClicked()));
            if (MEM64(this.ConfirmSelectionButton + 0xF8) == 0) goto L_21BE2CC;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ConfirmSelectionButton + 0xF8), x0);
            if (this.SectorMap == 0) goto L_21BE2CC;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.SelectedObjectChangedHandler));
            if (x0 == 0) goto L_21BE2CC;
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.SelectedObjectChangedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.SectorMapCurrentTargetController_SelectedObjectChanged()));
            if (MEM64(this.SectorMap + 0xC0) == 0) goto L_21BE2CC;
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.add_SelectedObjectChanged(MEM64(this.SectorMap + 0xC0), x0); // tail call
            return;
            L_21BE2CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BE2D0 Offset: 0x21BE2D0
        private void SectorMapCurrentTargetController_SelectedObjectChanged(SectorMapCurrentTargetController sender, Nullable<SectorMapSelectionItem> newItem)
        {
            if (this.SectorMapDrawer == 0) {
                x0 = this.SectorMapDrawer;
                x1 = sender;
                x2 = newItem;
                goto L_21BE2E4;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.RefreshUnitLabels(this.SectorMapDrawer); // tail call
            return;
            L_21BE2E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BE65C Offset: 0x21BE65C
        public bool CanCenterOnLocalUnit()
        {
            if ((*(0x3B0C3A8) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21BE69C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3A8) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21BE69C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21BE6AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21BE6AC:
            if (*(0x3B067FB) != 0) goto L_21BE6CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21BE6CC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21BE6E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21BE6E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21BE76C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21BE714;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21BE714:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21BE75C;
            if (x20 == 0) {
                x0 = t2;
                goto L_21BE76C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.sector;
                x20 = MEM64(x20 + 0x20);
                goto L_21BE744;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.sector;
            x20 = MEM64(x20 + 0x20);
            L_21BE744:
            return UnityEngine.Object.op_Equality(x20, x19); // tail call
            L_21BE75C:
            return 0;
            L_21BE76C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BE770 Offset: 0x21BE770
        public void Refresh()
        {
            if ((*(0x3B0C3A9) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21BE7A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3A9) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21BE7A4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.sector;
                goto L_21BE7B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.sector;
            L_21BE7B8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21BE7E8;
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.Redraw(this);
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21BE7F4;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.Refresh(this.SectorMap); // tail call
            return;
            L_21BE7E8:
            return;
            L_21BE7F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BE7F8 Offset: 0x21BE7F8
        public void Redraw()
        {
            if ((*(0x3B0C3AA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21BE82C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3AA) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21BE82C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.SectorMapDrawer;
                goto L_21BE840;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.SectorMapDrawer;
            L_21BE840:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21BE868;
            if (this.SectorMapDrawer == 0) {
                x0 = this.SectorMapDrawer;
                goto L_21BE874;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.RebuildMap(this.SectorMapDrawer); // tail call
            return;
            L_21BE868:
            return;
            L_21BE874:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BF120 Offset: 0x21BF120
        private void ConfirmSelectionButtonClicked()
        {
            if ((*(0x3B0C3AB) & 1) != 0) {
                x19 = this;
                goto L_21BF150;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<SectorMapSelectionItem>.get_HasValue()));
            *(0x3B0C3AB) = 1;
            L_21BF150:
            if (this.AllowSelectionConfirm == 0) goto L_21BF184;
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21BF194;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.get_SelectedObject(this.SectorMap);
            if (local_8 == 0) goto L_21BF184;
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.RaiseSelectionConfirmedEvent(this); // tail call
            return;
            L_21BF184:
            return;
            L_21BF194:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BF198 Offset: 0x21BF198
        private void RaiseSelectionConfirmedEvent()
        {
            if ((*(0x3B0C3AC) & 1) != 0) {
                x19 = this;
                x8 = *(0x3B0C3AC);
                goto L_21BF1C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<SectorMapSelectionItem>.get_Value()));
            *(0x3B0C3AC) = 1;
            x8 = 1;
            L_21BF1C8:
            local_70 = 0;
            local_50 = f0;
            local_58 = f0;
            if (this.SelectedCallback == 0) goto L_21BF23C;
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21BF24C;
            }
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.get_SelectedObject(this.SectorMap);
            local_70 = local_48;
            local_50 = local_28;
            local_58 = local_38;
            System.Nullable<SectorMapSelectionItem>.get_Value((sp + 0x50));
            local_0 = local_80;
            local_8 = local_88;
            local_80 = local_80;
            local_88 = local_88;
            t2 = INDIRECT_CALL(MEM64(this.SelectedCallback + 0x18))(MEM64(this.SelectedCallback + 0x40), this, (sp + 0x80), MEM64(this.SelectedCallback + 0x28), x4, x5, x6, x7);
            L_21BF23C:
            return;
            L_21BF24C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BF250 Offset: 0x21BF250
        public void Tick()
        {
            if ((*(0x3B0C3AD) & 1) != 0) {
                x19 = this;
                goto L_21BF27C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3AD) = 1;
            L_21BF27C:
            if (this.Zoomer == 0) {
                x0 = this.Zoomer;
                goto L_21BF378;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapZoomer.Tick(this.Zoomer);
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21BF378;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.UpdateMapSize(this.SectorMap);
            if (this.SectorMapDrawer == 0) {
                x0 = this.SectorMapDrawer;
                goto L_21BF378;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.RefreshItemVisibility(this.SectorMapDrawer);
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21BF378;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.RepositionMapItems(this.SectorMap);
            if (this.SectorMap == 0) goto L_21BF378;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.SectorMap + 0xC0);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21BF2D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.SectorMap + 0xC0);
            x21 = &slot(typeof(UnityEngine.Object));
            L_21BF2D0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21BF2F8;
            if (this.SectorMap == 0) {
                x0 = t1;
                goto L_21BF378;
            }
            if (MEM64(this.SectorMap + 0xC0) == 0) {
                x0 = MEM64(this.SectorMap + 0xC0);
                goto L_21BF378;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.Tick(MEM64(this.SectorMap + 0xC0));
            L_21BF2F8:
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.RefreshButtons(this);
            if (this.AutoRefresh == 0) goto L_21BF364;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.sector;
                goto L_21BF31C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.sector;
            L_21BF31C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21BF364;
            t3 = UnityEngine.Time.get_realtimeSinceStartup();
            if (t3 <= this.NextMapAutoRebuildTime) goto L_21BF364;
            if (this.SectorMapDrawer == 0) {
                x0 = this.SectorMapDrawer;
                goto L_21BF378;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSceneDrawer.RebuildMap(this.SectorMapDrawer);
            t4 = UnityEngine.Time.get_realtimeSinceStartup();
            this.NextMapAutoRebuildTime = (t4 + this.TimeBetweenUnitRefresh);
            L_21BF364:
            if (this.SectorMapLabelDrawer == 0) {
                x0 = this.SectorMapLabelDrawer;
                goto L_21BF378;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapLabelDrawer.Tick(this.SectorMapLabelDrawer); // tail call
            return;
            L_21BF378:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BF4E4 Offset: 0x21BF4E4
        public void SetNextMapAutoRebuildTime()
        {
            t1 = UnityEngine.Time.get_realtimeSinceStartup();
            this.NextMapAutoRebuildTime = (t1 + this.TimeBetweenUnitRefresh);
            return;
        }

        // RVA: 0x21BF3F8 Offset: 0x21BF3F8
        private void RefreshButtons()
        {
            if ((*(0x3B0C3AE) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21BF43C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<SectorMapSelectionItem>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3AE) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21BF43C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.CenterOnPlayerButton;
                goto L_21BF450;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.CenterOnPlayerButton;
            L_21BF450:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21BF484;
            t2 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapForm.CanCenterOnLocalUnit(this);
            if (this.CenterOnPlayerButton == 0) {
                x0 = t2;
                goto L_21BF4E0;
            }
            UnityEngine.UI.Selectable.set_interactable(this.CenterOnPlayerButton, (t2 & 1));
            L_21BF484:
            if (this.ConfirmSelectionButton == 0) {
                x0 = this.ConfirmSelectionButton;
                goto L_21BF4E0;
            }
            t3 = UnityEngine.Component.get_gameObject(this.ConfirmSelectionButton);
            if (this.AllowSelectionConfirm == 0) {
                x0 = t3;
                x20 = t3;
                goto L_21BF4D8;
            }
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21BF4E0;
            }
            t4 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.get_SelectedObject(this.SectorMap);
            if (t3 == 0) {
                x0 = t4;
                x1 = (local_8 != 0 ? 1 : 0);
                goto L_21BF4E0;
            }
            x20 = t3;
            L_21BF4C0:
            UnityEngine.GameObject.SetActive(x20, (local_8 != 0 ? 1 : 0)); // tail call
            return;
            L_21BF4D8:
            if (x20 != 0) goto L_21BF4C0;
            x1 = 0;
            L_21BF4E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BE104 Offset: 0x21BE104
        public void SetTitleToSectorName()
        {
            if ((*(0x3B0C3AF) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21BE130;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Sector Map - {0}" /* string literal */);
            *(0x3B0C3AF) = 1;
            L_21BE130:
            if (this.sector == 0) goto L_21BE178;
            t1 = System.String.Format("Sector Map - {0}" /* string literal */, MEM64(this.sector + 0xB0));
            if (this.TitleLabel == 0) {
                x0 = t1;
                goto L_21BE178;
            }
            goto MEM64(MEM64(this.TitleLabel) + 0x5E8); // indirect jump / switch
            L_21BE178:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BF874 Offset: 0x21BF874
        public string get_Title()
        {
            if (this.TitleLabel == 0) {
                x0 = this.TitleLabel;
                goto L_21BF894;
            }
            goto MEM64(MEM64(this.TitleLabel) + 0x5D8); // indirect jump / switch
            L_21BF894:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BF850 Offset: 0x21BF850
        public void set_Title(string value)
        {
            if (this.TitleLabel == 0) {
                x0 = this.TitleLabel;
                x1 = value;
                goto L_21BF870;
            }
            goto MEM64(MEM64(this.TitleLabel) + 0x5E8); // indirect jump / switch
            L_21BF870:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BF898 Offset: 0x21BF898
        public void SelectAndCenterOnUnit(Unit unit)
        {
            if (this.SectorMap == 0) {
                x0 = this;
                x1 = unit;
                goto L_21BF904;
            }
            t1 = Pixelfactor.IP.UI.Screens.SectorMap.SectorMapSelectionItem.FromUnit(unit);
            local_40 = local_20;
            local_48 = local_28;
            if (MEM64(this.SectorMap + 0xC0) == 0) {
                x0 = t1;
                goto L_21BF904;
            }
            local_0 = local_20;
            local_8 = local_28;
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMapCurrentTargetController.TrySelect(MEM64(this.SectorMap + 0xC0), sp);
            if (this.SectorMap == 0) {
                x0 = this.SectorMap;
                goto L_21BF904;
            }
            Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.CenterOnUnit(this.SectorMap, unit);
            return;
            L_21BF904:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21BF908 Offset: 0x21BF908
        public void .ctor()
        {
            this.TimeBetweenUnitRefresh = 0x40000000;
            this.AutoRefresh = 1;
            this.NextMapAutoRebuildTime = 0x7f7fffff;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
