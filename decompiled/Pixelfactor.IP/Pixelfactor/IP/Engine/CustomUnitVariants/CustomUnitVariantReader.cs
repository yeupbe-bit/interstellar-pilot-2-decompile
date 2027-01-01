// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.CustomUnitVariants
// TypeDefIndex: 2124
// ============================================================================
namespace Pixelfactor.IP.Engine.CustomUnitVariants
{
    public class CustomUnitVariantReader
    {
        // ---- Methods ----

        // RVA: 0x211D27C Offset: 0x211D27C
        public CustomUnitVariant Read(BinaryReader reader)
        {
            if ((*(0x3B0BD5B) & 1) != 0) {
                x1 = reader;
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant));
                goto L_211D368;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantBayMod));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<CargoBayItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Any<CustomUnitVariantBayMod>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CustomUnitVariantBayMod, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoBayItem, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CustomUnitVariantBayMod>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CargoBayItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantReader.<>c__DisplayClass0_0.<Read>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantReader.<>c__DisplayClass0_0));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantReader.<>c__DisplayClass0_1.<Read>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantReader.<>c__DisplayClass0_1));
            *(0x3B0BD5B) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant));
            L_211D368:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_211D83C;
            Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariant.ctor(x0);
            if (reader == 0) goto L_211D83C;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x18) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t2);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = x0;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_211D3E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = x0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_211D3E0:
            if (*(0x3B067FB) != 0) {
                x28 = 0x3b06000;
                goto L_211D400;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x28 = 0x3b06000;
            L_211D400:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_211D414;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_211D414:
            t3 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadUnitClass(reader, MEM64(MEM64(x0 + 0xB8) + 0x10));
            MEM64(x20 + 0x20) = t3;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), t3);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t4 < 1) goto L_211D630;
            x22 = t4;
            x27 = &slot(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantReader.<>c__DisplayClass0_0));
            L_211D468:
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_211D83C;
            System.Object.ctor(x0);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t5;
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x23 = x0;
                x25 = t6;
                goto L_211D4C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x23 = x0;
            x25 = t6;
            L_211D4C4:
            if (MEM8(x28 + 0x7FB) != 0) goto L_211D4DC;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x28 + 0x7FB) = 1;
            L_211D4DC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_211D4F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_211D4F0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_211D83C;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.GetComponentClassById(MEM64(MEM64(x0 + 0xB8) + 0x10), x25);
            if (((x25 >> 31) & 1) != 0) {
                x24 = t7;
                goto L_211D53C;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x24 = t7;
                goto L_211D528;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x24 = t7;
            L_211D528:
            t8 = UnityEngine.Object.op_Equality(x24, 0);
            if ((t8 & 1) != 0) goto L_211D628;
            L_211D53C:
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_211D83C;
            System.Func<object, bool>.ctor(x0, x23, methodof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantReader.<>c__DisplayClass0_0.<Read>b__0()));
            t9 = System.Linq.Enumerable.Any<object>(MEM64(x20 + 0x28), x0);
            if ((t9 & 1) != 0) goto L_211D628;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantBayMod));
            if (x0 == 0) goto L_211D83C;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = x24;
            MEM32((x0 + 0x18) - 0x8) = MEM32(x23 + 0x10);
            IL2CPP_WRITE_BARRIER((x0 + 0x18), x24);
            if (MEM64(x20 + 0x28) == 0) goto L_211D83C;
            MEM32(MEM64(x20 + 0x28) + 0x1C) = (MEM32(MEM64(x20 + 0x28) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x28) + 0x10) == 0) goto L_211D83C;
            if (MEM64(MEM64(x20 + 0x28) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x28) + 0x10) + 0x18)) {
                x25 = MEM64(x20 + 0x28);
                x26 = x0;
                x9 = methodof(System.Collections.Generic.List<CustomUnitVariantBayMod>.Add());
                goto L_211D610;
            }
            MEM32(MEM64(x20 + 0x28) + 0x18) = (MEM64(MEM64(x20 + 0x28) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x28) + 0x10) + MEM64(MEM64(x20 + 0x28) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x28) + 0x10) + MEM64(MEM64(x20 + 0x28) + 0x18)) + 0x20), x0);
            goto L_211D628;
            L_211D610:
            System.Collections.Generic.List<object>.AddWithResize(x25, x26);
            L_211D628:
            if (MEM64(MEM64(x20 + 0x28) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x28) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_211D468;
            }
            L_211D630:
            t10 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t10 < 1) goto L_211D81C;
            x22 = t10;
            L_211D658:
            il2cpp_helper_0xB0EBB0(local_b0);
            if (x0 == 0) goto L_211D83C;
            System.Object.ctor(x0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x23 = x0;
                goto L_211D680;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x23 = x0;
            L_211D680:
            if (MEM8(x28 + 0x7FB) != 0) goto L_211D698;
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x28 + 0x7FB) = 1;
            L_211D698:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_211D6AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_211D6AC:
            t11 = Pixelfactor.IP.Engine.SaveGame.BinaryReaderExtensions.ReadCargoClassFromId(reader, MEM64(MEM64(x0 + 0xB8) + 0x10));
            MEM64(x23 + 0x10) = t11;
            IL2CPP_WRITE_BARRIER((x23 + 0x10), t11);
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x24 = (x23 + 0x10);
                x25 = t12;
                x26 = MEM64((x23 + 0x10));
                goto L_211D70C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x24 = (x23 + 0x10);
            x25 = t12;
            x26 = MEM64((x23 + 0x10));
            L_211D70C:
            t13 = UnityEngine.Object.op_Inequality(x26, 0);
            if ((t13 & 1) == 0) goto L_211D814;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<CargoBayItem, bool>));
            if (x0 == 0) goto L_211D83C;
            System.Func<object, bool>.ctor(x0, x23, methodof(Pixelfactor.IP.Engine.CustomUnitVariants.CustomUnitVariantReader.<>c__DisplayClass0_1.<Read>b__1()));
            t14 = System.Linq.Enumerable.Any<object>(MEM64(x20 + 0x30), x0);
            if ((t14 & 1) != 0) goto L_211D814;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.CargoBayItem));
            if (x0 == 0) goto L_211D83C;
            Pixelfactor.IP.Engine.CargoBayItem.ctor(x0);
            MEM64(x0 + 0x10) = MEM64(x24);
            IL2CPP_WRITE_BARRIER((x0 + 0x10), MEM64(x24));
            MEM32((x0 + 0x10) + 0x8) = x25;
            if (MEM64(x20 + 0x30) == 0) goto L_211D83C;
            MEM32(MEM64(x20 + 0x30) + 0x1C) = (MEM32(MEM64(x20 + 0x30) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x30) + 0x10) == 0) goto L_211D83C;
            if (MEM64(MEM64(x20 + 0x30) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x30) + 0x10) + 0x18)) {
                x23 = MEM64(x20 + 0x30);
                x26 = x0;
                x9 = methodof(System.Collections.Generic.List<CargoBayItem>.Add());
                goto L_211D7FC;
            }
            MEM32(MEM64(x20 + 0x30) + 0x18) = (MEM64(MEM64(x20 + 0x30) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x30) + 0x10) + MEM64(MEM64(x20 + 0x30) + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x30) + 0x10) + MEM64(MEM64(x20 + 0x30) + 0x18)) + 0x20), x0);
            goto L_211D814;
            L_211D7FC:
            System.Collections.Generic.List<object>.AddWithResize(x23, x26);
            L_211D814:
            if (MEM64(MEM64(x20 + 0x30) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x30) + 0x10) + 0x18)) {
                x22 = (x22 - 1);
                goto L_211D658;
            }
            L_211D81C:
            return x20;
            L_211D83C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211D274 Offset: 0x211D274
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
