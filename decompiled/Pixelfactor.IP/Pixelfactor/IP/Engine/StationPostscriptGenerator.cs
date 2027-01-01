// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1421
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class StationPostscriptGenerator
    {
        // ---- Fields ----
        private static char[] alphaBet; // 0x0
        private static StringBuilder stringBuilder; // 0x8

        // ---- Methods ----

        // RVA: 0x1FE5818 Offset: 0x1FE5818
        public static string GetName(int stationTypeIndex)
        {
            if ((*(0x3B0B361) & 1) != 0) {
                x19 = stationTypeIndex;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.StationPostscriptGenerator));
                goto L_1FE5850;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.StationPostscriptGenerator));
            *(0x3B0B361) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.StationPostscriptGenerator));
            L_1FE5850:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FE5864;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FE5864:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1FE5978;
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FE5978;
            }
            System.Text.StringBuilder.set_Length(MEM64(MEM64(x0 + 0xB8) + 0x8), 0);
            if (MEM64(MEM64(MEM64(x20) + 0xB8)) == 0) {
                x0 = MEM64(x20);
                goto L_1FE5978;
            }
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x19 = (stationTypeIndex - ((stationTypeIndex / (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) * MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18))) * (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) * MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18))));
                x22 = MEM32(MEM64(MEM64(MEM64(x20) + 0xB8)) + 0x18);
                x8 = MEM64(MEM64(x20) + 0xB8);
                goto L_1FE58BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = (stationTypeIndex - ((stationTypeIndex / (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) * MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18))) * (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) * MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18))));
            x22 = MEM32(MEM64(MEM64(MEM64(x20) + 0xB8)) + 0x18);
            x8 = MEM64(MEM64(x20) + 0xB8);
            L_1FE58BC:
            if (x19 >= x22) goto L_1FE58D4;
            if (MEM64(x8) == 0) goto L_1FE5978;
            x10 = MEM32(MEM64(x8) + 0x18);
            x9 = MEM64(x8);
            goto L_1FE5920;
            L_1FE58D4:
            if (MEM64(x8) == 0) goto L_1FE5978;
            if ((x19 / MEM32(MEM64(x8) + 0x18)) >= MEM32(MEM64(x8) + 0x18)) goto L_1FE597C;
            if (MEM64(x8 + 0x8) == 0) {
                x0 = MEM64(x8 + 0x8);
                goto L_1FE5978;
            }
            t1 = System.Text.StringBuilder.Append(MEM64(x8 + 0x8), MEM16((MEM64(x8) + (x19 / MEM32(MEM64(x8) + 0x18))) + 0x20));
            if (MEM64(MEM64(MEM64(x20) + 0xB8)) == 0) {
                x0 = t1;
                goto L_1FE5978;
            }
            x0 = t1;
            x10 = MEM32(MEM64(MEM64(MEM64(x20) + 0xB8)) + 0x18);
            x19 = (x19 - ((x19 / MEM32(MEM64(MEM64(MEM64(x20) + 0xB8)) + 0x18)) * MEM32(MEM64(MEM64(MEM64(x20) + 0xB8)) + 0x18)));
            x8 = MEM64(MEM64(x20) + 0xB8);
            x9 = MEM64(MEM64(MEM64(x20) + 0xB8));
            L_1FE5920:
            if (x19 >= x10) goto L_1FE597C;
            if (MEM64(x8 + 0x8) == 0) {
                x0 = MEM64(x8 + 0x8);
                goto L_1FE5978;
            }
            System.Text.StringBuilder.Append(MEM64(x8 + 0x8), MEM16((x9 + x19) + 0x20));
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FE5954;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FE5954:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_1FE5978;
            }
            goto MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8)) + 0x168); // indirect jump / switch
            L_1FE5978:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE597C:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1FE5980 Offset: 0x1FE5980
        private static void .cctor()
        {
            if ((*(0x3B0B362) & 1) != 0) {
                x20 = &slot("ABCDEFGHIJKLMNOPQRSTUVWXYZ" /* string literal */);
                goto L_1FE59C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.StationPostscriptGenerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Text.StringBuilder));
            IL2CPP_RUNTIME_CLASS_INIT("ABCDEFGHIJKLMNOPQRSTUVWXYZ" /* string literal */);
            *(0x3B0B362) = 1;
            x20 = &slot("ABCDEFGHIJKLMNOPQRSTUVWXYZ" /* string literal */);
            L_1FE59C8:
            if (MEM64(x20) == 0) {
                x0 = MEM64(x20);
                goto L_1FE5A38;
            }
            t1 = System.String.ToCharArray(MEM64(x20));
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.StationPostscriptGenerator) + 0xB8)) = t1;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.StationPostscriptGenerator) + 0xB8), t1);
            il2cpp_helper_0xB0EBB0(typeof(System.Text.StringBuilder));
            if (x0 == 0) goto L_1FE5A38;
            System.Text.StringBuilder.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.StationPostscriptGenerator) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(typeof(Pixelfactor.IP.Engine.StationPostscriptGenerator) + 0xB8) + 0x8), x0); // tail call
            return;
            L_1FE5A38:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
