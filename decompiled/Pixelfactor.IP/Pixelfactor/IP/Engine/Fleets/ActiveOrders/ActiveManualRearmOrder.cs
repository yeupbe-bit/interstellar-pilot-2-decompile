// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Fleets.ActiveOrders
// TypeDefIndex: 1854
// ============================================================================
namespace Pixelfactor.IP.Engine.Fleets.ActiveOrders
{
    public class ActiveManualRearmOrder : ActiveRearmOrder
    {
        // ---- Fields ----
        public ManualRearmOrder ManualRearmOrder; // 0x70

        // ---- Methods ----

        // RVA: 0x2088C2C Offset: 0x2088C2C
        protected override void onInit()
        {
            if ((*(0x3B0B809) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2088C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B809) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2088C60:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.onInit(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(this + 0x50);
                goto L_2088C80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(this + 0x50);
            L_2088C80:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) goto L_2088CB0;
            if (this.ManualRearmOrder == 0) {
                x0 = t1;
                goto L_2088CBC;
            }
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveRearmOrder.set_CurrentRearmLocation(this, MEM64(this.ManualRearmOrder + 0x60)); // tail call
            return;
            L_2088CB0:
            return;
            L_2088CBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2088D9C Offset: 0x2088D9C
        protected override void OnRearmLocationNullOrInvalid()
        {
            if ((*(0x3B0B80A) & 1) != 0) {
                x19 = this;
                x20 = &slot("Rearm location not valid" /* string literal */);
                goto L_2088DD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Rearm location not valid" /* string literal */);
            *(0x3B0B80A) = 1;
            x20 = &slot("Rearm location not valid" /* string literal */);
            L_2088DD0:
            Pixelfactor.IP.Engine.Fleets.ActiveOrders.ActiveRearmOrder.OnRearmLocationNullOrInvalid(this);
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(this, MEM64(x20)); // tail call
            return;
        }

        // RVA: 0x2088E24 Offset: 0x2088E24
        public override void OnNpcUnableToDockAtNavpoint(NpcPilot npc, Unit dock, UnableToDockReason unableToDockReason)
        {
            if ((*(0x3B0B80B) & 1) != 0) {
                x19 = unableToDockReason;
                x20 = this;
                x21 = dock;
                x22 = npc;
                goto L_2088E6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Unable to dock" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Denied docking permission" /* string literal */);
            *(0x3B0B80B) = 1;
            L_2088E6C:
            if (unableToDockReason != 1) goto L_2088E80;
            x8 = &slot("Denied docking permission" /* string literal */);
            goto L_2088E90;
            L_2088E80:
            if (unableToDockReason != 3) goto L_2088EAC;
            x8 = &slot("Unable to dock" /* string literal */);
            L_2088E90:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnInvalid(this, MEM64(x8)); // tail call
            return;
            L_2088EAC:
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.OnNpcUnableToDockAtNavpoint(this, npc, dock, unableToDockReason); // tail call
            return;
        }

        // RVA: 0x2088ED0 Offset: 0x2088ED0
        protected override string GetStatusTextInternal(Faction localFaction)
        {
            if ((*(0x3B0B80C) & 1) != 0) {
                x19 = localFaction;
                x20 = this;
                goto L_2088F0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Insufficient credits" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Rearm In progress" /* string literal */);
            *(0x3B0B80C) = 1;
            L_2088F0C:
            if (MEM32(this + 0x60) != 2) goto L_2088F2C;
            if (MEM8(this + 0x4C) == 0) goto L_2088F44;
            x8 = &slot("Insufficient credits" /* string literal */);
            goto L_2088F4C;
            L_2088F2C:
            return Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.GetStatusTextInternal(this, localFaction); // tail call
            L_2088F44:
            x8 = &slot("Rearm In progress" /* string literal */);
            L_2088F4C:
            return MEM64(x8);
        }

        // RVA: 0x2088F5C Offset: 0x2088F5C
        public void .ctor()
        {
            Pixelfactor.IP.Engine.AI.ActiveOrders.ActiveFleetOrder.ctor(this); // tail call
            return;
        }
    }
}
