// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.CustomUnitVariants
// TypeDefIndex: 2121
// ============================================================================
namespace Pixelfactor.IP.Engine.CustomUnitVariants
{
    public static class CustomUnitVariantIO
    {
        // ---- Fields ----
        public static string LegacyExtension; // 0x0
        public static string Extension; // 0x8
        private const string shipSavePath = "CustomUnitVariants";
        private const string stationSavePath = "CustomStationVariants";

        // ---- Methods ----

        // RVA: 0x211BCAC Offset: 0x211BCAC
        public static string PrepareVariantForExport(string fileName, CustomVariantType variantType)
        {
            if ((*(0x3B0BD43) & 1) != 0) {
                x1 = variantType;
                x19 = fileName;
                x20 = variantType;
                x22 = &slot(typeof(System.IO.Path));
                goto L_211BD04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.Path));
            IL2CPP_RUNTIME_CLASS_INIT("." /* string literal */);
            *(0x3B0BD43) = 1;
            x22 = &slot(typeof(System.IO.Path));
            L_211BD04:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                goto L_211BD1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_211BD1C:
            t1 = System.IO.Path.GetExtension(fileName);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t1;
                x24 = &slot("." /* string literal */);
                x8 = MEM64(x23);
                goto L_211BD4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t1;
            x24 = &slot("." /* string literal */);
            x8 = MEM64(x23);
            L_211BD4C:
            t2 = System.String.Concat(MEM64(x24), MEM64(MEM64(x8 + 0xB8)));
            t3 = System.String.op_Equality(x21, t2);
            if ((t3 & 1) == 0) goto L_211BE58;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_211BD84;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_211BD84:
            t4 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.GetFullPath(fileName, variantType);
            t5 = System.String.Concat(MEM64(x24), MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t4;
                x22 = t5;
                goto L_211BDC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t4;
            x22 = t5;
            L_211BDC8:
            t6 = System.IO.Path.ChangeExtension(fileName, x22);
            t7 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.GetFullPath(t6, variantType);
            System.IO.File.Move(x21, t7);
            x22 = t6;
            goto L_211BE5C;
            L_211BE58:
            x22 = fileName;
            L_211BE5C:
            return fileName;
        }

        // RVA: 0x211BF44 Offset: 0x211BF44
        public static IEnumerable<CustomUnitVariant> LoadCustomVariants(CustomVariantType variantType, bool ignoreInvalid = True)
        {
            if ((*(0x3B0BD44) & 1) != 0) {
                x1 = ignoreInvalid;
                x19 = ignoreInvalid;
                x20 = variantType;
                goto L_211BF74;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            *(0x3B0BD44) = 1;
            L_211BF74:
            if (variantType == 1) {
                x8 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                goto L_211BFA8;
            }
            if (variantType != 0) goto L_211BFC8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO);
                goto L_211BF98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_211BF98:
            return Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.LoadCustomVariantShips((ignoreInvalid & 1)); // tail call
            L_211BFA8:
            if (MEM32(MEM64(x8) + 0xE0) != 0) {
                x0 = MEM64(x8);
                goto L_211BFB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x8));
            L_211BFB8:
            return Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.LoadCustomVariantStations((ignoreInvalid & 1)); // tail call
            L_211BFC8:
            il2cpp_helper_0xB0E95C(typeof(System.NotImplementedException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Unknown custom variant type" /* string literal */);
            System.NotImplementedException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.LoadCustomVariants()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x211C014 Offset: 0x211C014
        public static IEnumerable<CustomUnitVariant> LoadCustomVariantShips(bool ignoreInvalid = True)
        {
            if ((*(0x3B0BD45) & 1) != 0) {
                x19 = ignoreInvalid;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                goto L_211C0A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<ManageUnitVariantItemWrapper, CustomUnitVariant>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<CustomUnitVariant>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ManageUnitVariantItemWrapper, CustomUnitVariant>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CustomUnitVariant, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.<>c.<LoadCustomVariantShips>b__6_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.<>c.<LoadCustomVariantShips>b__6_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.<>c));
            *(0x3B0BD45) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_211C0A0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.<>c));
                goto L_211C0B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.<>c));
            L_211C0B8:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.LoadCustomVariantsWithFileName(0);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t1;
                x8 = MEM64(x23);
                goto L_211C0DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t1;
            x8 = MEM64(x23);
            L_211C0DC:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_211C148;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ManageUnitVariantItemWrapper, CustomUnitVariant>));
                goto L_211C104;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<ManageUnitVariantItemWrapper, CustomUnitVariant>));
            x8 = MEM64(x23);
            L_211C104:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_211C21C;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.<>c.<LoadCustomVariantShips>b__6_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_211C148:
            t2 = System.Linq.Enumerable.Select<object, object>(x20, x21);
            if ((ignoreInvalid & 1) == 0) {
                x20 = t2;
                goto L_211C208;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x20 = t2;
                goto L_211C17C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x20 = t2;
            L_211C17C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_211C1E4;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = &slot(typeof(System.Func<CustomUnitVariant, bool>));
                goto L_211C1A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x19 = &slot(typeof(System.Func<CustomUnitVariant, bool>));
            L_211C1A0:
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_211C21C;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.<>c.<LoadCustomVariantShips>b__6_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x10), x0);
            x19 = x0;
            L_211C1E4:
            return System.Linq.Enumerable.Where<object>(x20, x19); // tail call
            L_211C208:
            return x20;
            L_211C21C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211C220 Offset: 0x211C220
        public static IEnumerable<CustomUnitVariant> LoadCustomVariantStations(bool ignoreInvalid = True)
        {
            if ((*(0x3B0BD46) & 1) != 0) {
                x19 = ignoreInvalid;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                goto L_211C2AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<ManageUnitVariantItemWrapper, CustomUnitVariant>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<CustomUnitVariant>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ManageUnitVariantItemWrapper, CustomUnitVariant>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CustomUnitVariant, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.<>c.<LoadCustomVariantStations>b__7_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.<>c.<LoadCustomVariantStations>b__7_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.<>c));
            *(0x3B0BD46) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_211C2AC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.<>c));
                goto L_211C2C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.<>c));
            L_211C2C4:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.LoadCustomVariantsWithFileName(1);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t1;
                x8 = MEM64(x23);
                goto L_211C2E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t1;
            x8 = MEM64(x23);
            L_211C2E8:
            if (MEM64(MEM64(x8 + 0xB8) + 0x18) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x18);
                goto L_211C354;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<ManageUnitVariantItemWrapper, CustomUnitVariant>));
                goto L_211C310;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<ManageUnitVariantItemWrapper, CustomUnitVariant>));
            x8 = MEM64(x23);
            L_211C310:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_211C428;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.<>c.<LoadCustomVariantStations>b__7_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x18), x0);
            x21 = x0;
            L_211C354:
            t2 = System.Linq.Enumerable.Select<object, object>(x20, x21);
            if ((ignoreInvalid & 1) == 0) {
                x20 = t2;
                goto L_211C414;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x20 = t2;
                goto L_211C388;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            x20 = t2;
            L_211C388:
            if (MEM64(MEM64(x0 + 0xB8) + 0x20) != 0) {
                x19 = MEM64(MEM64(x0 + 0xB8) + 0x20);
                goto L_211C3F0;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = &slot(typeof(System.Func<CustomUnitVariant, bool>));
                goto L_211C3AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x19 = &slot(typeof(System.Func<CustomUnitVariant, bool>));
            L_211C3AC:
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_211C428;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.<>c.<LoadCustomVariantStations>b__7_1()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x20), x0);
            x19 = x0;
            L_211C3F0:
            return System.Linq.Enumerable.Where<object>(x20, x19); // tail call
            L_211C414:
            return x20;
            L_211C428:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211C504 Offset: 0x211C504
        public static void DeleteCustomVariants(IEnumerable<string> fileNamesWithoutDirectory, CustomVariantType variantType)
        {
            if ((*(0x3B0BD47) & 1) != 0) {
                x1 = variantType;
                x19 = fileNamesWithoutDirectory;
                x20 = variantType;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                goto L_211C584;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.Path));
            *(0x3B0BD47) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_211C584:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_211C594;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_211C594:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.GetSaveDirectory(variantType);
            if (fileNamesWithoutDirectory == 0) {
                x0 = t1;
                goto L_211C7A0;
            }
            if (MEM16(MEM64(fileNamesWithoutDirectory) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<string>);
                x20 = t1;
                goto L_211C5DC;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<string>);
            x10 = (MEM64(MEM64(fileNamesWithoutDirectory) + 0xB0) + 8);
            x20 = t1;
            x8 = MEM64(fileNamesWithoutDirectory);
            x9 = MEM16(MEM64(fileNamesWithoutDirectory) + 0x12A);
            L_211C5C4:
            if (MEM64(x10 - 0x8) == x1) goto L_211C5EC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_211C5C4;
            }
            L_211C5DC:
            il2cpp_helper_0xB00148(fileNamesWithoutDirectory);
            goto L_211C5F8;
            L_211C5EC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_211C5F8:
            t2 = INDIRECT_CALL(MEM64(x0))(fileNamesWithoutDirectory, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x22 = &slot(typeof(System.IDisposable));
                goto L_211C7A4;
            }
            x0 = t2;
            x19 = t2;
            x22 = &slot(typeof(System.IDisposable));
            x23 = &slot(typeof(System.Collections.IEnumerator));
            x24 = &slot(typeof(System.Collections.Generic.IEnumerator<string>));
            x25 = &slot(typeof(System.IO.Path));
            L_211C62C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_211C65C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_211C644:
            if (MEM64(x10 - 0x8) == x1) goto L_211C66C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_211C644;
            }
            L_211C65C:
            il2cpp_helper_0xB00148(x19);
            goto L_211C678;
            L_211C66C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_211C678:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_211C724;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_211C6B8;
            }
            x0 = t3;
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_211C6A0:
            if (MEM64(x10 - 0x8) == x1) goto L_211C6C8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_211C6A0;
            }
            L_211C6B8:
            il2cpp_helper_0xB00148(x19);
            goto L_211C6D4;
            L_211C6C8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_211C6D4:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t4;
                goto L_211C6F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t4;
            L_211C6F4:
            t5 = System.IO.Path.Combine(x20, x21);
            t6 = System.IO.File.Exists(t5);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_211C62C;
            }
            System.IO.File.Delete(t5);
            goto L_211C62C;
            L_211C724:
            x20 = 0;
            L_211C728:
            if (x19 == 0) goto L_211C784;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_211C75C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_211C744:
            if (MEM64(x10 - 0x8) == x1) goto L_211C76C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_211C744;
            }
            L_211C75C:
            il2cpp_helper_0xB00148(x19);
            goto L_211C778;
            L_211C76C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_211C778:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_211C784:
            if (x20 != 0) goto L_211C7A8;
            return;
            L_211C7A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211C7A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211C7A8:
            il2cpp_helper_0xAF5570(x20);
            goto L_211C7C8;
            L_211C7C8:
            if (x1 != 1) goto L_211C7E0;
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            x0 = t9;
            x20 = MEM64(t8);
            goto L_211C728;
            L_211C7E0:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_211C844;
            }
            x20 = 0;
            L_211C7EC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_211C81C;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_211C804:
            if (MEM64(x10 - 0x8) == x1) goto L_211C82C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_211C804;
            }
            L_211C81C:
            il2cpp_helper_0xB00148(x19);
            goto L_211C838;
            L_211C82C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_211C838:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_211C844:
            if (x20 != 0) goto L_211C850;
            _Unwind_Resume(x0);
            L_211C850:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_211C7EC;
            goto L_211C844;
        }

        // RVA: 0x211BEA8 Offset: 0x211BEA8
        public static string GetFullPath(string fileNameWithoutDirectory, CustomVariantType variantType)
        {
            if ((*(0x3B0BD48) & 1) != 0) {
                x1 = variantType;
                x19 = fileNameWithoutDirectory;
                x20 = variantType;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                goto L_211BEF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.Path));
            *(0x3B0BD48) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_211BEF0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot(typeof(System.IO.Path));
                goto L_211BF08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot(typeof(System.IO.Path));
            L_211BF08:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.GetSaveDirectory(variantType);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_211BF28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_211BF28:
            return System.IO.Path.Combine(x20, fileNameWithoutDirectory); // tail call
        }

        // RVA: 0x211C92C Offset: 0x211C92C
        public static bool DeleteCustomVariant(string fileNameWithoutDirectory, CustomVariantType variantType)
        {
            if ((*(0x3B0BD49) & 1) != 0) {
                x1 = variantType;
                x19 = fileNameWithoutDirectory;
                x20 = variantType;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                goto L_211C974;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.Path));
            *(0x3B0BD49) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_211C974:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot(typeof(System.IO.Path));
                goto L_211C98C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot(typeof(System.IO.Path));
            L_211C98C:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.GetSaveDirectory(variantType);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_211C9AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_211C9AC:
            t2 = System.IO.Path.Combine(x20, fileNameWithoutDirectory);
            t3 = System.IO.File.Exists(t2);
            if ((t3 & 1) == 0) goto L_211C9E0;
            System.IO.File.Delete(t2);
            x0 = 1;
            goto L_211C9E4;
            L_211C9E0:
            x0 = 0;
            L_211C9E4:
            return x0;
        }

        // RVA: 0x211C42C Offset: 0x211C42C
        public static IEnumerable<ManageUnitVariantItemWrapper> LoadCustomVariantsWithFileName(CustomVariantType variantType)
        {
            if ((*(0x3B0BD4A) & 1) != 0) {
                x19 = variantType;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                goto L_211C478;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ManageUnitVariantItemWrapper>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ManageUnitVariantItemWrapper>));
            *(0x3B0BD4A) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_211C478:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<ManageUnitVariantItemWrapper>));
                goto L_211C490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = &slot(typeof(System.Collections.Generic.List<ManageUnitVariantItemWrapper>));
            L_211C490:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.GetSaveDirectory(variantType);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_211C500;
            System.Collections.Generic.List<object>.ctor(x0);
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.LoadAndAddVariants(t1, x0, MEM64(MEM64(MEM64(x21) + 0xB8) + 0x8));
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.LoadAndAddVariants(t1, x0, MEM64(MEM64(MEM64(x21) + 0xB8)));
            return x0;
            L_211C500:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211C9F4 Offset: 0x211C9F4
        private static void LoadAndAddVariants(string saveDir, List<ManageUnitVariantItemWrapper> list, string extension)
        {
            if ((*(0x3B0BD4B) & 1) != 0) {
                x19 = list;
                x2 = extension;
                x20 = saveDir;
                x21 = extension;
                goto L_211CA68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ManageUnitVariantItemWrapper>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantItemWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.Path));
            IL2CPP_RUNTIME_CLASS_INIT("*." /* string literal */);
            *(0x3B0BD4B) = 1;
            L_211CA68:
            t1 = System.IO.Directory.Exists(saveDir);
            if ((t1 & 1) == 0) goto L_211CC98;
            t2 = System.String.Concat("*." /* string literal */, extension);
            t3 = System.IO.Directory.GetFiles(saveDir, t2);
            if (t3 == 0) {
                x0 = t3;
                goto L_211CCB8;
            }
            if (MEM64(t3 + 0x18) < 1) goto L_211CC98;
            x0 = t3;
            x20 = t3;
            x21 = &slot(typeof(System.IO.Path));
            x22 = &slot(methodof(System.Collections.Generic.List<ManageUnitVariantItemWrapper>.Add()));
            x23 = (t3 + 0x20);
            x27 = 0;
            x28 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            x8 = (MEM64(t3 + 0x18) & 0xffffffff);
            L_211CAE0:
            if (x27 >= x8) goto L_211CCB4;
            if (MEM32(MEM64(x28) + 0xE0) != 0) {
                x25 = MEM64(x23[x27]);
                goto L_211CAFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x28));
            x25 = MEM64(x23[x27]);
            L_211CAFC:
            t4 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.LoadCustomVariant(x25);
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) {
                x24 = x0;
                goto L_211CBD4;
            }
            Pixelfactor.IP.UI.Screens.CreateUnitVariant.ManageUnitVariantItemWrapper.ctor(x0);
            MEM64(x0 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t4);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x24 = x0;
                goto L_211CB44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x24 = x0;
            L_211CB44:
            t5 = System.IO.Path.GetFileName(x25);
            MEM64(x24 + 0x18) = t5;
            IL2CPP_WRITE_BARRIER((x24 + 0x18), t5);
            if (list == 0) goto L_211CBDC;
            MEM32(list + 0x1C) = (MEM32(list + 0x1C) + 1);
            if (MEM64(list + 0x10) == 0) goto L_211CBE4;
            if (MEM64(list + 0x18) >= MEM32(MEM64(list + 0x10) + 0x18)) {
                x9 = MEM64(x22);
                goto L_211CBA8;
            }
            MEM32(list + 0x18) = (MEM64(list + 0x18) + 1);
            MEM64((MEM64(list + 0x10) + MEM64(list + 0x18)) + 0x20) = x24;
            IL2CPP_WRITE_BARRIER(((MEM64(list + 0x10) + MEM64(list + 0x18)) + 0x20), x24);
            goto L_211CBC0;
            L_211CBA8:
            System.Collections.Generic.List<object>.AddWithResize(list, x24);
            L_211CBC0:
            if ((x27 + 1) < MEM32(x20 + 0x18)) {
                x27 = (x27 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_211CAE0;
            }
            goto L_211CC98;
            L_211CBD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_211CCB8;
            L_211CBDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_211CCB8;
            L_211CBE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_211CCB8;
            L_211CC98:
            return;
            L_211CCB4:
            il2cpp_helper_0xB0EBC8(x0);
            L_211CCB8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            t6 = __cxa_allocate_exception(8);
            MEM64(t6) = MEM64(x24);
            t7 = __cxa_throw(t6);
            L_211CCE0:
            __cxa_end_catch(x0);
            t8 = _Unwind_Resume(x0);
            il2cpp_helper_0x8B290C(t8);
        }

        // RVA: 0x211CECC Offset: 0x211CECC
        public static bool TryLoadValidCustomVariantOrError(string filePath, IEnumerable<CustomUnitVariant> existingVariants, out CustomUnitVariant customUnitVariant)
        {
            if ((*(0x3B0BD4C) & 1) != 0) {
                x2 = customUnitVariant;
                x20 = customUnitVariant;
                x21 = filePath;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                goto L_211CF64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<CustomUnitVariant>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CustomUnitVariant, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.<>c__DisplayClass13_0.<TryLoadValidCustomVariantOrError>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.<>c__DisplayClass13_0));
            IL2CPP_RUNTIME_CLASS_INIT("The loaded unit variant could not be validated" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("A custom unit variant already exists with the same name (" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(")" /* string literal */);
            *(0x3B0BD4C) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_211CF64:
            MEM64(customUnitVariant) = 0;
            IL2CPP_WRITE_BARRIER(customUnitVariant, 0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.UI.UIController));
                x24 = 0x3b06000;
                goto L_211CF90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x23 = &slot(typeof(Pixelfactor.IP.UI.UIController));
            x24 = 0x3b06000;
            L_211CF90:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.LoadCustomVariant(filePath);
            MEM64(customUnitVariant) = t1;
            IL2CPP_WRITE_BARRIER(customUnitVariant, t1);
            if (MEM64(customUnitVariant) == 0) goto L_211D120;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.<>c__DisplayClass13_0));
            if (x0 == 0) goto L_211D140;
            System.Object.ctor(x0);
            if (MEM64(customUnitVariant) == 0) {
                x0 = MEM64(customUnitVariant);
                goto L_211D144;
            }
            t2 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.IsValid(MEM64(customUnitVariant));
            if ((t2 & 1) == 0) goto L_211D0CC;
            MEM64(x0 + 0x10) = MEM64(customUnitVariant);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(customUnitVariant));
            il2cpp_helper_0x212F1A0(x0); // tail call
            return x0;
            L_211D0CC:
            if (MEM8(x24 + 0x7FC) != 0) goto L_211D0E8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x24 + 0x7FC) = 1;
            L_211D0E8:
            if (MEM64(MEM64(MEM64(x23) + 0xB8)) == 0) {
                x0 = MEM64(MEM64(MEM64(x23) + 0xB8));
                goto L_211D148;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(MEM64(x23) + 0xB8)), "The loaded unit variant could not be validated" /* string literal */, 1, 0, 1, 0, 0x202);
            L_211D120:
            return 0;
            L_211D140:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211D144:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211D148:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            IL2CPP_THROW_NULL_REFERENCE(x0);
            IL2CPP_THROW_NULL_REFERENCE(x0);
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_211D188;
            L_211D188:
            if (x1 != 1) {
                x19 = x0;
                goto L_211D260;
            }
            t3 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t3;
                goto L_211D234;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x19 = MEM64(t3);
                goto L_211D1DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x19 = MEM64(t3);
            L_211D1DC:
            UnityEngine.Debug.LogException(x19);
            if (MEM8(x24 + 0x7FC) != 0) goto L_211D204;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            MEM8(x24 + 0x7FC) = 1;
            L_211D204:
            if (MEM64(MEM64(MEM64(x23) + 0xB8)) == 0) goto L_211D254;
            il2cpp_helper_0xB0E95C("An error occured while attempting to load the file. Please ensure that a valid unit variant file is being loaded." /* string literal */);
            Pixelfactor.IP.UI.UIController.ShowError(MEM64(MEM64(MEM64(x23) + 0xB8)), x0);
            goto L_211D120;
            L_211D234:
            t4 = __cxa_allocate_exception(8);
            MEM64(t4) = MEM64(x19);
            t5 = __cxa_throw(t4);
            x0 = t5;
            L_211D254:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            __cxa_end_catch(x0);
            x19 = x0;
            L_211D260:
            t6 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t6);
        }

        // RVA: 0x211CCF4 Offset: 0x211CCF4
        public static CustomUnitVariant LoadCustomVariant(string filePath)
        {
            if ((*(0x3B0BD4D) & 1) != 0) {
                x19 = filePath;
                x20 = &slot(typeof(System.IO.BinaryReader));
                goto L_211CD44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.BinaryReader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantReader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            *(0x3B0BD4D) = 1;
            x20 = &slot(typeof(System.IO.BinaryReader));
            L_211CD44:
            t1 = System.IO.File.OpenRead(filePath);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) {
                x20 = t1;
                goto L_211CE18;
            }
            System.IO.BinaryReader.ctor(x0, t1);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantReader));
            if (x0 == 0) {
                x19 = x0;
                x20 = t1;
                x22 = &slot(typeof(System.IDisposable));
                goto L_211CE1C;
            }
            System.Object.ctor(x0);
            t2 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantReader.Read(x0, x0);
            x0 = t2;
            x19 = x0;
            x20 = 0;
            x21 = t2;
            x22 = &slot(typeof(System.IDisposable));
            L_211CDA8:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_211CDD8;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_211CDC0:
            if (MEM64(x10 - 0x8) == x1) goto L_211CDE8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_211CDC0;
            }
            L_211CDD8:
            il2cpp_helper_0xB00148(x19);
            goto L_211CDF4;
            L_211CDE8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_211CDF4:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 != 0) goto L_211CE20;
            return x21;
            L_211CE18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211CE1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211CE20:
            il2cpp_helper_0xAF5570(x20);
            L_211CE2C:
            if (x1 != 1) {
                x21 = x0;
                goto L_211CE50;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            x0 = t5;
            x20 = MEM64(t4);
            x21 = 0;
            goto L_211CDA8;
            L_211CE50:
            x20 = 0;
            L_211CE54:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_211CE84;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_211CE6C:
            if (MEM64(x10 - 0x8) == x1) goto L_211CE94;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_211CE6C;
            }
            L_211CE84:
            il2cpp_helper_0xB00148(x19);
            goto L_211CEA0;
            L_211CE94:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_211CEA0:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 != 0) goto L_211CEB8;
            _Unwind_Resume(x21);
            L_211CEB8:
            il2cpp_helper_0xAF5570(x20);
            x21 = x0;
            goto L_211CE54;
        }

        // RVA: 0x211D840 Offset: 0x211D840
        public static string GetCustomVariantSavePath(CustomUnitVariant customUnitVariant, CustomVariantType variantType)
        {
            if ((*(0x3B0BD4E) & 1) != 0) {
                x0 = customUnitVariant;
                x1 = variantType;
                x19 = variantType;
                x20 = customUnitVariant;
                goto L_211D870;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            *(0x3B0BD4E) = 1;
            L_211D870:
            if (customUnitVariant == 0) goto L_211D8C0;
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.get_FullName(customUnitVariant);
            if (MEM32(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO) + 0xE0) != 0) {
                x20 = t1;
                x8 = typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO);
                goto L_211D8A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            x20 = t1;
            x8 = typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO);
            L_211D8A0:
            return Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.GetSavePath(variantType, x20, MEM64(MEM64(x8 + 0xB8) + 0x8), 0); // tail call
            L_211D8C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211DA64 Offset: 0x211DA64
        public static bool CustomUnitVariantSaveFileExists(CustomUnitVariant customUnitVariant, CustomVariantType variantType)
        {
            if ((*(0x3B0BD4F) & 1) != 0) {
                x1 = variantType;
                x19 = variantType;
                x20 = customUnitVariant;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                goto L_211DAA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            *(0x3B0BD4F) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_211DAA0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_211DAB0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_211DAB0:
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.GetCustomVariantSavePath(customUnitVariant, variantType);
            return System.IO.File.Exists(x0); // tail call
        }

        // RVA: 0x211DAD0 Offset: 0x211DAD0
        public static void SaveCustomVariant(CustomUnitVariant customUnitVariant, CustomVariantType variantType)
        {
            if ((*(0x3B0BD50) & 1) != 0) {
                x0 = customUnitVariant;
                x1 = variantType;
                x19 = customUnitVariant;
                x20 = variantType;
                goto L_211DB04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            *(0x3B0BD50) = 1;
            L_211DB04:
            if (customUnitVariant == 0) goto L_211DB8C;
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.get_FullName(customUnitVariant);
            if (MEM32(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO) + 0xE0) != 0) {
                x21 = t1;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                goto L_211DB30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            x21 = t1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_211DB30:
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.TryCreateSaveDirectoryIfRequired(variantType);
            t2 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.GetSavePath(variantType, x21, 0);
            t3 = System.IO.File.Exists(t2);
            if ((t3 & 1) == 0) {
                x20 = t2;
                goto L_211DB64;
            }
            System.IO.File.Delete(t2);
            x20 = t2;
            L_211DB64:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_211DB74;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_211DB74:
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.SaveCustomVariantInternal(customUnitVariant, x20); // tail call
            return;
            L_211DB8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211DB90 Offset: 0x211DB90
        public static bool TryCreateSaveDirectoryIfRequired(CustomVariantType variantType)
        {
            if ((*(0x3B0BD51) & 1) != 0) {
                x19 = variantType;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                goto L_211DBC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            *(0x3B0BD51) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_211DBC4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_211DBD4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_211DBD4:
            t1 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.GetSaveDirectory(variantType);
            t2 = System.IO.Directory.Exists(t1);
            if ((t2 & 1) != 0) goto L_211DBF8;
            System.IO.Directory.CreateDirectory(t1);
            L_211DBF8:
            return 1;
        }

        // RVA: 0x211DD28 Offset: 0x211DD28
        private static void SaveCustomVariantInternal(CustomUnitVariant customUnitVariant, string savePath)
        {
            if ((*(0x3B0BD52) & 1) != 0) {
                x19 = savePath;
                x20 = customUnitVariant;
                x21 = &slot(typeof(System.IO.BinaryWriter));
                x22 = 0x3b0b000;
                goto L_211DD7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.BinaryWriter));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantWriter));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            *(0x3B0BD52) = 1;
            x21 = &slot(typeof(System.IO.BinaryWriter));
            x22 = 0x3b0b000;
            L_211DD7C:
            t1 = System.IO.File.OpenWrite(savePath);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_211DE4C;
            System.IO.BinaryWriter.ctor(x0, t1);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantWriter));
            if (x0 == 0) {
                x19 = x0;
                x22 = &slot(typeof(System.IDisposable));
                goto L_211DE50;
            }
            System.Object.ctor(x0);
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantWriter.Write(x0, customUnitVariant, x0);
            x19 = x0;
            x20 = 0;
            x22 = &slot(typeof(System.IDisposable));
            L_211DDE0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_211DE10;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_211DDF8:
            if (MEM64(x10 - 0x8) == x1) goto L_211DE20;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_211DDF8;
            }
            L_211DE10:
            il2cpp_helper_0xB00148(x19);
            goto L_211DE2C;
            L_211DE20:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_211DE2C:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 != 0) goto L_211DE54;
            return;
            L_211DE4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211DE50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_211DE54:
            il2cpp_helper_0xAF5570(x20);
            L_211DE60:
            if (x1 != 1) {
                x21 = x0;
                goto L_211DE80;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            x0 = t4;
            x20 = MEM64(t3);
            goto L_211DDE0;
            L_211DE80:
            x20 = 0;
            L_211DE84:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_211DEB4;
            }
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_211DE9C:
            if (MEM64(x10 - 0x8) == x1) goto L_211DEC4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_211DE9C;
            }
            L_211DEB4:
            il2cpp_helper_0xB00148(x19);
            goto L_211DED0;
            L_211DEC4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_211DED0:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x20 != 0) goto L_211DEE8;
            _Unwind_Resume(x21);
            L_211DEE8:
            il2cpp_helper_0xAF5570(x20);
            x21 = x0;
            goto L_211DE84;
        }

        // RVA: 0x211DCB0 Offset: 0x211DCB0
        public static string GetSavePath(CustomVariantType variantType, string saveFileName, bool ensureUnique)
        {
            if ((*(0x3B0BD53) & 1) != 0) {
                x1 = saveFileName;
                x19 = saveFileName;
                x2 = ensureUnique;
                x20 = ensureUnique;
                x21 = variantType;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                goto L_211DCF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            *(0x3B0BD53) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_211DCF0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_211DD04;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_211DD04:
            return Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.GetSavePath(variantType, saveFileName, MEM64(MEM64(x0 + 0xB8) + 0x8), (ensureUnique & 1)); // tail call
        }

        // RVA: 0x211D8C4 Offset: 0x211D8C4
        public static string GetSavePath(CustomVariantType variantType, string saveFileName, string extension, bool ensureUnique)
        {
            if ((*(0x3B0BD54) & 1) != 0) {
                x19 = extension;
                x20 = saveFileName;
                x21 = variantType;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                x23 = ensureUnique;
                x24 = &slot("." /* string literal */);
                goto L_211D948;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.Path));
            IL2CPP_RUNTIME_CLASS_INIT("{0}({1}).{2}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("." /* string literal */);
            *(0x3B0BD54) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            x24 = &slot("." /* string literal */);
            L_211D948:
            t1 = System.String.Concat(saveFileName, MEM64(x24), extension);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = t1;
                goto L_211D974;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = t1;
            L_211D974:
            t2 = Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.GetSaveDirectory(variantType);
            if ((ensureUnique & 1) == 0) {
                x21 = t2;
                x24 = &slot(typeof(System.IO.Path));
                goto L_211DA2C;
            }
            if (MEM32(typeof(System.IO.Path) + 0xE0) != 0) {
                x21 = t2;
                x24 = &slot(typeof(System.IO.Path));
                goto L_211D99C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.IO.Path));
            x21 = t2;
            x24 = &slot(typeof(System.IO.Path));
            L_211D99C:
            t3 = System.IO.Path.Combine(x21, x22);
            t4 = System.IO.File.Exists(t3);
            if ((t4 & 1) == 0) goto L_211DA2C;
            x23 = &slot(typeof(int));
            x25 = &slot("{0}({1}).{2}" /* string literal */);
            x26 = 1;
            L_211D9CC:
            local_c = x26;
            il2cpp_helper_0xB0EA88(MEM64(x23));
            t5 = System.String.Format(MEM64(x25), saveFileName, x0, extension);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t5;
                x26 = (x26 + 1);
                goto L_211DA10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t5;
            x26 = (x26 + 1);
            L_211DA10:
            t6 = System.IO.Path.Combine(x21, x22);
            t7 = System.IO.File.Exists(t6);
            if ((t7 & 1) != 0) goto L_211D9CC;
            L_211DA2C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_211DA3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_211DA3C:
            t8 = System.IO.Path.Combine(x21, x22);
            return t8;
        }

        // RVA: 0x211C868 Offset: 0x211C868
        public static string GetSaveDirectory(CustomVariantType customVariantType)
        {
            if ((*(0x3B0BD55) & 1) != 0) {
                x19 = customVariantType;
                goto L_211C894;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            *(0x3B0BD55) = 1;
            L_211C894:
            if (customVariantType == 0) {
                x8 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                goto L_211C8C4;
            }
            if (customVariantType != 1) goto L_211C8E0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO) + 0xE0) != 0) goto L_211C8B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            L_211C8B8:
            return Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.GetStationSaveDirectory(); // tail call
            L_211C8C4:
            if (MEM32(MEM64(x8) + 0xE0) != 0) goto L_211C8D4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x8));
            L_211C8D4:
            return Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.GetShipSaveDirectory(); // tail call
            L_211C8E0:
            il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("Unknown variant type" /* string literal */);
            System.NotSupportedException.ctor(x0, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO.GetSaveDirectory()));
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x211E140 Offset: 0x211E140
        public static string GetShipSaveDirectory()
        {
            if ((*(0x3B0BD56) & 1) != 0) {
                x19 = &slot(typeof(System.IO.Path));
                goto L_211E17C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.Path));
            IL2CPP_RUNTIME_CLASS_INIT("CustomUnitVariants" /* string literal */);
            *(0x3B0BD56) = 1;
            x19 = &slot(typeof(System.IO.Path));
            L_211E17C:
            t1 = UnityEngine.Application.get_persistentDataPath();
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = t1;
                x20 = &slot("CustomUnitVariants" /* string literal */);
                goto L_211E1A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = t1;
            x20 = &slot("CustomUnitVariants" /* string literal */);
            L_211E1A4:
            return System.IO.Path.Combine(x19, MEM64(x20)); // tail call
        }

        // RVA: 0x211E0C4 Offset: 0x211E0C4
        public static string GetStationSaveDirectory()
        {
            if ((*(0x3B0BD57) & 1) != 0) {
                x19 = &slot(typeof(System.IO.Path));
                goto L_211E100;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.Path));
            IL2CPP_RUNTIME_CLASS_INIT("CustomStationVariants" /* string literal */);
            *(0x3B0BD57) = 1;
            x19 = &slot(typeof(System.IO.Path));
            L_211E100:
            t1 = UnityEngine.Application.get_persistentDataPath();
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = t1;
                x20 = &slot("CustomStationVariants" /* string literal */);
                goto L_211E128;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = t1;
            x20 = &slot("CustomStationVariants" /* string literal */);
            L_211E128:
            return System.IO.Path.Combine(x19, MEM64(x20)); // tail call
        }

        // RVA: 0x211E1BC Offset: 0x211E1BC
        private static void .cctor()
        {
            if ((*(0x3B0BD58) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
                x20 = &slot("dat" /* string literal */);
                x21 = &slot("ipv" /* string literal */);
                goto L_211E218;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            IL2CPP_RUNTIME_CLASS_INIT("dat" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ipv" /* string literal */);
            *(0x3B0BD58) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantIO));
            x20 = &slot("dat" /* string literal */);
            x21 = &slot("ipv" /* string literal */);
            L_211E218:
            MEM64(MEM64(MEM64(x19) + 0xB8)) = MEM64(x21);
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x19) + 0xB8), MEM64(x21));
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x8) = MEM64(x20);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x8), MEM64(x20)); // tail call
            return;
        }
    }
}
