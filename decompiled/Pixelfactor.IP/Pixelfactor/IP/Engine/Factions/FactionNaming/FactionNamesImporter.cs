// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions.FactionNaming
// TypeDefIndex: 2039
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions.FactionNaming
{
    public class FactionNamesImporter
    {
        // ---- Methods ----

        // RVA: 0x210D944 Offset: 0x210D944
        public List<FactionNames.FactionName> ReadNames(TextAsset t)
        {
            if ((*(0x3B0BCCE) & 1) != 0) {
                x19 = this;
                x20 = t;
                x21 = &slot(typeof(System.Collections.Generic.List<FactionNames.FactionName>));
                goto L_210D9B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionNames.FactionName>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionNames.FactionName>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionNames.FactionName>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionNames.FactionName>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionNames.FactionName>.get_Value()));
            *(0x3B0BCCE) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<FactionNames.FactionName>));
            L_210D9B8:
            local_70 = 0;
            local_50 = f0;
            local_58 = f0;
            t1 = Pixelfactor.IP.IO.IOHelper.ReadAndSplitTextLines(t);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_210DB2C;
            System.Collections.Generic.List<FactionNames.FactionName>.ctor(x0, 0x12c);
            if (t1 == 0) goto L_210DB2C;
            if (MEM64(t1 + 0x18) < 1) {
                x21 = x0;
                goto L_210DB10;
            }
            x20 = t1;
            x21 = x0;
            x22 = 0;
            x23 = &slot(methodof(System.Nullable<FactionNames.FactionName>.get_Value()));
            x24 = &slot(methodof(System.Collections.Generic.List<FactionNames.FactionName>.Add()));
            x25 = (t1 + 0x20);
            x8 = (MEM64(t1 + 0x18) & 0xffffffff);
            L_210DA28:
            if (x22 == 0) goto L_210DB00;
            if (x22 >= x8) goto L_210DB30;
            if (MEM64(x25[x22]) == 0) {
                x0 = MEM64(x25[x22]);
                goto L_210DB2C;
            }
            t2 = System.String.Split(MEM64(x25[x22]), 0x2c, 0);
            t3 = Pixelfactor.IP.Engine.Factions.FactionNaming.FactionNamesImporter.ReadFactionName(this, t2, x22);
            local_50 = local_20;
            local_58 = local_28;
            local_70 = local_40;
            if (local_20 == 0) {
                x0 = t3;
                goto L_210DB00;
            }
            t4 = System.Nullable<FactionNames.FactionName>.get_Value((sp + 0x50));
            local_0 = local_20;
            local_8 = local_28;
            local_80 = local_20;
            local_88 = local_28;
            MEM32(x21 + 0x1C) = (MEM32(x21 + 0x1C) + 1);
            if (MEM64(x21 + 0x10) == 0) {
                x0 = t4;
                goto L_210DB2C;
            }
            if (MEM64(x21 + 0x18) >= MEM32(MEM64(x21 + 0x10) + 0x18)) {
                x10 = MEM64(x24);
                goto L_210DAE0;
            }
            MEM32(x21 + 0x18) = (MEM64(x21 + 0x18) + 1);
            MEM64((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x20) = local_20;
            MEM64((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x28) = local_28;
            IL2CPP_WRITE_BARRIER(((MEM64(x21 + 0x10) + MEM64(x21 + 0x18)) + 0x28), 0);
            goto L_210DB00;
            L_210DAE0:
            local_20 = local_20;
            local_28 = local_28;
            System.Collections.Generic.List<FactionNames.FactionName>.AddWithResize(x21, (sp + 0x20));
            L_210DB00:
            if ((x22 + 1) < MEM32(x20 + 0x18)) {
                x22 = (x22 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_210DA28;
            }
            L_210DB10:
            return x21;
            L_210DB2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210DB30:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x210DB34 Offset: 0x210DB34
        private Nullable<FactionNames.FactionName> ReadFactionName(string[] values, int lineNumberForLogging)
        {
            if ((*(0x3B0BCCF) & 1) != 0) {
                x0 = this;
                x1 = values;
                x19 = x8;
                x2 = lineNumberForLogging;
                x20 = lineNumberForLogging;
                x21 = values;
                x22 = this;
                goto L_210DB84;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(bool));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionNames.FactionName>..ctor()));
            *(0x3B0BCCF) = 1;
            x19 = x8;
            L_210DB84:
            local_8c = 0;
            local_84 = 0;
            local_88 = 0;
            local_50 = 0;
            local_60 = f0;
            local_68 = f0;
            local_30 = f0;
            local_38 = f0;
            if (values == 0) goto L_210DD38;
            if (MEM32(values + 0x18) == 0) goto L_210DD3C;
            t1 = System.Int32.Parse(MEM64(values + 0x20));
            if (MEM32(values + 0x18) <= 1) {
                x0 = t1;
                goto L_210DD40;
            }
            if (MEM64(values + 0x28) == 0) {
                x0 = MEM64(values + 0x28);
                goto L_210DD44;
            }
            t2 = System.String.Trim(MEM64(values + 0x28));
            local_8c = 1;
            if (MEM32(values + 0x18) <= 2) {
                x0 = t2;
                goto L_210DD48;
            }
            if (MEM32(typeof(bool) + 0xE0) != 0) {
                x23 = t1;
                x24 = t2;
                x25 = MEM64(values + 0x30);
                goto L_210DC08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(bool));
            x23 = t1;
            x24 = t2;
            x25 = MEM64(values + 0x30);
            L_210DC08:
            t3 = System.Boolean.TryParse(x25, (sp + 0x8c));
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_210DC24;
            }
            local_8c = 1;
            x0 = t3;
            L_210DC24:
            local_88 = 0;
            if (MEM32(values + 0x18) <= 3) goto L_210DD4C;
            t4 = System.Single.TryParse(MEM64(values + 0x38), (sp + 0x88));
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_210DC4C;
            }
            local_88 = 0;
            x0 = t4;
            L_210DC4C:
            local_84 = 0;
            if (MEM32(values + 0x18) <= 4) goto L_210DD50;
            t5 = System.Single.TryParse(MEM64(values + 0x40), (sp + 0x84));
            if ((t5 & 1) != 0) goto L_210DC74;
            local_84 = 0;
            L_210DC74:
            t6 = System.String.IsNullOrEmpty(x24);
            if ((t6 & 1) == 0) goto L_210DC94;
            x0 = t6;
            L_210DC84:
            MEM64(x19 + 0x20) = 0;
            MEM64(x19) = f0;
            MEM64(x19 + 0x8) = f0;
            goto L_210DD20;
            L_210DC94:
            t7 = Pixelfactor.IP.Engine.Factions.FactionNaming.FactionNamesImporter.TryParseFactionFlags(this, values, 5);
            local_60 = f0;
            local_68 = f0;
            local_60 = x23;
            local_68 = x24;
            IL2CPP_WRITE_BARRIER(((sp + 0x60) | 8), x24);
            local_70 = t7;
            local_74 = 1;
            local_0 = f0;
            local_8 = f0;
            local_78 = 0;
            local_7c = 0;
            local_20 = 0;
            local_90 = x23;
            local_98 = x24;
            System.Nullable<FactionNames.FactionName>.ctor(sp, (sp + 0x90));
            local_30 = f0;
            local_38 = f0;
            local_50 = 0;
            MEM64(x19 + 0x20) = 0;
            MEM64(x19) = f0;
            MEM64(x19 + 0x8) = f0;
            L_210DD20:
            return x0;
            L_210DD38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210DD3C:
            il2cpp_helper_0xB0EBC8(x0);
            L_210DD40:
            il2cpp_helper_0xB0EBC8(x0);
            L_210DD44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210DD48:
            il2cpp_helper_0xB0EBC8(x0);
            L_210DD4C:
            il2cpp_helper_0xB0EBC8(x0);
            L_210DD50:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_210DD8C;
            L_210DD8C:
            if (x1 != 1) {
                x21 = x0;
                goto L_210DE7C;
            }
            t8 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x21 = t8;
                goto L_210DE50;
            }
            __cxa_end_catch(x0);
            local_0 = lineNumberForLogging;
            il2cpp_helper_0xB0E95C(typeof(int));
            il2cpp_helper_0xB0EA88(x0);
            il2cpp_helper_0xB0E95C("Could not read faction name at line {0}" /* string literal */);
            t9 = System.String.Format(x0, x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_210DE70;
            System.Exception.ctor(x0, t9, MEM64(t8));
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = x0;
                goto L_210DE40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x20 = x0;
            L_210DE40:
            UnityEngine.Debug.LogException(x20);
            goto L_210DC84;
            L_210DE50:
            t10 = __cxa_allocate_exception(8);
            MEM64(t10) = MEM64(x21);
            t11 = __cxa_throw(t10);
            x0 = t11;
            L_210DE70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            __cxa_end_catch(x0);
            x21 = x0;
            L_210DE7C:
            t12 = _Unwind_Resume(x21);
            il2cpp_helper_0x8B290C(t12);
        }

        // RVA: 0x210DE88 Offset: 0x210DE88
        private FactionType TryParseFactionFlags(string[] values, int startColumnIndex)
        {
            if (values == 0) {
                x0 = this;
                x1 = values;
                x2 = startColumnIndex;
                goto L_210E1AC;
            }
            if (MEM32(values + 0x18) <= startColumnIndex) goto L_210E1A8;
            local_1c = 0;
            t1 = System.Int32.TryParse(MEM64((values + startColumnIndex) + 0x20), (sp + 0x1c));
            if ((startColumnIndex + 1) >= MEM32(values + 0x18)) {
                x0 = t1;
                goto L_210E1A8;
            }
            local_1c = 0;
            t2 = System.Int32.TryParse(MEM64((values + (startColumnIndex + 1)) + 0x20), (sp + 0x1c));
            if ((startColumnIndex + 2) >= MEM32(values + 0x18)) {
                x0 = t2;
                goto L_210E1A8;
            }
            local_1c = 0;
            t3 = System.Int32.TryParse(MEM64((values + (startColumnIndex + 2)) + 0x20), (sp + 0x1c));
            if ((startColumnIndex + 3) >= MEM32(values + 0x18)) {
                x0 = t3;
                goto L_210E1A8;
            }
            local_1c = 0;
            t4 = System.Int32.TryParse(MEM64((values + (startColumnIndex + 3)) + 0x20), (sp + 0x1c));
            if ((startColumnIndex + 4) >= MEM32(values + 0x18)) {
                x0 = t4;
                goto L_210E1A8;
            }
            local_1c = 0;
            t5 = System.Int32.TryParse(MEM64((values + (startColumnIndex + 4)) + 0x20), (sp + 0x1c));
            local_4 = t5;
            if ((startColumnIndex + 5) >= MEM32(values + 0x18)) {
                x0 = t5;
                goto L_210E1A8;
            }
            local_0 = 0;
            local_1c = 0;
            t6 = System.Int32.TryParse(MEM64((values + (startColumnIndex + 5)) + 0x20), (sp + 0x1c));
            if ((startColumnIndex + 6) >= MEM32(values + 0x18)) {
                x0 = t6;
                goto L_210E1A8;
            }
            local_8 = x29;
            local_c = t4;
            local_10 = x27;
            local_14 = t3;
            local_18 = t2;
            local_1c = 0;
            t7 = System.Int32.TryParse(MEM64((values + (startColumnIndex + 6)) + 0x20), (sp + 0x1c));
            if ((startColumnIndex + 7) >= MEM32(values + 0x18)) {
                x0 = t7;
                goto L_210E1A8;
            }
            local_1c = 0;
            t8 = System.Int32.TryParse(MEM64((values + (startColumnIndex + 7)) + 0x20), (sp + 0x1c));
            if ((startColumnIndex + 8) >= MEM32(values + 0x18)) {
                x0 = t8;
                goto L_210E1A8;
            }
            local_1c = 0;
            t9 = System.Int32.TryParse(MEM64((values + (startColumnIndex + 8)) + 0x20), (sp + 0x1c));
            if ((startColumnIndex + 9) >= MEM32(values + 0x18)) {
                x0 = t9;
                goto L_210E1A8;
            }
            local_1c = 0;
            t10 = System.Int32.TryParse(MEM64((values + (startColumnIndex + 9)) + 0x20), (sp + 0x1c));
            return (((((((((((t2 & (x20 == 1 ? 1 : 0)) != 0 ? 2 : 0) | (t1 & (x25 == 1 ? 1 : 0))) | ((t3 & (x27 == 1 ? 1 : 0)) != 0 ? 4 : 0)) | ((t4 & (x29 == 1 ? 1 : 0)) != 0 ? 8 : 0)) | ((t5 & (0 == 1 ? 1 : 0)) != 0 ? 0x10 : 0)) | ((t6 & (t3 == 1 ? 1 : 0)) != 0 ? 0x20 : 0)) | ((t7 & (x29 == 1 ? 1 : 0)) != 0 ? 0x40 : 0)) | ((t8 & (t1 == 1 ? 1 : 0)) != 0 ? 0x80 : 0)) | ((t9 & (0 == 1 ? 1 : 0)) != 0 ? 0x100 : 0)) | ((t10 & (0 == 1 ? 1 : 0)) != 0 ? 0x8000 : 0));
            L_210E1A8:
            il2cpp_helper_0xB0EBC8(x0);
            L_210E1AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210E1F8 Offset: 0x210E1F8
        public List<FactionNames.FactionSuffix> ReadSuffixes(TextAsset textAsset)
        {
            if ((*(0x3B0BCD0) & 1) != 0) {
                x19 = this;
                x20 = textAsset;
                x21 = &slot(typeof(System.Collections.Generic.List<FactionNames.FactionSuffix>));
                goto L_210E270;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionNames.FactionSuffix>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionNames.FactionSuffix>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionNames.FactionSuffix>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionNames.FactionSuffix>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionNames.FactionSuffix>.get_Value()));
            *(0x3B0BCD0) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<FactionNames.FactionSuffix>));
            L_210E270:
            local_a0 = 0;
            local_80 = f0;
            local_88 = f0;
            local_70 = f0;
            t1 = Pixelfactor.IP.IO.IOHelper.ReadAndSplitTextLines(textAsset);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_210E404;
            System.Collections.Generic.List<FactionNames.FactionSuffix>.ctor(x0, 0x32);
            if (t1 == 0) goto L_210E404;
            if (MEM64(t1 + 0x18) < 1) {
                x21 = x0;
                goto L_210E3E0;
            }
            x20 = t1;
            x21 = x0;
            x22 = 0;
            x23 = &slot(methodof(System.Nullable<FactionNames.FactionSuffix>.get_Value()));
            x24 = &slot(methodof(System.Collections.Generic.List<FactionNames.FactionSuffix>.Add()));
            x25 = (t1 + 0x20);
            x26 = 0x30;
            x8 = (MEM64(t1 + 0x18) & 0xffffffff);
            L_210E2E8:
            if (x22 == 0) goto L_210E3D0;
            if (x22 >= x8) goto L_210E400;
            t2 = Pixelfactor.IP.Engine.Factions.FactionNaming.FactionNamesImporter.ReadFactionSuffix(this, MEM64(x25[x22]), x22);
            local_70 = local_30;
            local_78 = local_38;
            local_90 = local_50;
            local_a0 = local_60;
            if (local_30 == 0) {
                x0 = t2;
                goto L_210E3D0;
            }
            t3 = System.Nullable<FactionNames.FactionSuffix>.get_Value((sp + 0x70));
            local_10 = local_40;
            local_18 = local_48;
            local_0 = local_30;
            local_b0 = local_30;
            local_b8 = local_40;
            local_d0 = local_48;
            MEM32(x21 + 0x1C) = (MEM32(x21 + 0x1C) + 1);
            if (MEM64(x21 + 0x10) == 0) {
                x0 = t3;
                goto L_210E404;
            }
            if (MEM64(x21 + 0x18) >= MEM32(MEM64(x21 + 0x10) + 0x18)) {
                x10 = MEM64(x24);
                goto L_210E3A8;
            }
            MEM32(x21 + 0x18) = (MEM64(x21 + 0x18) + 1);
            MEM64((MEM64(x21 + 0x10) + (MEM64(x21 + 0x18) * x26)) + 0x30) = local_c0;
            MEM64((MEM64(x21 + 0x10) + (MEM64(x21 + 0x18) * x26)) + 0x38) = local_c8;
            MEM64((MEM64(x21 + 0x10) + (MEM64(x21 + 0x18) * x26)) + 0x20) = local_30;
            IL2CPP_WRITE_BARRIER(((MEM64(x21 + 0x10) + (MEM64(x21 + 0x18) * x26)) + 0x28), 0);
            goto L_210E3D0;
            L_210E3A8:
            local_30 = local_30;
            local_38 = local_40;
            local_50 = local_48;
            System.Collections.Generic.List<FactionNames.FactionSuffix>.AddWithResize(x21, (sp + 0x30));
            L_210E3D0:
            if ((x22 + 1) < MEM32(x20 + 0x18)) {
                x22 = (x22 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_210E2E8;
            }
            L_210E3E0:
            return x21;
            L_210E400:
            il2cpp_helper_0xB0EBC8(x0);
            L_210E404:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210E408 Offset: 0x210E408
        private Nullable<FactionNames.FactionSuffix> ReadFactionSuffix(string line, int lineNumberForLogging)
        {
            if ((*(0x3B0BCD1) & 1) != 0) {
                x0 = this;
                x1 = line;
                x19 = x8;
                x2 = lineNumberForLogging;
                x20 = lineNumberForLogging;
                x21 = this;
                x22 = line;
                goto L_210E45C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(bool));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<FactionNames.FactionSuffix>..ctor()));
            *(0x3B0BCD1) = 1;
            x19 = x8;
            L_210E45C:
            local_fc = 0;
            local_f8 = 0;
            local_b8 = 0;
            local_70 = 0;
            local_90 = f0;
            local_98 = f0;
            local_80 = f0;
            local_50 = f0;
            local_58 = f0;
            local_40 = f0;
            if (line == 0) goto L_210E674;
            t1 = System.String.Split(line, 0x2c, 0);
            if (t1 == 0) {
                x0 = t1;
                goto L_210E678;
            }
            if (MEM32(t1 + 0x18) == 0) {
                x0 = t1;
                goto L_210E67C;
            }
            t2 = System.Int32.Parse(MEM64(t1 + 0x20));
            if (MEM32(t1 + 0x18) <= 1) {
                x0 = t2;
                goto L_210E680;
            }
            if (MEM64(t1 + 0x28) == 0) {
                x0 = MEM64(t1 + 0x28);
                goto L_210E684;
            }
            t3 = System.String.Trim(MEM64(t1 + 0x28));
            local_fc = 1;
            if (MEM32(t1 + 0x18) <= 3) {
                x0 = t3;
                goto L_210E688;
            }
            if (MEM32(typeof(bool) + 0xE0) != 0) {
                x22 = t1;
                x23 = t2;
                x24 = t3;
                x25 = MEM64(t1 + 0x38);
                goto L_210E508;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(bool));
            x22 = t1;
            x23 = t2;
            x24 = t3;
            x25 = MEM64(t1 + 0x38);
            L_210E508:
            t4 = System.Boolean.TryParse(x25, (sp + 0xfc));
            if ((t4 & 1) != 0) {
                x0 = t4;
                goto L_210E524;
            }
            local_fc = 1;
            x0 = t4;
            L_210E524:
            local_f8 = 0;
            if (MEM32(x22 + 0x18) <= 4) goto L_210E68C;
            t5 = System.Single.TryParse(MEM64(x22 + 0x40), (sp + 0xf8));
            local_bc = 0;
            if (MEM32(x22 + 0x18) <= 5) {
                x0 = t5;
                goto L_210E690;
            }
            t6 = System.Single.TryParse(MEM64(x22 + 0x48), (sp + 0xbc));
            local_b8 = 0x3f800000;
            if (MEM32(x22 + 0x18) <= 6) {
                x0 = t6;
                goto L_210E694;
            }
            System.Single.TryParse(MEM64(x22 + 0x50), (sp + 0xb8));
            t7 = Pixelfactor.IP.Engine.Factions.FactionNaming.FactionNamesImporter.TryParseFactionFlags(this, x22, 7);
            local_80 = f0;
            local_88 = f0;
            local_a0 = f0;
            local_80 = x23;
            local_88 = x24;
            IL2CPP_WRITE_BARRIER(((sp + 0x80) | 8), x24);
            if (MEM32(x22 + 0x18) <= 2) goto L_210E698;
            local_90 = MEM64(x22 + 0x30);
            IL2CPP_WRITE_BARRIER(((sp + 0x80) + 0x10), MEM64(x22 + 0x30));
            local_98 = t7;
            local_9c = 0x3f800000;
            local_a4 = 0;
            local_a8 = 0;
            local_a0 = 1;
            local_10 = f0;
            local_18 = f0;
            local_0 = f0;
            local_c0 = x23;
            local_30 = 0;
            local_d0 = MEM64(x22 + 0x30);
            local_d8 = t7;
            System.Nullable<FactionNames.FactionSuffix>.ctor(sp, (sp + 0xc0));
            local_40 = f0;
            local_48 = local_8;
            local_60 = local_20;
            local_70 = 0;
            MEM64(x19 + 0x30) = 0;
            MEM64(x19 + 0x20) = local_20;
            MEM64(x19) = f0;
            f0 = local_8;
            L_210E654:
            MEM64(x19 + 0x10) = f0;
            return x0;
            L_210E674:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210E678:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210E67C:
            il2cpp_helper_0xB0EBC8(x0);
            L_210E680:
            il2cpp_helper_0xB0EBC8(x0);
            L_210E684:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_210E688:
            il2cpp_helper_0xB0EBC8(x0);
            L_210E68C:
            il2cpp_helper_0xB0EBC8(x0);
            L_210E690:
            il2cpp_helper_0xB0EBC8(x0);
            L_210E694:
            il2cpp_helper_0xB0EBC8(x0);
            L_210E698:
            il2cpp_helper_0xB0EBC8(x0);
            goto L_210E6E4;
            L_210E6E4:
            if (x1 != 1) {
                x21 = x0;
                goto L_210E7E4;
            }
            t8 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x21 = t8;
                goto L_210E7B8;
            }
            __cxa_end_catch(x0);
            local_0 = lineNumberForLogging;
            il2cpp_helper_0xB0E95C(typeof(int));
            il2cpp_helper_0xB0EA88(x0);
            il2cpp_helper_0xB0E95C("Could not read faction suffix at line {0}" /* string literal */);
            t9 = System.String.Format(x0, x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_210E7D8;
            System.Exception.ctor(x0, t9, MEM64(t8));
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = x0;
                goto L_210E798;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x20 = x0;
            L_210E798:
            UnityEngine.Debug.LogException(x20);
            MEM64(x19 + 0x30) = 0;
            MEM64(x19 + 0x20) = f0;
            MEM64(x19) = f0;
            goto L_210E654;
            L_210E7B8:
            t10 = __cxa_allocate_exception(8);
            MEM64(t10) = MEM64(x21);
            t11 = __cxa_throw(t10);
            x0 = t11;
            L_210E7D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            __cxa_end_catch(x0);
            x21 = x0;
            L_210E7E4:
            t12 = _Unwind_Resume(x21);
            il2cpp_helper_0x8B290C(t12);
        }

        // RVA: 0x210E1B0 Offset: 0x210E1B0
        private FactionType TryParseFactionTypeFlag(string text, FactionType existingFlags, FactionType newFlag)
        {
            local_c = 0;
            t1 = System.Int32.TryParse(text, (sp + 12));
            return (((t1 & (0 == 1 ? 1 : 0)) != 0 ? newFlag : 0) | existingFlags);
        }

        // RVA: 0x210E7F0 Offset: 0x210E7F0
        private bool TryParseBoolFromIntString(string text)
        {
            local_c = 0;
            t1 = System.Int32.TryParse(text, (sp + 12));
            return (t1 & (0 == 1 ? 1 : 0));
        }

        // RVA: 0x210E820 Offset: 0x210E820
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
