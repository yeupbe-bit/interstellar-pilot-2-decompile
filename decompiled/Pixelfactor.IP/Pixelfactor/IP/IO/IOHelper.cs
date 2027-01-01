// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.IO
// TypeDefIndex: 1040
// ============================================================================
namespace Pixelfactor.IP.IO
{
    public class IOHelper
    {
        // ---- Methods ----

        // RVA: 0x1F0585C Offset: 0x1F0585C
        public static string[] ReadAndSplitTextLines(TextAsset t)
        {
            if ((*(0x3B0AAB9) & 1) != 0) {
                x0 = t;
                x19 = t;
                goto L_1F058A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT("\n" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("\r\n" /* string literal */);
            *(0x3B0AAB9) = 1;
            L_1F058A0:
            if (t == 0) goto L_1F0595C;
            t1 = UnityEngine.TextAsset.get_text(t);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F0595C;
            }
            t2 = System.String.Replace(t1, "\r\n" /* string literal */, "\n" /* string literal */);
            il2cpp_helper_0xB0E9F0(typeof(string[]));
            if (x0 == 0) goto L_1F0595C;
            if ("\n" /* string literal */ == 0) {
                x1 = "\n" /* string literal */;
                x19 = t2;
                x20 = x0;
                goto L_1F05924;
            }
            il2cpp_helper_0xB0EA84("\n" /* string literal */);
            if (x0 == 0) goto L_1F05964;
            x1 = "\n" /* string literal */;
            x19 = t2;
            x20 = x0;
            x8 = "\n" /* string literal */;
            goto L_1F05928;
            L_1F05924:
            x8 = 0;
            L_1F05928:
            if (MEM32(x20 + 0x18) == 0) goto L_1F05960;
            MEM64(x20 + 0x20) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x1);
            if (x19 == 0) goto L_1F0595C;
            return System.String.Split(x19, x20, 1); // tail call
            L_1F0595C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F05960:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F05964:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1F04B60 Offset: 0x1F04B60
        public static string GetBinaryFileType()
        {
            if ((*(0x3B0AABA) & 1) != 0) {
                x20 = &slot("bin" /* string literal */);
                goto L_1F04B90;
            }
            IL2CPP_RUNTIME_CLASS_INIT("bin" /* string literal */);
            *(0x3B0AABA) = 1;
            x20 = &slot("bin" /* string literal */);
            L_1F04B90:
            return NativeFilePicker.ConvertExtensionToFileType(MEM64(x20)); // tail call
        }

        // RVA: 0x1F05970 Offset: 0x1F05970
        public static string MakeUniqueFileName(string writeLocation)
        {
            if ((*(0x3B0AABB) & 1) != 0) {
                x20 = writeLocation;
                x23 = &slot(typeof(System.IO.Path));
                goto L_1F059C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.Path));
            IL2CPP_RUNTIME_CLASS_INIT("{0}({1}){2}" /* string literal */);
            *(0x3B0AABB) = 1;
            x23 = &slot(typeof(System.IO.Path));
            L_1F059C8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F059D8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F059D8:
            t1 = System.IO.Path.GetDirectoryName(writeLocation);
            t2 = System.IO.Path.GetFileNameWithoutExtension(writeLocation);
            t3 = System.IO.Path.GetExtension(writeLocation);
            t4 = System.IO.File.Exists(writeLocation);
            if ((t4 & 1) == 0) goto L_1F05A94;
            x19 = t1;
            x21 = t2;
            x22 = t3;
            x24 = &slot(typeof(int));
            x25 = &slot("{0}({1}){2}" /* string literal */);
            x26 = 1;
            L_1F05A2C:
            local_c = x26;
            il2cpp_helper_0xB0EA88(MEM64(x24));
            t5 = System.String.Format(MEM64(x25), x21, x0, x22);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t5;
                goto L_1F05A70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t5;
            L_1F05A70:
            t6 = System.IO.Path.Combine(x19, x20);
            t7 = System.IO.File.Exists(t6);
            if ((t7 & 1) != 0) {
                x26 = (x26 + 1);
                goto L_1F05A2C;
            }
            x20 = t6;
            L_1F05A94:
            return x20;
        }

        // RVA: 0x1F05AB0 Offset: 0x1F05AB0
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
