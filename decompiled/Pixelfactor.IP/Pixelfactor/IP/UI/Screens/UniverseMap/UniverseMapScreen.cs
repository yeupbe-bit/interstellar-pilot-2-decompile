// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UniverseMap
// TypeDefIndex: 382
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UniverseMap
{
    public class UniverseMapScreen : EngineScreen
    {
        // ---- Fields ----
        public bool IgnoreIntel; // 0xB2
        public Func<UniverseMapItemUI, bool> SelectingSectorItem; // 0xB8
        public IEnumerable<Sector> CustomDisplayedSectors; // 0xC0
        public Button ClearSelectionButton; // 0xC8
        public float MinItemScale; // 0xD0
        public UniverseMapZoomer Zoomer; // 0xD8
        public Button CenterOnOriginButton; // 0xE0
        public Button RenameSectorButton; // 0xE8
        public Button RestrictSectorNavigationButton; // 0xF0
        public Button AllowSectorNavigationButton; // 0xF8
        public Button ConfirmSectorSelectionButton; // 0x100
        public IEnumerable<Sector> EnabledSectors; // 0x108
        public Text TitleLabel; // 0x110
        public bool ShowSelectedSectorInfo; // 0x118
        public Action<UniverseMapScreen, Sector> SectorSelectedCallback; // 0x120
        public float ConnectionAlpha; // 0x128
        public Button ViewSectorMapButton; // 0x130
        public Button SetWaypointToSectorButton; // 0x138
        public Button FlyToSectorButton; // 0x140
        public Button ViewPropertyButton; // 0x148
        public Button ViewFleetsButton; // 0x150
        public bool AllowSectorSelection; // 0x158
        public bool AllowSectorSelectionPick; // 0x159
        private float defaultScaleFactor; // 0x15C
        public float ConnectionRotationZFudge; // 0x160
        private UniverseMapItemUI selectedSectorItem; // 0x168
        public Color DefaultSceneColor; // 0x170
        public Color DefaultSceneConnectionColor; // 0x180
        public float GutterSize; // 0x190
        public RectTransform ItemHolder; // 0x198
        public UniverseMapItemUI ItemPrefab; // 0x1A0
        private List<UniverseMapItemUI> mapItems; // 0x1A8
        public ScrollRect MapScrollView; // 0x1B0
        public UniverseMapConnectionItem SectorConnectionPrefab; // 0x1B8
        public UniverseMapConnectionItem SectorUnstableConnectionPrefab; // 0x1C0
        private List<UniverseMapConnectionItem> sectorConnections; // 0x1C8
        public Sprite ConnectionStubSprite; // 0x1D0
        public Sprite ConnectionSprite; // 0x1D8
        public float SceneConnectionStubLength; // 0x1E0
        public float SceneConnectionWidthScale; // 0x1E4
        public float StableConnectionLengthMultiplierFudge; // 0x1E8
        public float ScaleFactor; // 0x1EC
        public float MinScaleFactor; // 0x1F0
        public float MaxScaleFactor; // 0x1F4
        public float HideSelectorsScaleFactor; // 0x1F8
        public float DrawUnstableWormholeConnectionScaleFactor; // 0x1FC
        private List<Sector> sectorsToRender; // 0x200
        public GameObject SelectedSceneRoot; // 0x208
        public TextMeshProUGUI SelectedSectorLabel; // 0x210
        public Text SelectedSectorOwnershipLabel; // 0x218
        public Text SelectedSectorHomeSectorsLabel; // 0x220
        public Text SelectedSectorSecurityRatingLabel; // 0x228
        public bool UseSecurityColors; // 0x230
        public float WaypointSceneConnectionWidthScale; // 0x234
        private Vector3 worldCenterMapPosition; // 0x238
        public float DiscoveredSectorConnectionLengthMultiplier; // 0x244
        public float ShowLabelsScaleFactorThreshold; // 0x248

        // ---- Methods ----

        // RVA: 0x217E36C Offset: 0x217E36C
        internal void SetSectorFromOrderTarget(NewOrderTarget orderTarget)
        {
            if ((*(0x3B0C12F) & 1) != 0) {
                x0 = this;
                x1 = orderTarget;
                x19 = this;
                x20 = orderTarget;
                goto L_217E3A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C12F) = 1;
            L_217E3A8:
            if (orderTarget == 0) goto L_217E420;
            t1 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(orderTarget + 0x40));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_217E3E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_217E3E0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_217E414;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SelectSector(this, x20);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CenterOnSector(this, x20); // tail call
            return;
            L_217E414:
            return;
            L_217E420:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217E558 Offset: 0x217E558
        public void RestrictNavigationAway()
        {
            MEM8(this + 0xB1) = 0;
            MEM8(this + 0x18) = 1;
            this.ShowSelectedSectorInfo = 0;
            return;
        }

        // RVA: 0x217E56C Offset: 0x217E56C
        public GamePlayer get_LocalPlayer()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_217E588;
            }
            return MEM64(t1 + 0x4B0);
            L_217E588:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217E58C Offset: 0x217E58C
        public UniverseMapItemUI get_SelectedSectorItem()
        {
            return this.selectedSectorItem;
        }

        // RVA: 0x217E594 Offset: 0x217E594
        public void set_SelectedSectorItem(UniverseMapItemUI value)
        {
            if ((*(0x3B0C130) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_217E5D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C130) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_217E5D0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.selectedSectorItem;
                goto L_217E5E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.selectedSectorItem;
            L_217E5E4:
            t1 = UnityEngine.Object.op_Inequality(x20, value);
            if ((t1 & 1) == 0) goto L_217E688;
            MEM64((this + 0x168)) = value;
            IL2CPP_WRITE_BARRIER((this + 0x168), value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x168);
                x22 = MEM64((this + 0x168));
                goto L_217E620;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x168);
            x22 = MEM64((this + 0x168));
            L_217E620:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_217E640;
            if (x22 == 0) {
                x0 = t2;
                goto L_217E698;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.RefreshSelectedImage(x22);
            L_217E640:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_217E654;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_217E654:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_217E674;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_217E698;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.RefreshSelectedImage(MEM64(x20));
            L_217E674:
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.OnCurrentItemChanged(this); // tail call
            return;
            L_217E688:
            return;
            L_217E698:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217E424 Offset: 0x217E424
        public void SelectSector(Sector sector)
        {
            if ((*(0x3B0C131) & 1) != 0) {
                x19 = this;
                x20 = sector;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_217E460;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C131) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_217E460:
            t1 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.GetSectorItem(this, sector);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t1;
                goto L_217E484;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t1;
            L_217E484:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_217E4BC;
            t3 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.GetSectorItem(this, sector);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_SelectedSectorItem(this, t3); // tail call
            return;
            L_217E4BC:
            return;
        }

        // RVA: 0x217E69C Offset: 0x217E69C
        private void OnCurrentItemChanged()
        {
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RefreshSelectedSectorRoot(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RefreshSelectedSectorInfo(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RefreshSelectedSectorButtonsEnabled(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RefreshConfirmSelectionButton(this); // tail call
            return;
        }

        // RVA: 0x217EBAC Offset: 0x217EBAC
        private bool ShouldShowAllowSectorNavigationButton()
        {
            if ((*(0x3B0C132) & 1) != 0) {
                x19 = this;
                goto L_217EBF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C132) = 1;
            L_217EBF4:
            if (this.AllowSectorSelection == 0) goto L_217ED48;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.selectedSectorItem;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_217EC18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.selectedSectorItem;
            x23 = &slot(typeof(UnityEngine.Object));
            L_217EC18:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_217ED48;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_217EC44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_217EC44:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_217EC64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_217EC64:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_217EC78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_217EC78:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_217ED5C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t2;
                goto L_217ECA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t2;
            L_217ECA4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_217ED48;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_217ECC8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_217ECC8:
            if (MEM8(x22 + 0x7FB) != 0) goto L_217ECE4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_217ECE4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_217ECF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_217ECF8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_217ED5C;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t4 == 0) {
                x0 = t4;
                goto L_217ED5C;
            }
            if (this.selectedSectorItem == 0) {
                x0 = t4;
                goto L_217ED5C;
            }
            if (MEM64(this.selectedSectorItem + 0x88) == 0) {
                x0 = t4;
                goto L_217ED5C;
            }
            if (MEM64(t4 + 0xF0) == 0) {
                x0 = MEM64(t4 + 0xF0);
                goto L_217ED5C;
            }
            return System.Collections.Generic.HashSet<int>.Contains(MEM64(t4 + 0xF0), MEM32(MEM64(this.selectedSectorItem + 0x88) + 0x70)); // tail call
            L_217ED48:
            return 0;
            L_217ED5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217DD84 Offset: 0x217DD84
        internal void TrySelect(UniverseMapItemUI universeMapItemUI)
        {
            if (this.SelectingSectorItem == 0) {
                x19 = this;
                x20 = universeMapItemUI;
                goto L_217DDB4;
            }
            t1 = INDIRECT_CALL(MEM64(this.SelectingSectorItem + 0x18))(MEM64(this.SelectingSectorItem + 0x40), universeMapItemUI, MEM64(this.SelectingSectorItem + 0x28), x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_217DDC8;
            L_217DDB4:
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_SelectedSectorItem(this, universeMapItemUI); // tail call
            return;
            L_217DDC8:
            return;
        }

        // RVA: 0x217ED60 Offset: 0x217ED60
        private bool ShouldShowRestrictSectorNavigationButton()
        {
            if ((*(0x3B0C133) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_217EDA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C133) = 1;
            L_217EDA8:
            if (this.AllowSectorSelection == 0) {
                x8 = this.AllowSectorSelection;
                goto L_217EEFC;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.selectedSectorItem;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_217EDCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.selectedSectorItem;
            x23 = &slot(typeof(UnityEngine.Object));
            L_217EDCC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_217EEF8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_217EDF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_217EDF8:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_217EE18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_217EE18:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_217EE2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_217EE2C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_217EF10;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t2;
                goto L_217EE58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t2;
            L_217EE58:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_217EEF8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_217EE7C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_217EE7C:
            if (MEM8(x22 + 0x7FB) != 0) goto L_217EE98;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_217EE98:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_217EEAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_217EEAC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_217EF10;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t4 == 0) {
                x0 = t4;
                goto L_217EF10;
            }
            if (this.selectedSectorItem == 0) {
                x0 = t4;
                goto L_217EF10;
            }
            if (MEM64(this.selectedSectorItem + 0x88) == 0) {
                x0 = t4;
                goto L_217EF10;
            }
            if (MEM64(t4 + 0xF0) == 0) {
                x0 = MEM64(t4 + 0xF0);
                goto L_217EF10;
            }
            t5 = System.Collections.Generic.HashSet<int>.Contains(MEM64(t4 + 0xF0), MEM32(MEM64(this.selectedSectorItem + 0x88) + 0x70));
            x0 = t5;
            x8 = (t5 ^ 1);
            goto L_217EEFC;
            L_217EEF8:
            x8 = 0;
            L_217EEFC:
            return (x8 & 1);
            L_217EF10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217EB10 Offset: 0x217EB10
        private void RefreshConfirmSelectionButton()
        {
            if ((*(0x3B0C134) & 1) != 0) {
                x20 = this;
                goto L_217EB3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C134) = 1;
            L_217EB3C:
            if (this.ConfirmSectorSelectionButton == 0) {
                x0 = this.ConfirmSectorSelectionButton;
                goto L_217EBA8;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ConfirmSectorSelectionButton);
            if (this.AllowSectorSelectionPick == 0) {
                x19 = t1;
                goto L_217EBA0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x20 = this.selectedSectorItem;
                goto L_217EB74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x20 = this.selectedSectorItem;
            L_217EB74:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if (x19 == 0) {
                x0 = t2;
                goto L_217EBA8;
            }
            x0 = t2;
            L_217EB88:
            UnityEngine.GameObject.SetActive(x19, (x0 & 1)); // tail call
            return;
            L_217EBA0:
            if (x19 != 0) {
                x0 = 0;
                goto L_217EB88;
            }
            x0 = 0;
            L_217EBA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217E7A8 Offset: 0x217E7A8
        private void RefreshSelectedSectorRoot()
        {
            if ((*(0x3B0C135) & 1) != 0) {
                x20 = this;
                goto L_217E7D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C135) = 1;
            L_217E7D4:
            if (this.SelectedSceneRoot == 0) {
                x0 = this.SelectedSceneRoot;
                goto L_217E840;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.SelectedSceneRoot);
            if (this.ShowSelectedSectorInfo == 0) {
                x19 = t1;
                goto L_217E838;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x20 = this.selectedSectorItem;
                goto L_217E80C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x20 = this.selectedSectorItem;
            L_217E80C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if (x19 == 0) {
                x0 = t2;
                goto L_217E840;
            }
            x0 = t2;
            L_217E820:
            UnityEngine.GameObject.SetActive(x19, (x0 & 1)); // tail call
            return;
            L_217E838:
            if (x19 != 0) {
                x0 = 0;
                goto L_217E820;
            }
            x0 = 0;
            L_217E840:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217BF04 Offset: 0x217BF04
        public Vector3 GetSectorLocalPosition(Sector scene)
        {
            if (scene == 0) {
                x0 = this;
                x1 = scene;
                goto L_217BF3C;
            }
            return this;
            L_217BF3C:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x217EF14 Offset: 0x217EF14
        public Vector3 GetLocalPosition(Vector3 universePosition)
        {
            return this;
        }

        // RVA: 0x217E844 Offset: 0x217E844
        public void RefreshSelectedSectorInfo()
        {
            if ((*(0x3B0C136) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_217E878;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C136) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_217E878:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.selectedSectorItem;
                goto L_217E88C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.selectedSectorItem;
            L_217E88C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_217E998;
            if (this.selectedSectorItem == 0) {
                x0 = t1;
                goto L_217E9A4;
            }
            if (MEM64(this.selectedSectorItem + 0x88) == 0) {
                x0 = t1;
                goto L_217E9A4;
            }
            if (this.SelectedSectorLabel == 0) {
                x0 = this.SelectedSectorLabel;
                goto L_217E9A4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.SelectedSectorLabel) + 0x558))(this.SelectedSectorLabel, MEM64(MEM64(this.selectedSectorItem + 0x88) + 0xB0), MEM64(MEM64(this.SelectedSectorLabel) + 0x560), x3, x4, x5, x6, x7);
            if (this.selectedSectorItem == 0) {
                x0 = t2;
                goto L_217E9A4;
            }
            t3 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.GetSectorOwnershipDescription(t2, MEM64(this.selectedSectorItem + 0x88));
            if (this.SelectedSectorOwnershipLabel == 0) {
                x0 = t3;
                goto L_217E9A4;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.SelectedSectorOwnershipLabel) + 0x5E8))(this.SelectedSectorOwnershipLabel, t3, MEM64(MEM64(this.SelectedSectorOwnershipLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.selectedSectorItem == 0) {
                x0 = t4;
                goto L_217E9A4;
            }
            t5 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.GetSectorOwnershipColor(t4, MEM64(this.selectedSectorItem + 0x88));
            if (this.SelectedSectorOwnershipLabel == 0) {
                x0 = t5;
                goto L_217E9A4;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.SelectedSectorOwnershipLabel) + 0x2A8))(this.SelectedSectorOwnershipLabel, MEM64(MEM64(this.SelectedSectorOwnershipLabel) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (this.selectedSectorItem == 0) {
                x0 = t6;
                goto L_217E9A4;
            }
            t7 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.GetSectorHomeSectorsDescription(t6, MEM64(this.selectedSectorItem + 0x88));
            if (this.SelectedSectorHomeSectorsLabel == 0) {
                x0 = t7;
                goto L_217E9A4;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(this.SelectedSectorHomeSectorsLabel) + 0x5E8))(this.SelectedSectorHomeSectorsLabel, t7, MEM64(MEM64(this.SelectedSectorHomeSectorsLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (this.selectedSectorItem == 0) {
                x0 = t8;
                goto L_217E9A4;
            }
            if (MEM64(this.selectedSectorItem + 0x88) == 0) {
                x0 = MEM64(this.selectedSectorItem + 0x88);
                goto L_217E9A4;
            }
            t9 = Pixelfactor.IP.Engine.Sector.GetSectorSecurityLevelDescription(MEM64(this.selectedSectorItem + 0x88));
            if (this.SelectedSectorSecurityRatingLabel == 0) {
                x0 = t9;
                goto L_217E9A4;
            }
            goto MEM64(MEM64(this.SelectedSectorSecurityRatingLabel) + 0x5E8); // indirect jump / switch
            L_217E998:
            return;
            L_217E9A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217F5DC Offset: 0x217F5DC
        private string GetSectorSecurityLevelDescription(Sector sector)
        {
            if (sector == 0) {
                x0 = this;
                x1 = sector;
                goto L_217F5EC;
            }
            return Pixelfactor.IP.Engine.Sector.GetSectorSecurityLevelDescription(sector); // tail call
            L_217F5EC:
            local_-10 = x30;
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217F2CC Offset: 0x217F2CC
        private string GetSectorHomeSectorsDescription(Sector sector)
        {
            if ((*(0x3B0C137) & 1) != 0) {
                x1 = sector;
                x19 = sector;
                x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c__DisplayClass75_0));
                goto L_217F3AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<Faction, long>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<Faction, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Take<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Faction, long>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c.<GetSectorHomeSectorsDescription>b__75_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c.<GetSectorHomeSectorsDescription>b__75_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c__DisplayClass75_0.<GetSectorHomeSectorsDescription>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c__DisplayClass75_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(", " /* string literal */);
            *(0x3B0C137) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c__DisplayClass75_0));
            L_217F3AC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_217F5D8;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = sector;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), sector);
            if (MEM64((x0 + 0x10)) == 0) goto L_217F5D8;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Faction, bool>));
            if (x0 == 0) goto L_217F5D8;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c__DisplayClass75_0.<GetSectorHomeSectorsDescription>b__0()));
            t1 = System.Linq.Enumerable.Where<object>(MEM64(MEM64((x0 + 0x10)) + 0x40), x0);
            t2 = System.Linq.Enumerable.Any<object>(t1);
            if ((t2 & 1) == 0) goto L_217F5BC;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c);
                x19 = &slot(", " /* string literal */);
                x20 = t1;
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c));
                goto L_217F468;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c);
            x19 = &slot(", " /* string literal */);
            x20 = t1;
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c));
            L_217F468:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x19 = MEM64(x19);
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_217F4D4;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = MEM64(x19);
                x21 = &slot(typeof(System.Func<Faction, long>));
                goto L_217F490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x19 = MEM64(x19);
            x21 = &slot(typeof(System.Func<Faction, long>));
            L_217F490:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_217F5D8;
            System.Func<object, long>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c.<GetSectorHomeSectorsDescription>b__75_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_217F4D4:
            t3 = System.Linq.Enumerable.OrderByDescending<object, long>(x20, x21);
            t4 = System.Linq.Enumerable.Take<object>(t3, 3);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t4;
                x8 = MEM64(x23);
                goto L_217F51C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t4;
            x8 = MEM64(x23);
            L_217F51C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_217F588;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Faction, string>));
                goto L_217F544;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<Faction, string>));
            x8 = MEM64(x23);
            L_217F544:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_217F5D8;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c.<GetSectorHomeSectorsDescription>b__75_2()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_217F588:
            t5 = System.Linq.Enumerable.Select<object, object>(x20, x21);
            return System.String.Join(x19, t5); // tail call
            L_217F5BC:
            return "-" /* string literal */;
            L_217F5D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217F178 Offset: 0x217F178
        private Color GetSectorOwnershipColor(Sector sector)
        {
            if ((*(0x3B0C138) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                goto L_217F1B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C138) = 1;
            L_217F1B4:
            if (sector == 0) goto L_217F2C8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x21 = MEM64(sector + 0x110);
                goto L_217F1DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = MEM64(sector + 0x110);
            L_217F1DC:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x22 = t1;
                goto L_217F204;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x22 = t1;
            L_217F204:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_217F224;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_217F224:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_217F238;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_217F238:
            if ((x22 & 1) == 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_217F2AC;
            }
            if (MEM8(x23 + 0x7FB) != 0) {
                x19 = MEM64(sector + 0x110);
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_217F264;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x23 + 0x7FB) = 1;
            x0 = MEM64(x20);
            x19 = MEM64(sector + 0x110);
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_217F264:
            if (MEM32(x0 + 0xE0) != 0) goto L_217F274;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_217F274:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_217F2C8;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x21 == 0) {
                x0 = t2;
                goto L_217F2C8;
            }
            return Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(x21, x19, t2); // tail call
            L_217F2AC:
            if (x21 == 0) goto L_217F2C8;
            return Pixelfactor.IP.Engine.EngineASX.get_AttitudeNeutralColor(x21); // tail call
            L_217F2C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217EF38 Offset: 0x217EF38
        private string GetSectorOwnershipDescription(Sector sector)
        {
            if ((*(0x3B0C139) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                goto L_217EFA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("an unknown empire" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Home of " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Controlled by " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("[Unclaimed]" /* string literal */);
            *(0x3B0C139) = 1;
            L_217EFA8:
            if (sector == 0) goto L_217F174;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(sector + 0x110);
                goto L_217EFC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(sector + 0x110);
            L_217EFC8:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_217EFFC;
            return "[Unclaimed]" /* string literal */;
            L_217EFFC:
            il2cpp_helper_0x218DD08("[Unclaimed]" /* string literal */); // tail call
            return x0;
            L_217F174:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217F5FC Offset: 0x217F5FC
        public void CenterOnPlayerSector()
        {
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_217F628;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(t1);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CenterOnSector(this, t2); // tail call
            return;
            L_217F628:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217F62C Offset: 0x217F62C
        public void CenterOnOrderTargetSector(NewOrderTarget newOrderTarget)
        {
            if ((*(0x3B0C13A) & 1) != 0) {
                x0 = this;
                x1 = newOrderTarget;
                x19 = this;
                x20 = newOrderTarget;
                goto L_217F668;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C13A) = 1;
            L_217F668:
            if (newOrderTarget == 0) goto L_217F6D4;
            t1 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(newOrderTarget + 0x40));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_217F6A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_217F6A0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_217F6C8;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CenterOnSector(this, x20); // tail call
            return;
            L_217F6C8:
            return;
            L_217F6D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217E4CC Offset: 0x217E4CC
        public void CenterOnSector(Sector sector)
        {
            if ((*(0x3B0C13B) & 1) != 0) {
                x1 = sector;
                x19 = this;
                x20 = sector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_217E508;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C13B) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_217E508:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_217E518;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_217E518:
            t1 = UnityEngine.Object.op_Inequality(sector, 0);
            if ((t1 & 1) == 0) goto L_217E540;
            if (sector == 0) {
                x0 = t1;
                goto L_217E554;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CenterOnMapPosition(this, x1);
            L_217E540:
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RemoveScrollVelocity(this); // tail call
            return;
            L_217E554:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217F738 Offset: 0x217F738
        public void RemoveScrollVelocity()
        {
            if (*(0x3B0670E) != 0) {
                x0 = this;
                x19 = this.MapScrollView;
                goto L_217F764;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector2));
            *(0x3B0670E) = 1;
            x19 = this.MapScrollView;
            L_217F764:
            if (x19 == 0) goto L_217F78C;
            MEM64(x19 + 0xB0) = MEM64(MEM64(typeof(UnityEngine.Vector2) + 0xB8));
            return;
            L_217F78C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217F6D8 Offset: 0x217F6D8
        public void CenterOnMapPosition(Vector3 position)
        {
            if (this.ItemHolder == 0) {
                x0 = this.ItemHolder;
                x1 = position;
                goto L_217F734;
            }
            t1 = UnityEngine.Component.get_transform(this.ItemHolder);
            if (t1 == 0) {
                x0 = t1;
                goto L_217F734;
            }
            UnityEngine.Transform.set_localPosition(t1, 0); // tail call
            return;
            L_217F734:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217F790 Offset: 0x217F790
        protected override void awake()
        {
            if ((*(0x3B0C13C) & 1) != 0) {
                x19 = this;
                goto L_217F844;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.AllowSectorNavigationButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CenterOnOriginButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ClearSelectionButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ConfirmSectorSelectionButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.FlyToSectorButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RenameSectorButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RestrictSectorNavigationButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SetWaypointToSectorButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ViewFleetsButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ViewPropertyButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ViewSectorMapButtonClick()));
            *(0x3B0C13C) = 1;
            L_217F844:
            Pixelfactor.IP.UI.EngineScreen.awake(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.OnCurrentItemChanged(this);
            if (this.ViewSectorMapButton == 0) goto L_217FB8C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_217FB8C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ViewSectorMapButtonClick()));
            if (MEM64(this.ViewSectorMapButton + 0xF8) == 0) goto L_217FB8C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ViewSectorMapButton + 0xF8), x0);
            if (this.FlyToSectorButton == 0) goto L_217FB8C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_217FB8C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.FlyToSectorButtonClick()));
            if (MEM64(this.FlyToSectorButton + 0xF8) == 0) goto L_217FB8C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.FlyToSectorButton + 0xF8), x0);
            if (this.ViewPropertyButton == 0) goto L_217FB8C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_217FB8C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ViewPropertyButtonClick()));
            if (MEM64(this.ViewPropertyButton + 0xF8) == 0) goto L_217FB8C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ViewPropertyButton + 0xF8), x0);
            if (this.ViewFleetsButton == 0) goto L_217FB8C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_217FB8C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ViewFleetsButtonClick()));
            if (MEM64(this.ViewFleetsButton + 0xF8) == 0) goto L_217FB8C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ViewFleetsButton + 0xF8), x0);
            if (this.SetWaypointToSectorButton == 0) goto L_217FB8C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_217FB8C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SetWaypointToSectorButtonClick()));
            if (MEM64(this.SetWaypointToSectorButton + 0xF8) == 0) goto L_217FB8C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.SetWaypointToSectorButton + 0xF8), x0);
            if (this.ConfirmSectorSelectionButton == 0) goto L_217FB8C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_217FB8C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ConfirmSectorSelectionButtonClick()));
            if (MEM64(this.ConfirmSectorSelectionButton + 0xF8) == 0) goto L_217FB8C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ConfirmSectorSelectionButton + 0xF8), x0);
            if (this.RenameSectorButton == 0) goto L_217FB8C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_217FB8C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RenameSectorButtonClick()));
            if (MEM64(this.RenameSectorButton + 0xF8) == 0) goto L_217FB8C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RenameSectorButton + 0xF8), x0);
            if (this.CenterOnOriginButton == 0) goto L_217FB8C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_217FB8C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CenterOnOriginButtonClick()));
            if (MEM64(this.CenterOnOriginButton + 0xF8) == 0) goto L_217FB8C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.CenterOnOriginButton + 0xF8), x0);
            if (this.AllowSectorNavigationButton == 0) goto L_217FB8C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_217FB8C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.AllowSectorNavigationButtonClick()));
            if (MEM64(this.AllowSectorNavigationButton + 0xF8) == 0) goto L_217FB8C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.AllowSectorNavigationButton + 0xF8), x0);
            if (this.RestrictSectorNavigationButton == 0) goto L_217FB8C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_217FB8C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RestrictSectorNavigationButtonClick()));
            if (MEM64(this.RestrictSectorNavigationButton + 0xF8) == 0) goto L_217FB8C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.RestrictSectorNavigationButton + 0xF8), x0);
            this.defaultScaleFactor = this.ScaleFactor;
            if (this.ClearSelectionButton == 0) goto L_217FB8C;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_217FB8C;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ClearSelectionButtonClick()));
            if (MEM64(this.ClearSelectionButton + 0xF8) == 0) goto L_217FB8C;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.ClearSelectionButton + 0xF8), x0); // tail call
            return;
            L_217FB8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217FB90 Offset: 0x217FB90
        private void AllowSectorNavigationButtonClick()
        {
            if ((*(0x3B0C13D) & 1) != 0) {
                x19 = this;
                goto L_217FBC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Remove()));
            *(0x3B0C13D) = 1;
            L_217FBC8:
            t1 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ShouldShowAllowSectorNavigationButton(this);
            if ((t1 & 1) == 0) goto L_217FC78;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_217FBEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_217FBEC:
            if (*(0x3B067FB) != 0) goto L_217FC0C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_217FC0C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_217FC20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_217FC20:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_217FC84;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_217FC84;
            }
            if (this.selectedSectorItem == 0) {
                x0 = t2;
                goto L_217FC84;
            }
            if (MEM64(this.selectedSectorItem + 0x88) == 0) {
                x0 = t2;
                goto L_217FC84;
            }
            if (MEM64(t2 + 0xF0) == 0) {
                x0 = MEM64(t2 + 0xF0);
                goto L_217FC84;
            }
            System.Collections.Generic.HashSet<int>.Remove(MEM64(t2 + 0xF0), MEM32(MEM64(this.selectedSectorItem + 0x88) + 0x70));
            if (this.selectedSectorItem == 0) {
                x0 = this.selectedSectorItem;
                goto L_217FC84;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.Refresh(this.selectedSectorItem); // tail call
            return;
            L_217FC78:
            return;
            L_217FC84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217FC88 Offset: 0x217FC88
        private void RestrictSectorNavigationButtonClick()
        {
            if ((*(0x3B0C13E) & 1) != 0) {
                x19 = this;
                goto L_217FCC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            *(0x3B0C13E) = 1;
            L_217FCC0:
            t1 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ShouldShowRestrictSectorNavigationButton(this);
            if ((t1 & 1) == 0) goto L_217FD70;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_217FCE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_217FCE4:
            if (*(0x3B067FB) != 0) goto L_217FD04;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_217FD04:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_217FD18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_217FD18:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_217FD7C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_217FD7C;
            }
            if (this.selectedSectorItem == 0) {
                x0 = t2;
                goto L_217FD7C;
            }
            if (MEM64(this.selectedSectorItem + 0x88) == 0) {
                x0 = t2;
                goto L_217FD7C;
            }
            if (MEM64(t2 + 0xF0) == 0) {
                x0 = MEM64(t2 + 0xF0);
                goto L_217FD7C;
            }
            System.Collections.Generic.HashSet<int>.Add(MEM64(t2 + 0xF0), MEM32(MEM64(this.selectedSectorItem + 0x88) + 0x70));
            if (this.selectedSectorItem == 0) {
                x0 = this.selectedSectorItem;
                goto L_217FD7C;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.Refresh(this.selectedSectorItem); // tail call
            return;
            L_217FD70:
            return;
            L_217FD7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217FD80 Offset: 0x217FD80
        private void ViewPropertyButtonClick()
        {
            if ((*(0x3B0C13F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_217FDCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<PropertyScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<ViewPropertyButtonClick>b__86_0()));
            *(0x3B0C13F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_217FDCC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.selectedSectorItem;
                goto L_217FDE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.selectedSectorItem;
            L_217FDE0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_217FE78;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_217FE14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_217FE14:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_217FE84;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<PropertyScreen>));
            if (x0 == 0) goto L_217FE84;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<ViewPropertyButtonClick>b__86_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowPropertyScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0); // tail call
            return;
            L_217FE78:
            return;
            L_217FE84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217FE88 Offset: 0x217FE88
        private void ViewFleetsButtonClick()
        {
            if ((*(0x3B0C140) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_217FED4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Action<FleetsScreen>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<ViewFleetsButtonClick>b__87_0()));
            *(0x3B0C140) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_217FED4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.selectedSectorItem;
                goto L_217FEE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.selectedSectorItem;
            L_217FEE8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_217FF80;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_217FF1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_217FF1C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_217FF8C;
            il2cpp_helper_0xB0EBB0(typeof(System.Action<FleetsScreen>));
            if (x0 == 0) goto L_217FF8C;
            System.Action<object>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<ViewFleetsButtonClick>b__87_0()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowFleetsScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), x0); // tail call
            return;
            L_217FF80:
            return;
            L_217FF8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217FF90 Offset: 0x217FF90
        private void ClearSelectionButtonClick()
        {
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_SelectedSectorItem(this, 0); // tail call
            return;
        }

        // RVA: 0x217FF98 Offset: 0x217FF98
        protected override void onNotCurrentPanel()
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onNotCurrentPanel(this);
            if (*(0x3B0670E) != 0) {
                x19 = this.MapScrollView;
                goto L_217FFD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector2));
            *(0x3B0670E) = 1;
            x19 = this.MapScrollView;
            L_217FFD0:
            if (x19 == 0) goto L_217FFF8;
            MEM64(x19 + 0xB0) = MEM64(MEM64(typeof(UnityEngine.Vector2) + 0xB8));
            return;
            L_217FFF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217FFFC Offset: 0x217FFFC
        public float get_DefaultScaleFactor()
        {
            return this;
        }

        // RVA: 0x2180004 Offset: 0x2180004
        private void SetWaypointToSectorButtonClick()
        {
            t1 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CanSetWaypointToSelectedSector(this);
            if ((t1 & 1) == 0) goto L_2180090;
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_218009C;
            }
            if (this.selectedSectorItem == 0) {
                x0 = t2;
                goto L_218009C;
            }
            if (*(0x3B0666F) != 0) {
                x0 = t2;
                x19 = MEM64(t2 + 0x4B0);
                x20 = MEM64(this.selectedSectorItem + 0x88);
                goto L_2180058;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x19 = MEM64(t2 + 0x4B0);
            x20 = MEM64(this.selectedSectorItem + 0x88);
            L_2180058:
            if (x19 == 0) goto L_218009C;
            Pixelfactor.IP.Engine.GamePlayer.SetCustomWaypointToSectorPosition(x19, x20, 0, 0); // tail call
            return;
            L_2180090:
            return;
            L_218009C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2180100 Offset: 0x2180100
        public void ConfirmSectorSelectionButtonClick()
        {
            if ((*(0x3B0C141) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2180134;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C141) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2180134:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.selectedSectorItem;
                goto L_2180148;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.selectedSectorItem;
            L_2180148:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_218018C;
            if (this.SectorSelectedCallback == 0) goto L_218018C;
            if (this.selectedSectorItem == 0) {
                x0 = t1;
                goto L_2180198;
            }
            goto MEM64(this.SectorSelectedCallback + 0x18); // indirect jump / switch
            L_218018C:
            return;
            L_2180198:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21800A0 Offset: 0x21800A0
        private bool CanSetWaypointToSelectedSector()
        {
            if ((*(0x3B0C142) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21800D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C142) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21800D4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.selectedSectorItem;
                goto L_21800E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.selectedSectorItem;
            L_21800E8:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
        }

        // RVA: 0x218019C Offset: 0x218019C
        private void FlyToSectorButtonClick()
        {
            if ((*(0x3B0C143) & 1) != 0) {
                x19 = this;
                goto L_21801E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorTarget));
            *(0x3B0C143) = 1;
            L_21801E0:
            t1 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CanFlyToSelectedSector(this);
            if ((t1 & 1) == 0) goto L_2180314;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2180204;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2180204:
            if (*(0x3B067FB) != 0) goto L_2180224;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2180224:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2180238;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2180238:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2180320;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = t2;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.SectorTarget));
                goto L_2180274;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = t2;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.SectorTarget));
            L_2180274:
            t3 = Pixelfactor.IP.UI.Screens.OrdersHelper.FindOrCreateNpcAndFleetAndPilotShip(x20);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2180320;
            Pixelfactor.IP.Engine.SectorTarget.ctor(x0);
            if (this.selectedSectorItem == 0) goto L_2180320;
            MEM64(x0 + 0x30) = MEM64(this.selectedSectorItem + 0x88);
            IL2CPP_WRITE_BARRIER((x0 + 0x30), MEM64(this.selectedSectorItem + 0x88));
            if (*(0x3B0666F) != 0) {
                x20 = t3;
                x21 = x0;
                goto L_21802D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = t3;
            x21 = x0;
            L_21802D8:
            MEM64(x21 + 0x14) = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(x21 + 0x1C) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            Pixelfactor.IP.UI.Screens.OrdersHelper.OrderMoveToSectorTarget(x20, x21, 0); // tail call
            return;
            L_2180314:
            return;
            L_2180320:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2180324 Offset: 0x2180324
        private bool CanFlyToSelectedSector()
        {
            if ((*(0x3B0C144) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2180374;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            *(0x3B0C144) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2180374:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.selectedSectorItem;
                goto L_2180388;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.selectedSectorItem;
            L_2180388:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21804C4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21803B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21803B4:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_21803D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_21803D4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21803E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21803E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21804D8;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x20 = t2;
                goto L_218041C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x20 = t2;
            L_218041C:
            t3 = Pixelfactor.IP.UI.Screens.OrdersHelper.CanPlayerOrderUnit(x20);
            if ((t3 & 1) == 0) goto L_21804C4;
            if (this.selectedSectorItem == 0) {
                x0 = t3;
                goto L_21804D8;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = MEM64(this.selectedSectorItem + 0x88);
                goto L_2180448;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = MEM64(this.selectedSectorItem + 0x88);
            L_2180448:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2180464;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_2180464:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2180478;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2180478:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21804D8;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t4 == 0) {
                x0 = t4;
                goto L_21804D8;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(t4 + 0x20);
                goto L_21804A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(t4 + 0x20);
            L_21804A8:
            return UnityEngine.Object.op_Inequality(x19, x20); // tail call
            L_21804C4:
            return 0;
            L_21804D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21804DC Offset: 0x21804DC
        public void RebuildIfNeeded()
        {
            if ((*(0x3B0C145) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2180508;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseMapItemUI>.get_Count()));
            *(0x3B0C145) = 1;
            L_2180508:
            if (this.mapItems == 0) goto L_2180534;
            if (MEM32(this.mapItems + 0x18) == 0) goto L_2180524;
            return;
            L_2180524:
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.Rebuild(this); // tail call
            return;
            L_2180534:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2180618 Offset: 0x2180618
        public void RebuildIfNeededAndApplyPlayerIntel()
        {
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RebuildIfNeeded(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RefreshDiscoveredSectors(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RefreshDiscoveredConnections(this); // tail call
            return;
        }

        // RVA: 0x2180928 Offset: 0x2180928
        public void RefreshSectorNameLabels()
        {
            if ((*(0x3B0C146) & 1) != 0) {
                x19 = this;
                goto L_218097C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseMapItemUI>.GetEnumerator()));
            *(0x3B0C146) = 1;
            L_218097C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.mapItems == 0) {
                x0 = this.mapItems;
                goto L_21809F0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.mapItems);
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.MoveNext()));
            L_21809B0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21809D0;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_21809EC;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.RefreshNameLabel(0);
            goto L_21809B0;
            L_21809D0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_21809DC:
            return;
            L_21809EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21809F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21809FC;
            L_21809FC:
            if (x1 != 1) {
                x19 = x0;
                goto L_2180A38;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_21809DC;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_2180A38:
            x20 = 0;
            goto L_2180A44;
            L_2180A44:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_2180A64;
            _Unwind_Resume(x19);
            L_2180A64:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2180A70 Offset: 0x2180A70
        protected override void refresh()
        {
            if ((*(0x3B0C147) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2180AA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C147) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2180AA4:
            Pixelfactor.IP.UI.Screens.ScreenBase.refresh(this);
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_2180AD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_2180AD4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2180B18;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ClearSelectedItemWhenInvalid(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RefreshSelectedSectorInfo(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RefreshSelectedSectorButtonsEnabled(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RefreshConfirmSelectionButton(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RefreshSelectedSectorRoot(this); // tail call
            return;
            L_2180B18:
            return;
        }

        // RVA: 0x2180BF0 Offset: 0x2180BF0
        private void RefreshPropertyButtonInteractable()
        {
            if ((*(0x3B0C148) & 1) != 0) {
                x20 = this;
                goto L_2180C20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C148) = 1;
            L_2180C20:
            if (this.ViewPropertyButton == 0) {
                x0 = this.ViewPropertyButton;
                goto L_2180CD8;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ViewPropertyButton);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x21 = this.selectedSectorItem;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2180C54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x21 = this.selectedSectorItem;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2180C54:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2180CB4;
            if (this.selectedSectorItem == 0) {
                x0 = t2;
                goto L_2180CD8;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this.selectedSectorItem + 0x88);
                goto L_2180C84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this.selectedSectorItem + 0x88);
            L_2180C84:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_2180CB4;
            if (this.selectedSectorItem == 0) {
                x0 = t3;
                goto L_2180CD8;
            }
            t4 = Pixelfactor.IP.Engine.SectorExtensions.ContainsPlayerProperty(MEM64(this.selectedSectorItem + 0x88));
            if (x19 != 0) {
                x0 = t4;
                goto L_2180CBC;
            }
            x0 = t4;
            goto L_2180CD8;
            L_2180CB4:
            if (x19 == 0) {
                x0 = 0;
                goto L_2180CD8;
            }
            x0 = 0;
            L_2180CBC:
            UnityEngine.GameObject.SetActive(x19, (x0 & 1)); // tail call
            return;
            L_2180CD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2180CDC Offset: 0x2180CDC
        private void RefreshFleetsButtonInteractable()
        {
            if ((*(0x3B0C149) & 1) != 0) {
                x20 = this;
                goto L_2180D0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C149) = 1;
            L_2180D0C:
            if (this.ViewFleetsButton == 0) {
                x0 = this.ViewFleetsButton;
                goto L_2180DC4;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ViewFleetsButton);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x21 = this.selectedSectorItem;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2180D40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x21 = this.selectedSectorItem;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2180D40:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2180DA0;
            if (this.selectedSectorItem == 0) {
                x0 = t2;
                goto L_2180DC4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this.selectedSectorItem + 0x88);
                goto L_2180D70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this.selectedSectorItem + 0x88);
            L_2180D70:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_2180DA0;
            if (this.selectedSectorItem == 0) {
                x0 = t3;
                goto L_2180DC4;
            }
            t4 = Pixelfactor.IP.Engine.SectorExtensions.ContainsPlayerFleets(MEM64(this.selectedSectorItem + 0x88));
            if (x19 != 0) {
                x0 = t4;
                goto L_2180DA8;
            }
            x0 = t4;
            goto L_2180DC4;
            L_2180DA0:
            if (x19 == 0) {
                x0 = 0;
                goto L_2180DC4;
            }
            x0 = 0;
            L_2180DA8:
            UnityEngine.GameObject.SetActive(x19, (x0 & 1)); // tail call
            return;
            L_2180DC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2180DC8 Offset: 0x2180DC8
        private void RefreshRenameSectorButton()
        {
            if ((*(0x3B0C14A) & 1) != 0) {
                x20 = this;
                goto L_2180DF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C14A) = 1;
            L_2180DF4:
            if (this.RenameSectorButton == 0) {
                x0 = this.RenameSectorButton;
                goto L_2180E78;
            }
            t1 = UnityEngine.Component.get_gameObject(this.RenameSectorButton);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x21 = this.selectedSectorItem;
                goto L_2180E28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x21 = this.selectedSectorItem;
            L_2180E28:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2180E58;
            if (this.selectedSectorItem == 0) {
                x0 = t2;
                goto L_2180E78;
            }
            t3 = Pixelfactor.IP.Engine.SectorExtensions.IsControlledByPlayer(MEM64(this.selectedSectorItem + 0x88));
            if (x19 != 0) {
                x0 = t3;
                goto L_2180E60;
            }
            x0 = t3;
            goto L_2180E78;
            L_2180E58:
            if (x19 == 0) {
                x0 = 0;
                goto L_2180E78;
            }
            x0 = 0;
            L_2180E60:
            UnityEngine.GameObject.SetActive(x19, (x0 & 1)); // tail call
            return;
            L_2180E78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2180B24 Offset: 0x2180B24
        public void ClearSelectedItemWhenInvalid()
        {
            if ((*(0x3B0C14B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2180B64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseMapItemUI>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C14B) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2180B64:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.selectedSectorItem;
                goto L_2180B78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.selectedSectorItem;
            L_2180B78:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2180BCC;
            if (this.mapItems == 0) {
                x0 = this.mapItems;
                goto L_2180BEC;
            }
            t2 = System.Collections.Generic.List<object>.Contains(this.mapItems, this.selectedSectorItem);
            if ((t2 & 1) == 0) goto L_2180BD8;
            if (this.selectedSectorItem == 0) {
                x0 = this.selectedSectorItem;
                goto L_2180BEC;
            }
            t3 = UnityEngine.Component.get_gameObject(this.selectedSectorItem);
            if (t3 == 0) {
                x0 = t3;
                goto L_2180BEC;
            }
            t4 = UnityEngine.GameObject.get_activeSelf(t3);
            if ((t4 & 1) == 0) goto L_2180BD8;
            L_2180BCC:
            return;
            L_2180BD8:
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_SelectedSectorItem(this, 0); // tail call
            return;
            L_2180BEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2180E7C Offset: 0x2180E7C
        public void ClearSelectedItem()
        {
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_SelectedSectorItem(this, 0); // tail call
            return;
        }

        // RVA: 0x2180638 Offset: 0x2180638
        private void RefreshDiscoveredSectors()
        {
            if ((*(0x3B0C14C) & 1) != 0) {
                x19 = this;
                goto L_2180690;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseMapItemUI>.GetEnumerator()));
            *(0x3B0C14C) = 1;
            L_2180690:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.mapItems == 0) {
                x0 = this.mapItems;
                goto L_2180738;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.mapItems);
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.MoveNext()));
            L_21806C4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2180710;
            }
            if (x21 == 0) {
                x0 = t2;
                goto L_2180730;
            }
            t3 = UnityEngine.Component.get_gameObject(x21);
            t4 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ShouldShowSector(this, MEM64(x21 + 0x88));
            if (t3 == 0) {
                x0 = t4;
                goto L_2180734;
            }
            UnityEngine.GameObject.SetActive(t3, (t4 & 1));
            goto L_21806C4;
            L_2180710:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_218071C:
            return;
            L_2180730:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2180734:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2180738:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_218074C;
            L_218074C:
            if (x1 != 1) {
                x19 = x0;
                goto L_2180780;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_218071C;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_2180780:
            x20 = 0;
            goto L_218078C;
            L_218078C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_21807A4;
            _Unwind_Resume(x19);
            L_21807A4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2180E84 Offset: 0x2180E84
        private bool ShouldShowSector(Sector sector)
        {
            if ((*(0x3B0C14D) & 1) != 0) {
                x1 = sector;
                x19 = sector;
                x20 = this;
                goto L_2180ED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Contains<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C14D) = 1;
            L_2180ED0:
            if (this.IgnoreIntel != 0) goto L_2180F74;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2180EF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2180EF0:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_2180F10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_2180F10:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2180F24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2180F24:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2181028;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                goto L_2180F58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            L_2180F58:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) != 0) goto L_2180F74;
            if (this.CustomDisplayedSectors == 0) goto L_2180FB0;
            L_2180F74:
            if (this.CustomDisplayedSectors == 0) goto L_2180F9C;
            return System.Linq.Enumerable.Contains<object>(this.CustomDisplayedSectors, sector); // tail call
            L_2180F9C:
            return 1;
            L_2180FB0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2180FC0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2180FC0:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2180FDC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_2180FDC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2180FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2180FF0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2181028;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_2181028;
            }
            if (MEM64(t3 + 0xA0) == 0) {
                x0 = MEM64(t3 + 0xA0);
                goto L_2181028;
            }
            return Pixelfactor.IP.Engine.Factions.FactionIntel.IsSectorDiscovered(MEM64(t3 + 0xA0), sector); // tail call
            L_2181028:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218102C Offset: 0x218102C
        private bool ShouldShowSectorConnection(UniverseMapConnectionItem sectorConnection)
        {
            if ((*(0x3B0C14E) & 1) != 0) {
                x0 = this;
                x1 = sectorConnection;
                x19 = sectorConnection;
                x20 = this;
                goto L_2181074;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<SectorNeighbour>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C14E) = 1;
            L_2181074:
            if (sectorConnection == 0) goto L_218116C;
            if (MEM64(sectorConnection + 0x58) == 0) {
                x0 = MEM64(sectorConnection + 0x58);
                goto L_218116C;
            }
            t1 = Pixelfactor.IP.Engine.Wormhole.get_Sector(MEM64(sectorConnection + 0x58));
            t2 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ShouldShowSector(this, t1);
            if ((t2 & 1) == 0) goto L_218113C;
            if (this.IgnoreIntel != 0) goto L_2181134;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21810B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21810B8:
            if (*(0x3B067FB) != 0) goto L_21810D8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21810D8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21810EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21810EC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_218116C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t3;
                goto L_2181120;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t3;
            L_2181120:
            t4 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_218114C;
            }
            L_2181134:
            x0 = 1;
            goto L_2181140;
            L_218113C:
            x0 = 0;
            L_2181140:
            return x0;
            L_218114C:
            System.Nullable<SectorNeighbour>.get_Value((sectorConnection + 0x30));
            return Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ShowSectorConnectionForWormholeBasedOnIntel(x0, x1); // tail call
            L_218116C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2181170 Offset: 0x2181170
        public bool ShowSectorConnectionForWormholeBasedOnIntel(Wormhole wormhole)
        {
            if ((*(0x3B0C14F) & 1) != 0) {
                x1 = wormhole;
                x19 = wormhole;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21811A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C14F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21811A4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21811B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21811B4:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_21811D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_21811D4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21811E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21811E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2181334;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_2181334;
            }
            if (wormhole == 0) {
                x0 = t1;
                goto L_2181334;
            }
            if (MEM64(wormhole + 0x68) == 0) {
                x0 = t1;
                goto L_2181334;
            }
            if (MEM64(t1 + 0xA0) == 0) {
                x0 = MEM64(t1 + 0xA0);
                goto L_2181334;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscovered(MEM64(t1 + 0xA0), MEM32(MEM64(wormhole + 0x68) + 0xD8), 0);
            if ((t2 & 1) == 0) goto L_218131C;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2181238;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2181238:
            if (MEM8(x21 + 0x7FB) != 0) goto L_2181254;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_2181254:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2181268;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2181268:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2181334;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_2181334;
            }
            if (MEM64(wormhole + 0x68) == 0) {
                x0 = t3;
                goto L_2181334;
            }
            if (MEM64(t3 + 0xA0) == 0) {
                x0 = MEM64(t3 + 0xA0);
                goto L_2181334;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsSectorDiscovered(MEM64(t3 + 0xA0), MEM64(MEM64(wormhole + 0x68) + 0x20));
            if ((t4 & 1) == 0) goto L_218131C;
            if (MEM8(wormhole + 0x30) == 0) goto L_218132C;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21812B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21812B8:
            if (MEM8(x21 + 0x7FB) != 0) goto L_21812D4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_21812D4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21812E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21812E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2181334;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t5 == 0) {
                x0 = t5;
                goto L_2181334;
            }
            if (MEM64(t5 + 0xA0) == 0) {
                x0 = MEM64(t5 + 0xA0);
                goto L_2181334;
            }
            return Pixelfactor.IP.Engine.Factions.FactionIntel.HasWormholeBeenEntered(MEM64(t5 + 0xA0), wormhole); // tail call
            L_218131C:
            x0 = 0;
            L_2181320:
            return x0;
            L_218132C:
            x0 = 1;
            goto L_2181320;
            L_2181334:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2181338 Offset: 0x2181338
        private void RenameSectorButtonClick()
        {
            if ((*(0x3B0C150) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2181374;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RenameSectorButtonClickCallback()));
            *(0x3B0C150) = 1;
            L_2181374:
            if (*(0x3B067FC) != 0) goto L_2181394;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_2181394:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_218140C;
            if (this.selectedSectorItem == 0) goto L_218140C;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler));
            if (x0 == 0) goto L_218140C;
            Pixelfactor.IP.UI.Screens.RenameUnit.RenameUnitScreen.RenameConfirmedHandler.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RenameSectorButtonClickCallback()));
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowRenameSectorScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(this.selectedSectorItem + 0x88), x0); // tail call
            return;
            L_218140C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2181410 Offset: 0x2181410
        private void RenameSectorButtonClickCallback(RenameUnitScreen handler, bool rename, string newName)
        {
            if ((*(0x3B0C151) & 1) != 0) {
                x0 = this;
                x1 = handler;
                x19 = this;
                x2 = rename;
                x20 = newName;
                x21 = rename;
                x3 = newName;
                goto L_2181470;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseMapItemUI>.GetEnumerator()));
            *(0x3B0C151) = 1;
            L_2181470:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if ((rename & 1) == 0) goto L_21814FC;
            if (this.selectedSectorItem == 0) goto L_2181514;
            if (MEM64(this.selectedSectorItem + 0x88) == 0) {
                x0 = MEM64(this.selectedSectorItem + 0x88);
                goto L_2181514;
            }
            MEM64(MEM64(this.selectedSectorItem + 0x88) + 0xB0) = newName;
            IL2CPP_WRITE_BARRIER((MEM64(this.selectedSectorItem + 0x88) + 0xB0), newName);
            Pixelfactor.IP.UI.Screens.ScreenBase.Refresh(this);
            if (this.mapItems == 0) {
                x0 = this.mapItems;
                goto L_2181514;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.mapItems);
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.Dispose()));
            L_21814D0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21814F0;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_2181510;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.RefreshStatic(0);
            goto L_21814D0;
            L_21814F0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_21814FC:
            return;
            L_2181510:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2181514:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2181520;
            L_2181520:
            if (x1 != 1) {
                x19 = x0;
                goto L_2181554;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_21814FC;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_2181554:
            x20 = 0;
            goto L_2181560;
            L_2181560:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_2181578;
            _Unwind_Resume(x19);
            L_2181578:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x21807B0 Offset: 0x21807B0
        private void RefreshDiscoveredConnections()
        {
            if ((*(0x3B0C152) & 1) != 0) {
                x19 = this;
                goto L_2180808;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapConnectionItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapConnectionItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapConnectionItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseMapConnectionItem>.GetEnumerator()));
            *(0x3B0C152) = 1;
            L_2180808:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.sectorConnections == 0) {
                x0 = this.sectorConnections;
                goto L_21808B0;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.sectorConnections);
            x0 = t1;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseMapConnectionItem>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseMapConnectionItem>.MoveNext()));
            L_218083C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2180888;
            }
            if (x21 == 0) {
                x0 = t2;
                goto L_21808A8;
            }
            t3 = UnityEngine.Component.get_gameObject(x21);
            t4 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ShouldShowSectorConnection(this, x21);
            if (t3 == 0) {
                x0 = t4;
                goto L_21808AC;
            }
            UnityEngine.GameObject.SetActive(t3, (t4 & 1));
            goto L_218083C;
            L_2180888:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2180894:
            return;
            L_21808A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21808AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21808B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21808C4;
            L_21808C4:
            if (x1 != 1) {
                x19 = x0;
                goto L_21808F8;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_2180894;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_21808F8:
            x20 = 0;
            goto L_2180904;
            L_2180904:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_218091C;
            _Unwind_Resume(x19);
            L_218091C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x217E9A8 Offset: 0x217E9A8
        private void RefreshSelectedSectorButtonsEnabled()
        {
            if ((*(0x3B0C153) & 1) != 0) {
                x19 = this;
                goto L_217E9D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C153) = 1;
            L_217E9D4:
            if (this.ViewSectorMapButton == 0) {
                x0 = this.ViewSectorMapButton;
                goto L_217EB0C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ViewSectorMapButton);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = this.selectedSectorItem;
                goto L_217EA08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = this.selectedSectorItem;
            L_217EA08:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t2;
                goto L_217EB0C;
            }
            UnityEngine.GameObject.SetActive(x20, (t2 & 1));
            if (this.FlyToSectorButton == 0) {
                x0 = this.FlyToSectorButton;
                goto L_217EB0C;
            }
            t3 = UnityEngine.Component.get_gameObject(this.FlyToSectorButton);
            t4 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CanFlyToSelectedSector(this);
            if (t3 == 0) {
                x0 = t4;
                goto L_217EB0C;
            }
            UnityEngine.GameObject.SetActive(t3, (t4 & 1));
            if (this.SetWaypointToSectorButton == 0) {
                x0 = this.SetWaypointToSectorButton;
                goto L_217EB0C;
            }
            t5 = UnityEngine.Component.get_gameObject(this.SetWaypointToSectorButton);
            t6 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CanSetWaypointToSelectedSector(this);
            if (t5 == 0) {
                x0 = t6;
                goto L_217EB0C;
            }
            UnityEngine.GameObject.SetActive(t5, (t6 & 1));
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RefreshRenameSectorButton(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RefreshPropertyButtonInteractable(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RefreshFleetsButtonInteractable(this);
            if (this.AllowSectorNavigationButton == 0) {
                x0 = this.AllowSectorNavigationButton;
                goto L_217EB0C;
            }
            t7 = UnityEngine.Component.get_gameObject(this.AllowSectorNavigationButton);
            t8 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ShouldShowAllowSectorNavigationButton(this);
            if (t7 == 0) {
                x0 = t8;
                goto L_217EB0C;
            }
            UnityEngine.GameObject.SetActive(t7, (t8 & 1));
            if (this.RestrictSectorNavigationButton == 0) {
                x0 = this.RestrictSectorNavigationButton;
                goto L_217EB0C;
            }
            t9 = UnityEngine.Component.get_gameObject(this.RestrictSectorNavigationButton);
            t10 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ShouldShowRestrictSectorNavigationButton(this);
            if (t9 == 0) {
                x0 = t10;
                goto L_217EB0C;
            }
            UnityEngine.GameObject.SetActive(t9, (t10 & 1)); // tail call
            return;
            L_217EB0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2181584 Offset: 0x2181584
        public void AutoSelectPlayerSector()
        {
            if ((*(0x3B0C154) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21815B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C154) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21815B8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.selectedSectorItem;
                goto L_21815CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.selectedSectorItem;
            L_21815CC:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_2181604;
            if (this.AllowSectorSelection == 0) goto L_2181604;
            t2 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.GetActiveSectorItem(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.set_SelectedSectorItem(this, t2); // tail call
            return;
            L_2181604:
            return;
        }

        // RVA: 0x2181610 Offset: 0x2181610
        public UniverseMapItemUI GetActiveSectorItem()
        {
            if ((*(0x3B0C155) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2181644;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C155) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2181644:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2181654;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2181654:
            if (*(0x3B067FB) != 0) goto L_2181674;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2181674:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2181688;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2181688:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21816A8;
            return Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.GetSectorItem(this, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8)); // tail call
            L_21816A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21816AC Offset: 0x21816AC
        public List<UniverseMapItemUI> get_MapItems()
        {
            return this.mapItems;
        }

        // RVA: 0x217E6C4 Offset: 0x217E6C4
        public UniverseMapItemUI GetSectorItem(Sector sector)
        {
            if ((*(0x3B0C156) & 1) != 0) {
                x1 = sector;
                x19 = this;
                x20 = sector;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c__DisplayClass118_0));
                goto L_217E724;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<UniverseMapItemUI>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UniverseMapItemUI, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c__DisplayClass118_0.<GetSectorItem>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c__DisplayClass118_0));
            *(0x3B0C156) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c__DisplayClass118_0));
            L_217E724:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_217E7A4;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = sector;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), sector);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UniverseMapItemUI, bool>));
            if (x0 == 0) goto L_217E7A4;
            System.Func<object, bool>.ctor(x0, x0, methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c__DisplayClass118_0.<GetSectorItem>b__0()));
            return System.Linq.Enumerable.FirstOrDefault<object>(this.mapItems, x0); // tail call
            L_217E7A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21816BC Offset: 0x21816BC
        protected override void update()
        {
            if ((*(0x3B0C157) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2181724;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseMapItemUI>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C157) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2181724:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            Pixelfactor.IP.UI.Screens.ScreenBase.update(this);
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_218175C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_218175C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_21817F4;
            if (this.Zoomer == 0) {
                x0 = this.Zoomer;
                goto L_2181808;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapZoomer.UpdateZoomLevel(this.Zoomer);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RefreshDiscoveredSectors(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RefreshDiscoveredConnections(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RefreshSelectedSectorButtonsEnabled(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RefreshSectorConnections(this);
            if (this.mapItems == 0) {
                x0 = this.mapItems;
                goto L_2181808;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(this.mapItems);
            x0 = t3;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.MoveNext()));
            L_21817C8:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21817E8;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_2181804;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.UpdateMapItem(0);
            goto L_21817C8;
            L_21817E8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_21817F4:
            return;
            L_2181804:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2181808:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2181814;
            L_2181814:
            if (x1 != 1) {
                x19 = x0;
                goto L_2181850;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_21817F4;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_2181850:
            x20 = 0;
            goto L_218185C;
            L_218185C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_218187C;
            _Unwind_Resume(x19);
            L_218187C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x218188C Offset: 0x218188C
        public void RefreshSectorConnections()
        {
            if ((*(0x3B0C158) & 1) != 0) {
                x19 = this;
                goto L_21818E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapConnectionItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapConnectionItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapConnectionItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseMapConnectionItem>.GetEnumerator()));
            *(0x3B0C158) = 1;
            L_21818E0:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.sectorConnections == 0) {
                x0 = this.sectorConnections;
                goto L_2181954;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.sectorConnections);
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseMapConnectionItem>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseMapConnectionItem>.MoveNext()));
            L_2181914:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2181934;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_2181950;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapConnectionItem.Refresh(0);
            goto L_2181914;
            L_2181934:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2181940:
            return;
            L_2181950:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2181954:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2181960;
            L_2181960:
            if (x1 != 1) {
                x19 = x0;
                goto L_218199C;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_2181940;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_218199C:
            x20 = 0;
            goto L_21819A8;
            L_21819A8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_21819C8;
            _Unwind_Resume(x19);
            L_21819C8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x217C8E4 Offset: 0x217C8E4
        public float get_ItemScale()
        {
            return this;
        }

        // RVA: 0x21819D4 Offset: 0x21819D4
        private void CenterOnOriginButtonClick()
        {
            if (this.Zoomer == 0) {
                x0 = this.Zoomer;
                goto L_21819F4;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapZoomer.ResetZoom(this.Zoomer);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CenterOnPlayerSector(this); // tail call
            return;
            L_21819F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2181A14 Offset: 0x2181A14
        public void SetScaleFactor(float newScaleFactor)
        {
            if ((*(0x3B0C159) & 1) != 0) {
                f8 = f0;
                x1 = newScaleFactor;
                x19 = this;
                goto L_2181A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseMapItemUI>.GetEnumerator()));
            *(0x3B0C159) = 1;
            f8 = f0;
            L_2181A70:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.ScaleFactor == (this.MinScaleFactor <= f8 ? (this.MaxScaleFactor < 0 ? this.MaxScaleFactor : f8) : this.MinScaleFactor)) goto L_2181B10;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.GetViewWorldPosition(this);
            this.ScaleFactor = (this.MinScaleFactor <= f8 ? (this.MaxScaleFactor < 0 ? this.MaxScaleFactor : f8) : this.MinScaleFactor);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RepositionUniverseMap(this, x1);
            if (this.mapItems == 0) {
                x0 = this.mapItems;
                goto L_2181B28;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.mapItems);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.MoveNext()));
            L_2181ADC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2181AFC;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_2181B24;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.Rescale(0);
            goto L_2181ADC;
            L_2181AFC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2181B08:
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RefreshSectorConnections(this);
            L_2181B10:
            return;
            L_2181B24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2181B28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2181B34;
            L_2181B34:
            if (x1 != 1) {
                x20 = x0;
                goto L_2181B70;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_2181B08;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x20 = x0;
            L_2181B70:
            x21 = 0;
            goto L_2181B7C;
            L_2181B7C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_2181B9C;
            _Unwind_Resume(x20);
            L_2181B9C:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2181BF4 Offset: 0x2181BF4
        private void RepositionUniverseMap(Vector3 worldPosition)
        {
            if ((*(0x3B0C15A) & 1) != 0) {
                f10 = f0;
                f8 = f2;
                f9 = f1;
                x1 = worldPosition;
                x19 = this;
                goto L_2181C94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapConnectionItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapConnectionItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<UniverseMapConnectionItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseMapItemUI>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseMapConnectionItem>.GetEnumerator()));
            *(0x3B0C15A) = 1;
            f10 = f0;
            f8 = f2;
            f9 = f1;
            L_2181C94:
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_18 = 0;
            local_20 = 0;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.UpdateItemHolderSize(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.SetViewWorldPosition(this, x1);
            if (this.mapItems == 0) {
                x0 = this.mapItems;
                goto L_2181DA4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.mapItems);
            local_30 = local_0;
            local_40 = local_10;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseMapItemUI>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseMapConnectionItem>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<UniverseMapConnectionItem>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<UniverseMapConnectionItem>.GetEnumerator()));
            L_2181D10:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2181D30;
            }
            if (local_10 == 0) {
                x0 = local_10;
                goto L_2181D9C;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.Reposition(local_10);
            goto L_2181D10;
            L_2181D30:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_2181D3C:
            if (this.sectorConnections == 0) {
                x0 = this.sectorConnections;
                goto L_2181DA4;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(this.sectorConnections);
            x0 = t3;
            L_2181D50:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x18));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2181D70;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_2181DA0;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapConnectionItem.SetPositionAndRotation(0);
            goto L_2181D50;
            L_2181D70:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            L_2181D7C:
            return;
            L_2181D9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2181DA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2181DA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2181DB8;
            L_2181DB8:
            if (x1 != 1) {
                x20 = x0;
                goto L_2181DEC;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            if (MEM64(t5) == 0) goto L_2181D7C;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x20 = x0;
            L_2181DEC:
            x19 = 0;
            goto L_2181DF8;
            L_2181DF8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            if (x19 == 0) goto L_2181E70;
            il2cpp_helper_0xAF5570(x19);
            if (x1 != 1) {
                x20 = x0;
                goto L_2181E4C;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t7) == 0) {
                x21 = MEM64(t7);
                goto L_2181D3C;
            }
            il2cpp_helper_0xAF5570(MEM64(t7));
            x20 = x0;
            L_2181E4C:
            x21 = 0;
            goto L_2181E58;
            L_2181E58:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x21 != 0) goto L_2181E78;
            L_2181E70:
            _Unwind_Resume(x20);
            L_2181E78:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2181EFC Offset: 0x2181EFC
        public void SetViewWorldPosition(Vector3 worldPosition)
        {
            if (this.ItemHolder == 0) {
                x0 = this.ItemHolder;
                x1 = worldPosition;
                goto L_2181F38;
            }
            UnityEngine.Transform.set_localPosition(this.ItemHolder, 0); // tail call
            return;
            L_2181F38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2181BA8 Offset: 0x2181BA8
        public Vector3 GetViewWorldPosition()
        {
            if (this.ItemHolder == 0) {
                x0 = this.ItemHolder;
                goto L_2181BF0;
            }
            t1 = UnityEngine.Transform.get_localPosition(this.ItemHolder);
            return t1;
            L_2181BF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2181F8C Offset: 0x2181F8C
        public Vector3 ConvertMapAreaLocalSectorPosition(Vector3 screenPosition)
        {
            return this;
        }

        // RVA: 0x2181F3C Offset: 0x2181F3C
        public Vector3 ConvertWorldToScreen(Vector3 worldPosition)
        {
            return this;
        }

        // RVA: 0x2181F60 Offset: 0x2181F60
        public Vector3 ConvertMapAreaLocalPositionToWorld(Vector3 screenPosition)
        {
            return this;
        }

        // RVA: 0x2181FA0 Offset: 0x2181FA0
        private void ViewSectorMapButtonClick()
        {
            if ((*(0x3B0C15B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2181FD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C15B) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2181FD4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.selectedSectorItem;
                goto L_2181FE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.selectedSectorItem;
            L_2181FE8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2182058;
            if (*(0x3B067FC) != 0) {
                x0 = t1;
                goto L_218201C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_218201C:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_2182064;
            if (this.selectedSectorItem == 0) goto L_2182064;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowSectorMapScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), MEM64(this.selectedSectorItem + 0x88), 0); // tail call
            return;
            L_2182058:
            return;
            L_2182064:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2182068 Offset: 0x2182068
        private void UpdateWorldCenter()
        {
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.GetMapRect(this);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            UnityEngine.Rect.get_center(sp);
            UnityEngine.Rect.get_center(sp);
            this.worldCenterMapPosition = f0;
            MEM32(this + 0x23C) = 0;
            MEM32(this + 0x240) = f1;
            return;
        }

        // RVA: 0x21820BC Offset: 0x21820BC
        private Rect GetMapRect()
        {
            if ((*(0x3B0C15C) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c));
                goto L_218214C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<Sector, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c.<GetMapRect>b__133_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c.<GetMapRect>b__133_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c.<GetMapRect>b__133_2()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c.<GetMapRect>b__133_3()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c));
            *(0x3B0C15C) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c));
            L_218214C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x19 = this.sectorsToRender;
                goto L_2182164;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            x19 = this.sectorsToRender;
            L_2182164:
            if (MEM64(MEM64(x0 + 0xB8) + 0x18) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x18);
                x23 = &slot(typeof(System.Func<Sector, float>));
                goto L_21821CC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<Sector, float>));
                goto L_2182188;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x23 = &slot(typeof(System.Func<Sector, float>));
            L_2182188:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_21823E4;
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c.<GetMapRect>b__133_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x18), x0);
            x20 = x0;
            L_21821CC:
            t1 = System.Linq.Enumerable.Select<object, float>(x19, x20);
            t2 = System.Linq.Enumerable.Min(t1);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f8 = t2;
                x0 = MEM64(x22);
                x24 = &slot(methodof(System.Linq.Enumerable.Select<Sector, float>()));
                goto L_2182204;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f8 = t2;
            x0 = MEM64(x22);
            x24 = &slot(methodof(System.Linq.Enumerable.Select<Sector, float>()));
            L_2182204:
            if (MEM64(MEM64(x0 + 0xB8) + 0x20) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x20);
                goto L_2182264;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_2182220;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            L_2182220:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_21823E4;
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c.<GetMapRect>b__133_1()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x20), x0);
            x20 = x0;
            L_2182264:
            t3 = System.Linq.Enumerable.Select<object, float>(x19, x20);
            t4 = System.Linq.Enumerable.Max(t3);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f9 = t4;
                x0 = MEM64(x22);
                goto L_2182294;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f9 = t4;
            x0 = MEM64(x22);
            L_2182294:
            if (MEM64(MEM64(x0 + 0xB8) + 0x28) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x28);
                goto L_21822F4;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_21822B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            L_21822B0:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_21823E4;
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c.<GetMapRect>b__133_2()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x28) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x28), x0);
            x20 = x0;
            L_21822F4:
            t5 = System.Linq.Enumerable.Select<object, float>(x19, x20);
            t6 = System.Linq.Enumerable.Min(t5);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f10 = t6;
                x0 = MEM64(x22);
                goto L_2182324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f10 = t6;
            x0 = MEM64(x22);
            L_2182324:
            if (MEM64(MEM64(x0 + 0xB8) + 0x30) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x30);
                goto L_2182384;
            }
            if (MEM32(x0 + 0xE0) != 0) goto L_2182340;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            L_2182340:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_21823E4;
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.<>c.<GetMapRect>b__133_3()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x30) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x30), x0);
            x20 = x0;
            L_2182384:
            t7 = System.Linq.Enumerable.Select<object, float>(x19, x20);
            t8 = System.Linq.Enumerable.Max(t7);
            local_0 = 0;
            local_8 = 0;
            UnityEngine.Rect.ctor(sp, 0, x2, x3, x4);
            return x0;
            L_21823E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21823E8 Offset: 0x21823E8
        private void Clear()
        {
            if ((*(0x3B0C15D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_218242C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseMapItemUI>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseMapConnectionItem>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C15D) = 1;
            L_218242C:
            if (this.sectorConnections == 0) goto L_21824E4;
            MEM32(this.sectorConnections + 0x18) = 0;
            MEM32(this.sectorConnections + 0x1C) = (MEM32(this.sectorConnections + 0x1C) + 1);
            if (MEM32(this.sectorConnections + 0x18) < 1) {
                x2 = MEM32(this.sectorConnections + 0x18);
                goto L_2182458;
            }
            System.Array.Clear(MEM64(this.sectorConnections + 0x10), 0, MEM32(this.sectorConnections + 0x18));
            L_2182458:
            if (this.mapItems == 0) goto L_21824E4;
            MEM32(this.mapItems + 0x18) = 0;
            MEM32(this.mapItems + 0x1C) = (MEM32(this.mapItems + 0x1C) + 1);
            if (MEM32(this.mapItems + 0x18) < 1) {
                x2 = MEM32(this.mapItems + 0x18);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_218248C;
            }
            System.Array.Clear(MEM64(this.mapItems + 0x10), 0, MEM32(this.mapItems + 0x18));
            x20 = &slot(typeof(UnityEngine.Object));
            L_218248C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.ItemHolder;
                goto L_21824A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.ItemHolder;
            L_21824A0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21824D8;
            if (this.ItemHolder == 0) {
                x0 = this.ItemHolder;
                goto L_21824E4;
            }
            UnityEngine.Component.get_gameObject(this.ItemHolder);
            Pixelfactor.IP.UnityObjectHelper.DestroyChildren(x0, 1); // tail call
            return;
            L_21824D8:
            return;
            L_21824E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217C188 Offset: 0x217C188
        public static bool IsGateConnectionOnPlayerWaypointPath(PlayerWaypointPath path, Wormhole wormhole)
        {
            if ((*(0x3B0C15E) & 1) != 0) {
                x0 = path;
                x1 = wormhole;
                x19 = wormhole;
                x20 = path;
                goto L_217C1DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C15E) = 1;
            L_217C1DC:
            if (path == 0) goto L_217C2B8;
            t1 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_HasValidPath(path);
            if ((t1 & 1) == 0) goto L_217C294;
            if (MEM64(path + 0x68) == 0) {
                x0 = t1;
                goto L_217C2B8;
            }
            if ((MEM32(MEM64(path + 0x68) + 0x18) - 1) < 1) goto L_217C294;
            x20 = MEM64(path + 0x68);
            x21 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            x25 = &slot(typeof(UnityEngine.Object));
            x8 = (MEM32(MEM64(path + 0x68) + 0x18) - 1);
            L_217C21C:
            System.Collections.Generic.List<WorldNavpoint>.get_Item(x20, x21);
            if (local_28 != 2) goto L_217C280;
            t2 = System.Collections.Generic.List<WorldNavpoint>.get_Item(x20, x21);
            if (wormhole == 0) {
                x0 = t2;
                goto L_217C2B8;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(wormhole + 0x68);
                goto L_217C26C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(wormhole + 0x68);
            L_217C26C:
            t3 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t3 & 1) != 0) goto L_217C2B0;
            L_217C280:
            if ((x21 + 1) < (MEM32(x20 + 0x18) - 1)) {
                x21 = (x21 + 1);
                x8 = (MEM32(x20 + 0x18) - 1);
                goto L_217C21C;
            }
            L_217C294:
            x0 = 0;
            L_217C298:
            return x0;
            L_217C2B0:
            x0 = 1;
            goto L_217C298;
            L_217C2B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21824E8 Offset: 0x21824E8
        protected override void onMadeCurrentPanel(bool navigatedForward)
        {
            Pixelfactor.IP.UI.Screens.ScreenBase.onMadeCurrentPanel(this, (navigatedForward & 1));
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RefreshSelectedSectorRoot(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RefreshSectorNameLabels(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.RefreshSelectedSectorInfo(this); // tail call
            return;
        }

        // RVA: 0x2180538 Offset: 0x2180538
        private void Rebuild()
        {
            if ((*(0x3B0C15F) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_218056C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C15F) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_218056C:
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.Clear(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.ItemHolder;
                goto L_2180588;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.ItemHolder;
            L_2180588:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_218060C;
            t2 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_21805C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_21805C0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_218060C;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.PopulateSectorsToRender(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.UpdateWorldCenter(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CreateUnstableSectorConnections(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CreateStableSectorConnections(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CreateSectorItems(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.UpdateItemHolderSize(this); // tail call
            return;
            L_218060C:
            return;
        }

        // RVA: 0x2182804 Offset: 0x2182804
        private void CreateStableSectorConnections()
        {
            if ((*(0x3B0C160) & 1) != 0) {
                x19 = this;
                goto L_2182890;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            *(0x3B0C160) = 1;
            L_2182890:
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_40 = f0;
            local_48 = f0;
            local_30 = 0;
            local_38 = 0;
            if (this.sectorsToRender == 0) {
                x0 = this.sectorsToRender;
                goto L_2182A00;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.sectorsToRender);
            local_60 = local_10;
            local_70 = local_20;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            L_21828F8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_21829A0;
            }
            if (0x3b0c000 == 0) {
                x0 = t2;
                x20 = 0x3b0c000;
                goto L_21829F0;
            }
            if (*(0x3B0C0B8) == 0) {
                x0 = *(0x3B0C0B8);
                x20 = 0x3b0c000;
                goto L_21829F4;
            }
            t3 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(*(0x3B0C0B8));
            local_40 = local_10;
            local_48 = local_18;
            x0 = t3;
            x20 = 0x3b0c000;
            L_218292C:
            t4 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x40));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2182968;
            }
            local_30 = local_50;
            t5 = Pixelfactor.IP.Engine.SectorNeighbour.get_IsStableConnection((sp + 0x30));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_218292C;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CreateAndAddSectorConnection(this, x20, local_50);
            goto L_218292C;
            L_2182968:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x40));
            if (0 == 0) goto L_21828F8;
            x20 = 0;
            goto L_21829F8;
            L_21829A0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            L_21829AC:
            return;
            L_21829F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21829F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21829F8:
            il2cpp_helper_0xAF5570(x20);
            L_2182A00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2182A24;
            L_2182A24:
            if (x1 != 1) goto L_2182A50;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t6) == 0) goto L_21829AC;
            il2cpp_helper_0xAF5570(MEM64(t6));
            L_2182A50:
            x19 = 0;
            x20 = x0;
            goto L_2182A60;
            L_2182A60:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (x19 != 0) goto L_2182A78;
            _Unwind_Resume(x20);
            L_2182A78:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2182584 Offset: 0x2182584
        private void CreateUnstableSectorConnections()
        {
            if ((*(0x3B0C161) & 1) != 0) {
                x19 = this;
                goto L_2182610;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            *(0x3B0C161) = 1;
            L_2182610:
            local_68 = 0;
            local_70 = 0;
            local_60 = 0;
            local_40 = f0;
            local_48 = f0;
            local_30 = 0;
            local_38 = 0;
            if (this.sectorsToRender == 0) {
                x0 = this.sectorsToRender;
                goto L_2182780;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.sectorsToRender);
            local_60 = local_10;
            local_70 = local_20;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            L_2182678:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x60));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2182720;
            }
            if (0x3b0c000 == 0) {
                x0 = t2;
                x20 = 0x3b0c000;
                goto L_2182770;
            }
            if (*(0x3B0C0B8) == 0) {
                x0 = *(0x3B0C0B8);
                x20 = 0x3b0c000;
                goto L_2182774;
            }
            t3 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(*(0x3B0C0B8));
            local_40 = local_10;
            local_48 = local_18;
            x0 = t3;
            x20 = 0x3b0c000;
            L_21826AC:
            t4 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x40));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_21826E8;
            }
            local_30 = local_50;
            t5 = Pixelfactor.IP.Engine.SectorNeighbour.get_IsStableConnection((sp + 0x30));
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_21826AC;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CreateAndAddSectorConnection(this, x20, local_50);
            goto L_21826AC;
            L_21826E8:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x40));
            if (0 == 0) goto L_2182678;
            x20 = 0;
            goto L_2182778;
            L_2182720:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            L_218272C:
            return;
            L_2182770:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2182774:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2182778:
            il2cpp_helper_0xAF5570(x20);
            L_2182780:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21827A4;
            L_21827A4:
            if (x1 != 1) goto L_21827D0;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (MEM64(t6) == 0) goto L_218272C;
            il2cpp_helper_0xAF5570(MEM64(t6));
            L_21827D0:
            x19 = 0;
            x20 = x0;
            goto L_21827E0;
            L_21827E0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x60));
            if (x19 != 0) goto L_21827F8;
            _Unwind_Resume(x20);
            L_21827F8:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2182F2C Offset: 0x2182F2C
        private void CreateAndAddSectorConnection(Sector sector, SectorNeighbour neighbor)
        {
            if ((*(0x3B0C162) & 1) != 0) {
                x0 = this;
                x19 = this;
                x2 = neighbor;
                x20 = &slot(typeof(UnityEngine.Object));
                x21 = x3;
                x22 = neighbor;
                x23 = sector;
                goto L_2182F9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseMapConnectionItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<SectorNeighbour>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<UniverseMapConnectionItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C162) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x21 = x3;
            L_2182F9C:
            local_8 = neighbor;
            local_10 = x21;
            t1 = Pixelfactor.IP.Engine.SectorNeighbour.get_IsStableConnection((sp + 8));
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this[((t1 & 1) != 0 ? 0x1b8 : 0x1c0)]);
                x24 = &slot(methodof(UnityEngine.Object.Instantiate<UniverseMapConnectionItem>()));
                goto L_2182FD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this[((t1 & 1) != 0 ? 0x1b8 : 0x1c0)]);
            x24 = &slot(methodof(UnityEngine.Object.Instantiate<UniverseMapConnectionItem>()));
            L_2182FD8:
            t2 = UnityEngine.Object.Instantiate<object>(x20);
            if (t2 == 0) {
                x0 = t2;
                goto L_2183124;
            }
            MEM64(t2 + 0x48) = this;
            IL2CPP_WRITE_BARRIER((t2 + 0x48), this);
            MEM64(t2 + 0x58) = x21;
            IL2CPP_WRITE_BARRIER((t2 + 0x58), x21);
            MEM64(t2 + 0x28) = sector;
            IL2CPP_WRITE_BARRIER((t2 + 0x28), sector);
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            System.Nullable<SectorNeighbour>.ctor((sp + 8), neighbor);
            MEM64(t2 + 0x40) = 0;
            MEM64(t2 + 0x30) = 0;
            IL2CPP_WRITE_BARRIER((t2 + 0x38), 0);
            t3 = UnityEngine.Component.get_transform(t2);
            if (this.ItemHolder == 0) {
                x0 = t3;
                goto L_2183124;
            }
            t4 = UnityEngine.Component.get_transform(this.ItemHolder);
            if (t3 == 0) {
                x0 = t4;
                goto L_2183124;
            }
            UnityEngine.Transform.SetParent(t3, t4);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapConnectionItem.Build(t2);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapConnectionItem.Refresh(t2);
            if (this.sectorConnections == 0) {
                x0 = this.sectorConnections;
                goto L_2183124;
            }
            MEM32(this.sectorConnections + 0x1C) = (MEM32(this.sectorConnections + 0x1C) + 1);
            if (MEM64(this.sectorConnections + 0x10) == 0) {
                x0 = this.sectorConnections;
                goto L_2183124;
            }
            if (MEM64(this.sectorConnections + 0x18) >= MEM32(MEM64(this.sectorConnections + 0x10) + 0x18)) {
                x0 = this.sectorConnections;
                x20 = t2;
                x9 = methodof(System.Collections.Generic.List<UniverseMapConnectionItem>.Add());
                goto L_21830F8;
            }
            MEM32(this.sectorConnections + 0x18) = (MEM64(this.sectorConnections + 0x18) + 1);
            MEM64((MEM64(this.sectorConnections + 0x10) + MEM64(this.sectorConnections + 0x18)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((MEM64(this.sectorConnections + 0x10) + MEM64(this.sectorConnections + 0x18)) + 0x20), t2);
            goto L_218310C;
            L_21830F8:
            System.Collections.Generic.List<object>.AddWithResize(x0, x20);
            L_218310C:
            return;
            L_2183124:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2183128 Offset: 0x2183128
        private UniverseMapConnectionItem GetSectorConnectionPrefab(SectorNeighbour neighbor)
        {
            local_0 = neighbor;
            local_8 = x2;
            t1 = Pixelfactor.IP.Engine.SectorNeighbour.get_IsStableConnection(sp);
            return MEM64(this[((t1 & 1) != 0 ? 0x1b8 : 0x1c0)]);
        }

        // RVA: 0x217C90C Offset: 0x217C90C
        public float GetConnectionScaleFromDistance(Vector3 p1, Vector3 p2)
        {
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f3;
                f12 = f1;
                f13 = f0;
                f8 = f5;
                f9 = f4;
                x1 = p1;
                x19 = this;
                x2 = p2;
                goto L_217C95C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f3;
            f12 = f1;
            f13 = f0;
            f8 = f5;
            f9 = f4;
            L_217C95C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f13 - f11);
                f8 = (f10 - f8);
                f9 = (f12 - f9);
                x0 = typeof(System.Math);
                goto L_217C980;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f13 - f11);
            f8 = (f10 - f8);
            f9 = (f12 - f9);
            L_217C980:
            return x0;
        }

        // RVA: 0x217C8C4 Offset: 0x217C8C4
        public Color GetConnectionColor(Sector sector, bool useSecurityColours, Color defaultSectorConnectionColour)
        {
            if ((useSecurityColours & 1) == 0) {
                x0 = this;
                goto L_217C8E0;
            }
            t1 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ColorBySecurity(sector);
            L_217C8E0:
            return x0;
        }

        // RVA: 0x2183164 Offset: 0x2183164
        public static Color ColorBySecurity(Sector sector)
        {
            if ((*(0x3B0C163) & 1) != 0) {
                x0 = sector;
                x19 = sector;
                goto L_21831AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C163) = 1;
            L_21831AC:
            if (sector == 0) goto L_21833EC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(sector + 0x110);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21831CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(sector + 0x110);
            x21 = &slot(typeof(UnityEngine.Object));
            L_21831CC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_21833D4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21831F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21831F8:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_2183218;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_2183218:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_218322C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_218322C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21833EC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_2183258;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_2183258:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21833D4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(sector + 0x110);
                goto L_2183280;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(sector + 0x110);
            L_2183280:
            if (MEM8(x23 + 0x7FB) != 0) goto L_218329C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_218329C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21832B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21832B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21833EC;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t4;
                goto L_21832DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t4;
            L_21832DC:
            t5 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_21833D4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(sector + 0x110);
                goto L_2183304;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(sector + 0x110);
            L_2183304:
            if (MEM8(x23 + 0x7FB) != 0) goto L_2183320;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_2183320:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2183334;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2183334:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21833EC;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t6;
                goto L_21833EC;
            }
            t7 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileToOrAlwaysHostileTo(x20, t6);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_21833D4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2183378;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2183378:
            if (*(0x3B07B16) != 0) goto L_2183398;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2183398:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21833AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21833AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21833EC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21833EC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) == 0) goto L_21833EC;
            goto L_21833DC;
            L_21833D4:
            t8 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.GetConnectionColor(x0);
            x0 = t8;
            L_21833DC:
            return x0;
            L_21833EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217E240 Offset: 0x217E240
        public Color GetSectorColor(Sector sector)
        {
            if (this.UseSecurityColors == 0) {
                x0 = this;
                goto L_217E258;
            }
            t1 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ColorBySecurity(sector);
            x0 = t1;
            goto L_217E268;
            L_217E258:
            L_217E268:
            return x0;
        }

        // RVA: 0x2182518 Offset: 0x2182518
        private void PopulateSectorsToRender()
        {
            if ((*(0x3B0C164) & 1) != 0) {
                x19 = this;
                goto L_2182544;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<Sector>()));
            *(0x3B0C164) = 1;
            L_2182544:
            t1 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_2182580;
            }
            t2 = System.Linq.Enumerable.ToList<object>(MEM64(t1 + 0x5A8));
            this.sectorsToRender = t2;
            IL2CPP_WRITE_BARRIER((this + 0x200), t2); // tail call
            return;
            L_2182580:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2182A84 Offset: 0x2182A84
        private void CreateSectorItems()
        {
            if ((*(0x3B0C165) & 1) != 0) {
                x19 = this;
                goto L_2182B30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<ToggleGroup>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Toggle>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseMapItemUI>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Cannot create scene items. ItemPrefab not assigned" /* string literal */);
            *(0x3B0C165) = 1;
            L_2182B30:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.ItemHolder == 0) {
                x0 = this.ItemHolder;
                goto L_2182DF4;
            }
            t1 = UnityEngine.Component.GetComponent<object>(this.ItemHolder);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = this.ItemPrefab;
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_2182B74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = this.ItemPrefab;
            x26 = &slot(typeof(UnityEngine.Object));
            L_2182B74:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2182E9C;
            if (this.sectorsToRender == 0) {
                x0 = this.sectorsToRender;
                goto L_2182DF4;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(this.sectorsToRender);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t3;
            x21 = &slot(typeof(UnityEngine.Vector3));
            x25 = 0x3b07000;
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x28 = &slot(methodof(UnityEngine.Component.GetComponent<Toggle>()));
            L_2182BD8:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2182DA8;
            }
            t5 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.CreateItem(this, x22);
            if (x22 == 0) {
                x0 = t5;
                goto L_2182DC0;
            }
            if (t5 == 0) {
                x0 = t5;
                goto L_2182DC4;
            }
            UnityEngine.Object.set_name(t5, MEM64(x22 + 0xB0));
            t6 = UnityEngine.Component.get_transform(t5);
            if (this.ItemHolder == 0) {
                x0 = this.ItemHolder;
                goto L_2182DC8;
            }
            t7 = UnityEngine.Component.get_transform(this.ItemHolder);
            if (t6 == 0) {
                x0 = t7;
                x1 = t7;
                goto L_2182DCC;
            }
            UnityEngine.Transform.SetParent(t6, t7, 1);
            t8 = UnityEngine.Component.get_transform(t5);
            if (MEM8(x25 + 0xB17) != 0) {
                x0 = t8;
                x23 = t5;
                x24 = t8;
                goto L_2182C74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x25 + 0xB17) = 1;
            x23 = t5;
            x24 = t8;
            L_2182C74:
            if (x24 == 0) goto L_2182DD0;
            UnityEngine.Transform.set_localScale(x24, 0);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.RefreshStatic(x23);
            t9 = UnityEngine.Component.GetComponent<object>(x23);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = t9;
                goto L_2182CBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = t9;
            L_2182CBC:
            t10 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t10 & 1) == 0) goto L_2182CE4;
            if (x24 == 0) {
                x0 = t10;
                goto L_2182DF0;
            }
            UnityEngine.UI.Toggle.set_group(x24, x20);
            L_2182CE4:
            if (this.mapItems == 0) {
                x0 = this.mapItems;
                goto L_2182DD4;
            }
            MEM32(this.mapItems + 0x1C) = (MEM32(this.mapItems + 0x1C) + 1);
            if (MEM64(this.mapItems + 0x10) == 0) {
                x0 = this.mapItems;
                goto L_2182DD8;
            }
            if (MEM64(this.mapItems + 0x18) >= MEM32(MEM64(this.mapItems + 0x10) + 0x18)) {
                x0 = this.mapItems;
                x9 = local_b0;
                goto L_2182D34;
            }
            MEM32(this.mapItems + 0x18) = (MEM64(this.mapItems + 0x18) + 1);
            MEM64((MEM64(this.mapItems + 0x10) + MEM64(this.mapItems + 0x18)) + 0x20) = x23;
            IL2CPP_WRITE_BARRIER(((MEM64(this.mapItems + 0x10) + MEM64(this.mapItems + 0x18)) + 0x20), x23);
            goto L_2182D48;
            L_2182D34:
            System.Collections.Generic.List<object>.AddWithResize(x0, x23);
            L_2182D48:
            t11 = UnityEngine.Component.get_gameObject(x23);
            t12 = Pixelfactor.IP.UI.EngineScreen.get_Eng(this);
            if (t12 == 0) {
                x0 = t12;
                goto L_2182DDC;
            }
            if (MEM64(t12 + 0x4B0) == 0) {
                x0 = MEM64(t12 + 0x4B0);
                goto L_2182DE0;
            }
            t13 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(t12 + 0x4B0));
            if (t13 == 0) {
                x0 = t13;
                goto L_2182DE4;
            }
            if (MEM64(t13 + 0xA0) == 0) {
                x0 = MEM64(t13 + 0xA0);
                goto L_2182DE8;
            }
            t14 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsSectorDiscovered(MEM64(t13 + 0xA0), x22);
            if (t11 == 0) {
                x0 = t14;
                goto L_2182DEC;
            }
            UnityEngine.GameObject.SetActive(t11, (t14 & 1));
            goto L_2182BD8;
            L_2182DA8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            goto L_2182ECC;
            L_2182DC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2182DC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2182DC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2182DCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2182DD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2182DD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2182DD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2182DDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2182DE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2182DE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2182DE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2182DEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2182DF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2182DF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2182E68;
            L_2182E68:
            if (x1 != 1) {
                x20 = x0;
                goto L_2182EEC;
            }
            t15 = __cxa_begin_catch(x0);
            t16 = __cxa_end_catch(t15);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t15) != 0) {
                x21 = MEM64(t15);
                goto L_2182EF4;
            }
            L_2182E9C:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Cannot create scene items. ItemPrefab not assigned" /* string literal */);
                goto L_2182EBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Cannot create scene items. ItemPrefab not assigned" /* string literal */);
            L_2182EBC:
            UnityEngine.Debug.LogError(MEM64(x20), this);
            L_2182ECC:
            return;
            L_2182EEC:
            x21 = 0;
            goto L_2182F00;
            L_2182EF4:
            il2cpp_helper_0xAF5570(x21);
            x20 = x0;
            L_2182F00:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_2182F20;
            _Unwind_Resume(x20);
            L_2182F20:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2181E84 Offset: 0x2181E84
        private void UpdateItemHolderSize()
        {
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.GetMapRect(this);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            local_10 = f3;
            t1 = UnityEngine.Rect.get_width(sp);
            t2 = UnityEngine.Rect.get_height(sp);
            if (this.ItemHolder == 0) {
                x0 = this.ItemHolder;
                goto L_2181EF8;
            }
            UnityEngine.RectTransform.set_sizeDelta(this.ItemHolder, 0);
            return;
            L_2181EF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21833F0 Offset: 0x21833F0
        public static Color GetConnectionColor(float securityLevel)
        {
            if ((*(0x3B0C166) & 1) != 0) {
                f8 = f0;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2183428;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0C166) = 1;
            f8 = f0;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2183428:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2183438;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2183438:
            if (*(0x3B067FB) != 0) goto L_2183458;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2183458:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_218346C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_218346C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2183490;
            }
            return Pixelfactor.IP.Engine.EngineASX.GetSecurityColor(MEM64(MEM64(x0 + 0xB8) + 0x10), 0); // tail call
            L_2183490:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2183494 Offset: 0x2183494
        private UniverseMapItemUI CreateItem(Sector s)
        {
            if ((*(0x3B0C167) & 1) != 0) {
                x1 = s;
                x19 = s;
                x20 = this;
                goto L_21834E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<UniverseMapItemUI>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C167) = 1;
            L_21834E4:
            if (this.ItemPrefab == 0) {
                x0 = this.ItemPrefab;
                goto L_21835A8;
            }
            t1 = UnityEngine.Component.get_gameObject(this.ItemPrefab);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_218351C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            x22 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_218351C:
            t2 = UnityEngine.Object.Instantiate<object>(x21);
            if (t2 == 0) {
                x0 = t2;
                goto L_21835A8;
            }
            t3 = UnityEngine.GameObject.GetComponent<object>(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_21835A8;
            }
            MEM64(t3 + 0x98) = this;
            IL2CPP_WRITE_BARRIER((t3 + 0x98), this);
            MEM64(t3 + 0x88) = s;
            IL2CPP_WRITE_BARRIER((t3 + 0x88), s);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.Refresh(t3);
            t4 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            t5 = UnityEngine.Random.get_value();
            MEM64(t3 + 0xD0) = (t4 + ((int)((t5 * ?))));
            return t3;
            L_21835A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21835AC Offset: 0x21835AC
        public string get_Title()
        {
            if (this.TitleLabel == 0) {
                x0 = this.TitleLabel;
                goto L_21835CC;
            }
            goto MEM64(MEM64(this.TitleLabel) + 0x5D8); // indirect jump / switch
            L_21835CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21835D0 Offset: 0x21835D0
        public void set_Title(string value)
        {
            if (this.TitleLabel == 0) {
                x0 = this.TitleLabel;
                x1 = value;
                goto L_21835F0;
            }
            goto MEM64(MEM64(this.TitleLabel) + 0x5E8); // indirect jump / switch
            L_21835F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21835F4 Offset: 0x21835F4
        public void .ctor()
        {
            if ((*(0x3B0C168) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<UniverseMapItemUI>));
                goto L_2183664;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseMapConnectionItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniverseMapItemUI>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UniverseMapItemUI>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UniverseMapConnectionItem>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Sector>));
            *(0x3B0C168) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<UniverseMapItemUI>));
            L_2183664:
            this.MinItemScale = 0x3dcc;
            this.ShowSelectedSectorInfo = 1;
            this.ConnectionAlpha = 0x3f800000;
            this.AllowSectorSelection = 0x101;
            this.defaultScaleFactor = -0x40800000;
            this.DefaultSceneColor = ?;
            MEM64(this + 0x178) = ?;
            this.GutterSize = 0x41a00000;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21837C4;
            System.Collections.Generic.List<object>.ctor(x0);
            this.mapItems = x0;
            IL2CPP_WRITE_BARRIER((this + 0x1a8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<UniverseMapConnectionItem>));
            if (x0 == 0) goto L_21837C4;
            System.Collections.Generic.List<object>.ctor(x0);
            this.sectorConnections = x0;
            IL2CPP_WRITE_BARRIER((this + 0x1c8), x0);
            this.SceneConnectionStubLength = *(0x2B453A0);
            this.StableConnectionLengthMultiplierFudge = *(0x2B453B0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Sector>));
            if (x0 == 0) goto L_21837C4;
            System.Collections.Generic.List<object>.ctor(x0);
            this.sectorsToRender = x0;
            IL2CPP_WRITE_BARRIER((this + 0x200), x0);
            this.UseSecurityColors = 1;
            this.WaypointSceneConnectionWidthScale = 0x41a00000;
            if (*(0x3B0666F) != 0) goto L_2183780;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_2183780:
            this.worldCenterMapPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x240) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            MEM64((this + 0x244)) = *(0x2B45390);
            Pixelfactor.IP.UI.EngineScreen.ctor(this); // tail call
            return;
            L_21837C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21837C8 Offset: 0x21837C8
        private void <ViewPropertyButtonClick>b__86_0(PropertyScreen screen)
        {
            if (this.selectedSectorItem == 0) {
                x0 = this;
                x1 = screen;
                goto L_21837EC;
            }
            if (screen == 0) {
                x0 = screen;
                goto L_21837EC;
            }
            Pixelfactor.IP.UI.Screens.PropertyScreen.set_SectorFilter(screen, MEM64(this.selectedSectorItem + 0x88)); // tail call
            return;
            L_21837EC:
            IL2CPP_THROW_NULL_REFERENCE(screen);
        }

        // RVA: 0x21837F0 Offset: 0x21837F0
        private void <ViewFleetsButtonClick>b__87_0(FleetsScreen screen)
        {
            if (screen == 0) {
                x0 = this;
                x1 = screen;
                goto L_2183818;
            }
            if (this.selectedSectorItem == 0) goto L_2183818;
            if (MEM64(screen + 0xC8) == 0) {
                x0 = MEM64(screen + 0xC8);
                goto L_2183818;
            }
            MEM64(MEM64(screen + 0xC8) + 0x18) = MEM64(this.selectedSectorItem + 0x88);
            IL2CPP_WRITE_BARRIER((MEM64(screen + 0xC8) + 0x18), MEM64(this.selectedSectorItem + 0x88)); // tail call
            return;
            L_2183818:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
