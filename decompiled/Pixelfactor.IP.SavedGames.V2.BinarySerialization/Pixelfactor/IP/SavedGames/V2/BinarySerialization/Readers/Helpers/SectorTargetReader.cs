// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers
// TypeDefIndex: 7886
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers
{
    public static class SectorTargetReader
    {
        // ---- Methods ----

        // RVA: 0x1E502A8 Offset: 0x1E502A8
        public static ModelSectorTarget Read(BinaryReader reader, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelUnit> units, Dictionary<int, ModelFleet> fleets)
        {
            if ((*(0x3B0A3A1) & 1) != 0) {
                x1 = sectors;
                x19 = reader;
                x2 = units;
                x20 = fleets;
                x22 = units;
                x23 = sectors;
                x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorTarget));
                x3 = fleets;
                goto L_1E5031C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelFleet>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelSector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorTarget));
            *(0x3B0A3A1) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelSectorTarget));
            L_1E5031C:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1E50444;
            Pixelfactor.IP.SavedGames.V2.Model.ModelSectorTarget.ctor(x0);
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x0 + 0x10) = f0;
            MEM64(x0 + 0x18) = f1;
            MEM32(x0 + 0x18) = f2;
            if (reader == 0) {
                x0 = t1;
                goto L_1E50444;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(sectors, t2);
            MEM64(x0 + 0x20) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t5);
            t6 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(units, t3);
            MEM64(x0 + 0x28) = t6;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), t6);
            t7 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(fleets, t4);
            MEM64(x0 + 0x30) = t7;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), t7);
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x0 + 0x38) = (t8 & 1);
            return x0;
            L_1E50444:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
