// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 149
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class HudTargetUIBase : MonoBehaviour
    {
        // ---- Fields ----
        protected EngineASX engine; // 0x18
        private bool commsActive; // 0x20
        public Graphic CommsWidget; // 0x28
        public Graphic MissionPathGraphic; // 0x30
        public Graphic CustomPathGraphic; // 0x38
        public HudTargetController TargetController; // 0x40
        public UnitConstructionControllerUI UnitConstructionController; // 0x48
        protected Unit unit; // 0x50

        // ---- Methods ----

        // RVA: 0x1E74F70 Offset: 0x1E74F70
        private void Awake()
        {
            if ((*(0x3B0A4AA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1E74FA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0A4AA) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1E74FA4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1E74FB4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1E74FB4:
            if (*(0x3B067FB) != 0) goto L_1E74FD4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1E74FD4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1E74FE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1E74FE8:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM64((this + 0x18)) == 0) goto L_1E750C0;
            if (MEM64((this + 0x18) + 0x20) == 0) {
                x0 = MEM64((this + 0x18) + 0x20);
                goto L_1E750C0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(MEM64((this + 0x18) + 0x20)) + 0x2A8))(MEM64((this + 0x18) + 0x20), MEM64(MEM64(MEM64((this + 0x18) + 0x20)) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (this.engine == 0) {
                x0 = t1;
                goto L_1E750C0;
            }
            if (this.MissionPathGraphic == 0) {
                x0 = this.MissionPathGraphic;
                goto L_1E750C0;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.MissionPathGraphic) + 0x2A8))(this.MissionPathGraphic, MEM64(MEM64(this.MissionPathGraphic) + 0x2B0), x2, x3, x4, x5, x6, x7);
            if (this.CommsWidget == 0) {
                x0 = this.CommsWidget;
                goto L_1E750C0;
            }
            t3 = UnityEngine.Component.get_gameObject(this.CommsWidget);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E750C0;
            }
            UnityEngine.GameObject.SetActive(t3, 0);
            if (this.MissionPathGraphic == 0) {
                x0 = this.MissionPathGraphic;
                goto L_1E750C0;
            }
            UnityEngine.Behaviour.set_enabled(this.MissionPathGraphic, 0);
            if (this.CustomPathGraphic == 0) {
                x0 = this.CustomPathGraphic;
                goto L_1E750C0;
            }
            UnityEngine.Behaviour.set_enabled(this.CustomPathGraphic, 0);
            goto MEM64(MEM64(this) + 0x178); // indirect jump / switch
            L_1E750C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E70BA4 Offset: 0x1E70BA4
        protected virtual void awake()
        {
            return;
        }

        // RVA: 0x1E750C4 Offset: 0x1E750C4
        public Unit get_Unit()
        {
            return this.unit;
        }

        // RVA: 0x1E749CC Offset: 0x1E749CC
        public void set_Unit(Unit value)
        {
            if ((*(0x3B0A4AB) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1E74A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4AB) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1E74A08:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0x50);
                x22 = this.unit;
                goto L_1E74A20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0x50);
            x22 = this.unit;
            L_1E74A20:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1E74AC4;
            MEM64(x21) = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x21);
                goto L_1E74A58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x21);
            L_1E74A58:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E74A7C;
            t3 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1B8))(this, MEM64(MEM64(this) + 0x1C0), x2, x3, x4, x5, x6, x7);
            L_1E74A7C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.UnitConstructionController;
                goto L_1E74A90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.UnitConstructionController;
            L_1E74A90:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1E74AC4;
            if (this.UnitConstructionController == 0) {
                x0 = this.UnitConstructionController;
                goto L_1E74AD4;
            }
            MEM64(this.UnitConstructionController + 0x28) = this.unit;
            IL2CPP_WRITE_BARRIER((this.UnitConstructionController + 0x28), this.unit); // tail call
            return;
            L_1E74AC4:
            return;
            L_1E74AD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E750CC Offset: 0x1E750CC
        public virtual bool ShouldShowUnderConstructionInfo()
        {
            if ((*(0x3B0A4AC) & 1) != 0) {
                x19 = this;
                goto L_1E750FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4AC) = 1;
            L_1E750FC:
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_1E75194;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_IsUnderConstructionOrDismantling(this.unit);
            if ((t1 & 1) == 0) goto L_1E75180;
            if (this.unit == 0) {
                x0 = t1;
                goto L_1E75194;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.unit + 0x70);
                goto L_1E75134;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.unit + 0x70);
            L_1E75134:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E75180;
            if (this.unit == 0) {
                x0 = t2;
                goto L_1E75194;
            }
            if (MEM64(this.unit + 0x70) == 0) {
                x0 = t2;
                goto L_1E75194;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1E75194;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t3 == 0) {
                x0 = t3;
                goto L_1E75194;
            }
            x0 = (MEM32(MEM64(this.unit + 0x70) + 0x64) < 0 ? 1 : 0);
            goto L_1E75184;
            L_1E75180:
            x0 = 0;
            L_1E75184:
            return x0;
            L_1E75194:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E71AC8 Offset: 0x1E71AC8
        public virtual void Refresh()
        {
            goto MEM64(MEM64(this) + 0x1A8); // indirect jump / switch
        }

        // RVA: 0x1E74E8C Offset: 0x1E74E8C
        public virtual void RefreshIconVisibility()
        {
            if ((*(0x3B0A4AD) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1E74EC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4AD) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1E74EC0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_1E74ED4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.unit;
            L_1E74ED4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1E74F58;
            if (this.unit == 0) {
                x0 = t1;
                x1 = this.unit;
                goto L_1E74F64;
            }
            if (MEM8(this.unit + 0x30) == 0) goto L_1E74F58;
            Pixelfactor.IP.UI.HudTargetUIBase.ShowOrHideComms(this, this.unit);
            Pixelfactor.IP.UI.HudTargetUIBase.ShowOrHideMissionPathGraphic(this, this.unit);
            Pixelfactor.IP.UI.HudTargetUIBase.ShowOrHideCustomPathGraphic(this, this.unit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.UnitConstructionController;
                goto L_1E74F2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.UnitConstructionController;
            L_1E74F2C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1E74F58;
            if (this.UnitConstructionController == 0) {
                x0 = this.UnitConstructionController;
                goto L_1E74F64;
            }
            Pixelfactor.IP.UI.UnitConstructionControllerUI.Refresh(this.UnitConstructionController); // tail call
            return;
            L_1E74F58:
            return;
            L_1E74F64:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E71B34 Offset: 0x1E71B34
        public Color CalculateBracketsColor(Unit unit)
        {
            if ((*(0x3B0A4AE) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_1E71B70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4AE) = 1;
            L_1E71B70:
            if (this.TargetController == 0) goto L_1E71C30;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(this.TargetController + 0x50);
                goto L_1E71B94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(this.TargetController + 0x50);
            L_1E71B94:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1E71BFC;
            }
            if (unit == 0) {
                x0 = t1;
                goto L_1E71C30;
            }
            if (x21 == 0) {
                x0 = t1;
                goto L_1E71C30;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(x21);
            Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColor(x21, MEM64(unit + 0xA8), t2);
            t3 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1C8))(this, unit, MEM64(MEM64(this) + 0x1D0), x3, x4, x5, x6, x7);
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x0 = t3;
            goto L_1E71C0C;
            L_1E71BFC:
            f10 = ?;
            f8 = ?;
            f9 = ?;
            L_1E71C0C:
            return x0;
            L_1E71C30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E70D00 Offset: 0x1E70D00
        protected virtual void OnNewUnitSet()
        {
            return;
        }

        // RVA: 0x1E753C8 Offset: 0x1E753C8
        protected virtual float GetDrawAlpha(Unit unit)
        {
            if (this.TargetController == 0) {
                x0 = this;
                x1 = unit;
                goto L_1E7545C;
            }
            if (unit == 0) {
                x0 = unit;
                goto L_1E7545C;
            }
            if (MEM64(unit + 0x70) == 0) goto L_1E7545C;
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            if (t1 == 0x800) {
                f8 = (MEM32(this.TargetController + 0x8C) + ((MEM32(this.TargetController + 0x90) - MEM32(this.TargetController + 0x8C)) * max(((MEM32(MEM64(unit + 0x70) + 0x64) / MEM32(this.TargetController + 0x98)) >= 0 ? min((MEM32(MEM64(unit + 0x70) + 0x64) / MEM32(this.TargetController + 0x98)), ?) : 0), 0)));
                x0 = t1;
                x19 = this;
                goto L_1E75438;
            }
            if (t1 != 8) {
                f8 = (MEM32(this.TargetController + 0x8C) + ((MEM32(this.TargetController + 0x90) - MEM32(this.TargetController + 0x8C)) * max(((MEM32(MEM64(unit + 0x70) + 0x64) / MEM32(this.TargetController + 0x98)) >= 0 ? min((MEM32(MEM64(unit + 0x70) + 0x64) / MEM32(this.TargetController + 0x98)), ?) : 0), 0)));
                x0 = t1;
                goto L_1E7544C;
            }
            f8 = (MEM32(this.TargetController + 0x8C) + ((MEM32(this.TargetController + 0x90) - MEM32(this.TargetController + 0x8C)) * max(((MEM32(MEM64(unit + 0x70) + 0x64) / MEM32(this.TargetController + 0x98)) >= 0 ? min((MEM32(MEM64(unit + 0x70) + 0x64) / MEM32(this.TargetController + 0x98)), ?) : 0), 0)));
            x0 = t1;
            L_1E75438:
            if (this.TargetController == 0) goto L_1E7545C;
            f8 = (MEM32(this.TargetController + 0x94) > f8 ? MEM32(this.TargetController + 0x94) : f8);
            L_1E7544C:
            return x0;
            L_1E7545C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E752C8 Offset: 0x1E752C8
        private void ShowOrHideMissionPathGraphic(Unit unit)
        {
            if ((*(0x3B0A4AF) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1E75304;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A4AF) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1E75304:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.MissionPathGraphic;
                goto L_1E75318;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.MissionPathGraphic;
            L_1E75318:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.IsPlayerMissionPathTargetOrFirstWaypoint(unit);
            if (x20 == 0) {
                x0 = t1;
                goto L_1E75344;
            }
            UnityEngine.Behaviour.set_enabled(x20, (t1 & 1)); // tail call
            return;
            L_1E75344:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E75348 Offset: 0x1E75348
        private void ShowOrHideCustomPathGraphic(Unit unit)
        {
            if ((*(0x3B0A4B0) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1E75384;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0A4B0) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1E75384:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.CustomPathGraphic;
                goto L_1E75398;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.CustomPathGraphic;
            L_1E75398:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.IsPlayerCustomPathTargetOrFirstWaypointOrPathMarker(unit);
            if (x20 == 0) {
                x0 = t1;
                goto L_1E753C4;
            }
            UnityEngine.Behaviour.set_enabled(x20, (t1 & 1)); // tail call
            return;
            L_1E753C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E75198 Offset: 0x1E75198
        private void ShowOrHideComms(Unit Unit)
        {
            if ((*(0x3B0A4B1) & 1) != 0) {
                x0 = this;
                x1 = Unit;
                x19 = this;
                x20 = Unit;
                goto L_1E751CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A4B1) = 1;
            L_1E751CC:
            if (Unit == 0) goto L_1E752C4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(Unit + 0x88);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1E751EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(Unit + 0x88);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1E751EC:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1E75284;
            if (MEM64(Unit + 0x88) == 0) {
                x0 = t1;
                goto L_1E752C4;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(Unit + 0x88) + 0x140);
                goto L_1E7521C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(Unit + 0x88) + 0x140);
            L_1E7521C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1E75284;
            if (this.TargetController == 0) {
                x0 = t2;
                goto L_1E752C4;
            }
            if (MEM64(this.TargetController + 0x58) == 0) {
                x0 = t2;
                goto L_1E752C4;
            }
            if (MEM64(Unit + 0x88) == 0) {
                x0 = t2;
                goto L_1E752C4;
            }
            if (MEM64(MEM64(this.TargetController + 0x58) + 0x258) == 0) {
                x0 = t2;
                goto L_1E752C4;
            }
            t3 = Pixelfactor.IP.Engine.SpeechModel.GetRequestFromPilot(MEM64(MEM64(this.TargetController + 0x58) + 0x258), MEM64(MEM64(Unit + 0x88) + 0x140));
            if (t3 == 0) goto L_1E75284;
            t4 = Pixelfactor.IP.Engine.SpeechModel.SpeechRequest.get_ShowTimeElapsed(t3);
            if ((t4 & 1) == 0) goto L_1E75284;
            x20 = (MEM64(MEM64(MEM64(this.TargetController + 0x58) + 0x258) + 0x18) == t3 ? 1 : 0);
            goto L_1E75288;
            L_1E75284:
            x20 = 0;
            L_1E75288:
            if (x20 == this.commsActive) goto L_1E75298;
            this.commsActive = x20;
            L_1E75298:
            if (this.CommsWidget == 0) {
                x0 = this.CommsWidget;
                goto L_1E752C4;
            }
            t5 = UnityEngine.Component.get_gameObject(this.CommsWidget);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E752C4;
            }
            UnityEngine.GameObject.SetActive(t5, x20); // tail call
            return;
            L_1E752C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E71E54 Offset: 0x1E71E54
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
