// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 308
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class UnitContextButton : MonoBehaviour
    {
        // ---- Fields ----
        public bool ShowRenderSpriteInIconImage; // 0x18
        public Image UnitIconImage; // 0x20
        public Image CargoIconImage; // 0x28
        public bool HideWhenNoUnit; // 0x30
        public Button Button; // 0x38
        public Unit Unit; // 0x40
        public bool Interactable; // 0x48
        private TextMeshProUGUI label; // 0x50
        public bool ShortName; // 0x58
        public bool HandleClick; // 0x59

        // ---- Methods ----

        // RVA: 0x2153C44 Offset: 0x2153C44
        private void Awake()
        {
            if ((*(0x3B0BF9F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2153C94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<TextMeshProUGUI>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.UnitContextButton.ButtonClick()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0BF9F) = 1;
            L_2153C94:
            if (this.Button == 0) goto L_2153D68;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction));
            if (x0 == 0) goto L_2153D68;
            UnityEngine.Events.UnityAction.ctor(x0, this, methodof(Pixelfactor.IP.UI.UnitContextButton.ButtonClick()));
            if (MEM64(this.Button + 0xF8) == 0) goto L_2153D68;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(this.Button + 0xF8), x0);
            if (this.Button == 0) {
                x0 = this.Button;
                goto L_2153D68;
            }
            t1 = UnityEngine.Component.GetComponentInChildren<object>(this.Button);
            this.label = t1;
            IL2CPP_WRITE_BARRIER((this + 0x50), t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64((this + 0x50) - 0x28);
                goto L_2153D2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64((this + 0x50) - 0x28);
            L_2153D2C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2153D5C;
            if (this.CargoIconImage == 0) {
                x0 = this.CargoIconImage;
                goto L_2153D68;
            }
            UnityEngine.Behaviour.set_enabled(this.CargoIconImage, 0); // tail call
            return;
            L_2153D5C:
            return;
            L_2153D68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2153D6C Offset: 0x2153D6C
        private void Start()
        {
        }

        // RVA: 0x215426C Offset: 0x215426C
        private void Update()
        {
            if ((*(0x3B0BFA0) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21542A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFA0) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21542A0:
            Pixelfactor.IP.UI.UnitContextButton.RefreshIsInteractable(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_21542BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Unit;
            L_21542BC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21542E0;
            Pixelfactor.IP.UI.UnitContextButton.RefreshLabelColor(this); // tail call
            return;
            L_21542E0:
            return;
        }

        // RVA: 0x21543A0 Offset: 0x21543A0
        private void RefreshLabelColor()
        {
            if ((*(0x3B0BFA1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21543E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFA1) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21543E4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.label;
                goto L_21543F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.label;
            L_21543F8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21544A0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.label;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2154428;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.label;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2154428:
            if (*(0x3B067FB) != 0) goto L_2154448;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2154448:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_215445C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_215445C:
            if (this.Unit == 0) goto L_21544B0;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21544B0;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColorForPlayerTarget(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(this.Unit + 0xA8));
            if (x20 == 0) {
                x0 = t2;
                goto L_21544B0;
            }
            goto MEM64(MEM64(x20) + 0x2A8); // indirect jump / switch
            L_21544A0:
            return;
            L_21544B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21542EC Offset: 0x21542EC
        public void RefreshIsInteractable()
        {
            if ((*(0x3B0BFA2) & 1) != 0) {
                x19 = this;
                goto L_2154318;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0BFA2) = 1;
            L_2154318:
            if (this.Button == 0) {
                x0 = this.Button;
                goto L_215439C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.Button);
            if (t1 == 0) {
                x0 = t1;
                goto L_215439C;
            }
            t2 = UnityEngine.GameObject.get_activeSelf(t1);
            if ((t2 & 1) == 0) goto L_2154388;
            if (this.Interactable == 0) {
                x20 = this.Button;
                goto L_2154394;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x19 = this.Unit;
                x20 = this.Button;
                goto L_2154360;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x19 = this.Unit;
            x20 = this.Button;
            L_2154360:
            t3 = Pixelfactor.IP.Engine.WorldHelper.CanShowUnitContext(x19);
            if (x20 == 0) {
                x0 = t3;
                goto L_215439C;
            }
            x0 = t3;
            L_2154370:
            UnityEngine.UI.Selectable.set_interactable(x20, (x0 & 1)); // tail call
            return;
            L_2154388:
            return;
            L_2154394:
            if (x20 != 0) {
                x0 = 0;
                goto L_2154370;
            }
            x0 = 0;
            L_215439C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2153D70 Offset: 0x2153D70
        public void Refresh()
        {
            if ((*(0x3B0BFA3) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2153DF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Missing button" /* string literal */);
            *(0x3B0BFA3) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2153DF4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.Button;
                goto L_2153E08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.Button;
            L_2153E08:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_2153E5C;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Missing button" /* string literal */);
                goto L_2153E3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Missing button" /* string literal */);
            L_2153E3C:
            UnityEngine.Debug.LogError(MEM64(x20), this); // tail call
            return;
            L_2153E5C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.CargoIconImage;
                goto L_2153E70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.CargoIconImage;
            L_2153E70:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2153FB4;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.CargoIconImage;
                x21 = this.Unit;
                goto L_2153E9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.CargoIconImage;
            x21 = this.Unit;
            L_2153E9C:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2153F4C;
            }
            if (this.Unit == 0) {
                x0 = t3;
                goto L_2154268;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(this.Unit + 0x80);
                goto L_2153ECC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(this.Unit + 0x80);
            L_2153ECC:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2153F4C;
            }
            if (this.Unit == 0) {
                x0 = t4;
                goto L_2154268;
            }
            if (MEM64(this.Unit + 0x80) == 0) {
                x0 = t4;
                goto L_2154268;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this.Unit + 0x80) + 0x18);
                goto L_2153F04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(this.Unit + 0x80) + 0x18);
            L_2153F04:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2153F4C;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.UnitIconImage;
                goto L_2153F2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.UnitIconImage;
            L_2153F2C:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_2153F4C;
            }
            if (x20 != 0) {
                x8 = this.ShowRenderSpriteInIconImage;
                goto L_2153F54;
            }
            x0 = t6;
            goto L_2154268;
            L_2153F4C:
            if (x20 == 0) goto L_2154268;
            x8 = 0;
            L_2153F54:
            UnityEngine.Behaviour.set_enabled(x20, (x8 != 0 ? 1 : 0));
            if (this.CargoIconImage == 0) {
                x0 = this.CargoIconImage;
                goto L_2154268;
            }
            t7 = UnityEngine.Behaviour.get_enabled(this.CargoIconImage);
            if ((t7 & 1) == 0) goto L_2153FB4;
            if (this.Unit == 0) {
                x0 = t7;
                goto L_2154268;
            }
            if (MEM64(this.Unit + 0x80) == 0) {
                x0 = t7;
                goto L_2154268;
            }
            if (MEM64(MEM64(this.Unit + 0x80) + 0x18) == 0) {
                x0 = MEM64(MEM64(this.Unit + 0x80) + 0x18);
                goto L_2154268;
            }
            t8 = Pixelfactor.IP.Engine.CargoClass.GetCargoSpriteOrDefault(MEM64(MEM64(this.Unit + 0x80) + 0x18));
            if (this.CargoIconImage == 0) {
                x0 = t8;
                goto L_2154268;
            }
            UnityEngine.UI.Image.set_sprite(this.CargoIconImage, t8);
            L_2153FB4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_2153FC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.Unit;
            L_2153FC8:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) goto L_215417C;
            if (this.Unit == 0) {
                x0 = t9;
                goto L_2154268;
            }
            if (MEM8(this.Unit + 0x30) == 0) goto L_215417C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_2154004;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x20 = this.Unit;
            L_2154004:
            t10 = Pixelfactor.IP.Engine.WorldHelper.CanShowUnitContext(x20);
            if ((t10 & 1) == 0) goto L_215417C;
            if (this.Button == 0) {
                x0 = this.Button;
                goto L_2154268;
            }
            t11 = UnityEngine.Component.get_gameObject(this.Button);
            if (t11 == 0) {
                x0 = t11;
                goto L_2154268;
            }
            UnityEngine.GameObject.SetActive(t11, 1);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.label;
                goto L_2154048;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.label;
            L_2154048:
            t12 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t12 & 1) == 0) goto L_2154120;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.label;
                x21 = this.Unit;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_215407C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.label;
            x21 = this.Unit;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_215407C:
            if (*(0x3B067FB) != 0) goto L_215409C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_215409C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_21540B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_21540B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2154268;
            }
            t13 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x22 = t13;
                x24 = this.ShortName;
                goto L_21540E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x22 = t13;
            x24 = this.ShortName;
            L_21540E8:
            t14 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyNameForFaction(x21, x22, (x24 != 0 ? 1 : 0), 0);
            if (x20 == 0) {
                x0 = t14;
                goto L_2154268;
            }
            t15 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x558))(x20, t14, MEM64(MEM64(x20) + 0x560), x3, x4, x5, x6, x7);
            L_2154120:
            Pixelfactor.IP.UI.UnitContextButton.RefreshLabelColor(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.UnitIconImage;
                goto L_215413C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.UnitIconImage;
            L_215413C:
            t16 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t16 & 1) == 0) goto L_2154250;
            if (this.Unit == 0) {
                x0 = t16;
                goto L_2154268;
            }
            if (MEM64(this.Unit + 0xE0) == 0) {
                x0 = MEM64(this.Unit + 0xE0);
                goto L_2154268;
            }
            if (this.ShowRenderSpriteInIconImage == 0) {
                x0 = MEM64(this.Unit + 0xE0);
                x1 = 0;
                x20 = this.UnitIconImage;
                goto L_2154238;
            }
            t17 = Pixelfactor.IP.Engine.UnitClass.GetRenderSprite(MEM64(this.Unit + 0xE0));
            if (this.UnitIconImage != 0) {
                x0 = t17;
                x20 = this.UnitIconImage;
                goto L_2154240;
            }
            x0 = t17;
            goto L_2154268;
            L_215417C:
            if (this.HideWhenNoUnit == 0) goto L_21541A8;
            if (this.Button == 0) {
                x0 = this.Button;
                goto L_2154268;
            }
            t18 = UnityEngine.Component.get_gameObject(this.Button);
            if (t18 == 0) {
                x0 = t18;
                goto L_2154268;
            }
            UnityEngine.GameObject.SetActive(t18, 0);
            goto L_2154250;
            L_21541A8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.UnitIconImage;
                goto L_21541BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.UnitIconImage;
            L_21541BC:
            t19 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t19 & 1) == 0) goto L_2154250;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = this.UnitIconImage;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21541EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = this.UnitIconImage;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21541EC:
            if (*(0x3B07B16) != 0) goto L_215420C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_215420C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2154220;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2154220:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2154268;
            if (x20 == 0) goto L_2154268;
            x1 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x90);
            goto L_2154244;
            L_2154238:
            t20 = Pixelfactor.IP.Engine.UnitClass.GetThumbnailIconSprite(x0);
            if (x20 == 0) {
                x0 = t20;
                goto L_2154268;
            }
            x0 = t20;
            L_2154240:
            x1 = x0;
            L_2154244:
            UnityEngine.UI.Image.set_sprite(x20, x1);
            L_2154250:
            Pixelfactor.IP.UI.UnitContextButton.RefreshIsInteractable(this); // tail call
            return;
            L_2154268:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21544B4 Offset: 0x21544B4
        public void SetUnit(Unit unit)
        {
            this.Unit = unit;
            IL2CPP_WRITE_BARRIER((this + 0x40), unit);
            Pixelfactor.IP.UI.UnitContextButton.Refresh(this); // tail call
            return;
        }

        // RVA: 0x21544D0 Offset: 0x21544D0
        private void ButtonClick()
        {
            if (this.HandleClick == 0) goto L_2154534;
            if (*(0x3B067FC) != 0) {
                x0 = this;
                x19 = this;
                goto L_2154504;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_2154504:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_2154540;
            Pixelfactor.IP.UI.ScreenNavigatorExtensions.ShowUnitContextMenuScreen(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x58), this.Unit); // tail call
            return;
            L_2154534:
            return;
            L_2154540:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2154544 Offset: 0x2154544
        public void .ctor()
        {
            this.HideWhenNoUnit = 1;
            this.Interactable = 1;
            this.ShortName = 0x101;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
