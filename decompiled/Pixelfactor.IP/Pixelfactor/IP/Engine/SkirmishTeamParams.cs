// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1424
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class SkirmishTeamParams
    {
        // ---- Fields ----
        public List<SkirmishTeamParamsItem> ShipItems; // 0x10
        public Color TeamColor; // 0x18

        // ---- Methods ----

        // RVA: 0x1FE5A4C Offset: 0x1FE5A4C
        public float GetCombatRating()
        {
            if ((*(0x3B0B363) & 1) != 0) {
                x19 = this;
                goto L_1FE5AA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SkirmishTeamParamsItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SkirmishTeamParamsItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SkirmishTeamParamsItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SkirmishTeamParamsItem>.GetEnumerator()));
            *(0x3B0B363) = 1;
            L_1FE5AA4:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.ShipItems == 0) {
                x0 = this.ShipItems;
                goto L_1FE5B28;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.ShipItems);
            f8 = 0;
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<SkirmishTeamParamsItem>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<SkirmishTeamParamsItem>.MoveNext()));
            L_1FE5ADC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FE5B00;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1FE5B24;
            }
            t3 = Pixelfactor.IP.Engine.SkirmishTeamParamsItem.GetCombatRating(0);
            f8 = (f8 + t3);
            goto L_1FE5ADC;
            L_1FE5B00:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FE5B0C:
            return x0;
            L_1FE5B24:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE5B28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE5B34;
            L_1FE5B34:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FE5B70;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1FE5B0C;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1FE5B70:
            x20 = 0;
            goto L_1FE5B7C;
            L_1FE5B7C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FE5B9C;
            _Unwind_Resume(x19);
            L_1FE5B9C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FE5BDC Offset: 0x1FE5BDC
        public void .ctor()
        {
            this.TeamColor = ?;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
