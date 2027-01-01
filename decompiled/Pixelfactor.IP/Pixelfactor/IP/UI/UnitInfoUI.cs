// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 310
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class UnitInfoUI : MonoBehaviour
    {
        // ---- Fields ----
        private float lastTimeUpdatedSpeedLabel; // 0x18
        private float lastTimeRefreshStatic; // 0x1C
        public SectorDisplayIcons SectorDisplayIcons; // 0x20
        public UnitConstructionControllerUI UnitConstructionController; // 0x28
        public UnitPathIconsDisplay UnitPathIconsDisplay; // 0x30
        private int cargoLastCount; // 0x38
        public TextMeshProUGUI ClassLabel; // 0x40
        public TextMeshProUGUI DistanceLabel; // 0x48
        private EngineASX engine; // 0x50
        private Unit foreignUnit; // 0x58
        public GameObject InfoRoot; // 0x60
        private bool isAwake; // 0x68
        private float lastUnitSpeedValue; // 0x6C
        public Unit LocalUnit; // 0x70
        public TextMeshProUGUI NameLabel; // 0x78
        public TextMeshProUGUI JumpGateNameLabel; // 0x80
        private bool showingShipNameInLabel; // 0x88
        public TextMeshProUGUI SpeedLabel; // 0x90
        public GameObject SpeedRoot; // 0x98
        private float speedValueLerpFaction; // 0xA0
        public string UnknownText; // 0xA8
        public TargetMissileLockController TargetMissileLockController; // 0xB0

        // ---- Methods ----

        // RVA: 0x2154918 Offset: 0x2154918
        public Unit get_ForeignUnit()
        {
            return this.foreignUnit;
        }

        // RVA: 0x2154920 Offset: 0x2154920
        public void set_ForeignUnit(Unit value)
        {
            if ((*(0x3B0BFA8) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_215495C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFA8) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_215495C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x58);
                x22 = this.foreignUnit;
                goto L_2154974;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x58);
            x22 = this.foreignUnit;
            L_2154974:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_2154A70;
            this.foreignUnit = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            this.lastUnitSpeedValue = -0x40800000;
            this.cargoLastCount = -1;
            Pixelfactor.IP.UI.UnitInfoUI.Refresh(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.foreignUnit;
                goto L_21549C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.foreignUnit;
            L_21549C4:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2154A50;
            if (MEM64(x20) == 0) {
                x0 = t2;
                goto L_2154A80;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20) + 0x80);
                goto L_21549F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(x20) + 0x80);
            L_21549F4:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_2154A20;
            if (MEM64(x20) == 0) {
                x0 = t3;
                goto L_2154A80;
            }
            if (MEM64(MEM64(x20) + 0x80) == 0) {
                x0 = t3;
                goto L_2154A80;
            }
            this.cargoLastCount = MEM32(MEM64(MEM64(x20) + 0x80) + 0x38);
            L_2154A20:
            if (this.ClassLabel == 0) {
                x0 = this.ClassLabel;
                goto L_2154A80;
            }
            t4 = UnityEngine.Component.get_gameObject(this.ClassLabel);
            t5 = Pixelfactor.IP.UI.UnitInfoUI.isTargetAShip(this);
            if (t4 == 0) {
                x0 = t5;
                goto L_2154A80;
            }
            UnityEngine.GameObject.SetActive(t4, (t5 & 1));
            L_2154A50:
            if (this.TargetMissileLockController == 0) {
                x0 = this.TargetMissileLockController;
                goto L_2154A80;
            }
            MEM64(this.TargetMissileLockController + 0x20) = this.foreignUnit;
            IL2CPP_WRITE_BARRIER((this.TargetMissileLockController + 0x20), this.foreignUnit); // tail call
            return;
            L_2154A70:
            return;
            L_2154A80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2154A84 Offset: 0x2154A84
        public void Refresh()
        {
            if ((*(0x3B0BFA9) & 1) != 0) {
                x19 = this;
                goto L_2154AB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFA9) = 1;
            L_2154AB0:
            if (this.isAwake != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2154AC8;
            }
            Pixelfactor.IP.UI.UnitInfoUI.Awake(this);
            x20 = &slot(typeof(UnityEngine.Object));
            L_2154AC8:
            Pixelfactor.IP.UI.UnitInfoUI.RefreshVisibility(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.foreignUnit;
                goto L_2154AE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.foreignUnit;
            L_2154AE4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2154B10;
            Pixelfactor.IP.UI.UnitInfoUI.RefreshStatic(this);
            Pixelfactor.IP.UI.UnitInfoUI.RefreshVolatile(this); // tail call
            return;
            L_2154B10:
            return;
        }

        // RVA: 0x2154BB8 Offset: 0x2154BB8
        private void Awake()
        {
            if ((*(0x3B0BFAA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2154BEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BFAA) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2154BEC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2154BFC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2154BFC:
            if (*(0x3B067FB) != 0) goto L_2154C1C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2154C1C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2154C30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2154C30:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x50), MEM64(MEM64(x0 + 0xB8) + 0x10));
            MEM8((this + 0x50) + 0x18) = 1;
            return;
        }

        // RVA: 0x2155174 Offset: 0x2155174
        private void Start()
        {
            Pixelfactor.IP.UI.UnitInfoUI.Refresh(this); // tail call
            return;
        }

        // RVA: 0x2155178 Offset: 0x2155178
        private void Update()
        {
            if ((*(0x3B0BFAB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21551AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFAB) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21551AC:
            Pixelfactor.IP.UI.UnitInfoUI.RefreshVisibility(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.foreignUnit;
                goto L_21551C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.foreignUnit;
            L_21551C8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21551EC;
            Pixelfactor.IP.UI.UnitInfoUI.RefreshVolatile(this); // tail call
            return;
            L_21551EC:
            return;
        }

        // RVA: 0x21551F8 Offset: 0x21551F8
        private float GetSpeedValue()
        {
            if (this.foreignUnit == 0) {
                x0 = this.foreignUnit;
                goto L_21552EC;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_CurrentSpeed(this.foreignUnit);
            if (*(0x3B06C10) != 0) {
                f8 = t1;
                goto L_2155238;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = t1;
            L_2155238:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_2155250;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_2155250:
            t2 = modf((sp + 8));
            if (f8 >= 0) {
                f9 = ((int)(f8));
                x0 = t2;
                goto L_2155280;
            }
            if (f0 != ?) {
                f1 = ?;
                f9 = ((int)(f8));
                x0 = t2;
                goto L_21552A8;
            }
            f0 = local_8;
            f1 = ?;
            x0 = t2;
            goto L_2155294;
            L_2155280:
            if (f0 != ?) {
                f1 = ?;
                goto L_21552B4;
            }
            f0 = local_8;
            f1 = ?;
            L_2155294:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_21552BC;
            L_21552A8:
            f0 = ((int)((f9 + f1)));
            goto L_21552BC;
            L_21552B4:
            f0 = ((int)((f9 + f1)));
            L_21552BC:
            return x0;
            L_21552EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2154C58 Offset: 0x2154C58
        private void RefreshVisibility()
        {
            if ((*(0x3B0BFAC) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2154C8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFAC) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2154C8C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.foreignUnit;
                goto L_2154CA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.foreignUnit;
            L_2154CA0:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if (this.InfoRoot == 0) {
                x0 = t1;
                goto L_2154CF8;
            }
            t2 = UnityEngine.GameObject.get_activeSelf(this.InfoRoot);
            if (((t1 ^ t2) & 1) == 0) goto L_2154CEC;
            if (this.InfoRoot == 0) {
                x0 = this.InfoRoot;
                goto L_2154CF8;
            }
            UnityEngine.GameObject.SetActive(this.InfoRoot, (t1 & 1)); // tail call
            return;
            L_2154CEC:
            return;
            L_2154CF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2154B1C Offset: 0x2154B1C
        private bool isTargetAShip()
        {
            if ((*(0x3B0BFAD) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2154B50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFAD) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2154B50:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.foreignUnit;
                goto L_2154B64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.foreignUnit;
            L_2154B64:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2154BA4;
            if (this.foreignUnit == 0) {
                x0 = t1;
                goto L_2154BB4;
            }
            if (MEM64(this.foreignUnit + 0xE0) == 0) {
                x0 = t1;
                goto L_2154BB4;
            }
            if (MEM32(MEM64(this.foreignUnit + 0xE0) + 0xE0) != 1) goto L_2154BA4;
            x0 = (MEM32(MEM64(this.foreignUnit + 0xE0) + 0xA0) == 0 ? 1 : 0);
            goto L_2154BA8;
            L_2154BA4:
            x0 = 0;
            L_2154BA8:
            return x0;
            L_2154BB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2154CFC Offset: 0x2154CFC
        private void RefreshStatic()
        {
            if ((*(0x3B0BFAE) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2154D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(" \"{0}\"" /* string literal */);
            *(0x3B0BFAE) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2154D3C:
            t1 = UnityEngine.Time.get_time();
            this.lastTimeRefreshStatic = t1;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.foreignUnit;
                goto L_2154D5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.foreignUnit;
            L_2154D5C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2154ED4;
            this.showingShipNameInLabel = 0;
            Pixelfactor.IP.UI.UnitInfoUI.ShowHideNameLabels(this, this.foreignUnit);
            Pixelfactor.IP.UI.UnitInfoUI.UpdateNameLabel(this);
            Pixelfactor.IP.UI.UnitInfoUI.RefreshSectorDisplayIcons(this);
            if (this.foreignUnit == 0) goto L_2154F08;
            if (MEM64(this.foreignUnit + 0xE0) == 0) goto L_2154F08;
            if (MEM32(MEM64(this.foreignUnit + 0xE0) + 0xE0) == 4) {
                x8 = this.foreignUnit;
                goto L_2154EE0;
            }
            if (MEM32(MEM64(this.foreignUnit + 0xE0) + 0xE0) != 1) goto L_2154EF0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.foreignUnit + 0x88);
                goto L_2154DC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.foreignUnit + 0x88);
            L_2154DC8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2154EF0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.ClassLabel;
                goto L_2154DF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.ClassLabel;
            L_2154DF0:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_2154EF0;
            if (this.foreignUnit == 0) {
                x0 = this.foreignUnit;
                goto L_2154F08;
            }
            t5 = Pixelfactor.IP.Engine.Unit.GetClassAndSeriesName(this.foreignUnit, 0);
            if (this.ClassLabel == 0) {
                x0 = t5;
                goto L_2154F08;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(this.ClassLabel) + 0x558))(this.ClassLabel, t5, MEM64(MEM64(this.ClassLabel) + 0x560), x3, x4, x5, x6, x7);
            if (this.showingShipNameInLabel != 0) goto L_2154EF0;
            if (this.foreignUnit == 0) {
                x0 = t6;
                goto L_2154F08;
            }
            if (MEM64(this.foreignUnit + 0x88) == 0) {
                x0 = t6;
                goto L_2154F08;
            }
            t7 = System.String.IsNullOrEmpty(MEM64(MEM64(this.foreignUnit + 0x88) + 0x168));
            if ((t7 & 1) != 0) goto L_2154EF0;
            if (this.ClassLabel == 0) {
                x0 = t7;
                goto L_2154F08;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(this.ClassLabel) + 0x548))(this.ClassLabel, MEM64(MEM64(this.ClassLabel) + 0x550), x2, x3, x4, x5, x6, x7);
            if (this.foreignUnit == 0) {
                x0 = t8;
                goto L_2154F08;
            }
            if (MEM64(this.foreignUnit + 0x88) == 0) {
                x0 = t8;
                goto L_2154F08;
            }
            t9 = System.String.Format(" \"{0}\"" /* string literal */, MEM64(MEM64(this.foreignUnit + 0x88) + 0x168));
            t10 = System.String.Concat(t8, t9);
            t11 = INDIRECT_CALL(MEM64(MEM64(this.ClassLabel) + 0x558))(this.ClassLabel, t10, MEM64(MEM64(this.ClassLabel) + 0x560), x3, x4, x5, x6, x7);
            goto L_2154EF0;
            L_2154ED4:
            return;
            L_2154EE0:
            if (MEM64(x8 + 0x80) == 0) goto L_2154F08;
            this.cargoLastCount = MEM32(MEM64(x8 + 0x80) + 0x38);
            L_2154EF0:
            Pixelfactor.IP.UI.UnitInfoUI.RefreshSpeedRootVisible(this);
            Pixelfactor.IP.UI.UnitInfoUI.RefreshSpeedLabel(this); // tail call
            return;
            L_2154F08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2155618 Offset: 0x2155618
        private void RefreshSpeedRootVisible()
        {
            if (this.SpeedRoot == 0) {
                x0 = this.SpeedRoot;
                goto L_2155690;
            }
            t1 = UnityEngine.GameObject.get_gameObject(this.SpeedRoot);
            if (this.foreignUnit == 0) {
                x0 = t1;
                goto L_2155690;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.foreignUnit) + 0x178))(this.foreignUnit, MEM64(MEM64(this.foreignUnit) + 0x180), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x19 = t1;
                x20 = this;
                goto L_2155660;
            }
            if (t1 != 0) {
                x19 = t1;
                x8 = 0;
                goto L_2155678;
            }
            x0 = t2;
            goto L_2155690;
            L_2155660:
            if (this.foreignUnit == 0) {
                x0 = this.foreignUnit;
                goto L_2155690;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsUnderConstructionOrDismantling(this.foreignUnit);
            if (x19 == 0) {
                x0 = t3;
                goto L_2155690;
            }
            x8 = (t3 ^ 1);
            L_2155678:
            UnityEngine.GameObject.SetActive(x19, (x8 & 1)); // tail call
            return;
            L_2155690:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2155538 Offset: 0x2155538
        private void RefreshSectorDisplayIcons()
        {
            if ((*(0x3B0BFAF) & 1) != 0) {
                x19 = this;
                goto L_2155564;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFAF) = 1;
            L_2155564:
            t1 = Pixelfactor.IP.UI.UnitInfoHelper.GetForeignUnitDiscoveredTargetSector(this.foreignUnit);
            if (this.SectorDisplayIcons == 0) {
                x0 = t1;
                goto L_2155614;
            }
            t2 = UnityEngine.Component.get_gameObject(this.SectorDisplayIcons);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = t2;
                goto L_21555A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = t2;
            L_21555A4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if (x21 == 0) {
                x0 = t3;
                goto L_2155614;
            }
            UnityEngine.GameObject.SetActive(x21, (t3 & 1));
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_2155608;
            if (this.SectorDisplayIcons == 0) {
                x0 = this.SectorDisplayIcons;
                goto L_2155614;
            }
            MEM64(this.SectorDisplayIcons + 0x58) = x20;
            IL2CPP_WRITE_BARRIER((this.SectorDisplayIcons + 0x58), x20);
            if (this.SectorDisplayIcons == 0) {
                x0 = this.SectorDisplayIcons;
                goto L_2155614;
            }
            Pixelfactor.IP.UI.SectorDisplayIcons.Refresh(this.SectorDisplayIcons); // tail call
            return;
            L_2155608:
            return;
            L_2155614:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x215572C Offset: 0x215572C
        public void Invalidate()
        {
            this.lastTimeRefreshStatic = -0x40800000;
            return;
        }

        // RVA: 0x2155738 Offset: 0x2155738
        private bool NeedsToRefreshStatic()
        {
            if ((*(0x3B0BFB0) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_215576C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFB0) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_215576C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.foreignUnit;
                goto L_2155780;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.foreignUnit;
            L_2155780:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_215579C;
            L_2155794:
            x0 = 0;
            goto L_21557BC;
            L_215579C:
            t2 = UnityEngine.Time.get_time();
            if ((t2 - this.lastTimeRefreshStatic) <= ?) goto L_21557C8;
            L_21557B8:
            x0 = 1;
            L_21557BC:
            return x0;
            L_21557C8:
            if (this.foreignUnit == 0) goto L_215581C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.foreignUnit + 0x80);
                goto L_21557E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.foreignUnit + 0x80);
            L_21557E4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2155794;
            if (this.foreignUnit == 0) {
                x0 = t3;
                goto L_215581C;
            }
            if (MEM64(this.foreignUnit + 0x80) == 0) {
                x0 = t3;
                goto L_215581C;
            }
            if (MEM32(MEM64(this.foreignUnit + 0x80) + 0x38) == this.cargoLastCount) goto L_2155794;
            goto L_21557B8;
            L_215581C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2154F0C Offset: 0x2154F0C
        private void RefreshVolatile()
        {
            if ((*(0x3B0BFB1) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2154F58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0BFB1) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2154F58:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.LocalUnit;
                goto L_2154F6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.LocalUnit;
            L_2154F6C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2155158;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.foreignUnit;
                goto L_2154F94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.foreignUnit;
            L_2154F94:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2155158;
            if (this.foreignUnit == 0) {
                x0 = t2;
                goto L_2155170;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.foreignUnit + 0x70);
                goto L_2154FC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.foreignUnit + 0x70);
            L_2154FC4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2155158;
            if (this.UnitPathIconsDisplay == 0) {
                x0 = this.UnitPathIconsDisplay;
                goto L_2155170;
            }
            Pixelfactor.IP.UI.UnitPathIconsDisplay.set_Unit(this.UnitPathIconsDisplay, this.foreignUnit);
            if (this.UnitConstructionController == 0) {
                x0 = this.UnitConstructionController;
                goto L_2155170;
            }
            MEM64(this.UnitConstructionController + 0x28) = this.foreignUnit;
            IL2CPP_WRITE_BARRIER((this.UnitConstructionController + 0x28), this.foreignUnit);
            if (this.UnitConstructionController == 0) {
                x0 = this.UnitConstructionController;
                goto L_2155170;
            }
            Pixelfactor.IP.UI.UnitConstructionControllerUI.ShowOrHideUnderConstruction(this.UnitConstructionController);
            Pixelfactor.IP.UI.UnitInfoUI.RefreshSpeedRootVisible(this);
            t4 = Pixelfactor.IP.UI.UnitInfoUI.NeedsToRefreshStatic(this);
            if ((t4 & 1) == 0) goto L_2155024;
            Pixelfactor.IP.UI.UnitInfoUI.RefreshStatic(this);
            L_2155024:
            Pixelfactor.IP.UI.UnitInfoUI.SetNameLabelColor(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.DistanceLabel;
                goto L_2155040;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.DistanceLabel;
            L_2155040:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_215513C;
            if (this.LocalUnit == 0) {
                x0 = this.LocalUnit;
                goto L_2155170;
            }
            t6 = UnityEngine.Component.get_transform(this.LocalUnit);
            if (t6 == 0) {
                x0 = t6;
                goto L_2155170;
            }
            UnityEngine.Transform.get_position(t6);
            if (this.foreignUnit == 0) {
                x0 = this.foreignUnit;
                goto L_2155170;
            }
            t7 = UnityEngine.Component.get_transform(this.foreignUnit);
            if (t7 == 0) {
                x0 = t7;
                goto L_2155170;
            }
            UnityEngine.Transform.get_position(t7);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_21550C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_21550C4:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_21550F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_21550F0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9))));
                x20 = this.DistanceLabel;
                goto L_215511C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9))));
            x20 = this.DistanceLabel;
            L_215511C:
            t8 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatDistanceNonAlloc(0);
            if (x20 == 0) {
                x0 = t8;
                goto L_2155170;
            }
            TMPro.TMP_Text.SetText(x20, t8);
            L_215513C:
            Pixelfactor.IP.UI.UnitInfoUI.RefreshSpeedLabelPeriodically(this); // tail call
            return;
            L_2155158:
            return;
            L_2155170:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2155940 Offset: 0x2155940
        private void RefreshSpeedLabelPeriodically()
        {
            if ((*(0x3B0BFB2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2155974;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BFB2) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2155974:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.SpeedLabel;
                goto L_2155988;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.SpeedLabel;
            L_2155988:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21559CC;
            t2 = UnityEngine.Time.get_time();
            if (t2 <= (this.lastTimeUpdatedSpeedLabel + *(0x2B421DC))) goto L_21559CC;
            Pixelfactor.IP.UI.UnitInfoUI.RefreshSpeedLabel(this); // tail call
            return;
            L_21559CC:
            return;
        }

        // RVA: 0x2155694 Offset: 0x2155694
        private void RefreshSpeedLabel()
        {
            if ((*(0x3B0BFB3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_21556CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            *(0x3B0BFB3) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_21556CC:
            t1 = Pixelfactor.IP.UI.UnitInfoUI.GetSpeedValue(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = t1;
                x20 = this.SpeedLabel;
                goto L_21556EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = t1;
            x20 = this.SpeedLabel;
            L_21556EC:
            t2 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatSpeedNonAlloc(0);
            if (x20 == 0) {
                x0 = t2;
                goto L_2155728;
            }
            TMPro.TMP_Text.SetText(x20, t2);
            t3 = UnityEngine.Time.get_time();
            this.lastTimeUpdatedSpeedLabel = t3;
            return;
            L_2155728:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21552F0 Offset: 0x21552F0
        private void ShowHideNameLabels(Unit foreignUnit)
        {
            if (this.JumpGateNameLabel == 0) {
                x0 = this.JumpGateNameLabel;
                x1 = foreignUnit;
                goto L_215537C;
            }
            t1 = UnityEngine.Component.get_gameObject(this.JumpGateNameLabel);
            if (foreignUnit == 0) {
                x0 = t1;
                goto L_215537C;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(foreignUnit);
            if (t1 == 0) {
                x0 = t2;
                goto L_215537C;
            }
            UnityEngine.GameObject.SetActive(t1, (t2 == 8 ? 1 : 0));
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_215537C;
            }
            t3 = UnityEngine.Component.get_gameObject(this.NameLabel);
            t4 = Pixelfactor.IP.Engine.Unit.get_UnitType(foreignUnit);
            if (t3 == 0) {
                x0 = t4;
                goto L_215537C;
            }
            UnityEngine.GameObject.SetActive(t3, (t4 != 8 ? 1 : 0)); // tail call
            return;
            L_215537C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21558F0 Offset: 0x21558F0
        private void SetNameLabelColor()
        {
            t1 = Pixelfactor.IP.UI.UnitInfoUI.GetNameLabelForUnit(this, this.foreignUnit);
            if (this.LocalUnit == 0) {
                x0 = t1;
                goto L_215593C;
            }
            t2 = Pixelfactor.IP.UI.UnitInfoHelper.GetUnitDisplayColor(this.foreignUnit, MEM64(this.LocalUnit + 0xA8));
            if (t1 == 0) {
                x0 = t2;
                goto L_215593C;
            }
            goto MEM64(MEM64(t1) + 0x2A8); // indirect jump / switch
            L_215593C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2155380 Offset: 0x2155380
        private void UpdateNameLabel()
        {
            if ((*(0x3B0BFB4) & 1) != 0) {
                x20 = this;
                goto L_21553CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            *(0x3B0BFB4) = 1;
            L_21553CC:
            t1 = Pixelfactor.IP.UI.UnitInfoUI.GetNameLabelForUnit(this, this.foreignUnit);
            if (this.foreignUnit == 0) {
                x0 = t1;
                goto L_2155534;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x21 = MEM64(this.foreignUnit + 0xA8);
                goto L_2155400;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x21 = MEM64(this.foreignUnit + 0xA8);
            L_2155400:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                x8 = this.foreignUnit;
                goto L_2155424;
            }
            if (this.foreignUnit == 0) {
                x0 = t2;
                goto L_2155534;
            }
            x0 = t2;
            x21 = 1;
            x8 = this.foreignUnit;
            goto L_215543C;
            L_2155424:
            if (x8 == 0) goto L_2155534;
            if (MEM64(x8 + 0xA8) == 0) goto L_2155534;
            x21 = (MEM32(MEM64(x8 + 0xA8) + 0x1B4) != 2 ? 1 : 0);
            L_215543C:
            if (MEM64(x8 + 0x28) == 0) goto L_2155534;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x24 = MEM32(MEM64(x8 + 0x28) + 0x10);
                goto L_2155460;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = MEM32(MEM64(x8 + 0x28) + 0x10);
            L_2155460:
            if (*(0x3B067FB) != 0) goto L_2155480;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2155480:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2155494;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2155494:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2155534;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (this.engine == 0) {
                x0 = t3;
                goto L_2155534;
            }
            if (MEM64(this.engine + 0x678) == 0) {
                x0 = t3;
                goto L_2155534;
            }
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x20 = (this + 0x88);
                x22 = t3;
                x23 = this.foreignUnit;
                x25 = MEM8(MEM64(this.engine + 0x678) + 0x13B);
                goto L_21554E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x20 = (this + 0x88);
            x22 = t3;
            x23 = this.foreignUnit;
            x25 = MEM8(MEM64(this.engine + 0x678) + 0x13B);
            L_21554E0:
            t4 = Pixelfactor.IP.UnitNamer.GetNameWithFactionAndFleet(x22, x23, (x25 != 0 ? 1 : 0), (x24 > 0x10 ? 1 : 0), x21, x20);
            if (x19 == 0) {
                x0 = t4;
                goto L_2155534;
            }
            goto MEM64(MEM64(x19) + 0x558); // indirect jump / switch
            L_2155534:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21559D8 Offset: 0x21559D8
        public TextMeshProUGUI GetNameLabelForUnit(Unit unit)
        {
            if (unit == 0) {
                x0 = this;
                x1 = unit;
                goto L_2155A0C;
            }
            t1 = Pixelfactor.IP.Engine.Unit.get_UnitType(unit);
            return MEM64(this[(t1 == 8 ? 0x80 : 0x78)]);
            L_2155A0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2155A10 Offset: 0x2155A10
        public void .ctor()
        {
            if ((*(0x3B0BFB5) & 1) != 0) {
                x19 = this;
                x20 = &slot("N/a" /* string literal */);
                goto L_2155A44;
            }
            IL2CPP_RUNTIME_CLASS_INIT("N/a" /* string literal */);
            *(0x3B0BFB5) = 1;
            x20 = &slot("N/a" /* string literal */);
            L_2155A44:
            this.speedValueLerpFaction = 0x41200000;
            this.UnknownText = MEM64(x20);
            IL2CPP_WRITE_BARRIER((this + 0xA8), MEM64(x20));
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
