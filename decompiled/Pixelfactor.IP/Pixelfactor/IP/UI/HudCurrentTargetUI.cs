// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 139
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class HudCurrentTargetUI : HudTargetUIBase
    {
        // ---- Fields ----
        private StringBuilder additionalInfoStringBuilder; // 0x58
        public CloakImageComponent CloakImageComponent; // 0x60
        public GameObject CloakedObject; // 0x68
        public Graphic CornerImage; // 0x70
        public Vector3 IconOffset; // 0x78
        public float IconSpacing; // 0x84
        public GameObject InCombatObject; // 0x88
        public RectTransform RectTransform; // 0x90
        public float AlphaChangeRate; // 0x98
        public TextMeshProUGUI CurrentFleetText; // 0xA0
        public TextMeshProUGUI CurrentFleetOrderText; // 0xA8
        public Image IdleImage; // 0xB0
        private float currentAlpha; // 0xB8
        public WeaponsReadyIndicatorController WeaponsReadyIndicatorController; // 0xC0
        private double lastTimeUpdatedName; // 0xC8
        public TextMeshProUGUI AdditionalInfoText; // 0xD0
        private double nextUpdateAdditionalInfo; // 0xD8
        public int MaxDisplayedClaimingFactions; // 0xE0

        // ---- Methods ----

        // RVA: 0x1E70B64 Offset: 0x1E70B64
        protected override void awake()
        {
            this.currentAlpha = 0;
            Pixelfactor.IP.UI.HudCurrentTargetUI.UpdateColor(this);
            if (this.InCombatObject == 0) {
                x0 = this.InCombatObject;
                goto L_1E70BA0;
            }
            UnityEngine.GameObject.SetActive(this.InCombatObject, 0);
            if (this.CurrentFleetText == 0) {
                x0 = this.CurrentFleetText;
                goto L_1E70BA0;
            }
            UnityEngine.Behaviour.set_enabled(this.CurrentFleetText, 0); // tail call
            return;
            L_1E70BA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E70BB0 Offset: 0x1E70BB0
        private void OnEnable()
        {
            this.currentAlpha = 0;
        }

        // RVA: 0x1E70BA8 Offset: 0x1E70BA8
        private void SetTransparentAndUpdateColor()
        {
            this.currentAlpha = 0;
            Pixelfactor.IP.UI.HudCurrentTargetUI.UpdateColor(this); // tail call
            return;
        }

        // RVA: 0x1E70C98 Offset: 0x1E70C98
        private void OnDisable()
        {
            this.currentAlpha = 0;
            Pixelfactor.IP.UI.HudCurrentTargetUI.UpdateColor(this); // tail call
            return;
        }

        // RVA: 0x1E70CA0 Offset: 0x1E70CA0
        protected override void OnNewUnitSet()
        {
            this.currentAlpha = 0;
            Pixelfactor.IP.UI.HudCurrentTargetUI.UpdateColor(this);
            Pixelfactor.IP.UI.HudCurrentTargetUI.RefreshCurrentFleetName(this);
            Pixelfactor.IP.UI.HudCurrentTargetUI.RefreshAdditionalInfo(this);
            if (this.CloakImageComponent == 0) {
                x0 = this.CloakImageComponent;
                goto L_1E70CFC;
            }
            Pixelfactor.IP.UI.Components.CloakImageComponent.ClearState(this.CloakImageComponent);
            if (MEM64(this + 0x50) == 0) {
                x0 = MEM64(this + 0x50);
                goto L_1E70CFC;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_CloakComponent(MEM64(this + 0x50));
            if (this.CloakImageComponent == 0) {
                x0 = t1;
                goto L_1E70CFC;
            }
            MEM64(this.CloakImageComponent + 0x18) = t1;
            IL2CPP_WRITE_BARRIER((this.CloakImageComponent + 0x18), t1); // tail call
            return;
            L_1E70CFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E70D04 Offset: 0x1E70D04
        private void RefreshCurrentFleetName()
        {
            if ((*(0x3B0A483) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E70D60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A483) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E70D60:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x50);
                goto L_1E70D74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x50);
            L_1E70D74:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E70F48;
            if (MEM64(this + 0x50) == 0) {
                x0 = MEM64(this + 0x50);
                goto L_1E70FA4;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(MEM64(this + 0x50));
            if ((t2 & 1) == 0) goto L_1E70F48;
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = MEM64(this + 0x50);
                goto L_1E70DB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = MEM64(this + 0x50);
            L_1E70DB8:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(x20);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_1E70DDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_1E70DDC:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1E70F48;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
                goto L_1E70E08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            x23 = &slot(typeof(Pixelfactor.IP.UI.Screens.OrdersHelper));
            L_1E70E08:
            t5 = Pixelfactor.IP.UI.Screens.OrdersHelper.HasFleetGotStatusToDisplay(x20);
            if (this.CurrentFleetText == 0) {
                x0 = t5;
                goto L_1E70FA4;
            }
            UnityEngine.Behaviour.set_enabled(this.CurrentFleetText, 1);
            if (x20 == 0) goto L_1E70FA4;
            t6 = Pixelfactor.IP.Engine.Fleet.GetFriendlyName(x20, 1);
            if (this.CurrentFleetText == 0) {
                x0 = t6;
                goto L_1E70FA4;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(this.CurrentFleetText) + 0x558))(this.CurrentFleetText, t6, MEM64(MEM64(this.CurrentFleetText) + 0x560), x3, x4, x5, x6, x7);
            if (this.CurrentFleetOrderText == 0) {
                x0 = this.CurrentFleetOrderText;
                goto L_1E70FA4;
            }
            UnityEngine.Behaviour.set_enabled(this.CurrentFleetOrderText, (t5 & 1));
            if (this.IdleImage == 0) {
                x0 = this.IdleImage;
                goto L_1E70FA4;
            }
            UnityEngine.Behaviour.set_enabled(this.IdleImage, ((-t5) & 1));
            if (((-t5) & 1) != 0) goto L_1E70F94;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = this.CurrentFleetOrderText;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E70EB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = this.CurrentFleetOrderText;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E70EB0:
            if (*(0x3B067FB) != 0) goto L_1E70ED0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E70ED0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E70EE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E70EE4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E70FA4;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t8;
                goto L_1E70F10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t8;
            L_1E70F10:
            t9 = Pixelfactor.IP.UI.Screens.OrdersHelper.GetOrdersTextAndFleetStatus(x20, x21);
            if (x19 == 0) {
                x0 = t9;
                goto L_1E70FA4;
            }
            goto MEM64(MEM64(x19) + 0x558); // indirect jump / switch
            L_1E70F48:
            if (MEM64(x19 + 0xB0) == 0) {
                x0 = MEM64(x19 + 0xB0);
                goto L_1E70FA4;
            }
            UnityEngine.Behaviour.set_enabled(MEM64(x19 + 0xB0), 0);
            if (MEM64(x19 + 0xA8) == 0) goto L_1E70FA4;
            UnityEngine.Behaviour.set_enabled(MEM64(x19 + 0xA8), 0);
            if (MEM64(x19 + 0xA0) == 0) goto L_1E70FA4;
            UnityEngine.Behaviour.set_enabled(MEM64(x19 + 0xA0), 0); // tail call
            return;
            L_1E70F94:
            return;
            L_1E70FA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E7181C Offset: 0x1E7181C
        public override void Refresh()
        {
            if ((*(0x3B0A484) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E71860;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A484) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E71860:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1A8))(this, MEM64(MEM64(this) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E71880;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E71880:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1E718A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1E718A0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E718B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E718B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E71AC4;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E718E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E718E8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1E719F0;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1E7190C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1E7190C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1E71928;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1E71928:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E7193C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E7193C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E71AC4;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t4 == 0) {
                x0 = t4;
                goto L_1E71AC4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(t4 + 0x88);
                goto L_1E7196C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(t4 + 0x88);
            L_1E7196C:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1E719F0;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.WeaponsReadyIndicatorController;
                goto L_1E71994;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.WeaponsReadyIndicatorController;
            L_1E71994:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1E719B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1E719B0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1E719C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1E719C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E71AC4;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t6 == 0) {
                x0 = t6;
                goto L_1E71AC4;
            }
            if (x20 == 0) {
                x0 = t6;
                goto L_1E71AC4;
            }
            Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator.WeaponsReadyIndicatorController.Refresh(x20, MEM64(t6 + 0x88));
            L_1E719F0:
            if (MEM64(this + 0x40) == 0) goto L_1E71AC4;
            if (MEM64(MEM64(this + 0x40) + 0x58) == 0) goto L_1E71AC4;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this + 0x50);
                x21 = MEM64(MEM64(MEM64(this + 0x40) + 0x58) + 0x178);
                goto L_1E71A18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this + 0x50);
            x21 = MEM64(MEM64(MEM64(this + 0x40) + 0x58) + 0x178);
            L_1E71A18:
            t7 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t7 & 1) == 0) goto L_1E71A8C;
            if (MEM64(this + 0x50) == 0) {
                x0 = MEM64(this + 0x50);
                goto L_1E71AC4;
            }
            t8 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(MEM64(this + 0x50));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t8;
                goto L_1E71A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t8;
            L_1E71A54:
            t9 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t9 & 1) == 0) goto L_1E71A8C;
            if (MEM64(this + 0x50) == 0) {
                x0 = MEM64(this + 0x50);
                goto L_1E71AC4;
            }
            t10 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(MEM64(this + 0x50));
            if (t10 == 0) {
                x0 = t10;
                goto L_1E71AC4;
            }
            t11 = Pixelfactor.IP.Engine.NpcPilot.get_HasCombatTargetOrGroupInCombat(t10);
            x20 = t11;
            goto L_1E71A90;
            L_1E71A8C:
            x20 = 0;
            L_1E71A90:
            if (this.InCombatObject == 0) {
                x0 = this.InCombatObject;
                goto L_1E71AC4;
            }
            t12 = UnityEngine.GameObject.get_gameObject(this.InCombatObject);
            if (t12 == 0) {
                x0 = t12;
                goto L_1E71AC4;
            }
            UnityEngine.GameObject.SetActive(t12, (x20 & 1));
            Pixelfactor.IP.UI.HudCurrentTargetUI.UpdateColor(this); // tail call
            return;
            L_1E71AC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E70FA8 Offset: 0x1E70FA8
        private void RefreshAdditionalInfo()
        {
            if ((*(0x3B0A485) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0a000;
                goto L_1E710CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<ClaimingFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<ClaimingFaction, bool>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Take<ClaimingFaction>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenByDescending<ClaimingFaction, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ClaimingFaction, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ClaimingFaction, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ClaimingFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ClaimingFaction>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.HudCurrentTargetUI.<>c.<RefreshAdditionalInfo>b__25_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.HudCurrentTargetUI.<>c.<RefreshAdditionalInfo>b__25_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.HudCurrentTargetUI.<>c));
            IL2CPP_RUNTIME_CLASS_INIT(" {0}%" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Build" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Claim" /* string literal */);
            *(0x3B0A485) = 1;
            x20 = 0x3b0a000;
            L_1E710CC:
            if (this.additionalInfoStringBuilder == 0) {
                x0 = this.additionalInfoStringBuilder;
                goto L_1E716F0;
            }
            System.Text.StringBuilder.set_Length(this.additionalInfoStringBuilder, 0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this + 0x50);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1E710FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this + 0x50);
            x23 = &slot(typeof(UnityEngine.Object));
            L_1E710FC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E716BC;
            t2 = Pixelfactor.IP.UI.UnitConstructionControllerUI.ShouldShowUnderConstructionInfo(MEM64(this + 0x50), 1);
            if ((t2 & 1) == 0) goto L_1E711F0;
            t3 = Pixelfactor.IP.UnityRichTextHelper.InlineSprite("Build" /* string literal */);
            if (this.additionalInfoStringBuilder == 0) {
                x0 = t3;
                x20 = this.additionalInfoStringBuilder;
                goto L_1E716F0;
            }
            System.Text.StringBuilder.Append(this.additionalInfoStringBuilder, t3);
            if (this.additionalInfoStringBuilder == 0) {
                x0 = this.additionalInfoStringBuilder;
                x20 = this.additionalInfoStringBuilder;
                goto L_1E716F0;
            }
            t4 = System.Text.StringBuilder.Append(this.additionalInfoStringBuilder, " " /* string literal */);
            if (MEM64(this + 0x50) == 0) {
                x0 = t4;
                x20 = this.additionalInfoStringBuilder;
                goto L_1E716F0;
            }
            if (MEM64(MEM64(this + 0x50) + 0x88) == 0) {
                x0 = t4;
                x20 = this.additionalInfoStringBuilder;
                goto L_1E716F0;
            }
            local_c = ((MEM32(MEM64(MEM64(this + 0x50) + 0x88) + 0xA4) * 0x42c80000) == 0x7f800000 ? -0x80000000 : ((int)((MEM32(MEM64(MEM64(this + 0x50) + 0x88) + 0xA4) * 0x42c80000))));
            il2cpp_helper_0xB0EA88(typeof(int));
            if (this.additionalInfoStringBuilder == 0) {
                x20 = this.additionalInfoStringBuilder;
                goto L_1E716F0;
            }
            System.Text.StringBuilder.AppendFormat(this.additionalInfoStringBuilder, " {0}%" /* string literal */, x0);
            if (this.additionalInfoStringBuilder == 0) {
                x0 = this.additionalInfoStringBuilder;
                x20 = this.additionalInfoStringBuilder;
                goto L_1E716F0;
            }
            System.Text.StringBuilder.AppendLine(this.additionalInfoStringBuilder);
            L_1E711F0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E71208;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E71208:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1E71228;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1E71228:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E7123C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E7123C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1E716F0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28);
                goto L_1E716F0;
            }
            t5 = Pixelfactor.IP.Engine.Claiming.ClaimController.GetClaim(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x28), MEM64(this + 0x50));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t5;
                goto L_1E71274;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t5;
            L_1E71274:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1E716BC;
            if (x20 == 0) {
                x0 = t6;
                goto L_1E716F0;
            }
            t7 = System.Linq.Enumerable.Any<object>(MEM64(x20 + 0x18));
            if ((t7 & 1) == 0) goto L_1E716BC;
            if (MEM32(typeof(Pixelfactor.IP.UI.HudCurrentTargetUI.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.HudCurrentTargetUI.<>c);
                x20 = MEM64(x20 + 0x18);
                x24 = &slot(typeof(Pixelfactor.IP.UI.HudCurrentTargetUI.<>c));
                goto L_1E712C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.HudCurrentTargetUI.<>c));
            x0 = typeof(Pixelfactor.IP.UI.HudCurrentTargetUI.<>c);
            x20 = MEM64(x20 + 0x18);
            x24 = &slot(typeof(Pixelfactor.IP.UI.HudCurrentTargetUI.<>c));
            L_1E712C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1E7132C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ClaimingFaction, bool>));
                goto L_1E712E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x21 = &slot(typeof(System.Func<ClaimingFaction, bool>));
            L_1E712E8:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E716F0;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.HudCurrentTargetUI.<>c.<RefreshAdditionalInfo>b__25_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1E7132C:
            t8 = System.Linq.Enumerable.OrderBy<object, bool>(x20, x21);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = t8;
                x8 = MEM64(x24);
                goto L_1E71360;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = t8;
            x8 = MEM64(x24);
            L_1E71360:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_1E713CC;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ClaimingFaction, float>));
                goto L_1E71388;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<ClaimingFaction, float>));
            x8 = MEM64(x24);
            L_1E71388:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E716F0;
            System.Func<object, float>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.HudCurrentTargetUI.<>c.<RefreshAdditionalInfo>b__25_1()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x10), x0);
            x21 = x0;
            L_1E713CC:
            t9 = System.Linq.Enumerable.ThenByDescending<object, float>(x20, x21);
            t10 = System.Linq.Enumerable.Take<object>(t9, this.MaxDisplayedClaimingFactions);
            if (t10 == 0) {
                x0 = t10;
                goto L_1E716F0;
            }
            if (MEM16(MEM64(t10) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ClaimingFaction>);
                x20 = t10;
                goto L_1E71438;
            }
            x0 = t10;
            x1 = typeof(System.Collections.Generic.IEnumerable<ClaimingFaction>);
            x10 = (MEM64(MEM64(t10) + 0xB0) + 8);
            x20 = t10;
            x8 = MEM64(t10);
            x9 = MEM16(MEM64(t10) + 0x12A);
            L_1E71420:
            if (MEM64(x10 - 0x8) == x1) goto L_1E71448;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E71420;
            }
            L_1E71438:
            il2cpp_helper_0xB00148(x20);
            goto L_1E71454;
            L_1E71448:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E71454:
            t11 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t11 == 0) {
                x0 = t11;
                x20 = t11;
                goto L_1E71710;
            }
            x0 = t11;
            x20 = t11;
            x24 = 0x42c80000;
            x25 = 0x7f800000;
            x26 = -0x80000000;
            x27 = &slot("Claim" /* string literal */);
            x28 = &slot(typeof(System.Collections.IEnumerator));
            L_1E7148C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_1E714BC;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1E714A4:
            if (MEM64(x10 - 0x8) == x1) goto L_1E714CC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E714A4;
            }
            L_1E714BC:
            il2cpp_helper_0xB00148(x20);
            goto L_1E714D8;
            L_1E714CC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E714D8:
            t12 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_1E71650;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_1E71518;
            }
            x0 = t12;
            x1 = local_b0;
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1E71500:
            if (MEM64(x10 - 0x8) == x1) goto L_1E71528;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E71500;
            }
            L_1E71518:
            il2cpp_helper_0xB00148(x20);
            goto L_1E71534;
            L_1E71528:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E71534:
            t13 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t13 == 0) {
                x0 = t13;
                x21 = t13;
                goto L_1E716F4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t13;
                x22 = MEM64(t13 + 0x18);
                goto L_1E7155C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t13;
            x22 = MEM64(t13 + 0x18);
            L_1E7155C:
            t14 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_1E7148C;
            }
            t15 = Pixelfactor.IP.UnityRichTextHelper.InlineSprite(MEM64(x27));
            if (this.additionalInfoStringBuilder == 0) {
                x0 = t15;
                x1 = t15;
                goto L_1E716F8;
            }
            System.Text.StringBuilder.Append(this.additionalInfoStringBuilder, t15);
            if (this.additionalInfoStringBuilder == 0) {
                x0 = this.additionalInfoStringBuilder;
                goto L_1E716FC;
            }
            System.Text.StringBuilder.Append(this.additionalInfoStringBuilder, " " /* string literal */);
            if (MEM64(x21 + 0x18) == 0) {
                x0 = MEM64(x21 + 0x18);
                goto L_1E71700;
            }
            t16 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(x21 + 0x18));
            t17 = Pixelfactor.IP.UnityRichTextHelper.ColorFromOpinionOfLocal(t16, MEM64(x21 + 0x18));
            if (this.additionalInfoStringBuilder == 0) {
                x0 = t17;
                x1 = t17;
                goto L_1E71704;
            }
            System.Text.StringBuilder.Append(this.additionalInfoStringBuilder, t17);
            local_8 = ((MEM32(x21 + 0x10) * x24) == x25 ? x26 : ((int)((MEM32(x21 + 0x10) * x24))));
            il2cpp_helper_0xB0EA88(typeof(int));
            if (this.additionalInfoStringBuilder == 0) {
                x21 = this.additionalInfoStringBuilder;
                goto L_1E71708;
            }
            System.Text.StringBuilder.AppendFormat(this.additionalInfoStringBuilder, " {0}%" /* string literal */, x0);
            if (this.additionalInfoStringBuilder == 0) {
                x0 = this.additionalInfoStringBuilder;
                x21 = this.additionalInfoStringBuilder;
                goto L_1E7170C;
            }
            t18 = System.Text.StringBuilder.AppendLine(this.additionalInfoStringBuilder);
            x0 = t18;
            goto L_1E7148C;
            L_1E71650:
            x21 = 0;
            L_1E71654:
            if (x20 == 0) goto L_1E716B8;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1E71690;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1E71678:
            if (MEM64(x10 - 0x8) == x1) goto L_1E716A0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E71678;
            }
            L_1E71690:
            il2cpp_helper_0xB00148(x20);
            goto L_1E716AC;
            L_1E716A0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E716AC:
            t19 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1E716B8:
            if (x21 != 0) goto L_1E71714;
            L_1E716BC:
            if (this.AdditionalInfoText == 0) {
                x0 = this.AdditionalInfoText;
                goto L_1E716F0;
            }
            TMPro.TMP_Text.SetText(this.AdditionalInfoText, this.additionalInfoStringBuilder);
            return;
            L_1E716F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E716F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E716F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E716FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E71700:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E71704:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E71708:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E7170C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E71710:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E71714:
            il2cpp_helper_0xAF5570(x21);
            goto L_1E7176C;
            L_1E7176C:
            if (x1 != 1) {
                x22 = x0;
                goto L_1E71790;
            }
            t20 = __cxa_begin_catch(x0);
            t21 = __cxa_end_catch(t20);
            x0 = t21;
            x21 = MEM64(t20);
            goto L_1E71654;
            L_1E71790:
            if (x20 == 0) {
                x21 = 0;
                goto L_1E717F8;
            }
            x21 = 0;
            L_1E71798:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1E717D0;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1E717B8:
            if (MEM64(x10 - 0x8) == x1) goto L_1E717E0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1E717B8;
            }
            L_1E717D0:
            il2cpp_helper_0xB00148(x20);
            goto L_1E717EC;
            L_1E717E0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1E717EC:
            t22 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1E717F8:
            if (x21 != 0) goto L_1E71804;
            _Unwind_Resume(x22);
            L_1E71804:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x22 = x0;
                goto L_1E71798;
            }
            x22 = x0;
            goto L_1E717F8;
        }

        // RVA: 0x1E71AD4 Offset: 0x1E71AD4
        public override bool ShouldShowUnderConstructionInfo()
        {
            if (MEM64(this + 0x50) == 0) {
                x0 = MEM64(this + 0x50);
                goto L_1E71AEC;
            }
            return Pixelfactor.IP.Engine.Unit.get_IsUnderConstructionOrDismantling(MEM64(this + 0x50)); // tail call
            L_1E71AEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E70BB8 Offset: 0x1E70BB8
        private void UpdateColor()
        {
            if ((*(0x3B0A486) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1E70BEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A486) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1E70BEC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x50);
                goto L_1E70C00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x50);
            L_1E70C00:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E70C24;
            Pixelfactor.IP.UI.HudTargetUIBase.CalculateBracketsColor(this, MEM64(this + 0x50));
            goto L_1E70C3C;
            L_1E70C24:
            if (this.CornerImage == 0) {
                x0 = this.CornerImage;
                goto L_1E70C94;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.CornerImage) + 0x298))(this.CornerImage, MEM64(MEM64(this.CornerImage) + 0x2A0), x2, x3, x4, x5, x6, x7);
            L_1E70C3C:
            if (this.CornerImage == 0) {
                x0 = this.CornerImage;
                goto L_1E70C94;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.CornerImage) + 0x2A8))(this.CornerImage, MEM64(MEM64(this.CornerImage) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (this.CurrentFleetText == 0) {
                x0 = this.CurrentFleetText;
                goto L_1E70C94;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(this.CurrentFleetText) + 0x298))(this.CurrentFleetText, MEM64(MEM64(this.CurrentFleetText) + 0x2A0), x2, x3, x4, x5, x6, x7);
            if (this.CurrentFleetText == 0) {
                x0 = this.CurrentFleetText;
                goto L_1E70C94;
            }
            goto MEM64(MEM64(this.CurrentFleetText) + 0x2A8); // indirect jump / switch
            L_1E70C94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E71B18 Offset: 0x1E71B18
        protected override float GetDrawAlpha(Unit unit)
        {
            if (MEM64(this + 0x40) == 0) {
                x0 = this;
                x1 = unit;
                goto L_1E71B30;
            }
            return this;
            L_1E71B30:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x1E71AF0 Offset: 0x1E71AF0
        private Color GetWidgetColor(Unit unit)
        {
            return Pixelfactor.IP.UI.HudTargetUIBase.CalculateBracketsColor(this, unit); // tail call
        }

        // RVA: 0x1E71AF4 Offset: 0x1E71AF4
        private void SetCornerImageColor(Color c)
        {
            if (this.CornerImage == 0) {
                x0 = this.CornerImage;
                x1 = c;
                goto L_1E71B14;
            }
            goto MEM64(MEM64(this.CornerImage) + 0x2A8); // indirect jump / switch
            L_1E71B14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E71C34 Offset: 0x1E71C34
        public void Tick()
        {
            if ((*(0x3B0A487) & 1) != 0) {
                x19 = this;
                goto L_1E71C70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A487) = 1;
            L_1E71C70:
            if (this.currentAlpha >= 0) goto L_1E71C98;
            t1 = RealTime.get_deltaTime();
            this.currentAlpha = (this.currentAlpha + (this.AlphaChangeRate * t1));
            L_1E71C98:
            t2 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if (t2 <= (this.lastTimeUpdatedName + ?)) goto L_1E71CC8;
            Pixelfactor.IP.UI.HudCurrentTargetUI.RefreshCurrentFleetName(this);
            t3 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            this.lastTimeUpdatedName = t3;
            L_1E71CC8:
            t4 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if (t4 <= this.nextUpdateAdditionalInfo) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E71D04;
            }
            Pixelfactor.IP.UI.HudCurrentTargetUI.RefreshAdditionalInfo(this);
            t5 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            this.nextUpdateAdditionalInfo = (t5 + *(0x2B40280));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E71D04:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E71D14;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E71D14:
            if (*(0x3B067FB) != 0) goto L_1E71D34;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E71D34:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E71D48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E71D48:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1E71DC4;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t6;
                goto L_1E71D7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t6;
            L_1E71D7C:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_1E71DA8;
            if (x20 == 0) {
                x0 = t7;
                goto L_1E71DC4;
            }
            if (this.WeaponsReadyIndicatorController == 0) {
                x0 = this.WeaponsReadyIndicatorController;
                goto L_1E71DC4;
            }
            Pixelfactor.IP.UI.Screens.Hud.CurrentTargetUI.WeaponsReadyIndicator.WeaponsReadyIndicatorController.Refresh(this.WeaponsReadyIndicatorController, MEM64(x20 + 0x88));
            L_1E71DA8:
            if (this.CloakImageComponent == 0) {
                x0 = this.CloakImageComponent;
                goto L_1E71DC4;
            }
            Pixelfactor.IP.UI.Components.CloakImageComponent.Tick(this.CloakImageComponent); // tail call
            return;
            L_1E71DC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E71DC8 Offset: 0x1E71DC8
        public void .ctor()
        {
            if ((*(0x3B0A488) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Text.StringBuilder));
                goto L_1E71DFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            *(0x3B0A488) = 1;
            x21 = &slot(typeof(System.Text.StringBuilder));
            L_1E71DFC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E71E50;
            System.Text.StringBuilder.ctor(x0);
            this.additionalInfoStringBuilder = x0;
            IL2CPP_WRITE_BARRIER((this + 0x58), x0);
            this.IconSpacing = 0x42000000;
            this.AlphaChangeRate = 0x3f800000;
            this.MaxDisplayedClaimingFactions = 3;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1E71E50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
