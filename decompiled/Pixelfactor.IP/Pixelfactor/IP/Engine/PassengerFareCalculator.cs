// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1336
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public static class PassengerFareCalculator
    {
        // ---- Methods ----

        // RVA: 0x1FBAFEC Offset: 0x1FBAFEC
        public static int CalculateFare(Unit source, Unit destination, int passengerCount, PassengerFareSettings settings)
        {
            if ((*(0x3B0B1F2) & 1) != 0) {
                x1 = destination;
                x19 = settings;
                x2 = passengerCount;
                x20 = destination;
                x21 = passengerCount;
                x22 = source;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x3 = settings;
                goto L_1FBB080;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Could not determine passenger fare. Could not determine distance from unit {0} to unit {1}" /* string literal */);
            *(0x3B0B1F2) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FBB080:
            local_18 = 0;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1FBB094;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1FBB094:
            if (*(0x3B067FB) != 0) goto L_1FBB0B4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FBB0B4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1FBB0C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1FBB0C8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FBB2B4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200);
                goto L_1FBB2B4;
            }
            t1 = Pixelfactor.IP.Engine.StationDistanceCalculator.GetDistance(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x200), source, destination);
            local_18 = t1;
            if (settings == 0) {
                x0 = t1;
                goto L_1FBB2B4;
            }
            if ((t1 & 0xff) == 0) {
                f8 = MEM32(settings + 0x2C);
                goto L_1FBB12C;
            }
            t2 = System.Nullable<float>.get_Value((sp + 0x18));
            if (destination != 0) {
                f0 = ((t2 * MEM32(settings + 0x1C)) + (float)(MEM32(settings + 0x18)));
                f8 = MEM32(settings + 0x2C);
                goto L_1FBB1E8;
            }
            goto L_1FBB2B4;
            L_1FBB12C:
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (x0 == 0) goto L_1FBB2B4;
            if (source == 0) {
                x23 = x0;
                goto L_1FBB160;
            }
            il2cpp_helper_0xB0EA84(source);
            if (x0 == 0) goto L_1FBB2BC;
            x23 = x0;
            L_1FBB160:
            if (MEM32(x23 + 0x18) == 0) goto L_1FBB2B8;
            MEM64(x23 + 0x20) = source;
            IL2CPP_WRITE_BARRIER((x23 + 0x20), source);
            if (destination == 0) goto L_1FBB190;
            il2cpp_helper_0xB0EA84(destination);
            if (x0 == 0) goto L_1FBB2BC;
            L_1FBB190:
            if (MEM32(x23 + 0x18) <= 1) goto L_1FBB2B8;
            MEM64(x23 + 0x28) = destination;
            IL2CPP_WRITE_BARRIER((x23 + 0x28), destination);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x22 = &slot("Could not determine passenger fare. Could not determine distance from unit {0} to unit {1}" /* string literal */);
                goto L_1FBB1CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x22 = &slot("Could not determine passenger fare. Could not determine distance from unit {0} to unit {1}" /* string literal */);
            L_1FBB1CC:
            UnityEngine.Debug.LogErrorFormat(MEM64(x22), x23);
            if (destination == 0) goto L_1FBB2B4;
            f0 = (float)(MEM32(settings + 0x18));
            L_1FBB1E8:
            if (MEM64(destination + 0x20) == 0) goto L_1FBB2B4;
            if (MEM32(MEM64(destination + 0x20) + 0xC0) >= 0) {
                f8 = ((f8 * (float)(passengerCount)) * f0);
                f9 = ?;
                x8 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_1FBB230;
            }
            f8 = (((f8 * (float)(passengerCount)) * f0) + ((((f8 * (float)(passengerCount)) * f0) * (? - (MEM32(MEM64(destination + 0x20) + 0xC0) + MEM32(MEM64(destination + 0x20) + 0xC0)))) * MEM32(settings + 0x30)));
            f9 = ?;
            x8 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_1FBB230:
            if (MEM32(MEM64(x8) + 0xE0) != 0) goto L_1FBB240;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x8));
            L_1FBB240:
            t3 = Pixelfactor.IP.Engine.UnitExtensions.IsShip(destination);
            if ((t3 & 1) == 0) goto L_1FBB258;
            f8 = (f8 * MEM32(settings + 0x34));
            L_1FBB258:
            UnityEngine.Random.get_value();
            t4 = powf(f0, MEM32(settings + 0x28));
            t5 = Pixelfactor.Maths.RoundToInt(MEM32(settings + 0x20), 0);
            return t5;
            L_1FBB2B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FBB2B8:
            il2cpp_helper_0xB0EBC8(x0);
            L_1FBB2BC:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }
    }
}
