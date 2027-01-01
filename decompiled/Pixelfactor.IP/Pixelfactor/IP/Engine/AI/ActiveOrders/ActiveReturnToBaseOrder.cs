// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1900
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveReturnToBaseOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        public ReturnToBaseOrder RTBObjective; // 0x50

        // ---- Methods ----

        // RVA: 0x209BF44 Offset: 0x209BF44
        public override bool get_IsValid()
        {
            if ((*(0x3B0B8CB) & 1) != 0) {
                x19 = this;
                goto L_209BF7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Fleet));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8CB) = 1;
            L_209BF7C:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209C038;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.get_IsHomeBaseValid(MEM64(this + 0x38));
            if ((t1 & 1) == 0) goto L_209C020;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209C038;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(MEM64(this + 0x38));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_209BFC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_209BFC0:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_209C028;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209C038;
            }
            t4 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(MEM64(this + 0x38));
            if (MEM32(typeof(Pixelfactor.IP.Engine.Fleet) + 0xE0) != 0) {
                x19 = MEM64(this + 0x38);
                x20 = t4;
                goto L_209C008;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Fleet));
            x19 = MEM64(this + 0x38);
            x20 = t4;
            L_209C008:
            return Pixelfactor.IP.Engine.Fleet.IsHomeBaseUnitValid(x20, x19); // tail call
            L_209C020:
            x0 = 0;
            goto L_209C02C;
            L_209C028:
            x0 = 1;
            L_209C02C:
            return x0;
            L_209C038:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209C03C Offset: 0x209C03C
        protected override void tick(float elapsedTime)
        {
            if ((*(0x3B0B8CC) & 1) != 0) {
                x19 = this;
                goto L_209C068;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8CC) = 1;
            L_209C068:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1A8))(this, MEM64(MEM64(this) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_209C11C;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209C13C;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(MEM64(this + 0x38));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_209C0AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_209C0AC:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_209C130;
            if (MEM64(this + 0x38) == 0) {
                x0 = t3;
                goto L_209C13C;
            }
            if (MEM64(MEM64(this + 0x38) + 0xC8) == 0) {
                x0 = t3;
                goto L_209C13C;
            }
            if (MEM32(MEM64(MEM64(this + 0x38) + 0xC8) + 0x30) != 2) goto L_209C130;
            t4 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(MEM64(this + 0x38));
            t5 = Pixelfactor.IP.Engine.Fleet.AllUnitsAtDock(MEM64(this + 0x38), t4);
            if ((t5 & 1) == 0) goto L_209C130;
            goto MEM64(MEM64(this) + 0x258); // indirect jump / switch
            L_209C11C:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(this, 0); // tail call
            return;
            L_209C130:
            return;
            L_209C13C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209C140 Offset: 0x209C140
        protected override void onFleetReachedTarget()
        {
            if ((*(0x3B0B8CD) & 1) != 0) {
                x19 = this;
                goto L_209C16C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8CD) = 1;
            L_209C16C:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209C1F8;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(MEM64(this + 0x38));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_209C19C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_209C19C:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) != 0) goto L_209C1D8;
            if (MEM64(this + 0x38) == 0) {
                x0 = t2;
                goto L_209C1F8;
            }
            if (MEM64(MEM64(this + 0x38) + 0xC8) == 0) {
                x0 = t2;
                goto L_209C1F8;
            }
            if (MEM32(MEM64(MEM64(this + 0x38) + 0xC8) + 0x30) != 2) goto L_209C1D8;
            return;
            L_209C1D8:
            goto MEM64(MEM64(this) + 0x258); // indirect jump / switch
            L_209C1F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209C1FC Offset: 0x209C1FC
        protected override void resetTargetPosition()
        {
            if ((*(0x3B0B8CE) & 1) != 0) {
                x19 = this;
                goto L_209C228;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8CE) = 1;
            L_209C228:
            t1 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1A8))(this, MEM64(MEM64(this) + 0x1B0), x2, x3, x4, x5, x6, x7);
            if ((t1 & 1) == 0) goto L_209C38C;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209C3D8;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(MEM64(this + 0x38));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_209C26C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            x21 = &slot(typeof(UnityEngine.Object));
            L_209C26C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                x20 = MEM64(this + 0x38);
                goto L_209C2C4;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t3;
                goto L_209C3D8;
            }
            if (MEM64(MEM64(this + 0x38) + 0xC8) == 0) {
                x0 = t3;
                goto L_209C3D8;
            }
            if (MEM32(MEM64(MEM64(this + 0x38) + 0xC8) + 0x30) != 2) {
                x20 = MEM64(this + 0x38);
                goto L_209C2C8;
            }
            t4 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(MEM64(this + 0x38));
            Pixelfactor.IP.Engine.Fleet.SetTargetToDock(MEM64(this + 0x38), this, t4); // tail call
            return;
            L_209C2C4:
            if (x20 == 0) goto L_209C3D8;
            L_209C2C8:
            t5 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(x20);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t5;
                goto L_209C2EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t5;
            L_209C2EC:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if (MEM64(this + 0x38) == 0) {
                x0 = t6;
                goto L_209C3D8;
            }
            if ((t6 & 1) == 0) {
                x20 = MEM64(this + 0x38);
                goto L_209C398;
            }
            t7 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(MEM64(this + 0x38));
            if (t7 == 0) {
                x0 = t7;
                goto L_209C3D8;
            }
            if (MEM64(this + 0x38) == 0) {
                x0 = t7;
                goto L_209C3D8;
            }
            t8 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(MEM64(this + 0x38));
            if (t8 == 0) {
                x0 = t8;
                goto L_209C3D8;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(t8) + 0x1B8))(t8, MEM64(MEM64(t8) + 0x1C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.Engine.Fleet.SetTargetToSectorPosition(MEM64(this + 0x38), this, MEM64(t7 + 0x20), 0);
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209C3D8;
            }
            t10 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(MEM64(this + 0x38));
            if (t10 == 0) {
                x0 = t10;
                goto L_209C3D8;
            }
            if (MEM64(t10 + 0xE0) == 0) {
                x0 = MEM64(t10 + 0xE0);
                goto L_209C3D8;
            }
            t11 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(t10 + 0xE0));
            if (MEM64(MEM64(this + 0x38) + 0x190) == 0) goto L_209C3D8;
            MEM32(MEM64(MEM64(this + 0x38) + 0x190) + 0x18) = (t11 * ?);
            L_209C38C:
            return;
            L_209C398:
            t12 = Pixelfactor.IP.Engine.Fleet.get_HomeSector(x20);
            if (MEM64(x19 + 0x38) == 0) {
                x0 = t12;
                goto L_209C3D8;
            }
            Pixelfactor.IP.Engine.Fleet.get_HomeSectorPosition(MEM64(x19 + 0x38));
            Pixelfactor.IP.Engine.Fleet.SetTargetToSectorPosition(x20, x19, t12, 0); // tail call
            return;
            L_209C3D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209C3DC Offset: 0x209C3DC
        protected override string GetStatusTextInternal(Faction localFaction)
        {
            if ((*(0x3B0B8CF) & 1) != 0) {
                x1 = localFaction;
                x19 = localFaction;
                x20 = this;
                goto L_209C43C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UnitNamer));
            IL2CPP_RUNTIME_CLASS_INIT("Move to " /* string literal */);
            *(0x3B0B8CF) = 1;
            L_209C43C:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209C598;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.get_IsHomeBaseValid(MEM64(this + 0x38));
            if ((t1 & 1) == 0) goto L_209C4F4;
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209C598;
            }
            t2 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(MEM64(this + 0x38));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t2;
                goto L_209C480;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t2;
            L_209C480:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if (MEM64(this + 0x38) == 0) {
                x0 = t3;
                goto L_209C598;
            }
            if ((t3 & 1) == 0) {
                x22 = &slot("Move to " /* string literal */);
                x8 = MEM64(this + 0x38);
                goto L_209C510;
            }
            t4 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(MEM64(this + 0x38));
            if (MEM32(typeof(Pixelfactor.IP.UnitNamer) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x38) + 0x20);
                x21 = t4;
                x22 = &slot("Move to " /* string literal */);
                goto L_209C4D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UnitNamer));
            x20 = MEM64(MEM64(this + 0x38) + 0x20);
            x21 = t4;
            x22 = &slot("Move to " /* string literal */);
            L_209C4D4:
            t5 = Pixelfactor.IP.UnitNamer.GetFriendlyNameInBracketsAndFactionShortNameAndLastKnownSector(localFaction, x20, x21, 1, 0);
            x0 = t5;
            goto L_209C570;
            L_209C4F4:
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetStatusTextInternal(x20, x1); // tail call
            L_209C510:
            t6 = Pixelfactor.IP.Engine.Fleet.get_HomeSector(x8);
            if (MEM64(x20 + 0x38) == 0) {
                x0 = t6;
                goto L_209C598;
            }
            Pixelfactor.IP.Engine.Fleet.get_HomeSectorPosition(MEM64(x20 + 0x38));
            if (MEM32(typeof(Pixelfactor.IP.Engine.TextFormattingHelper) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x19 = t6;
                goto L_209C558;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.TextFormattingHelper));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x19 = t6;
            L_209C558:
            t7 = Pixelfactor.IP.Engine.TextFormattingHelper.FormatSectorAndPosition(x19, 0);
            x0 = t7;
            L_209C570:
            return System.String.Concat(MEM64(x22), x0); // tail call
            L_209C598:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209C59C Offset: 0x209C59C
        public override void OnNpcUnableToDockAtNavpoint(NpcPilot npc, Unit dock, UnableToDockReason unableToDockReason)
        {
            if ((*(0x3B0B8D0) & 1) != 0) {
                x1 = npc;
                x19 = this;
                x2 = dock;
                x20 = dock;
                x3 = unableToDockReason;
                goto L_209C5CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B8D0) = 1;
            L_209C5CC:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_209C660;
            }
            t1 = Pixelfactor.IP.Engine.Fleet.get_HomeBaseUnit(MEM64(this + 0x38));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = t1;
                goto L_209C5FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = t1;
            L_209C5FC:
            t2 = UnityEngine.Object.op_Equality(dock, x21);
            if ((t2 & 1) == 0) goto L_209C630;
            goto MEM64(MEM64(this) + 0x258); // indirect jump / switch
            L_209C630:
            if (MEM8(this + 0x28) != 1) goto L_209C648;
            return;
            L_209C648:
            MEM8(this + 0x28) = 1;
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ResetTimeoutTime(this); // tail call
            return;
            L_209C660:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x209C664 Offset: 0x209C664
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
