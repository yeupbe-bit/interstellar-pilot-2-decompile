// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 60
// ============================================================================
namespace Pixelfactor.IP
{
    public class UnitConditionControllerUI : MonoBehaviour
    {
        // ---- Fields ----
        public bool RevertHullIconToRenderSprite; // 0x18
        public Color DamageShieldFlashColor; // 0x1C
        private bool flashHullEnabled; // 0x2C
        private float flashHullStartTime; // 0x30
        private bool[] flashShieldEnabled; // 0x38
        private float[] flashShieldStartTimes; // 0x40
        public Image HullWidget; // 0x48
        private Nullable<float> lastKnownHullPoints; // 0x50
        private Nullable<float>[] lastKnownShieldPoints; // 0x58
        private Nullable<bool> lastShieldsEnabled; // 0x60
        private Nullable<float> lastTotalShieldPoints; // 0x64
        protected Unit localUnit; // 0x70
        private bool localUnitHasShields; // 0x78
        public Transform ShieldBarBearingTransform; // 0x80
        public Image[] ShieldBarWidgets; // 0x88
        private Unit targetUnit; // 0x90
        public bool SetHullIconSprite; // 0x98
        public bool RefreshOnEnable; // 0x99
        public TimeMode TimeMode; // 0x9C

        // ---- Methods ----

        // RVA: 0x1D6F684 Offset: 0x1D6F684
        public float GetTime()
        {
            if (this.TimeMode != 1) goto L_1D6F694;
            return RealTime.get_time(); // tail call
            L_1D6F694:
            return UnityEngine.Time.get_time(); // tail call
        }

        // RVA: 0x1D6F69C Offset: 0x1D6F69C
        private void Awake()
        {
            Pixelfactor.IP.UnitConditionControllerUI.SetBearingBarActive(this);
            Pixelfactor.IP.UnitConditionControllerUI.SetShieldWidgetsEnabled(this, 0); // tail call
            return;
        }

        // RVA: 0x1D6F8A8 Offset: 0x1D6F8A8
        public void ClearLastKnownShipData()
        {
            this.lastKnownHullPoints = 0;
            this.lastShieldsEnabled = 0;
            this.lastTotalShieldPoints = 0;
            x0 = this;
            x8 = 0;
            L_1D6F8BC:
            if (this.lastKnownShieldPoints == 0) goto L_1D6F8EC;
            if (x8 >= MEM32(this.lastKnownShieldPoints + 0x18)) goto L_1D6F8F0;
            MEM64((this.lastKnownShieldPoints + x8) + 0x20) = 0;
            if ((x8 + 1) != 6) {
                x8 = (x8 + 1);
                goto L_1D6F8BC;
            }
            return;
            L_1D6F8EC:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_1D6F8F0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1D6F8F4 Offset: 0x1D6F8F4
        public DamageFlashSettings get_DamageFlashSettings()
        {
            if ((*(0x3B09D00) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1D6F924;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B09D00) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1D6F924:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1D6F934;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1D6F934:
            if (*(0x3B07B16) != 0) goto L_1D6F954;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1D6F954:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1D6F968;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1D6F968:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1D6F98C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1D6F98C;
            return MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xD8);
            L_1D6F98C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6F990 Offset: 0x1D6F990
        public Unit get_LocalUnit()
        {
            return this.localUnit;
        }

        // RVA: 0x1D6F998 Offset: 0x1D6F998
        public void set_LocalUnit(Unit value)
        {
            if ((*(0x3B09D01) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1D6F9E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D01) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1D6F9E4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x70);
                x22 = this.localUnit;
                goto L_1D6F9FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x70);
            x22 = this.localUnit;
            L_1D6F9FC:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1D6FAFC;
            this.localUnit = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            Pixelfactor.IP.UnitConditionControllerUI.ClearLastKnownShipData(this);
            x21 = 0;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1D6FA34:
            Pixelfactor.IP.UnitConditionControllerUI.StopFlashShield(this, x21);
            if ((x21 + 1) != 6) {
                x21 = (x21 + 1);
                goto L_1D6FA34;
            }
            this.flashHullEnabled = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.localUnit;
                goto L_1D6FA64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.localUnit;
            L_1D6FA64:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1D6FAFC;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1D6FCF4;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(x20)) + 0x1C8))(MEM64(x20), MEM64(MEM64(MEM64(x20)) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) goto L_1D6FAFC;
            if (MEM64(x20) == 0) {
                x0 = t3;
                goto L_1D6FCF4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20) + 0x88);
                goto L_1D6FAAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(x20) + 0x88);
            L_1D6FAAC:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1D6FB10;
            if (MEM64(x20) == 0) {
                x0 = t4;
                goto L_1D6FCF4;
            }
            if (MEM64(MEM64(x20) + 0x88) == 0) {
                x0 = t4;
                goto L_1D6FCF4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x20) + 0x88) + 0x158);
                goto L_1D6FAE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(MEM64(x20) + 0x88) + 0x158);
            L_1D6FAE4:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            x8 = (t5 & 1);
            goto L_1D6FB14;
            L_1D6FAFC:
            return;
            L_1D6FB10:
            x8 = 0;
            L_1D6FB14:
            this.localUnitHasShields = x8;
            Pixelfactor.IP.UnitConditionControllerUI.SetBearingBarActive(this);
            Pixelfactor.IP.UnitConditionControllerUI.SetShieldWidgetsEnabled(this, this.localUnitHasShields);
            if (this.localUnitHasShields == 0) goto L_1D6FB58;
            Pixelfactor.IP.UnitConditionControllerUI.UpdateLastKnownShieldPoints(this);
            x21 = 0;
            L_1D6FB40:
            Pixelfactor.IP.UnitConditionControllerUI.SetShieldWidgetColor(this, x21);
            if ((x21 + 1) != 6) {
                x21 = (x21 + 1);
                goto L_1D6FB40;
            }
            L_1D6FB58:
            Pixelfactor.IP.UnitConditionControllerUI.UpdateLastKnownHullPoints(this);
            if (this.SetHullIconSprite == 0) goto L_1D6FC0C;
            if (this.RevertHullIconToRenderSprite == 0) {
                x21 = this.HullWidget;
                goto L_1D6FBE0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.HullWidget;
                goto L_1D6FB84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.HullWidget;
            L_1D6FB84:
            if (*(0x3B067FB) != 0) goto L_1D6FBA4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1D6FBA4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1D6FBB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1D6FBB8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1D6FCF4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1D6FCF4;
            }
            t6 = Pixelfactor.IP.Engine.EngineResources.GetUnitThumbnailSpriteOrCargoClassSprite(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), MEM64(x20));
            if (x21 != 0) {
                x0 = t6;
                goto L_1D6FBFC;
            }
            x0 = t6;
            goto L_1D6FCF4;
            L_1D6FBE0:
            if (MEM64(x20) == 0) goto L_1D6FCF4;
            if (MEM64(MEM64(x20) + 0xE0) == 0) {
                x0 = MEM64(MEM64(x20) + 0xE0);
                goto L_1D6FCF4;
            }
            t7 = Pixelfactor.IP.Engine.UnitClass.GetThumbnailIconSprite(MEM64(MEM64(x20) + 0xE0));
            if (x21 == 0) {
                x0 = t7;
                goto L_1D6FCF4;
            }
            x0 = t7;
            L_1D6FBFC:
            UnityEngine.UI.Image.set_sprite(x21, x0);
            L_1D6FC0C:
            if (MEM64(x20) == 0) goto L_1D6FCF4;
            if (MEM64(MEM64(x20) + 0xE0) == 0) goto L_1D6FCF4;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(x20) + 0xE0) + 0x40);
                goto L_1D6FC30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(MEM64(x20) + 0xE0) + 0x40);
            L_1D6FC30:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                x8 = MEM64(x20);
                goto L_1D6FC84;
            }
            if (MEM64(x20) == 0) {
                x0 = t8;
                goto L_1D6FCF4;
            }
            if (MEM64(MEM64(x20) + 0xE0) == 0) {
                x0 = t8;
                goto L_1D6FCF4;
            }
            if (MEM64(MEM64(MEM64(x20) + 0xE0) + 0x40) == 0) {
                x0 = t8;
                goto L_1D6FCF4;
            }
            if (MEM8(MEM64(MEM64(MEM64(x20) + 0xE0) + 0x40) + 0x68) == 0) {
                x8 = MEM64(x20);
                goto L_1D6FC88;
            }
            if (this.HullWidget == 0) {
                x0 = this.HullWidget;
                goto L_1D6FCF4;
            }
            goto L_1D6FCC8;
            L_1D6FC84:
            if (x8 == 0) goto L_1D6FCF4;
            L_1D6FC88:
            if (MEM64(x8 + 0xE0) == 0) {
                x0 = MEM64(x8 + 0xE0);
                goto L_1D6FCF4;
            }
            t9 = Pixelfactor.IP.Engine.UnitClass.get_ApplyThumbnailHullColor(MEM64(x8 + 0xE0));
            if ((t9 & 1) != 0) goto L_1D6FCDC;
            if (this.RevertHullIconToRenderSprite == 0) goto L_1D6FCDC;
            if (this.HullWidget == 0) {
                x0 = this.HullWidget;
                goto L_1D6FCF4;
            }
            L_1D6FCC8:
            goto MEM64(MEM64(this.HullWidget) + 0x2A8); // indirect jump / switch
            L_1D6FCDC:
            Pixelfactor.IP.UnitConditionControllerUI.SetHullWidgetColor(this); // tail call
            return;
            L_1D6FCF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D70068 Offset: 0x1D70068
        public Unit get_TargetUnit()
        {
            return this.targetUnit;
        }

        // RVA: 0x1D70070 Offset: 0x1D70070
        public void set_TargetUnit(Unit value)
        {
            if ((*(0x3B09D02) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1D700AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D02) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1D700AC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0x90);
                x22 = this.targetUnit;
                goto L_1D700C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0x90);
            x22 = this.targetUnit;
            L_1D700C4:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1D700FC;
            this.targetUnit = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            Pixelfactor.IP.UnitConditionControllerUI.SetBearingBarActive(this); // tail call
            return;
            L_1D700FC:
            return;
        }

        // RVA: 0x1D7010C Offset: 0x1D7010C
        private bool get_TargetUnitHasShield()
        {
            if ((*(0x3B09D03) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1D70138;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D03) = 1;
            L_1D70138:
            if (this.localUnit == 0) goto L_1D701BC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.localUnit + 0x88);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D7015C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.localUnit + 0x88);
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D7015C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D701AC;
            if (this.localUnit == 0) {
                x0 = t1;
                goto L_1D701BC;
            }
            if (MEM64(this.localUnit + 0x88) == 0) {
                x0 = t1;
                goto L_1D701BC;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = MEM64(MEM64(this.localUnit + 0x88) + 0x158);
                goto L_1D70194;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = MEM64(MEM64(this.localUnit + 0x88) + 0x158);
            L_1D70194:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1D701AC:
            return 0;
            L_1D701BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6FD2C Offset: 0x1D6FD2C
        public void RefreshShieldWidgetsActive()
        {
            Pixelfactor.IP.UnitConditionControllerUI.SetBearingBarActive(this);
            Pixelfactor.IP.UnitConditionControllerUI.SetShieldWidgetsEnabled(this, this.localUnitHasShields); // tail call
            return;
        }

        // RVA: 0x1D6F7C8 Offset: 0x1D6F7C8
        private void SetShieldWidgetsEnabled(bool enabled)
        {
            if ((*(0x3B09D04) & 1) != 0) {
                x0 = this;
                x1 = enabled;
                x19 = this;
                x20 = enabled;
                goto L_1D6F800;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D04) = 1;
            L_1D6F800:
            x20 = (enabled & 1);
            x22 = &slot(typeof(UnityEngine.Object));
            x23 = 4;
            L_1D6F810:
            if (this.ShieldBarWidgets == 0) goto L_1D6F8A0;
            if ((x23 - 4) >= MEM32(this.ShieldBarWidgets + 0x18)) {
                x24 = (x23 - 4);
                goto L_1D6F880;
            }
            if ((x23 - 4) >= MEM32(this.ShieldBarWidgets + 0x18)) goto L_1D6F8A4;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(this.ShieldBarWidgets[x23]);
                x24 = (x23 - 4);
                goto L_1D6F844;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(this.ShieldBarWidgets[x23]);
            x24 = (x23 - 4);
            L_1D6F844:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1D6F880;
            }
            if (this.ShieldBarWidgets == 0) {
                x0 = t1;
                goto L_1D6F8A0;
            }
            if (x24 >= MEM32(this.ShieldBarWidgets + 0x18)) {
                x0 = t1;
                goto L_1D6F8A4;
            }
            if (MEM64(this.ShieldBarWidgets[x23]) == 0) {
                x0 = MEM64(this.ShieldBarWidgets[x23]);
                goto L_1D6F8A0;
            }
            UnityEngine.Behaviour.set_enabled(MEM64(this.ShieldBarWidgets[x23]), x20);
            L_1D6F880:
            if ((x23 + 1) != 10) {
                x23 = (x23 + 1);
                goto L_1D6F810;
            }
            return;
            L_1D6F8A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D6F8A4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1D701C0 Offset: 0x1D701C0
        private void Start()
        {
            return;
        }

        // RVA: 0x1D701C4 Offset: 0x1D701C4
        private void Update()
        {
            if (this.RefreshOnEnable == 0) goto L_1D701D8;
            goto MEM64(MEM64(this) + 0x178); // indirect jump / switch
            L_1D701D8:
            return;
        }

        // RVA: 0x1D701DC Offset: 0x1D701DC
        private void OnDisable()
        {
        }

        // RVA: 0x1D701E0 Offset: 0x1D701E0
        public void CleanupOnDisable()
        {
            Pixelfactor.IP.UnitConditionControllerUI.ClearLastKnownShipData(this);
            this.flashHullEnabled = 0;
            x19 = this;
            x20 = 0;
            L_1D701F8:
            Pixelfactor.IP.UnitConditionControllerUI.StopFlashShield(this, x20);
            if ((x20 + 1) != 6) {
                x20 = (x20 + 1);
                goto L_1D701F8;
            }
            return;
        }

        // RVA: 0x1D70224 Offset: 0x1D70224
        private void StopFlashShields()
        {
            x19 = this;
            x20 = 0;
            L_1D70234:
            Pixelfactor.IP.UnitConditionControllerUI.StopFlashShield(this, x20);
            if ((x20 + 1) != 6) {
                x20 = (x20 + 1);
                goto L_1D70234;
            }
            return;
        }

        // RVA: 0x1D70288 Offset: 0x1D70288
        public virtual void Tick()
        {
            if ((*(0x3B09D05) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1D70310;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<bool>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D05) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1D70310:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.localUnit;
                goto L_1D70324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.localUnit;
            L_1D70324:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D706BC;
            if (this.localUnit == 0) {
                x0 = this.localUnit;
                goto L_1D706D4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.localUnit) + 0x1C8))(this.localUnit, MEM64(MEM64(this.localUnit) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) goto L_1D706BC;
            if (this.localUnit == 0) {
                x0 = t2;
                goto L_1D706D4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this.localUnit + 0x88);
                goto L_1D7036C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this.localUnit + 0x88);
            L_1D7036C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1D703BC;
            if (this.localUnit == 0) {
                x0 = t3;
                goto L_1D706D4;
            }
            if (MEM64(this.localUnit + 0x88) == 0) {
                x0 = t3;
                goto L_1D706D4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.localUnit + 0x88) + 0x158);
                goto L_1D703A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(this.localUnit + 0x88) + 0x158);
            L_1D703A4:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            x8 = (t4 & 1);
            goto L_1D703C0;
            L_1D703BC:
            x8 = 0;
            L_1D703C0:
            this.localUnitHasShields = x8;
            Pixelfactor.IP.UnitConditionControllerUI.SetBearingBarActive(this);
            Pixelfactor.IP.UnitConditionControllerUI.SetShieldWidgetsEnabled(this, this.localUnitHasShields);
            if (this.localUnit == 0) goto L_1D706D4;
            if (MEM64(this.localUnit + 0xE0) == 0) {
                x0 = MEM64(this.localUnit + 0xE0);
                goto L_1D706D4;
            }
            t5 = Pixelfactor.IP.Engine.UnitClass.get_ApplyThumbnailHullColor(MEM64(this.localUnit + 0xE0));
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_1D703FC;
            }
            if (this.RevertHullIconToRenderSprite != 0) {
                x0 = t5;
                goto L_1D7048C;
            }
            x0 = t5;
            L_1D703FC:
            if (this.localUnit == 0) goto L_1D706D4;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this.localUnit + 0x90);
                goto L_1D70418;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this.localUnit + 0x90);
            L_1D70418:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1D7048C;
            }
            if (this.localUnit == 0) {
                x0 = t6;
                goto L_1D706D4;
            }
            if (MEM64(this.localUnit + 0x90) == 0) {
                x0 = t6;
                goto L_1D706D4;
            }
            if (MEM32(MEM64(this.localUnit + 0x90) + 0x38) != MEM32(this + 0x54)) {
                f0 = MEM32(MEM64(this.localUnit + 0x90) + 0x38);
                f1 = MEM32(this + 0x54);
                x8 = this.lastKnownHullPoints;
                goto L_1D70464;
            }
            if ((this.lastKnownHullPoints & 0xff) == 0) {
                f0 = MEM32(MEM64(this.localUnit + 0x90) + 0x38);
                f1 = MEM32(this + 0x54);
                x8 = this.lastKnownHullPoints;
                goto L_1D70464;
            }
            if (this.flashHullEnabled != 0) goto L_1D70484;
            x0 = t6;
            goto L_1D7048C;
            L_1D70464:
            if (f0 >= 0) goto L_1D7047C;
            if ((x8 & 0xff) == 0) goto L_1D7047C;
            Pixelfactor.IP.UnitConditionControllerUI.StartFlashHull(this);
            L_1D7047C:
            Pixelfactor.IP.UnitConditionControllerUI.UpdateLastKnownHullPoints(this);
            L_1D70484:
            Pixelfactor.IP.UnitConditionControllerUI.SetHullWidgetColor(this);
            L_1D7048C:
            if (this.flashHullEnabled == 0) goto L_1D704DC;
            if (this.TimeMode != 1) goto L_1D704A8;
            t7 = RealTime.get_time();
            f0 = t7;
            goto L_1D704B0;
            L_1D704A8:
            t8 = UnityEngine.Time.get_time();
            f0 = t8;
            L_1D704B0:
            t9 = Pixelfactor.IP.UnitConditionControllerUI.get_DamageFlashSettings(x0);
            if (t9 == 0) {
                x0 = t9;
                goto L_1D706D4;
            }
            if ((f0 - this.flashHullStartTime) <= MEM32(t9 + 0x18)) {
                x0 = t9;
                goto L_1D704DC;
            }
            this.flashHullEnabled = 0;
            Pixelfactor.IP.UnitConditionControllerUI.SetHullWidgetColor(this);
            L_1D704DC:
            if (this.localUnit == 0) goto L_1D706D4;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this.localUnit + 0x88);
                goto L_1D704F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this.localUnit + 0x88);
            L_1D704F8:
            t10 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t10 & 1) == 0) goto L_1D706BC;
            if (this.localUnit == 0) {
                x0 = t10;
                goto L_1D706D4;
            }
            if (MEM64(this.localUnit + 0x88) == 0) {
                x0 = t10;
                goto L_1D706D4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.localUnit + 0x88) + 0x158);
                goto L_1D70530;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(this.localUnit + 0x88) + 0x158);
            L_1D70530:
            t11 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t11 & 1) == 0) goto L_1D7055C;
            if (this.localUnit == 0) {
                x0 = this.localUnit;
                goto L_1D706D4;
            }
            t12 = Pixelfactor.IP.Engine.Unit.get_ShieldEnabled(this.localUnit);
            x21 = t12;
            goto L_1D70560;
            L_1D7055C:
            x21 = 0;
            L_1D70560:
            if ((this.lastShieldsEnabled & 0xff) == 0) goto L_1D7057C;
            if (((x21 ^ (this.lastShieldsEnabled < 0x100 ? 1 : 0)) & 1) != 0) goto L_1D70640;
            L_1D7057C:
            if ((x21 & 1) == 0) goto L_1D70590;
            Pixelfactor.IP.UnitConditionControllerUI.UpdateShieldWidgetColors(this, 1);
            goto L_1D7061C;
            L_1D70590:
            x22 = 0;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1D7059C:
            Pixelfactor.IP.UnitConditionControllerUI.StopFlashShield(this, x22);
            if ((x22 + 1) != 6) {
                x22 = (x22 + 1);
                goto L_1D7059C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1D705C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1D705C4:
            if (*(0x3B067FB) != 0) goto L_1D705E4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1D705E4:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1D705F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1D705F8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1D706D4;
            Pixelfactor.IP.UnitConditionControllerUI.SetShieldWidgetsColor(this, x1);
            L_1D7061C:
            local_1c = 0;
            System.Nullable<bool>.ctor((sp + 0x1c), (x21 & 1));
            this.lastShieldsEnabled = 0;
            L_1D70640:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1D70650;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1D70650:
            t13 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t13 & 1) == 0) goto L_1D706AC;
            if (this.lastShieldsEnabled < 0x100) goto L_1D706AC;
            if ((this.lastShieldsEnabled & 0xff) == 0) goto L_1D706AC;
            if (x20 == 0) {
                x0 = t13;
                goto L_1D706D4;
            }
            if (MEM32(x20 + 0x70) != MEM32(this + 0x68)) goto L_1D70698;
            if ((this.lastTotalShieldPoints & 0xff) != 0) goto L_1D706AC;
            L_1D70698:
            Pixelfactor.IP.UnitConditionControllerUI.UpdateShieldWidgetColors(this, 0);
            Pixelfactor.IP.UnitConditionControllerUI.UpdateLastKnownShieldPoints(this);
            L_1D706AC:
            t14 = INDIRECT_CALL(MEM64(MEM64(this) + 0x188))(this, MEM64(MEM64(this) + 0x190), x2, x3, x4, x5, x6, x7);
            L_1D706BC:
            return;
            L_1D706D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D70A30 Offset: 0x1D70A30
        protected virtual void RepositionTargetShieldBearing()
        {
            if ((*(0x3B09D06) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1D70A64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D06) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1D70A64:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.ShieldBarBearingTransform;
                goto L_1D70A78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.ShieldBarBearingTransform;
            L_1D70A78:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D70B2C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.targetUnit;
                goto L_1D70AA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.targetUnit;
            L_1D70AA0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1D70B2C;
            if (this.targetUnit == 0) {
                x0 = this.targetUnit;
                goto L_1D70B38;
            }
            t3 = UnityEngine.Component.get_transform(this.targetUnit);
            if (t3 == 0) {
                x0 = t3;
                goto L_1D70B38;
            }
            t4 = UnityEngine.Transform.get_position(t3);
            if (this.localUnit == 0) {
                x0 = t4;
                goto L_1D70B38;
            }
            t5 = Pixelfactor.IP.Engine.Unit.GetShieldIndex(this.localUnit, 0);
            if (this.ShieldBarBearingTransform == 0) {
                x0 = t5;
                goto L_1D70B38;
            }
            t6 = UnityEngine.Component.get_transform(this.ShieldBarBearingTransform);
            if (t6 == 0) {
                x0 = t6;
                goto L_1D70B38;
            }
            UnityEngine.Transform.set_localEulerAngles(t6, 0); // tail call
            return;
            L_1D70B2C:
            return;
            L_1D70B38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D70814 Offset: 0x1D70814
        private void UpdateShieldWidgetColors(bool forceUpdate)
        {
            if ((*(0x3B09D07) & 1) != 0) {
                x0 = this;
                x1 = forceUpdate;
                x19 = forceUpdate;
                x20 = this;
                goto L_1D70868;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.GetValueOrDefault()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D07) = 1;
            L_1D70868:
            x21 = 0;
            x23 = 0;
            x24 = &slot(typeof(UnityEngine.Object));
            L_1D70878:
            if (this.localUnit == 0) goto L_1D70A28;
            if (MEM64(this.localUnit + 0x88) == 0) goto L_1D70A28;
            if (MEM64(MEM64(this.localUnit + 0x88) + 0x158) == 0) {
                x0 = MEM64(MEM64(this.localUnit + 0x88) + 0x158);
                goto L_1D70A28;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetShieldPoints(MEM64(MEM64(this.localUnit + 0x88) + 0x158), x21);
            if ((forceUpdate & 1) == 0) {
                f0 = t1;
                x8 = this.lastKnownShieldPoints;
                goto L_1D708AC;
            }
            if (this.lastKnownShieldPoints != 0) {
                f0 = t1;
                x8 = this.lastKnownShieldPoints;
                goto L_1D708F8;
            }
            goto L_1D70A28;
            L_1D708AC:
            if (x8 == 0) goto L_1D70A28;
            if (x21 >= MEM32(x8 + 0x18)) goto L_1D70A2C;
            if (f0 != MEM32((x8 + x23) + 0x24)) goto L_1D708F8;
            if ((MEM32((x8 + x23) + 0x20) & 0xff) == 0) goto L_1D708F8;
            if (this.flashShieldEnabled == 0) goto L_1D70A28;
            if (x21 >= MEM32(this.flashShieldEnabled + 0x18)) goto L_1D70A2C;
            if (MEM8((this.flashShieldEnabled + x21) + 0x20) == 0) goto L_1D70A00;
            L_1D708F8:
            if (x21 >= MEM32(x8 + 0x18)) goto L_1D70A2C;
            if (f0 >= 0) goto L_1D7092C;
            if ((MEM32((x8 + x23) + 0x20) & 0xff) == 0) goto L_1D7092C;
            Pixelfactor.IP.UnitConditionControllerUI.StartFlashShield(this, x21);
            L_1D7092C:
            if (this.flashShieldEnabled == 0) goto L_1D70A28;
            if (x21 >= MEM32(this.flashShieldEnabled + 0x18)) goto L_1D70A2C;
            if (MEM8((this.flashShieldEnabled + x21) + 0x20) == 0) goto L_1D709AC;
            if (this.TimeMode != 1) goto L_1D70960;
            t2 = RealTime.get_time();
            f0 = t2;
            goto L_1D70968;
            L_1D70960:
            t3 = UnityEngine.Time.get_time();
            f0 = t3;
            L_1D70968:
            if (this.flashShieldStartTimes == 0) goto L_1D70A28;
            if (x21 >= MEM32(this.flashShieldStartTimes + 0x18)) goto L_1D70A2C;
            t4 = Pixelfactor.IP.UnitConditionControllerUI.get_DamageFlashSettings(x0);
            if (t4 == 0) {
                x0 = t4;
                goto L_1D70A28;
            }
            if ((f0 - MEM32((this.flashShieldStartTimes + x21) + 0x20)) <= MEM32(t4 + 0x18)) {
                x0 = t4;
                goto L_1D709AC;
            }
            Pixelfactor.IP.UnitConditionControllerUI.StopFlashShield(this, x21);
            L_1D709AC:
            if (this.ShieldBarWidgets == 0) goto L_1D70A28;
            if (x21 >= MEM32(this.ShieldBarWidgets + 0x18)) goto L_1D70A00;
            if (x21 >= MEM32(this.ShieldBarWidgets + 0x18)) goto L_1D70A2C;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64((this.ShieldBarWidgets + x21) + 0x20);
                goto L_1D709E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64((this.ShieldBarWidgets + x21) + 0x20);
            L_1D709E0:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1D70A00;
            }
            Pixelfactor.IP.UnitConditionControllerUI.SetShieldWidgetColor(this, x21);
            L_1D70A00:
            if ((x21 + 1) != 6) {
                x21 = (x21 + 1);
                x23 = (x23 + 8);
                goto L_1D70878;
            }
            return;
            L_1D70A28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D70A2C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1D6FD48 Offset: 0x1D6FD48
        private void UpdateLastKnownShieldPoints()
        {
            if ((*(0x3B09D08) & 1) != 0) {
                x19 = this;
                goto L_1D6FD7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            *(0x3B09D08) = 1;
            L_1D6FD7C:
            if (this.localUnit == 0) {
                x0 = this.localUnit;
                goto L_1D6FE18;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_ShieldEnabled(this.localUnit);
            x0 = t1;
            x20 = t1;
            x21 = 0;
            x22 = &slot(methodof(System.Nullable<float>..ctor()));
            L_1D6FD9C:
            if ((x20 & 1) == 0) {
                x23 = this.lastKnownShieldPoints;
                goto L_1D6FDCC;
            }
            if (this.localUnit == 0) goto L_1D6FE18;
            if (MEM64(this.localUnit + 0x88) == 0) goto L_1D6FE18;
            if (MEM64(MEM64(this.localUnit + 0x88) + 0x158) == 0) {
                x0 = MEM64(MEM64(this.localUnit + 0x88) + 0x158);
                goto L_1D6FE18;
            }
            Pixelfactor.IP.Engine.UnitComponents.ShieldComponent.GetShieldPoints(MEM64(MEM64(this.localUnit + 0x88) + 0x158), x21);
            x23 = this.lastKnownShieldPoints;
            L_1D6FDCC:
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), MEM64(x22));
            if (x23 == 0) goto L_1D6FE18;
            if (x21 >= MEM32(x23 + 0x18)) goto L_1D6FE1C;
            MEM64((x23 + x21) + 0x20) = 0;
            if ((x21 + 1) != 6) {
                x21 = (x21 + 1);
                goto L_1D6FD9C;
            }
            return;
            L_1D6FE18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D6FE1C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1D706D8 Offset: 0x1D706D8
        private void StartFlashHull()
        {
            this.flashHullEnabled = 1;
            if (this.TimeMode != 1) {
                x19 = this;
                goto L_1D706FC;
            }
            t1 = RealTime.get_time();
            f0 = t1;
            goto L_1D70704;
            L_1D706FC:
            t2 = UnityEngine.Time.get_time();
            f0 = t2;
            L_1D70704:
            this.flashHullStartTime = f0;
            return;
        }

        // RVA: 0x1D7021C Offset: 0x1D7021C
        private void StopFlashHull()
        {
            this.flashHullEnabled = 0;
            return;
        }

        // RVA: 0x1D70B3C Offset: 0x1D70B3C
        private void StartFlashShield(int index)
        {
            if (this.TimeMode != 1) {
                x1 = index;
                x19 = index;
                x20 = this;
                x21 = this.flashShieldStartTimes;
                goto L_1D70B68;
            }
            t1 = RealTime.get_time();
            if (this.flashShieldStartTimes != 0) {
                f0 = t1;
                x21 = this.flashShieldStartTimes;
                goto L_1D70B74;
            }
            goto L_1D70BB8;
            L_1D70B68:
            t2 = UnityEngine.Time.get_time();
            if (x21 == 0) goto L_1D70BB8;
            f0 = t2;
            L_1D70B74:
            if (MEM32(x21 + 0x18) <= index) goto L_1D70BBC;
            MEM32((x21 + (int)(index)) + 0x20) = f0;
            if (this.flashShieldEnabled == 0) goto L_1D70BB8;
            if (MEM32(this.flashShieldEnabled + 0x18) <= index) goto L_1D70BBC;
            MEM8((this.flashShieldEnabled + (int)(index)) + 0x20) = 1;
            return;
            L_1D70BB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D70BBC:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1D70258 Offset: 0x1D70258
        private void StopFlashShield(int index)
        {
            if (this.flashShieldEnabled == 0) {
                x0 = this;
                x1 = index;
                goto L_1D70280;
            }
            if (MEM32(this.flashShieldEnabled + 0x18) <= index) goto L_1D70284;
            MEM8((this.flashShieldEnabled + index) + 0x20) = 0;
            return;
            L_1D70280:
            IL2CPP_THROW_NULL_REFERENCE(this);
            L_1D70284:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1D6FCF8 Offset: 0x1D6FCF8
        private void StopAllShieldFlashes()
        {
            x19 = this;
            x20 = 0;
            L_1D6FD08:
            Pixelfactor.IP.UnitConditionControllerUI.StopFlashShield(this, x20);
            if ((x20 + 1) != 6) {
                x20 = (x20 + 1);
                goto L_1D6FD08;
            }
            return;
        }

        // RVA: 0x1D6FE54 Offset: 0x1D6FE54
        private void UpdateLastKnownHullPoints()
        {
            if ((*(0x3B09D09) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1D6FE90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D09) = 1;
            L_1D6FE90:
            if (this.localUnit == 0) goto L_1D6FF20;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.localUnit + 0x90);
                goto L_1D6FEB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.localUnit + 0x90);
            L_1D6FEB4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x21 = &slot(methodof(System.Nullable<float>..ctor()));
                goto L_1D6FEF4;
            }
            if (this.localUnit == 0) {
                x0 = t1;
                goto L_1D6FF20;
            }
            if (MEM64(this.localUnit + 0x90) == 0) {
                x0 = t1;
                goto L_1D6FF20;
            }
            local_8 = 0;
            x0 = (sp + 8);
            x1 = methodof(System.Nullable<float>..ctor());
            goto L_1D6FF04;
            L_1D6FEF4:
            local_8 = 0;
            x0 = (sp + 8);
            x1 = MEM64(x21);
            L_1D6FF04:
            System.Nullable<float>.ctor(x0, x1);
            this.lastKnownHullPoints = 0;
            return;
            L_1D6FF20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D70D74 Offset: 0x1D70D74
        private void SetShieldWidgetColor(int index, Color color)
        {
            if (this.ShieldBarWidgets == 0) {
                x0 = this;
                x1 = index;
                x2 = color;
                goto L_1D70DAC;
            }
            if (MEM32(this.ShieldBarWidgets + 0x18) <= index) goto L_1D70DB0;
            if (MEM64((this.ShieldBarWidgets + index) + 0x20) == 0) {
                x0 = MEM64((this.ShieldBarWidgets + index) + 0x20);
                goto L_1D70DAC;
            }
            goto MEM64(MEM64(MEM64((this.ShieldBarWidgets + index) + 0x20)) + 0x2A8); // indirect jump / switch
            L_1D70DAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D70DB0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1D6FF24 Offset: 0x1D6FF24
        private void SetHullWidgetColor()
        {
            if ((*(0x3B09D0A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1D6FF5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B09D0A) = 1;
            L_1D6FF5C:
            if (this.flashHullEnabled == 0) goto L_1D6FFD0;
            if (this.TimeMode != 1) goto L_1D6FF78;
            t1 = RealTime.get_time();
            f0 = t1;
            goto L_1D6FF80;
            L_1D6FF78:
            t2 = UnityEngine.Time.get_time();
            f0 = t2;
            L_1D6FF80:
            t3 = Pixelfactor.IP.UnitConditionControllerUI.get_DamageFlashSettings(x0);
            if (t3 == 0) {
                x0 = t3;
                goto L_1D70064;
            }
            t4 = Pixelfactor.IP.UnitConditionControllerUI.get_DamageFlashSettings(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1D70064;
            }
            t5 = sinf(((f0 - this.flashHullStartTime) * MEM32(t3 + 0x1C)));
            if (t5 <= MEM32(t4 + 0x20)) goto L_1D6FFD0;
            if (this.HullWidget == 0) {
                x0 = this.HullWidget;
                goto L_1D70064;
            }
            x8 = MEM64(this.HullWidget);
            goto L_1D70044;
            L_1D6FFD0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.HullWidget;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1D6FFEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.HullWidget;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1D6FFEC:
            if (*(0x3B067FB) != 0) goto L_1D7000C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1D7000C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1D70020;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1D70020:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1D70064;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.GetUnitHullColor(MEM64(MEM64(x0 + 0xB8) + 0x10), this.localUnit);
            if (x20 == 0) {
                x0 = t6;
                goto L_1D70064;
            }
            x8 = MEM64(x20);
            L_1D70044:
            goto MEM64(x8 + 0x2A8); // indirect jump / switch
            L_1D70064:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6FE20 Offset: 0x1D6FE20
        private void SetShieldWidgetsColor()
        {
            x19 = this;
            x20 = 0;
            L_1D6FE30:
            Pixelfactor.IP.UnitConditionControllerUI.SetShieldWidgetColor(this, x20);
            if ((x20 + 1) != 6) {
                x20 = (x20 + 1);
                goto L_1D6FE30;
            }
            return;
        }

        // RVA: 0x1D70BC0 Offset: 0x1D70BC0
        private void SetShieldWidgetColor(int index)
        {
            if ((*(0x3B09D0B) & 1) != 0) {
                x0 = this;
                x1 = index;
                x19 = this;
                x20 = index;
                goto L_1D70BFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B09D0B) = 1;
            L_1D70BFC:
            if (this.flashShieldEnabled == 0) goto L_1D70D6C;
            if (MEM32(this.flashShieldEnabled + 0x18) <= index) goto L_1D70D70;
            if (MEM8((this.flashShieldEnabled + (int)(index)) + 0x20) == 0) {
                x22 = (int)(index);
                goto L_1D70CBC;
            }
            if (this.TimeMode != 1) {
                x22 = (int)(index);
                goto L_1D70C34;
            }
            t1 = RealTime.get_time();
            f0 = t1;
            x22 = (int)(index);
            goto L_1D70C3C;
            L_1D70C34:
            t2 = UnityEngine.Time.get_time();
            f0 = t2;
            L_1D70C3C:
            if (this.flashShieldStartTimes == 0) goto L_1D70D6C;
            if (MEM32(this.flashShieldStartTimes + 0x18) <= index) goto L_1D70D70;
            t3 = Pixelfactor.IP.UnitConditionControllerUI.get_DamageFlashSettings(x0);
            if (t3 == 0) {
                x0 = t3;
                goto L_1D70D6C;
            }
            t4 = Pixelfactor.IP.UnitConditionControllerUI.get_DamageFlashSettings(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1D70D6C;
            }
            t5 = sinf(((f0 - MEM32((this.flashShieldStartTimes + x22) + 0x20)) * MEM32(t3 + 0x1C)));
            if (t5 <= MEM32(t4 + 0x20)) goto L_1D70CBC;
            if (this.ShieldBarWidgets == 0) goto L_1D70D6C;
            if (MEM32(this.ShieldBarWidgets + 0x18) <= index) goto L_1D70D70;
            if (MEM64((this.ShieldBarWidgets + x22) + 0x20) == 0) {
                x0 = MEM64((this.ShieldBarWidgets + x22) + 0x20);
                goto L_1D70D6C;
            }
            x8 = MEM64(MEM64((this.ShieldBarWidgets + x22) + 0x20));
            goto L_1D70D4C;
            L_1D70CBC:
            if (this.ShieldBarWidgets == 0) goto L_1D70D6C;
            if (MEM32(this.ShieldBarWidgets + 0x18) <= index) goto L_1D70D70;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = MEM64((this.ShieldBarWidgets + x22) + 0x20);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1D70CF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = MEM64((this.ShieldBarWidgets + x22) + 0x20);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1D70CF0:
            if (*(0x3B067FB) != 0) goto L_1D70D10;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1D70D10:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D70D24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D70D24:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1D70D6C;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.GetUnitShieldColor(MEM64(MEM64(x0 + 0xB8) + 0x10), this.localUnit, index);
            if (x21 == 0) {
                x0 = t6;
                goto L_1D70D6C;
            }
            x8 = MEM64(x21);
            L_1D70D4C:
            goto MEM64(x8 + 0x2A8); // indirect jump / switch
            L_1D70D6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D70D70:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1D70710 Offset: 0x1D70710
        private void SetShieldWidgetsColor(Color color)
        {
            if ((*(0x3B09D0C) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f8 = f3;
                f9 = f2;
                x0 = this;
                x1 = color;
                x19 = this;
                goto L_1D70758;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D0C) = 1;
            f10 = f1;
            f11 = f0;
            f8 = f3;
            f9 = f2;
            L_1D70758:
            x21 = &slot(typeof(UnityEngine.Object));
            x22 = 4;
            L_1D70764:
            if (this.ShieldBarWidgets == 0) goto L_1D7080C;
            if ((x22 - 4) >= MEM32(this.ShieldBarWidgets + 0x18)) {
                x23 = (x22 - 4);
                goto L_1D707E8;
            }
            if ((x22 - 4) >= MEM32(this.ShieldBarWidgets + 0x18)) goto L_1D70810;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.ShieldBarWidgets[x22]);
                x23 = (x22 - 4);
                goto L_1D70798;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.ShieldBarWidgets[x22]);
            x23 = (x22 - 4);
            L_1D70798:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1D707E8;
            }
            if (this.ShieldBarWidgets == 0) {
                x0 = t1;
                goto L_1D7080C;
            }
            if (x23 >= MEM32(this.ShieldBarWidgets + 0x18)) {
                x0 = t1;
                goto L_1D70810;
            }
            if (MEM64(this.ShieldBarWidgets[x22]) == 0) {
                x0 = MEM64(this.ShieldBarWidgets[x22]);
                goto L_1D7080C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.ShieldBarWidgets[x22])) + 0x2A8))(MEM64(this.ShieldBarWidgets[x22]), MEM64(MEM64(MEM64(this.ShieldBarWidgets[x22])) + 0x2B0), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            L_1D707E8:
            if ((x22 + 1) != 10) {
                x22 = (x22 + 1);
                goto L_1D70764;
            }
            return;
            L_1D7080C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D70810:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1D6F6B8 Offset: 0x1D6F6B8
        private void SetBearingBarActive()
        {
            if ((*(0x3B09D0D) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1D6F6F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B09D0D) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1D6F6F0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.ShieldBarBearingTransform;
                goto L_1D6F704;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.ShieldBarBearingTransform;
            L_1D6F704:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1D6F794;
            if (this.ShieldBarBearingTransform == 0) {
                x0 = this.ShieldBarBearingTransform;
                goto L_1D6F7C4;
            }
            t2 = UnityEngine.Component.get_gameObject(this.ShieldBarBearingTransform);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t2;
                x21 = this.localUnit;
                goto L_1D6F744;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t2;
            x21 = this.localUnit;
            L_1D6F744:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1D6F7A4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = this.targetUnit;
                goto L_1D6F76C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = this.targetUnit;
            L_1D6F76C:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1D6F7A4;
            }
            if (x20 != 0) goto L_1D6F7AC;
            x0 = t4;
            x1 = (this.localUnitHasShields != 0 ? 1 : 0);
            goto L_1D6F7C4;
            L_1D6F794:
            return;
            L_1D6F7A4:
            if (x20 == 0) {
                x1 = 0;
                goto L_1D6F7C4;
            }
            L_1D6F7AC:
            UnityEngine.GameObject.SetActive(x20, 0); // tail call
            return;
            L_1D6F7C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D70DB4 Offset: 0x1D70DB4
        public void .ctor()
        {
            if ((*(0x3B09D0E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.UI.Image[]));
                x21 = &slot(typeof(System.Nullable<float>[]));
                x22 = &slot(typeof(float[]));
                x23 = &slot(typeof(bool[]));
                goto L_1D70E2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(bool[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.UI.Image[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Nullable<float>[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float[]));
            *(0x3B09D0E) = 1;
            x20 = &slot(typeof(UnityEngine.UI.Image[]));
            x21 = &slot(typeof(System.Nullable<float>[]));
            x22 = &slot(typeof(float[]));
            x23 = &slot(typeof(bool[]));
            L_1D70E2C:
            this.RevertHullIconToRenderSprite = 1;
            this.DamageShieldFlashColor = *(0x2B41820);
            il2cpp_helper_0xB0E9F0(MEM64(x23));
            this.flashShieldEnabled = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            il2cpp_helper_0xB0E9F0(MEM64(x22));
            this.flashShieldStartTimes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            il2cpp_helper_0xB0E9F0(MEM64(x21));
            this.lastKnownShieldPoints = x0;
            IL2CPP_WRITE_BARRIER((this + 0x58), x0);
            il2cpp_helper_0xB0E9F0(MEM64(x20));
            this.ShieldBarWidgets = x0;
            IL2CPP_WRITE_BARRIER((this + 0x88), x0);
            this.RefreshOnEnable = 1;
            this.TimeMode = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
