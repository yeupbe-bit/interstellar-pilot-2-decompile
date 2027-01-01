// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Missions
// TypeDefIndex: 1762
// ============================================================================
namespace Pixelfactor.IP.Engine.Missions
{
    public class CourierMission : Mission
    {
        // ---- Fields ----
        public CargoBayItem CargoItem; // 0x88
        public MissionObjective DeliverObjective; // 0x90
        public Unit DestinationUnit; // 0x98
        private bool hasPlayerPickedUpCargo; // 0xA0
        public MissionObjective PickupObjective; // 0xA8
        public Unit PickupUnit; // 0xB0

        // ---- Methods ----

        // RVA: 0x2074544 Offset: 0x2074544
        public override MissionType get_MissionType()
        {
            return 1;
        }

        // RVA: 0x207454C Offset: 0x207454C
        public override bool get_ManualCompletionEnabled()
        {
            return 1;
        }

        // RVA: 0x2074554 Offset: 0x2074554
        public bool get_HasPlayerPickedUpCargo()
        {
            return this.hasPlayerPickedUpCargo;
        }

        // RVA: 0x207455C Offset: 0x207455C
        public void set_HasPlayerPickedUpCargo(bool value)
        {
            this.hasPlayerPickedUpCargo = (value & 1);
            return;
        }

        // RVA: 0x2074568 Offset: 0x2074568
        public override void GetMissionOptions(List<MissionOption> options)
        {
            if ((*(0x3B0B70C) & 1) != 0) {
                x19 = options;
                x20 = this;
                goto L_20745C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionOption>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Pickup Cargo" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("MsgPickupCargo" /* string literal */);
            *(0x3B0B70C) = 1;
            L_20745C4:
            Pixelfactor.IP.Engine.Mission.GetMissionOptions(this, options);
            if (this.hasPlayerPickedUpCargo != 0) goto L_20746F8;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_207470C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerRootUnit(MEM64(this + 0x38));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = this.PickupUnit;
                x22 = t1;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2074610;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = this.PickupUnit;
            x22 = t1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2074610:
            t2 = UnityEngine.Object.op_Equality(x22, x21);
            if ((t2 & 1) == 0) goto L_20746F8;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_207470C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(this + 0x38));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.PickupUnit;
                x21 = t3;
                goto L_2074650;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.PickupUnit;
            x21 = t3;
            L_2074650:
            t4 = UnityEngine.Object.op_Inequality(x21, x20);
            if ((t4 & 1) == 0) goto L_20746F8;
            local_0 = 0;
            local_8 = 0;
            Pixelfactor.IP.Engine.MissionOption.ctor(sp, "Pickup Cargo" /* string literal */, "MsgPickupCargo" /* string literal */);
            if (options == 0) goto L_207470C;
            MEM32(options + 0x1C) = (MEM32(options + 0x1C) + 1);
            if (MEM64(options + 0x10) == 0) {
                x1 = 0;
                x2 = 0;
                goto L_207470C;
            }
            if (MEM64(options + 0x18) >= MEM32(MEM64(options + 0x10) + 0x18)) {
                x1 = 0;
                x2 = 0;
                x9 = methodof(System.Collections.Generic.List<MissionOption>.Add());
                goto L_20746E4;
            }
            MEM32(options + 0x18) = (MEM64(options + 0x18) + 1);
            MEM64((MEM64(options + 0x10) + MEM64(options + 0x18)) + 0x20) = 0;
            MEM64(((MEM64(options + 0x10) + MEM64(options + 0x18)) + 0x20) + 0x8) = 0;
            IL2CPP_WRITE_BARRIER(((MEM64(options + 0x10) + MEM64(options + 0x18)) + 0x20), 0);
            goto L_20746F8;
            L_20746E4:
            System.Collections.Generic.List<MissionOption>.AddWithResize(options, x1);
            L_20746F8:
            return;
            L_207470C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2074710 Offset: 0x2074710
        protected override void OnInit()
        {
            if ((*(0x3B0B70D) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2074744;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B70D) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2074744:
            Pixelfactor.IP.Engine.Mission.OnInit(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x48);
                goto L_2074764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x48);
            L_2074764:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2074810;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.PickupUnit;
                goto L_207478C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.PickupUnit;
            L_207478C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20747C0;
            if (MEM64(this + 0x48) == 0) {
                x0 = t2;
                goto L_207481C;
            }
            if (MEM64(MEM64(this + 0x48) + 0xA0) == 0) {
                x0 = MEM64(MEM64(this + 0x48) + 0xA0);
                goto L_207481C;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(MEM64(this + 0x48) + 0xA0), this.PickupUnit, 1);
            L_20747C0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.DestinationUnit;
                goto L_20747D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.DestinationUnit;
            L_20747D4:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_2074810;
            if (MEM64(this + 0x48) == 0) {
                x0 = t3;
                goto L_207481C;
            }
            if (MEM64(MEM64(this + 0x48) + 0xA0) == 0) {
                x0 = MEM64(MEM64(this + 0x48) + 0xA0);
                goto L_207481C;
            }
            return Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(MEM64(this + 0x48) + 0xA0), this.DestinationUnit, 1); // tail call
            L_2074810:
            return;
            L_207481C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2074820 Offset: 0x2074820
        public override string CalculateTitle()
        {
            if ((*(0x3B0B70E) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2074858;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("{0} - {1}x {2}" /* string literal */);
            *(0x3B0B70E) = 1;
            L_2074858:
            if (this.CargoItem == 0) goto L_20748BC;
            local_c = MEM32(this.CargoItem + 0x18);
            il2cpp_helper_0xB0EA88(typeof(int));
            if (this.CargoItem == 0) goto L_20748BC;
            if (MEM64(this.CargoItem + 0x10) == 0) goto L_20748BC;
            t1 = System.String.Format("{0} - {1}x {2}" /* string literal */, MEM64(this + 0x20), x0, MEM64(MEM64(this.CargoItem + 0x10) + 0x30));
            return t1;
            L_20748BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20748C0 Offset: 0x20748C0
        public override bool CanPlayerManualComplete()
        {
            if ((*(0x3B0B70F) & 1) != 0) {
                x19 = this;
                goto L_20748EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B70F) = 1;
            L_20748EC:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_207498C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerRootUnit(MEM64(this + 0x38));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.DestinationUnit;
                x21 = t1;
                goto L_2074920;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.DestinationUnit;
            x21 = t1;
            L_2074920:
            t2 = UnityEngine.Object.op_Equality(x21, x20);
            if ((t2 & 1) == 0) goto L_207497C;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_207498C;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(this + 0x38));
            if (t3 == 0) {
                x0 = t3;
                goto L_207498C;
            }
            if (MEM64(t3 + 0x88) == 0) {
                x0 = t3;
                goto L_207498C;
            }
            if (this.CargoItem == 0) {
                x0 = t3;
                goto L_207498C;
            }
            if (MEM64(MEM64(t3 + 0x88) + 0xC8) == 0) {
                x0 = MEM64(MEM64(t3 + 0x88) + 0xC8);
                goto L_207498C;
            }
            t4 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.HasCargo(MEM64(MEM64(t3 + 0x88) + 0xC8), MEM64(this.CargoItem + 0x10), MEM32(this.CargoItem + 0x18));
            if ((t4 & 1) == 0) goto L_207497C;
            x0 = 1;
            goto L_2074980;
            L_207497C:
            x0 = 0;
            L_2074980:
            return x0;
            L_207498C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2074990 Offset: 0x2074990
        public override void ManualComplete()
        {
            if ((*(0x3B0B710) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20749C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B710) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20749C8:
            Pixelfactor.IP.Engine.Missions.CourierMission.RemoveCargoFromPlayer(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20749E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20749E0:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_2074A00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_2074A00:
            if (MEM32(MEM64(x20) + 0xE0) == 0) {
                x0 = MEM64(x20);
                goto L_2074A18;
            }
            x0 = MEM64(x20);
            x21 = MEM64(MEM64(MEM64(x20) + 0xB8) + 0x10);
            goto L_2074A44;
            L_2074A18:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM8(x22 + 0x7FB) != 0) {
                x0 = MEM64(x20);
                x21 = MEM64(MEM64(MEM64(x20) + 0xB8) + 0x10);
                goto L_2074A44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x22 + 0x7FB) = 1;
            x0 = MEM64(x20);
            x21 = MEM64(MEM64(MEM64(x20) + 0xB8) + 0x10);
            L_2074A44:
            if (MEM32(x0 + 0xE0) != 0) goto L_2074A54;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_2074A54:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2074ABC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_2074ABC;
            }
            t2 = UnityEngine.Component.get_transform(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2074ABC;
            }
            t3 = UnityEngine.Transform.get_position(t2);
            if (x21 == 0) {
                x0 = t3;
                goto L_2074ABC;
            }
            Pixelfactor.IP.Engine.EngineASX.PlayCollectCargoAudio(x21, 0);
            if (this.DeliverObjective == 0) {
                x0 = this.DeliverObjective;
                goto L_2074ABC;
            }
            Pixelfactor.IP.Engine.MissionObjectives.MissionObjective.Complete(this.DeliverObjective, 1);
            Pixelfactor.IP.Engine.Mission.ManualComplete(this); // tail call
            return;
            L_2074ABC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2074AC0 Offset: 0x2074AC0
        private void RemoveCargoFromPlayer()
        {
            if (this.CargoItem == 0) {
                x0 = this;
                goto L_2074AF0;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2074AF0;
            }
            Pixelfactor.IP.Engine.EngineASX.TransferToPlayerCargoWithMsg(MEM64(this + 0x38), MEM64(this.CargoItem + 0x10), (-MEM32(this.CargoItem + 0x18)), 1); // tail call
            return;
            L_2074AF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2074AF4 Offset: 0x2074AF4
        public override bool get_IsValid()
        {
            t1 = Pixelfactor.IP.Engine.Mission.get_IsValid(this);
            if ((t1 & 1) == 0) goto L_2074B30;
            if (this.PickupObjective == 0) {
                x0 = t1;
                goto L_2074B44;
            }
            if (MEM8(this.PickupObjective + 0x48) != 0) {
                x19 = this;
                goto L_2074B24;
            }
            t2 = Pixelfactor.IP.Engine.Missions.CourierMission.InvalidPickupUnit(this);
            if ((t2 & 1) != 0) goto L_2074B30;
            L_2074B24:
            t3 = Pixelfactor.IP.Engine.Missions.CourierMission.InvalidDestinationUnit(this);
            if ((t3 & 1) == 0) goto L_2074B38;
            L_2074B30:
            x0 = 0;
            goto L_2074B3C;
            L_2074B38:
            x0 = 1;
            L_2074B3C:
            return x0;
            L_2074B44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2074BD0 Offset: 0x2074BD0
        private bool InvalidDestinationUnit()
        {
            if ((*(0x3B0B711) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2074C04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B711) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2074C04:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.DestinationUnit;
                goto L_2074C18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.DestinationUnit;
            L_2074C18:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2074C34;
            }
            x0 = 1;
            goto L_2074C48;
            L_2074C34:
            if (this.DestinationUnit == 0) goto L_2074C54;
            x0 = (MEM8(this.DestinationUnit + 0x30) == 0 ? 1 : 0);
            L_2074C48:
            return x0;
            L_2074C54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2074B48 Offset: 0x2074B48
        private bool InvalidPickupUnit()
        {
            if ((*(0x3B0B712) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2074B7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B712) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2074B7C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.PickupUnit;
                goto L_2074B90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.PickupUnit;
            L_2074B90:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2074BAC;
            }
            x0 = 1;
            goto L_2074BC0;
            L_2074BAC:
            if (this.PickupUnit == 0) goto L_2074BCC;
            x0 = (MEM8(this.PickupUnit + 0x30) == 0 ? 1 : 0);
            L_2074BC0:
            return x0;
            L_2074BCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2074C58 Offset: 0x2074C58
        public override void AddWaypointsToList(List<PlayerWaypoint> waypoints)
        {
            if ((*(0x3B0B713) & 1) != 0) {
                x1 = waypoints;
                x19 = waypoints;
                x20 = this;
                goto L_2074C9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypoint>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B713) = 1;
            L_2074C9C:
            if (this.hasPlayerPickedUpCargo == 0) {
                x22 = &slot(methodof(System.Collections.Generic.List<PlayerWaypoint>.Add()));
                x8 = &slot(typeof(UnityEngine.Object));
                goto L_2074CE8;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = this.DestinationUnit;
                x22 = &slot(methodof(System.Collections.Generic.List<PlayerWaypoint>.Add()));
                goto L_2074CC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = this.DestinationUnit;
            x22 = &slot(methodof(System.Collections.Generic.List<PlayerWaypoint>.Add()));
            L_2074CC8:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2074DD0;
            if (this.DestinationUnit != 0) {
                x0 = this.DestinationUnit;
                goto L_2074D18;
            }
            x0 = this.DestinationUnit;
            goto L_2074DE4;
            L_2074CE8:
            if (MEM32(MEM64(x8) + 0xE0) != 0) {
                x21 = this.PickupUnit;
                goto L_2074CFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x8));
            x21 = this.PickupUnit;
            L_2074CFC:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2074DD0;
            if (this.PickupUnit == 0) {
                x0 = this.PickupUnit;
                goto L_2074DE4;
            }
            x0 = this.PickupUnit;
            L_2074D18:
            if (MEM8(x0 + 0x30) == 0) goto L_2074DD0;
            t3 = Pixelfactor.IP.Engine.PlayerWaypoint.FromUnit(x0);
            local_0 = local_60;
            local_8 = local_68;
            local_20 = local_80;
            if (waypoints == 0) {
                x0 = t3;
                goto L_2074DE4;
            }
            local_30 = local_60;
            local_38 = local_68;
            local_50 = local_80;
            MEM32(waypoints + 0x1C) = (MEM32(waypoints + 0x1C) + 1);
            if (MEM64(waypoints + 0x10) == 0) {
                x0 = t3;
                goto L_2074DE4;
            }
            if (MEM64(waypoints + 0x18) >= MEM32(MEM64(waypoints + 0x10) + 0x18)) {
                x10 = MEM64(x22);
                goto L_2074DA8;
            }
            MEM32(waypoints + 0x18) = (MEM64(waypoints + 0x18) + 1);
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x40) = local_80;
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x20) = local_60;
            MEM64((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x28) = local_68;
            IL2CPP_WRITE_BARRIER(((MEM64(waypoints + 0x10) + (MEM64(waypoints + 0x18) * 0x28)) + 0x28), 0);
            goto L_2074DD0;
            L_2074DA8:
            local_60 = local_60;
            local_68 = local_68;
            local_80 = local_80;
            System.Collections.Generic.List<PlayerWaypoint>.AddWithResize(waypoints, (sp + 0x60));
            L_2074DD0:
            return;
            L_2074DE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2074DE8 Offset: 0x2074DE8
        public override string GetMissionObjectiveText(MissionObjective objective)
        {
            if ((*(0x3B0B714) & 1) != 0) {
                x1 = objective;
                x19 = this;
                x20 = objective;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2074E58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Pickup {0}x {1} at {2} in the {3} sector" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Deliver {0}x {1} to {2} in the {3} sector" /* string literal */);
            *(0x3B0B714) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2074E58:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.PickupObjective;
                goto L_2074E6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.PickupObjective;
            L_2074E6C:
            t1 = UnityEngine.Object.op_Equality(objective, x21);
            if ((t1 & 1) == 0) {
                x22 = &slot(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
                x24 = &slot(typeof(object[]));
                goto L_2074FD8;
            }
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (this.CargoItem == 0) goto L_2075194;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = x0;
                x21 = MEM32(this.CargoItem + 0x18);
                goto L_2074EBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = x0;
            x21 = MEM32(this.CargoItem + 0x18);
            L_2074EBC:
            t2 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCargoAmount(x21);
            if (x20 == 0) {
                x0 = t2;
                goto L_2075194;
            }
            if (t2 == 0) {
                x0 = t2;
                x21 = t2;
                goto L_2074EE8;
            }
            il2cpp_helper_0xB0EA84(t2);
            if (x0 == 0) goto L_207519C;
            x21 = t2;
            L_2074EE8:
            if (MEM32(x20 + 0x18) == 0) goto L_2075198;
            MEM64(x20 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x21);
            if (this.CargoItem == 0) goto L_2075194;
            if (MEM64(this.CargoItem + 0x10) == 0) {
                x0 = MEM64(this.CargoItem + 0x10);
                goto L_2075194;
            }
            t3 = Pixelfactor.IP.Engine.CargoClass.GetShortNameElseLong(MEM64(this.CargoItem + 0x10));
            if (t3 == 0) {
                x0 = t3;
                x21 = t3;
                goto L_2074F34;
            }
            il2cpp_helper_0xB0EA84(t3);
            if (x0 == 0) goto L_207519C;
            x21 = t3;
            L_2074F34:
            if (MEM32(x20 + 0x18) <= 1) goto L_2075198;
            MEM64(x20 + 0x28) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), x21);
            t4 = Pixelfactor.IP.Engine.Missions.CourierMission.GetFormattedUnitName(x0, this.PickupUnit);
            if (t4 == 0) {
                x0 = t4;
                x21 = t4;
                goto L_2074F74;
            }
            il2cpp_helper_0xB0EA84(t4);
            if (x0 == 0) goto L_207519C;
            x21 = t4;
            L_2074F74:
            if (MEM32(x20 + 0x18) <= 2) goto L_2075198;
            MEM64(x20 + 0x30) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x30), x21);
            if (this.PickupUnit == 0) goto L_2075194;
            t5 = Pixelfactor.IP.UnityRichTextHelper.ColoredSectorNameForPlayer(MEM64(this.PickupUnit + 0x20));
            if (t5 == 0) {
                x0 = t5;
                x19 = t5;
                goto L_2074FC0;
            }
            il2cpp_helper_0xB0EA84(t5);
            if (x0 == 0) goto L_207519C;
            x19 = t5;
            L_2074FC0:
            if (MEM32(x20 + 0x18) <= 3) goto L_2075198;
            x21 = &slot("Pickup {0}x {1} at {2} in the {3} sector" /* string literal */);
            goto L_2075144;
            L_2074FD8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x19 + 0x90);
                goto L_2074FEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x19 + 0x90);
            L_2074FEC:
            t6 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t6 & 1) == 0) goto L_2075174;
            il2cpp_helper_0xB0E9F0(MEM64(x24));
            if (MEM64(x19 + 0x88) == 0) goto L_2075194;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = x0;
                x21 = MEM32(MEM64(x19 + 0x88) + 0x18);
                goto L_207502C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = x0;
            x21 = MEM32(MEM64(x19 + 0x88) + 0x18);
            L_207502C:
            t7 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCargoAmount(x21);
            if (x20 == 0) {
                x0 = t7;
                goto L_2075194;
            }
            if (t7 == 0) {
                x0 = t7;
                x21 = t7;
                goto L_2075058;
            }
            il2cpp_helper_0xB0EA84(t7);
            if (x0 == 0) goto L_207519C;
            x21 = t7;
            L_2075058:
            if (MEM32(x20 + 0x18) == 0) goto L_2075198;
            MEM64(x20 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x21);
            if (MEM64(x19 + 0x88) == 0) goto L_2075194;
            if (MEM64(MEM64(x19 + 0x88) + 0x10) == 0) {
                x0 = MEM64(MEM64(x19 + 0x88) + 0x10);
                goto L_2075194;
            }
            t8 = Pixelfactor.IP.Engine.CargoClass.GetShortNameElseLong(MEM64(MEM64(x19 + 0x88) + 0x10));
            if (t8 == 0) {
                x0 = t8;
                x21 = t8;
                goto L_20750A4;
            }
            il2cpp_helper_0xB0EA84(t8);
            if (x0 == 0) goto L_207519C;
            x21 = t8;
            L_20750A4:
            if (MEM32(x20 + 0x18) <= 1) goto L_2075198;
            MEM64(x20 + 0x28) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), x21);
            t9 = Pixelfactor.IP.Engine.Missions.CourierMission.GetFormattedUnitName(x0, MEM64(x19 + 0x98));
            if (t9 == 0) {
                x0 = t9;
                x21 = t9;
                goto L_20750E4;
            }
            il2cpp_helper_0xB0EA84(t9);
            if (x0 == 0) goto L_207519C;
            x21 = t9;
            L_20750E4:
            if (MEM32(x20 + 0x18) <= 2) goto L_2075198;
            MEM64(x20 + 0x30) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x30), x21);
            if (MEM64(x19 + 0x98) == 0) goto L_2075194;
            t10 = Pixelfactor.IP.UnityRichTextHelper.ColoredSectorNameForPlayer(MEM64(MEM64(x19 + 0x98) + 0x20));
            if (t10 == 0) {
                x0 = t10;
                x19 = t10;
                goto L_2075130;
            }
            il2cpp_helper_0xB0EA84(t10);
            if (x0 == 0) goto L_207519C;
            x19 = t10;
            L_2075130:
            if (MEM32(x20 + 0x18) <= 3) goto L_2075198;
            x21 = &slot("Deliver {0}x {1} to {2} in the {3} sector" /* string literal */);
            L_2075144:
            MEM64(x20 + 0x38) = x19;
            IL2CPP_WRITE_BARRIER((x20 + 0x38), x19);
            return System.String.Format(MEM64(x21), x20); // tail call
            L_2075174:
            return Pixelfactor.IP.Engine.Mission.GetMissionObjectiveText(x19, x20); // tail call
            L_2075194:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2075198:
            il2cpp_helper_0xB0EBC8(x0);
            L_207519C:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x20751A8 Offset: 0x20751A8
        private string GetFormattedUnitName(Unit unit)
        {
            if ((*(0x3B0B715) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_2075204;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("{0} ({1})" /* string literal */);
            *(0x3B0B715) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2075204:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_207521C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_207521C:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(unit, 0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_2075244;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_2075244:
            if (*(0x3B067FB) != 0) goto L_2075264;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2075264:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2075278;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2075278:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2075324;
            }
            Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColorForPlayerTarget(MEM64(MEM64(x0 + 0xB8) + 0x10), unit);
            t2 = Pixelfactor.IP.UnityRichTextHelper.Color(x20, 0);
            if (unit == 0) {
                x0 = t2;
                goto L_2075324;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x21 = MEM64(unit + 0xA8);
                goto L_20752C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x21 = MEM64(unit + 0xA8);
            L_20752C0:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_2075310;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = MEM64(unit + 0xA8);
                goto L_2075324;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(unit + 0xA8));
            return System.String.Format("{0} ({1})" /* string literal */, x20, t4); // tail call
            L_2075310:
            return x20;
            L_2075324:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2075328 Offset: 0x2075328
        public void MsgPickupCargo()
        {
            if ((*(0x3B0B716) & 1) != 0) {
                x19 = this;
                goto L_2075360;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT("Insufficient cargo space" /* string literal */);
            *(0x3B0B716) = 1;
            L_2075360:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2075510;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(this + 0x38));
            if (t1 == 0) {
                x0 = t1;
                goto L_2075510;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(t1);
            if (this.CargoItem == 0) {
                x0 = t2;
                goto L_2075510;
            }
            if (t2 == 0) {
                x0 = t2;
                goto L_2075510;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.GetFreeSpaceFor(t2, MEM64(this.CargoItem + 0x10));
            if (this.CargoItem == 0) {
                x0 = t3;
                x1 = this.CargoItem;
                goto L_2075510;
            }
            if (t3 >= MEM32(this.CargoItem + 0x18)) {
                x1 = this.CargoItem;
                goto L_2075410;
            }
            if (*(0x3B067FC) != 0) {
                x1 = this.CargoItem;
                goto L_20753C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_20753C8:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8));
                goto L_2075510;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), "Insufficient cargo space" /* string literal */, 1, 0, 1, 0, 0x202); // tail call
            return;
            L_2075410:
            MEM8(x19 + 0xA0) = 1;
            if (MEM64(x19 + 0x38) == 0) {
                x0 = MEM64(x19 + 0x38);
                goto L_2075510;
            }
            Pixelfactor.IP.Engine.EngineASX.TransferToPlayerCargoWithMsg(MEM64(x19 + 0x38), x1, 1);
            if (MEM64(x19 + 0xA8) == 0) {
                x0 = MEM64(x19 + 0xA8);
                goto L_2075510;
            }
            Pixelfactor.IP.Engine.MissionObjectives.MissionObjective.Complete(MEM64(x19 + 0xA8), 1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2075458;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2075458:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_2075478;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_2075478:
            if (MEM32(MEM64(x20) + 0xE0) == 0) {
                x0 = MEM64(x20);
                goto L_2075490;
            }
            x0 = MEM64(x20);
            x19 = MEM64(MEM64(MEM64(x20) + 0xB8) + 0x10);
            goto L_20754BC;
            L_2075490:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM8(x21 + 0x7FB) != 0) {
                x0 = MEM64(x20);
                x19 = MEM64(MEM64(MEM64(x20) + 0xB8) + 0x10);
                goto L_20754BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            x0 = MEM64(x20);
            x19 = MEM64(MEM64(MEM64(x20) + 0xB8) + 0x10);
            L_20754BC:
            if (MEM32(x0 + 0xE0) != 0) goto L_20754CC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_20754CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2075510;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t4 == 0) {
                x0 = t4;
                goto L_2075510;
            }
            t5 = UnityEngine.Component.get_transform(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_2075510;
            }
            t6 = UnityEngine.Transform.get_position(t5);
            if (x19 == 0) {
                x0 = t6;
                goto L_2075510;
            }
            Pixelfactor.IP.Engine.EngineASX.PlayCollectCargoAudio(x19, 0); // tail call
            return;
            L_2075510:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2075514 Offset: 0x2075514
        public void .ctor()
        {
            if ((*(0x3B0B717) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Mission));
                goto L_2075548;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Mission));
            *(0x3B0B717) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Mission));
            L_2075548:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2075558;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2075558:
            Pixelfactor.IP.Engine.Mission.ctor(this); // tail call
            return;
        }
    }
}
