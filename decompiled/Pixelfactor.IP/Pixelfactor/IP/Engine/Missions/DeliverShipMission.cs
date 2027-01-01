// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Missions
// TypeDefIndex: 1764
// ============================================================================
namespace Pixelfactor.IP.Engine.Missions
{
    public class DeliverShipMission : Mission
    {
        // ---- Fields ----
        public MissionObjective DeliverShipObjective; // 0x88
        public Unit Destination; // 0x90
        public UnitClass UnitClass; // 0x98
        public static string UnitClassEnvVar; // 0x0

        // ---- Methods ----

        // RVA: 0x2075588 Offset: 0x2075588
        public override MissionType get_MissionType()
        {
            return 2;
        }

        // RVA: 0x2075590 Offset: 0x2075590
        public override bool get_ManualCompletionEnabled()
        {
            return 1;
        }

        // RVA: 0x2075598 Offset: 0x2075598
        protected override void OnInit()
        {
            if ((*(0x3B0B718) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20755CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B718) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20755CC:
            Pixelfactor.IP.Engine.Mission.OnInit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x48);
                goto L_20755EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x48);
            L_20755EC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2075650;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.Destination;
                goto L_2075614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.Destination;
            L_2075614:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2075650;
            if (MEM64(this + 0x48) == 0) {
                x0 = t2;
                goto L_207565C;
            }
            if (MEM64(MEM64(this + 0x48) + 0xA0) == 0) {
                x0 = MEM64(MEM64(this + 0x48) + 0xA0);
                goto L_207565C;
            }
            return Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(MEM64(this + 0x48) + 0xA0), this.Destination, 1); // tail call
            L_2075650:
            return;
            L_207565C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2075660 Offset: 0x2075660
        public override bool CanPlayerManualComplete()
        {
            if ((*(0x3B0B719) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2075690;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B719) = 1;
            L_2075690:
            if (MEM64(this + 0x38) == 0) goto L_2075760;
            if (MEM64(MEM64(this + 0x38) + 0x4B0) == 0) goto L_2075760;
            if (MEM64(MEM64(MEM64(this + 0x38) + 0x4B0) + 0x48) == 0) goto L_2075760;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(MEM64(this + 0x38) + 0x4B0) + 0x48) + 0x68);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20756C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(MEM64(this + 0x38) + 0x4B0) + 0x48) + 0x68);
            x23 = &slot(typeof(UnityEngine.Object));
            L_20756C4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_207574C;
            if (x20 == 0) {
                x0 = t1;
                goto L_2075760;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0xE0);
                x22 = this.UnitClass;
                goto L_20756F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20 + 0xE0);
            x22 = this.UnitClass;
            L_20756F4:
            t2 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t2 & 1) == 0) goto L_207574C;
            t3 = Pixelfactor.IP.Engine.Unit.GetRootUnit(x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = this.Destination;
                x20 = t3;
                goto L_2075730;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = this.Destination;
            x20 = t3;
            L_2075730:
            return UnityEngine.Object.op_Equality(x20, x19); // tail call
            L_207574C:
            return 0;
            L_2075760:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2075764 Offset: 0x2075764
        public override void ManualComplete()
        {
            if ((*(0x3B0B71A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2075790;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B71A) = 1;
            L_2075790:
            if (MEM64(this + 0x38) == 0) goto L_207584C;
            if (MEM64(MEM64(this + 0x38) + 0x4B0) == 0) goto L_207584C;
            if (MEM64(MEM64(MEM64(this + 0x38) + 0x4B0) + 0x48) == 0) goto L_207584C;
            Pixelfactor.IP.Engine.Missions.DeliverShipMission.MovePlayerToDock(this, MEM64(MEM64(MEM64(MEM64(this + 0x38) + 0x4B0) + 0x48) + 0x68));
            Pixelfactor.IP.Engine.Missions.DeliverShipMission.GiveCreditsForShipsSale(this, MEM64(MEM64(MEM64(MEM64(this + 0x38) + 0x4B0) + 0x48) + 0x68));
            if (MEM64(MEM64(MEM64(MEM64(this + 0x38) + 0x4B0) + 0x48) + 0x68) == 0) goto L_207584C;
            Pixelfactor.IP.Engine.Unit.SafeDestroy(MEM64(MEM64(MEM64(MEM64(this + 0x38) + 0x4B0) + 0x48) + 0x68));
            Pixelfactor.IP.Engine.Mission.ManualComplete(this);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20757F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20757F8:
            if (*(0x3B067FB) != 0) goto L_2075818;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2075818:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_207582C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_207582C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_207584C;
            }
            Pixelfactor.IP.Engine.EngineASX.SetUIFromPlayerStatus(MEM64(MEM64(x0 + 0xB8) + 0x10), 0); // tail call
            return;
            L_207584C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2075850 Offset: 0x2075850
        private void MovePlayerToDock(Unit deliveredShip)
        {
            if (MEM64(this + 0x38) == 0) {
                x0 = this;
                x1 = deliveredShip;
                goto L_2075894;
            }
            if (MEM64(MEM64(this + 0x38) + 0x4B0) == 0) goto L_2075894;
            if (deliveredShip == 0) goto L_2075894;
            if (MEM64(deliveredShip + 0x88) == 0) {
                x0 = MEM64(deliveredShip + 0x88);
                goto L_2075894;
            }
            t1 = Pixelfactor.IP.Engine.UnitComponentHolder.get_DockUnit(MEM64(deliveredShip + 0x88));
            if (MEM64(MEM64(MEM64(this + 0x38) + 0x4B0) + 0x48) == 0) {
                x0 = t1;
                goto L_2075894;
            }
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(MEM64(MEM64(MEM64(this + 0x38) + 0x4B0) + 0x48), t1); // tail call
            return;
            L_2075894:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2075898 Offset: 0x2075898
        private void GiveCreditsForShipsSale(Unit deliveredShip)
        {
            if ((*(0x3B0B71B) & 1) != 0) {
                x1 = deliveredShip;
                x19 = this;
                x20 = deliveredShip;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Missions.DeliverShipMission));
                goto L_20758D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Missions.DeliverShipMission));
            *(0x3B0B71B) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Missions.DeliverShipMission));
            L_20758D4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20758E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20758E4:
            t1 = Pixelfactor.IP.Engine.Missions.DeliverShipMission.CalculateShipRevenue(deliveredShip);
            if (this.Destination == 0) {
                x0 = t1;
                x4 = this.Destination;
                goto L_2075920;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                x1 = t1;
                x4 = this.Destination;
                goto L_2075920;
            }
            Pixelfactor.IP.Engine.EngineASX.AddCreditsToPlayerFactionWithMsg(MEM64(this + 0x38), t1, 2, MEM64(this.Destination + 0xA8), this.Destination, 0); // tail call
            return;
            L_2075920:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2075924 Offset: 0x2075924
        private static int CalculateShipRevenue(Unit deliveredShip)
        {
            if ((*(0x3B0B71C) & 1) != 0) {
                x0 = deliveredShip;
                x19 = deliveredShip;
                goto L_2075954;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B71C) = 1;
            L_2075954:
            if (deliveredShip == 0) goto L_2075A40;
            t1 = Pixelfactor.IP.Engine.Unit.CalculateCurrentMoneyValue(deliveredShip, 1, 1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = t1;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_207598C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = t1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_207598C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_20759AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_20759AC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20759C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20759C0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2075A40;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) == 0) goto L_2075A40;
            if (MEM8(x21 + 0x7FB) != 0) {
                f8 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) + 0xC4);
                goto L_20759F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            f8 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) + 0xC4);
            x0 = MEM64(x20);
            L_20759F4:
            if (MEM32(x0 + 0xE0) != 0) goto L_2075A04;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_2075A04:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2075A40;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) == 0) goto L_2075A40;
            return Pixelfactor.Maths.RoundUpToInt(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) + 0x28), 0); // tail call
            L_2075A40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2075A44 Offset: 0x2075A44
        public override string GetMissionObjectiveText(MissionObjective objective)
        {
            if ((*(0x3B0B71D) & 1) != 0) {
                x1 = objective;
                x19 = this;
                x20 = objective;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2075AB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Deliver a {0} to {1} in the {2} sector" /* string literal */);
            *(0x3B0B71D) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2075AB8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.DeliverShipObjective;
                goto L_2075ACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.DeliverShipObjective;
            L_2075ACC:
            t1 = UnityEngine.Object.op_Equality(objective, x21);
            if ((t1 & 1) == 0) goto L_2075C88;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2075AF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2075AF8:
            if (*(0x3B067FB) != 0) goto L_2075B18;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2075B18:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2075B2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2075B2C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2075CAC;
            }
            Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColorForPlayerTarget(MEM64(MEM64(x0 + 0xB8) + 0x10), this.Destination);
            if (this.UnitClass == 0) {
                x0 = this.UnitClass;
                goto L_2075CAC;
            }
            t2 = Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(this.UnitClass, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f2;
                f11 = f3;
                f8 = f0;
                f9 = f1;
                x20 = t2;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2075B88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f2;
            f11 = f3;
            f8 = f0;
            f9 = f1;
            x20 = t2;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2075B88:
            if (*(0x3B07B16) != 0) goto L_2075BA8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2075BA8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2075BBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2075BBC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2075CAC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2075CAC;
            t3 = Pixelfactor.IP.UnityRichTextHelper.Color(x20, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = t3;
                x21 = this.Destination;
                goto L_2075C10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = t3;
            x21 = this.Destination;
            L_2075C10:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x21, 0);
            t5 = Pixelfactor.IP.UnityRichTextHelper.Color(t4, 0);
            if (this.Destination == 0) {
                x0 = t5;
                goto L_2075CAC;
            }
            t6 = Pixelfactor.IP.UnityRichTextHelper.ColoredSectorNameForPlayer(MEM64(this.Destination + 0x20));
            return System.String.Format("Deliver a {0} to {1} in the {2} sector" /* string literal */, x20, t5, t6); // tail call
            L_2075C88:
            return Pixelfactor.IP.Engine.Mission.GetMissionObjectiveText(x19, x20); // tail call
            L_2075CAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2075CB0 Offset: 0x2075CB0
        public override string CalculateTitle()
        {
            if ((*(0x3B0B71E) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Missions.DeliverShipMission));
                goto L_2075CE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Missions.DeliverShipMission));
            *(0x3B0B71E) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Missions.DeliverShipMission));
            L_2075CE4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x19 = MEM64(this + 0x20);
                goto L_2075CFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x19 = MEM64(this + 0x20);
            L_2075CFC:
            if (this.UnitClass == 0) goto L_2075D3C;
            t1 = Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(this.UnitClass, 0);
            if (x19 == 0) {
                x0 = t1;
                goto L_2075D3C;
            }
            return System.String.Replace(x19, MEM64(MEM64(x0 + 0xB8)), t1); // tail call
            L_2075D3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2075D40 Offset: 0x2075D40
        public override bool get_IsValid()
        {
            if ((*(0x3B0B71F) & 1) != 0) {
                x19 = this;
                goto L_2075D6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B71F) = 1;
            L_2075D6C:
            t1 = Pixelfactor.IP.Engine.Mission.get_IsValid(this);
            if ((t1 & 1) == 0) goto L_2075DAC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.Destination;
                goto L_2075D98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.Destination;
            L_2075D98:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2075DB4;
            }
            L_2075DAC:
            x0 = 0;
            goto L_2075DC0;
            L_2075DB4:
            if (this.Destination == 0) goto L_2075DCC;
            x0 = MEM8(this.Destination + 0x30);
            L_2075DC0:
            return x0;
            L_2075DCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2075DD0 Offset: 0x2075DD0
        public override void AddWaypointsToList(List<PlayerWaypoint> waypoints)
        {
            if ((*(0x3B0B720) & 1) != 0) {
                x1 = waypoints;
                x19 = waypoints;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2075E1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypoint>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B720) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2075E1C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.Destination;
                goto L_2075E30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.Destination;
            L_2075E30:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2075F0C;
            if (this.Destination == 0) {
                x0 = this.Destination;
                goto L_2075F20;
            }
            if (MEM8(this.Destination + 0x30) == 0) goto L_2075F0C;
            t2 = Pixelfactor.IP.Engine.PlayerWaypoint.FromUnit(this.Destination);
            local_0 = local_60;
            local_8 = local_68;
            local_20 = local_80;
            if (waypoints == 0) {
                x0 = t2;
                goto L_2075F20;
            }
            local_30 = local_60;
            local_38 = local_68;
            local_50 = local_80;
            MEM32(waypoints + 0x1C) = (MEM32(waypoints + 0x1C) + 1);
            if (MEM64(waypoints + 0x10) == 0) {
                x0 = t2;
                goto L_2075F20;
            }
            if (MEM64(waypoints + 0x18) >= MEM32(MEM64(waypoints + 0x10) + 0x18)) {
                x10 = methodof(System.Collections.Generic.List<PlayerWaypoint>.Add());
                goto L_2075EE4;
            }
            MEM32(waypoints + 0x18) = (MEM64(waypoints + 0x18) + 1);
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x40) = local_80;
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x20) = local_60;
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x28) = local_68;
            IL2CPP_WRITE_BARRIER(((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x28), 0);
            goto L_2075F0C;
            L_2075EE4:
            local_60 = local_60;
            local_68 = local_68;
            local_80 = local_80;
            System.Collections.Generic.List<PlayerWaypoint>.AddWithResize(waypoints, (sp + 0x60));
            L_2075F0C:
            return;
            L_2075F20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2075F24 Offset: 0x2075F24
        public void .ctor()
        {
            if ((*(0x3B0B721) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Mission));
                goto L_2075F58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Mission));
            *(0x3B0B721) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Mission));
            L_2075F58:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2075F68;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2075F68:
            Pixelfactor.IP.Engine.Mission.ctor(this); // tail call
            return;
        }

        // RVA: 0x2075F7C Offset: 0x2075F7C
        private static void .cctor()
        {
            if ((*(0x3B0B722) & 1) != 0) {
                x19 = &slot("#UnitClass#" /* string literal */);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.Missions.DeliverShipMission));
                goto L_2075FC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Missions.DeliverShipMission));
            IL2CPP_RUNTIME_CLASS_INIT("#UnitClass#" /* string literal */);
            *(0x3B0B722) = 1;
            x19 = &slot("#UnitClass#" /* string literal */);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Missions.DeliverShipMission));
            L_2075FC0:
            MEM64(MEM64(MEM64(x20) + 0xB8)) = MEM64(x19);
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), MEM64(x19)); // tail call
            return;
        }
    }
}
