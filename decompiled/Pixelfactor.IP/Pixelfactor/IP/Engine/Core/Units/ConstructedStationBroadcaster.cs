// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Core.Units
// TypeDefIndex: 2179
// ============================================================================
namespace Pixelfactor.IP.Engine.Core.Units
{
    public static class ConstructedStationBroadcaster
    {
        // ---- Methods ----

        // RVA: 0x21312B8 Offset: 0x21312B8
        public static void Broadcast(Unit unit)
        {
            if ((*(0x3B0BE24) & 1) != 0) {
                x0 = unit;
                x19 = unit;
                goto L_21312E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0BE24) = 1;
            L_21312E4:
            if (unit == 0) goto L_2131378;
            t1 = Pixelfactor.IP.Engine.Core.Units.ConstructedStationBroadcaster.StationTypeNeedsBroadcasting(unit);
            if ((t1 & 1) == 0) goto L_213136C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_213130C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_213130C:
            if (*(0x3B067FB) != 0) goto L_213132C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_213132C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2131340;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2131340:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2131378;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x20) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x20);
                goto L_2131378;
            }
            Pixelfactor.IP.Engine.Broadcasting.Broadcaster.BroadcastConstructedStation(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x20), unit, 3, 0); // tail call
            return;
            L_213136C:
            return;
            L_2131378:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213137C Offset: 0x213137C
        public static bool StationTypeNeedsBroadcasting(Unit unit)
        {
            if ((*(0x3B0BE25) & 1) != 0) {
                x19 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_21313B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BE25) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_21313B0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21313C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21313C0:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.IsMinorStation(unit);
            if ((t1 & 1) != 0) goto L_21313FC;
            if (unit == 0) {
                x0 = t1;
                goto L_2131418;
            }
            if (MEM64(unit + 0xE0) == 0) {
                x0 = t1;
                goto L_2131418;
            }
            if (MEM32(MEM64(unit + 0xE0) + 0x38) == 0x400) goto L_21313FC;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = t1;
                goto L_2131418;
            }
            if (MEM32(MEM64(unit + 0xA8) + 0x1B4) != 0x40) {
                x8 = MEM32(MEM64(unit + 0xA8) + 0x1B4);
                goto L_213140C;
            }
            L_21313FC:
            x0 = 0;
            L_2131400:
            return x0;
            L_213140C:
            x0 = (x8 != 0x800 ? 1 : 0);
            goto L_2131400;
            L_2131418:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
