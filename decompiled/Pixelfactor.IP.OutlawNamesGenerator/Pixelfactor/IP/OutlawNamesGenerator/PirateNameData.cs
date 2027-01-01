// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.OutlawNamesGenerator.dll
// Namespace: Pixelfactor.IP.OutlawNamesGenerator
// TypeDefIndex: 11624
// ============================================================================
namespace Pixelfactor.IP.OutlawNamesGenerator
{
    public class PirateNameData
    {
        // ---- Fields ----
        private string[] <Adjectives>k__BackingField; // 0x10
        private List<PirateGroupName> <GroupNames>k__BackingField; // 0x18
        private List<PirateName> <Names>k__BackingField; // 0x20
        public string[] CountNames; // 0x28

        // ---- Methods ----

        // RVA: 0x1D7E9B0 Offset: 0x1D7E9B0
        public string[] get_Adjectives()
        {
            return this.<Adjectives>k__BackingField;
        }

        // RVA: 0x1D7E9B8 Offset: 0x1D7E9B8
        public void set_Adjectives(string[] value)
        {
            this.<Adjectives>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x10), value); // tail call
            return;
        }

        // RVA: 0x1D7E9C0 Offset: 0x1D7E9C0
        public List<PirateGroupName> get_GroupNames()
        {
            return this.<GroupNames>k__BackingField;
        }

        // RVA: 0x1D7E9C8 Offset: 0x1D7E9C8
        public void set_GroupNames(List<PirateGroupName> value)
        {
            this.<GroupNames>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x1D7E9D0 Offset: 0x1D7E9D0
        public List<PirateName> get_Names()
        {
            return this.<Names>k__BackingField;
        }

        // RVA: 0x1D7E9D8 Offset: 0x1D7E9D8
        public void set_Names(List<PirateName> value)
        {
            this.<Names>k__BackingField = value;
            IL2CPP_WRITE_BARRIER((this + 0x20), value); // tail call
            return;
        }

        // RVA: 0x1D7E9E0 Offset: 0x1D7E9E0
        public void .ctor()
        {
            if ((*(0x3B09D9A) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(string[]));
                goto L_1D7EA68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT("three" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("six" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("one" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("seven" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("two" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("five" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("four" /* string literal */);
            *(0x3B09D9A) = 1;
            x21 = &slot(typeof(string[]));
            L_1D7EA68:
            il2cpp_helper_0xB0E9F0(MEM64(x21));
            if (x0 == 0) goto L_1D7ECDC;
            if ("one" /* string literal */ == 0) {
                x1 = "one" /* string literal */;
                x20 = x0;
                goto L_1D7EAB0;
            }
            il2cpp_helper_0xB0EA84("one" /* string literal */);
            if (x0 == 0) goto L_1D7ECD0;
            x1 = "one" /* string literal */;
            x20 = x0;
            x8 = "one" /* string literal */;
            goto L_1D7EAB4;
            L_1D7EAB0:
            x8 = 0;
            L_1D7EAB4:
            if (MEM32(x20 + 0x18) == 0) goto L_1D7ECCC;
            MEM64(x20 + 0x20) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x1);
            if ("two" /* string literal */ == 0) {
                x1 = "two" /* string literal */;
                goto L_1D7EAFC;
            }
            il2cpp_helper_0xB0EA84("two" /* string literal */);
            if (x0 == 0) goto L_1D7ECD0;
            x1 = "two" /* string literal */;
            x8 = "two" /* string literal */;
            goto L_1D7EB00;
            L_1D7EAFC:
            x8 = 0;
            L_1D7EB00:
            if (MEM32(x20 + 0x18) <= 1) goto L_1D7ECCC;
            MEM64(x20 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), x1);
            if ("three" /* string literal */ == 0) {
                x1 = "three" /* string literal */;
                goto L_1D7EB4C;
            }
            il2cpp_helper_0xB0EA84("three" /* string literal */);
            if (x0 == 0) goto L_1D7ECD0;
            x1 = "three" /* string literal */;
            x8 = "three" /* string literal */;
            goto L_1D7EB50;
            L_1D7EB4C:
            x8 = 0;
            L_1D7EB50:
            if (MEM32(x20 + 0x18) <= 2) goto L_1D7ECCC;
            MEM64(x20 + 0x30) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x30), x1);
            if ("four" /* string literal */ == 0) {
                x1 = "four" /* string literal */;
                goto L_1D7EB9C;
            }
            il2cpp_helper_0xB0EA84("four" /* string literal */);
            if (x0 == 0) goto L_1D7ECD0;
            x1 = "four" /* string literal */;
            x8 = "four" /* string literal */;
            goto L_1D7EBA0;
            L_1D7EB9C:
            x8 = 0;
            L_1D7EBA0:
            if (MEM32(x20 + 0x18) <= 3) goto L_1D7ECCC;
            MEM64(x20 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x38), x1);
            if ("five" /* string literal */ == 0) {
                x1 = "five" /* string literal */;
                goto L_1D7EBEC;
            }
            il2cpp_helper_0xB0EA84("five" /* string literal */);
            if (x0 == 0) goto L_1D7ECD0;
            x1 = "five" /* string literal */;
            x8 = "five" /* string literal */;
            goto L_1D7EBF0;
            L_1D7EBEC:
            x8 = 0;
            L_1D7EBF0:
            if (MEM32(x20 + 0x18) <= 4) goto L_1D7ECCC;
            MEM64(x20 + 0x40) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x40), x1);
            if ("six" /* string literal */ == 0) {
                x1 = "six" /* string literal */;
                goto L_1D7EC3C;
            }
            il2cpp_helper_0xB0EA84("six" /* string literal */);
            if (x0 == 0) goto L_1D7ECD0;
            x1 = "six" /* string literal */;
            x8 = "six" /* string literal */;
            goto L_1D7EC40;
            L_1D7EC3C:
            x8 = 0;
            L_1D7EC40:
            if (MEM32(x20 + 0x18) <= 5) goto L_1D7ECCC;
            MEM64(x20 + 0x48) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x48), x1);
            if ("seven" /* string literal */ == 0) {
                x1 = "seven" /* string literal */;
                goto L_1D7EC8C;
            }
            il2cpp_helper_0xB0EA84("seven" /* string literal */);
            if (x0 == 0) goto L_1D7ECD0;
            x1 = "seven" /* string literal */;
            x8 = "seven" /* string literal */;
            goto L_1D7EC90;
            L_1D7EC8C:
            x8 = 0;
            L_1D7EC90:
            if (MEM32(x20 + 0x18) <= 6) goto L_1D7ECCC;
            MEM64(x20 + 0x50) = x8;
            IL2CPP_WRITE_BARRIER((x20 + 0x50), x1);
            this.CountNames = x20;
            IL2CPP_WRITE_BARRIER((this + 0x28), x20);
            System.Object.ctor(this); // tail call
            return;
            L_1D7ECCC:
            il2cpp_helper_0xB0EBC8(x0);
            L_1D7ECD0:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1D7ECDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
