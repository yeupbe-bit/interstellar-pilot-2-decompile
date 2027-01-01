// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.MissionSpecs
// TypeDefIndex: 1753
// ============================================================================
namespace Pixelfactor.IP.Engine.MissionSpecs
{
    public class CourierMissionSpec : MissionSpec
    {
        // ---- Fields ----
        public CargoBayItem CargoItem; // 0x60
        public Unit DestinationUnit; // 0x68
        public Unit PickupUnit; // 0x70

        // ---- Methods ----

        // RVA: 0x2070034 Offset: 0x2070034
        public override bool IsValid()
        {
            if ((*(0x3B0B6DE) & 1) != 0) {
                x19 = this;
                goto L_2070060;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6DE) = 1;
            L_2070060:
            t1 = Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.IsValid(this);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2070118;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.DestinationUnit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2070088;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.DestinationUnit;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2070088:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2070118;
            }
            if (this.DestinationUnit == 0) {
                x0 = this.DestinationUnit;
                goto L_207012C;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDockable(this.DestinationUnit);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2070118;
            }
            if (this.DestinationUnit == 0) {
                x0 = t3;
                goto L_207012C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.DestinationUnit + 0xA8);
                goto L_20700CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.DestinationUnit + 0xA8);
            L_20700CC:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2070118;
            }
            if (this.DestinationUnit == 0) {
                x0 = t4;
                goto L_207012C;
            }
            if (MEM64(this.DestinationUnit + 0xA8) == 0) {
                x0 = MEM64(this.DestinationUnit + 0xA8);
                goto L_207012C;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.get_IsValidInGame(MEM64(this.DestinationUnit + 0xA8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2070118;
            }
            if (this.DestinationUnit == 0) {
                x0 = this.DestinationUnit;
                goto L_207012C;
            }
            t6 = Pixelfactor.IP.Engine.Unit.IsHostileToOrAlwaysHostileToTwoWay(this.DestinationUnit, MEM64(this + 0x18));
            x0 = t6;
            x8 = (t6 ^ 1);
            goto L_207011C;
            L_2070118:
            x8 = 0;
            L_207011C:
            return (x8 & 1);
            L_207012C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2070130 Offset: 0x2070130
        public override int CalculateProfitCredits(float profitability)
        {
        }

        // RVA: 0x2070368 Offset: 0x2070368
        public override int CalculateRewardCredits(float profitability)
        {
            return Pixelfactor.IP.Engine.MissionSpecs.CourierMissionSpec.CalculateReward(this, profitability); // tail call
        }

        // RVA: 0x207036C Offset: 0x207036C
        public override string CalculateMissionSpecTitle()
        {
            if ((*(0x3B0B6DF) & 1) != 0) {
                x20 = &slot("Courier Needed" /* string literal */);
                goto L_207039C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Courier Needed" /* string literal */);
            *(0x3B0B6DF) = 1;
            x20 = &slot("Courier Needed" /* string literal */);
            L_207039C:
            return MEM64(x20);
        }

        // RVA: 0x20703AC Offset: 0x20703AC
        public override string CalculateBrief()
        {
            if ((*(0x3B0B6E0) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Text.StringBuilder));
                goto L_2070440;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("The following goods need to be delivered to {0} in the {1} sector:" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0} x {1}" /* string literal */);
            *(0x3B0B6E0) = 1;
            x21 = &slot(typeof(System.Text.StringBuilder));
            L_2070440:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20706E0;
            System.Text.StringBuilder.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = x0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2070470;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = x0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2070470:
            if (*(0x3B067FB) != 0) goto L_2070490;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2070490:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20704A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20704A4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20706E0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColorForPlayerTarget(MEM64(MEM64(x0 + 0xB8) + 0x10), this.DestinationUnit);
            if (this.DestinationUnit == 0) {
                x0 = t1;
                goto L_20706E0;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ColorBySecurity(MEM64(this.DestinationUnit + 0x20));
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                f10 = f2;
                f11 = f3;
                f12 = f0;
                f13 = f1;
                f14 = f2;
                f15 = f3;
                f8 = f0;
                f9 = f1;
                x21 = this.DestinationUnit;
                goto L_207050C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            f10 = f2;
            f11 = f3;
            f12 = f0;
            f13 = f1;
            f14 = f2;
            f15 = f3;
            f8 = f0;
            f9 = f1;
            x21 = this.DestinationUnit;
            L_207050C:
            t2 = Pixelfactor.IP.UnitNamer.GetNameAndFactionShortNameInParenthesis(x21);
            t3 = Pixelfactor.IP.UnityRichTextHelper.Color(t2, 0);
            if (this.DestinationUnit == 0) {
                x0 = t3;
                goto L_20706E0;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t3;
                goto L_20706E0;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x21 = t3;
                x22 = MEM64(MEM64(this + 0x20) + 0x2C8);
                x23 = MEM64(this.DestinationUnit + 0x20);
                x24 = &slot("The following goods need to be delivered to {0} in the {1} sector:" /* string literal */);
                goto L_207056C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x21 = t3;
            x22 = MEM64(MEM64(this + 0x20) + 0x2C8);
            x23 = MEM64(this.DestinationUnit + 0x20);
            x24 = &slot("The following goods need to be delivered to {0} in the {1} sector:" /* string literal */);
            L_207056C:
            t4 = Pixelfactor.IP.Engine.TextFormattingHelper.GetSectorNameAndDistance(x23, x22);
            t5 = Pixelfactor.IP.UnityRichTextHelper.Color(t4, 0);
            System.Text.StringBuilder.AppendFormat(x20, MEM64(x24), x21, t5);
            System.Text.StringBuilder.AppendLine(x20);
            t6 = System.Text.StringBuilder.AppendLine(x20);
            if (this.CargoItem == 0) {
                x0 = t6;
                goto L_20706E0;
            }
            local_4c = MEM32(this.CargoItem + 0x18);
            il2cpp_helper_0xB0EA88(typeof(int));
            if (this.CargoItem == 0) goto L_20706E0;
            if (MEM64(this.CargoItem + 0x10) == 0) goto L_20706E0;
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_20706E0;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(this + 0x20));
            if (t7 == 0) {
                x0 = t7;
                goto L_20706E0;
            }
            t8 = Pixelfactor.IP.UnityRichTextHelper.Color(MEM64(MEM64(this.CargoItem + 0x10) + 0x30), 0);
            t9 = System.String.Format("{0} x {1}" /* string literal */, x0, t8);
            System.Text.StringBuilder.AppendLine(x20, t9);
            System.Text.StringBuilder.AppendLine(x20);
            Pixelfactor.IP.Engine.MissionSpecs.CourierMissionSpec.AppendRequiredFreeCargoSpace(this, x20);
            System.Text.StringBuilder.AppendLine(x20);
            if (this.CargoItem == 0) {
                x0 = this.CargoItem;
                goto L_20706E0;
            }
            Pixelfactor.IP.Engine.CargoBayItem.get_Load(this.CargoItem);
            Pixelfactor.IP.Engine.MissionSpecs.CourierMissionSpec.AppendCurrentShipFreeCargoSpace(this, x20, x2);
            Pixelfactor.IP.Engine.MissionSpecs.CourierMissionSpec.AppendHostileTargetWarning(this, x20);
            t10 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x168))(x20, MEM64(MEM64(x20) + 0x170), x2, x3, x4, x5, x6, x7);
            return t10;
            L_20706E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20706E4 Offset: 0x20706E4
        private void AppendRequiredFreeCargoSpace(StringBuilder strBuilder)
        {
            if ((*(0x3B0B6E1) & 1) != 0) {
                x1 = strBuilder;
                x19 = strBuilder;
                x20 = this;
                goto L_2070724;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("A ship with {0} units of free cargo space is required." /* string literal */);
            *(0x3B0B6E1) = 1;
            L_2070724:
            if (this.CargoItem == 0) {
                x0 = this.CargoItem;
                goto L_2070798;
            }
            t1 = Pixelfactor.IP.Engine.CargoBayItem.get_Load(this.CargoItem);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                f8 = t1;
                x20 = &slot("A ship with {0} units of free cargo space is required." /* string literal */);
                goto L_2070758;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            f8 = t1;
            x20 = &slot("A ship with {0} units of free cargo space is required." /* string literal */);
            L_2070758:
            t2 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatCargoVolume(0);
            t3 = System.String.Format(MEM64(x20), t2);
            if (strBuilder == 0) {
                x0 = t3;
                goto L_2070798;
            }
            return System.Text.StringBuilder.AppendLine(strBuilder, t3); // tail call
            L_2070798:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207079C Offset: 0x207079C
        private void AppendCurrentShipFreeCargoSpace(StringBuilder strBuilder, float requiredSpace)
        {
            if ((*(0x3B0B6E2) & 1) != 0) {
                f8 = f0;
                x1 = strBuilder;
                x19 = strBuilder;
                x2 = requiredSpace;
                x20 = this;
                goto L_2070810;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(float));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("Your current ship has {0:N1} units of free space" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Your current ship has {0:N1} out of {1:N1} units of free space" /* string literal */);
            *(0x3B0B6E2) = 1;
            f8 = f0;
            L_2070810:
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_20709D4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(this + 0x20));
            if (t1 == 0) {
                x0 = t1;
                goto L_20709D4;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(t1);
            if ((t2 & 1) == 0) goto L_20709B8;
            t3 = Pixelfactor.IP.Engine.Unit.get_UnitType(t1);
            if (t3 != 1) goto L_20709B8;
            t4 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                x22 = t4;
                goto L_2070874;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            x22 = t4;
            L_2070874:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) goto L_20709B8;
            t6 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(x21);
            if (t6 == 0) {
                x0 = t6;
                goto L_20709D4;
            }
            t7 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(x21);
            if (t7 == 0) {
                x0 = t7;
                goto L_20709D4;
            }
            t8 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_FreeSpace(t7);
            if (MEM32(t6 + 0x30) <= 0) {
                f0 = t8;
                x23 = &slot(typeof(float));
                goto L_2070924;
            }
            local_2c = t8;
            il2cpp_helper_0xB0EA88(typeof(float));
            t9 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(x21);
            if (t9 == 0) {
                x0 = t9;
                goto L_20709D4;
            }
            t10 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Capacity(t9);
            local_28 = t10;
            il2cpp_helper_0xB0EA88(typeof(float));
            t11 = System.String.Format("Your current ship has {0:N1} out of {1:N1} units of free space" /* string literal */, x0, x0);
            x0 = t11;
            goto L_2070950;
            L_2070924:
            local_c = f0;
            il2cpp_helper_0xB0EA88(MEM64(x23));
            t12 = System.String.Format("Your current ship has {0:N1} units of free space" /* string literal */, x0);
            x0 = t12;
            L_2070950:
            t13 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(x21);
            if (t13 == 0) {
                x0 = t13;
                goto L_20709D4;
            }
            t14 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_FreeSpace(t13);
            if (t14 >= 0) {
                x22 = x0;
                goto L_20709A4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x20 = MEM64(this + 0x20);
                x22 = x0;
                goto L_2070990;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x20 = MEM64(this + 0x20);
            x22 = x0;
            L_2070990:
            t15 = Pixelfactor.IP.Engine.TextFormattingHelper.WarningColor(x22, x20);
            x0 = t15;
            x22 = t15;
            L_20709A4:
            if (strBuilder == 0) goto L_20709D4;
            System.Text.StringBuilder.AppendLine(strBuilder, x22);
            L_20709B8:
            return;
            L_20709D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20709D8 Offset: 0x20709D8
        private void AppendHostileTargetWarning(StringBuilder strBuilder)
        {
            if ((*(0x3B0B6E3) & 1) != 0) {
                x1 = strBuilder;
                x19 = strBuilder;
                x20 = this;
                goto L_2070A14;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Warning: You are currently at war with the destination faction" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Warning: You currently have poor relations with the destination faction" /* string literal */);
            *(0x3B0B6E3) = 1;
            L_2070A14:
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_2070B1C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(this + 0x20));
            if (this.DestinationUnit == 0) {
                x0 = t1;
                goto L_2070B1C;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_2070B1C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(this + 0x20));
            if (MEM64(this.DestinationUnit + 0xA8) == 0) {
                x0 = t2;
                goto L_2070B1C;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(this.DestinationUnit + 0xA8), t2);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2070A7C;
            }
            if (strBuilder == 0) {
                x0 = t3;
                goto L_2070B1C;
            }
            t4 = System.Text.StringBuilder.AppendLine(strBuilder);
            if (MEM64(this + 0x20) == 0) {
                x0 = t4;
                goto L_2070B1C;
            }
            x8 = MEM64(this + 0x20);
            x9 = &slot("Warning: You are currently at war with the destination faction" /* string literal */);
            goto L_2070ADC;
            L_2070A7C:
            if (this.DestinationUnit == 0) goto L_2070B1C;
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_2070B1C;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(this + 0x20));
            if (MEM64(this.DestinationUnit + 0xA8) == 0) {
                x0 = t5;
                goto L_2070B1C;
            }
            t6 = Pixelfactor.IP.Engine.Factions.Faction.GetOpinion(MEM64(this.DestinationUnit + 0xA8), t5);
            if (t6 >= 0) goto L_2070B10;
            if (strBuilder == 0) goto L_2070B1C;
            t7 = System.Text.StringBuilder.AppendLine(strBuilder);
            if (MEM64(this + 0x20) == 0) {
                x0 = t7;
                goto L_2070B1C;
            }
            x8 = MEM64(this + 0x20);
            x9 = &slot("Warning: You currently have poor relations with the destination faction" /* string literal */);
            L_2070ADC:
            t8 = Pixelfactor.IP.UnityRichTextHelper.Color(MEM64(x9), 0);
            return System.Text.StringBuilder.AppendLine(strBuilder, t8); // tail call
            L_2070B10:
            return;
            L_2070B1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2070B20 Offset: 0x2070B20
        public int CalculateJumpDist()
        {
            if ((*(0x3B0B6E4) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2070B54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6E4) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2070B54:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.PickupUnit;
                goto L_2070B68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.PickupUnit;
            L_2070B68:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2070BC0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.DestinationUnit;
                goto L_2070B90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.DestinationUnit;
            L_2070B90:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2070BC0;
            if (this.PickupUnit == 0) {
                x0 = this.PickupUnit;
                goto L_2070BD0;
            }
            return Pixelfactor.IP.Engine.Unit.GetJumpDistTo(this.PickupUnit, this.DestinationUnit); // tail call
            L_2070BC0:
            return -1;
            L_2070BD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2070BD4 Offset: 0x2070BD4
        protected override Mission createMission()
        {
            if ((*(0x3B0B6E5) & 1) != 0) {
                x19 = this;
                goto L_2070C18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<CourierMission>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6E5) = 1;
            L_2070C18:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2070CD0;
            }
            t1 = UnityEngine.Component.get_gameObject(MEM64(this + 0x38));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_2070C50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_2070C50:
            t2 = UnityEngine.Object.Instantiate<object>(x20);
            if (t2 == 0) {
                x0 = t2;
                goto L_2070CD0;
            }
            t3 = UnityEngine.GameObject.GetComponent<object>(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_2070CD0;
            }
            MEM64(t3 + 0xB0) = this.PickupUnit;
            IL2CPP_WRITE_BARRIER((t3 + 0xB0), this.PickupUnit);
            MEM64(t3 + 0x98) = this.DestinationUnit;
            IL2CPP_WRITE_BARRIER((t3 + 0x98), this.DestinationUnit);
            if (this.CargoItem == 0) {
                x0 = this.CargoItem;
                goto L_2070CD0;
            }
            t4 = Pixelfactor.IP.Engine.CargoBayItem.Clone(this.CargoItem);
            MEM64(t3 + 0x88) = t4;
            IL2CPP_WRITE_BARRIER((t3 + 0x88), t4);
            Pixelfactor.IP.Engine.MissionSpecs.CourierMissionSpec.ProvideIntel(this, t3);
            return t3;
            L_2070CD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2070CD4 Offset: 0x2070CD4
        private void ProvideIntel(CourierMission mission)
        {
            if ((*(0x3B0B6E6) & 1) != 0) {
                x0 = this;
                x1 = mission;
                x19 = mission;
                x21 = this;
                goto L_2070D1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6E6) = 1;
            L_2070D1C:
            if (mission == 0) goto L_207102C;
            if (MEM64(mission + 0x98) == 0) goto L_207102C;
            if (MEM64(mission + 0xB0) == 0) goto L_207102C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM64(MEM64(mission + 0xB0) + 0x20);
                x22 = MEM64(MEM64(mission + 0x98) + 0x20);
                x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2070D50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM64(MEM64(mission + 0xB0) + 0x20);
            x22 = MEM64(MEM64(mission + 0x98) + 0x20);
            x25 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2070D50:
            if (*(0x3B067FB) != 0) {
                x26 = 0x3b06000;
                goto L_2070D70;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x26 = 0x3b06000;
            L_2070D70:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_2070D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_2070D84:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_207102C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_207102C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = MEM64(t1 + 0xA0);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_2070DBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = MEM64(t1 + 0xA0);
            x24 = &slot(typeof(UnityEngine.Object));
            L_2070DBC:
            t2 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t2 & 1) == 0) goto L_2071014;
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_207102C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(MEM64(this + 0x18) + 0xA0);
                goto L_2070DEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(MEM64(this + 0x18) + 0xA0);
            L_2070DEC:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) goto L_2070F30;
            if (MEM64(this + 0x50) == 0) {
                x0 = t3;
                goto L_207102C;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(MEM64(this + 0x50) + 0x20);
                goto L_2070E1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(MEM64(this + 0x50) + 0x20);
            L_2070E1C:
            t4 = UnityEngine.Object.op_Inequality(x22, x23);
            if ((t4 & 1) == 0) goto L_2070F30;
            if (MEM64(this + 0x18) == 0) {
                x0 = t4;
                goto L_207102C;
            }
            if (MEM64(this + 0x50) == 0) {
                x0 = t4;
                goto L_207102C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(MEM64(this + 0x18) + 0xA0);
                x24 = MEM64(MEM64(this + 0x50) + 0x20);
                goto L_2070E58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(MEM64(this + 0x18) + 0xA0);
            x24 = MEM64(MEM64(this + 0x50) + 0x20);
            L_2070E58:
            if (MEM8(x26 + 0x7FB) != 0) goto L_2070E74;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_2070E74:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_2070E88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_2070E88:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_207102C;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x23 == 0) {
                x0 = t5;
                goto L_207102C;
            }
            t6 = Pixelfactor.IP.Engine.Factions.FactionIntel.TrySharePathWithFaction(x23, x24, x22, t5);
            if (MEM64(this + 0x18) == 0) {
                x0 = t6;
                goto L_207102C;
            }
            if (MEM64(this + 0x50) == 0) {
                x0 = t6;
                goto L_207102C;
            }
            if (MEM8(x26 + 0x7FB) != 0) {
                x21 = MEM64(MEM64(this + 0x18) + 0xA0);
                x22 = MEM64(MEM64(this + 0x50) + 0x20);
                goto L_2070EEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            x21 = MEM64(MEM64(this + 0x18) + 0xA0);
            x22 = MEM64(MEM64(this + 0x50) + 0x20);
            L_2070EEC:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_2070F00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_2070F00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_207102C;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x21 == 0) {
                x0 = t7;
                goto L_207102C;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.TrySharePathWithFaction(x21, x22, x20, t7);
            L_2070F30:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_2070F40;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_2070F40:
            if (MEM8(x26 + 0x7FB) != 0) goto L_2070F5C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_2070F5C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_2070F70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_2070F70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_207102C;
            }
            t8 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t8 == 0) {
                x0 = t8;
                goto L_207102C;
            }
            if (MEM64(t8 + 0xA0) == 0) {
                x0 = MEM64(t8 + 0xA0);
                goto L_207102C;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(t8 + 0xA0), MEM64(mission + 0x98), 1);
            if (MEM8(x26 + 0x7FB) != 0) goto L_2070FBC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x26 + 0x7FB) = 1;
            L_2070FBC:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x0 = MEM64(x25);
                goto L_2070FD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x0 = MEM64(x25);
            L_2070FD0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_207102C;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t9 == 0) {
                x0 = t9;
                goto L_207102C;
            }
            if (MEM64(t9 + 0xA0) == 0) {
                x0 = MEM64(t9 + 0xA0);
                goto L_207102C;
            }
            return Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(t9 + 0xA0), MEM64(mission + 0xB0), 1); // tail call
            L_2071014:
            return;
            L_207102C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2070134 Offset: 0x2070134
        private int CalculateReward(float profitability)
        {
            if ((*(0x3B0B6E7) & 1) != 0) {
                f8 = f0;
                x1 = profitability;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2070198;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            *(0x3B0B6E7) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2070198:
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20701AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20701AC:
            if (*(0x3B07B16) != 0) goto L_20701CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20701CC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20701E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20701E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2070364;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2070364;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) == 0) goto L_2070364;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x18) == 0) goto L_2070364;
            if (this.CargoItem == 0) {
                x0 = this.CargoItem;
                goto L_2070364;
            }
            t1 = Pixelfactor.IP.Engine.CargoBayItem.get_Load(this.CargoItem);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x18) + 0x1C);
                f9 = t1;
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268);
                x21 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x18) + 0x20);
                x22 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x18);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2070238;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x18) + 0x1C);
            f9 = t1;
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268);
            x21 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x18) + 0x20);
            x22 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x18);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2070238:
            if (*(0x3B067FB) != 0) goto L_2070258;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2070258:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_207026C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_207026C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2070364;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200);
                goto L_2070364;
            }
            t2 = Pixelfactor.IP.Engine.StationDistanceCalculator.GetDistance(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200), this.PickupUnit, this.DestinationUnit);
            local_8 = t2;
            t3 = System.Nullable<float>.get_Value((sp + 8));
            if (MEM64(x20 + 0x1C8) == 0) goto L_2070364;
            if (*(0x3B0729D) != 0) {
                f8 = (((f8 >= 0 ? min(f8, ?) : 0) * (MEM32(MEM64(x20 + 0x1C8) + 0x34) + ?)) + ?);
                f9 = (((f9 * f10) + (float)(x21)) + (t3 * MEM32(x22 + 0x18)));
                goto L_207030C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = (((f8 >= 0 ? min(f8, ?) : 0) * (MEM32(MEM64(x20 + 0x1C8) + 0x34) + ?)) + ?);
            f9 = (((f9 * f10) + (float)(x21)) + (t3 * MEM32(x22 + 0x18)));
            L_207030C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f9 * f8);
                goto L_2070328;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f9 * f8);
            L_2070328:
            return (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
            L_2070364:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2071030 Offset: 0x2071030
        public override JobType get_JobType()
        {
            return 1;
        }

        // RVA: 0x2071038 Offset: 0x2071038
        public override void OnDisplayedToPlayer()
        {
            if ((*(0x3B0B6E8) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_207107C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6E8) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_207107C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.DestinationUnit;
                goto L_2071090;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.DestinationUnit;
            L_2071090:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20711E4;
            if (this.DestinationUnit == 0) {
                x0 = t1;
                goto L_20711F4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.DestinationUnit + 0xA8);
                goto L_20710C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.DestinationUnit + 0xA8);
            L_20710C0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20711E4;
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_20711F4;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(this + 0x20));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_20710FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_20710FC:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_20711E4;
            if (this.DestinationUnit == 0) {
                x0 = t4;
                goto L_20711F4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM64(this.DestinationUnit + 0xA8);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2071134;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM64(this.DestinationUnit + 0xA8);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2071134:
            if (*(0x3B067FB) != 0) goto L_2071154;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2071154:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2071168;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2071168:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20711F4;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t5;
                goto L_2071194;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t5;
            L_2071194:
            t6 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t6 & 1) == 0) goto L_20711E4;
            if (this.DestinationUnit == 0) {
                x0 = t6;
                goto L_20711F4;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_20711F4;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(this + 0x20));
            if (MEM64(this.DestinationUnit + 0xA8) == 0) {
                x0 = t7;
                goto L_20711F4;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.CreateAttitudeIfNone(MEM64(this.DestinationUnit + 0xA8), t7); // tail call
            L_20711E4:
            return;
            L_20711F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20711FC Offset: 0x20711FC
        public void .ctor()
        {
            MEM32(this + 0x48) = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
