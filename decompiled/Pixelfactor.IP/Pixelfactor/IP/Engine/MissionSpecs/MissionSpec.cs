// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.MissionSpecs
// TypeDefIndex: 1758
// ============================================================================
namespace Pixelfactor.IP.Engine.MissionSpecs
{
    public abstract class MissionSpec : MonoBehaviour
    {
        // ---- Fields ----
        private Faction faction; // 0x18
        private EngineASX engine; // 0x20
        public double ExpiryTime; // 0x28
        private bool hasInit; // 0x30
        public Mission MissionPrefab; // 0x38
        private int profitCredits; // 0x40
        private int rewardCredits; // 0x44
        private int uniqueId; // 0x48
        private Unit unit; // 0x50
        private bool destroyed; // 0x58

        // ---- Methods ----

        // RVA: 0x2072C98 Offset: 0x2072C98
        public int get_UniqueId()
        {
            return this.uniqueId;
        }

        // RVA: 0x2072CA0 Offset: 0x2072CA0
        public void set_UniqueId(int value)
        {
            this.uniqueId = value;
            return;
        }

        // RVA: 0x2072CA8 Offset: 0x2072CA8
        public EngineASX get_Engine()
        {
            return this.engine;
        }

        // RVA: 0x2072CB0 Offset: 0x2072CB0
        private void set_Engine(EngineASX value)
        {
            if ((*(0x3B0B6F7) & 1) != 0) {
                x1 = value;
                x19 = this;
                x21 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_2072CEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6F7) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_2072CEC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x20);
                x22 = this.engine;
                goto L_2072D04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x20);
            x22 = this.engine;
            L_2072D04:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_2072DC8;
            MEM64(x20) = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x20);
                goto L_2072D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x20);
            L_2072D3C:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_2072D64;
            if (x22 == 0) {
                x0 = t2;
                goto L_2072DD8;
            }
            Pixelfactor.IP.Engine.EngineASX.DeregisterMissionSpec(x22, this);
            L_2072D64:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(x20);
                goto L_2072D78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(x20);
            L_2072D78:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_2072DC8;
            if (((this.uniqueId >> 31) & 1) == 0) goto L_2072DA8;
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_2072DD8;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetUniqueJobId(MEM64(x20));
            this.uniqueId = t4;
            L_2072DA8:
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_2072DD8;
            }
            Pixelfactor.IP.Engine.EngineASX.RegisterMissionSpec(MEM64(x20), this); // tail call
            return;
            L_2072DC8:
            return;
            L_2072DD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2072DDC Offset: 0x2072DDC
        public bool get_WaitTimeExpired()
        {
            if ((*(0x3B0B6F8) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2072E10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B6F8) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2072E10:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2072E20;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2072E20:
            if (*(0x3B067FB) != 0) goto L_2072E40;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2072E40:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2072E54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2072E54:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2072E7C;
            return (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) > this.ExpiryTime ? 1 : 0);
            L_2072E7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2072E80 Offset: 0x2072E80
        public Faction get_Faction()
        {
            return this.faction;
        }

        // RVA: 0x2072E88 Offset: 0x2072E88
        public void RecalculateRewardAndProfit()
        {
            if ((*(0x3B0B6F9) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2072EC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B6F9) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2072EC0:
            t1 = UnityEngine.Random.get_value();
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = t1;
                goto L_2072EDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = t1;
            L_2072EDC:
            if (*(0x3B07B16) != 0) goto L_2072EFC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2072EFC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2072F10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2072F10:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2072F78;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2072F78;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) == 0) goto L_2072F78;
            t2 = powf(f8, MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1C8) + 0x30));
            t3 = INDIRECT_CALL(MEM64(MEM64(this) + 0x198))(this, MEM64(MEM64(this) + 0x1A0), x2, x3, x4, x5, x6, x7);
            this.rewardCredits = t3;
            t4 = INDIRECT_CALL(MEM64(MEM64(this) + 0x188))(this, MEM64(MEM64(this) + 0x190), x2, x3, x4, x5, x6, x7);
            this.profitCredits = t4;
            return;
            L_2072F78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2072F7C Offset: 0x2072F7C
        public void SetFaction(Faction value, bool updateParent)
        {
            if ((*(0x3B0B6FA) & 1) != 0) {
                x1 = value;
                x19 = this;
                x2 = updateParent;
                x20 = updateParent;
                x22 = value;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_2072FD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionSpec>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissionSpec>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6FA) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_2072FD8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = (this + 0x18);
                x23 = this.faction;
                goto L_2072FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = (this + 0x18);
            x23 = this.faction;
            L_2072FF0:
            t1 = UnityEngine.Object.op_Inequality(x23, value);
            if ((t1 & 1) == 0) goto L_2073114;
            MEM64(x21) = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = MEM64(x21);
                goto L_2073028;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = MEM64(x21);
            L_2073028:
            t2 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t2 & 1) == 0) goto L_207305C;
            if (x23 == 0) {
                x0 = t2;
                goto L_2073128;
            }
            if (MEM64(x23 + 0x1B8) == 0) {
                x0 = MEM64(x23 + 0x1B8);
                goto L_2073128;
            }
            System.Collections.Generic.List<object>.Remove(MEM64(x23 + 0x1B8), this);
            L_207305C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(x21);
                goto L_2073070;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(x21);
            L_2073070:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_20730E0;
            if (MEM64(x21) == 0) {
                x0 = t3;
                goto L_2073128;
            }
            if (MEM64(MEM64(x21) + 0x1B8) == 0) {
                x0 = MEM64(MEM64(x21) + 0x1B8);
                goto L_2073128;
            }
            MEM32(MEM64(MEM64(x21) + 0x1B8) + 0x1C) = (MEM32(MEM64(MEM64(x21) + 0x1B8) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x21) + 0x1B8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x21) + 0x1B8);
                goto L_2073128;
            }
            if (MEM64(MEM64(MEM64(x21) + 0x1B8) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x21) + 0x1B8) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x21) + 0x1B8);
                x9 = methodof(System.Collections.Generic.List<MissionSpec>.Add());
                goto L_20730FC;
            }
            MEM32(MEM64(MEM64(x21) + 0x1B8) + 0x18) = (MEM64(MEM64(MEM64(x21) + 0x1B8) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x21) + 0x1B8) + 0x10) + MEM64(MEM64(MEM64(x21) + 0x1B8) + 0x18)) + 0x20) = this;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x21) + 0x1B8) + 0x10) + MEM64(MEM64(MEM64(x21) + 0x1B8) + 0x18)) + 0x20), this);
            L_20730E0:
            if ((updateParent & 1) == 0) goto L_2073114;
            L_20730E4:
            Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.SetParent(this); // tail call
            return;
            L_20730FC:
            System.Collections.Generic.List<object>.AddWithResize(x0, this);
            if ((updateParent & 1) != 0) goto L_20730E4;
            L_2073114:
            return;
            L_2073128:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20732A4 Offset: 0x20732A4
        public Unit get_Unit()
        {
            return this.unit;
        }

        // RVA: 0x20732AC Offset: 0x20732AC
        public void SetUnit(Unit value, bool updateParent)
        {
            if ((*(0x3B0B6FB) & 1) != 0) {
                x1 = value;
                x19 = this;
                x2 = updateParent;
                x20 = updateParent;
                x23 = value;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20732FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6FB) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_20732FC:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = (this + 0x50);
                x22 = this.unit;
                goto L_2073314;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = (this + 0x50);
            x22 = this.unit;
            L_2073314:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_2073468;
            MEM64(x21) = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = MEM64(x21);
                goto L_207334C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = MEM64(x21);
            L_207334C:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = 0x3b06000;
                goto L_20733C8;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = 0x3b06000;
                goto L_207337C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x25 = 0x3b06000;
            L_207337C:
            if (MEM8(x25 + 0x7FB) != 0) goto L_2073398;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_2073398:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20733AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20733AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_207347C;
            }
            Pixelfactor.IP.Engine.EngineASX.DeregisterMissionSpecFromUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), x22, this);
            L_20733C8:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(x21);
                goto L_20733DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(x21);
            L_20733DC:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_207344C;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_2073400;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_2073400:
            if (MEM8(x25 + 0x7FB) != 0) goto L_207341C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_207341C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_2073430;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_2073430:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_207347C;
            }
            Pixelfactor.IP.Engine.EngineASX.RegisterMissionSpecAtUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), this.unit, this);
            L_207344C:
            if ((updateParent & 1) == 0) goto L_2073468;
            Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.SetParent(this); // tail call
            return;
            L_2073468:
            return;
            L_207347C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2073480 Offset: 0x2073480
        public int get_RewardCredits()
        {
            return this.rewardCredits;
        }

        // RVA: 0x2073488 Offset: 0x2073488
        public void set_RewardCredits(int value)
        {
            this.rewardCredits = value;
            return;
        }

        // RVA: 0x2073490 Offset: 0x2073490
        public int get_ProfitCredits()
        {
            return this.profitCredits;
        }

        // RVA: 0x2073498 Offset: 0x2073498
        public void set_ProfitCredits(int value)
        {
            this.profitCredits = value;
            return;
        }

        // RVA: 0x20734A0 Offset: 0x20734A0
        public void Init()
        {
            if ((*(0x3B0B6FC) & 1) != 0) {
                x19 = this;
                goto L_20734D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6FC) = 1;
            L_20734D8:
            if (this.hasInit != 0) goto L_20735A8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20734F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20734F8:
            if (*(0x3B067FB) != 0) goto L_2073518;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2073518:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2073534;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            x20 = &slot(typeof(UnityEngine.Object));
            L_2073534:
            Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.set_Engine(this, MEM64(MEM64(x0 + 0xB8) + 0x10));
            t1 = Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.FindParentUnit(this);
            Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.SetUnit(this, t1, 0);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_2073570;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.unit;
            L_2073570:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x1 = 0;
                goto L_2073594;
            }
            if (this.unit == 0) {
                x0 = t2;
                x1 = 0;
                goto L_20735B4;
            }
            x1 = MEM64(this.unit + 0xA8);
            L_2073594:
            Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.SetFaction(this, x1, 0);
            this.hasInit = 1;
            L_20735A8:
            return;
            L_20735B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x207312C Offset: 0x207312C
        public void SetParent()
        {
            if ((*(0x3B0B6FD) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2073160;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6FD) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2073160:
            t1 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_2073184;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_2073184:
            t2 = UnityEngine.Object.op_Implicit(x20);
            if ((t2 & 1) == 0) goto L_2073278;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_20731A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.unit;
            L_20731A8:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            t4 = UnityEngine.Component.get_gameObject(this);
            if (t4 == 0) {
                x0 = t4;
                goto L_20732A0;
            }
            t5 = UnityEngine.GameObject.get_transform(t4);
            if ((t3 & 1) == 0) {
                x0 = t5;
                x20 = t5;
                goto L_2073284;
            }
            if (this.unit == 0) {
                x0 = this.unit;
                goto L_20732A0;
            }
            t6 = UnityEngine.Component.get_gameObject(this.unit);
            if (t6 == 0) {
                x0 = t6;
                goto L_20732A0;
            }
            t7 = UnityEngine.GameObject.get_transform(t6);
            if (t5 == 0) {
                x0 = t7;
                goto L_20732A0;
            }
            UnityEngine.Transform.SetParent(t5, t7);
            t8 = UnityEngine.Component.get_gameObject(this);
            if (t8 == 0) {
                x0 = t8;
                goto L_20732A0;
            }
            t9 = UnityEngine.GameObject.get_transform(t8);
            if (*(0x3B0666F) != 0) {
                x0 = t9;
                x19 = t9;
                goto L_2073248;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x19 = t9;
            L_2073248:
            if (x19 == 0) goto L_20732A0;
            UnityEngine.Transform.set_localPosition(x19, 0); // tail call
            return;
            L_2073278:
            return;
            L_2073284:
            if (x20 == 0) goto L_20732A0;
            UnityEngine.Transform.SetParent(x20, 0); // tail call
            return;
            L_20732A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20735B8 Offset: 0x20735B8
        public Unit FindParentUnit()
        {
            if ((*(0x3B0B6FE) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Unit>()));
                goto L_20735EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Unit>()));
            *(0x3B0B6FE) = 1;
            x20 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Unit>()));
            L_20735EC:
            UnityEngine.Component.get_gameObject(this);
            return Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(x0); // tail call
        }

        // RVA: 0x206F330 Offset: 0x206F330
        public virtual bool IsValid()
        {
            if ((*(0x3B0B6FF) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_206F364;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6FF) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_206F364:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_206F378;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.unit;
            L_206F378:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_206F3B8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = this.faction;
                goto L_206F3A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = this.faction;
            L_206F3A0:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_206F3B8:
            return 0;
        }

        // RVA: 0x2073608 Offset: 0x2073608
        public Mission CreateMission(Faction factionTakingOnMission)
        {
            if ((*(0x3B0B700) & 1) != 0) {
                x19 = factionTakingOnMission;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2073644;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B700) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2073644:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x208))(this, MEM64(MEM64(this) + 0x210), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t1;
                goto L_2073670;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t1;
            L_2073670:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2073788;
            if (x21 == 0) {
                x0 = t2;
                goto L_207379C;
            }
            MEM64(x21 + 0x40) = this.faction;
            IL2CPP_WRITE_BARRIER((x21 + 0x40), this.faction);
            t3 = UnityEngine.Component.get_transform(x21);
            if (this.engine == 0) {
                x0 = t3;
                goto L_207379C;
            }
            if (MEM64(this.engine + 0x678) == 0) {
                x0 = MEM64(this.engine + 0x678);
                goto L_207379C;
            }
            t4 = UnityEngine.Component.get_transform(MEM64(this.engine + 0x678));
            if (t3 == 0) {
                x0 = t4;
                goto L_207379C;
            }
            UnityEngine.Transform.SetParent(t3, t4);
            t5 = UnityEngine.Component.get_transform(x21);
            if (*(0x3B0666F) != 0) {
                x0 = t5;
                x22 = t5;
                goto L_2073704;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x22 = t5;
            L_2073704:
            if (x22 == 0) goto L_207379C;
            UnityEngine.Transform.set_localPosition(x22, 0);
            MEM64(x21 + 0x58) = this.profitCredits;
            t6 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1E8))(this, MEM64(MEM64(this) + 0x1F0), x2, x3, x4, x5, x6, x7);
            MEM32(x21 + 0x50) = f0;
            t7 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1D8))(this, MEM64(MEM64(this) + 0x1E0), x2, x3, x4, x5, x6, x7);
            MEM32(x21 + 0x28) = f0;
            MEM64(x21 + 0x48) = factionTakingOnMission;
            IL2CPP_WRITE_BARRIER((x21 + 0x48), factionTakingOnMission);
            Pixelfactor.IP.Engine.Mission.Init(x21);
            Pixelfactor.IP.Engine.Mission.InitObjectives(x21);
            L_2073788:
            return x21;
            L_207379C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20737A0 Offset: 0x20737A0
        public virtual int CalculateProfitCredits(float profitability)
        {
            return 0;
        }

        // RVA: 0x20737A8 Offset: 0x20737A8
        public virtual int CalculateRewardCredits(float profitability)
        {
            return 0;
        }

        // RVA: 0x20737B0 Offset: 0x20737B0
        public virtual bool CanAcceptMission()
        {
            return 1;
        }

        public abstract string CalculateBrief();

        public abstract string CalculateMissionSpecTitle();

        // RVA: 0x20737B8 Offset: 0x20737B8
        public virtual float CalculateCompletionOpinionChange()
        {
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2073820;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_2073820;
            }
            if (MEM64(t1 + 0x1C8) == 0) {
                x0 = t1;
                goto L_2073820;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_2073820;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t2 == 0) {
                x0 = t2;
                goto L_2073820;
            }
            if (MEM64(t2 + 0x1C8) == 0) {
                x0 = t2;
                goto L_2073820;
            }
            return t2;
            L_2073820:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2073824 Offset: 0x2073824
        public virtual float CalculateFailureOpinionChange()
        {
            return this;
        }

        // RVA: 0x20711F8 Offset: 0x20711F8
        public virtual void OnDisplayedToPlayer()
        {
            return;
        }

        // RVA: 0x207382C Offset: 0x207382C
        protected virtual Mission createMission()
        {
            return 0;
        }

        // RVA: 0x2073834 Offset: 0x2073834
        public void SafeDestroy()
        {
            if ((*(0x3B0B701) & 1) != 0) {
                x19 = this;
                goto L_2073860;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B701) = 1;
            L_2073860:
            if (this.destroyed != 0) goto L_20738B0;
            Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.Cleanup(this);
            t1 = UnityEngine.Component.get_gameObject(this);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_207389C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_207389C:
            UnityEngine.Object.Destroy(x20);
            this.destroyed = 1;
            L_20738B0:
            return;
        }

        // RVA: 0x20738BC Offset: 0x20738BC
        private void Cleanup()
        {
            Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.SetUnit(this, 0, 0);
            Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.SetFaction(this, 0, 0);
            Pixelfactor.IP.Engine.MissionSpecs.MissionSpec.set_Engine(this, 0); // tail call
            return;
        }

        // RVA: 0x20738F0 Offset: 0x20738F0
        public virtual void AutoNameGameObject()
        {
            if ((*(0x3B0B702) & 1) != 0) {
                x20 = this;
                goto L_2073930;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: {1}" /* string literal */);
            *(0x3B0B702) = 1;
            L_2073930:
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = System.Object.GetType(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_20739C4;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(t2) + 0x1B8))(t2, MEM64(MEM64(t2) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_c = this.uniqueId;
            il2cpp_helper_0xB0EA88(typeof(int));
            t4 = System.String.Format("{0}: {1}" /* string literal */, t3, x0);
            if (t1 == 0) {
                x0 = t4;
                goto L_20739C4;
            }
            UnityEngine.Object.set_name(t1, t4);
            return;
            L_20739C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public abstract JobType get_JobType();

        // RVA: 0x2070004 Offset: 0x2070004
        protected void .ctor()
        {
            this.uniqueId = -1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
