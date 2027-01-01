// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1852
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public class ActiveBuildStationOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        public BuildStationOrder BuildStationOrder; // 0x50

        // ---- Methods ----

        // RVA: 0x2087EB4 Offset: 0x2087EB4
        protected override void resetTargetPosition()
        {
            if ((*(0x3B0B800) & 1) != 0) {
                x19 = this;
                goto L_2087EE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B800) = 1;
            L_2087EE0:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.resetTargetPosition(this);
            if (this.BuildStationOrder == 0) goto L_2087F90;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.BuildStationOrder + 0x68);
                goto L_2087F10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.BuildStationOrder + 0x68);
            L_2087F10:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2087F84;
            if (this.BuildStationOrder == 0) {
                x0 = t1;
                goto L_2087F90;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2087F90;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToSectorPosition(MEM64(this + 0x38), this, MEM64(this.BuildStationOrder + 0x68), 0);
            if (MEM64(this + 0x38) == 0) goto L_2087F90;
            if (this.BuildStationOrder == 0) goto L_2087F90;
            if (MEM64(this.BuildStationOrder + 0x58) == 0) {
                x0 = MEM64(this.BuildStationOrder + 0x58);
                goto L_2087F90;
            }
            t2 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(this.BuildStationOrder + 0x58));
            if (MEM64(MEM64(this + 0x38) + 0x190) == 0) goto L_2087F90;
            MEM32(MEM64(MEM64(this + 0x38) + 0x190) + 0x18) = (t2 + 0x42480000);
            L_2087F84:
            return;
            L_2087F90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2087F94 Offset: 0x2087F94
        protected override void onFleetReachedTarget()
        {
            if ((*(0x3B0B801) & 1) != 0) {
                x19 = this;
                goto L_2087FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B801) = 1;
            L_2087FF0:
            local_58 = 0;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.onFleetReachedTarget(this);
            if (MEM64(this + 0x38) == 0) goto L_208837C;
            if (this.BuildStationOrder == 0) goto L_208837C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x38) + 0x20);
                x21 = MEM64(this.BuildStationOrder + 0x68);
                goto L_2088030;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x38) + 0x20);
            x21 = MEM64(this.BuildStationOrder + 0x68);
            L_2088030:
            t1 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t1 & 1) == 0) goto L_20881C0;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_208837C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x38)) + 0x1B8))(MEM64(this + 0x38), MEM64(MEM64(MEM64(this + 0x38)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (this.BuildStationOrder == 0) {
                x0 = t2;
                goto L_208837C;
            }
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = MEM32(this.BuildStationOrder + 0x70);
                f12 = MEM32(this.BuildStationOrder + 0x74);
                f13 = MEM32(this.BuildStationOrder + 0x78);
                f8 = f0;
                f9 = f1;
                goto L_2088094;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = MEM32(this.BuildStationOrder + 0x70);
            f12 = MEM32(this.BuildStationOrder + 0x74);
            f13 = MEM32(this.BuildStationOrder + 0x78);
            f8 = f0;
            f9 = f1;
            L_2088094:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                goto L_20880B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_20880B8:
            if (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) >= 0) goto L_20881C0;
            t3 = Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveBuildStationOrder.ValidateCanBuildAtSectorPosition(this, (sp + 0x58));
            if ((t3 & 1) == 0) goto L_20881F0;
            if (this.BuildStationOrder == 0) {
                x0 = t3;
                goto L_208837C;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t3;
                goto L_208837C;
            }
            t4 = Pixelfactor.IP.UI.Screens.BuildMode.BuildModeItemWrapper.GetCost(0, MEM64(MEM64(this + 0x38) + 0x148), MEM64(this.BuildStationOrder + 0x58), MEM64(this.BuildStationOrder + 0x60));
            t5 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.IsAffordableConsideringReserve(this, t4);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2088204;
            }
            if (MEM64(this.BuildStationOrder + 0x58) == 0) {
                x0 = t5;
                goto L_208837C;
            }
            if (this.BuildStationOrder == 0) {
                x0 = t5;
                goto L_208837C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                f10 = MEM32(this.BuildStationOrder + 0x70);
                f8 = MEM32(this.BuildStationOrder + 0x78);
                f9 = MEM32(this.BuildStationOrder + 0x74);
                x20 = MEM32(MEM64(this.BuildStationOrder + 0x58) + 0xE0);
                x21 = t4;
                x22 = MEM64(MEM64(this.BuildStationOrder + 0x58) + 0xC8);
                x23 = MEM64(this.BuildStationOrder + 0x68);
                goto L_2088168;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            f10 = MEM32(this.BuildStationOrder + 0x70);
            f8 = MEM32(this.BuildStationOrder + 0x78);
            f9 = MEM32(this.BuildStationOrder + 0x74);
            x20 = MEM32(MEM64(this.BuildStationOrder + 0x58) + 0xE0);
            x21 = t4;
            x22 = MEM64(MEM64(this.BuildStationOrder + 0x58) + 0xC8);
            x23 = MEM64(this.BuildStationOrder + 0x68);
            L_2088168:
            t6 = Pixelfactor.IP.Engine.WorldHelper.SpawnUnit(x22, x23, 0, 0, (x20 != 1 ? 1 : 0), 0, x6);
            if (this.BuildStationOrder == 0) {
                x0 = t6;
                goto L_208837C;
            }
            if (MEM64(this.BuildStationOrder + 0x60) == 0) {
                x0 = MEM64(this.BuildStationOrder + 0x60);
                x20 = t6;
                goto L_208822C;
            }
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantHelper.InstallComponentsAddCargoAndRename(MEM64(this.BuildStationOrder + 0x60), t6);
            if (t6 != 0) {
                x20 = t6;
                goto L_2088254;
            }
            goto L_208837C;
            L_20881C0:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTargetPosition(this);
            L_20881CC:
            return;
            L_20881F0:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(this, 0);
            goto L_20881CC;
            L_2088204:
            if (this.BuildStationOrder == 0) goto L_208837C;
            if (MEM32(this.BuildStationOrder + 0x54) == 1) goto L_208836C;
            if (MEM32(this.BuildStationOrder + 0x54) != 0) goto L_20881CC;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnIdle(this);
            goto L_20881CC;
            L_208822C:
            if (x20 == 0) goto L_208837C;
            if (MEM64(x20 + 0x88) == 0) {
                x0 = MEM64(x20 + 0x88);
                goto L_208837C;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.InstallDefaultComponents(MEM64(x20 + 0x88), 0);
            if (MEM64(x20 + 0x88) == 0) {
                x0 = MEM64(x20 + 0x88);
                goto L_208837C;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.AddDefaultCargoLoadout(MEM64(x20 + 0x88));
            L_2088254:
            t7 = UnityEngine.Component.get_transform(x20);
            t8 = Pixelfactor.IP.Geometry.RandomYRotation();
            if (t7 == 0) {
                x0 = t8;
                goto L_208837C;
            }
            UnityEngine.Transform.set_localRotation(t7, 0);
            if (MEM64(this + 0x38) == 0) goto L_208837C;
            Pixelfactor.IP.Engine.Unit.set_Faction(x20, MEM64(MEM64(this + 0x38) + 0x148));
            if (MEM64(this + 0x38) == 0) goto L_208837C;
            if (this.BuildStationOrder == 0) goto L_208837C;
            t9 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.get_CreditsSource(this);
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = t9;
                goto L_208837C;
            }
            local_8 = t9;
            local_10 = 0;
            local_0 = 0;
            Pixelfactor.IP.Engine.Factions.Faction.ApplyTransaction(MEM64(MEM64(this + 0x38) + 0x148), (-x21), 15, 0, 0, 0, MEM64(this.BuildStationOrder + 0x58), 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2088300;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2088300:
            if (*(0x3B067FB) != 0) goto L_2088320;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2088320:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_2088334;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_2088334:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_208837C;
            }
            Pixelfactor.IP.Engine.EngineASX.NotifyNewStationConstructionStarted(MEM64(MEM64(x0 + 0xB8) + 0x10), x20, 0);
            t10 = INDIRECT_CALL(MEM64(MEM64(this) + 0x258))(this, 0, MEM64(MEM64(this) + 0x260), x3, x4, x5, x6, x7);
            goto L_20881CC;
            L_208836C:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.InvalidateFromInsufficientCredits(this);
            goto L_20881CC;
            L_208837C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2088380 Offset: 0x2088380
        public bool ValidateCanBuildAtSectorPosition(out string errorMessage)
        {
            if ((*(0x3B0B802) & 1) != 0) {
                x19 = errorMessage;
                x20 = this;
                goto L_20883B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
            *(0x3B0B802) = 1;
            L_20883B8:
            MEM64(errorMessage) = 0;
            IL2CPP_WRITE_BARRIER(errorMessage, 0);
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1A8))(this, MEM64(MEM64(this) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_208843C;
            if (this.BuildStationOrder == 0) {
                x0 = t1;
                goto L_2088454;
            }
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator) + 0xE0) != 0) {
                f10 = MEM32(this.BuildStationOrder + 0x70);
                f8 = MEM32(this.BuildStationOrder + 0x74);
                f9 = MEM32(this.BuildStationOrder + 0x78);
                x20 = MEM64(this.BuildStationOrder + 0x58);
                x21 = MEM64(this.BuildStationOrder + 0x68);
                goto L_208840C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator));
            f10 = MEM32(this.BuildStationOrder + 0x70);
            f8 = MEM32(this.BuildStationOrder + 0x74);
            f9 = MEM32(this.BuildStationOrder + 0x78);
            x20 = MEM64(this.BuildStationOrder + 0x58);
            x21 = MEM64(this.BuildStationOrder + 0x68);
            L_208840C:
            return Pixelfactor.IP.UI.Screens.BuildMode.BuildStationValidator.CanBuild(x20, x21, errorMessage, 0); // tail call
            L_208843C:
            return 0;
            L_2088454:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2088458 Offset: 0x2088458
        public override bool get_IsValid()
        {
            if ((*(0x3B0B803) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2088484;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B803) = 1;
            L_2088484:
            if (this.BuildStationOrder == 0) goto L_2088528;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.BuildStationOrder + 0x58);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20884A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.BuildStationOrder + 0x58);
            x21 = &slot(typeof(UnityEngine.Object));
            L_20884A8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2088518;
            if (this.BuildStationOrder == 0) {
                x0 = t1;
                goto L_2088528;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.BuildStationOrder + 0x68);
                goto L_20884D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.BuildStationOrder + 0x68);
            L_20884D8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2088518;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.BuildStationOrder;
                goto L_2088500;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.BuildStationOrder;
            L_2088500:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_2088518:
            return 0;
            L_2088528:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x208852C Offset: 0x208852C
        public void .ctor()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ctor(this); // tail call
            return;
        }
    }
}
