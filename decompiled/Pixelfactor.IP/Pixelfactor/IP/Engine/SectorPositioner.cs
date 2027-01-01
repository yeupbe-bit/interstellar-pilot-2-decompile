// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1417
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class SectorPositioner
    {
        // ---- Methods ----

        // RVA: 0x1FE3D48 Offset: 0x1FE3D48
        public static void PositionSectors(IEnumerable<Sector> sectors, UniverseBoundsSettings boundsSettings)
        {
            if ((*(0x3B0B354) & 1) != 0) {
                x19 = sectors;
                x20 = boundsSettings;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<Sector>()));
                goto L_1FE3DF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<Sector, int>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, int>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Sector>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.SectorPositioner.<>c.<PositionSectors>b__0_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SectorPositioner.<>c));
            *(0x3B0B354) = 1;
            x22 = &slot(methodof(System.Linq.Enumerable.Count<Sector>()));
            L_1FE3DF4:
            t1 = System.Linq.Enumerable.Count<object>(sectors);
            if (t1 < 1) goto L_1FE4158;
            if (MEM32(typeof(Pixelfactor.IP.Engine.SectorPositioner.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.SectorPositioner.<>c);
                x23 = &slot(typeof(Pixelfactor.IP.Engine.SectorPositioner.<>c));
                goto L_1FE3E24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SectorPositioner.<>c));
            x0 = typeof(Pixelfactor.IP.Engine.SectorPositioner.<>c);
            x23 = &slot(typeof(Pixelfactor.IP.Engine.SectorPositioner.<>c));
            L_1FE3E24:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FE3E8C;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<Sector, int>));
                goto L_1FE3E48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x23);
            x21 = &slot(typeof(System.Func<Sector, int>));
            L_1FE3E48:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FE4188;
            System.Func<object, int>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.Engine.SectorPositioner.<>c.<PositionSectors>b__0_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_1FE3E8C:
            t2 = System.Linq.Enumerable.OrderBy<object, int>(sectors, x21);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FE4188;
            }
            if (MEM16(MEM64(t2) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Sector>);
                x19 = t2;
                goto L_1FE3EE4;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<Sector>);
            x10 = (MEM64(MEM64(t2) + 0xB0) + 8);
            x19 = t2;
            x8 = MEM64(t2);
            x9 = MEM16(MEM64(t2) + 0x12A);
            L_1FE3ECC:
            if (MEM64(x10 - 0x8) == x1) goto L_1FE3EF4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FE3ECC;
            }
            L_1FE3EE4:
            il2cpp_helper_0xB00148(x19);
            goto L_1FE3F00;
            L_1FE3EF4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FE3F00:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x19 = t3;
                goto L_1FE418C;
            }
            f8 = ?;
            x0 = t3;
            x19 = t3;
            x21 = &slot(typeof(UnityEngine.Vector3));
            x22 = &slot(typeof(System.Math));
            x24 = -4;
            x25 = &slot(typeof(System.Collections.IEnumerator));
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<Sector>));
            x27 = -4;
            x28 = 0x3b06000;
            L_1FE3F48:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_1FE3F78;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FE3F60:
            if (MEM64(x10 - 0x8) == x1) goto L_1FE3F88;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FE3F60;
            }
            L_1FE3F78:
            il2cpp_helper_0xB00148(x19);
            goto L_1FE3F94;
            L_1FE3F88:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FE3F94:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FE40EC;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_1FE3FD4;
            }
            x0 = t4;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FE3FBC:
            if (MEM64(x10 - 0x8) == x1) goto L_1FE3FE4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FE3FBC;
            }
            L_1FE3FD4:
            il2cpp_helper_0xB00148(x19);
            goto L_1FE3FF0;
            L_1FE3FE4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FE3FF0:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FE4178;
            }
            t6 = Pixelfactor.IP.Engine.Sector.get_IsActive(t5);
            if ((t6 & 1) == 0) {
                x23 = t5;
                goto L_1FE405C;
            }
            t7 = UnityEngine.Component.get_transform(t5);
            if (MEM8(x28 + 0x66F) != 0) {
                x0 = t7;
                x23 = t7;
                goto L_1FE4038;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x21);
            MEM8(x28 + 0x66F) = x29;
            x23 = t7;
            L_1FE4038:
            if (x23 == 0) goto L_1FE417C;
            UnityEngine.Transform.set_position(x23, 0);
            goto L_1FE3F48;
            L_1FE405C:
            t8 = UnityEngine.Component.get_transform(x23);
            if (boundsSettings == 0) {
                x0 = t8;
                goto L_1FE4180;
            }
            if (t8 == 0) {
                x0 = t8;
                goto L_1FE4184;
            }
            UnityEngine.Transform.set_position(t8, 0);
            if (*(0x3B09D98) != 0) {
                x24 = ((x24 | x27) != 0 ? x24 : (0 + 1));
                goto L_1FE40C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            *(0x3B09D98) = x29;
            x24 = ((x24 | x27) != 0 ? x24 : (0 + 1));
            L_1FE40C0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                x8 = MEM32(MEM64(x22) + 0xE0);
                goto L_1FE40D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1FE40D0:
            x24 = ((x24 + 1) < 4 ? (x24 + 1) : -4);
            x27 = ((x24 + 1) > 3 ? (x27 + 1) : x27);
            goto L_1FE3F48;
            L_1FE40EC:
            x21 = 0;
            L_1FE40F0:
            if (x19 == 0) goto L_1FE4154;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1FE412C;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FE4114:
            if (MEM64(x10 - 0x8) == x1) goto L_1FE413C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FE4114;
            }
            L_1FE412C:
            il2cpp_helper_0xB00148(x19);
            goto L_1FE4148;
            L_1FE413C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FE4148:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FE4154:
            if (x21 != 0) goto L_1FE4190;
            L_1FE4158:
            return;
            L_1FE4178:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE417C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE4180:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE4184:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE4188:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE418C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE4190:
            il2cpp_helper_0xAF5570(x21);
            goto L_1FE41CC;
            L_1FE41CC:
            if (x1 != 1) {
                x20 = x0;
                goto L_1FE41EC;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            x0 = t11;
            x21 = MEM64(t10);
            goto L_1FE40F0;
            L_1FE41EC:
            if (x19 == 0) {
                x21 = 0;
                goto L_1FE4254;
            }
            x21 = 0;
            L_1FE41F4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1FE422C;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1FE4214:
            if (MEM64(x10 - 0x8) == x1) goto L_1FE423C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1FE4214;
            }
            L_1FE422C:
            il2cpp_helper_0xB00148(x19);
            goto L_1FE4248;
            L_1FE423C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1FE4248:
            t12 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1FE4254:
            if (x21 != 0) goto L_1FE4260;
            _Unwind_Resume(x20);
            L_1FE4260:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_1FE41F4;
            }
            x20 = x0;
            goto L_1FE4254;
        }

        // RVA: 0x1FE4278 Offset: 0x1FE4278
        public void .ctor()
        {
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
