// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.MissionSpecs
// TypeDefIndex: 1754
// ============================================================================
namespace Pixelfactor.IP.Engine.MissionSpecs
{
    public class DeliverShipMissionSpec : MissionSpec
    {
        // ---- Fields ----
        public Unit DestinationUnit; // 0x60
        public UnitClass UnitClass; // 0x68

        // ---- Methods ----

        // RVA: 0x207120C Offset: 0x207120C
        public override bool IsValid()
        {
            if ((*(0x3B0B6E9) & 1) != 0) {
                x19 = this;
                goto L_2071238;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6E9) = 1;
            L_2071238:
            t1 = Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.IsValid(this);
            if ((t1 & 1) == 0) goto L_20712B4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.UnitClass;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2071260;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.UnitClass;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2071260:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20712B4;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.DestinationUnit;
                goto L_2071288;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.DestinationUnit;
            L_2071288:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_20712B4;
            if (this.DestinationUnit == 0) {
                x0 = this.DestinationUnit;
                goto L_20712C4;
            }
            return Pixelfactor.IP.Engine.Unit.get_IsDockable(this.DestinationUnit); // tail call
            L_20712B4:
            return 0;
            L_20712C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20712C8 Offset: 0x20712C8
        public override int CalculateProfitCredits(float profitability)
        {
        }

        // RVA: 0x2071520 Offset: 0x2071520
        public override int CalculateRewardCredits(float profitability)
        {
            return Pixelfactor.IP.Engine.MissionSpecs.DeliverShipMissionSpec.CalculatePlayerReward(this, profitability); // tail call
        }

        // RVA: 0x2071524 Offset: 0x2071524
        public override string CalculateBrief()
        {
            if ((*(0x3B0B6EA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2071590;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("We urgently need a {0} class ship delivered to {1} in the {2} sector. We will pay the full value of the ship plus a percentage for your trouble." /* string literal */);
            *(0x3B0B6EA) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2071590:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20715A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20715A0:
            if (*(0x3B067FB) != 0) goto L_20715C0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20715C0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20715D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20715D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2071754;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetFactionHostilityColorForPlayerTarget(MEM64(MEM64(x0 + 0xB8) + 0x10), this.DestinationUnit);
            if (this.DestinationUnit == 0) {
                x0 = t1;
                goto L_2071754;
            }
            Pixelfactor.IP.UI.Screens.UniverseMap.UniverseMapScreen.ColorBySecurity(MEM64(this.DestinationUnit + 0x20));
            if (this.UnitClass == 0) {
                x0 = this.UnitClass;
                goto L_2071754;
            }
            t2 = Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(this.UnitClass, 0);
            if (MEM64(this + 0x20) == 0) {
                x0 = t2;
                goto L_2071754;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(this + 0x20));
            if (t3 == 0) {
                x0 = t3;
                goto L_2071754;
            }
            t4 = Pixelfactor.IP.UnityRichTextHelper.Color(t2, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                f10 = f2;
                f11 = f3;
                f12 = f0;
                f13 = f1;
                f14 = f2;
                f15 = f3;
                f8 = f0;
                f9 = f1;
                x20 = t4;
                x21 = this.DestinationUnit;
                goto L_2071690;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            f10 = f2;
            f11 = f3;
            f12 = f0;
            f13 = f1;
            f14 = f2;
            f15 = f3;
            f8 = f0;
            f9 = f1;
            x20 = t4;
            x21 = this.DestinationUnit;
            L_2071690:
            t5 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x21, 0);
            t6 = Pixelfactor.IP.UnityRichTextHelper.Color(t5, 0);
            if (this.DestinationUnit == 0) {
                x0 = t6;
                goto L_2071754;
            }
            if (MEM64(this + 0x20) == 0) {
                x0 = t6;
                goto L_2071754;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                x19 = MEM64(MEM64(this + 0x20) + 0x2C8);
                x21 = t6;
                x22 = MEM64(this.DestinationUnit + 0x20);
                x23 = &slot("We urgently need a {0} class ship delivered to {1} in the {2} sector. We will pay the full value of the ship plus a percentage for your trouble." /* string literal */);
                goto L_20716F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            x19 = MEM64(MEM64(this + 0x20) + 0x2C8);
            x21 = t6;
            x22 = MEM64(this.DestinationUnit + 0x20);
            x23 = &slot("We urgently need a {0} class ship delivered to {1} in the {2} sector. We will pay the full value of the ship plus a percentage for your trouble." /* string literal */);
            L_20716F4:
            t7 = Pixelfactor.IP.Engine.TextFormattingHelper.GetSectorNameAndDistance(x22, x19);
            t8 = Pixelfactor.IP.UnityRichTextHelper.Color(t7, 0);
            return System.String.Format(MEM64(x23), x20, x21, t8); // tail call
            L_2071754:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2071758 Offset: 0x2071758
        public override string CalculateMissionSpecTitle()
        {
            if ((*(0x3B0B6EB) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20717A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Deliver a {0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Deliver a ship" /* string literal */);
            *(0x3B0B6EB) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20717A4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.UnitClass;
                goto L_20717B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.UnitClass;
            L_20717B8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_207183C;
            if (this.UnitClass == 0) {
                x0 = this.UnitClass;
                goto L_2071854;
            }
            t2 = Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(this.UnitClass, 0);
            if (MEM64(this + 0x20) == 0) {
                x0 = t2;
                goto L_2071854;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(this + 0x20));
            if (t3 == 0) {
                x0 = t3;
                goto L_2071854;
            }
            t4 = Pixelfactor.IP.UnityRichTextHelper.Color(t2, 0);
            return System.String.Format("Deliver a {0}" /* string literal */, t4); // tail call
            L_207183C:
            return "Deliver a ship" /* string literal */;
            L_2071854:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2071858 Offset: 0x2071858
        protected override Mission createMission()
        {
            if ((*(0x3B0B6EC) & 1) != 0) {
                x19 = this;
                goto L_207189C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<DeliverShipMission>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6EC) = 1;
            L_207189C:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2071930;
            }
            t1 = UnityEngine.Component.get_gameObject(MEM64(this + 0x38));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_20718D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_20718D4:
            t2 = UnityEngine.Object.Instantiate<object>(x20);
            if (t2 == 0) {
                x0 = t2;
                goto L_2071930;
            }
            t3 = UnityEngine.GameObject.GetComponent<object>(t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_2071930;
            }
            MEM64(t3 + 0x98) = this.UnitClass;
            IL2CPP_WRITE_BARRIER((t3 + 0x98), this.UnitClass);
            MEM64(t3 + 0x90) = this.DestinationUnit;
            IL2CPP_WRITE_BARRIER((t3 + 0x90), this.DestinationUnit);
            Pixelfactor.IP.Engine.MissionSpecs.DeliverShipMissionSpec.ProvideIntel(this, x1);
            return t3;
            L_2071930:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20712CC Offset: 0x20712CC
        private int CalculatePlayerReward(float profitability)
        {
            if ((*(0x3B0B6ED) & 1) != 0) {
                f8 = f0;
                x1 = profitability;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x20 = this;
                goto L_2071314;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B6ED) = 1;
            f8 = f0;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2071314:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2071324;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2071324:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_2071344;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_2071344:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2071358;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2071358:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207151C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_207151C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) == 0) goto L_207151C;
            if (this.UnitClass == 0) goto L_207151C;
            if (MEM8(x21 + 0xB16) != 0) {
                f10 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x34);
                f8 = (f8 >= 0 ? min(f8, ?) : 0);
                f9 = ?;
                x20 = MEM32(this.UnitClass + 0xC0);
                goto L_20713B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x19);
            MEM8(x21 + 0xB16) = 1;
            f10 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x34);
            f8 = (f8 >= 0 ? min(f8, ?) : 0);
            f9 = ?;
            x0 = MEM64(x19);
            x20 = MEM32(this.UnitClass + 0xC0);
            L_20713B4:
            if (MEM32(x0 + 0xE0) != 0) goto L_20713C4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x19);
            L_20713C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207151C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_207151C;
            if (*(0x3B06C10) != 0) {
                f8 = ((f8 * (f10 + ?)) + f9);
                f9 = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x48C) * (float)(x20));
                goto L_2071414;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f8 = ((f8 * (f10 + ?)) + f9);
            f9 = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x48C) * (float)(x20));
            L_2071414:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f9 = (f8 * f9);
                x0 = typeof(System.Math);
                goto L_2071430;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f9 = (f8 * f9);
            L_2071430:
            modf((sp + 8));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_2071460;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_2071488;
            }
            f0 = local_8;
            f1 = ?;
            goto L_2071474;
            L_2071460:
            if (f0 != ?) {
                f1 = ?;
                goto L_2071494;
            }
            f0 = local_8;
            f1 = ?;
            L_2071474:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_207149C;
            L_2071488:
            f0 = ((int)((f8 + f1)));
            goto L_207149C;
            L_2071494:
            f0 = ((int)((f8 + f1)));
            L_207149C:
            if (MEM8(x21 + 0xB16) != 0) {
                x20 = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
                goto L_20714D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            x20 = (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            L_20714D0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_20714E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_20714E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_207151C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_207151C;
            return (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x490) + x20);
            L_207151C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2071934 Offset: 0x2071934
        private void ProvideIntel(DeliverShipMission mission)
        {
            if ((*(0x3B0B6EE) & 1) != 0) {
                x0 = this;
                x1 = mission;
                x19 = this;
                goto L_2071974;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6EE) = 1;
            L_2071974:
            if (this.DestinationUnit == 0) goto L_2071B94;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM64(this.DestinationUnit + 0x20);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2071998;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM64(this.DestinationUnit + 0x20);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2071998:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_20719B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_20719B8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20719CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20719CC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2071B94;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_2071B94;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(t1 + 0xA0);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2071A04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(t1 + 0xA0);
            x22 = &slot(typeof(UnityEngine.Object));
            L_2071A04:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2071B80;
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_2071B94;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this + 0x18) + 0xA0);
                goto L_2071A34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(this + 0x18) + 0xA0);
            L_2071A34:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_2071B00;
            if (MEM64(this + 0x50) == 0) {
                x0 = t3;
                goto L_2071B94;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this + 0x50) + 0x20);
                goto L_2071A64;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(this + 0x50) + 0x20);
            L_2071A64:
            t4 = UnityEngine.Object.op_Inequality(x20, x21);
            if ((t4 & 1) == 0) goto L_2071B00;
            if (MEM64(this + 0x18) == 0) {
                x0 = t4;
                goto L_2071B94;
            }
            if (MEM64(this + 0x50) == 0) {
                x0 = t4;
                goto L_2071B94;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this + 0x18) + 0xA0);
                x22 = MEM64(MEM64(this + 0x50) + 0x20);
                goto L_2071AA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(MEM64(this + 0x18) + 0xA0);
            x22 = MEM64(MEM64(this + 0x50) + 0x20);
            L_2071AA0:
            if (MEM8(x24 + 0x7FB) != 0) goto L_2071ABC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_2071ABC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2071AD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2071AD0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2071B94;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x21 == 0) {
                x0 = t5;
                goto L_2071B94;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.TrySharePathWithFaction(x21, x22, x20, t5);
            L_2071B00:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2071B10;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2071B10:
            if (MEM8(x24 + 0x7FB) != 0) goto L_2071B2C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_2071B2C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2071B40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2071B40:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2071B94;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t6 == 0) {
                x0 = t6;
                goto L_2071B94;
            }
            if (MEM64(t6 + 0xA0) == 0) {
                x0 = MEM64(t6 + 0xA0);
                goto L_2071B94;
            }
            return Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(t6 + 0xA0), this.DestinationUnit, 1); // tail call
            L_2071B80:
            return;
            L_2071B94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2071B98 Offset: 0x2071B98
        public override JobType get_JobType()
        {
            return 2;
        }

        // RVA: 0x2071BA0 Offset: 0x2071BA0
        public void .ctor()
        {
            MEM32(this + 0x48) = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
