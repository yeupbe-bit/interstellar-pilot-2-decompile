// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.AI.ActiveOrders
// TypeDefIndex: 1883
// ============================================================================
namespace Pixelfactor.IP.Engine.AI.ActiveOrders
{
    public class ActiveDisposeCargoOrder : ActiveFleetOrder
    {
        // ---- Fields ----
        public DisposeCargoOrder DisposeCargoObjective; // 0x50

        // ---- Methods ----

        // RVA: 0x2094494 Offset: 0x2094494
        protected override void onInit()
        {
            if ((*(0x3B0B871) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20944E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<NpcPilot>.GetEnumerator()));
            *(0x3B0B871) = 1;
            L_20944E8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM64(this + 0x38) == 0) goto L_20945BC;
            if (MEM64(MEM64(this + 0x38) + 0x120) == 0) {
                x0 = MEM64(MEM64(this + 0x38) + 0x120);
                goto L_20945BC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(this + 0x38) + 0x120));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.Dispose()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<NpcPilot>.MoveNext()));
            L_2094534:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_209456C;
            }
            if (local_18 == 0) {
                x0 = t2;
                goto L_20945B4;
            }
            if (MEM64(local_18 + 0x18) == 0) {
                x0 = MEM64(local_18 + 0x18);
                goto L_20945B8;
            }
            t3 = Pixelfactor.IP.Engine.Unit.get_CargoBayComponent(MEM64(local_18 + 0x18));
            if (t3 == 0) {
                x0 = t3;
                goto L_20945B0;
            }
            Pixelfactor.IP.Engine.UnitComponents.CargoBayComponent.RemoveAllCargo(t3);
            goto L_2094534;
            L_209456C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2094578:
            if (MEM64(this + 0x38) == 0) {
                x0 = MEM64(this + 0x38);
                goto L_20945BC;
            }
            Pixelfactor.IP.Engine.Fleet.InvalidateCargoUsageStats(MEM64(this + 0x38));
            t4 = INDIRECT_CALL(MEM64(MEM64(this) + 0x258))(this, 0, MEM64(MEM64(this) + 0x260), x3, x4, x5, x6, x7);
            return;
            L_20945B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20945B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20945B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20945BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20945D0;
            L_20945D0:
            if (x1 != 1) {
                x20 = x0;
                goto L_209460C;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_2094578;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x20 = x0;
            L_209460C:
            x21 = 0;
            goto L_2094618;
            L_2094618:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_2094638;
            _Unwind_Resume(x20);
            L_2094638:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2094644 Offset: 0x2094644
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
