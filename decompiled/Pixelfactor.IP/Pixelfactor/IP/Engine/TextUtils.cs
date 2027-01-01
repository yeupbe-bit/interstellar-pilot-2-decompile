// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1388
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class TextUtils
    {
        // ---- Fields ----
        private static StringBuilder stringBuilder; // 0x0

        // ---- Methods ----

        // RVA: 0x1FD8974 Offset: 0x1FD8974
        public static string FromTitleCase(string titleCase)
        {
            if ((*(0x3B0B2F3) & 1) != 0) {
                x19 = titleCase;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.TextUtils));
                goto L_1FD89BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(char));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextUtils));
            *(0x3B0B2F3) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.TextUtils));
            L_1FD89BC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FD89D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FD89D0:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FD8B78;
            }
            System.Text.StringBuilder.set_Length(MEM64(MEM64(x0 + 0xB8)), 0);
            t1 = System.String.IsNullOrWhiteSpace(titleCase);
            if ((t1 & 1) != 0) goto L_1FD8B60;
            if (titleCase == 0) {
                x0 = t1;
                goto L_1FD8B78;
            }
            if (MEM32(titleCase + 0x10) < 2) goto L_1FD8B60;
            x20 = 0;
            x21 = 0;
            x24 = &slot(typeof(char));
            L_1FD8A18:
            t2 = System.String.get_Chars(titleCase, x20);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t2;
                goto L_1FD8A40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t2;
            L_1FD8A40:
            t3 = System.Char.IsUpper(x22);
            if ((t3 & 1) != 0) {
                x8 = (MEM32(titleCase + 0x10) - 1);
                goto L_1FD8A60;
            }
            if (x20 != (MEM32(titleCase + 0x10) - 1)) goto L_1FD8B14;
            x8 = (MEM32(titleCase + 0x10) - 1);
            L_1FD8A60:
            if (x21 >= (x20 == x8 ? (x20 + 1) : x20)) goto L_1FD8AC4;
            x25 = (x20 + (x20 == x8 ? 1 : 0));
            L_1FD8A78:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FD8A8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FD8A8C:
            t4 = System.String.get_Chars(titleCase, x21);
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = t4;
                goto L_1FD8B78;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(x0 + 0xB8)), t4);
            if (x25 != (x21 + 1)) {
                x21 = (x21 + 1);
                goto L_1FD8A78;
            }
            L_1FD8AC4:
            if (x20 == 0) goto L_1FD8B10;
            if (x20 >= (MEM32(titleCase + 0x10) - 1)) {
                x21 = x20;
                goto L_1FD8B14;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FD8AF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FD8AF0:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FD8B78;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(x0 + 0xB8)), 0x20);
            x21 = x20;
            goto L_1FD8B14;
            L_1FD8B10:
            x21 = 0;
            L_1FD8B14:
            if ((x20 + 1) < MEM32(titleCase + 0x10)) {
                x20 = (x20 + 1);
                goto L_1FD8A18;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FD8B38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FD8B38:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_1FD8B78;
            }
            goto MEM64(MEM64(MEM64(MEM64(x0 + 0xB8))) + 0x168); // indirect jump / switch
            L_1FD8B60:
            return titleCase;
            L_1FD8B78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FD8B7C Offset: 0x1FD8B7C
        private static void .cctor()
        {
            if ((*(0x3B0B2F4) & 1) != 0) {
                x20 = &slot(typeof(System.Text.StringBuilder));
                goto L_1FD8BB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.TextUtils));
            *(0x3B0B2F4) = 1;
            x20 = &slot(typeof(System.Text.StringBuilder));
            L_1FD8BB8:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FD8BFC;
            System.Text.StringBuilder.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.TextUtils) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.TextUtils) + 0xB8), x0); // tail call
            return;
            L_1FD8BFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
