// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UniverseMap
// TypeDefIndex: 378
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UniverseMap
{
    public class UniverseMapItemUI : MonoBehaviour
    {
        // ---- Fields ----
        public Image HighlightImage; // 0x18
        public Image SelectedImage; // 0x20
        public Sprite SelectedSpriteNear; // 0x28
        public Sprite SelectedSpriteFar; // 0x30
        public Sprite SelectedSpriteVeryFar; // 0x38
        public Sprite HighlightedSpriteNear; // 0x40
        public Sprite HighlightedSpriteFar; // 0x48
        public Sprite HighlightedSpriteVeryFar; // 0x50
        public Sprite TransparentSprite; // 0x58
        public float SelectedImageNearScaleFactor; // 0x60
        public float SelectedImageFarScaleFactor; // 0x64
        public Image PatrolPathCreatorImage; // 0x68
        public SectorDisplayIcons SectorDisplayIcons; // 0x70
        public SectorPathIconsDisplay SectorPathIconsDisplay; // 0x78
        public TextMeshProUGUI NameLabel; // 0x80
        public Sector Sector; // 0x88
        public Image Image; // 0x90
        private UniverseMapScreen universeMapUI; // 0x98
        public Button Button; // 0xA0
        public Image PlanetImage; // 0xA8
        public Image AsteroidIconImage; // 0xB0
        public Image SectorControlImage; // 0xB8
        public Image PlayerUnitImage; // 0xC0
        public Image GasCloudImage; // 0xC8
        public double NextSectorIconsRefreshTime; // 0xD0
        public const float SectorIconsRefreshTimeInterval = 5;
        public SineTargetScaler ActivatorSineTargetScaler; // 0xD8

        // ---- Methods ----

        // RVA: 0x217C9C8 Offset: 0x217C9C8
        private void Awake()
        {
            if ((*(0x3B0C11E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_217CA14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.OnButtonClick()));
            *(0x3B0C11E) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_217CA14:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Button;
                goto L_217CA28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Button;
            L_217CA28:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_217CA8C;
            if (this.Button == 0) {
                x0 = t1;
                goto L_217CAA8;
            }
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_217CAA8;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.OnButtonClick()));
            if (MEM64(this.Button + 0xF8) == 0) goto L_217CAA8;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.Button + 0xF8), x0);
            L_217CA8C:
            if (this.PatrolPathCreatorImage == 0) {
                x0 = this.PatrolPathCreatorImage;
                goto L_217CAA8;
            }
            UnityEngine.Behaviour.set_enabled(this.PatrolPathCreatorImage, 0); // tail call
            return;
            L_217CAA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217CAAC Offset: 0x217CAAC
        public void UpdateMapItem()
        {
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.RefreshVolatile(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.RefreshNameLabelVisible(this);
            t1 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if (t1 <= this.NextSectorIconsRefreshTime) goto L_217CAE0;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.RefreshSectorIconsAndSetNextRefreshTime(this); // tail call
            return;
            L_217CAE0:
            return;
        }

        // RVA: 0x217CCE0 Offset: 0x217CCE0
        private void RefreshSectorIconsAndSetNextRefreshTime()
        {
            if (this.SectorDisplayIcons == 0) {
                x0 = this.SectorDisplayIcons;
                goto L_217CD14;
            }
            Pixelfactor.IP.UI.SectorDisplayIcons.RefreshVolatile(this.SectorDisplayIcons);
            t1 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            this.NextSectorIconsRefreshTime = (t1 + ?);
            return;
            L_217CD14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217CCAC Offset: 0x217CCAC
        private void RefreshNameLabelVisible()
        {
            if (this.universeMapUI == 0) {
                x0 = this;
                goto L_217CCDC;
            }
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_217CCDC;
            }
            UnityEngine.Behaviour.set_enabled(this.NameLabel, (MEM32(this.universeMapUI + 0x1EC) > MEM32(this.universeMapUI + 0x248) ? 1 : 0)); // tail call
            return;
            L_217CCDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217CD18 Offset: 0x217CD18
        public UniverseMapScreen get_UniverseMapUI()
        {
            return this.universeMapUI;
        }

        // RVA: 0x217CD20 Offset: 0x217CD20
        public void set_UniverseMapUI(UniverseMapScreen value)
        {
            this.universeMapUI = value;
            IL2CPP_WRITE_BARRIER((this + 0x98), value); // tail call
            return;
        }

        // RVA: 0x217CD28 Offset: 0x217CD28
        public Vector3 CalcLocalPosition()
        {
            if (this.universeMapUI == 0) {
                x0 = this;
                goto L_217CD44;
            }
            return Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.GetSectorLocalPosition(this.universeMapUI, this.Sector); // tail call
            L_217CD44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217CD48 Offset: 0x217CD48
        public void Reposition()
        {
            if ((*(0x3B0C11F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_217CD7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C11F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_217CD7C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Sector;
                goto L_217CD90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Sector;
            L_217CD90:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_217CDD4;
            t2 = UnityEngine.Component.get_transform(this);
            t3 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.CalcLocalPosition(this);
            if (t2 == 0) {
                x0 = t3;
                goto L_217CDE0;
            }
            UnityEngine.Transform.set_localPosition(t2, 0); // tail call
            return;
            L_217CDD4:
            return;
            L_217CDE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217CDE4 Offset: 0x217CDE4
        public void Refresh()
        {
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.RefreshStatic(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.RefreshVolatile(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.Rescale(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.RefreshSelectedImage(this); // tail call
            return;
        }

        // RVA: 0x217CEAC Offset: 0x217CEAC
        public void RefreshSelectedImage()
        {
            t1 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.get_IsSelected(this);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x19 = this.SelectedImage;
                goto L_217CEE4;
            }
            if (this.universeMapUI == 0) {
                x0 = t1;
                goto L_217CF00;
            }
            if (this.SelectedImage != 0) {
                x19 = this.SelectedImage;
                goto L_217CEEC;
            }
            x0 = t1;
            x1 = (MEM32(this.universeMapUI + 0x1EC) >= MEM32(this.universeMapUI + 0x1F8) ? 1 : 0);
            goto L_217CF00;
            L_217CEE4:
            if (x19 == 0) {
                x1 = 0;
                goto L_217CF00;
            }
            L_217CEEC:
            UnityEngine.Behaviour.set_enabled(x19, 0); // tail call
            return;
            L_217CF00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217CAE8 Offset: 0x217CAE8
        public void RefreshVolatile()
        {
            if ((*(0x3B0C120) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_217CB1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C120) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_217CB1C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.universeMapUI;
                goto L_217CB30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.universeMapUI;
            L_217CB30:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_217CC54;
            if (this.universeMapUI == 0) {
                x0 = t1;
                goto L_217CCA8;
            }
            if (this.ActivatorSineTargetScaler == 0) {
                x0 = this.ActivatorSineTargetScaler;
                goto L_217CCA8;
            }
            UnityEngine.Behaviour.set_enabled(this.ActivatorSineTargetScaler, (MEM32(this.universeMapUI + 0x1EC) >= this.SelectedImageNearScaleFactor ? 1 : 0));
            t2 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.get_IsSelected(this);
            if ((t2 & 1) == 0) {
                x0 = t2;
                x20 = this.SelectedImage;
                goto L_217CB9C;
            }
            if (this.universeMapUI == 0) {
                x0 = t2;
                goto L_217CCA8;
            }
            if (this.SelectedImage != 0) {
                x1 = (MEM32(this.universeMapUI + 0x1EC) >= MEM32(this.universeMapUI + 0x1F8) ? 1 : 0);
                x20 = this.SelectedImage;
                goto L_217CBA4;
            }
            x0 = t2;
            x1 = (MEM32(this.universeMapUI + 0x1EC) >= MEM32(this.universeMapUI + 0x1F8) ? 1 : 0);
            goto L_217CCA8;
            L_217CB9C:
            if (x20 == 0) {
                x1 = 0;
                goto L_217CCA8;
            }
            x1 = 0;
            L_217CBA4:
            UnityEngine.Behaviour.set_enabled(x20, x1);
            t3 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.get_IsSelected(this);
            if ((t3 & 1) == 0) goto L_217CC34;
            if (this.ActivatorSineTargetScaler == 0) {
                x0 = this.ActivatorSineTargetScaler;
                goto L_217CCA8;
            }
            t4 = UnityEngine.Behaviour.get_enabled(this.ActivatorSineTargetScaler);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_217CBE0;
            }
            if (this.ActivatorSineTargetScaler == 0) {
                x0 = this.ActivatorSineTargetScaler;
                goto L_217CCA8;
            }
            Pixelfactor.IP.SineTargetScaler.ResetScale(this.ActivatorSineTargetScaler);
            L_217CBE0:
            if (this.universeMapUI == 0) goto L_217CCA8;
            if (MEM32(this.universeMapUI + 0x1EC) >= this.SelectedImageNearScaleFactor) {
                x0 = this.SelectedImage;
                x8 = this.universeMapUI;
                goto L_217CC14;
            }
            if (MEM32(this.universeMapUI + 0x1EC) >= this.SelectedImageFarScaleFactor) {
                x0 = this.SelectedImage;
                x8 = this.universeMapUI;
                goto L_217CC20;
            }
            if (this.SelectedImage != 0) {
                x0 = this.SelectedImage;
                x8 = (this + 0x38);
                goto L_217CC28;
            }
            x0 = this.SelectedImage;
            goto L_217CCA8;
            L_217CC14:
            if (x0 != 0) {
                x8 = (this + 0x28);
                goto L_217CC28;
            }
            goto L_217CCA8;
            L_217CC20:
            if (x0 == 0) goto L_217CCA8;
            x8 = (this + 0x30);
            L_217CC28:
            UnityEngine.UI.Image.set_sprite(x0, MEM64(x8));
            L_217CC34:
            t5 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.GetHighlightedSprite(this);
            if (this.HighlightImage == 0) {
                x0 = t5;
                goto L_217CCA8;
            }
            UnityEngine.UI.Image.set_sprite(this.HighlightImage, t5);
            L_217CC54:
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.RefreshSectorImageColor(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.RefreshSectorControlImage(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.RefreshSectorNameLabel(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.RefreshPlayerIcon(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.RefreshInteractable(this);
            if (this.SectorPathIconsDisplay == 0) {
                x0 = this.SectorPathIconsDisplay;
                goto L_217CCA8;
            }
            Pixelfactor.IP.UI.SectorPathIconsDisplay.set_Sector(this.SectorPathIconsDisplay, this.Sector);
            if (this.SectorPathIconsDisplay == 0) {
                x0 = this.SectorPathIconsDisplay;
                goto L_217CCA8;
            }
            Pixelfactor.IP.UI.SectorPathIconsDisplay.Refresh(this.SectorPathIconsDisplay); // tail call
            return;
            L_217CCA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217CF70 Offset: 0x217CF70
        private Sprite GetSelectedSprite()
        {
            if (this.universeMapUI == 0) {
                x0 = this;
                goto L_217CFB8;
            }
            if (MEM32(this.universeMapUI + 0x1EC) >= this.SelectedImageNearScaleFactor) {
                x8 = this.universeMapUI;
                goto L_217CFA0;
            }
            if (MEM32(this.universeMapUI + 0x1EC) >= this.SelectedImageFarScaleFactor) {
                x8 = this.universeMapUI;
                goto L_217CFA8;
            }
            x8 = (this + 0x38);
            goto L_217CFAC;
            L_217CFA0:
            x8 = (this + 0x28);
            goto L_217CFAC;
            L_217CFA8:
            x8 = (this + 0x30);
            L_217CFAC:
            return MEM64(x8);
            L_217CFB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217CFBC Offset: 0x217CFBC
        private Sprite GetHighlightedSprite()
        {
            t1 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.get_IsSelected(this);
            if ((t1 & 1) != 0) {
                x19 = this;
                goto L_217CFE4;
            }
            if (this.universeMapUI == 0) {
                x0 = t1;
                goto L_217D024;
            }
            if (MEM32(this.universeMapUI + 0x1EC) >= 0) {
                f0 = MEM32(this.universeMapUI + 0x1EC);
                x8 = this.universeMapUI;
                goto L_217CFF4;
            }
            x8 = this.universeMapUI;
            L_217CFE4:
            x8 = (this + 0x58);
            L_217CFE8:
            return MEM64(x8);
            L_217CFF4:
            if (f0 >= this.SelectedImageNearScaleFactor) goto L_217D014;
            if (f0 >= this.SelectedImageFarScaleFactor) goto L_217D01C;
            x8 = (this + 0x50);
            goto L_217CFE8;
            L_217D014:
            x8 = (this + 0x40);
            goto L_217CFE8;
            L_217D01C:
            x8 = (this + 0x48);
            goto L_217CFE8;
            L_217D024:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217CE4C Offset: 0x217CE4C
        public void Rescale()
        {
            if (this.universeMapUI == 0) {
                x0 = this;
                goto L_217CEA8;
            }
            t1 = UnityEngine.Component.get_transform(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_217CEA8;
            }
            UnityEngine.Transform.set_localScale(t1, 0); // tail call
            return;
            L_217CEA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217D460 Offset: 0x217D460
        private void RefreshPlayerIcon()
        {
            if ((*(0x3B0C121) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x20 = this;
                goto L_217D4A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C121) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_217D4A4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_217D4B4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_217D4B4:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_217D4D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_217D4D4:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_217D4E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_217D4E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_217D834;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_217D51C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_217D51C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_217D5BC;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_217D540;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_217D540:
            if (MEM8(x23 + 0x7FB) != 0) goto L_217D55C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_217D55C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_217D570;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_217D570:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_217D834;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_217D834;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(t3 + 0x20);
                x22 = this.Sector;
                goto L_217D5A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(t3 + 0x20);
            x22 = this.Sector;
            L_217D5A4:
            t4 = UnityEngine.Object.op_Equality(x21, x22);
            x21 = t4;
            goto L_217D5C0;
            L_217D5BC:
            x21 = 0;
            L_217D5C0:
            if (this.PlayerUnitImage == 0) {
                x0 = this.PlayerUnitImage;
                goto L_217D834;
            }
            t5 = UnityEngine.Component.get_gameObject(this.PlayerUnitImage);
            if (t5 == 0) {
                x0 = t5;
                goto L_217D834;
            }
            UnityEngine.GameObject.SetActive(t5, (x21 & 1));
            if ((x21 & 1) == 0) goto L_217D62C;
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x21 = this.PlayerUnitImage;
                goto L_217D5F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x21 = this.PlayerUnitImage;
            L_217D5F8:
            if (MEM8(x23 + 0x7FB) != 0) goto L_217D614;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_217D614:
            if (MEM32(MEM64(x19) + 0xE0) == 0) {
                x0 = MEM64(x19);
                goto L_217D63C;
            }
            x0 = MEM64(x19);
            x22 = MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10);
            goto L_217D668;
            L_217D62C:
            return;
            L_217D63C:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM8(x23 + 0x7FB) != 0) {
                x0 = MEM64(x19);
                x22 = MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10);
                goto L_217D668;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x22 = MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10);
            L_217D668:
            if (MEM32(x0 + 0xE0) != 0) goto L_217D678;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_217D678:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_217D834;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x22 == 0) {
                x0 = t6;
                goto L_217D834;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColorForPlayerTarget(x22, t6);
            if (x21 == 0) {
                x0 = t7;
                goto L_217D834;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x2A8))(x21, MEM64(MEM64(x21) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (this.PlayerUnitImage == 0) {
                x0 = this.PlayerUnitImage;
                goto L_217D834;
            }
            t9 = UnityEngine.Component.get_transform(this.PlayerUnitImage);
            if (MEM8(x23 + 0x7FB) != 0) {
                x21 = t9;
                goto L_217D6E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x21 = t9;
            L_217D6E8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_217D6FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_217D6FC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_217D834;
            }
            t10 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t10 == 0) {
                x0 = t10;
                goto L_217D834;
            }
            t11 = UnityEngine.Component.get_transform(t10);
            if (t11 == 0) {
                x0 = t11;
                goto L_217D834;
            }
            UnityEngine.Transform.get_rotation(t11);
            UnityEngine.Quaternion.Internal_ToEulerRad(0);
            UnityEngine.Quaternion.Internal_MakePositive(0);
            t12 = UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (x21 == 0) {
                x0 = t12;
                goto L_217D834;
            }
            UnityEngine.Transform.set_localRotation(x21, 0);
            if (MEM8(x23 + 0x7FB) != 0) {
                x20 = this.PlayerUnitImage;
                goto L_217D798;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            x20 = this.PlayerUnitImage;
            L_217D798:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_217D7AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_217D7AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_217D834;
            if (MEM8(x23 + 0x7FB) != 0) {
                x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_217D7D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x23 + 0x7FB) = 1;
            x0 = MEM64(x19);
            x21 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
            L_217D7D8:
            if (MEM32(x0 + 0xE0) != 0) goto L_217D7E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_217D7E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_217D834;
            }
            t13 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t13 == 0) {
                x0 = t13;
                goto L_217D834;
            }
            if (x21 == 0) {
                x0 = t13;
                goto L_217D834;
            }
            t14 = Pixelfactor.IP.Engine.EngineResources.GetUnitClassThumbnailIconSpriteOrDefault(x21, MEM64(t13 + 0xE0));
            if (x20 == 0) {
                x0 = t14;
                goto L_217D834;
            }
            UnityEngine.UI.Image.set_sprite(x20, t14); // tail call
            return;
            L_217D834:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217D200 Offset: 0x217D200
        private void RefreshSectorNameLabel()
        {
            if ((*(0x3B0C122) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_217D23C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C122) = 1;
            L_217D23C:
            if (this.Button == 0) goto L_217D45C;
            if (MEM8(this.Button + 0xD0) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x23 = 0x3b07000;
                goto L_217D35C;
            }
            if (this.Sector == 0) goto L_217D45C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.Sector + 0x110);
                x21 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x23 = 0x3b07000;
                goto L_217D27C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.Sector + 0x110);
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x23 = 0x3b07000;
            L_217D27C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_217D35C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.NameLabel;
                goto L_217D2A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.NameLabel;
            L_217D2A4:
            if (MEM8(x23 + 0xB16) != 0) goto L_217D2C0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_217D2C0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_217D2D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_217D2D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217D45C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_217D45C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) == 0) goto L_217D45C;
            if (x20 == 0) goto L_217D45C;
            t2 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (this.Sector == 0) {
                x0 = t2;
                goto L_217D45C;
            }
            if (MEM64(this.Sector + 0x110) == 0) {
                x0 = t2;
                goto L_217D45C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Sector;
                x21 = MEM64(MEM64(this.Sector + 0x110) + 0x70);
                goto L_217D334;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Sector;
            x21 = MEM64(MEM64(this.Sector + 0x110) + 0x70);
            L_217D334:
            t3 = UnityEngine.Object.op_Equality(x21, x20);
            if (this.NameLabel == 0) {
                x0 = t3;
                goto L_217D45C;
            }
            if ((t3 & 1) == 0) {
                x8 = this.NameLabel;
                goto L_217D454;
            }
            x0 = this.NameLabel;
            x1 = 1;
            goto L_217D3E8;
            L_217D35C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.NameLabel;
                goto L_217D370;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.NameLabel;
            L_217D370:
            if (MEM8(x23 + 0xB16) != 0) goto L_217D38C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x23 + 0xB16) = 1;
            L_217D38C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_217D3A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_217D3A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217D45C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_217D45C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) == 0) goto L_217D45C;
            if (x20 == 0) goto L_217D45C;
            t4 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x2A8))(x20, MEM64(MEM64(x20) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_217D45C;
            }
            x0 = this.NameLabel;
            L_217D3E4:
            x1 = 0;
            L_217D3E8:
            TMPro.TMP_Text.set_fontStyle(x0, x1);
            if (this.Button == 0) goto L_217D45C;
            if (MEM8(this.Button + 0xD0) == 0) goto L_217D410;
            return;
            L_217D410:
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_217D45C;
            }
            t5 = INDIRECT_CALL(MEM64(MEM64(this.NameLabel) + 0x298))(this.NameLabel, MEM64(MEM64(this.NameLabel) + 0x2A0), x2, x3, x4, x5, x6, x7);
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_217D45C;
            }
            goto MEM64(MEM64(this.NameLabel) + 0x2A8); // indirect jump / switch
            L_217D454:
            x0 = x8;
            goto L_217D3E4;
            L_217D45C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217D838 Offset: 0x217D838
        public void RefreshInteractable()
        {
            if ((*(0x3B0C123) & 1) != 0) {
                x0 = this;
                x20 = this;
                goto L_217D864;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Contains<Sector>()));
            *(0x3B0C123) = 1;
            L_217D864:
            if (this.universeMapUI == 0) goto L_217D8B0;
            if (MEM64(this.universeMapUI + 0x108) == 0) {
                x19 = this.Button;
                goto L_217D8A8;
            }
            t1 = System.Linq.Enumerable.Contains<object>(MEM64(this.universeMapUI + 0x108), this.Sector);
            if (this.Button == 0) {
                x0 = t1;
                goto L_217D8B0;
            }
            x0 = t1;
            x19 = this.Button;
            L_217D890:
            UnityEngine.UI.Selectable.set_interactable(x19, (x0 & 1)); // tail call
            return;
            L_217D8A8:
            if (x19 != 0) {
                x0 = 1;
                goto L_217D890;
            }
            x0 = 1;
            L_217D8B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217CE0C Offset: 0x217CE0C
        public void RefreshStatic()
        {
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.Reposition(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.RefreshNameLabel(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.RefreshAsteroidImage(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.RefreshPlanetImage(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.RefreshSectorImageScale(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.RefreshGasCloudImage(this);
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.RefreshSectorDisplayIconsStatic(this); // tail call
            return;
        }

        // RVA: 0x217D8B4 Offset: 0x217D8B4
        public void RefreshNameLabel()
        {
            if ((*(0x3B0C124) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_217D8E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C124) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_217D8E8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Sector;
                goto L_217D8FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Sector;
            L_217D8FC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x8 = this.NameLabel;
                goto L_217D938;
            }
            if (this.Sector == 0) {
                x0 = t1;
                goto L_217D95C;
            }
            if (this.NameLabel == 0) {
                x0 = t1;
                goto L_217D95C;
            }
            goto L_217D950;
            L_217D938:
            if (x8 == 0) goto L_217D95C;
            L_217D950:
            goto MEM64(MEM64(x8) + 0x558); // indirect jump / switch
            L_217D95C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217DC08 Offset: 0x217DC08
        private void RefreshSectorImageScale()
        {
            if (this.Image == 0) {
                x0 = this.Image;
                goto L_217DC44;
            }
            t1 = UnityEngine.Component.get_transform(this.Image);
            if (this.Sector == 0) {
                x0 = t1;
                goto L_217DC44;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_217DC44;
            }
            UnityEngine.Transform.set_localScale(t1, 0); // tail call
            return;
            L_217DC44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217DCC4 Offset: 0x217DCC4
        private void RefreshSectorDisplayIconsStatic()
        {
            if (this.SectorDisplayIcons == 0) {
                x0 = this.SectorDisplayIcons;
                goto L_217DCF4;
            }
            MEM64(this.SectorDisplayIcons + 0x58) = this.Sector;
            IL2CPP_WRITE_BARRIER((this.SectorDisplayIcons + 0x58), this.Sector);
            if (this.SectorDisplayIcons == 0) {
                x0 = this.SectorDisplayIcons;
                goto L_217DCF4;
            }
            Pixelfactor.IP.UI.SectorDisplayIcons.Refresh(this.SectorDisplayIcons); // tail call
            return;
            L_217DCF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217DCF8 Offset: 0x217DCF8
        private void OnButtonClick()
        {
            if ((*(0x3B0C125) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_217DD2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C125) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_217DD2C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.universeMapUI;
                goto L_217DD40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.universeMapUI;
            L_217DD40:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_217DD74;
            if (this.universeMapUI == 0) {
                x0 = this.universeMapUI;
                goto L_217DD80;
            }
            if (MEM8(this.universeMapUI + 0x158) == 0) goto L_217DD74;
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.TrySelect(this.universeMapUI, this); // tail call
            return;
            L_217DD74:
            return;
            L_217DD80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217D9C8 Offset: 0x217D9C8
        private void RefreshPlanetImage()
        {
            if ((*(0x3B0C126) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_217DA34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Unit, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.<>c.<RefreshPlanetImage>b__50_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.<>c));
            *(0x3B0C126) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_217DA34:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.Sector;
                goto L_217DA48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.Sector;
            L_217DA48:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_217DA74;
            if (this.Sector == 0) {
                x0 = t1;
                goto L_217DC04;
            }
            x20 = (MEM8(this.Sector + 0x118) != 0 ? 1 : 0);
            goto L_217DA78;
            L_217DA74:
            x20 = 0;
            L_217DA78:
            if (this.PlanetImage == 0) {
                x0 = this.PlanetImage;
                goto L_217DC04;
            }
            t2 = UnityEngine.Component.get_gameObject(this.PlanetImage);
            if (t2 == 0) {
                x0 = t2;
                goto L_217DC04;
            }
            UnityEngine.GameObject.SetActive(t2, x20);
            if (x20 == 0) goto L_217DBF0;
            if (this.Sector == 0) {
                x0 = this.Sector;
                goto L_217DC04;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(this.Sector, 0x100);
            if (t3 == 0) goto L_217DBF0;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.<>c);
                x20 = t3;
                x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.<>c));
                goto L_217DAD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.<>c);
            x20 = t3;
            x24 = &slot(typeof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.<>c));
            L_217DAD4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_217DB3C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Unit, bool>));
                goto L_217DAF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x21 = &slot(typeof(System.Func<Unit, bool>));
            L_217DAF8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_217DC04;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.<>c.<RefreshPlanetImage>b__50_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_217DB3C:
            t4 = System.Linq.Enumerable.FirstOrDefault<object>(x20, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t4;
                goto L_217DB6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t4;
            L_217DB6C:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_217DBF0;
            if (x20 == 0) {
                x0 = t5;
                goto L_217DC04;
            }
            if (MEM64(x20 + 0xE0) == 0) {
                x0 = t5;
                goto L_217DC04;
            }
            if (MEM64(MEM64(x20 + 0xE0) + 0xF0) == 0) {
                x0 = t5;
                goto L_217DC04;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x20 + 0xE0) + 0xF0) + 0x18);
                goto L_217DBA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(MEM64(x20 + 0xE0) + 0xF0) + 0x18);
            L_217DBA8:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_217DBF0;
            if (MEM64(x20 + 0xE0) == 0) {
                x0 = t6;
                goto L_217DC04;
            }
            if (MEM64(MEM64(x20 + 0xE0) + 0xF0) == 0) {
                x0 = t6;
                goto L_217DC04;
            }
            if (this.PlanetImage == 0) {
                x0 = this.PlanetImage;
                goto L_217DC04;
            }
            UnityEngine.UI.Image.set_sprite(this.PlanetImage, MEM64(MEM64(MEM64(x20 + 0xE0) + 0xF0) + 0x18)); // tail call
            return;
            L_217DBF0:
            return;
            L_217DC04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217DC48 Offset: 0x217DC48
        private void RefreshGasCloudImage()
        {
            local_8 = 0;
            local_10 = x20;
            local_0 = 0;
            t1 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.ShouldShowGasCloudImage(this, sp);
            if (this.GasCloudImage == 0) {
                x0 = t1;
                goto L_217DCC0;
            }
            t2 = UnityEngine.Component.get_gameObject(this.GasCloudImage);
            if (t2 == 0) {
                x0 = t2;
                goto L_217DCC0;
            }
            UnityEngine.GameObject.SetActive(t2, (t1 & 1));
            if ((t1 & 1) == 0) goto L_217DCB0;
            if (this.GasCloudImage == 0) {
                x0 = this.GasCloudImage;
                goto L_217DCC0;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.GasCloudImage) + 0x2A8))(this.GasCloudImage, MEM64(MEM64(this.GasCloudImage) + 0x2B0), x2, x3, x4, x5, x6, x7);
            L_217DCB0:
            return;
            L_217DCC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217DDD4 Offset: 0x217DDD4
        private bool ShouldShowGasCloudImage(out Color color)
        {
            if ((*(0x3B0C127) & 1) != 0) {
                x1 = color;
                x19 = color;
                x20 = this;
                goto L_217DE2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitGasCloud>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C127) = 1;
            L_217DE2C:
            local_8 = 0;
            MEM64(color) = ?;
            t1 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.ShouldShowAsteroidImage(this, (sp + 8));
            if ((t1 & 1) != 0) goto L_217DF14;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = this.Sector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_217DE64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = this.Sector;
            x22 = &slot(typeof(UnityEngine.Object));
            L_217DE64:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_217DF14;
            if (this.Sector == 0) {
                x0 = this.Sector;
                goto L_217DF28;
            }
            if (MEM8(this.Sector + 0x119) == 0) goto L_217DF14;
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(this.Sector, 0x400);
            if (t3 == 0) {
                x0 = t3;
                goto L_217DF18;
            }
            if (MEM32(t3 + 0x20) < 1) goto L_217DF14;
            t4 = System.Linq.Enumerable.First<object>(t3);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t4;
                goto L_217DECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t4;
            L_217DECC:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_217DF14;
            if (x20 == 0) {
                x0 = t5;
                goto L_217DF28;
            }
            t6 = UnityEngine.Component.GetComponent<object>(x20);
            if (t6 == 0) {
                x0 = t6;
                goto L_217DF28;
            }
            if (MEM64(t6 + 0x18) == 0) {
                x0 = t6;
                goto L_217DF28;
            }
            MEM64(color) = MEM64(MEM64(t6 + 0x18) + 0x28);
            x0 = 1;
            goto L_217DF18;
            L_217DF14:
            x0 = 0;
            L_217DF18:
            return x0;
            L_217DF28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217D960 Offset: 0x217D960
        private void RefreshAsteroidImage()
        {
            local_8 = 0;
            t1 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.ShouldShowAsteroidImage(this, (sp + 8));
            if (this.AsteroidIconImage == 0) {
                x0 = t1;
                goto L_217D9C4;
            }
            t2 = UnityEngine.Component.get_gameObject(this.AsteroidIconImage);
            if (t2 == 0) {
                x0 = t2;
                goto L_217D9C4;
            }
            UnityEngine.GameObject.SetActive(t2, (t1 & 1));
            if ((t1 & 1) == 0) goto L_217D9B8;
            if (this.AsteroidIconImage == 0) {
                x0 = this.AsteroidIconImage;
                goto L_217D9C4;
            }
            UnityEngine.UI.Image.set_sprite(this.AsteroidIconImage, 0);
            L_217D9B8:
            return;
            L_217D9C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217DF2C Offset: 0x217DF2C
        private bool ShouldShowAsteroidImage(out Sprite sprite)
        {
            if ((*(0x3B0C128) & 1) != 0) {
                x19 = sprite;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_217DF8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<AsteroidCluster>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C128) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_217DF8C:
            MEM64(sprite) = 0;
            IL2CPP_WRITE_BARRIER(sprite, 0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.Sector;
                goto L_217DFB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.Sector;
            L_217DFB0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_217E068;
            if (this.Sector == 0) {
                x0 = this.Sector;
                goto L_217E07C;
            }
            if (MEM8(this.Sector + 0x11A) == 0) goto L_217E068;
            t2 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(this.Sector, 0x200);
            if (t2 == 0) {
                x0 = t2;
                goto L_217E06C;
            }
            if (MEM32(t2 + 0x20) < 1) goto L_217E068;
            t3 = System.Linq.Enumerable.First<object>(t2);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t3;
                goto L_217E018;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t3;
            L_217E018:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_217E068;
            if (x20 == 0) {
                x0 = t4;
                goto L_217E07C;
            }
            t5 = UnityEngine.Component.GetComponent<object>(x20);
            if (t5 == 0) {
                x0 = t5;
                goto L_217E07C;
            }
            if (MEM64(t5 + 0x20) == 0) {
                x0 = t5;
                goto L_217E07C;
            }
            MEM64(sprite) = MEM64(MEM64(t5 + 0x20) + 0x28);
            IL2CPP_WRITE_BARRIER(sprite, MEM64(MEM64(t5 + 0x20) + 0x28));
            x0 = 1;
            goto L_217E06C;
            L_217E068:
            x0 = 0;
            L_217E06C:
            return x0;
            L_217E07C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217D0C4 Offset: 0x217D0C4
        private void RefreshSectorControlImage()
        {
            if ((*(0x3B0C129) & 1) != 0) {
                x19 = this;
                goto L_217D0F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C129) = 1;
            L_217D0F8:
            if (this.SectorControlImage == 0) {
                x0 = this.SectorControlImage;
                goto L_217D1FC;
            }
            t1 = UnityEngine.Component.get_gameObject(this.SectorControlImage);
            if (this.Sector == 0) {
                x0 = t1;
                goto L_217D1FC;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = MEM64(this.Sector + 0x110);
                goto L_217D130;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = MEM64(this.Sector + 0x110);
            L_217D130:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if (x20 == 0) {
                x0 = t2;
                goto L_217D1FC;
            }
            UnityEngine.GameObject.SetActive(x20, (t2 & 1));
            if (this.SectorControlImage == 0) {
                x0 = this.SectorControlImage;
                goto L_217D1FC;
            }
            t3 = UnityEngine.Component.get_gameObject(this.SectorControlImage);
            if (t3 == 0) {
                x0 = t3;
                goto L_217D1FC;
            }
            t4 = UnityEngine.GameObject.get_activeSelf(t3);
            if ((t4 & 1) == 0) goto L_217D1E8;
            t5 = Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapItemUI.GetSectorControlImageColor(this);
            if (this.SectorControlImage == 0) {
                x0 = t5;
                goto L_217D1FC;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.SectorControlImage) + 0x298))(this.SectorControlImage, MEM64(MEM64(this.SectorControlImage) + 0x2A0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.ColorExtensions.WithAlpha(0, x1);
            goto MEM64(MEM64(this.SectorControlImage) + 0x2A8); // indirect jump / switch
            L_217D1E8:
            return;
            L_217D1FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217E080 Offset: 0x217E080
        public Color GetSectorControlImageColor()
        {
            if ((*(0x3B0C12A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_217E0C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C12A) = 1;
            L_217E0C8:
            if (this.Sector == 0) goto L_217E23C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.Sector + 0x110);
                goto L_217E0EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.Sector + 0x110);
            L_217E0EC:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_217E174;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_217E118;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_217E118:
            if (*(0x3B07B16) != 0) goto L_217E138;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_217E138:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_217E14C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_217E14C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_217E23C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_217E23C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) == 0) goto L_217E23C;
            goto L_217E22C;
            L_217E174:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_217E18C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_217E18C:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_217E1AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_217E1AC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_217E1C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_217E1C0:
            if (MEM64(x19 + 0x88) == 0) goto L_217E23C;
            if (MEM8(x22 + 0x7FB) != 0) {
                x19 = MEM64(MEM64(x19 + 0x88) + 0x110);
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_217E1F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x20);
            x19 = MEM64(MEM64(x19 + 0x88) + 0x110);
            x21 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_217E1F0:
            if (MEM32(x0 + 0xE0) != 0) goto L_217E200;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_217E200:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_217E23C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x21 == 0) {
                x0 = t2;
                goto L_217E23C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(x21, x19, t2);
            x0 = t3;
            L_217E22C:
            return x0;
            L_217E23C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217D028 Offset: 0x217D028
        public void RefreshSectorImageColor()
        {
            if ((*(0x3B0C12B) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_217D05C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C12B) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_217D05C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Image;
                goto L_217D070;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Image;
            L_217D070:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_217D0B4;
            if (this.universeMapUI == 0) {
                x0 = this.universeMapUI;
                goto L_217D0C0;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.GetSectorColor(this.universeMapUI, this.Sector);
            if (this.Image == 0) {
                x0 = this.Image;
                goto L_217D0C0;
            }
            goto MEM64(MEM64(this.Image) + 0x2A8); // indirect jump / switch
            L_217D0B4:
            return;
            L_217D0C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217CF04 Offset: 0x217CF04
        public bool get_IsSelected()
        {
            if ((*(0x3B0C12C) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_217CF30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C12C) = 1;
            L_217CF30:
            if (this.universeMapUI == 0) goto L_217CF6C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.universeMapUI + 0x168);
                goto L_217CF54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.universeMapUI + 0x168);
            L_217CF54:
            return UnityEngine.Object.op_Equality(this, x20); // tail call
            L_217CF6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x217E270 Offset: 0x217E270
        public void .ctor()
        {
            this.SelectedImageNearScaleFactor = *(0x2B45388);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
