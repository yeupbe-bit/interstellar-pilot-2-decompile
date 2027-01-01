// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Missions
// TypeDefIndex: 1760
// ============================================================================
namespace Pixelfactor.IP.Engine.Missions
{
    public class BreakdownMission : Mission
    {
        // ---- Fields ----
        public MissionObjective FlyToShipObjective; // 0x88
        public MissionObjective ReturnToBaseObjective; // 0x90
        public Unit BreakdownUnit; // 0x98
        public Unit BaseUnit; // 0xA0

        // ---- Methods ----

        // RVA: 0x20739D0 Offset: 0x20739D0
        public override MissionType get_MissionType()
        {
            return 4;
        }

        // RVA: 0x20739D8 Offset: 0x20739D8
        protected override void OnInit()
        {
            if ((*(0x3B0B703) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2073A0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B703) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2073A0C:
            Pixelfactor.IP.Engine.Mission.OnInit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x48);
                goto L_2073A2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x48);
            L_2073A2C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2073A90;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.BaseUnit;
                goto L_2073A54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.BaseUnit;
            L_2073A54:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2073A90;
            if (MEM64(this + 0x48) == 0) {
                x0 = t2;
                goto L_2073A9C;
            }
            if (MEM64(MEM64(this + 0x48) + 0xA0) == 0) {
                x0 = MEM64(MEM64(this + 0x48) + 0xA0);
                goto L_2073A9C;
            }
            return Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(MEM64(this + 0x48) + 0xA0), this.BaseUnit, 1); // tail call
            L_2073A90:
            return;
            L_2073A9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2073AA0 Offset: 0x2073AA0
        public override string CalculateTitle()
        {
            if ((*(0x3B0B704) & 1) != 0) {
                x19 = this;
                goto L_2073ACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Recover the {0}" /* string literal */);
            *(0x3B0B704) = 1;
            L_2073ACC:
            if (this.BreakdownUnit == 0) {
                x0 = this.BreakdownUnit;
                goto L_2073B04;
            }
            t1 = Pixelfactor.IP.Engine.Unit.GetClassAndSeriesName(this.BreakdownUnit, 0);
            return System.String.Format("Recover the {0}" /* string literal */, t1); // tail call
            L_2073B04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2073B08 Offset: 0x2073B08
        protected override void update()
        {
            if ((*(0x3B0B705) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2073B60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B705) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2073B60:
            Pixelfactor.IP.Engine.Mission.update(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.BreakdownUnit;
                goto L_2073B80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.BreakdownUnit;
            L_2073B80:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2073CC0;
            if (this.BreakdownUnit == 0) {
                x0 = t1;
                goto L_2073E18;
            }
            if (MEM8(this.BreakdownUnit + 0x30) == 0) goto L_2073CC0;
            if (this.FlyToShipObjective == 0) {
                x0 = t1;
                goto L_2073E18;
            }
            if (MEM8(this.FlyToShipObjective + 0x48) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_2073CE4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_2073BD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2073BD4:
            if (*(0x3B07B16) != 0) goto L_2073BF4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2073BF4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2073C08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2073C08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2073E18;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2073E18;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) == 0) goto L_2073E18;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x20) == 0) goto L_2073E18;
            if (this.BreakdownUnit == 0) goto L_2073E18;
            if (this.BaseUnit == 0) goto L_2073E18;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x20) + 0x1C);
                x20 = MEM64(this.BreakdownUnit + 0x20);
                x21 = MEM64(this.BaseUnit + 0x20);
                goto L_2073C58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x20) + 0x1C);
            x20 = MEM64(this.BreakdownUnit + 0x20);
            x21 = MEM64(this.BaseUnit + 0x20);
            L_2073C58:
            t2 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t2 & 1) == 0) goto L_2073E1C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.BaseUnit;
                x21 = this.BreakdownUnit;
                goto L_2073C80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.BaseUnit;
            x21 = this.BreakdownUnit;
            L_2073C80:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.IsWithinDistanceOf(x21, x20, 0);
            if ((t3 & 1) == 0) goto L_2073E1C;
            if (this.ReturnToBaseObjective == 0) {
                x0 = this.ReturnToBaseObjective;
                goto L_2073E18;
            }
            L_2073CA0:
            Pixelfactor.IP.Engine.MissionObjectives.MissionObjective.Complete(this.ReturnToBaseObjective, 1); // tail call
            return;
            L_2073CC0:
            Pixelfactor.IP.Engine.Mission.Finish(this, 0); // tail call
            return;
            L_2073CE4:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2073E18;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(this + 0x38));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t4;
                goto L_2073D0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t4;
            L_2073D0C:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) goto L_2073E1C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2073D30;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2073D30:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.IsPilottedByPlayer(x20);
            if ((t6 & 1) == 0) goto L_2073E1C;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_2073D50;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_2073D50:
            if (*(0x3B07B16) != 0) goto L_2073D70;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2073D70:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2073D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2073D84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2073E18;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2073E18;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) == 0) goto L_2073E18;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x20) == 0) goto L_2073E18;
            if (x20 == 0) goto L_2073E18;
            if (this.BreakdownUnit == 0) goto L_2073E18;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f8 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x20) + 0x18);
                x21 = MEM64(x20 + 0x20);
                x22 = MEM64(this.BreakdownUnit + 0x20);
                goto L_2073DD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f8 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x20) + 0x18);
            x21 = MEM64(x20 + 0x20);
            x22 = MEM64(this.BreakdownUnit + 0x20);
            L_2073DD0:
            t7 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t7 & 1) == 0) goto L_2073E1C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.BreakdownUnit;
                goto L_2073DF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.BreakdownUnit;
            L_2073DF8:
            t8 = Pixelfactor.IP.Engine.UnitExtensions.IsWithinDistanceOf(x20, x21, 0);
            if ((t8 & 1) == 0) goto L_2073E1C;
            if (this.FlyToShipObjective != 0) goto L_2073CA0;
            x0 = this.FlyToShipObjective;
            L_2073E18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2073E1C:
            return;
        }

        // RVA: 0x2073E34 Offset: 0x2073E34
        public override bool get_IsValid()
        {
            if ((*(0x3B0B706) & 1) != 0) {
                x19 = this;
                goto L_2073E60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B706) = 1;
            L_2073E60:
            t1 = Pixelfactor.IP.Engine.Mission.get_IsValid(this);
            if ((t1 & 1) == 0) goto L_2073EB8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.BaseUnit;
                goto L_2073E8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.BaseUnit;
            L_2073E8C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2073EB8;
            if (this.BaseUnit == 0) {
                x0 = t2;
                goto L_2073EC8;
            }
            x0 = (MEM8(this.BaseUnit + 0x30) != 0 ? 1 : 0);
            goto L_2073EBC;
            L_2073EB8:
            x0 = 0;
            L_2073EBC:
            return x0;
            L_2073EC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2073ECC Offset: 0x2073ECC
        public override void AddWaypointsToList(List<PlayerWaypoint> waypoints)
        {
            if ((*(0x3B0B707) & 1) != 0) {
                x1 = waypoints;
                x19 = waypoints;
                x20 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2073F18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypoint>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B707) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2073F18:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.BreakdownUnit;
                goto L_2073F2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.BreakdownUnit;
            L_2073F2C:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x22 = &slot(methodof(System.Collections.Generic.List<PlayerWaypoint>.Add()));
                goto L_2074008;
            }
            if (this.BreakdownUnit == 0) {
                x0 = this.BreakdownUnit;
                goto L_2074114;
            }
            if (MEM8(this.BreakdownUnit + 0x30) == 0) {
                x0 = this.BreakdownUnit;
                x22 = &slot(methodof(System.Collections.Generic.List<PlayerWaypoint>.Add()));
                goto L_2074008;
            }
            t2 = Pixelfactor.IP.Engine.PlayerWaypoint.FromUnit(this.BreakdownUnit);
            local_0 = local_60;
            local_8 = local_68;
            local_20 = local_80;
            if (waypoints == 0) {
                x0 = t2;
                goto L_2074114;
            }
            local_30 = local_60;
            local_38 = local_68;
            local_50 = local_80;
            MEM32(waypoints + 0x1C) = (MEM32(waypoints + 0x1C) + 1);
            if (MEM64(waypoints + 0x10) == 0) {
                x0 = t2;
                goto L_2074114;
            }
            if (MEM64(waypoints + 0x18) >= MEM32(MEM64(waypoints + 0x10) + 0x18)) {
                x10 = methodof(System.Collections.Generic.List<PlayerWaypoint>.Add());
                x22 = &slot(methodof(System.Collections.Generic.List<PlayerWaypoint>.Add()));
                goto L_2073FE0;
            }
            MEM32(waypoints + 0x18) = (MEM64(waypoints + 0x18) + 1);
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x40) = local_80;
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x20) = local_60;
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x28) = local_68;
            IL2CPP_WRITE_BARRIER(((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x28), 0);
            x22 = &slot(methodof(System.Collections.Generic.List<PlayerWaypoint>.Add()));
            goto L_2074008;
            L_2073FE0:
            local_60 = local_60;
            local_68 = local_68;
            local_80 = local_80;
            System.Collections.Generic.List<PlayerWaypoint>.AddWithResize(waypoints, (sp + 0x60));
            L_2074008:
            if (this.FlyToShipObjective == 0) goto L_2074114;
            if (MEM8(this.FlyToShipObjective + 0x48) == 0) goto L_2074100;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.BaseUnit;
                goto L_207402C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.BaseUnit;
            L_207402C:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_2074100;
            if (this.BaseUnit == 0) {
                x0 = this.BaseUnit;
                goto L_2074114;
            }
            if (MEM8(this.BaseUnit + 0x30) == 0) goto L_2074100;
            t4 = Pixelfactor.IP.Engine.PlayerWaypoint.FromUnit(this.BaseUnit);
            local_0 = local_60;
            local_8 = local_68;
            local_20 = local_80;
            if (waypoints == 0) {
                x0 = t4;
                goto L_2074114;
            }
            local_30 = local_60;
            local_38 = local_68;
            local_50 = local_80;
            MEM32(waypoints + 0x1C) = (MEM32(waypoints + 0x1C) + 1);
            if (MEM64(waypoints + 0x10) == 0) {
                x0 = t4;
                goto L_2074114;
            }
            if (MEM64(waypoints + 0x18) >= MEM32(MEM64(waypoints + 0x10) + 0x18)) {
                x10 = MEM64(x22);
                goto L_20740D8;
            }
            MEM32(waypoints + 0x18) = (MEM64(waypoints + 0x18) + 1);
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x40) = local_80;
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x20) = local_60;
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x28) = local_68;
            IL2CPP_WRITE_BARRIER(((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x28), 0);
            goto L_2074100;
            L_20740D8:
            local_60 = local_60;
            local_68 = local_68;
            local_80 = local_80;
            System.Collections.Generic.List<PlayerWaypoint>.AddWithResize(waypoints, (sp + 0x60));
            L_2074100:
            return;
            L_2074114:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2074118 Offset: 0x2074118
        protected override void OnFinishing(bool accomplished)
        {
            if ((*(0x3B0B708) & 1) != 0) {
                x1 = accomplished;
                x19 = this;
                x20 = accomplished;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2074154;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B708) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2074154:
            Pixelfactor.IP.Engine.Mission.OnFinishing(this, (accomplished & 1));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.BreakdownUnit;
                goto L_2074178;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.BreakdownUnit;
            L_2074178:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20741A8;
            if (this.BreakdownUnit == 0) {
                x0 = this.BreakdownUnit;
                goto L_20741B8;
            }
            Pixelfactor.IP.Engine.Unit.SafeDestroy(this.BreakdownUnit); // tail call
            return;
            L_20741A8:
            return;
            L_20741B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20741BC Offset: 0x20741BC
        public override string GetMissionObjectiveText(MissionObjective objective)
        {
            if ((*(0x3B0B709) & 1) != 0) {
                x1 = objective;
                x19 = this;
                x20 = objective;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_207421C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Fly to the ship in the {0} sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Return to {0} in the {1} sector" /* string literal */);
            *(0x3B0B709) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_207421C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.FlyToShipObjective;
                goto L_2074230;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.FlyToShipObjective;
            L_2074230:
            t1 = UnityEngine.Object.op_Equality(objective, x21);
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_207429C;
            }
            if (this.BreakdownUnit == 0) {
                x0 = t1;
                goto L_2074340;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = MEM64(this.BreakdownUnit + 0x20);
                x20 = &slot("Fly to the ship in the {0} sector" /* string literal */);
                goto L_2074270;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = MEM64(this.BreakdownUnit + 0x20);
            x20 = &slot("Fly to the ship in the {0} sector" /* string literal */);
            L_2074270:
            t2 = Pixelfactor.IP.Engine.TextFormattingHelper.GetColouredSceneName(x19);
            return System.String.Format(MEM64(x20), t2); // tail call
            L_207429C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x19 + 0x90);
                goto L_20742B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x19 + 0x90);
            L_20742B0:
            t3 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t3 & 1) == 0) goto L_2074324;
            t4 = Pixelfactor.IP.Engine.Missions.BreakdownMission.GetFormattedUnitNameAndFaction(t3, MEM64(x19 + 0xA0));
            if (MEM64(x19 + 0xA0) == 0) {
                x0 = t4;
                goto L_2074340;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t4;
                x20 = MEM64(MEM64(x19 + 0xA0) + 0x20);
                x21 = &slot("Return to {0} in the {1} sector" /* string literal */);
                goto L_20742F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t4;
            x20 = MEM64(MEM64(x19 + 0xA0) + 0x20);
            x21 = &slot("Return to {0} in the {1} sector" /* string literal */);
            L_20742F4:
            t5 = Pixelfactor.IP.Engine.TextFormattingHelper.GetColouredSceneName(x20);
            return System.String.Format(MEM64(x21), x19, t5); // tail call
            L_2074324:
            return Pixelfactor.IP.Engine.Mission.GetMissionObjectiveText(x19, x20); // tail call
            L_2074340:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2074344 Offset: 0x2074344
        private string GetFormattedUnitNameAndFaction(Unit unit)
        {
            if ((*(0x3B0B70A) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_20743A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("{0} ({1})" /* string literal */);
            *(0x3B0B70A) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_20743A0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20743B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20743B8:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(unit, 0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_20743E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_20743E0:
            if (*(0x3B067FB) != 0) goto L_2074400;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2074400:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2074414;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2074414:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20744C0;
            }
            Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColorForPlayerTarget(MEM64(MEM64(x0 + 0xB8) + 0x10), unit);
            t2 = Pixelfactor.IP.UnityRichTextHelper.Color(x20, 0);
            if (unit == 0) {
                x0 = t2;
                goto L_20744C0;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x21 = MEM64(unit + 0xA8);
                goto L_207445C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x21 = MEM64(unit + 0xA8);
            L_207445C:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_20744AC;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_20744C0;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(unit + 0xA8));
            return System.String.Format("{0} ({1})" /* string literal */, x20, t4); // tail call
            L_20744AC:
            return x20;
            L_20744C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20744C4 Offset: 0x20744C4
        public void .ctor()
        {
            if ((*(0x3B0B70B) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Mission));
                goto L_20744F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Mission));
            *(0x3B0B70B) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Mission));
            L_20744F8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2074508;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2074508:
            Pixelfactor.IP.Engine.Mission.ctor(this); // tail call
            return;
        }
    }
}
