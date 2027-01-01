// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers
// TypeDefIndex: 7883
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers
{
    public static class FactionAIReader
    {
        // ---- Methods ----

        // RVA: 0x1E4F8E8 Offset: 0x1E4F8E8
        public static ModelFactionAI Read(BinaryReader reader, FactionAIType factionAIType, Dictionary<int, ModelSector> sectors)
        {
            if ((*(0x3B0A39D) & 1) != 0) {
                x19 = reader;
                x2 = sectors;
                x20 = 0x3b0a000;
                x21 = factionAIType;
                x22 = sectors;
                goto L_1E4F93C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelCargoClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAITrader));
            *(0x3B0A39D) = 1;
            x20 = 0x3b0a000;
            L_1E4F93C:
            t1 = Pixelfactor.IP.SavedGames.V2.Model.CreateFactionAIFromType.Create(factionAIType);
            if (reader == 0) {
                x0 = t1;
                goto L_1E4FBAC;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t2;
                x20 = t1;
                goto L_1E4FBAC;
            }
            MEM64(t1 + 0x10) = f0;
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(t1 + 0x18) = t3;
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(t1 + 0x1C) = t4;
            t5 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(t1 + 0x20) = (t5 & 1);
            t6 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(t1 + 0x28) = f0;
            t7 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x278))(reader, MEM64(MEM64(reader) + 0x280), x2, x3, x4, x5, x6, x7);
            MEM64(t1 + 0x30) = f0;
            t8 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            MEM32(t1 + 0x38) = t8;
            t9 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t9 < 1) {
                x20 = t1;
                goto L_1E4FAA0;
            }
            x20 = t1;
            x23 = t9;
            x24 = &slot(methodof(System.Collections.Generic.List<ModelSector>.Add()));
            L_1E4FA24:
            t10 = Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.BinaryReaderExtensions.ReadSector(reader, sectors);
            if (t10 == 0) goto L_1E4FA98;
            if (MEM64(x20 + 0x40) == 0) {
                x0 = MEM64(x20 + 0x40);
                x1 = t10;
                goto L_1E4FBAC;
            }
            MEM32(MEM64(x20 + 0x40) + 0x1C) = (MEM32(MEM64(x20 + 0x40) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x40) + 0x10) == 0) {
                x0 = MEM64(x20 + 0x40);
                x1 = t10;
                goto L_1E4FBAC;
            }
            if (MEM64(MEM64(x20 + 0x40) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x40) + 0x10) + 0x18)) {
                x0 = MEM64(x20 + 0x40);
                x1 = t10;
                x9 = MEM64(x24);
                goto L_1E4FA88;
            }
            MEM32(MEM64(x20 + 0x40) + 0x18) = (MEM64(MEM64(x20 + 0x40) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x40) + 0x10) + MEM64(MEM64(x20 + 0x40) + 0x18)) + 0x20) = t10;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x40) + 0x10) + MEM64(MEM64(x20 + 0x40) + 0x18)) + 0x20), t10);
            goto L_1E4FA98;
            L_1E4FA88:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1E4FA98:
            if (MEM64(MEM64(x20 + 0x40) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x40) + 0x10) + 0x18)) {
                x23 = (x23 - 1);
                goto L_1E4FA24;
            }
            L_1E4FAA0:
            if (factionAIType != 1) goto L_1E4FB94;
            if (MEM8(MEM64(x20) + 0x12C) < MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAITrader) + 0x12C)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAITrader);
                goto L_1E4FBB0;
            }
            if (MEM64((MEM64(MEM64(x20) + 0xC8) + MEM8(typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAITrader) + 0x12C)) - 0x8) != typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAITrader)) {
                x1 = typeof(Pixelfactor.IP.SavedGames.V2.Model.Factions.FactionAITypes.ModelFactionAITrader);
                goto L_1E4FBB0;
            }
            t11 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x1C8))(reader, MEM64(MEM64(reader) + 0x1D0), x2, x3, x4, x5, x6, x7);
            MEM8(x20 + 0x58) = (t11 & 1);
            t12 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (t12 < 1) goto L_1E4FB94;
            x21 = t12;
            x22 = &slot(methodof(System.Collections.Generic.List<ModelCargoClass>.Add()));
            L_1E4FB1C:
            t13 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            if (MEM64(x20 + 0x60) == 0) {
                x0 = t13;
                goto L_1E4FBAC;
            }
            MEM32(MEM64(x20 + 0x60) + 0x1C) = (MEM32(MEM64(x20 + 0x60) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x60) + 0x10) == 0) {
                x0 = t13;
                goto L_1E4FBAC;
            }
            if (MEM64(MEM64(x20 + 0x60) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x60) + 0x10) + 0x18)) {
                x1 = t13;
                x10 = MEM64(x22);
                x8 = MEM64(x20 + 0x60);
                goto L_1E4FB78;
            }
            MEM32(MEM64(x20 + 0x60) + 0x18) = (MEM64(MEM64(x20 + 0x60) + 0x18) + 1);
            MEM32((MEM64(MEM64(x20 + 0x60) + 0x10) + MEM64(MEM64(x20 + 0x60) + 0x18)) + 0x20) = t13;
            goto L_1E4FB8C;
            L_1E4FB78:
            System.Collections.Generic.List<Int32Enum>.AddWithResize(x8, x1);
            L_1E4FB8C:
            if (MEM64(MEM64(x20 + 0x60) + 0x18) != MEM32(MEM64(MEM64(x20 + 0x60) + 0x10) + 0x18)) {
                x21 = (x21 - 1);
                goto L_1E4FB1C;
            }
            L_1E4FB94:
            return x20;
            L_1E4FBAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E4FBB0:
            il2cpp_helper_0xB0EE7C(x20);
        }
    }
}
