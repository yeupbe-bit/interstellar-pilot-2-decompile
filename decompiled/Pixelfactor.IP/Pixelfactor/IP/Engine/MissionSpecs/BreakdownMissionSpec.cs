// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.MissionSpecs
// TypeDefIndex: 1751
// ============================================================================
namespace Pixelfactor.IP.Engine.MissionSpecs
{
    public class BreakdownMissionSpec : MissionSpec
    {
        // ---- Fields ----
        public UnitClass BreakdownUnitClass; // 0x60
        public Sector BreakdownDestinationSector; // 0x68
        public Vector3 BreakdownDestinationSectorPosition; // 0x70

        // ---- Methods ----

        // RVA: 0x206F32C Offset: 0x206F32C
        public override bool IsValid()
        {
        }

        // RVA: 0x206F3C8 Offset: 0x206F3C8
        public override int CalculateProfitCredits(float profitability)
        {
        }

        // RVA: 0x206F5A4 Offset: 0x206F5A4
        public override int CalculateRewardCredits(float profitability)
        {
            return Pixelfactor.IP.Engine.MissionSpecs.BreakdownMissionSpec.CalculateReward(this, profitability); // tail call
        }

        // RVA: 0x206F5A8 Offset: 0x206F5A8
        public override string CalculateMissionSpecTitle()
        {
            if ((*(0x3B0B6D6) & 1) != 0) {
                x20 = &slot("Ship Recovery" /* string literal */);
                goto L_206F5D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Ship Recovery" /* string literal */);
            *(0x3B0B6D6) = 1;
            x20 = &slot("Ship Recovery" /* string literal */);
            L_206F5D8:
            return MEM64(x20);
        }

        // RVA: 0x206F5E8 Offset: 0x206F5E8
        public override string CalculateBrief()
        {
            if ((*(0x3B0B6D7) & 1) != 0) {
                x20 = this;
                x21 = &slot(typeof(System.Text.StringBuilder));
                goto L_206F644;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT("One of our ships has broken down in the {0} sector." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Head to the {0} class ship and tractor it back to this station." /* string literal */);
            *(0x3B0B6D7) = 1;
            x21 = &slot(typeof(System.Text.StringBuilder));
            L_206F644:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_206F734;
            System.Text.StringBuilder.ctor(x0);
            if (MEM64(this + 0x20) == 0) goto L_206F734;
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = x0;
                x21 = MEM64(MEM64(this + 0x20) + 0x2C8);
                x22 = this.BreakdownDestinationSector;
                x23 = &slot("One of our ships has broken down in the {0} sector." /* string literal */);
                goto L_206F68C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = x0;
            x21 = MEM64(MEM64(this + 0x20) + 0x2C8);
            x22 = this.BreakdownDestinationSector;
            x23 = &slot("One of our ships has broken down in the {0} sector." /* string literal */);
            L_206F68C:
            t1 = Pixelfactor.IP.Engine.TextFormattingHelper.GetColouredSceneNameAndDistance(x22, x21);
            System.Text.StringBuilder.AppendFormat(x19, MEM64(x23), t1);
            System.Text.StringBuilder.AppendLine(x19);
            if (this.BreakdownUnitClass == 0) {
                x0 = this.BreakdownUnitClass;
                goto L_206F734;
            }
            t2 = Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(this.BreakdownUnitClass, 0);
            System.Text.StringBuilder.AppendFormat(x19, "Head to the {0} class ship and tractor it back to this station." /* string literal */, t2);
            System.Text.StringBuilder.AppendLine(x19);
            t3 = System.Text.StringBuilder.AppendLine(x19);
            Pixelfactor.IP.Engine.MissionSpecs.BreakdownMissionSpec.AppendRequiredTractorBeam(t3, x19);
            System.Text.StringBuilder.AppendLine(x19);
            goto MEM64(MEM64(x19) + 0x168); // indirect jump / switch
            L_206F734:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206F738 Offset: 0x206F738
        private void AppendRequiredTractorBeam(StringBuilder strBuilder)
        {
            if ((*(0x3B0B6D8) & 1) != 0) {
                x0 = this;
                x1 = strBuilder;
                x19 = strBuilder;
                goto L_206F764;
            }
            IL2CPP_RUNTIME_CLASS_INIT("A ship with a Tractor Beam is required for this mission." /* string literal */);
            *(0x3B0B6D8) = 1;
            L_206F764:
            if (strBuilder == 0) goto L_206F788;
            return System.Text.StringBuilder.AppendLine(strBuilder, "A ship with a Tractor Beam is required for this mission." /* string literal */); // tail call
            L_206F788:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206F78C Offset: 0x206F78C
        protected override Mission createMission()
        {
            if ((*(0x3B0B6D9) & 1) != 0) {
                x19 = this;
                goto L_206F7EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<BreakdownMission>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B6D9) = 1;
            L_206F7EC:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_206F9A4;
            }
            t1 = UnityEngine.Component.get_gameObject(MEM64(this + 0x38));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_206F824;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_206F824:
            t2 = UnityEngine.Object.Instantiate<object>(x20);
            if (t2 == 0) {
                x0 = t2;
                goto L_206F9A4;
            }
            t3 = UnityEngine.GameObject.GetComponent<object>(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_206F9A4;
            }
            MEM64(t3 + 0xA0) = MEM64(this + 0x50);
            IL2CPP_WRITE_BARRIER((t3 + 0xA0), MEM64(this + 0x50));
            t4 = Pixelfactor.IP.Engine.MissionSpecs.BreakdownMissionSpec.CreateBreakdownUnit(this, 0);
            MEM64(t3 + 0x98) = t4;
            IL2CPP_WRITE_BARRIER((t3 + 0x98), t4);
            if (MEM64((t3 + 0x98)) == 0) {
                x0 = MEM64((t3 + 0x98));
                goto L_206F9A4;
            }
            t5 = UnityEngine.Component.get_transform(MEM64((t3 + 0x98)));
            t6 = Pixelfactor.Maths.RandomYRotation();
            if (t5 == 0) {
                x0 = t6;
                goto L_206F9A4;
            }
            UnityEngine.Transform.set_localRotation(t5, 0);
            if (MEM64(this + 0x50) == 0) goto L_206F9A4;
            if (MEM64((t3 + 0x98)) == 0) {
                x0 = MEM64((t3 + 0x98));
                goto L_206F9A4;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(MEM64((t3 + 0x98)), MEM64(MEM64(this + 0x50) + 0xA8));
            Pixelfactor.IP.Engine.MissionSpecs.BreakdownMissionSpec.SetBreakdownUnitPosition(this, MEM64((t3 + 0x98)));
            if (MEM64(this + 0x50) == 0) goto L_206F9A4;
            if (MEM64(MEM64(this + 0x50) + 0xA8) == 0) goto L_206F9A4;
            if (MEM64(MEM64(MEM64(this + 0x50) + 0xA8) + 0x1A0) == 0) goto L_206F9A4;
            t7 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetPilotPrefab(MEM64(MEM64(MEM64(this + 0x50) + 0xA8) + 0x1A0));
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x20 = t3;
                x21 = (t3 + 0x98);
                x22 = MEM64(MEM64(MEM64(this + 0x50) + 0xA8) + 0x1A0);
                x23 = t7;
                goto L_206F910;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x20 = t3;
            x21 = (t3 + 0x98);
            x22 = MEM64(MEM64(MEM64(this + 0x50) + 0xA8) + 0x1A0);
            x23 = t7;
            L_206F910:
            t8 = Pixelfactor.IP.Engine.WorldHelper.SpawnRandomizedPerson(x23);
            if (MEM64(this + 0x50) == 0) {
                x0 = t8;
                goto L_206F9A4;
            }
            if (t8 == 0) {
                x0 = t8;
                goto L_206F9A4;
            }
            Pixelfactor.IP.Engine.Person.set_Faction(t8, MEM64(MEM64(this + 0x50) + 0xA8));
            Pixelfactor.IP.Engine.Person.set_CurrentUnit(t8, MEM64(x21));
            Pixelfactor.IP.Engine.Person.AssignFirstPilotRankIfNull(t8);
            if (MEM64(x22 + 0xE0) == 0) goto L_206F9A4;
            if (MEM64(x21) == 0) goto L_206F9A4;
            if (MEM64(MEM64(x22 + 0xE0) + 0x20) == 0) {
                x0 = MEM64(MEM64(x22 + 0xE0) + 0x20);
                goto L_206F9A4;
            }
            System.Collections.Generic.HashSet<int>.Add(MEM64(MEM64(x22 + 0xE0) + 0x20), MEM32(MEM64(x21) + 0xD8));
            Pixelfactor.IP.Engine.MissionSpecs.BreakdownMissionSpec.ProvideIntel(this, x20);
            return x20;
            L_206F9A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206FA70 Offset: 0x206FA70
        private void ProvideIntel(BreakdownMission mission)
        {
            if ((*(0x3B0B6DA) & 1) != 0) {
                x0 = this;
                x1 = mission;
                x19 = mission;
                x20 = this;
                goto L_206FAB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6DA) = 1;
            L_206FAB4:
            if (mission == 0) goto L_206FC68;
            if (MEM64(mission + 0x98) == 0) goto L_206FC68;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = MEM64(MEM64(mission + 0x98) + 0x20);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_206FADC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = MEM64(MEM64(mission + 0x98) + 0x20);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_206FADC:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_206FAFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_206FAFC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_206FB10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_206FB10:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_206FC68;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_206FC68;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(t1 + 0xA0);
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_206FB48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(t1 + 0xA0);
            x24 = &slot(typeof(UnityEngine.Object));
            L_206FB48:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_206FC54;
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_206FC68;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this + 0x18) + 0xA0);
                goto L_206FB78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(this + 0x18) + 0xA0);
            L_206FB78:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_206FC54;
            if (MEM64(this + 0x50) == 0) {
                x0 = t3;
                goto L_206FC68;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this + 0x50) + 0x20);
                goto L_206FBA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(MEM64(this + 0x50) + 0x20);
            L_206FBA8:
            t4 = UnityEngine.Object.op_Inequality(x19, x21);
            if ((t4 & 1) == 0) goto L_206FC54;
            if (MEM64(this + 0x18) == 0) {
                x0 = t4;
                goto L_206FC68;
            }
            if (MEM64(this + 0x50) == 0) {
                x0 = t4;
                goto L_206FC68;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0xA0);
                x21 = MEM64(MEM64(this + 0x50) + 0x20);
                goto L_206FBE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(MEM64(this + 0x18) + 0xA0);
            x21 = MEM64(MEM64(this + 0x50) + 0x20);
            L_206FBE4:
            if (MEM8(x23 + 0x7FB) != 0) goto L_206FC00;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_206FC00:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_206FC14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_206FC14:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_206FC68;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t5;
                goto L_206FC68;
            }
            return Pixelfactor.IP.Engine.Factions.FactionIntel.TrySharePathWithFaction(x20, x21, x19, t5); // tail call
            L_206FC54:
            return;
            L_206FC68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206FA20 Offset: 0x206FA20
        private void SetBreakdownUnitPosition(Unit breakdownUnit)
        {
            if (breakdownUnit == 0) {
                x0 = this;
                x1 = breakdownUnit;
                goto L_206FA6C;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(breakdownUnit, this.BreakdownDestinationSector);
            t1 = UnityEngine.Component.get_transform(breakdownUnit);
            if (t1 == 0) {
                x0 = t1;
                goto L_206FA6C;
            }
            UnityEngine.Transform.set_localPosition(t1, 0); // tail call
            return;
            L_206FA6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206F9A8 Offset: 0x206F9A8
        private Unit CreateBreakdownUnit(Sector sector)
        {
            if ((*(0x3B0B6DB) & 1) != 0) {
                x0 = this;
                x1 = sector;
                x19 = sector;
                x20 = this;
                goto L_206F9D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B6DB) = 1;
            L_206F9D8:
            if (this.BreakdownUnitClass == 0) goto L_206FA1C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                x20 = MEM64(this.BreakdownUnitClass + 0xC8);
                goto L_206F9FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            x20 = MEM64(this.BreakdownUnitClass + 0xC8);
            L_206F9FC:
            return Pixelfactor.IP.Engine.WorldHelper.SpawnUnitAndInstallComponents(x20, sector, 1, 0); // tail call
            L_206FA1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206F3CC Offset: 0x206F3CC
        private int CalculateReward(float profitability)
        {
            if ((*(0x3B0B6DC) & 1) != 0) {
                f8 = f0;
                x1 = profitability;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_206F414;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B6DC) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_206F414:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_206F424;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_206F424:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_206F444;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_206F444:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_206F458;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_206F458:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_206F5A0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_206F5A0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1D0) == 0) goto L_206F5A0;
            t1 = Pixelfactor.IP.Engine.MissionSpecs.BreakdownMissionSpec.CalculateDistanceToBreakdownUnit(this);
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1D0) + 0x18) == 0) goto L_206F5A0;
            if (this.BreakdownUnitClass == 0) goto L_206F5A0;
            if (MEM64(this.BreakdownUnitClass + 0xC8) == 0) goto L_206F5A0;
            if (MEM8(x21 + 0xB16) != 0) {
                f10 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1D0) + 0x18) + 0x18);
                f11 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1D0) + 0x18) + 0x20);
                f12 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1D0) + 0x18) + 0x1C);
                f13 = MEM32(MEM64(this.BreakdownUnitClass + 0xC8) + 0x38);
                f9 = t1;
                goto L_206F4C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            f10 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1D0) + 0x18) + 0x18);
            f11 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1D0) + 0x18) + 0x20);
            f12 = MEM32(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1D0) + 0x18) + 0x1C);
            f13 = MEM32(MEM64(this.BreakdownUnitClass + 0xC8) + 0x38);
            f9 = t1;
            L_206F4C0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_206F4D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_206F4D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_206F5A0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_206F5A0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) == 0) goto L_206F5A0;
            if (*(0x3B0729D) != 0) {
                f8 = (((f8 >= 0 ? min(f8, ?) : 0) * (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x34) + ?)) + ?);
                f9 = ((f10 + (f9 * f12)) * ((f11 * f13) + ?));
                goto L_206F54C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = (((f8 >= 0 ? min(f8, ?) : 0) * (MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x34) + ?)) + ?);
            f9 = ((f10 + (f9 * f12)) * ((f11 * f13) + ?));
            L_206F54C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f9 * f8);
                goto L_206F568;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f9 * f8);
            L_206F568:
            return (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
            L_206F5A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206FC6C Offset: 0x206FC6C
        private float CalculateDistanceToBreakdownUnit()
        {
            if ((*(0x3B0B6DD) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_206FCD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0B6DD) = 1;
            L_206FCD8:
            local_38 = 0;
            if (MEM64(this + 0x50) == 0) goto L_206FF90;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.BreakdownDestinationSector;
                x21 = MEM64(MEM64(this + 0x50) + 0x20);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_206FD04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.BreakdownDestinationSector;
            x21 = MEM64(MEM64(this + 0x50) + 0x20);
            x22 = &slot(typeof(UnityEngine.Object));
            L_206FD04:
            t1 = UnityEngine.Object.op_Equality(x20, x21);
            if ((t1 & 1) == 0) goto L_206FDA0;
            if (MEM64(this + 0x50) == 0) {
                x0 = MEM64(this + 0x50);
                goto L_206FF90;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x50)) + 0x1B8))(MEM64(this + 0x50), MEM64(MEM64(MEM64(this + 0x50)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = this.BreakdownDestinationSectorPosition;
                f12 = MEM32(this + 0x74);
                f13 = MEM32(this + 0x78);
                f8 = f0;
                f9 = f1;
                goto L_206FD60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = this.BreakdownDestinationSectorPosition;
            f12 = MEM32(this + 0x74);
            f13 = MEM32(this + 0x78);
            f8 = f0;
            f9 = f1;
            L_206FD60:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f11 - f8);
                f8 = (f13 - f10);
                f9 = (f12 - f9);
                x0 = typeof(System.Math);
                goto L_206FD84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f11 - f8);
            f8 = (f13 - f10);
            f9 = (f12 - f9);
            L_206FD84:
            goto L_206FF74;
            L_206FDA0:
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                f10 = MEM32(x19 + 0x70);
                f8 = MEM32(x19 + 0x74);
                f9 = MEM32(x19 + 0x78);
                x20 = MEM64(x19 + 0x68);
                goto L_206FDC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            f10 = MEM32(x19 + 0x70);
            f8 = MEM32(x19 + 0x74);
            f9 = MEM32(x19 + 0x78);
            x20 = MEM64(x19 + 0x68);
            L_206FDC4:
            t3 = Pixelfactor.IP.Engine.WorldHelper.FindNearestStationOrWormhole(x20, 0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t3;
                goto L_206FDF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t3;
            L_206FDF4:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_206FE9C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_206FE20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_206FE20:
            if (*(0x3B067FB) != 0) goto L_206FE40;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_206FE40:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_206FE54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_206FE54:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_206FF90;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200);
                goto L_206FF90;
            }
            t5 = Pixelfactor.IP.Engine.StationDistanceCalculator.GetDistance(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200), x20, MEM64(x19 + 0x50));
            local_38 = t5;
            if ((t5 & 0xff) == 0) {
                x0 = t5;
                goto L_206FE9C;
            }
            System.Nullable<float>.get_Value((sp + 0x38));
            goto L_206FF74;
            L_206FE9C:
            if (MEM64(x19 + 0x50) == 0) goto L_206FF90;
            if (MEM64(MEM64(x19 + 0x50) + 0x20) == 0) {
                x0 = MEM64(MEM64(x19 + 0x50) + 0x20);
                goto L_206FF90;
            }
            t6 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(MEM64(MEM64(x19 + 0x50) + 0x20), MEM64(x19 + 0x68));
            if (MEM64(x19 + 0x50) == 0) {
                x0 = t6;
                goto L_206FF90;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x50)) + 0x1B8))(MEM64(x19 + 0x50), MEM64(MEM64(MEM64(x19 + 0x50)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = MEM32(x19 + 0x78);
                f12 = MEM32(x19 + 0x74);
                f13 = MEM32(x19 + 0x70);
                f8 = f0;
                f9 = f1;
                x20 = t6;
                goto L_206FF08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = MEM32(x19 + 0x78);
            f12 = MEM32(x19 + 0x74);
            f13 = MEM32(x19 + 0x70);
            f8 = f0;
            f9 = f1;
            x20 = t6;
            L_206FF08:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_206FF20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_206FF20:
            if (MEM64(x19 + 0x50) == 0) goto L_206FF90;
            if (MEM64(MEM64(x19 + 0x50) + 0x20) == 0) {
                x0 = MEM64(MEM64(x19 + 0x50) + 0x20);
                goto L_206FF90;
            }
            t8 = Pixelfactor.IP.Engine.Sector.GetActualGateDistance(MEM64(MEM64(x19 + 0x50) + 0x20));
            L_206FF74:
            return x0;
            L_206FF90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206FF94 Offset: 0x206FF94
        public override JobType get_JobType()
        {
            return 4;
        }

        // RVA: 0x206FF9C Offset: 0x206FF9C
        public void .ctor()
        {
            if (*(0x3B0666F) != 0) {
                x19 = this;
                goto L_206FFC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_206FFC8:
            MEM32(this + 0x48) = -1;
            this.BreakdownDestinationSectorPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x78) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
