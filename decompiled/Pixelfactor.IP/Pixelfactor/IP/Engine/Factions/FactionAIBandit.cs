// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1922
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAIBandit : FactionAIBase
    {
        // ---- Fields ----
        public const int MinPatrolNodesInSector = 2;
        public const int MaxPatrolNodesInSector = 5;

        // ---- Methods ----

        // RVA: 0x20CF130 Offset: 0x20CF130
        public override FactionAIType get_AIType()
        {
            return 8;
        }

        // RVA: 0x20CF138 Offset: 0x20CF138
        public override bool IsAlwaysAtWarWithFaction(Faction otherFaction)
        {
            if ((*(0x3B0BAC0) & 1) != 0) {
                x19 = this;
                x20 = otherFaction;
                goto L_20CF170;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BAC0) = 1;
            L_20CF170:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.IsAlwaysAtWarWithFaction(this, otherFaction);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_20CF188;
            }
            x0 = 1;
            goto L_20CF2B8;
            L_20CF188:
            if (otherFaction == 0) goto L_20CF2CC;
            if (MEM32(otherFaction + 0x1B4) <= 0x40) {
                x8 = MEM32(otherFaction + 0x1B4);
                goto L_20CF1B8;
            }
            if (MEM32(otherFaction + 0x1B4) <= 0x100) {
                x8 = MEM32(otherFaction + 0x1B4);
                goto L_20CF25C;
            }
            if (MEM32(otherFaction + 0x1B4) == 0x400) {
                x0 = 0;
                goto L_20CF2B8;
            }
            if (MEM32(otherFaction + 0x1B4) == 2) {
                x0 = 0;
                goto L_20CF2B8;
            }
            goto L_20CF270;
            L_20CF1B8:
            if (x8 == 2) goto L_20CF250;
            if (x8 == 8) goto L_20CF250;
            if (x8 != 0x40) {
                f8 = *(0x2B445CC);
                goto L_20CF278;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = *(0x2B445CC);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20CF1F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = *(0x2B445CC);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20CF1F0:
            if (*(0x3B07B16) != 0) goto L_20CF210;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20CF210:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20CF224;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20CF224:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20CF2CC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20CF2CC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_20CF2CC;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0xC8) != 0) goto L_20CF278;
            x0 = 0;
            goto L_20CF2B8;
            L_20CF250:
            f8 = *(0x2B445D0);
            goto L_20CF278;
            L_20CF25C:
            if (x8 == 0x80) {
                x0 = 0;
                goto L_20CF2B8;
            }
            if (x8 == 0x100) {
                x0 = 0;
                goto L_20CF2B8;
            }
            L_20CF270:
            f8 = *(0x2B445CC);
            L_20CF278:
            if (MEM64(this + 0xA8) == 0) {
                x0 = MEM64(this + 0xA8);
                goto L_20CF2CC;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(MEM64(this + 0xA8), otherFaction);
            if (t2 == 0) {
                f9 = MEM32(otherFaction + 0x150);
                x0 = t2;
                goto L_20CF298;
            }
            f0 = MEM32(t2 + 0x1C);
            f9 = MEM32(otherFaction + 0x150);
            x0 = t2;
            goto L_20CF29C;
            L_20CF298:
            f0 = 0;
            L_20CF29C:
            if (MEM64(this + 0xA8) == 0) goto L_20CF2CC;
            x0 = ((f9 - f0) > (f8 + MEM32(MEM64(this + 0xA8) + 0x150)) ? 1 : 0);
            L_20CF2B8:
            return x0;
            L_20CF2CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CF38C Offset: 0x20CF38C
        public override bool WillSellIntelTo(Faction otherFaction)
        {
            if (MEM64(this + 0xA8) == 0) {
                x0 = MEM64(this + 0xA8);
                x1 = otherFaction;
                goto L_20CF404;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(MEM64(this + 0xA8), otherFaction);
            if (t1 == 0) {
                x0 = t1;
                x19 = this;
                x20 = otherFaction;
                goto L_20CF3B4;
            }
            f0 = MEM32(t1 + 0x1C);
            x0 = t1;
            goto L_20CF3B8;
            L_20CF3B4:
            f0 = 0;
            L_20CF3B8:
            if (MEM64(this + 0xA8) == 0) goto L_20CF404;
            if (f0 >= 0) goto L_20CF3F0;
            return 0;
            L_20CF3F0:
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.WillTradeWith(this, otherFaction); // tail call
            L_20CF404:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CF40C Offset: 0x20CF40C
        protected override void AssignOrdersToWarFleet(Fleet fleet)
        {
            if ((*(0x3B0BAC1) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x20 = this;
                goto L_20CF448;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BAC1) = 1;
            L_20CF448:
            t1 = UnityEngine.Random.get_value();
            if (MEM64(this + 0xE0) == 0) goto L_20CF5D8;
            if (t1 <= MEM32(MEM64(this + 0xE0) + 0x58)) goto L_20CF480;
            t2 = INDIRECT_CALL(MEM64(MEM64(this) + 0x338))(this, fleet, MEM64(MEM64(this) + 0x340), x3, x4, x5, x6, x7);
            if ((t2 & 1) != 0) goto L_20CF5C0;
            L_20CF480:
            t3 = UnityEngine.Random.get_value();
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = t3;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20CF4A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = t3;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20CF4A4:
            if (*(0x3B07B16) != 0) goto L_20CF4C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20CF4C4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20CF4D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20CF4D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20CF5D8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20CF5D8;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_20CF5D8;
            if (f8 >= 0) goto L_20CF510;
            if (MEM64(this + 0x40) == 0) {
                x0 = MEM64(this + 0x40);
                goto L_20CF5D8;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIAttackModule.QueueAttackSearch(MEM64(this + 0x40), fleet);
            L_20CF510:
            if (fleet == 0) goto L_20CF5D8;
            if (MEM64(fleet + 0x148) == 0) goto L_20CF5D8;
            if (MEM64(MEM64(fleet + 0x148) + 0x1A0) == 0) {
                x0 = MEM64(MEM64(fleet + 0x148) + 0x1A0);
                goto L_20CF5D8;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIBase.GetPatrolSettingsOrDefault(MEM64(MEM64(fleet + 0x148) + 0x1A0));
            if (t4 == 0) {
                x0 = t4;
                goto L_20CF5D8;
            }
            local_0 = 0;
            local_8 = 0;
            t5 = Pixelfactor.IP.Engine.Factions.Npc.PatrolRouteCreator.CreatePatrolObjective(MEM64(fleet + 0x148), MEM64(fleet + 0x20), MEM32(t4 + 0x1C), MEM32(t4 + 0x18), 2, 5, 3, 0);
            if (t5 == 0) {
                x0 = t5;
                goto L_20CF5D8;
            }
            MEM32(t5 + 0x24) = 0x3e4c;
            t6 = INDIRECT_CALL(MEM64(MEM64(this) + 0x3F8))(this, t5, MEM64(MEM64(this) + 0x400), x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(fleet, t5, 1);
            if (MEM64(fleet + 0x148) == 0) goto L_20CF5D8;
            if (MEM64(fleet + 0x138) == 0) goto L_20CF5D8;
            if (MEM64(MEM64(fleet + 0x148) + 0x1A0) == 0) goto L_20CF5D8;
            MEM64(MEM64(MEM64(fleet + 0x148) + 0x1A0) + 0x88) = MEM64(MEM64(fleet + 0x138) + 0x600);
            t7 = UnityEngine.Time.get_time();
            MEM32(fleet + 0xA8) = t7;
            L_20CF5C0:
            return;
            L_20CF5D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CF720 Offset: 0x20CF720
        public override void SetFleetSettings(Fleet fleet)
        {
            Pixelfactor.IP.Engine.Factions.FactionAIBase.SetFleetSettings(this, fleet);
            if (fleet == 0) goto L_20CF748;
            if (MEM64(fleet + 0xC8) == 0) goto L_20CF748;
            MEM8(MEM64(fleet + 0xC8) + 0x2C) = 1;
            return;
            L_20CF748:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20CF7B4 Offset: 0x20CF7B4
        public override bool CanBuildStation(UnitClass unitClass)
        {
            return 1;
        }

        // RVA: 0x20CF7C4 Offset: 0x20CF7C4
        private static Unit GetSingleFactionValidNonDefensiveStationOrNull(Faction faction)
        {
            if ((*(0x3B0BAC2) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_20CF828;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BAC2) = 1;
            L_20CF828:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (faction == 0) goto L_20CF940;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(faction, 2);
            if (t1 == 0) {
                x0 = t1;
                goto L_20CF91C;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x20 = 0;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_20CF884:
            x19 = x20;
            L_20CF888:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20CF904;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20CF8AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20CF8AC:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20CF888;
            }
            if (x20 == 0) {
                x0 = t4;
                goto L_20CF930;
            }
            if (MEM64(x20 + 0xE0) == 0) {
                x0 = t4;
                goto L_20CF938;
            }
            if (MEM32(MEM64(x20 + 0xE0) + 0x38) == 0x40) {
                x0 = t4;
                goto L_20CF888;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20CF8E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20CF8E8:
            t5 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t5 & 1) != 0) {
                x0 = t5;
                goto L_20CF884;
            }
            x0 = t5;
            x20 = 6;
            goto L_20CF908;
            L_20CF904:
            x20 = 2;
            L_20CF908:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20CF914:
            x0 = (x20 == 6 ? 0 : x19);
            L_20CF91C:
            return x0;
            L_20CF930:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20CF938:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x22 = x21;
            L_20CF940:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20CF960;
            L_20CF960:
            if (x1 != 1) {
                x20 = x0;
                goto L_20CF994;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) != 0) {
                x21 = MEM64(t6);
                goto L_20CF99C;
            }
            x20 = 0;
            goto L_20CF914;
            L_20CF994:
            x21 = 0;
            goto L_20CF9A8;
            L_20CF99C:
            il2cpp_helper_0xAF5570(x21);
            x20 = x0;
            L_20CF9A8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20CF9C0;
            _Unwind_Resume(x20);
            L_20CF9C0:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20CF9CC Offset: 0x20CF9CC
        public override float GetDamageMultiplierForIndirectFireFromNpcFaction(Faction sourceFaction)
        {
            return this;
        }

        // RVA: 0x20CF9D4 Offset: 0x20CF9D4
        protected override bool CanMergeFleetsWithDifferentCloakCapabilities()
        {
            return 1;
        }

        // RVA: 0x20CF9DC Offset: 0x20CF9DC
        public void .ctor()
        {
            if ((*(0x3B0BAC3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20CFA10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            *(0x3B0BAC3) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20CFA10:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20CFA20;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20CFA20:
        }
    }
}
