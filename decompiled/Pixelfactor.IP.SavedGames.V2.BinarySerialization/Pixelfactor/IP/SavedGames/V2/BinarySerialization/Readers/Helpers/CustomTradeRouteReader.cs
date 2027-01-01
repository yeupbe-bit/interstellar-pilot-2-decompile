// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SavedGames.V2.BinarySerialization.dll
// Namespace: Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers
// TypeDefIndex: 7882
// ============================================================================
namespace Pixelfactor.IP.SavedGames.V2.BinarySerialization.Readers.Helpers
{
    public static class CustomTradeRouteReader
    {
        // ---- Methods ----

        // RVA: 0x1E4F718 Offset: 0x1E4F718
        public static ModelCustomTradeRoute Read(BinaryReader reader, Dictionary<int, ModelUnit> units)
        {
            if ((*(0x3B0A39C) & 1) != 0) {
                x1 = units;
                x19 = units;
                x21 = reader;
                x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.Models.ModelCustomTradeRoute));
                goto L_1E4F768;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, ModelUnit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.Models.ModelCustomTradeRoute));
            *(0x3B0A39C) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.Models.ModelCustomTradeRoute));
            L_1E4F768:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E4F850;
            Pixelfactor.IP.SavedGames.V2.Model.FleetOrders.Models.ModelCustomTradeRoute.ctor(x0);
            if (reader == 0) goto L_1E4F850;
            t1 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t2 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t3 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x228))(reader, MEM64(MEM64(reader) + 0x230), x2, x3, x4, x5, x6, x7);
            t4 = INDIRECT_CALL(MEM64(MEM64(reader) + 0x268))(reader, MEM64(MEM64(reader) + 0x270), x2, x3, x4, x5, x6, x7);
            MEM32(x0 + 0x10) = t1;
            t5 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(units, t2);
            MEM64(x0 + 0x18) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t5);
            t6 = System.Collections.Generic.CollectionExtensions.GetValueOrDefault<int, object>(units, t3);
            MEM64(x0 + 0x20) = t6;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), t6);
            MEM32(x0 + 0x28) = f0;
            return x0;
            L_1E4F850:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
