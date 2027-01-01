// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers
// TypeDefIndex: 7761
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers
{
    public static class FleetSpawnParamsWriter
    {
        // ---- Methods ----

        // RVA: 0x1D99DBC Offset: 0x1D99DBC
        public static void Write(BinaryWriter writer, ModelFleetSpawnParams spawnParams)
        {
            if ((*(0x3B09E2C) & 1) != 0) {
                x0 = writer;
                x1 = spawnParams;
                x19 = writer;
                x20 = spawnParams;
                x21 = 0x3b09000;
                goto L_1D99E20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleetSpawnParamsItem>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleetSpawnParamsItem>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelFleetSpawnParamsItem>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetSpawnParamsItem>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetSpawnParamsItem>.get_Count()));
            *(0x3B09E2C) = 1;
            x21 = 0x3b09000;
            L_1D99E20:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (spawnParams == 0) goto L_1D99FAC;
            if (MEM64(spawnParams + 0x58) == 0) goto L_1D99E40;
            if (writer != 0) {
                x1 = MEM32(MEM64(spawnParams + 0x58) + 0x10);
                goto L_1D99E48;
            }
            x1 = MEM32(MEM64(spawnParams + 0x58) + 0x10);
            goto L_1D99FAC;
            L_1D99E40:
            if (writer == 0) {
                x1 = -1;
                goto L_1D99FAC;
            }
            x1 = -1;
            L_1D99E48:
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteVec3(writer, x1);
            if (MEM64(spawnParams + 0x40) == 0) goto L_1D99E7C;
            x1 = MEM32(MEM64(spawnParams + 0x40) + 0x10);
            goto L_1D99E80;
            L_1D99E7C:
            x1 = -1;
            L_1D99E80:
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(spawnParams + 0x18));
            if (MEM64(spawnParams + 0x10) == 0) goto L_1D99EB0;
            x1 = MEM32(MEM64(spawnParams + 0x10) + 0x10);
            goto L_1D99EB4;
            L_1D99EB0:
            x1 = -1;
            L_1D99EB4:
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(spawnParams + 0x30));
            if (MEM64(spawnParams + 0x28) == 0) goto L_1D99EE4;
            x1 = MEM32(MEM64(spawnParams + 0x28) + 0x10);
            goto L_1D99EE8;
            L_1D99EE4:
            x1 = -1;
            L_1D99EE8:
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(spawnParams + 0x20) == 0) goto L_1D99F0C;
            x1 = MEM32(MEM64(spawnParams + 0x20) + 0x10);
            goto L_1D99F10;
            L_1D99F0C:
            x1 = -1;
            L_1D99F10:
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(spawnParams + 0x38) == 0) {
                x0 = t5;
                goto L_1D99FAC;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(spawnParams + 0x38) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(spawnParams + 0x38) == 0) {
                x0 = MEM64(spawnParams + 0x38);
                goto L_1D99FAC;
            }
            t7 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(spawnParams + 0x38));
            x0 = t7;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleetSpawnParamsItem>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelFleetSpawnParamsItem>.Dispose()));
            L_1D99F70:
            t8 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1D99F90;
            }
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers.FleetSpawnParamsWriter.WriteFleetSpawnParamsItem(writer, 0);
            goto L_1D99F70;
            L_1D99F90:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1D99F9C:
            return;
            L_1D99FAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D99FB4:
            if (x1 != 1) {
                x20 = x0;
                goto L_1D99FE8;
            }
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t9) == 0) goto L_1D99F9C;
            il2cpp_helper_0xAF5570(MEM64(t9));
            x20 = x0;
            L_1D99FE8:
            x19 = 0;
            goto L_1D99FF4;
            L_1D99FF4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_1D9A00C;
            _Unwind_Resume(x20);
            L_1D9A00C:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1D9A018 Offset: 0x1D9A018
        private static void WriteFleetSpawnParamsItem(BinaryWriter writer, ModelFleetSpawnParamsItem item)
        {
            if (item == 0) {
                x0 = writer;
                x1 = item;
                goto L_1D9A068;
            }
            if (writer == 0) goto L_1D9A068;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(item + 0x20), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(item + 0x10));
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.BinaryWriterExtensions.WriteStringOrEmpty(writer, MEM64(item + 0x18)); // tail call
            return;
            L_1D9A068:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
