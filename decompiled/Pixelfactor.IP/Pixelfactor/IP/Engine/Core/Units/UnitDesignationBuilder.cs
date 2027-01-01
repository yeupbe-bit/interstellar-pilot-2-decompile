// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core.Units
// TypeDefIndex: 2189
// ============================================================================
namespace Pixelfactor.IP.Engine.Core.Units
{
    public static class UnitDesignationBuilder
    {
        // ---- Fields ----
        public static string chars; // 0x0
        public static string numerals; // 0x8
        private static StringBuilder stringBuilder; // 0x10

        // ---- Methods ----

        // RVA: 0x213228C Offset: 0x213228C
        public static char RandomChar()
        {
            if ((*(0x3B0BE2D) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
                goto L_21322BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
            *(0x3B0BE2D) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
            L_21322BC:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21322D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21322D0:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_2132304;
            t1 = UnityEngine.Random.Range(0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x10));
            return System.String.get_Chars(MEM64(MEM64(x0 + 0xB8)), t1); // tail call
            L_2132304:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2132308 Offset: 0x2132308
        public static char RandomNumeral()
        {
            if ((*(0x3B0BE2E) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
                goto L_2132338;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
            *(0x3B0BE2E) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
            L_2132338:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_213234C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_213234C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2132380;
            t1 = UnityEngine.Random.Range(0, MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x10));
            return System.String.get_Chars(MEM64(MEM64(x0 + 0xB8) + 0x8), t1); // tail call
            L_2132380:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2132384 Offset: 0x2132384
        public static void CalculateUnitDesignation(int seed, out string designation, out string shortDesignation)
        {
            if ((*(0x3B0BE2F) & 1) != 0) {
                x1 = designation;
                x19 = designation;
                x2 = shortDesignation;
                x21 = shortDesignation;
                x22 = seed;
                x23 = &slot(typeof(System.Random));
                goto L_21323DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Random));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0BE2F) = 1;
            x23 = &slot(typeof(System.Random));
            L_21323DC:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_21325C8;
            System.Random.ctor(x0, seed);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder);
                x20 = x0;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
                goto L_2132414;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
            x0 = typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder);
            x20 = x0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
            L_2132414:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21325C8;
            }
            System.Text.StringBuilder.Clear(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t1 = Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder.RandomAlphabet(x20);
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) == 0) {
                x0 = t1;
                goto L_21325C8;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10), t1);
            t2 = Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder.RandomAlphabet(x20);
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) == 0) {
                x0 = t2;
                goto L_21325C8;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10), t2);
            t3 = Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder.RandomNumeral(x20);
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) == 0) {
                x0 = t3;
                goto L_21325C8;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10), t3);
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10);
                goto L_21325C8;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10)) + 0x168))(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10), MEM64(MEM64(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10)) + 0x170), x2, x3, x4, x5, x6, x7);
            MEM64(shortDesignation) = t4;
            IL2CPP_WRITE_BARRIER(shortDesignation, t4);
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10);
                goto L_21325C8;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10), "-" /* string literal */);
            t5 = Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder.RandomAlphabet(x20);
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) == 0) {
                x0 = t5;
                goto L_21325C8;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10), t5);
            t6 = Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder.RandomAlphabet(x20);
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) == 0) {
                x0 = t6;
                goto L_21325C8;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10), t6);
            t7 = Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder.RandomNumeral(x20);
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) == 0) {
                x0 = t7;
                goto L_21325C8;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10), t7);
            t8 = Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder.RandomNumeral(x20);
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) == 0) {
                x0 = t8;
                goto L_21325C8;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10), t8);
            if (MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10);
                goto L_21325C8;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10)) + 0x168))(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10), MEM64(MEM64(MEM64(MEM64(MEM64(x23) + 0xB8) + 0x10)) + 0x170), x2, x3, x4, x5, x6, x7);
            MEM64(designation) = t9;
            IL2CPP_WRITE_BARRIER(designation, t9); // tail call
            return;
            L_21325C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21326E4 Offset: 0x21326E4
        public static void CalculateFleetDesignation(int seed, out string designation, out string shortDesignation)
        {
            if ((*(0x3B0BE30) & 1) != 0) {
                x1 = designation;
                x2 = shortDesignation;
                x20 = &slot(typeof(System.Random));
                x21 = seed;
                x22 = designation;
                x27 = shortDesignation;
                goto L_2132758;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Random));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
            IL2CPP_RUNTIME_CLASS_INIT("-" /* string literal */);
            *(0x3B0BE30) = 1;
            x20 = &slot(typeof(System.Random));
            L_2132758:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2132B98;
            System.Random.ctor(x0, seed);
            if (MEM32(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder);
                x20 = x0;
                x25 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
                goto L_2132790;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
            x0 = typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder);
            x20 = x0;
            x25 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
            L_2132790:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2132B98;
            }
            System.Text.StringBuilder.Clear(MEM64(MEM64(x0 + 0xB8) + 0x10));
            t1 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x198))(x20, 0, 0x1a, MEM64(MEM64(x20) + 0x1A0), x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x198))(x20, 0, 0x1a, MEM64(MEM64(x20) + 0x1A0), x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x198))(x20, 0, 10, MEM64(MEM64(x20) + 0x1A0), x4, x5, x6, x7);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = t3;
                x21 = t2;
                x23 = t1;
                x24 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10);
                x26 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2132820;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = t3;
            x21 = t2;
            x23 = t1;
            x24 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10);
            x26 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2132820:
            if (*(0x3B07B16) != 0) {
                x28 = 0x3b07000;
                goto L_2132840;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x28 = 0x3b07000;
            L_2132840:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_2132854;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_2132854:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2132B98;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x118) == 0) goto L_2132B98;
            if (x23 >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x118) + 0x18)) goto L_2132B9C;
            if (x24 == 0) goto L_2132B98;
            local_8 = shortDesignation;
            System.Text.StringBuilder.Append(x24, MEM64((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x118) + x29) + 0x20));
            if (MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10);
                goto L_2132B98;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10), "-" /* string literal */);
            if (MEM8(x28 + 0xB16) != 0) {
                x24 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10);
                x27 = &slot("-" /* string literal */);
                goto L_21328E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x28 + 0xB16) = 1;
            x24 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10);
            x27 = &slot("-" /* string literal */);
            L_21328E0:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_21328F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_21328F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2132B98;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x118) == 0) goto L_2132B98;
            if (x21 >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x118) + 0x18)) goto L_2132B9C;
            if (x24 == 0) goto L_2132B98;
            System.Text.StringBuilder.Append(x24, MEM64((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x118) + (int)(x21)) + 0x20));
            if (MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10);
                goto L_2132B98;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10), MEM64(x27));
            if (MEM8(x28 + 0xB16) != 0) {
                x19 = (int)(x21);
                x24 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10);
                goto L_2132974;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x28 + 0xB16) = 1;
            x19 = (int)(x21);
            x24 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10);
            L_2132974:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_2132988;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_2132988:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2132B98;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x128) == 0) goto L_2132B98;
            if (x20 >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x128) + 0x18)) goto L_2132B9C;
            if (x24 == 0) goto L_2132B98;
            System.Text.StringBuilder.Append(x24, MEM64((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x128) + x20) + 0x20));
            if (MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10);
                goto L_2132B98;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10)) + 0x168))(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10), MEM64(MEM64(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10)) + 0x170), x2, x3, x4, x5, x6, x7);
            MEM64(designation) = t4;
            IL2CPP_WRITE_BARRIER(designation, t4);
            if (MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10);
                goto L_2132B98;
            }
            System.Text.StringBuilder.Clear(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10));
            if (MEM8(x28 + 0xB16) != 0) {
                x22 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10);
                goto L_2132A2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x28 + 0xB16) = 1;
            x22 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10);
            L_2132A2C:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_2132A40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_2132A40:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2132B98;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x118) == 0) goto L_2132B98;
            if (x23 >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x118) + 0x18)) goto L_2132B9C;
            if (MEM64((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x118) + x29) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x118) + x29) + 0x20);
                goto L_2132B98;
            }
            t5 = System.String.get_Chars(MEM64((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x118) + x29) + 0x20), 0);
            if (x22 == 0) {
                x0 = t5;
                goto L_2132B98;
            }
            System.Text.StringBuilder.Append(x22, t5);
            if (MEM8(x28 + 0xB16) != 0) {
                x22 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10);
                goto L_2132AB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x28 + 0xB16) = 1;
            x22 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10);
            L_2132AB4:
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x0 = MEM64(x26);
                goto L_2132AC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x0 = MEM64(x26);
            L_2132AC8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2132B98;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x118) == 0) goto L_2132B98;
            if (x21 >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x118) + 0x18)) goto L_2132B9C;
            if (MEM64((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x118) + x19) + 0x20) == 0) {
                x0 = MEM64((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x118) + x19) + 0x20);
                goto L_2132B98;
            }
            t6 = System.String.get_Chars(MEM64((MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x118) + x19) + 0x20), 0);
            if (x22 == 0) {
                x0 = t6;
                goto L_2132B98;
            }
            System.Text.StringBuilder.Append(x22, t6);
            if (MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10);
                goto L_2132B98;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10), MEM64(x27));
            if (MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10);
                goto L_2132B98;
            }
            System.Text.StringBuilder.Append(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10), x20);
            if (MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10);
                goto L_2132B98;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10)) + 0x168))(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10), MEM64(MEM64(MEM64(MEM64(MEM64(x25) + 0xB8) + 0x10)) + 0x170), x2, x3, x4, x5, x6, x7);
            MEM64(x19) = t7;
            IL2CPP_WRITE_BARRIER(x19, t7); // tail call
            return;
            L_2132B98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2132B9C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x21325CC Offset: 0x21325CC
        public static char RandomAlphabet(Random random)
        {
            if ((*(0x3B0BE31) & 1) != 0) {
                x19 = random;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
                goto L_2132600;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
            *(0x3B0BE31) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
            L_2132600:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2132614;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2132614:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_2132654;
            if (random == 0) goto L_2132654;
            t1 = INDIRECT_CALL(MEM64(MEM64(random) + 0x198))(random, 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x10), MEM64(MEM64(random) + 0x1A0), x4, x5, x6, x7);
            return System.String.get_Chars(MEM64(MEM64(x0 + 0xB8)), t1); // tail call
            L_2132654:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2132658 Offset: 0x2132658
        public static char RandomNumeral(Random random)
        {
            if ((*(0x3B0BE32) & 1) != 0) {
                x19 = random;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
                goto L_213268C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
            *(0x3B0BE32) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
            L_213268C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21326A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21326A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21326E0;
            if (random == 0) goto L_21326E0;
            t1 = INDIRECT_CALL(MEM64(MEM64(random) + 0x198))(random, 0, MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x10), MEM64(MEM64(random) + 0x1A0), x4, x5, x6, x7);
            return System.String.get_Chars(MEM64(MEM64(x0 + 0xB8) + 0x8), t1); // tail call
            L_21326E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2132BA0 Offset: 0x2132BA0
        private static void .cctor()
        {
            if ((*(0x3B0BE33) & 1) != 0) {
                x19 = &slot(typeof(System.Text.StringBuilder));
                x20 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
                x21 = &slot("0123456789" /* string literal */);
                x22 = &slot("ABCDEFGHIJKLMNOPQRSTUVWXYZ" /* string literal */);
                goto L_2132C10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
            IL2CPP_RUNTIME_CLASS_INIT("ABCDEFGHIJKLMNOPQRSTUVWXYZ" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("0123456789" /* string literal */);
            *(0x3B0BE33) = 1;
            x19 = &slot(typeof(System.Text.StringBuilder));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitDesignationBuilder));
            x21 = &slot("0123456789" /* string literal */);
            x22 = &slot("ABCDEFGHIJKLMNOPQRSTUVWXYZ" /* string literal */);
            L_2132C10:
            MEM64(MEM64(MEM64(x20) + 0xB8)) = MEM64(x22);
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x20) + 0xB8), MEM64(x22));
            MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8) = MEM64(x21);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x20) + 0xB8) + 0x8), MEM64(x21));
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_2132C7C;
            System.Text.StringBuilder.ctor(x0);
            MEM64(MEM64(MEM64(x20) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x20) + 0xB8) + 0x10), x0); // tail call
            return;
            L_2132C7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
