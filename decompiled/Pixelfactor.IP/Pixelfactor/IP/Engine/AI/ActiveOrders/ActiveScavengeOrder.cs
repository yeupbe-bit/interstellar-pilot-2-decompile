// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1902
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveScavengeOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        private const float minSearchInterval = 3;
        private const float maxSearchInterval = 6;
        private float nextSearchTime; // 0x4C
        private Nullable<Vector3> roamSectorLocalPosition; // 0x50
        public ScavengeOrder ScavengeObjective; // 0x60
        private CollectCargoSearchOperation searchOperation; // 0x68

        // ---- Methods ----

        // RVA: 0x209CA44 Offset: 0x209CA44
        public bool get_IsSearching()
        {
            return (this.searchOperation != 0 ? 1 : 0);
        }

        // RVA: 0x209CA54 Offset: 0x209CA54
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B8D4) & 1) != 0) {
                f8 = f0;
                x1 = elapsedTime;
                x19 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_209CAB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<CollectCargoOrder>()));
            *(0x3B0B8D4) = 1;
            f8 = f0;
            x23 = &slot(typeof(UnityEngine.Object));
            L_209CAB8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this + 0x38);
                goto L_209CACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this + 0x38);
            L_209CACC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_209CAF4;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209CCD0;
            }
            if (MEM32(MEM64(this + 0x38) + 0x130) != 5) {
                x0 = MEM64(this + 0x38);
                goto L_209CB08;
            }
            L_209CAF4:
            return;
            L_209CB08:
            if (this.ScavengeObjective == 0) goto L_209CCD0;
            t2 = Pixelfactor.IP.Engine.Fleets.ActiveObjectives.CollectCargoHelper.CheckFullCargoBay(x0, 0);
            if ((t2 & 1) == 0) goto L_209CB38;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveScavengeOrder.CompleteDueToFullCargoBay(this); // tail call
            return;
            L_209CB38:
            if (this.searchOperation == 0) goto L_209CC48;
            if (MEM8(this.searchOperation + 0x10) == 0) goto L_209CAF4;
            MEM64((this + 0x68)) = 0;
            IL2CPP_WRITE_BARRIER((this + 0x68), 0);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(this.searchOperation + 0x18);
                goto L_209CB6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(this.searchOperation + 0x18);
            L_209CB6C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_209CAF4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase) + 0xE0) != 0) {
                x21 = MEM64(this + 0x38);
                goto L_209CB9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            x21 = MEM64(this + 0x38);
            L_209CB9C:
            t4 = Pixelfactor.IP.Engine.Factions.FactionAIBase.HasFleetOrderCooldownTimeElapsed(x21);
            if ((t4 & 1) == 0) goto L_209CAF4;
            t5 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t5 == 0) {
                x0 = t5;
                goto L_209CCD0;
            }
            MEM64(t5 + 0x58) = x20;
            IL2CPP_WRITE_BARRIER((t5 + 0x58), x20);
            MEM8((t5 + 0x58) - 0x40) = 0;
            if (MEM64(this + 0x38) == 0) goto L_209CCD0;
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) goto L_209CCD0;
            Pixelfactor.IP.Engine.Fleet.InsertOrderAndRequeueActive(MEM64(this + 0x38), t5);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x19 = MEM64(this + 0x38);
                x20 = MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0x1A0);
                goto L_209CC10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x19 = MEM64(this + 0x38);
            x20 = MEM64(MEM64(MEM64(this + 0x38) + 0x148) + 0x1A0);
            L_209CC10:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_209CAF4;
            if (x20 == 0) {
                x0 = t6;
                goto L_209CCD0;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnFleetOrdered(x20, x19); // tail call
            return;
            L_209CC48:
            t7 = UnityEngine.Time.get_time();
            if (t7 <= MEM32(x19 + 0x4C)) goto L_209CC9C;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveScavengeOrder.StartSearch(x19);
            if (MEM64(x19 + 0x68) == 0) {
                x0 = MEM64(x19 + 0x68);
                goto L_209CCD0;
            }
            Pixelfactor.IP.Engine.Fleets.ActiveObjectives.CollectCargoSearchOperation.Process(MEM64(x19 + 0x68), 0);
            t8 = UnityEngine.Time.get_time();
            t9 = UnityEngine.Random.Range(0, x1);
            MEM32(x19 + 0x4C) = (t8 + t9);
            L_209CC9C:
            t10 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveScavengeOrder.get_HasSearchFoundItem(x19);
            if ((t10 & 1) != 0) goto L_209CAF4;
            if (MEM8(x19 + 0x50) != 0) goto L_209CAF4;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveScavengeOrder.SetNewRoamPosition(x19);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTargetPosition(x19); // tail call
            return;
            L_209CCD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209CF78 Offset: 0x209CF78
        private void Update()
        {
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1A8))(this, MEM64(MEM64(this) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_209CFB0;
            if (this.searchOperation == 0) goto L_209CFB0;
            UnityEngine.Time.get_deltaTime();
            Pixelfactor.IP.Engine.Fleets.ActiveObjectives.CollectCargoSearchOperation.Process(this.searchOperation, 0); // tail call
            return;
            L_209CFB0:
            return;
        }

        // RVA: 0x209CFB8 Offset: 0x209CFB8
        protected override string GetStatusTextInternal(Faction localFaction)
        {
            if ((*(0x3B0B8D5) & 1) != 0) {
                x19 = this;
                goto L_209CFE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Searching" /* string literal */);
            *(0x3B0B8D5) = 1;
            L_209CFE4:
            if (this.searchOperation == 0) goto L_209D004;
            return "Searching" /* string literal */;
            L_209D004:
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetStatusTextInternal(this, x1); // tail call
        }

        // RVA: 0x209CE98 Offset: 0x209CE98
        private bool get_HasSearchFoundItem()
        {
            if ((*(0x3B0B8D6) & 1) != 0) {
                x19 = this;
                goto L_209CEC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8D6) = 1;
            L_209CEC4:
            if (this.searchOperation == 0) goto L_209CF00;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(this.searchOperation + 0x18);
                goto L_209CEE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(this.searchOperation + 0x18);
            L_209CEE8:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_209CF00:
            return 0;
        }

        // RVA: 0x209CD48 Offset: 0x209CD48
        private void StartSearch()
        {
            if ((*(0x3B0B8D7) & 1) != 0) {
                x19 = this;
                goto L_209CD84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveObjectives.CollectCargoSearchOperation));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8D7) = 1;
            L_209CD84:
            if (this.searchOperation != 0) {
                x20 = (this + 0x68);
                goto L_209CDD0;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.Fleets.ActiveObjectives.CollectCargoSearchOperation));
            if (x0 == 0) goto L_209CE94;
            Pixelfactor.IP.Engine.Fleets.ActiveObjectives.CollectCargoSearchOperation.ctor(x0);
            MEM64((this + 0x68)) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x68), x0);
            if (MEM64((this + 0x68)) == 0) goto L_209CE94;
            MEM32(MEM64((this + 0x68)) + 0x50) = 0x7f7fffff;
            x20 = (this + 0x68);
            L_209CDD0:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x388))(this, MEM64(MEM64(this) + 0x390), x2, x3, x4, x5, x6, x7);
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_209CE94;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                x22 = MEM64(MEM64(this + 0x38) + 0x20);
                goto L_209CE0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            x22 = MEM64(MEM64(this + 0x38) + 0x20);
            L_209CE0C:
            t2 = UnityEngine.Object.op_Equality(x21, x22);
            if ((t2 & 1) == 0) goto L_209CE38;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209CE94;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x38)) + 0x1B8))(MEM64(this + 0x38), MEM64(MEM64(MEM64(this + 0x38)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            goto L_209CE70;
            L_209CE38:
            if (*(0x3B0666F) != 0) goto L_209CE58;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_209CE58:
            L_209CE70:
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_209CE94;
            }
            Pixelfactor.IP.Engine.Fleets.ActiveObjectives.CollectCargoSearchOperation.InitialiseAndPopulateSearchItem(MEM64(x20), MEM64(this + 0x38), x21, 0); // tail call
            return;
            L_209CE94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209D014 Offset: 0x209D014
        public virtual Sector GetActualTargetSector()
        {
            if ((*(0x3B0B8D8) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_209D040;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8D8) = 1;
            L_209D040:
            if (this.ScavengeObjective == 0) goto L_209D0A4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.ScavengeObjective + 0x60);
                goto L_209D064;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.ScavengeObjective + 0x60);
            L_209D064:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_209D088;
            }
            if (this.ScavengeObjective == 0) {
                x0 = t1;
                goto L_209D0A4;
            }
            x8 = (this.ScavengeObjective + 0x60);
            goto L_209D094;
            L_209D088:
            if (MEM64(this + 0x38) == 0) goto L_209D0A4;
            x8 = (MEM64(this + 0x38) + 0x20);
            L_209D094:
            return MEM64(x8);
            L_209D0A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209D0A8 Offset: 0x209D0A8
        protected override void onFleetReachedTarget()
        {
            this.roamSectorLocalPosition = 0;
            MEM64(this + 0x58) = 0;
            return;
        }

        // RVA: 0x209D0B0 Offset: 0x209D0B0
        protected override void resetTargetPosition()
        {
            if ((*(0x3B0B8D9) & 1) != 0) {
                x19 = this;
                goto L_209D0EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>.get_Value()));
            *(0x3B0B8D9) = 1;
            L_209D0EC:
            if (this.roamSectorLocalPosition == 0) goto L_209D158;
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x388))(this, MEM64(MEM64(this) + 0x390), x2, x3, x4, x5, x6, x7);
            t2 = System.Nullable<Vector3>.get_Value((this + 0x50));
            if (MEM64(this + 0x38) == 0) {
                x0 = t2;
                goto L_209D168;
            }
            Pixelfactor.IP.Engine.Fleet.SetTargetToSectorPosition(MEM64(this + 0x38), this, t1, 0);
            if (MEM64(this + 0x38) == 0) goto L_209D168;
            if (MEM64(MEM64(this + 0x38) + 0x190) == 0) goto L_209D168;
            MEM32(MEM64(MEM64(this + 0x38) + 0x190) + 0x18) = 0x43960000;
            L_209D158:
            return;
            L_209D168:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209CF10 Offset: 0x209CF10
        private void SetNewRoamPosition()
        {
            if ((*(0x3B0B8DA) & 1) != 0) {
                x19 = this;
                x20 = &slot(methodof(System.Nullable<Vector3>..ctor()));
                goto L_209CF48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector3>..ctor()));
            *(0x3B0B8DA) = 1;
            x20 = &slot(methodof(System.Nullable<Vector3>..ctor()));
            L_209CF48:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveScavengeOrder.GetRoamLocalPosition(this);
            local_0 = 0;
            local_8 = 0;
            System.Nullable<Vector3>.ctor(sp, MEM64(x20));
            this.roamSectorLocalPosition = 0;
            return;
        }

        // RVA: 0x209D16C Offset: 0x209D16C
        private Vector3 GetRoamLocalPosition()
        {
            Pixelfactor.IP.Geometry.RandomXZUnitVector();
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x388))(this, MEM64(MEM64(this) + 0x390), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                goto L_209D1E0;
            }
            t2 = Pixelfactor.IP.Engine.Sector.GetActualGateDistance(t1);
            return x0;
            L_209D1E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209CCD4 Offset: 0x209CCD4
        private void CompleteDueToFullCargoBay()
        {
            if (MEM64(this + 0x38) == 0) {
                x0 = this;
                goto L_209CD44;
            }
            if (MEM8(MEM64(this + 0x38) + 0x160) != 0) {
                x19 = this;
                goto L_209CD28;
            }
            if (MEM64(MEM64(this + 0x38) + 0x168) == 0) goto L_209CD44;
            if (MEM64(this + 0x30) == 0) goto L_209CD44;
            if (MEM64(MEM64(this + 0x30) + 0x2B8) == 0) goto L_209CD44;
            if (MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x58) == 0) {
                x0 = MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x58);
                goto L_209CD44;
            }
            Pixelfactor.IP.Engine.Person.RaiseDialogEventRandomly(MEM64(MEM64(MEM64(this + 0x38) + 0x168) + 0x58), MEM64(MEM64(MEM64(this + 0x30) + 0x2B8) + 0x40), 0, 0, 0);
            L_209CD28:
            goto MEM64(MEM64(this) + 0x258); // indirect jump / switch
            L_209CD44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209D1E4 Offset: 0x209D1E4
        public Nullable<Vector3> get_RoamSectorLocalPosition()
        {
            return this.roamSectorLocalPosition;
        }

        // RVA: 0x209D1F0 Offset: 0x209D1F0
        public void set_RoamSectorLocalPosition(Nullable<Vector3> value)
        {
            this.roamSectorLocalPosition = value;
            MEM64(this + 0x58) = x2;
            return;
        }

        // RVA: 0x209D1F8 Offset: 0x209D1F8
        public override float ScoreCargoToCollect(NpcPilot aIUnitController, Unit cargoUnit, CargoClass cargoClass, int availableQuantity, CargoOwnership cargoOwnership)
        {
            if (this.ScavengeObjective == 0) {
                x0 = this;
                x1 = aIUnitController;
                x2 = cargoUnit;
                x3 = cargoClass;
                x4 = availableQuantity;
                x5 = cargoOwnership;
                goto L_209D270;
            }
            t1 = Pixelfactor.IP.Engine.Fleets.ActiveObjectives.CollectCargoHelper.IsCargoOwnershipCompatible(cargoOwnership, MEM32(this.ScavengeObjective + 0x54));
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_209D25C;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_209D270;
            }
            if (MEM64(MEM64(this + 0x38) + 0x148) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x148);
                goto L_209D270;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.WillTradeCargoType(MEM64(MEM64(this + 0x38) + 0x148), cargoClass);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_209D25C;
            }
            if (cargoClass == 0) {
                x0 = t2;
                goto L_209D270;
            }
            x0 = t2;
            goto L_209D264;
            L_209D25C:
            L_209D264:
            return x0;
            L_209D270:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209D274 Offset: 0x209D274
        public override FleetOrderCloakPreference GetCloakPreference()
        {
            return 1;
        }

        // RVA: 0x209D27C Offset: 0x209D27C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
