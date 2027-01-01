// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1892
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveMineOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        private MineSearchOperation searchOperation; // 0x50
        public const float MaxDistanceFromMine = 100;
        public const float MinDistanceFromMine = 70;
        private const float mineTargetScoreDistanceScore = 7;
        private const float mineTargetScoreGroupsScore = 1;
        private const float mineTargetScoreRandomness = 1;
        public MineOrder MineObjective; // 0x58
        private Unit mineTarget; // 0x60
        private float angleFromAsteroid; // 0x68
        private float distanceFromAsteroid; // 0x6C
        private ActiveMineOrderState state; // 0x70

        // ---- Methods ----

        // RVA: 0x2097F30 Offset: 0x2097F30
        public ActiveMineOrderState get_State()
        {
            return this.state;
        }

        // RVA: 0x2097F38 Offset: 0x2097F38
        internal void set_State(ActiveMineOrderState value)
        {
            this.state = value;
            return;
        }

        // RVA: 0x2097F40 Offset: 0x2097F40
        public void ChangeState(ActiveMineOrderState newState)
        {
            if ((*(0x3B0B89D) & 1) != 0) {
                x1 = newState;
                x19 = this;
                x20 = newState;
                goto L_2097F88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("MineObjective: Cannot change state because no mine target set" /* string literal */);
            *(0x3B0B89D) = 1;
            L_2097F88:
            if (this.state == newState) goto L_2098004;
            this.state = newState;
            if (newState == 0) goto L_2098028;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.mineTarget;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2097FB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.mineTarget;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2097FB8:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_2098010;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = MEM64(this + 0x38);
                x21 = &slot("MineObjective: Cannot change state because no mine target set" /* string literal */);
                goto L_2097FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = MEM64(this + 0x38);
            x21 = &slot("MineObjective: Cannot change state because no mine target set" /* string literal */);
            L_2097FF0:
            UnityEngine.Debug.LogWarning(MEM64(x21), x20);
            this.state = 0;
            L_2098004:
            return;
            L_2098010:
            if (this.state == 2) goto L_20980B4;
            if (this.state == 1) goto L_209803C;
            if (this.state != 0) goto L_2098004;
            L_2098028:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder.ChangeMineTarget(this, 0); // tail call
            return;
            L_209803C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.mineTarget;
                goto L_2098050;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.mineTarget;
            L_2098050:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_209807C;
            if (this.mineTarget == 0) {
                x0 = t2;
                goto L_2098130;
            }
            if (MEM8(this.mineTarget + 0x30) == 0) goto L_209807C;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder.SetTargetToMineTarget(this);
            L_209807C:
            t3 = UnityEngine.Random.get_value();
            this.angleFromAsteroid = (t3 * 0x43b40000);
            t4 = UnityEngine.Random.Range(0, x1);
            this.distanceFromAsteroid = t4;
            goto L_2098004;
            L_20980B4:
            t5 = UnityEngine.Random.get_value();
            this.angleFromAsteroid = (t5 * 0x43b40000);
            t6 = UnityEngine.Random.Range(0, x1);
            this.distanceFromAsteroid = t6;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.mineTarget;
                goto L_20980FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.mineTarget;
            L_20980FC:
            t7 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t7 & 1) == 0) goto L_2098004;
            if (this.mineTarget == 0) {
                x0 = t7;
                goto L_2098130;
            }
            if (MEM8(this.mineTarget + 0x30) == 0) goto L_2098004;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder.SetTargetToMineTarget(this); // tail call
            return;
            L_2098130:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2098134 Offset: 0x2098134
        public void ClearMineTarget()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder.ChangeMineTarget(this, 0); // tail call
            return;
        }

        // RVA: 0x2098484 Offset: 0x2098484
        public void ChangeMineTarget(Unit newMineTarget)
        {
            if ((*(0x3B0B89E) & 1) != 0) {
                x1 = newMineTarget;
                x19 = this;
                x20 = newMineTarget;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_20984C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B89E) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_20984C0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0x60);
                x22 = this.mineTarget;
                goto L_20984D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0x60);
            x22 = this.mineTarget;
            L_20984D8:
            t1 = UnityEngine.Object.op_Inequality(x22, newMineTarget);
            if ((t1 & 1) == 0) goto L_209853C;
            MEM64(x21) = newMineTarget;
            IL2CPP_WRITE_BARRIER(x21, newMineTarget);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x21);
                goto L_2098510;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x21);
            L_2098510:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder.ChangeState(this, ((-t2) & 1)); // tail call
            return;
            L_209853C:
            return;
        }

        // RVA: 0x209854C Offset: 0x209854C
        public Unit get_MineTarget()
        {
            return this.mineTarget;
        }

        // RVA: 0x2098554 Offset: 0x2098554
        internal void set_MineTarget(Unit value)
        {
            this.mineTarget = value;
            IL2CPP_WRITE_BARRIER((this + 0x60), value); // tail call
            return;
        }

        // RVA: 0x2098440 Offset: 0x2098440
        public void SetRandomPositionFromAsteroid()
        {
            t1 = UnityEngine.Random.get_value();
            this.angleFromAsteroid = (t1 * 0x43b40000);
            t2 = UnityEngine.Random.Range(0, x1);
            this.distanceFromAsteroid = t2;
            return;
        }

        // RVA: 0x209855C Offset: 0x209855C
        public float get_AngleFromAsteroid()
        {
            return this;
        }

        // RVA: 0x2098564 Offset: 0x2098564
        public void set_AngleFromAsteroid(float value)
        {
            this.angleFromAsteroid = f0;
            return;
        }

        // RVA: 0x209856C Offset: 0x209856C
        public float get_DistanceFromAsteroid()
        {
            return this;
        }

        // RVA: 0x2098574 Offset: 0x2098574
        public void set_DistanceFromAsteroid(float value)
        {
            this.distanceFromAsteroid = f0;
            return;
        }

        // RVA: 0x209857C Offset: 0x209857C
        public bool get_IsMineTargetValid()
        {
            if ((*(0x3B0B89F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20985B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B89F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20985B0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.mineTarget;
                goto L_20985C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.mineTarget;
            L_20985C4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20985F0;
            if (this.mineTarget == 0) {
                x0 = t1;
                goto L_2098600;
            }
            x0 = (MEM8(this.mineTarget + 0x30) != 0 ? 1 : 0);
            goto L_20985F4;
            L_20985F0:
            x0 = 0;
            L_20985F4:
            return x0;
            L_2098600:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2098604 Offset: 0x2098604
        public override void OnReturningFromCombatState()
        {
            if (MEM8(this + 0x28) == 0) goto L_2098610;
            MEM8(this + 0x28) = 0;
            L_2098610:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder.ChangeState(this, 1); // tail call
            return;
        }

        // RVA: 0x2098618 Offset: 0x2098618
        public virtual Sector GetActualTargetSector()
        {
            if ((*(0x3B0B8A0) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2098644;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8A0) = 1;
            L_2098644:
            if (this.MineObjective == 0) goto L_20986A8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.MineObjective + 0x68);
                goto L_2098668;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.MineObjective + 0x68);
            L_2098668:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_209868C;
            }
            if (this.MineObjective == 0) {
                x0 = t1;
                goto L_20986A8;
            }
            x8 = (this.MineObjective + 0x68);
            goto L_2098698;
            L_209868C:
            if (MEM64(this + 0x38) == 0) goto L_20986A8;
            x8 = (MEM64(this + 0x38) + 0x20);
            L_2098698:
            return MEM64(x8);
            L_20986A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20986AC Offset: 0x20986AC
        protected override string GetStatusTextInternal(Faction localFaction)
        {
            if ((*(0x3B0B8A1) & 1) != 0) {
                x1 = localFaction;
                x19 = localFaction;
                x20 = this;
                goto L_2098744;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("Move to [" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Searching..." /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Move to " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Mining " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Mining [" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("]" /* string literal */);
            *(0x3B0B8A1) = 1;
            L_2098744:
            if (this.state == 2) {
                x22 = &slot("]" /* string literal */);
                x23 = &slot(typeof(Pixelfactor.IP.UnitNamer));
                x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_209885C;
            }
            if (this.state == 1) {
                x22 = &slot("]" /* string literal */);
                x23 = &slot(typeof(Pixelfactor.IP.UnitNamer));
                x24 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_209879C;
            }
            if (this.state != 0) goto L_20988EC;
            return "Searching..." /* string literal */;
            L_209879C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = this.mineTarget;
                goto L_20987B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = this.mineTarget;
            L_20987B0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20988EC;
            if (this.MineObjective == 0) {
                x0 = t1;
                goto L_2098974;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(this.MineObjective + 0x68);
                goto L_20987E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(this.MineObjective + 0x68);
            L_20987E0:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) == 0) goto L_2098904;
            if (MEM64(this + 0x38) == 0) {
                x0 = t2;
                goto L_2098974;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = this.mineTarget;
                x21 = MEM64(MEM64(this + 0x38) + 0x20);
                x22 = &slot("Move to " /* string literal */);
                goto L_209881C;
            }
            x0 = MEM64(x23);
            x20 = this.mineTarget;
            x21 = MEM64(MEM64(this + 0x38) + 0x20);
            x22 = &slot("Move to " /* string literal */);
            L_2098818:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_209881C:
            t3 = Pixelfactor.IP.UnitNamer.GetFriendlyNameInBracketsAndFactionShortNameAndLastKnownSector(localFaction, x21, x20, 1, 0);
            return System.String.Concat(MEM64(x22), t3); // tail call
            L_209885C:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x60);
                goto L_2098870;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(x20 + 0x60);
            L_2098870:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_20988EC;
            if (MEM64(x20 + 0x60) == 0) {
                x0 = t4;
                goto L_2098974;
            }
            if (MEM8(MEM64(x20 + 0x60) + 0x30) == 0) goto L_20988EC;
            if (MEM64(x20 + 0x58) == 0) {
                x0 = t4;
                goto L_2098974;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(MEM64(x20 + 0x58) + 0x68);
                goto L_20988B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(MEM64(x20 + 0x58) + 0x68);
            L_20988B0:
            t5 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t5 & 1) == 0) goto L_2098958;
            if (MEM64(x20 + 0x38) == 0) {
                x0 = t5;
                goto L_2098974;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x20 + 0x60);
                x21 = MEM64(MEM64(x20 + 0x38) + 0x20);
                x22 = &slot("Mining " /* string literal */);
                goto L_209881C;
            }
            x0 = MEM64(x23);
            x20 = MEM64(x20 + 0x60);
            x21 = MEM64(MEM64(x20 + 0x38) + 0x20);
            x22 = &slot("Mining " /* string literal */);
            goto L_2098818;
            L_20988EC:
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetStatusTextInternal(x20, x1); // tail call
            L_2098904:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = MEM64(x20 + 0x60);
                x20 = &slot("Move to [" /* string literal */);
                goto L_2098920;
            }
            x0 = MEM64(x24);
            x19 = MEM64(x20 + 0x60);
            x20 = &slot("Move to [" /* string literal */);
            L_209891C:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_2098920:
            t6 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(x19, 0);
            return System.String.Concat(MEM64(x20), t6, MEM64(x22)); // tail call
            L_2098958:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x19 = MEM64(x20 + 0x60);
                x20 = &slot("Mining [" /* string literal */);
                goto L_2098920;
            }
            x0 = MEM64(x24);
            x19 = MEM64(x20 + 0x60);
            x20 = &slot("Mining [" /* string literal */);
            goto L_209891C;
            L_2098974:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2098978 Offset: 0x2098978
        public void StartSearchForMineTarget()
        {
            if ((*(0x3B0B8A2) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchOperation));
                goto L_20989DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniversePathNode>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UniversePathNode>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchOperation));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8A2) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchOperation));
            L_20989DC:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2098C3C;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchOperation.ctor(x0);
            this.searchOperation = x0;
            IL2CPP_WRITE_BARRIER((this + 0x50), x0);
            if (MEM64((this + 0x50) + 0x8) == 0) goto L_2098C3C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64((this + 0x50) + 0x8) + 0x68);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2098A2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64((this + 0x50) + 0x8) + 0x68);
            x21 = &slot(typeof(UnityEngine.Object));
            L_2098A2C:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_2098AE8;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2098C3C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x38)) + 0x1B8))(MEM64(this + 0x38), MEM64(MEM64(MEM64(this + 0x38)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2098C3C;
            }
            t3 = Pixelfactor.IP.Engine.Fleet.get_IsHomeBaseValid(MEM64(this + 0x38));
            if ((t3 & 1) == 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x0 = t3;
                x20 = MEM64(MEM64(this + 0x38) + 0x20);
                goto L_2098AAC;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2098C3C;
            }
            t4 = Pixelfactor.IP.Engine.Fleet.get_HomeSector(MEM64(this + 0x38));
            if (MEM64(this + 0x38) == 0) {
                x0 = t4;
                goto L_2098C3C;
            }
            t5 = Pixelfactor.IP.Engine.Fleet.get_HomeSectorPosition(MEM64(this + 0x38));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x0 = t5;
            x20 = t4;
            L_2098AAC:
            if (MEM64(this + 0x38) == 0) goto L_2098C3C;
            t6 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetActualMaxJumpDist(this);
            if (this.searchOperation == 0) {
                x0 = t6;
                goto L_2098C3C;
            }
            goto L_2098C20;
            L_2098AE8:
            if (*(0x3B0666F) != 0) goto L_2098B08;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_2098B08:
            if (MEM64(this + 0x38) == 0) goto L_2098C3C;
            if (this.MineObjective == 0) goto L_2098C3C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
                f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
                f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
                x20 = MEM64(MEM64(this + 0x38) + 0x20);
                x21 = MEM64(this.MineObjective + 0x68);
                goto L_2098B48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f10 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            f8 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            f9 = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x4);
            x20 = MEM64(MEM64(this + 0x38) + 0x20);
            x21 = MEM64(this.MineObjective + 0x68);
            L_2098B48:
            t7 = UnityEngine.Object.op_Equality(x20, x21);
            if (MEM64(this + 0x38) == 0) {
                x0 = t7;
                goto L_2098C3C;
            }
            if ((t7 & 1) == 0) {
                x0 = t7;
                x8 = MEM64(this + 0x38);
                goto L_2098B84;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x38)) + 0x1B8))(MEM64(this + 0x38), MEM64(MEM64(MEM64(this + 0x38)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            x0 = t8;
            L_2098B74:
            f10 = f2;
            f8 = f0;
            f9 = f1;
            goto L_2098BF0;
            L_2098B84:
            if (MEM64(x8 + 0x148) == 0) goto L_2098C3C;
            if (this.MineObjective == 0) goto L_2098C3C;
            if (MEM64(MEM64(x8 + 0x148) + 0xA0) == 0) {
                x0 = MEM64(MEM64(x8 + 0x148) + 0xA0);
                goto L_2098C3C;
            }
            t9 = Pixelfactor.IP.Engine.Factions.FactionIntel.GetUniversePath(MEM64(MEM64(x8 + 0x148) + 0xA0), MEM64(x8 + 0x20), MEM64(this.MineObjective + 0x68));
            if (t9 == 0) {
                x0 = t9;
                goto L_2098BF0;
            }
            if (MEM32(t9 + 0x10) < 1) {
                x0 = t9;
                goto L_2098BF0;
            }
            if (MEM64(t9 + 0x18) == 0) {
                x0 = MEM64(t9 + 0x18);
                goto L_2098C3C;
            }
            if (MEM32(t9 + 0x10) < 1) {
                x0 = MEM64(t9 + 0x18);
                x1 = (MEM32(MEM64(t9 + 0x18) + 0x18) - 1);
                goto L_2098BF0;
            }
            t10 = System.Collections.Generic.List<UniversePathNode>.get_Item(MEM64(t9 + 0x18), (MEM32(MEM64(t9 + 0x18) + 0x18) - 1));
            if (t10 == 0) {
                x0 = t10;
                goto L_2098C3C;
            }
            t11 = Pixelfactor.IP.Engine.Wormhole.GetTargetSectorPosition(t10);
            x0 = t11;
            goto L_2098B74;
            L_2098BF0:
            if (this.MineObjective == 0) goto L_2098C3C;
            if (MEM64(this + 0x38) == 0) goto L_2098C3C;
            if (this.searchOperation == 0) {
                x0 = this.searchOperation;
                goto L_2098C3C;
            }
            L_2098C20:
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchOperation.InitialiseAndStartSearch(this.searchOperation, MEM64(this.MineObjective + 0x68), MEM64(MEM64(this + 0x38) + 0x148), 0, 0); // tail call
            return;
            L_2098C3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2098C40 Offset: 0x2098C40
        public float GetSearchPercentageComplete()
        {
            if (this.searchOperation == 0) {
                x0 = this.searchOperation;
                goto L_2098C50;
            }
            return Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchOperation.GetSearchPercentageComplete(this.searchOperation); // tail call
            L_2098C50:
            return x0;
        }

        // RVA: 0x2098C68 Offset: 0x2098C68
        protected override void onInit()
        {
            return;
        }

        // RVA: 0x2098C6C Offset: 0x2098C6C
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B8A3) & 1) != 0) {
                x1 = elapsedTime;
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2098CA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8A3) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2098CA0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(this + 0x38);
                goto L_2098CB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(this + 0x38);
            L_2098CB4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2098D94;
            if (this.MineObjective == 0) {
                x0 = t1;
                goto L_2098DA0;
            }
            t2 = Pixelfactor.IP.Engine.Fleets.ActiveObjectives.CollectCargoHelper.CheckFullCargoBay(MEM64(this + 0x38), 0);
            if ((t2 & 1) == 0) goto L_2098CF4;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder.CompleteDueToFullCargoBay(this); // tail call
            return;
            L_2098CF4:
            if (MEM8(this + 0x28) == (this.state == 0 ? 1 : 0)) {
                x8 = this.state;
                goto L_2098D28;
            }
            MEM8(this + 0x28) = (this.state == 0 ? 1 : 0);
            if (this.state != 0) {
                x8 = this.state;
                goto L_2098D2C;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTimeoutTime(this);
            x8 = this.state;
            L_2098D28:
            if (x8 == 0) goto L_2098D50;
            L_2098D2C:
            if ((x8 - 1) > 1) goto L_2098D94;
            t3 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder.get_IsMineTargetValid(this);
            if ((t3 & 1) != 0) goto L_2098D94;
            goto L_2098D88;
            L_2098D50:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder.LookForMineTarget(this);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.mineTarget;
                goto L_2098D6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.mineTarget;
            L_2098D6C:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_2098D94;
            L_2098D88:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder.ChangeState(this, 1); // tail call
            return;
            L_2098D94:
            return;
            L_2098DA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2098F28 Offset: 0x2098F28
        private void Update()
        {
            if ((*(0x3B0B8A4) & 1) != 0) {
                x19 = this;
                goto L_2098F54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8A4) = 1;
            L_2098F54:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1A8))(this, MEM64(MEM64(this) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_2098FCC;
            if (this.searchOperation == 0) goto L_2098FCC;
            if (MEM8(this.searchOperation + 0x18) != 0) goto L_2098FCC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this + 0x38);
                goto L_2098F94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this + 0x38);
            L_2098F94:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2098FCC;
            UnityEngine.Time.get_deltaTime();
            if (this.searchOperation == 0) goto L_2098FD8;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.MineSearchOperation.Process(this.searchOperation, 0); // tail call
            return;
            L_2098FCC:
            return;
            L_2098FD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2098C58 Offset: 0x2098C58
        public bool get_IsSearching()
        {
            return (this.searchOperation != 0 ? 1 : 0);
        }

        // RVA: 0x2098E18 Offset: 0x2098E18
        private void LookForMineTarget()
        {
            if ((*(0x3B0B8A5) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2098E44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8A5) = 1;
            L_2098E44:
            if (this.MineObjective == 0) goto L_2098F24;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.MineObjective + 0x58);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2098E68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.MineObjective + 0x58);
            x21 = &slot(typeof(UnityEngine.Object));
            L_2098E68:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2098EA0;
            if (this.MineObjective == 0) {
                x0 = t1;
                goto L_2098F24;
            }
            if (MEM64(this.MineObjective + 0x58) == 0) {
                x0 = t1;
                goto L_2098F24;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder.ChangeMineTarget(this, MEM64(MEM64(this.MineObjective + 0x58) + 0x28)); // tail call
            return;
            L_2098EA0:
            if (this.searchOperation == 0) goto L_2098F08;
            if (MEM8(this.searchOperation + 0x18) == 0) goto L_2098F18;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = (this + 0x50);
                x21 = MEM64(this.searchOperation + 0x20);
                goto L_2098EC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = (this + 0x50);
            x21 = MEM64(this.searchOperation + 0x20);
            L_2098EC8:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2098EF0;
            if (MEM64(x20) == 0) {
                x0 = t2;
                goto L_2098F24;
            }
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder.ChangeMineTarget(this, MEM64(MEM64(x20) + 0x20));
            L_2098EF0:
            MEM64(x20) = 0;
            IL2CPP_WRITE_BARRIER(x20, 0); // tail call
            return;
            L_2098F08:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder.StartSearchForMineTarget(this); // tail call
            return;
            L_2098F18:
            return;
            L_2098F24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2098FDC Offset: 0x2098FDC
        protected override void onFleetReachedTarget()
        {
            if (this.state != 1) goto L_2098FF0;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder.ChangeState(this, 2); // tail call
            return;
            L_2098FF0:
            return;
        }

        // RVA: 0x2098FF4 Offset: 0x2098FF4
        protected override void onFinalizeObjective()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder.ChangeState(this, 0);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder.ChangeMineTarget(this, 0); // tail call
            return;
        }

        // RVA: 0x2099014 Offset: 0x2099014
        protected override void resetTargetPosition()
        {
            if ((*(0x3B0B8A6) & 1) != 0) {
                x19 = this;
                goto L_2099040;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8A6) = 1;
            L_2099040:
            if ((this.state - 1) > 1) goto L_20990A0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.mineTarget;
                goto L_209906C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.mineTarget;
            L_209906C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20990A0;
            if (this.mineTarget == 0) {
                x0 = t1;
                goto L_20990AC;
            }
            if (MEM8(this.mineTarget + 0x30) == 0) goto L_20990A0;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveMineOrder.SetTargetToMineTarget(this); // tail call
            return;
            L_20990A0:
            return;
            L_20990AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209813C Offset: 0x209813C
        private void SetTargetToMineTarget()
        {
            if ((*(0x3B0B8A7) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2098180;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Quaternion>..ctor()));
            *(0x3B0B8A7) = 1;
            L_2098180:
            if (this.mineTarget == 0) goto L_209843C;
            if (MEM64(this.mineTarget + 0xE0) == 0) {
                x0 = MEM64(this.mineTarget + 0xE0);
                goto L_209843C;
            }
            local_4 = this.distanceFromAsteroid;
            t1 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(this.mineTarget + 0xE0));
            if (this.mineTarget == 0) {
                x0 = this.mineTarget;
                goto L_209843C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.mineTarget) + 0x1B8))(this.mineTarget, MEM64(MEM64(this.mineTarget) + 0x1C0), x2, x3, x4, x5, x6, x7);
            UnityEngine.Quaternion.Internal_FromEulerRad(0);
            if (*(0x3B0666E) != 0) {
                f10 = f1;
                f11 = f2;
                f12 = f0;
                f13 = f1;
                f14 = f2;
                f15 = f3;
                f8 = t1;
                f9 = f0;
                goto L_2098214;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            f10 = f1;
            f11 = f2;
            f12 = f0;
            f13 = f1;
            f14 = f2;
            f15 = f3;
            f8 = t1;
            f9 = f0;
            L_2098214:
            t3 = UnityEngine.Quaternion.op_Multiply(0, x1);
            if (this.mineTarget == 0) {
                x0 = t3;
                goto L_209843C;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209843C;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToSectorPosition(MEM64(this + 0x38), this, MEM64(this.mineTarget + 0x20), 0);
            if (MEM64(this + 0x38) == 0) goto L_209843C;
            if (this.mineTarget == 0) {
                x0 = this.mineTarget;
                goto L_209843C;
            }
            t4 = UnityEngine.Component.get_transform(this.mineTarget);
            if (t4 == 0) {
                x0 = t4;
                goto L_209843C;
            }
            UnityEngine.Transform.get_position(t4);
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209843C;
            }
            t5 = UnityEngine.Component.get_transform(MEM64(this + 0x38));
            if (t5 == 0) {
                x0 = t5;
                goto L_209843C;
            }
            UnityEngine.Transform.get_position(t5);
            if (*(0x3B0670F) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                x20 = &slot(typeof(UnityEngine.Vector3));
                x21 = MEM64(MEM64(this + 0x38) + 0x190);
                goto L_2098300;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            x20 = &slot(typeof(UnityEngine.Vector3));
            x21 = MEM64(MEM64(this + 0x38) + 0x190);
            L_2098300:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f10 - f13);
                f8 = (f8 - f11);
                f9 = (f9 - f12);
                goto L_2098324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f10 - f13);
            f8 = (f8 - f11);
            f9 = (f9 - f12);
            L_2098324:
            if (sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))) <= *(0x2ADDC54)) goto L_209835C;
            f10 = (f10 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            f8 = (f8 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            f9 = (f9 / sqrt(((f10 * f10) + ((f8 * f8) + (f9 * f9)))));
            goto L_209838C;
            L_209835C:
            if (*(0x3B0666F) != 0) goto L_209837C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_209837C:
            f10 = MEM32(MEM64(MEM64(x20) + 0xB8) + 0x8);
            f8 = MEM32(MEM64(MEM64(x20) + 0xB8));
            f9 = MEM32(MEM64(MEM64(x20) + 0xB8) + 0x4);
            L_209838C:
            if (*(0x3B06671) != 0) {
                x22 = &slot(methodof(System.Nullable<Quaternion>..ctor()));
                goto L_20983B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B06671) = 1;
            x22 = &slot(methodof(System.Nullable<Quaternion>..ctor()));
            L_20983B4:
            t6 = UnityEngine.Quaternion.LookRotation(0, x1);
            local_8 = 0;
            local_10 = 0;
            local_18 = 0;
            System.Nullable<Quaternion>.ctor((sp + 8), MEM64(x22));
            if (x21 == 0) goto L_209843C;
            MEM32(x21 + 0x88) = 0;
            MEM64(x21 + 0x78) = 0;
            if (MEM64(this + 0x38) == 0) goto L_209843C;
            if (MEM64(MEM64(this + 0x38) + 0x190) == 0) goto L_209843C;
            MEM32(MEM64(MEM64(this + 0x38) + 0x190) + 0x18) = 0x41200000;
            return;
            L_209843C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2098DA4 Offset: 0x2098DA4
        private void CompleteDueToFullCargoBay()
        {
            if (MEM64(this + 0x38) == 0) {
                x0 = this;
                goto L_2098E14;
            }
            if (MEM8(MEM64(this + 0x38) + 0x160) != 0) {
                x19 = this;
                goto L_2098DF8;
            }
            if (MEM64(MEM64(this + 0x38) + 0x168) == 0) goto L_2098E14;
            if (MEM64(this + 0x30) == 0) goto L_2098E14;
            if (MEM64(MEM64(this + 0x30) + 0x2B8) == 0) goto L_2098E14;
            if (MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x58);
                goto L_2098E14;
            }
            Pixelfactor.IP.Engine.Person.RaiseDialogEventRandomly(MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x58), MEM64(MEM64(MEM64(this + 0x30) + 0x2B8) + 0x40), 0, 0, 0);
            L_2098DF8:
            goto MEM64(MEM64(this) + 0x258); // indirect jump / switch
            L_2098E14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20990B0 Offset: 0x20990B0
        public override float ScoreCargoToCollect(NpcPilot aIUnitController, Unit cargoUnit, CargoClass cargoClass, int availableQuantity, CargoOwnership cargoOwnership)
        {
            if (cargoUnit == 0) {
                x0 = this;
                x1 = aIUnitController;
                x2 = cargoUnit;
                x3 = cargoClass;
                x4 = availableQuantity;
                x5 = cargoOwnership;
                goto L_20990E8;
            }
            if (MEM64(cargoUnit + 0x80) == 0) goto L_20990E8;
            if (MEM64(MEM64(cargoUnit + 0x80) + 0x18) == 0) goto L_20990E8;
            return this;
            L_20990E8:
            IL2CPP_THROW_NULL_REFERENCE(this);
        }

        // RVA: 0x20990EC Offset: 0x20990EC
        public override FleetOrderCloakPreference GetCloakPreference()
        {
            if (this.state != 2) {
                x0 = this;
                goto L_2099104;
            }
            x0 = 1;
            goto L_2099110;
            L_2099104:
            if (MEM64(x0 + 0x40) == 0) goto L_2099118;
            x0 = MEM32(MEM64(x0 + 0x40) + 0x4C);
            L_2099110:
            return x0;
            L_2099118:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209911C Offset: 0x209911C
        public override float GetFormationScale()
        {
            if (this.state != 2) {
                x0 = this;
                goto L_2099138;
            }
            return this;
            L_2099138:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209914C;
            }
            return Pixelfactor.IP.Engine.Fleet.GetDefaultFormationScale(MEM64(this + 0x38)); // tail call
            L_209914C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2099150 Offset: 0x2099150
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
