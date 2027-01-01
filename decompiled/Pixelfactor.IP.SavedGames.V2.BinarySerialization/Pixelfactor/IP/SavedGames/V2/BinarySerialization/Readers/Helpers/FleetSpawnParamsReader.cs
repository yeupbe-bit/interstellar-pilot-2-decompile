// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers
// TypeDefIndex: 7884
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers
{
    public static class FleetSpawnParamsReader
    {
        // ---- Methods ----

        // RVA: 0x1E4FBB8 Offset: 0x1E4FBB8
        public static ModelFleetSpawnParams Read(BinaryReader reader, Dictionary<int, ModelFaction> factions, Dictionary<int, ModelSector> sectors, Dictionary<int, ModelUnit> units)
        {
            if ((*(0x3B0A39E) & 1) != 0) {
                x1 = factions;
                x19 = reader;
                x2 = sectors;
                x21 = units;
                x22 = sectors;
                x23 = factions;
                x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawnParams));
                x3 = units;
                goto L_1E4FC0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelFleetSpawnParamsItem>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawnParams));
            *(0x3B0A39E) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawnParams));
            L_1E4FC0C:
            il2cpp_helper_0xB0EBB0(MEM64(x24));
            if (x0 == 0) goto L_1E4FDD4;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawnParams.ctor(x0);
            t1 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, sectors);
            MEM64(x0 + 0x58) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x58), t1);
            Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadVec3(reader);
            MEM64(x0 + 0x48) = f0;
            MEM64(x0 + 0x50) = f1;
            MEM32(x0 + 0x50) = f2;
            t2 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, units);
            MEM64(x0 + 0x40) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x40), t2);
            if (reader == 0) goto L_1E4FDD4;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x18) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t3);
            t4 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadFaction(reader, factions);
            MEM64(x0 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t4);
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x30) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x30), t5);
            t6 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, sectors);
            MEM64(x0 + 0x28) = t6;
            IL2CPP_WRITE_BARRIER((x0 + 0x28), t6);
            t7 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadUnit(reader, units);
            MEM64(x0 + 0x20) = t7;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t7);
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t8 < 1) {
                x20 = x0;
                goto L_1E4FDBC;
            }
            x20 = x0;
            x21 = t8;
            x22 = &slot(methodof(System.Collections.Generic.List<ModelFleetSpawnParamsItem>.Add()));
            L_1E4FD4C:
            t9 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers.FleetSpawnParamsReader.ReadFleetSpawnParamsItem(reader);
            if (MEM64(x20 + 0x38) == 0) {
                x0 = t9;
                goto L_1E4FDD4;
            }
            MEM32(MEM64(x20 + 0x38) + 0x1C) = (MEM32(MEM64(x20 + 0x38) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x38) + 0x10) == 0) {
                x0 = t9;
                goto L_1E4FDD4;
            }
            if (MEM64(MEM64(x20 + 0x38) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x38) + 0x10) + 0x18)) {
                x1 = t9;
                x10 = MEM64(x22);
                x8 = MEM64(x20 + 0x38);
                goto L_1E4FDA0;
            }
            MEM32(MEM64(x20 + 0x38) + 0x18) = (MEM64(MEM64(x20 + 0x38) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x38) + 0x10) + MEM64(MEM64(x20 + 0x38) + 0x18)) + 0x20) = t9;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x38) + 0x10) + MEM64(MEM64(x20 + 0x38) + 0x18)) + 0x20), t9);
            goto L_1E4FDB4;
            L_1E4FDA0:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_1E4FDB4:
            if (MEM64(MEM64(x20 + 0x38) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x38) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E4FD4C;
            }
            L_1E4FDBC:
            return x20;
            L_1E4FDD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E4FDD8 Offset: 0x1E4FDD8
        public static ModelFleetSpawnParamsItem ReadFleetSpawnParamsItem(BinaryReader reader)
        {
            if ((*(0x3B0A39F) & 1) != 0) {
                x19 = reader;
                x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawnParamsItem));
                goto L_1E4FE0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawnParamsItem));
            *(0x3B0A39F) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawnParamsItem));
            L_1E4FE0C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1E4FE98;
            Pixelfactor.IP.SavedGames.V2.Model.ModelFleetSpawnParamsItem.ctor(x0);
            if (reader == 0) goto L_1E4FE98;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x20) = t1;
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x298))(reader, MEM64(MEM64(reader) + 0x2A0), x2, x3, x4, x5, x6, x7);
            MEM64(x0 + 0x18) = t3;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t3);
            return x0;
            L_1E4FE98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
