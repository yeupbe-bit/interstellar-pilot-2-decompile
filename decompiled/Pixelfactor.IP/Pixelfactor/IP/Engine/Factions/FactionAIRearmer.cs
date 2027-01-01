// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1943
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAIRearmer
    {
        // ---- Fields ----
        private const float CheckForRearmFrequency = 2;
        private float nextCheckForRearmTime; // 0x10
        private RearmAtNearestSearchOperation currentRearmSearchOperation; // 0x18
        private Fleet currentRearmFleet; // 0x20
        private float currentRearmFleetSearchPriority; // 0x28
        private FactionAIBase factionAI; // 0x30
        private Faction faction; // 0x38
        private int rearmFleetIndex; // 0x40

        // ---- Methods ----

        // RVA: 0x20EA6C8 Offset: 0x20EA6C8
        public void .ctor(FactionAIBase factionAI)
        {
            this.rearmFleetIndex = -1;
            System.Object.ctor(this);
            this.factionAI = factionAI;
            IL2CPP_WRITE_BARRIER((this + 0x30), factionAI);
            if (MEM64((this + 0x30)) == 0) goto L_20EA71C;
            this.faction = MEM64(MEM64((this + 0x30)) + 0xA8);
            IL2CPP_WRITE_BARRIER((this + 0x38), MEM64(MEM64((this + 0x30)) + 0xA8)); // tail call
            return;
            L_20EA71C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EA720 Offset: 0x20EA720
        public void Update(float elapsedTime)
        {
            if ((*(0x3B0BBA1) & 1) != 0) {
                f8 = f0;
                x1 = elapsedTime;
                x19 = this;
                goto L_20EA77C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Fleet>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBA1) = 1;
            f8 = f0;
            L_20EA77C:
            if (this.currentRearmSearchOperation == 0) {
                x0 = this.currentRearmSearchOperation;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20EA88C;
            }
            if (MEM8(this.currentRearmSearchOperation + 0x18) == 0) goto L_20EA9A8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = (this + 0x18);
                x21 = MEM64(this.currentRearmSearchOperation + 0x20);
                goto L_20EA7B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = (this + 0x18);
            x21 = MEM64(this.currentRearmSearchOperation + 0x20);
            L_20EA7B0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_20EA85C;
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIRearmer.CanRearmFleet(this, this.currentRearmFleet, x2);
            if ((t2 & 1) == 0) goto L_20EA85C;
            if (MEM64(x20) == 0) {
                x0 = t2;
                goto L_20EA9C4;
            }
            Pixelfactor.IP.Engine.Factions.FactionAIRearmer.OrderFleetToRearm(this.currentRearmFleet, MEM64(MEM64(x20) + 0x20), this.factionAI);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20EA808;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20EA808:
            if (*(0x3B067FB) != 0) goto L_20EA828;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20EA828:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20EA83C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20EA83C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20EA9C4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_20EA9C4;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x9C) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0x9C) + 1);
            L_20EA85C:
            this.currentRearmSearchOperation = 0;
            IL2CPP_WRITE_BARRIER(x20, 0);
            this.currentRearmFleet = 0;
            IL2CPP_WRITE_BARRIER((this + 0x20), 0); // tail call
            return;
            L_20EA88C:
            if (MEM64(x19 + 0x38) == 0) goto L_20EA9C4;
            if (MEM64(MEM64(x19 + 0x38) + 0x1A8) == 0) goto L_20EA9C4;
            if (MEM32(MEM64(MEM64(x19 + 0x38) + 0x1A8) + 0x18) == 0) goto L_20EA994;
            t3 = UnityEngine.Time.get_time();
            if (t3 <= MEM32(x19 + 0x10)) goto L_20EA994;
            if (MEM64(x19 + 0x38) == 0) {
                x0 = MEM64(x19 + 0x38);
                goto L_20EA9C4;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.IsAffordableConsideringReserve(MEM64(x19 + 0x38), 0x7d0);
            if ((t4 & 1) == 0) goto L_20EA994;
            t5 = UnityEngine.Time.get_time();
            t6 = UnityEngine.Random.Range(0, x1);
            MEM32(x19 + 0x10) = (t5 + t6);
            MEM32(x19 + 0x40) = (MEM32(x19 + 0x40) + 1);
            if (MEM64(x19 + 0x38) == 0) {
                x1 = (MEM32(x19 + 0x40) + 1);
                goto L_20EA9C4;
            }
            if (MEM64(MEM64(x19 + 0x38) + 0x1A8) == 0) {
                x0 = MEM64(MEM64(x19 + 0x38) + 0x1A8);
                x1 = (MEM32(x19 + 0x40) + 1);
                goto L_20EA9C4;
            }
            if ((MEM32(x19 + 0x40) + 1) < MEM32(MEM64(MEM64(x19 + 0x38) + 0x1A8) + 0x18)) {
                x0 = MEM64(MEM64(x19 + 0x38) + 0x1A8);
                x1 = (MEM32(x19 + 0x40) + 1);
                x8 = &slot(methodof(System.Collections.Generic.List<Fleet>.get_Item()));
                goto L_20EA92C;
            }
            MEM32(x19 + 0x40) = 0;
            x0 = MEM64(MEM64(x19 + 0x38) + 0x1A8);
            x1 = 0;
            x8 = &slot(methodof(System.Collections.Generic.List<Fleet>.get_Item()));
            L_20EA92C:
            t7 = System.Collections.Generic.List<object>.get_Item(x0, x1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t7;
                goto L_20EA94C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t7;
            L_20EA94C:
            t8 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t8 & 1) != 0) goto L_20EA994;
            if (x20 == 0) {
                x0 = t8;
                goto L_20EA9C4;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1C8))(x20, MEM64(MEM64(x20) + 0x1D0), x2, x3, x4, x5, x6, x7);
            if ((t9 & 1) == 0) goto L_20EA994;
            return Pixelfactor.IP.Engine.Factions.FactionAIRearmer.TryRearmFleet(x19, x20); // tail call
            L_20EA994:
            return;
            L_20EA9A8:
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.Process(x19, 0); // tail call
            return;
            L_20EA9C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EABA0 Offset: 0x20EABA0
        private void StartRearmLocationSearch(Fleet fleet, float priority)
        {
            if ((*(0x3B0BBA2) & 1) != 0) {
                f8 = f0;
                x1 = fleet;
                x19 = this;
                x2 = priority;
                x20 = fleet;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.RearmAtNearestSearchOperation));
                goto L_20EABE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.RearmAtNearestSearchOperation));
            *(0x3B0BBA2) = 1;
            f8 = f0;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.RearmAtNearestSearchOperation));
            L_20EABE4:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20EACB4;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.RearmAtNearestSearchOperation.ctor(x0);
            this.currentRearmSearchOperation = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            if (fleet == 0) goto L_20EACB4;
            if (MEM64((this + 0x18)) == 0) {
                x0 = MEM64((this + 0x18));
                goto L_20EACB4;
            }
            MEM64(MEM64((this + 0x18)) + 0xA8) = MEM64(fleet + 0xB0);
            IL2CPP_WRITE_BARRIER((MEM64((this + 0x18)) + 0xA8), MEM64(fleet + 0xB0));
            if (MEM64((this + 0x18)) == 0) {
                x0 = MEM64((this + 0x18));
                goto L_20EACB4;
            }
            MEM64(MEM64((this + 0x18)) + 0xB0) = fleet;
            IL2CPP_WRITE_BARRIER((MEM64((this + 0x18)) + 0xB0), fleet);
            t1 = Pixelfactor.IP.Engine.Fleet.GetHomeSectorOrCurrent(fleet);
            t2 = INDIRECT_CALL(MEM64(MEM64(fleet) + 0x1B8))(fleet, MEM64(MEM64(fleet) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM64(fleet + 0xC8) == 0) {
                x0 = t2;
                goto L_20EACB4;
            }
            if (MEM64((this + 0x18)) == 0) {
                x0 = t2;
                goto L_20EACB4;
            }
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.InitialiseAndStartSearch(MEM64((this + 0x18)), MEM64(fleet + 0x20), t1, MEM64(fleet + 0x148), MEM32(MEM64(fleet + 0xC8) + 0x34), 0);
            this.currentRearmFleet = fleet;
            IL2CPP_WRITE_BARRIER((this + 0x20), fleet);
            MEM32((this + 0x20) + 0x8) = f8;
            return;
            L_20EACB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EAB08 Offset: 0x20EAB08
        public bool TryRearmFleet(Fleet fleet)
        {
            local_c = 0;
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIRearmer.CanRearmFleet(this, fleet, x2);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_20EAB88;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIRearmer.EvaluateFleetNeedsRearm(this.faction, fleet, (sp + 12));
            if ((t2 & 1) == 0) goto L_20EAB84;
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                goto L_20EAB9C;
            }
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOverrideFleetOrder(this.factionAI, fleet, 0);
            if ((t3 & 1) == 0) goto L_20EAB84;
            Pixelfactor.IP.Engine.Factions.FactionAIRearmer.StartRearmLocationSearch(this, fleet, x2);
            x0 = 1;
            goto L_20EAB88;
            L_20EAB84:
            x0 = 0;
            L_20EAB88:
            return x0;
            L_20EAB9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EA9C8 Offset: 0x20EA9C8
        public bool CanRearmFleet(Fleet fleet, float priority)
        {
            if ((*(0x3B0BBA3) & 1) != 0) {
                f8 = f0;
                x1 = fleet;
                x19 = fleet;
                x2 = priority;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
                goto L_20EAA0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            *(0x3B0BBA3) = 1;
            f8 = f0;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBase));
            L_20EAA0C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20EAA1C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20EAA1C:
            t1 = Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOrderFleet(fleet);
            if ((t1 & 1) == 0) goto L_20EAA8C;
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                goto L_20EAAA4;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.IsGroupActiveMercenaryGroup(this.factionAI, fleet);
            if ((t2 & 1) != 0) goto L_20EAA8C;
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                goto L_20EAAA4;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.factionAI) + 0x3A8))(this.factionAI, fleet, MEM64(MEM64(this.factionAI) + 0x3B0), x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) goto L_20EAA8C;
            if (this.factionAI == 0) {
                x0 = this.factionAI;
                goto L_20EAAA4;
            }
            return Pixelfactor.IP.Engine.Factions.FactionAIBase.CanOverrideFleetOrder(this.factionAI, fleet, 0); // tail call
            L_20EAA8C:
            return 0;
            L_20EAAA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EACB8 Offset: 0x20EACB8
        public static bool EvaluateFleetNeedsRearm(Faction faction, Fleet fleet, out float priority)
        {
            if ((*(0x3B0BBA4) & 1) != 0) {
                x0 = faction;
                x1 = fleet;
                x19 = priority;
                x2 = priority;
                x20 = fleet;
                x21 = faction;
                goto L_20EAD4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBA4) = 1;
            L_20EAD4C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            MEM32(priority) = 0;
            if (fleet == 0) goto L_20EB190;
            t1 = Pixelfactor.IP.Engine.Fleet.get_IsHomeBaseValid(fleet);
            if ((t1 & 1) == 0) goto L_20EB158;
            if (faction == 0) {
                x0 = t1;
                goto L_20EB190;
            }
            if (MEM64(faction + 0x1A0) == 0) {
                x0 = MEM64(faction + 0x1A0);
                goto L_20EB190;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionAIBase.DoesFleetHaveRearmOrder(MEM64(faction + 0x1A0), fleet);
            if ((t2 & 1) != 0) goto L_20EB158;
            t3 = Pixelfactor.IP.Engine.Factions.FactionAIRearmer.GetFleetEquipmentUsageWhenRearming(fleet);
            if (t3 <= 0) goto L_20EB158;
            if (MEM64(fleet + 0x120) == 0) {
                x0 = MEM64(fleet + 0x120);
                goto L_20EB190;
            }
            t4 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleet + 0x120));
            local_20 = local_8;
            local_30 = local_18;
            f11 = 0;
            f12 = 0;
            f13 = 0;
            f14 = ?;
            f8 = t3;
            x0 = t4;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x24 = 0x3b07000;
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            x27 = &slot(typeof(UnityEngine.Object));
            x28 = 1;
            L_20EAE00:
            t5 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20EB034;
            }
            if (local_18 == 0) {
                x0 = t5;
                goto L_20EB18C;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = MEM64(local_18 + 0x18);
                goto L_20EAE2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = MEM64(local_18 + 0x18);
            L_20EAE2C:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20EAE00;
            }
            if (x22 == 0) {
                x0 = t6;
                goto L_20EB194;
            }
            if (MEM8(x22 + 0x30) == 0) {
                x0 = t6;
                goto L_20EAE00;
            }
            if (MEM64(x22 + 0x88) == 0) {
                x0 = t6;
                goto L_20EB198;
            }
            if (MEM8(MEM64(x22 + 0x88) + 0x58) == 0) {
                x0 = t6;
                goto L_20EAE00;
            }
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x23 = MEM64(MEM64(x22 + 0x88) + 0xC8);
                goto L_20EAE70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x23 = MEM64(MEM64(x22 + 0x88) + 0xC8);
            L_20EAE70:
            t7 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20EAE00;
            }
            if (MEM64(x22 + 0x88) == 0) {
                x0 = t7;
                goto L_20EB1AC;
            }
            if (MEM64(MEM64(x22 + 0x88) + 0xC8) == 0) {
                x0 = MEM64(MEM64(x22 + 0x88) + 0xC8);
                goto L_20EB1B0;
            }
            t8 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_FreeSpace(MEM64(MEM64(x22 + 0x88) + 0xC8));
            if (MEM64(x22 + 0x88) == 0) goto L_20EB1B4;
            if (MEM64(MEM64(x22 + 0x88) + 0xC8) == 0) {
                x0 = MEM64(MEM64(x22 + 0x88) + 0xC8);
                goto L_20EB1B8;
            }
            t9 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Capacity(MEM64(MEM64(x22 + 0x88) + 0xC8));
            t10 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(x22);
            if (t10 == 0) {
                x0 = t10;
                goto L_20EB1BC;
            }
            if ((t8 < 0 ? t8 : ((f8 * t9) - MEM32(t10 + 0x34))) <= f14) {
                f12 = (f8 + f12);
                x0 = t10;
                goto L_20EAF6C;
            }
            if (MEM64(x22 + 0x88) == 0) {
                f12 = (f8 + f12);
                x0 = t10;
                goto L_20EB1C0;
            }
            if (MEM64(MEM64(x22 + 0x88) + 0xC8) == 0) {
                f12 = (f8 + f12);
                x0 = MEM64(MEM64(x22 + 0x88) + 0xC8);
                goto L_20EB1C4;
            }
            t11 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_EquipmentLoad01(MEM64(MEM64(x22 + 0x88) + 0xC8));
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f12 = (f8 + f12);
                f9 = t11;
                goto L_20EAF18;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f12 = (f8 + f12);
            f9 = t11;
            L_20EAF18:
            if (MEM8(x24 + 0xB16) != 0) goto L_20EAF2C;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x24 + 0xB16) = x28;
            L_20EAF2C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20EAF40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20EAF40:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20EB1C8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20EB19C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x58) == 0) goto L_20EB1A0;
            if (f9 < 0) goto L_20EAF74;
            L_20EAF6C:
            f11 = (f8 + f11);
            goto L_20EAE00;
            L_20EAF74:
            if (MEM64(x22 + 0x88) == 0) goto L_20EB1A4;
            if (MEM64(MEM64(x22 + 0x88) + 0xC8) == 0) {
                x0 = MEM64(MEM64(x22 + 0x88) + 0xC8);
                goto L_20EB1CC;
            }
            t12 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_EquipmentLoad01(MEM64(MEM64(x22 + 0x88) + 0xC8));
            if (MEM64(x22 + 0x88) == 0) goto L_20EB1D0;
            if (MEM64(MEM64(x22 + 0x88) + 0xC8) == 0) {
                x0 = MEM64(MEM64(x22 + 0x88) + 0xC8);
                goto L_20EB1D4;
            }
            t13 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_Capacity(MEM64(MEM64(x22 + 0x88) + 0xC8));
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f10 = t13;
                f9 = t12;
                goto L_20EAFBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f10 = t13;
            f9 = t12;
            L_20EAFBC:
            if (MEM8(x24 + 0xB16) != 0) goto L_20EAFD0;
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x24 + 0xB16) = x28;
            L_20EAFD0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20EAFE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20EAFE4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20EB1D8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20EB1DC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x58) == 0) goto L_20EB1A8;
            if (MEM64(x22 + 0x88) == 0) {
                f13 = (f13 + (((f8 - f9) * f10) * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x58) + 0x20)));
                goto L_20EB1E0;
            }
            if (MEM64(MEM64(x22 + 0x88) + 0xC8) == 0) {
                f13 = (f13 + (((f8 - f9) * f10) * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x58) + 0x20)));
                x0 = MEM64(MEM64(x22 + 0x88) + 0xC8);
                goto L_20EB1E4;
            }
            t14 = Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.get_EquipmentLoad01(MEM64(MEM64(x22 + 0x88) + 0xC8));
            f11 = (f11 + t14);
            f13 = (f13 + (((f8 - f9) * f10) * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x58) + 0x20)));
            goto L_20EAE00;
            L_20EB034:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20EB040:
            if (f12 <= 0) goto L_20EB158;
            t15 = Pixelfactor.IP.Engine.Factions.Faction.IsAffordableConsideringReserve(faction, (f13 == 0x7f800000 ? -0x80000000 : ((int)(f13))));
            if ((t15 & 1) == 0) goto L_20EB158;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = (((? - (f11 / f12)) * *(0x2ADDF9C)) >= 0 ? min(((? - (f11 / f12)) * *(0x2ADDF9C)), ?) : 0);
                goto L_20EB0A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = (((? - (f11 / f12)) * *(0x2ADDF9C)) >= 0 ? min(((? - (f11 / f12)) * *(0x2ADDF9C)), ?) : 0);
            L_20EB0A8:
            if (MEM8(x24 + 0xB16) != 0) goto L_20EB0C4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_20EB0C4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20EB0D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20EB0D8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20EB190;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20EB190;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x58) == 0) goto L_20EB190;
            MEM32(priority) = (f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x58) + 0x18));
            if (MEM8(x24 + 0xB16) != 0) {
                f8 = (f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x58) + 0x18));
                goto L_20EB11C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x24 + 0xB16) = 1;
            f8 = (f8 * MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x58) + 0x18));
            x0 = MEM64(x20);
            L_20EB11C:
            if (MEM32(x0 + 0xE0) != 0) goto L_20EB12C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_20EB12C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20EB190;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20EB190;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x58) == 0) goto L_20EB190;
            x0 = (f8 > MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x58) + 0x24) ? 1 : 0);
            goto L_20EB15C;
            L_20EB158:
            x0 = 0;
            L_20EB15C:
            return x0;
            L_20EB18C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EB190:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EB194:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EB198:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EB19C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EB1A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EB1A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EB1A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EB1AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EB1B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EB1B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EB1B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EB1BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EB1C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EB1C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EB1C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EB1CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EB1D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EB1D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EB1D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EB1DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EB1E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20EB1E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20EB278;
            L_20EB278:
            if (x1 != 1) {
                x22 = x0;
                goto L_20EB2AC;
            }
            t16 = __cxa_begin_catch(x0);
            t17 = __cxa_end_catch(t16);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t16) == 0) goto L_20EB040;
            il2cpp_helper_0xAF5570(MEM64(t16));
            x22 = x0;
            L_20EB2AC:
            x23 = 0;
            goto L_20EB2B8;
            L_20EB2B8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x23 != 0) goto L_20EB2D0;
            _Unwind_Resume(x22);
            L_20EB2D0:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20E4C14 Offset: 0x20E4C14
        public static float GetFleetEquipmentUsageWhenRearming(Fleet fleet)
        {
            if ((*(0x3B0BBA5) & 1) != 0) {
                x0 = fleet;
                x19 = fleet;
                goto L_20E4C40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BBA5) = 1;
            L_20E4C40:
            if (fleet == 0) goto L_20E4CA8;
            if (MEM64(fleet + 0x148) == 0) goto L_20E4CA8;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(fleet + 0x148) + 0x110);
                goto L_20E4C68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(fleet + 0x148) + 0x110);
            L_20E4C68:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20E4C94;
            if (MEM64(fleet + 0x148) == 0) {
                x0 = t1;
                goto L_20E4CA8;
            }
            if (MEM64(MEM64(fleet + 0x148) + 0x110) == 0) {
                x0 = t1;
                goto L_20E4CA8;
            }
            goto L_20E4C98;
            L_20E4C94:
            L_20E4C98:
            return Pixelfactor.IP.Engine.Factions.FactionAIRearmer.GetFleetEquipmentUsageWhenRearming(fleet, x1); // tail call
            L_20E4CA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EB2DC Offset: 0x20EB2DC
        public static float GetFleetEquipmentUsageWhenRearming(Fleet fleet, float preference)
        {
            if (fleet == 0) {
                x0 = fleet;
                x1 = preference;
                goto L_20EB3DC;
            }
            if (MEM32(fleet + 0x40) <= 0x10) {
                x8 = MEM32(fleet + 0x40);
                goto L_20EB30C;
            }
            if (MEM32(fleet + 0x40) <= 0x40) {
                x8 = MEM32(fleet + 0x40);
                goto L_20EB324;
            }
            if (MEM32(fleet + 0x40) == 0x80) goto L_20EB348;
            if (MEM32(fleet + 0x40) == 0x200) goto L_20EB35C;
            goto L_20EB348;
            L_20EB30C:
            if (x8 <= 4) goto L_20EB33C;
            if (x8 == 8) goto L_20EB390;
            goto L_20EB348;
            L_20EB324:
            if (x8 == 0x20) goto L_20EB3B4;
            if (x8 == 0x40) {
                f1 = 0;
                goto L_20EB384;
            }
            goto L_20EB348;
            L_20EB33C:
            if (x8 == 1) goto L_20EB35C;
            L_20EB348:
            f1 = *(0x2B446DC);
            f2 = *(0x2ADDD84);
            goto L_20EB36C;
            L_20EB35C:
            f1 = *(0x2B42E14);
            f2 = *(0x2ADDC50);
            L_20EB36C:
            f1 = (f0 >= 0 ? ((min(f0, ?) * f1) + f2) : f2);
            L_20EB384:
            return fleet;
            L_20EB390:
            f1 = (f0 >= 0 ? ((min(f0, ?) * *(0x2ADDD84)) + *(0x2ADDD84)) : *(0x2ADDD84));
            goto L_20EB384;
            L_20EB3B4:
            f1 = (f0 >= 0 ? ((min(f0, ?) * *(0x2B42E20)) + ?) : ?);
            goto L_20EB384;
            L_20EB3DC:
            IL2CPP_THROW_NULL_REFERENCE(fleet);
        }

        // RVA: 0x20EAAA8 Offset: 0x20EAAA8
        public static void OrderFleetToRearm(Fleet fleet, Unit location, FactionAIBase factionAI)
        {
            if (fleet == 0) {
                x0 = fleet;
                x1 = location;
                x2 = factionAI;
                goto L_20EAB04;
            }
            Pixelfactor.IP.Engine.Fleet.ClearOrders(fleet);
            Pixelfactor.IP.Engine.Factions.FactionAIRearmer.GetFleetEquipmentUsageWhenRearming(fleet);
            Pixelfactor.IP.Engine.Factions.FactionAIRearmer.OrderRearmAtLocation(fleet, location, x2);
            Pixelfactor.IP.Engine.Fleet.AssignNextOrder(fleet);
            if (factionAI == 0) goto L_20EAB04;
            Pixelfactor.IP.Engine.Factions.FactionAIBase.OnFleetOrdered(factionAI, fleet); // tail call
            return;
            L_20EAB04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20EB3E0 Offset: 0x20EB3E0
        private static void OrderRearmAtLocation(Fleet fleet, Unit location, float equipmentUsage)
        {
            if ((*(0x3B0BBA6) & 1) != 0) {
                f8 = f0;
                x1 = location;
                x19 = fleet;
                x2 = equipmentUsage;
                x20 = location;
                x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ManualRearmOrder>()));
                goto L_20EB424;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ManualRearmOrder>()));
            *(0x3B0BBA6) = 1;
            f8 = f0;
            x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.NewGameObject<ManualRearmOrder>()));
            L_20EB424:
            t1 = Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>();
            if (t1 == 0) {
                x0 = t1;
                goto L_20EB49C;
            }
            MEM32(t1 + 0x58) = f8;
            MEM8(t1 + 0x34) = 1;
            MEM32(t1 + 0x4C) = 3;
            MEM32(t1 + 0x24) = 0x3f4c;
            MEM64(t1 + 0x60) = location;
            IL2CPP_WRITE_BARRIER((t1 + 0x60), location);
            t2 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x178))(t1, MEM64(MEM64(t1) + 0x180), x2, x3, x4, x5, x6, x7);
            MEM32(t1 + 0x30) = f0;
            if (fleet == 0) {
                x0 = t2;
                goto L_20EB49C;
            }
            Pixelfactor.IP.Engine.Fleet.EnqueueOrder(fleet, t1, 1); // tail call
            return;
            L_20EB49C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
