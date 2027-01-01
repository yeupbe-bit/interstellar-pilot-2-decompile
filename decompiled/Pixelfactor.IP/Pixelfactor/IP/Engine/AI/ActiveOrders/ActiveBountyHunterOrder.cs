// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1881
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveBountyHunterOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        private Person targetPilot; // 0x50
        private Nullable<int> lastKnownTargetPilotUnitUniqueId; // 0x58
        private float lastStartSearchTime; // 0x60
        public const float MinOpinionWithBountySource = -0.1;
        public const float MaxOpinionWithTarget = 0.3;
        public const float MinTargetScore = -3;
        public AutonomousBountyHunterOrder AutonomousBountyHunterObjective; // 0x68
        private BountyHunterSearchOperation searchOperation; // 0x70

        // ---- Methods ----

        // RVA: 0x2093024 Offset: 0x2093024
        protected override void onInit()
        {
            if ((*(0x3B0B862) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2093058;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B862) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2093058:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.targetPilot;
                goto L_209306C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.targetPilot;
            L_209306C:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_2093090;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder.StartSearchForNewTarget(this); // tail call
            return;
            L_2093090:
            return;
        }

        // RVA: 0x2093128 Offset: 0x2093128
        public bool IsTargetPilotValid(Person pilot)
        {
            if ((*(0x3B0B863) & 1) != 0) {
                x1 = pilot;
                x19 = pilot;
                x20 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2093168;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B863) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2093168:
            local_18 = 0;
            local_10 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2093184;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2093184:
            t1 = UnityEngine.Object.op_Inequality(pilot, 0);
            if ((t1 & 1) == 0) goto L_209327C;
            if (pilot == 0) {
                x0 = t1;
                goto L_2093298;
            }
            t2 = Pixelfactor.IP.Engine.Person.get_IsActiveInGame(pilot);
            if ((t2 & 1) == 0) goto L_209327C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(pilot + 0x88);
                goto L_20931C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(pilot + 0x88);
            L_20931C0:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_209327C;
            if (MEM64(this + 0x38) == 0) {
                x0 = t3;
                goto L_2093298;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(pilot + 0x88);
                x22 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_20931F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(pilot + 0x88);
            x22 = MEM64(MEM64(this + 0x38) + 0x148);
            L_20931F4:
            t4 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t4 & 1) == 0) goto L_209327C;
            if (MEM64(this + 0x38) == 0) {
                x0 = t4;
                goto L_2093298;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_2093298;
            }
            t5 = Pixelfactor.IP.Engine.Factions.Faction.GetOpinion(MEM64(MEM64(this + 0x38) + 0x148), MEM64(pilot + 0x88));
            if (t5 >= 0) goto L_209327C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(pilot + 0x68);
                goto L_2093248;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(pilot + 0x68);
            L_2093248:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_209327C;
            if (MEM64(this + 0x30) == 0) {
                x0 = MEM64(this + 0x30);
                goto L_2093298;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.GetBountyPilotLastKnownSectorPosition(MEM64(this + 0x30), pilot, (sp + 0x18), (sp + 8));
            x0 = t7;
            goto L_2093280;
            L_209327C:
            x0 = 0;
            L_2093280:
            return (x0 & 1);
            L_2093298:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209329C Offset: 0x209329C
        private bool DoesTargetPilotHaveBounty()
        {
            if (this.targetPilot == 0) {
                x0 = this.targetPilot;
                goto L_20932C0;
            }
            t1 = Pixelfactor.IP.Engine.Person.GetTotalBounty(this.targetPilot);
            return (t1 > 0 ? 1 : 0);
            L_20932C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20932C4 Offset: 0x20932C4
        protected override void resetTargetPosition()
        {
            if ((*(0x3B0B864) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20932FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B864) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_20932FC:
            local_18 = 0;
            local_10 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.targetPilot;
                goto L_209331C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.targetPilot;
            L_209331C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20933B8;
            local_18 = 0;
            if (*(0x3B0666F) != 0) goto L_2093354;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_2093354:
            local_8 = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            local_10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            if (MEM64(this + 0x30) == 0) {
                x0 = MEM64(this + 0x30);
                goto L_2093448;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.GetBountyPilotLastKnownSectorPosition(MEM64(this + 0x30), this.targetPilot, (sp + 0x18), (sp + 8));
            if ((t2 & 1) == 0) goto L_2093438;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2093448;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToSectorPosition(MEM64(this + 0x38), this, 0, 0);
            goto L_2093438;
            L_20933B8:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2093448;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(MEM64(this + 0x38));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_20933E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_20933E0:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_2093438;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2093448;
            }
            t5 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(MEM64(this + 0x38));
            if (t5 == 0) {
                x0 = t5;
                goto L_2093448;
            }
            if (MEM8(t5 + 0x30) == 0) goto L_2093438;
            if (MEM64(this + 0x38) == 0) {
                x0 = t5;
                goto L_2093448;
            }
            t6 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(MEM64(this + 0x38));
            Pixelfactor.IP.Engine.Fleet.SetTargetToDock(MEM64(this + 0x38), this, t6);
            L_2093438:
            return;
            L_2093448:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209344C Offset: 0x209344C
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B865) & 1) != 0) {
                x1 = elapsedTime;
                x19 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20934D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B865) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20934D4:
            local_8 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.targetPilot;
                goto L_20934EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.targetPilot;
            L_20934EC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2093570;
            }
            t2 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder.IsTargetPilotValid(this, this.targetPilot);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20938B8;
            }
            t3 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder.DoesTargetPilotHaveBounty(this);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20938B8;
            }
            if (this.lastKnownTargetPilotUnitUniqueId != 0) goto L_2093970;
            if (this.targetPilot == 0) {
                x0 = this.targetPilot;
                goto L_20939C4;
            }
            t4 = Pixelfactor.IP.Engine.Person.get_IsPilot(this.targetPilot);
            if ((t4 & 1) == 0) goto L_2093970;
            if (this.targetPilot == 0) {
                x0 = t4;
                goto L_20939C4;
            }
            if (MEM64(this.targetPilot + 0x68) == 0) {
                x0 = t4;
                goto L_20939C4;
            }
            local_0 = 0;
            System.Nullable<int>.ctor(sp, MEM32(MEM64(this.targetPilot + 0x68) + 0xD8));
            this.lastKnownTargetPilotUnitUniqueId = 0;
            goto L_2093970;
            L_2093570:
            if (this.lastKnownTargetPilotUnitUniqueId == 0) goto L_2093970;
            if (MEM64(this + 0x38) == 0) goto L_20939C4;
            if (MEM32(MEM64(this + 0x38) + 0x130) != 5) {
                x20 = (this + 0x58);
                goto L_20938B0;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = (this + 0x58);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20935A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = (this + 0x58);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20935A8:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_20935C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_20935C8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20935DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20935DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20939C4;
            t5 = System.Nullable<int>.get_Value(x20);
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1E0) == 0) {
                x0 = t5;
                goto L_20939C4;
            }
            t6 = Pixelfactor.IP.Engine.Core.DestroyedUnitInfoController.TryGetByUnitId(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x1E0), t5, (sp + 8));
            if ((t6 & 1) == 0) goto L_20938B0;
            if (0 == 0) {
                x0 = t6;
                goto L_20939C4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = *(0x10);
                goto L_2093638;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = *(0x10);
            L_2093638:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_20938B0;
            if (0 == 0) {
                x0 = t7;
                goto L_20939C4;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t7;
                goto L_20939C4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = *(0x10);
                x22 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_2093674;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = *(0x10);
            x22 = MEM64(MEM64(this + 0x38) + 0x148);
            L_2093674:
            t8 = UnityEngine.Object.op_Inequality(x21, x22);
            if ((t8 & 1) == 0) goto L_20938B0;
            if (0 == 0) {
                x0 = t8;
                goto L_20939C4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = *(0x18);
                goto L_20936A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = *(0x18);
            L_20936A4:
            t9 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t9 & 1) == 0) goto L_20938B0;
            if (0 == 0) {
                x0 = t9;
                goto L_20939C4;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x21 = *(0x18);
                goto L_20936DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x21 = *(0x18);
            L_20936DC:
            t10 = Pixelfactor.IP.Engine.UnitExtensions.GetPilot(x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t10;
                goto L_2093700;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t10;
            L_2093700:
            t11 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t11 & 1) == 0) goto L_20938B0;
            if (MEM64(this + 0x38) == 0) {
                x0 = t11;
                goto L_20939C4;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = t11;
                goto L_20939C4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0x1A0);
                goto L_2093738;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0x1A0);
            L_2093738:
            t12 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t12 & 1) == 0) goto L_20938B0;
            if (MEM64(this + 0x38) == 0) {
                x0 = t12;
                goto L_20939C4;
            }
            if (0 == 0) {
                x0 = t12;
                goto L_20939C4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this + 0x38) + 0x20);
                x22 = *(0x30);
                goto L_2093774;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(this + 0x38) + 0x20);
            x22 = *(0x30);
            L_2093774:
            t13 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t13 & 1) == 0) goto L_20938B0;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_20939C4;
            }
            t14 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x38)) + 0x1B8))(MEM64(this + 0x38), MEM64(MEM64(MEM64(this + 0x38)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (0 == 0) {
                x0 = t14;
                goto L_20939C4;
            }
            if (*(0x3B06710) != 0) {
                f10 = f2;
                f11 = *(0x38);
                f12 = *(0x3C);
                f13 = *(0x40);
                f8 = f0;
                f9 = f1;
                goto L_20937D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06710) = 1;
            f10 = f2;
            f11 = *(0x38);
            f12 = *(0x3C);
            f13 = *(0x40);
            f8 = f0;
            f9 = f1;
            L_20937D8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                goto L_20937FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_20937FC:
            if (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) >= 0) goto L_20938B0;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_2093834;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_2093834:
            if (MEM8(x25 + 0x7FB) != 0) goto L_2093850;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_2093850:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_2093864;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_2093864:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20939C4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20939C4;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x68) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x68) + 1);
            if (MEM64(this + 0x38) == 0) {
                x1 = MEM64(this + 0x38);
                goto L_20939C4;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x1 = MEM64(this + 0x38);
                goto L_20939C4;
            }
            if (0 == 0) {
                x1 = MEM64(this + 0x38);
                goto L_20939C4;
            }
            if (MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0x1A0) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0x1A0);
                x1 = MEM64(this + 0x38);
                goto L_20939C4;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.HandleBountyHunterTargetDestroyedByOtherFaction(MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0x1A0), MEM64(this + 0x38), *(0x10));
            L_20938B0:
            MEM64(x20) = 0;
            goto L_2093970;
            L_20938B8:
            if (this.targetPilot == 0) goto L_20939C4;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this.targetPilot + 0x88);
                goto L_20938D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this.targetPilot + 0x88);
            L_20938D4:
            t15 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t15 & 1) == 0) goto L_2093964;
            if (MEM64(this + 0x38) == 0) {
                x0 = t15;
                goto L_20939C4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_2093904;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(MEM64(this + 0x38) + 0x148);
            L_2093904:
            t16 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t16 & 1) == 0) goto L_2093964;
            if (MEM64(this + 0x38) == 0) {
                x0 = t16;
                goto L_20939C4;
            }
            if (this.targetPilot == 0) {
                x0 = t16;
                goto L_20939C4;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_20939C4;
            }
            t17 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(MEM64(this + 0x38) + 0x148), MEM64(this.targetPilot + 0x88));
            if ((t17 & 1) == 0) goto L_2093964;
            if (MEM64(this + 0x38) == 0) {
                x0 = t17;
                goto L_20939C4;
            }
            if (this.targetPilot == 0) {
                x0 = t17;
                goto L_20939C4;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_20939C4;
            }
            Pixelfactor.IP.Engine.Factions.Faction.MakePeace(MEM64(MEM64(this + 0x38) + 0x148), MEM64(this.targetPilot + 0x88));
            L_2093964:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder.set_TargetPilot(this, 0);
            L_2093970:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.targetPilot;
                goto L_2093984;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = this.targetPilot;
            L_2093984:
            t18 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t18 & 1) == 0) goto L_20939A0;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder.SetHostileToTargetFaction(this);
            L_20939A0:
            return;
            L_20939C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2093B80 Offset: 0x2093B80
        private void Update()
        {
            if ((*(0x3B0B866) & 1) != 0) {
                x19 = this;
                goto L_2093BAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B866) = 1;
            L_2093BAC:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1A8))(this, MEM64(MEM64(this) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_2093C10;
            if (this.searchOperation == 0) goto L_2093C10;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.targetPilot;
                goto L_2093BE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.targetPilot;
            L_2093BE4:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_2093C10;
            UnityEngine.Time.get_deltaTime();
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder.UpdateSearching(this, x1); // tail call
            return;
            L_2093C10:
            return;
        }

        // RVA: 0x2093C1C Offset: 0x2093C1C
        private void UpdateSearching(float elapsedTime)
        {
            if (this.searchOperation == 0) {
                x0 = this.searchOperation;
                x1 = elapsedTime;
                x19 = this;
                goto L_2093C68;
            }
            if (MEM8(this.searchOperation + 0x1C) == 0) goto L_2093C90;
            if (MEM64(this.searchOperation + 0x10) == 0) {
                x20 = (this + 0x70);
                goto L_2093C50;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder.set_TargetPilot(this, MEM64(MEM64(this.searchOperation + 0x10) + 0x18));
            x20 = (this + 0x70);
            L_2093C50:
            MEM64(x20) = 0;
            IL2CPP_WRITE_BARRIER(x20, 0); // tail call
            return;
            L_2093C68:
            t1 = UnityEngine.Time.get_time();
            if (t1 <= (this.lastStartSearchTime + ?)) goto L_2093CA0;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder.StartSearchForNewTarget(this); // tail call
            return;
            L_2093C90:
            Pixelfactor.IP.Engine.AI.ActiveOrders.BountyHunterSearchOperation.Process(this, 0); // tail call
            return;
            L_2093CA0:
            return;
        }

        // RVA: 0x2093CAC Offset: 0x2093CAC
        public void SearchForTargetImmediate()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder.StartSearchForNewTarget(this);
            if (this.searchOperation == 0) {
                x0 = this.searchOperation;
                goto L_2093CF0;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.BountyHunterSearchOperation.ProcessUntilCompletion(this.searchOperation);
            if (this.searchOperation == 0) goto L_2093CF0;
            if (MEM64(this.searchOperation + 0x10) == 0) goto L_2093CE8;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder.set_TargetPilot(this, MEM64(MEM64(this.searchOperation + 0x10) + 0x18)); // tail call
            return;
            L_2093CE8:
            return;
            L_2093CF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209309C Offset: 0x209309C
        public void StartSearchForNewTarget()
        {
            if ((*(0x3B0B867) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.BountyHunterSearchOperation));
                goto L_20930D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.BountyHunterSearchOperation));
            *(0x3B0B867) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.AI.ActiveOrders.BountyHunterSearchOperation));
            L_20930D0:
            t1 = UnityEngine.Time.get_time();
            this.lastStartSearchTime = t1;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2093124;
            Pixelfactor.IP.Engine.AI.ActiveOrders.BountyHunterSearchOperation.ctor(x0);
            this.searchOperation = x0;
            IL2CPP_WRITE_BARRIER((this + 0x70), x0);
            if (MEM64((this + 0x70)) == 0) {
                x0 = MEM64((this + 0x70));
                goto L_2093124;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.BountyHunterSearchOperation.Initialise(MEM64((this + 0x70)), this); // tail call
            return;
            L_2093124:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2093CF4 Offset: 0x2093CF4
        public override void AddSpecificTargets(List<AISpecificTarget> targets)
        {
            if ((*(0x3B0B868) & 1) != 0) {
                x19 = targets;
                x20 = this;
                goto L_2093D28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AISpecificTarget>.Add()));
            *(0x3B0B868) = 1;
            L_2093D28:
            local_0 = 0;
            local_8 = 0;
            t1 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder.IsTargetPilotValid(this, this.targetPilot);
            if ((t1 & 1) == 0) goto L_2093E14;
            if (this.targetPilot == 0) {
                x0 = this.targetPilot;
                goto L_2093E24;
            }
            t2 = Pixelfactor.IP.Engine.Person.get_IsRootUnitSameFaction(this.targetPilot);
            if ((t2 & 1) != 0) {
                x0 = t2;
                goto L_2093D88;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t2;
                goto L_2093E24;
            }
            if (this.targetPilot == 0) {
                x0 = this.targetPilot;
                goto L_2093E24;
            }
            t3 = Pixelfactor.IP.Engine.Person.get_RootUnit(this.targetPilot);
            if (t3 == 0) {
                x0 = t3;
                goto L_2093E24;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = t3;
                goto L_2093E24;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(MEM64(this + 0x38) + 0x148), MEM64(t3 + 0xA8));
            if ((t4 & 1) == 0) goto L_2093E14;
            x0 = t4;
            L_2093D88:
            local_0 = 0;
            local_8 = 0x42200000;
            if (this.targetPilot == 0) goto L_2093E24;
            local_0 = MEM64(this.targetPilot + 0x68);
            IL2CPP_WRITE_BARRIER(sp, MEM64(this.targetPilot + 0x68));
            if (targets == 0) goto L_2093E24;
            MEM32(targets + 0x1C) = (MEM32(targets + 0x1C) + 1);
            if (MEM64(targets + 0x10) == 0) {
                x1 = MEM64(this.targetPilot + 0x68);
                x2 = 0x42200000;
                goto L_2093E24;
            }
            if (MEM64(targets + 0x18) >= MEM32(MEM64(targets + 0x10) + 0x18)) {
                x1 = MEM64(this.targetPilot + 0x68);
                x2 = 0x42200000;
                x9 = methodof(System.Collections.Generic.List<AISpecificTarget>.Add());
                goto L_2093E00;
            }
            MEM32(targets + 0x18) = (MEM64(targets + 0x18) + 1);
            MEM64((MEM64(targets + 0x10) + MEM64(targets + 0x18)) + 0x20) = MEM64(this.targetPilot + 0x68);
            MEM64(((MEM64(targets + 0x10) + MEM64(targets + 0x18)) + 0x20) + 0x8) = 0x42200000;
            IL2CPP_WRITE_BARRIER(((MEM64(targets + 0x10) + MEM64(targets + 0x18)) + 0x20), 0);
            goto L_2093E14;
            L_2093E00:
            System.Collections.Generic.List<AISpecificTarget>.AddWithResize(targets, x1);
            L_2093E14:
            return;
            L_2093E24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2093E28 Offset: 0x2093E28
        public Person get_TargetPilot()
        {
            return this.targetPilot;
        }

        // RVA: 0x20939C8 Offset: 0x20939C8
        public void set_TargetPilot(Person value)
        {
            if ((*(0x3B0B869) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2093A04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B869) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2093A04:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x50);
                x21 = this.targetPilot;
                goto L_2093A18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x50);
            x21 = this.targetPilot;
            L_2093A18:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_2093A48;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value); // tail call
            return;
            L_2093A48:
            return;
        }

        // RVA: 0x2093A58 Offset: 0x2093A58
        private void SetHostileToTargetFaction()
        {
            if ((*(0x3B0B86A) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2093A84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B86A) = 1;
            L_2093A84:
            if (this.targetPilot == 0) goto L_2093B7C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.targetPilot + 0x88);
                goto L_2093AA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.targetPilot + 0x88);
            L_2093AA8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2093B54;
            if (this.targetPilot == 0) {
                x0 = t1;
                goto L_2093B7C;
            }
            if (MEM64(this.targetPilot + 0x88) == 0) {
                x0 = MEM64(this.targetPilot + 0x88);
                goto L_2093B7C;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsValidInGame(MEM64(this.targetPilot + 0x88));
            if ((t2 & 1) == 0) goto L_2093B54;
            if (MEM64(this + 0x38) == 0) {
                x0 = t2;
                goto L_2093B7C;
            }
            if (this.targetPilot == 0) {
                x0 = t2;
                goto L_2093B7C;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_2093B7C;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(MEM64(MEM64(this + 0x38) + 0x148), MEM64(this.targetPilot + 0x88));
            if (MEM64(this + 0x38) == 0) {
                x0 = t3;
                goto L_2093B7C;
            }
            if (this.targetPilot == 0) {
                x0 = t3;
                goto L_2093B7C;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = t3;
                goto L_2093B7C;
            }
            if ((t3 & 1) == 0) {
                x8 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_2093B60;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(MEM64(MEM64(this + 0x38) + 0x148), MEM64(this.targetPilot + 0x88));
            if (t4 == 0) goto L_2093B54;
            if (MEM64(this + 0x38) == 0) {
                x0 = t4;
                goto L_2093B7C;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x148);
                x1 = t4;
                goto L_2093B7C;
            }
            Pixelfactor.IP.Engine.Factions.Faction.UpdateHostilityCoolDownTime(MEM64(MEM64(this + 0x38) + 0x148), t4, 0); // tail call
            return;
            L_2093B54:
            return;
            L_2093B60:
            return Pixelfactor.IP.Engine.Factions.Faction.SetAsHostileTo(x8, t4, 0, 0); // tail call
            L_2093B7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2093E30 Offset: 0x2093E30
        protected override string GetStatusTextInternal(Faction localFaction)
        {
            if ((*(0x3B0B86B) & 1) != 0) {
                x1 = localFaction;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2093E7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Hunting" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Searching" /* string literal */);
            *(0x3B0B86B) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2093E7C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.targetPilot;
                goto L_2093E90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.targetPilot;
            L_2093E90:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2093EB0;
            x8 = &slot("Hunting" /* string literal */);
            goto L_2093EC0;
            L_2093EB0:
            if (this.searchOperation == 0) goto L_2093ED0;
            x8 = &slot("Searching" /* string literal */);
            L_2093EC0:
            return MEM64(x8);
            L_2093ED0:
        }

        // RVA: 0x2093F54 Offset: 0x2093F54
        public override void OnFleetFailedToFindPathToTarget()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveBountyHunterOrder.set_TargetPilot(this, 0); // tail call
            return;
        }

        // RVA: 0x2093F5C Offset: 0x2093F5C
        public override bool CanFleetAttack()
        {
            return 1;
        }

        // RVA: 0x2093F64 Offset: 0x2093F64
        public override bool CanFleetIntercept()
        {
            return 1;
        }

        // RVA: 0x2093F6C Offset: 0x2093F6C
        public void .ctor()
        {
            this.lastStartSearchTime = -0x800001;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
