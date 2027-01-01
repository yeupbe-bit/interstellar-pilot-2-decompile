// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens
// TypeDefIndex: 340
// ============================================================================
namespace Pixelfactor.IP.UI.Screens
{
    public static class PlayerMessagesHelper
    {
        // ---- Methods ----

        // RVA: 0x21696D8 Offset: 0x21696D8
        public static List<PlayerActiveMessage> GetDisplayableMessages()
        {
            if ((*(0x3B0C070) & 1) != 0) {
                x19 = 0x3b0c000;
                x20 = &slot(typeof(System.Collections.Generic.List<PlayerActiveMessage>));
                goto L_2169770;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<PlayerActiveMessage>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<PlayerActiveMessage>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerActiveMessage>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerActiveMessage>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<PlayerActiveMessage>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C070) = 1;
            x19 = 0x3b0c000;
            x20 = &slot(typeof(System.Collections.Generic.List<PlayerActiveMessage>));
            L_2169770:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2169A94;
            System.Collections.Generic.List<object>.ctor(x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21697A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21697A8:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_21697C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_21697C8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21697DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21697DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2169A94;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_2169804;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
            L_2169804:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2169A78;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2169828;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2169828:
            if (MEM8(x22 + 0x7FB) != 0) goto L_2169844;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_2169844:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2169858;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2169858:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2169A94;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_2169A94;
            }
            t2 = Pixelfactor.IP.Engine.GamePlayer.get_Messages(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0));
            if (t2 == 0) {
                x0 = t2;
                goto L_2169A94;
            }
            if (MEM16(MEM64(t2) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<PlayerActiveMessage>);
                x20 = t2;
                goto L_21698B4;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<PlayerActiveMessage>);
            x10 = (MEM64(MEM64(t2) + 0xB0) + 8);
            x20 = t2;
            x8 = MEM64(t2);
            x9 = MEM16(MEM64(t2) + 0x12A);
            L_216989C:
            if (MEM64(x10 - 0x8) == x1) goto L_21698C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216989C;
            }
            L_21698B4:
            il2cpp_helper_0xB00148(x20);
            goto L_21698D0;
            L_21698C4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21698D0:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x20 = t3;
                x23 = &slot(typeof(System.IDisposable));
                goto L_2169A98;
            }
            x0 = t3;
            x20 = t3;
            x21 = &slot(typeof(System.Collections.IEnumerator));
            x22 = &slot(typeof(System.Collections.Generic.IEnumerator<PlayerActiveMessage>));
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(methodof(System.Collections.Generic.List<PlayerActiveMessage>.Add()));
            L_2169904:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_2169934;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_216991C:
            if (MEM64(x10 - 0x8) == x1) goto L_2169944;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_216991C;
            }
            L_2169934:
            il2cpp_helper_0xB00148(x20);
            goto L_2169950;
            L_2169944:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2169950:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_2169A14;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_2169990;
            }
            x0 = t4;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_2169978:
            if (MEM64(x10 - 0x8) == x1) goto L_21699A0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2169978;
            }
            L_2169990:
            il2cpp_helper_0xB00148(x20);
            goto L_21699AC;
            L_21699A0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21699AC:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x0 = t5;
                x1 = t5;
                goto L_2169A90;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x1 = t5;
                x9 = MEM64(x24);
                goto L_21699FC;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = t5;
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), t5);
            goto L_2169904;
            L_21699FC:
            System.Collections.Generic.List<object>.AddWithResize(x19, x1);
            goto L_2169904;
            L_2169A14:
            x21 = 0;
            L_2169A18:
            if (x20 == 0) goto L_2169A74;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2169A4C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_2169A34:
            if (MEM64(x10 - 0x8) == x1) goto L_2169A5C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2169A34;
            }
            L_2169A4C:
            il2cpp_helper_0xB00148(x20);
            goto L_2169A68;
            L_2169A5C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2169A68:
            t6 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2169A74:
            if (x21 != 0) goto L_2169A9C;
            L_2169A78:
            return x19;
            L_2169A90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2169A94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2169A98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2169A9C:
            il2cpp_helper_0xAF5570(x21);
            goto L_2169AB4;
            L_2169AB4:
            if (x1 != 1) {
                x22 = x0;
                goto L_2169AD4;
            }
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x21 = MEM64(t7);
            goto L_2169A18;
            L_2169AD4:
            if (x20 == 0) {
                x21 = 0;
                goto L_2169B34;
            }
            x21 = 0;
            L_2169ADC:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2169B0C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_2169AF4:
            if (MEM64(x10 - 0x8) == x1) goto L_2169B1C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2169AF4;
            }
            L_2169B0C:
            il2cpp_helper_0xB00148(x20);
            goto L_2169B28;
            L_2169B1C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2169B28:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2169B34:
            if (x21 != 0) goto L_2169B40;
            _Unwind_Resume(x22);
            L_2169B40:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x22 = x0;
                goto L_2169ADC;
            }
            x22 = x0;
            goto L_2169B34;
        }

        // RVA: 0x2169B58 Offset: 0x2169B58
        public static bool HasAnyMessages()
        {
            if ((*(0x3B0C071) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2169BA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<PlayerActiveMessage>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C071) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2169BA0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2169BB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2169BB0:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_2169BD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_2169BD0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2169BE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2169BE4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2169CA4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_2169C0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
            L_2169C0C:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_2169C94;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2169C30;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2169C30:
            if (MEM8(x21 + 0x7FB) != 0) goto L_2169C4C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_2169C4C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2169C60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2169C60:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2169CA4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_2169CA4;
            }
            Pixelfactor.IP.Engine.GamePlayer.get_Messages(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0));
            return System.Linq.Enumerable.Any<object>(x0); // tail call
            L_2169C94:
            return 0;
            L_2169CA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
