// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.MissionSpecs
// TypeDefIndex: 1756
// ============================================================================
namespace Pixelfactor.IP.Engine.MissionSpecs
{
    public class DestroyGroupMissionSpec : MissionSpec
    {
        // ---- Fields ----
        public FleetSpawnParams TargetGroupParams; // 0x60

        // ---- Methods ----

        // RVA: 0x2071BB0 Offset: 0x2071BB0
        public override int CalculateRewardCredits(float profitability)
        {
            if ((*(0x3B0B6EF) & 1) != 0) {
                f8 = f0;
                x1 = profitability;
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2071C24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetSpawnShipParams>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetSpawnShipParams>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetSpawnShipParams>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetSpawnShipParams>.GetEnumerator()));
            *(0x3B0B6EF) = 1;
            f8 = f0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2071C24:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2071C3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2071C3C:
            if (*(0x3B07B16) != 0) {
                x22 = 0x3b07000;
                goto L_2071C5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x22 = 0x3b07000;
            L_2071C5C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2071C70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2071C70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2071E18;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2071E18;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1D0) == 0) goto L_2071E18;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1D0) + 0x20) == 0) goto L_2071E18;
            if (this.TargetGroupParams == 0) goto L_2071E18;
            if (MEM64(this.TargetGroupParams + 0x38) == 0) {
                x0 = MEM64(this.TargetGroupParams + 0x38);
                goto L_2071E18;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.TargetGroupParams + 0x38));
            local_20 = local_8;
            local_30 = local_18;
            f9 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1D0) + 0x20) + 0x30);
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetSpawnShipParams>.Dispose()));
            x20 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1D0) + 0x20);
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetSpawnShipParams>.MoveNext()));
            L_2071CDC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2071D10;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_2071E10;
            }
            if (MEM64(local_18 + 0x20) == 0) {
                x0 = t2;
                goto L_2071E14;
            }
            f9 = (f9 + (MEM32(MEM64(local_18 + 0x20) + 0x54) * MEM32(x20 + 0x34)));
            x0 = t2;
            goto L_2071CDC;
            L_2071D10:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2071D1C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2071D2C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2071D2C:
            if (MEM8(x22 + 0xB16) != 0) goto L_2071D48;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x22 + 0xB16) = 1;
            L_2071D48:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2071D5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2071D5C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2071E18;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2071E18;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) == 0) goto L_2071E18;
            if (*(0x3B0729D) != 0) {
                f8 = (((f8 >= 0 ? min(f8, ?) : 0) * (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x34) + ?)) + ?);
                goto L_2071DC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = (((f8 >= 0 ? min(f8, ?) : 0) * (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x34) + ?)) + ?);
            L_2071DC0:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f9 * f8);
                goto L_2071DDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f9 * f8);
            L_2071DDC:
            return (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
            L_2071E10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2071E14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2071E18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2071E24;
            L_2071E24:
            if (x1 != 1) {
                x19 = x0;
                goto L_2071E60;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t3) == 0) goto L_2071D1C;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_2071E60:
            x20 = 0;
            goto L_2071E6C;
            L_2071E6C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2071E8C;
            _Unwind_Resume(x19);
            L_2071E8C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2071E98 Offset: 0x2071E98
        public override int CalculateProfitCredits(float profitability)
        {
            goto MEM64(MEM64(this) + 0x198); // indirect jump / switch
        }

        // RVA: 0x2071EA4 Offset: 0x2071EA4
        public override string CalculateMissionSpecTitle()
        {
            if ((*(0x3B0B6F0) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2071F08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Destroy {0} ships" /* string literal */);
            *(0x3B0B6F0) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2071F08:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x20);
                goto L_2071F1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x20);
            L_2071F1C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_207206C;
            if (this.TargetGroupParams == 0) {
                x0 = t1;
                goto L_2072088;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this.TargetGroupParams + 0x10);
                goto L_2071F4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this.TargetGroupParams + 0x10);
            L_2071F4C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_207206C;
            if (this.TargetGroupParams == 0) {
                x0 = t2;
                goto L_2072088;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM64(this.TargetGroupParams + 0x10);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2071F84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM64(this.TargetGroupParams + 0x10);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2071F84:
            if (*(0x3B067FB) != 0) goto L_2071FA4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2071FA4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2071FB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2071FB8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2072088;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x21 = t3;
                goto L_2071FEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x21 = t3;
            L_2071FEC:
            t4 = Pixelfactor.IP.Engine.FactionExtensions.GetFactionHostilityColor(x20, x21);
            if (this.TargetGroupParams == 0) {
                x0 = t4;
                goto L_2072088;
            }
            if (MEM64(this.TargetGroupParams + 0x10) == 0) {
                x0 = MEM64(this.TargetGroupParams + 0x10);
                goto L_2072088;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(this.TargetGroupParams + 0x10));
            t6 = Pixelfactor.IP.UnityRichTextHelper.Color(t5, 0);
            return System.String.Format("Destroy {0} ships" /* string literal */, t6); // tail call
            L_207206C:
            return 0;
            L_2072088:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207208C Offset: 0x207208C
        public override bool IsValid()
        {
            if ((*(0x3B0B6F1) & 1) != 0) {
                x19 = this;
                goto L_20720C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetSpawnShipParams>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6F1) = 1;
            L_20720C4:
            t1 = Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.IsValid(this);
            if ((t1 & 1) == 0) goto L_207213C;
            if (this.TargetGroupParams == 0) {
                x0 = t1;
                goto L_207214C;
            }
            if (MEM64(this.TargetGroupParams + 0x38) == 0) {
                x0 = t1;
                goto L_207214C;
            }
            if (MEM32(MEM64(this.TargetGroupParams + 0x38) + 0x18) < 1) goto L_207213C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.TargetGroupParams + 0x10);
                goto L_2072108;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.TargetGroupParams + 0x10);
            L_2072108:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_207213C;
            if (this.TargetGroupParams == 0) {
                x0 = t2;
                goto L_207214C;
            }
            if (MEM64(this.TargetGroupParams + 0x10) == 0) {
                x0 = MEM64(this.TargetGroupParams + 0x10);
                goto L_207214C;
            }
            return Pixelfactor.IP.Engine.Factions.Faction.get_IsValidInGame(MEM64(this.TargetGroupParams + 0x10)); // tail call
            L_207213C:
            return 0;
            L_207214C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2072150 Offset: 0x2072150
        public override string CalculateBrief()
        {
            if ((*(0x3B0B6F2) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Text.StringBuilder));
                goto L_2072218;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<FleetSpawnShipParams, UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<FleetSpawnShipParams, UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.MissionSpecs.DestroyGroupMissionSpec.<>c.<CalculateBrief>b__5_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissionSpecs.DestroyGroupMissionSpec.<>c));
            IL2CPP_RUNTIME_CLASS_INIT("We have discovered the location of a group of {0} ships that need eliminating. Head to {1} and destroy the following ships:" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("We suggest that your current vessel is not powerful enough alone for this mission" /* string literal */);
            *(0x3B0B6F2) = 1;
            x21 = &slot(typeof(System.Text.StringBuilder));
            L_2072218:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2072538;
            System.Text.StringBuilder.ctor(x0);
            if (this.TargetGroupParams == 0) goto L_2072538;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = x0;
                x21 = MEM64(this.TargetGroupParams + 0x10);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2072254;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = x0;
            x21 = MEM64(this.TargetGroupParams + 0x10);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2072254:
            if (*(0x3B067FB) != 0) goto L_2072274;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2072274:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2072288;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2072288:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2072538;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x22 = t1;
                goto L_20722BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x22 = t1;
            L_20722BC:
            t2 = Pixelfactor.IP.Engine.FactionExtensions.GetFactionHostilityColor(x21, x22);
            if (this.TargetGroupParams == 0) {
                x0 = t2;
                goto L_2072538;
            }
            if (MEM64(this.TargetGroupParams + 0x10) == 0) {
                x0 = MEM64(this.TargetGroupParams + 0x10);
                goto L_2072538;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.GetShortNameElseLong(MEM64(this.TargetGroupParams + 0x10));
            t4 = Pixelfactor.IP.UnityRichTextHelper.Color(t3, 0);
            if (this.TargetGroupParams == 0) {
                x0 = t4;
                goto L_2072538;
            }
            t5 = Pixelfactor.IP.UnityRichTextHelper.ColoredSectorNameForPlayer(MEM64(this.TargetGroupParams + 0x58));
            System.Text.StringBuilder.AppendFormat(x20, "We have discovered the location of a group of {0} ships that need eliminating. Head to {1} and destroy the following ships:" /* string literal */, t4, t5);
            System.Text.StringBuilder.AppendLine(x20);
            t6 = System.Text.StringBuilder.AppendLine(x20);
            if (this.TargetGroupParams == 0) {
                x0 = t6;
                goto L_2072538;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.MissionSpecs.DestroyGroupMissionSpec.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.MissionSpecs.DestroyGroupMissionSpec.<>c);
                x21 = MEM64(this.TargetGroupParams + 0x38);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.MissionSpecs.DestroyGroupMissionSpec.<>c));
                goto L_2072384;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.MissionSpecs.DestroyGroupMissionSpec.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.MissionSpecs.DestroyGroupMissionSpec.<>c);
            x21 = MEM64(this.TargetGroupParams + 0x38);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.MissionSpecs.DestroyGroupMissionSpec.<>c));
            L_2072384:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_20723EC;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<FleetSpawnShipParams, UnitClass>));
                goto L_20723A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            x22 = &slot(typeof(System.Func<FleetSpawnShipParams, UnitClass>));
            L_20723A8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2072538;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.MissionSpecs.DestroyGroupMissionSpec.<>c.<CalculateBrief>b__5_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x22 = x0;
            L_20723EC:
            t7 = System.Linq.Enumerable.Select<object, object>(x21, x22);
            t8 = System.Linq.Enumerable.ToArray<object>(t7);
            Pixelfactor.IP.Engine.UnitClassListFormatter.FormatList(x20, t8, 0, 0, 1);
            if (MEM64(this + 0x20) == 0) {
                x0 = MEM64(this + 0x20);
                goto L_2072538;
            }
            t9 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(this + 0x20));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t9;
                goto L_2072460;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t9;
            L_2072460:
            t10 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t10 & 1) == 0) goto L_2072510;
            if (x21 == 0) {
                x0 = t10;
                goto L_2072538;
            }
            t11 = Pixelfactor.IP.Engine.Unit.get_IsOwnedByPlayer(x21);
            if ((t11 & 1) == 0) goto L_2072510;
            t12 = Pixelfactor.IP.Engine.Unit.get_UnitType(x21);
            if (t12 != 1) goto L_2072510;
            t13 = Pixelfactor.IP.Engine.Unit.get_CombatRating(x21);
            t14 = Pixelfactor.IP.Engine.MissionSpecs.DestroyGroupMissionSpec.GetCombatRatingOfTargetShips(this);
            if (t13 >= 0) goto L_2072510;
            System.Text.StringBuilder.AppendLine(x20);
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = MEM64(this + 0x20);
                x21 = "We suggest that your current vessel is not powerful enough alone for this mission" /* string literal */;
                goto L_20724F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = MEM64(this + 0x20);
            x21 = "We suggest that your current vessel is not powerful enough alone for this mission" /* string literal */;
            L_20724F0:
            t15 = Pixelfactor.IP.Engine.TextFormattingHelper.WarningColor(x21, x19);
            System.Text.StringBuilder.AppendLine(x20, t15);
            L_2072510:
            goto MEM64(MEM64(x20) + 0x168); // indirect jump / switch
            L_2072538:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207253C Offset: 0x207253C
        private float GetCombatRatingOfTargetShips()
        {
            if ((*(0x3B0B6F3) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2072594;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetSpawnShipParams>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetSpawnShipParams>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<FleetSpawnShipParams>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FleetSpawnShipParams>.GetEnumerator()));
            *(0x3B0B6F3) = 1;
            L_2072594:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.TargetGroupParams == 0) goto L_207262C;
            if (MEM64(this.TargetGroupParams + 0x38) == 0) {
                x0 = MEM64(this.TargetGroupParams + 0x38);
                goto L_207262C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(this.TargetGroupParams + 0x38));
            f8 = 0;
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetSpawnShipParams>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<FleetSpawnShipParams>.MoveNext()));
            L_20725D4:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2072600;
            }
            if (0 == 0) {
                x0 = t2;
                goto L_2072624;
            }
            if (*(0x20) == 0) {
                x0 = t2;
                goto L_2072628;
            }
            f8 = (f8 + MEM32(*(0x20) + 0x54));
            x0 = t2;
            goto L_20725D4;
            L_2072600:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_207260C:
            return x0;
            L_2072624:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2072628:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_207262C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2072638;
            L_2072638:
            if (x1 != 1) {
                x19 = x0;
                goto L_2072674;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_207260C;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_2072674:
            x20 = 0;
            goto L_2072680;
            L_2072680:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_20726A0;
            _Unwind_Resume(x19);
            L_20726A0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20726AC Offset: 0x20726AC
        protected override Mission createMission()
        {
            if ((*(0x3B0B6F4) & 1) != 0) {
                x19 = &slot(typeof(UnityEngine.Object));
                x21 = this;
                goto L_2072748;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<DestroyUnitsMission>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<Mission>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6F4) = 1;
            x19 = &slot(typeof(UnityEngine.Object));
            L_2072748:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = &slot(methodof(UnityEngine.Object.Instantiate<Mission>()));
                x20 = MEM64(this + 0x38);
                goto L_2072764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = &slot(methodof(UnityEngine.Object.Instantiate<Mission>()));
            x20 = MEM64(this + 0x38);
            L_2072764:
            t1 = UnityEngine.Object.Instantiate<object>(x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_20729D0;
            }
            t2 = UnityEngine.Component.GetComponent<object>(t1);
            local_8 = this;
            t3 = Pixelfactor.IP.Engine.FleetSpawn.SpawnGroupFromParams(this.TargetGroupParams);
            if (t3 == 0) {
                x0 = t3;
                goto L_20729D0;
            }
            if (MEM64(t3 + 0x120) == 0) {
                x0 = MEM64(t3 + 0x120);
                goto L_20729D0;
            }
            f8 = ?;
            x0 = MEM64(t3 + 0x120);
            x19 = 1;
            x20 = t2;
            x21 = t3;
            x22 = 0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x26 = &slot(methodof(System.Collections.Generic.List<NpcPilot>.get_Item()));
            x27 = &slot(methodof(System.Collections.Generic.List<Unit>.Add()));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder));
            L_20727DC:
            if (x22 >= MEM32(x0 + 0x18)) goto L_2072944;
            t4 = System.Collections.Generic.List<object>.get_Item(x0, x22);
            if (t4 == 0) {
                x0 = t4;
                goto L_20729D0;
            }
            if (MEM64(t4 + 0xE0) == 0) {
                x0 = t4;
                goto L_20729D0;
            }
            MEM8(MEM64(t4 + 0xE0) + 0x26) = 0;
            if (MEM64(x21 + 0x120) == 0) {
                x0 = MEM64(x21 + 0x120);
                goto L_20729D0;
            }
            t5 = System.Collections.Generic.List<object>.get_Item(MEM64(x21 + 0x120), x22);
            if (t5 == 0) {
                x0 = t5;
                goto L_20729D0;
            }
            if (x20 == 0) {
                x0 = t5;
                goto L_20729D0;
            }
            if (MEM64(x20 + 0xC0) == 0) {
                x0 = MEM64(x20 + 0xC0);
                goto L_20729D0;
            }
            MEM32(MEM64(x20 + 0xC0) + 0x1C) = (MEM32(MEM64(x20 + 0xC0) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0xC0) + 0x10) == 0) {
                x0 = MEM64(x20 + 0xC0);
                goto L_20729D0;
            }
            if (MEM64(MEM64(x20 + 0xC0) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0xC0) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0xC0);
                x24 = MEM64(t5 + 0x18);
                x9 = MEM64(x27);
                goto L_2072878;
            }
            MEM32(MEM64(x20 + 0xC0) + 0x18) = (MEM64(MEM64(x20 + 0xC0) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0xC0) + 0x10) + MEM64(MEM64(x20 + 0xC0) + 0x18)) + 0x20) = MEM64(t5 + 0x18);
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0xC0) + 0x10) + MEM64(MEM64(x20 + 0xC0) + 0x18)) + 0x20), MEM64(t5 + 0x18));
            x24 = MEM64(t5 + 0x18);
            goto L_207288C;
            L_2072878:
            System.Collections.Generic.List<object>.AddWithResize(x0, x24);
            L_207288C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_207289C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_207289C:
            if (local_bb16 != 0) goto L_20728B0;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            local_bb16 = x19;
            L_20728B0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20728C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20728C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20729D0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20729D0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1D0) == 0) goto L_20729D0;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1D0) + 0x20) == 0) goto L_20729D0;
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x25 = MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1D0) + 0x20) + 0x18);
                goto L_20728FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x25 = MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1D0) + 0x20) + 0x18);
            L_20728FC:
            t6 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.ShouldModUnitRandomly(x24, x25);
            if ((t6 & 1) == 0) goto L_2072934;
            if (MEM32(MEM64(x28) + 0xE0) != 0) goto L_2072920;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            L_2072920:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.ModdedUnitSeeder.ModUnitAndChangeEquipment(x25, x24, 0);
            L_2072934:
            if (MEM64(x21 + 0x120) != 0) {
                x0 = MEM64(x21 + 0x120);
                x22 = (x22 + 1);
                goto L_20727DC;
            }
            x0 = MEM64(x21 + 0x120);
            goto L_20729D0;
            L_2072944:
            if (MEM64(x19 + 0x60) == 0) goto L_20729D0;
            if (x20 == 0) goto L_20729D0;
            MEM64(x20 + 0xA8) = MEM64(MEM64(x19 + 0x60) + 0x10);
            IL2CPP_WRITE_BARRIER((x20 + 0xA8), MEM64(MEM64(x19 + 0x60) + 0x10));
            if (MEM64(x19 + 0x60) == 0) goto L_20729D0;
            MEM64(x20 + 0xB8) = MEM64(MEM64(x19 + 0x60) + 0x58);
            IL2CPP_WRITE_BARRIER((x20 + 0xB8), MEM64(MEM64(x19 + 0x60) + 0x58));
            MEM64(x20 + 0xB0) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0xB0), x21);
            if (MEM64((x20 + 0xB0)) == 0) goto L_20729D0;
            MEM8(MEM64((x20 + 0xB0)) + 0xB8) = 1;
            Pixelfactor.IP.Engine.MissionSpecs.DestroyGroupMissionSpec.ProvideIntel(x19, x20);
            return x20;
            L_20729D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20729D4 Offset: 0x20729D4
        private void ProvideIntel(DestroyUnitsMission mission)
        {
            if ((*(0x3B0B6F5) & 1) != 0) {
                x1 = mission;
                x19 = mission;
                x20 = this;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2072A20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6F5) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2072A20:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2072A30;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2072A30:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_2072A50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_2072A50:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2072A64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2072A64:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2072BC8;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_2072BC8;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(t1 + 0xA0);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2072A9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(t1 + 0xA0);
            x22 = &slot(typeof(UnityEngine.Object));
            L_2072A9C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2072BB4;
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_2072BC8;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this + 0x18) + 0xA0);
                goto L_2072ACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(this + 0x18) + 0xA0);
            L_2072ACC:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_2072BB4;
            if (mission == 0) {
                x0 = t3;
                goto L_2072BC8;
            }
            if (MEM64(this + 0x50) == 0) {
                x0 = t3;
                goto L_2072BC8;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(mission + 0xB8);
                x22 = MEM64(MEM64(this + 0x50) + 0x20);
                goto L_2072B04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(mission + 0xB8);
            x22 = MEM64(MEM64(this + 0x50) + 0x20);
            L_2072B04:
            t4 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t4 & 1) == 0) goto L_2072BB4;
            if (MEM64(this + 0x18) == 0) {
                x0 = t4;
                goto L_2072BC8;
            }
            if (MEM64(this + 0x50) == 0) {
                x0 = t4;
                goto L_2072BC8;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = MEM64(mission + 0xB8);
                x20 = MEM64(MEM64(this + 0x50) + 0x20);
                x21 = MEM64(MEM64(this + 0x18) + 0xA0);
                goto L_2072B44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = MEM64(mission + 0xB8);
            x20 = MEM64(MEM64(this + 0x50) + 0x20);
            x21 = MEM64(MEM64(this + 0x18) + 0xA0);
            L_2072B44:
            if (MEM8(x24 + 0x7FB) != 0) goto L_2072B60;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_2072B60:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2072B74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2072B74:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2072BC8;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x21 == 0) {
                x0 = t5;
                goto L_2072BC8;
            }
            return Pixelfactor.IP.Engine.Factions.FactionIntel.TrySharePathWithFaction(x21, x20, x19, t5); // tail call
            L_2072BB4:
            return;
            L_2072BC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2072BCC Offset: 0x2072BCC
        public override JobType get_JobType()
        {
            return 3;
        }

        // RVA: 0x2072BD4 Offset: 0x2072BD4
        public void .ctor()
        {
            MEM32(this + 0x48) = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
