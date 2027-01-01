// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers
// TypeDefIndex: 7758
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Writers.Helpers
{
    public static class FactionAIWriter
    {
        // ---- Methods ----

        // RVA: 0x1D9339C Offset: 0x1D9339C
        public static void Write(BinaryWriter writer, FactionAIType factionAIType, ModelFactionAI factionAI)
        {
            if ((*(0x3B09E28) & 1) != 0) {
                x0 = writer;
                x1 = factionAIType;
                x19 = writer;
                x2 = factionAI;
                x20 = factionAI;
                x21 = factionAIType;
                goto L_1D9345C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelCargoClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelCargoClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ModelCargoClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCargoClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCargoClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAITrader));
            *(0x3B09E28) = 1;
            L_1D9345C:
            local_38 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_18 = 0;
            local_20 = 0;
            if (factionAI == 0) goto L_1D936AC;
            if (writer == 0) goto L_1D936AC;
            t1 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(factionAI + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(factionAI + 0x1C), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(factionAI + 0x20), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            t6 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x248))(writer, MEM64(MEM64(writer) + 0x250), x2, x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(factionAI + 0x38), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(factionAI + 0x40) == 0) {
                x0 = t7;
                goto L_1D936AC;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(factionAI + 0x40) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(factionAI + 0x40) == 0) {
                x0 = MEM64(factionAI + 0x40);
                goto L_1D936AC;
            }
            t9 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(factionAI + 0x40));
            local_30 = local_0;
            local_40 = local_10;
            x0 = t9;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelSector>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelCargoClass>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<ModelCargoClass>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.List<ModelCargoClass>.GetEnumerator()));
            x27 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAITrader));
            L_1D93590:
            t10 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x30));
            if ((t10 & 1) == 0) {
                x0 = t10;
                goto L_1D935CC;
            }
            if (local_10 == 0) goto L_1D935B0;
            x1 = MEM32(local_10 + 0x10);
            goto L_1D935B4;
            L_1D935B0:
            x1 = -1;
            L_1D935B4:
            t11 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, x1, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t11;
            goto L_1D93590;
            L_1D935CC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            L_1D935D8:
            if (factionAIType != 1) goto L_1D9368C;
            if (MEM8(MEM64(factionAI) + 0x12C) < MEM8(MEM64(x27) + 0x12C)) {
                x1 = MEM64(x27);
                goto L_1D936B0;
            }
            if (MEM64((MEM64(MEM64(factionAI) + 0xC8) + MEM8(MEM64(x27) + 0x12C)) - 0x8) != MEM64(x27)) {
                x1 = MEM64(x27);
                goto L_1D936B0;
            }
            t12 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x1D8))(writer, MEM8(factionAI + 0x58), MEM64(MEM64(writer) + 0x1E0), x3, x4, x5, x6, x7);
            if (MEM64(factionAI + 0x60) == 0) {
                x0 = t12;
                goto L_1D936AC;
            }
            t13 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, MEM32(MEM64(factionAI + 0x60) + 0x18), MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            if (MEM64(factionAI + 0x60) == 0) {
                x0 = MEM64(factionAI + 0x60);
                goto L_1D936AC;
            }
            t14 = System.Collections.Generic.List<Int32Enum>.GetEnumerator(MEM64(factionAI + 0x60));
            x0 = t14;
            L_1D93654:
            t15 = System.Collections.Generic.List.Enumerator<Int32Enum>.MoveNext((sp + 0x18));
            if ((t15 & 1) == 0) {
                x0 = t15;
                goto L_1D93680;
            }
            t16 = INDIRECT_CALL(MEM64(MEM64(writer) + 0x278))(writer, 0, MEM64(MEM64(writer) + 0x280), x3, x4, x5, x6, x7);
            x0 = t16;
            goto L_1D93654;
            L_1D93680:
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 0x18));
            L_1D9368C:
            return;
            L_1D936AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D936B0:
            il2cpp_helper_0xB0EE7C(factionAI);
            L_1D936BC:
            if (x1 != 1) {
                x28 = x0;
                goto L_1D936F0;
            }
            t17 = __cxa_begin_catch(x0);
            t18 = __cxa_end_catch(t17);
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 0x18));
            if (MEM64(t17) == 0) goto L_1D9368C;
            il2cpp_helper_0xAF5570(MEM64(t17));
            x28 = x0;
            L_1D936F0:
            x19 = 0;
            goto L_1D936FC;
            L_1D936FC:
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 0x18));
            if (x19 == 0) goto L_1D9376C;
            il2cpp_helper_0xAF5570(x19);
            L_1D93718:
            if (x1 != 1) {
                x22 = x23;
                x28 = x0;
                goto L_1D93750;
            }
            t19 = __cxa_begin_catch(x0);
            t20 = __cxa_end_catch(t19);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (MEM64(t19) == 0) {
                x23 = MEM64(t19);
                goto L_1D935D8;
            }
            il2cpp_helper_0xAF5570(MEM64(t19));
            x22 = x23;
            x28 = x0;
            L_1D93750:
            x23 = 0;
            goto L_1D9375C;
            L_1D9375C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x30));
            if (x23 != 0) goto L_1D93774;
            L_1D9376C:
            _Unwind_Resume(x28);
            L_1D93774:
            il2cpp_helper_0xAF5570(x23);
            il2cpp_helper_0x8B290C(x0);
        }
    }
}
