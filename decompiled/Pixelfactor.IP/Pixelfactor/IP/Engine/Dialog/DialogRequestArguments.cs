// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Dialog
// TypeDefIndex: 2107
// ============================================================================
namespace Pixelfactor.IP.Engine.Dialog
{
    public struct DialogRequestArguments
    {
        // ---- Fields ----
        public List<ValueTuple<string, string>> KeyValues; // 0x0

        // ---- Methods ----

        // RVA: 0x2118220 Offset: 0x2118220
        public static DialogRequestArguments Init()
        {
            if ((*(0x3B0BD27) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<ValueTuple<string, string>>));
                goto L_211825C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ValueTuple<string, string>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ValueTuple<string, string>>));
            *(0x3B0BD27) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<ValueTuple<string, string>>));
            L_211825C:
            local_8 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_21182A4;
            System.Collections.Generic.List<ValueTuple<object, object>>.ctor(x0, 4);
            local_8 = x0;
            IL2CPP_WRITE_BARRIER((sp + 8), x0);
            return x0;
            L_21182A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21182A8 Offset: 0x21182A8
        public static DialogRequestArguments Init(string key, string value)
        {
            if ((*(0x3B0BD28) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = key;
                x21 = &slot(typeof(System.Collections.Generic.List<ValueTuple<string, string>>));
                goto L_211830C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ValueTuple<string, string>>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ValueTuple<string, string>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ValueTuple<string, string>>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.ValueTuple<string, string>..ctor()));
            *(0x3B0BD28) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<ValueTuple<string, string>>));
            L_211830C:
            local_18 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21183E8;
            System.Collections.Generic.List<ValueTuple<object, object>>.ctor(x0, 4);
            local_18 = x0;
            IL2CPP_WRITE_BARRIER((sp + 0x18), x0);
            local_0 = 0;
            local_8 = 0;
            System.ValueTuple<object, object>.ctor(sp, key, value);
            if (x0 == 0) goto L_21183E8;
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) {
                x1 = 0;
                x2 = 0;
                goto L_21183E8;
            }
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x1 = 0;
                x2 = 0;
                x21 = x0;
                x9 = methodof(System.Collections.Generic.List<ValueTuple<string, string>>.Add());
                goto L_21183C0;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM64((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = 0;
            MEM64(((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) + 0x8) = 0;
            IL2CPP_WRITE_BARRIER(((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20), 0);
            goto L_21183D4;
            L_21183C0:
            System.Collections.Generic.List<ValueTuple<object, object>>.AddWithResize(x21, x1);
            L_21183D4:
            return x0;
            L_21183E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
