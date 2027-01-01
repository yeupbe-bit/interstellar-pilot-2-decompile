// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers
// TypeDefIndex: 7760
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers
{
    public static class FleetSpawnerWriter
    {
        // ---- Methods ----

        // RVA: 0x1D92D68 Offset: 0x1D92D68
        public static void Write(BinaryWriter writer, ModelFleetSpawner fleetSpawner)
        {
            if ((*(0x3B09E2B) & 1) != 0) {
                x0 = writer;
                x1 = fleetSpawner;
                x19 = writer;
                x20 = fleetSpawner;
                goto L_1D92E54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnitClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<string>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleetOrder>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleetOrder>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<string>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnitClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<string>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelUnitClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleetOrder>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnitClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelUnitClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetOrder>.get_Count()));
            *(0x3B09E2B) = 1;
            L_1D92E54:
            local_58 = 0;
            local_60 = 0;
            local_50 = 0;
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_18 = 0;
            local_20 = 0;
            if (fleetSpawner == 0) goto L_1D9326C;
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(fleetSpawner + 0x10));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVec3(writer, x1);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVec4(writer, x1);
            if (writer == 0) goto L_1D9326C;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(fleetSpawner + 0x40));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(fleetSpawner + 0x48));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(fleetSpawner + 0x50));
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(fleetSpawner + 0x58), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(fleetSpawner + 0x5C), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(fleetSpawner + 0x5D), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(fleetSpawner + 0x5E), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(fleetSpawner + 0x60) == 0) goto L_1D92F54;
            x1 = MEM32(MEM64(fleetSpawner + 0x60) + 0x10);
            goto L_1D92F58;
            L_1D92F54:
            x1 = -1;
            L_1D92F58:
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(fleetSpawner + 0x68) == 0) goto L_1D92F7C;
            x1 = MEM32(MEM64(fleetSpawner + 0x68) + 0x10);
            goto L_1D92F80;
            L_1D92F7C:
            x1 = -1;
            L_1D92F80:
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(fleetSpawner + 0x70) == 0) goto L_1D92FA4;
            x1 = MEM32(MEM64(fleetSpawner + 0x70) + 0x10);
            goto L_1D92FA8;
            L_1D92FA4:
            x1 = -1;
            L_1D92FA8:
            t9 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(fleetSpawner + 0x78) == 0) goto L_1D92FCC;
            x1 = MEM32(MEM64(fleetSpawner + 0x78) + 0x10);
            goto L_1D92FD0;
            L_1D92FCC:
            x1 = -1;
            L_1D92FD0:
            t10 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(fleetSpawner + 0x80) == 0) goto L_1D92FF4;
            x1 = MEM32(MEM64(fleetSpawner + 0x80) + 0x10);
            goto L_1D92FF8;
            L_1D92FF4:
            x1 = -1;
            L_1D92FF8:
            t11 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t12 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            t13 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t14 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x2B8))(writer, MEM64(MEM64(writer) + 0x2C0), x2, x3, x4, x5, x6, x7);
            t15 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(fleetSpawner + 0x98), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t16 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(fleetSpawner + 0x9C), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(fleetSpawner + 0xA0) == 0) goto L_1D93094;
            x1 = MEM32(MEM64(fleetSpawner + 0xA0) + 0x10);
            goto L_1D93098;
            L_1D93094:
            x1 = -1;
            L_1D93098:
            t17 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(fleetSpawner + 0xA8) == 0) {
                x0 = t17;
                goto L_1D9326C;
            }
            t18 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(fleetSpawner + 0xA8) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(fleetSpawner + 0xA8) == 0) {
                x0 = MEM64(fleetSpawner + 0xA8);
                goto L_1D9326C;
            }
            t19 = System.Collections.Generic.List<Int32Enum>.GetEnumerator(MEM64(fleetSpawner + 0xA8));
            local_50 = local_0;
            local_60 = local_10;
            x0 = t19;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnitClass>.MoveNext()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelUnitClass>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleetOrder>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleetOrder>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<ModelFleetOrder>.GetEnumerator()));
            x26 = &slot(methodof(System.Collections.Generic.List.Enumerator<string>.Dispose()));
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<string>.MoveNext()));
            x28 = &slot(methodof(System.Collections.Generic.List<string>.GetEnumerator()));
            L_1D93138:
            t20 = System.Collections.Generic.List.Enumerator<Int32Enum>.MoveNext((sp + 0x50));
            if ((t20 & 1) == 0) {
                x0 = t20;
                goto L_1D93164;
            }
            t21 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, local_10, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t21;
            goto L_1D93138;
            L_1D93164:
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 0x50));
            L_1D93170:
            if (MEM64(fleetSpawner + 0xB0) == 0) goto L_1D9326C;
            t22 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(fleetSpawner + 0xB0) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(fleetSpawner + 0xB0) == 0) {
                x0 = MEM64(fleetSpawner + 0xB0);
                goto L_1D9326C;
            }
            t23 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleetSpawner + 0xB0));
            local_30 = local_0;
            local_40 = local_10;
            x0 = t23;
            L_1D931B4:
            t24 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t24 & 1) == 0) {
                x0 = t24;
                goto L_1D931D4;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, local_10);
            goto L_1D931B4;
            L_1D931D4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_1D931E0:
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(fleetSpawner + 0xB8));
            if (MEM64(fleetSpawner + 0xC0) == 0) goto L_1D9326C;
            t25 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(fleetSpawner + 0xC0) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(fleetSpawner + 0xC0) == 0) {
                x0 = MEM64(fleetSpawner + 0xC0);
                goto L_1D9326C;
            }
            t26 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(fleetSpawner + 0xC0));
            x0 = t26;
            L_1D93220:
            t27 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x18));
            if ((t27 & 1) == 0) {
                x0 = t27;
                goto L_1D93240;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers.FleetOrdersWriter.WriteOrder(writer, 0);
            goto L_1D93220;
            L_1D93240:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            L_1D9324C:
            return;
            L_1D9326C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1D9327C;
            L_1D9327C:
            if (x1 != 1) {
                x21 = x0;
                goto L_1D932B0;
            }
            t28 = __cxa_begin_catch(x0);
            t29 = __cxa_end_catch(t28);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            if (MEM64(t28) == 0) goto L_1D9324C;
            il2cpp_helper_0xAF5570(MEM64(t28));
            x21 = x0;
            L_1D932B0:
            x19 = 0;
            goto L_1D932BC;
            L_1D932BC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x18));
            if (x19 == 0) goto L_1D93388;
            il2cpp_helper_0xAF5570(x19);
            if (x1 != 1) {
                x21 = x0;
                goto L_1D93304;
            }
            t30 = __cxa_begin_catch(x0);
            t31 = __cxa_end_catch(t30);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t30) == 0) {
                x22 = MEM64(t30);
                goto L_1D931E0;
            }
            x21 = x0;
            x22 = MEM64(t30);
            goto L_1D9335C;
            L_1D93304:
            x22 = 0;
            goto L_1D93310;
            L_1D93310:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x22 == 0) goto L_1D93388;
            il2cpp_helper_0xAF5570(x22);
            if (x1 != 1) {
                x21 = x0;
                goto L_1D93364;
            }
            t32 = __cxa_begin_catch(x0);
            t33 = __cxa_end_catch(t32);
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 0x50));
            if (MEM64(t32) == 0) {
                x22 = MEM64(t32);
                goto L_1D93170;
            }
            x21 = x0;
            x22 = MEM64(t32);
            L_1D9335C:
            il2cpp_helper_0xAF5570(x22);
            L_1D93364:
            x22 = 0;
            goto L_1D93370;
            L_1D93370:
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 0x50));
            if (x22 != 0) goto L_1D93390;
            L_1D93388:
            _Unwind_Resume(x21);
            L_1D93390:
            il2cpp_helper_0xAF5570(x22);
            il2cpp_helper_0x8B290C(x0);
        }
    }
}
