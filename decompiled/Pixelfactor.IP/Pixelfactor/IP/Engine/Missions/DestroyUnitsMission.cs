// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Missions
// TypeDefIndex: 1765
// ============================================================================
namespace Pixelfactor.IP.Engine.Missions
{
    public class DestroyUnitsMission : Mission
    {
        // ---- Fields ----
        public MissionObjective DestroyShipsObjective; // 0x88
        private bool hasSetGroupHostileToPlayer; // 0x90
        public MissionObjective MainObjective; // 0x98
        private float nextUpdateTIme; // 0xA0
        private Faction targetFaction; // 0xA8
        private Fleet targetGroup; // 0xB0
        private Sector targetSector; // 0xB8
        public List<Unit> TargetUnits; // 0xC0

        // ---- Methods ----

        // RVA: 0x2075FE8 Offset: 0x2075FE8
        public override MissionType get_MissionType()
        {
            return 3;
        }

        // RVA: 0x2075FF0 Offset: 0x2075FF0
        public Sector get_TargetSector()
        {
            return this.targetSector;
        }

        // RVA: 0x2075FF8 Offset: 0x2075FF8
        public void set_TargetSector(Sector value)
        {
            this.targetSector = value;
            IL2CPP_WRITE_BARRIER((this + 0xB8), value); // tail call
            return;
        }

        // RVA: 0x2076000 Offset: 0x2076000
        public Faction get_TargetFaction()
        {
            return this.targetFaction;
        }

        // RVA: 0x2076008 Offset: 0x2076008
        public void set_TargetFaction(Faction value)
        {
            this.targetFaction = value;
            IL2CPP_WRITE_BARRIER((this + 0xA8), value); // tail call
            return;
        }

        // RVA: 0x2076010 Offset: 0x2076010
        public Fleet get_TargetGroup()
        {
            return this.targetGroup;
        }

        // RVA: 0x2076018 Offset: 0x2076018
        public void set_TargetGroup(Fleet value)
        {
            this.targetGroup = value;
            IL2CPP_WRITE_BARRIER((this + 0xB0), value); // tail call
            return;
        }

        // RVA: 0x2076020 Offset: 0x2076020
        public bool get_HasSetGroupHostileToPlayer()
        {
            return this.hasSetGroupHostileToPlayer;
        }

        // RVA: 0x2076028 Offset: 0x2076028
        public void set_HasSetGroupHostileToPlayer(bool value)
        {
            this.hasSetGroupHostileToPlayer = (value & 1);
            return;
        }

        // RVA: 0x2076034 Offset: 0x2076034
        public override void AddWaypointsToList(List<PlayerWaypoint> waypoints)
        {
            if ((*(0x3B0B723) & 1) != 0) {
                x1 = waypoints;
                x19 = waypoints;
                x20 = this;
                x21 = 0x3b0b000;
                goto L_20760B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypoint>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B723) = 1;
            x21 = 0x3b0b000;
            L_20760B8:
            local_38 = 0;
            local_40 = 0;
            local_30 = 0;
            if (this.TargetUnits == 0) {
                x0 = this.TargetUnits;
                goto L_2076248;
            }
            if (MEM32(this.TargetUnits + 0x18) < 1) goto L_2076224;
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.TargetUnits);
            local_30 = local_80;
            local_40 = local_90;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = &slot(methodof(System.Collections.Generic.List<PlayerWaypoint>.Add()));
            x25 = 0x28;
            L_207611C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2076218;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2076140;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2076140:
            t3 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_207611C;
            }
            if (this == 0) {
                x0 = t3;
                goto L_207623C;
            }
            if (MEM8(this + 0x30) == 0) {
                x0 = t3;
                goto L_207611C;
            }
            t4 = Pixelfactor.IP.Engine.PlayerWaypoint.FromUnit(this);
            local_0 = local_80;
            local_8 = local_88;
            local_20 = local_a0;
            if (waypoints == 0) {
                x0 = t4;
                goto L_2076240;
            }
            local_50 = local_80;
            local_58 = local_88;
            local_70 = local_a0;
            MEM32(waypoints + 0x1C) = (MEM32(waypoints + 0x1C) + 1);
            if (MEM64(waypoints + 0x10) == 0) {
                x0 = t4;
                goto L_2076244;
            }
            if (MEM64(waypoints + 0x18) >= MEM32(MEM64(waypoints + 0x10) + 0x18)) {
                x10 = MEM64(x24);
                goto L_20761EC;
            }
            MEM32(waypoints + 0x18) = (MEM64(waypoints + 0x18) + 1);
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * x25)) + 0x40) = local_a0;
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * x25)) + 0x20) = local_80;
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * x25)) + 0x28) = local_88;
            IL2CPP_WRITE_BARRIER(((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * x25)) + 0x28), 0);
            goto L_207611C;
            L_20761EC:
            local_80 = local_80;
            local_88 = local_88;
            local_a0 = local_a0;
            System.Collections.Generic.List<PlayerWaypoint>.AddWithResize(waypoints, (sp + 0x80));
            goto L_207611C;
            L_2076218:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_2076224:
            return;
            L_207623C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2076240:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2076244:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2076248:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2076264;
            L_2076264:
            if (x1 != 1) {
                x19 = x0;
                goto L_207629C;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t5) == 0) goto L_2076224;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_207629C:
            x20 = 0;
            goto L_20762A8;
            L_20762A8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x20 != 0) goto L_20762C0;
            _Unwind_Resume(x19);
            L_20762C0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20762CC Offset: 0x20762CC
        public override string CalculateTitle()
        {
            if ((*(0x3B0B724) & 1) != 0) {
                x19 = this;
                goto L_20762F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Destroy {0} ships" /* string literal */);
            *(0x3B0B724) = 1;
            L_20762F8:
            if (this.targetFaction == 0) {
                x0 = this.targetFaction;
                goto L_207632C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(this.targetFaction);
            return System.String.Format("Destroy {0} ships" /* string literal */, t1); // tail call
            L_207632C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2076330 Offset: 0x2076330
        public override string GetMissionObjectiveText(MissionObjective objective)
        {
            if ((*(0x3B0B725) & 1) != 0) {
                x1 = objective;
                x19 = this;
                x20 = objective;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20763AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Destroy {0} ships in the {1} sector" /* string literal */);
            *(0x3B0B725) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20763AC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.DestroyShipsObjective;
                goto L_20763C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.DestroyShipsObjective;
            L_20763C0:
            t1 = UnityEngine.Object.op_Equality(objective, x21);
            if ((t1 & 1) == 0) goto L_207653C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.targetFaction;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20763F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.targetFaction;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20763F0:
            if (*(0x3B067FB) != 0) goto L_2076410;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2076410:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2076424;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2076424:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2076568;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x21 = t2;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                goto L_2076460;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x21 = t2;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            L_2076460:
            Pixelfactor.IP.Engine.FactionExtensions.GetFactionHostilityColor(x20, x21);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f10 = f2;
                f15 = f3;
                f8 = f0;
                f9 = f1;
                x20 = this.targetSector;
                goto L_2076494;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f10 = f2;
            f15 = f3;
            f8 = f0;
            f9 = f1;
            x20 = this.targetSector;
            L_2076494:
            Pixelfactor.IP.Engine.TextFormattingHelper.GetSectorColourForPlayer(x20);
            if (this.targetFaction == 0) {
                x0 = this.targetFaction;
                goto L_2076568;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(this.targetFaction);
            t4 = Pixelfactor.IP.UnityRichTextHelper.Color(t3, 0);
            if (this.targetSector == 0) {
                x0 = t4;
                goto L_2076568;
            }
            t5 = Pixelfactor.IP.UnityRichTextHelper.Color(MEM64(this.targetSector + 0xB0), 0);
            return System.String.Format("Destroy {0} ships in the {1} sector" /* string literal */, t4, t5); // tail call
            L_207653C:
            return Pixelfactor.IP.Engine.Mission.GetMissionObjectiveText(x19, x20); // tail call
            L_2076568:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207656C Offset: 0x207656C
        protected override void update()
        {
            Pixelfactor.IP.Engine.Mission.update(this);
            if (MEM8(this + 0x54) != 0) goto L_20765D8;
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextUpdateTIme) goto L_20765D8;
            Pixelfactor.IP.Engine.Missions.DestroyUnitsMission.SetGroupHostileToPlayerWhenNeeded(this);
            t2 = UnityEngine.Time.get_time();
            this.nextUpdateTIme = (t2 + ?);
            t3 = Pixelfactor.IP.Engine.Missions.DestroyUnitsMission.EvaluateComplete(this);
            if ((t3 & 1) == 0) goto L_20765D8;
            if (this.MainObjective == 0) {
                x0 = this.MainObjective;
                goto L_20765E0;
            }
            Pixelfactor.IP.Engine.MissionObjectives.MissionObjective.Complete(this.MainObjective, 1); // tail call
            return;
            L_20765D8:
            return;
            L_20765E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2076A2C Offset: 0x2076A2C
        protected override void OnAbortedMission()
        {
            if ((*(0x3B0B726) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2076A60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B726) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2076A60:
            Pixelfactor.IP.Engine.Mission.OnAbortedMission(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.targetGroup;
                goto L_2076A80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.targetGroup;
            L_2076A80:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2076AB0;
            if (this.targetGroup == 0) {
                x0 = this.targetGroup;
                goto L_2076ABC;
            }
            Pixelfactor.IP.Engine.Fleet.ClearOrders(this.targetGroup);
            if (this.targetGroup == 0) goto L_2076ABC;
            MEM8(this.targetGroup + 0xB8) = 0;
            L_2076AB0:
            return;
            L_2076ABC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20765E4 Offset: 0x20765E4
        private void SetGroupHostileToPlayerWhenNeeded()
        {
            if ((*(0x3B0B727) & 1) != 0) {
                x19 = this;
                goto L_207662C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B727) = 1;
            L_207662C:
            if (this.hasSetGroupHostileToPlayer != 0) goto L_2076858;
            if (this.TargetUnits == 0) {
                x0 = this.TargetUnits;
                goto L_2076874;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(this.TargetUnits, 0);
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_2076874;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(this + 0x38));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = t2;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2076688;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = t2;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2076688:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_2076858;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20766AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20766AC:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_2076858;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2076874;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalPlayerSector(MEM64(this + 0x38));
            if (x20 == 0) {
                x0 = t5;
                goto L_2076874;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = t5;
                x23 = MEM64(x20 + 0x20);
                goto L_20766EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = t5;
            x23 = MEM64(x20 + 0x20);
            L_20766EC:
            t6 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t6 & 1) == 0) goto L_2076858;
            t7 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1B8))(x20, MEM64(MEM64(x20) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (x21 == 0) {
                x0 = t7;
                goto L_2076874;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x1B8))(x21, MEM64(MEM64(x21) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_207675C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_207675C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                x0 = typeof(System.Math);
                goto L_2076780;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_2076780:
            if (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) >= 0) goto L_2076858;
            if (MEM64(this + 0x38) == 0) goto L_2076874;
            if (MEM64(MEM64(this + 0x38) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x4B0);
                goto L_2076874;
            }
            t9 = Pixelfactor.IP.Engine.GamePlayer.get_Faction(MEM64(MEM64(this + 0x38) + 0x4B0));
            if (MEM64(x20 + 0xA8) == 0) {
                x0 = t9;
                goto L_2076874;
            }
            t10 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(x20 + 0xA8), t9);
            if ((t10 & 1) != 0) goto L_207680C;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2076874;
            }
            t11 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(this + 0x38));
            if (MEM64(x20 + 0xA8) == 0) {
                x0 = t11;
                goto L_2076874;
            }
            Pixelfactor.IP.Engine.Factions.Faction.SetAsHostileTo(MEM64(x20 + 0xA8), t11, 0, 0);
            L_207680C:
            t12 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(x20);
            if (t12 == 0) {
                x0 = t12;
                goto L_2076874;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t12;
                goto L_2076874;
            }
            if (MEM64(MEM64(this + 0x38) + 0x2B8) == 0) {
                x0 = t12;
                goto L_2076874;
            }
            if (MEM64(t12 + 0x58) == 0) {
                x0 = MEM64(t12 + 0x58);
                goto L_2076874;
            }
            Pixelfactor.IP.Engine.Person.RaiseDialogEventRandomly(MEM64(t12 + 0x58), MEM64(MEM64(MEM64(this + 0x38) + 0x2B8) + 0xA0), 0, 0, 0);
            this.hasSetGroupHostileToPlayer = 1;
            L_2076858:
            return;
            L_2076874:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2076878 Offset: 0x2076878
        private bool EvaluateComplete()
        {
            if ((*(0x3B0B728) & 1) != 0) {
                x19 = this;
                goto L_20768DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B728) = 1;
            L_20768DC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.TargetUnits == 0) {
                x0 = this.TargetUnits;
                goto L_207699C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.TargetUnits);
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x22 = &slot(typeof(UnityEngine.Object));
            L_2076918:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_207696C;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_207693C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_207693C:
            t3 = UnityEngine.Object.op_Inequality(this, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2076918;
            }
            if (this == 0) {
                x0 = t3;
                goto L_2076998;
            }
            t4 = Pixelfactor.IP.Engine.Unit.get_IsDestroyed(this);
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_2076918;
            }
            x0 = t4;
            x19 = 4;
            goto L_2076970;
            L_207696C:
            x19 = 5;
            L_2076970:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_207697C:
            return (x19 != 4 ? 1 : 0);
            L_2076998:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_207699C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20769B0;
            L_20769B0:
            if (x1 != 1) {
                x19 = x0;
                goto L_20769EC;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) != 0) {
                x20 = MEM64(t5);
                goto L_20769F4;
            }
            x19 = 0;
            goto L_207697C;
            L_20769EC:
            x20 = 0;
            goto L_2076A00;
            L_20769F4:
            il2cpp_helper_0xAF5570(x20);
            x19 = x0;
            L_2076A00:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_2076A20;
            _Unwind_Resume(x19);
            L_2076A20:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2076AC0 Offset: 0x2076AC0
        public void .ctor()
        {
            if ((*(0x3B0B729) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<Unit>));
                goto L_2076B0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Mission));
            *(0x3B0B729) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<Unit>));
            L_2076B0C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2076B6C;
            System.Collections.Generic.List<object>.ctor(x0, 8);
            this.TargetUnits = x0;
            IL2CPP_WRITE_BARRIER((this + 0xC0), x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Mission) + 0xE0) != 0) goto L_2076B58;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Mission));
            L_2076B58:
            Pixelfactor.IP.Engine.Mission.ctor(this); // tail call
            return;
            L_2076B6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
