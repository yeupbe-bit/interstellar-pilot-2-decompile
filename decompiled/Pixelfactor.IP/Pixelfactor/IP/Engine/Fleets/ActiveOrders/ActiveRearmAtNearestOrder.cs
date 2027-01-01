// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1856
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public class ActiveRearmAtNearestOrder : ActiveRearmOrder
    {
        // ---- Fields ----
        private RearmAtNearestSearchOperation searchOperation; // 0x70
        private float lastStartSearchTime; // 0x78

        // ---- Methods ----

        // RVA: 0x2089628 Offset: 0x2089628
        public bool get_IsSearching()
        {
            return (this.searchOperation != 0 ? 1 : 0);
        }

        // RVA: 0x2089638 Offset: 0x2089638
        private void Update()
        {
            if ((*(0x3B0B80E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2089678;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B80E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2089678:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_208968C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_208968C:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2089710;
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1A8))(this, MEM64(MEM64(this) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_2089710;
            if (this.searchOperation == 0) goto L_2089710;
            if (MEM8(this.searchOperation + 0x18) != 0) goto L_2089710;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this + 0x38);
                goto L_20896D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this + 0x38);
            L_20896D8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_2089710;
            UnityEngine.Time.get_deltaTime();
            if (this.searchOperation == 0) goto L_208971C;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.Process(this.searchOperation, 0); // tail call
            return;
            L_2089710:
            return;
            L_208971C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2089720 Offset: 0x2089720
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B80F) & 1) != 0) {
                x1 = elapsedTime;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2089754;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B80F) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2089754:
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveRearmOrder.tick(this, x1);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x50);
                goto L_2089770;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x50);
            L_2089770:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_20897CC;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.set_IsIdle(this, 1);
            if (this.searchOperation == 0) goto L_20897E4;
            if (MEM8(this.searchOperation + 0x18) == 0) goto L_2089814;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveRearmOrder.set_CurrentRearmLocation(this, MEM64(this.searchOperation + 0x20));
            this.searchOperation = 0;
            IL2CPP_WRITE_BARRIER((this + 0x70), 0); // tail call
            return;
            L_20897CC:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.set_IsIdle(this, 0); // tail call
            return;
            L_20897E4:
            t2 = UnityEngine.Time.get_time();
            if (t2 <= (this.lastStartSearchTime + ?)) goto L_2089814;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveRearmAtNearestOrder.StartSearch(this);
            t3 = UnityEngine.Time.get_time();
            this.lastStartSearchTime = t3;
            L_2089814:
            return;
        }

        // RVA: 0x20899D8 Offset: 0x20899D8
        private void StartSearch()
        {
            if ((*(0x3B0B810) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.RearmAtNearestSearchOperation));
                goto L_2089A18;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.RearmAtNearestSearchOperation));
            *(0x3B0B810) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Fleets.ActiveOrders.RearmAtNearestSearchOperation));
            L_2089A18:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2089B0C;
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.RearmAtNearestSearchOperation.ctor(x0);
            this.searchOperation = x0;
            IL2CPP_WRITE_BARRIER((this + 0x70), x0);
            if (MEM64((this + 0x70) - 0x38) == 0) goto L_2089B0C;
            if (MEM64((this + 0x70)) == 0) {
                x0 = MEM64((this + 0x70));
                goto L_2089B0C;
            }
            MEM64(MEM64((this + 0x70)) + 0xA8) = MEM64(MEM64((this + 0x70) - 0x38) + 0xB0);
            IL2CPP_WRITE_BARRIER((MEM64((this + 0x70)) + 0xA8), MEM64(MEM64((this + 0x70) - 0x38) + 0xB0));
            if (this.searchOperation == 0) {
                x0 = this.searchOperation;
                goto L_2089B0C;
            }
            MEM64(this.searchOperation + 0xB0) = MEM64(this + 0x38);
            IL2CPP_WRITE_BARRIER((this.searchOperation + 0xB0), MEM64(this + 0x38));
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_2089B0C;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.GetHomeSectorOrCurrent(MEM64(this + 0x38));
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_2089B0C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(this + 0x38)) + 0x1B8))(MEM64(this + 0x38), MEM64(MEM64(MEM64(this + 0x38)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM64(this + 0x38) == 0) {
                x0 = t2;
                goto L_2089B0C;
            }
            t3 = Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetActualMaxJumpDist(this);
            if (this.searchOperation == 0) {
                x0 = t3;
                goto L_2089B0C;
            }
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.UnitSearchOperation.InitialiseAndStartSearch(this.searchOperation, MEM64(MEM64(this + 0x38) + 0x20), t1, MEM64(MEM64(this + 0x38) + 0x148), t3, 0); // tail call
            return;
            L_2089B0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2089B10 Offset: 0x2089B10
        public override void OnFleetFailedToFindPathToTarget()
        {
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveRearmOrder.set_CurrentRearmLocation(this, 0);
            if (MEM32(this + 0x60) == 0) goto L_2089B3C;
            MEM32(this + 0x60) = 0;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnIdle(this);
            MEM8(this + 0x4C) = 0;
            L_2089B3C:
            return;
        }

        // RVA: 0x2089B9C Offset: 0x2089B9C
        public override void OnNpcUnableToDockAtNavpoint(NpcPilot npc, Unit dock, UnableToDockReason unableToDockReason)
        {
            if ((unableToDockReason | 2) != 3) {
                x19 = this;
                goto L_2089BE0;
            }
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveRearmOrder.set_CurrentRearmLocation(this, 0);
            if (MEM32(this + 0x60) == 0) goto L_2089BD8;
            MEM32(this + 0x60) = 0;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnIdle(this);
            MEM8(this + 0x4C) = 0;
            L_2089BD8:
            return;
            L_2089BE0:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnNpcUnableToDockAtNavpoint(this, x1, x2, x3); // tail call
            return;
        }

        // RVA: 0x2089BF0 Offset: 0x2089BF0
        protected override string GetStatusTextInternal(Faction localFaction)
        {
            if ((*(0x3B0B811) & 1) != 0) {
                x1 = localFaction;
                x19 = localFaction;
                x20 = this;
                goto L_2089C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("Looking for rearming station" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Move to " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Insufficient credits" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Rearm In progress" /* string literal */);
            *(0x3B0B811) = 1;
            L_2089C60:
            if (MEM32(this + 0x60) == 2) goto L_2089D3C;
            if (MEM32(this + 0x60) == 1) goto L_2089C84;
            if (MEM32(this + 0x60) != 0) goto L_2089D20;
            x8 = &slot("Looking for rearming station" /* string literal */);
            goto L_2089D58;
            L_2089C84:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(this + 0x50);
                goto L_2089CA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(this + 0x50);
            L_2089CA0:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2089D20;
            if (MEM64(this + 0x38) == 0) {
                x0 = t1;
                goto L_2089D6C;
            }
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x20 = MEM64(this + 0x50);
                x21 = MEM64(MEM64(this + 0x38) + 0x20);
                x22 = &slot("Move to " /* string literal */);
                goto L_2089CE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x20 = MEM64(this + 0x50);
            x21 = MEM64(MEM64(this + 0x38) + 0x20);
            x22 = &slot("Move to " /* string literal */);
            L_2089CE4:
            t2 = Pixelfactor.IP.UnitNamer.GetFriendlyNameInBracketsAndFactionShortNameAndLastKnownSector(localFaction, x21, x20, 1, 0);
            return System.String.Concat(MEM64(x22), t2); // tail call
            L_2089D20:
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetStatusTextInternal(x20, localFaction); // tail call
            L_2089D3C:
            if (MEM8(x20 + 0x4C) == 0) goto L_2089D50;
            x8 = &slot("Insufficient credits" /* string literal */);
            goto L_2089D58;
            L_2089D50:
            x8 = &slot("Rearm In progress" /* string literal */);
            L_2089D58:
            return MEM64(x8);
            L_2089D6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2089D70 Offset: 0x2089D70
        public void .ctor()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ctor(this); // tail call
            return;
        }
    }
}
