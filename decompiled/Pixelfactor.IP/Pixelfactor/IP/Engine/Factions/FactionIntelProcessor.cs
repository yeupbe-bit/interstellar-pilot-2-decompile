// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1981
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionIntelProcessor
    {
        // ---- Fields ----
        private Queue<FactionIntelProcessor.QueueItem> scanQueue; // 0x10
        private Dictionary<int, float> queuedUnitIdsWithDistance; // 0x18
        private Faction faction; // 0x20

        // ---- Methods ----

        // RVA: 0x20F9958 Offset: 0x20F9958
        public void .ctor(Faction faction)
        {
            if ((*(0x3B0BC2D) & 1) != 0) {
                x1 = faction;
                x19 = faction;
                x20 = this;
                x22 = &slot(typeof(System.Collections.Generic.Queue<FactionIntelProcessor.QueueItem>));
                goto L_20F99B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<FactionIntelProcessor.QueueItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<FactionIntelProcessor.QueueItem>));
            *(0x3B0BC2D) = 1;
            x22 = &slot(typeof(System.Collections.Generic.Queue<FactionIntelProcessor.QueueItem>));
            L_20F99B8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_20F9A50;
            System.Collections.Generic.Queue<FactionIntelProcessor.QueueItem>.ctor(x0, 0x1e);
            this.scanQueue = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, float>));
            if (x0 == 0) goto L_20F9A50;
            System.Collections.Generic.Dictionary<int, float>.ctor(x0, 0x1e);
            this.queuedUnitIdsWithDistance = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            System.Object.ctor(this);
            this.faction = faction;
            IL2CPP_WRITE_BARRIER((this + 0x20), faction); // tail call
            return;
            L_20F9A50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F9A54 Offset: 0x20F9A54
        public void Update()
        {
            if ((*(0x3B0BC2E) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20F9A94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<FactionIntelProcessor.QueueItem>.get_Count()));
            *(0x3B0BC2E) = 1;
            L_20F9A94:
            if (this.scanQueue == 0) goto L_20F9BB4;
            if (MEM32(this.scanQueue + 0x20) < 1) goto L_20F9BA0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = MEM32(this.scanQueue + 0x20);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20F9AC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = MEM32(this.scanQueue + 0x20);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20F9AC0:
            if (*(0x3B067FB) != 0) goto L_20F9AE0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20F9AE0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20F9AF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20F9AF4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20F9BB4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PerformanceSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_20F9BB4;
            }
            t2 = UnityEngine.Time.get_deltaTime();
            if (*(0x3B0729D) != 0) {
                f8 = t2;
                f9 = (float)(MEM32(t1 + 0x70));
                goto L_20F9B40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = t2;
            f9 = (float)(MEM32(t1 + 0x70));
            L_20F9B40:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f8 * f9);
                goto L_20F9B5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f8 * f9);
            L_20F9B5C:
            if ((x20 < (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) ? x20 : (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9)) < 1) goto L_20F9BA0;
            x20 = (x20 < (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) ? x20 : (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9));
            x21 = 0;
            L_20F9B8C:
            Pixelfactor.IP.Engine.Factions.FactionIntelProcessor.ScanNextInQueue(this);
            if ((x21 + 1) < x20) {
                x21 = (x21 + 1);
                goto L_20F9B8C;
            }
            L_20F9BA0:
            return;
            L_20F9BB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F7680 Offset: 0x20F7680
        public void QueueUnitForProcessing(Unit detectedUnit, Unit scannerUnit)
        {
            if ((*(0x3B0BC2F) & 1) != 0) {
                x0 = this;
                x1 = detectedUnit;
                x19 = scannerUnit;
                x2 = scannerUnit;
                x20 = detectedUnit;
                x21 = this;
                x22 = 0x3b0b000;
                goto L_20F76E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, float>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, float>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<FactionIntelProcessor.QueueItem>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<FactionIntelProcessor.QueueItem>.get_Count()));
            *(0x3B0BC2F) = 1;
            x22 = 0x3b0b000;
            L_20F76E4:
            local_38 = 0;
            local_30 = 0;
            local_28 = 0;
            local_20 = 0;
            local_1c = 0;
            if (detectedUnit == 0) goto L_20F783C;
            t1 = INDIRECT_CALL(MEM64(MEM64(detectedUnit) + 0x1B8))(detectedUnit, MEM64(MEM64(detectedUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_30 = f0;
            local_38 = f1;
            local_38 = f2;
            if (scannerUnit == 0) {
                x0 = t1;
                goto L_20F783C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(scannerUnit) + 0x1B8))(scannerUnit, MEM64(MEM64(scannerUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_20 = f0;
            local_28 = f1;
            local_28 = f2;
            t3 = Pixelfactor.Maths.GetDistanceIgnoreY((sp + 0x30), (sp + 0x20));
            if (this.scanQueue == 0) goto L_20F783C;
            if (MEM32(this.scanQueue + 0x20) >= 0x3e9) {
                f8 = t3;
                goto L_20F780C;
            }
            if (this.queuedUnitIdsWithDistance == 0) {
                x0 = this.queuedUnitIdsWithDistance;
                goto L_20F783C;
            }
            t4 = System.Collections.Generic.Dictionary<int, float>.TryGetValue(this.queuedUnitIdsWithDistance, MEM32(detectedUnit + 0xD8), (sp + 0x1c));
            if (t3 < 0) {
                f8 = t3;
                goto L_20F7788;
            }
            if ((t4 & 1) != 0) goto L_20F7824;
            f8 = t3;
            L_20F7788:
            if (this.queuedUnitIdsWithDistance == 0) {
                x0 = this.queuedUnitIdsWithDistance;
                goto L_20F783C;
            }
            System.Collections.Generic.Dictionary<int, float>.set_Item(this.queuedUnitIdsWithDistance, MEM32(detectedUnit + 0xD8), methodof(System.Collections.Generic.Dictionary<int, float>.set_Item()));
            local_8 = 0;
            local_10 = 0;
            local_0 = detectedUnit;
            IL2CPP_WRITE_BARRIER(sp, detectedUnit);
            local_8 = scannerUnit;
            IL2CPP_WRITE_BARRIER((sp + 8), scannerUnit);
            local_10 = f8;
            if (this.scanQueue == 0) goto L_20F783C;
            local_40 = detectedUnit;
            local_50 = f8;
            System.Collections.Generic.Queue<FactionIntelProcessor.QueueItem>.Enqueue(this.scanQueue, (sp + 0x40));
            goto L_20F7824;
            L_20F780C:
            Pixelfactor.IP.Engine.Factions.FactionIntelProcessor.ProcessScannedItem(x21, detectedUnit, scannerUnit, 1, x4);
            L_20F7824:
            return;
            L_20F783C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F9BB8 Offset: 0x20F9BB8
        private void ScanNextInQueue()
        {
            if ((*(0x3B0BC30) & 1) != 0) {
                x19 = this;
                goto L_20F9BF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, float>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<FactionIntelProcessor.QueueItem>.Dequeue()));
            *(0x3B0BC30) = 1;
            L_20F9BF8:
            if (this.scanQueue == 0) {
                x0 = this.scanQueue;
                goto L_20F9C6C;
            }
            t1 = System.Collections.Generic.Queue<FactionIntelProcessor.QueueItem>.Dequeue(this.scanQueue);
            if (0x3b0b000 == 0) {
                x0 = t1;
                goto L_20F9C6C;
            }
            if (this.queuedUnitIdsWithDistance == 0) {
                x0 = this.queuedUnitIdsWithDistance;
                goto L_20F9C6C;
            }
            System.Collections.Generic.Dictionary<int, float>.Remove(this.queuedUnitIdsWithDistance, *(0x3B0B0D8));
            Pixelfactor.IP.Engine.Factions.FactionIntelProcessor.ProcessScannedItem(this, 0x3b0b000, x21, 1, x4);
            return;
            L_20F9C6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F9CC0 Offset: 0x20F9CC0
        public static bool IsTargetOutOfDetectionRange(Unit scanner, Unit unit, float dist)
        {
            if (unit == 0) {
                x0 = scanner;
                x1 = unit;
                x2 = dist;
                goto L_20F9D00;
            }
            if (scanner == 0) goto L_20F9D00;
            if (MEM64(scanner + 0x88) == 0) goto L_20F9D00;
            return ((((MEM32(unit + 0x3C) + MEM32(MEM64(scanner + 0x88) + 0x150)) + MEM32(unit + 0x60)) + MEM32(scanner + 0x60)) < 0 ? 1 : 0);
            L_20F9D00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F7B38 Offset: 0x20F7B38
        public void ProcessScannedItem(Unit unit, Unit scanner, float dist, bool callOnNewUnitScanned = True)
        {
            if ((*(0x3B0BC31) & 1) != 0) {
                f8 = f0;
                x1 = unit;
                x19 = unit;
                x2 = scanner;
                x20 = scanner;
                x21 = dist;
                x22 = this;
                x25 = &slot(typeof(UnityEngine.Object));
                x3 = dist;
                x4 = callOnNewUnitScanned;
                goto L_20F7B98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC31) = 1;
            f8 = f0;
            x25 = &slot(typeof(UnityEngine.Object));
            L_20F7B98:
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20F7BA8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20F7BA8:
            t1 = UnityEngine.Object.op_Equality(unit, 0);
            if ((t1 & 1) != 0) goto L_20F7DE8;
            if (unit == 0) {
                x0 = t1;
                goto L_20F7E04;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(unit + 0xA8);
                goto L_20F7BD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(unit + 0xA8);
            L_20F7BD4:
            t2 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t2 & 1) == 0) goto L_20F7BF8;
            if (MEM64(unit + 0xA8) == 0) {
                x0 = t2;
                goto L_20F7E04;
            }
            if (MEM8(MEM64(unit + 0xA8) + 0x60) != 0) goto L_20F7DE8;
            L_20F7BF8:
            t3 = Pixelfactor.IP.Engine.Unit.get_IsFullyCloaked(unit);
            if ((t3 & 1) == 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x24 = 0x3b07000;
                goto L_20F7C78;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                x24 = 0x3b07000;
                goto L_20F7C24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            x24 = 0x3b07000;
            L_20F7C24:
            if (MEM8(x24 + 0xB16) != 0) goto L_20F7C40;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_20F7C40:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20F7C54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20F7C54:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20F7E04;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20F7E04;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_20F7E04;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x47) == 0) goto L_20F7DE8;
            L_20F7C78:
            t4 = UnityEngine.Time.get_time();
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f10 = MEM32(unit + 0x40);
                f9 = t4;
                goto L_20F7C98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f10 = MEM32(unit + 0x40);
            f9 = t4;
            L_20F7C98:
            if (MEM8(x24 + 0xB16) != 0) goto L_20F7CB4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x24 + 0xB16) = 1;
            L_20F7CB4:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20F7CC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20F7CC8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20F7E04;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20F7E04;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_20F7E04;
            if (f9 < 0) goto L_20F7DE8;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_20F7D04;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_20F7D04:
            t5 = UnityEngine.Object.op_Inequality(scanner, 0);
            if ((t5 & 1) == 0) goto L_20F7DE8;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(unit + 0xA8);
                x24 = this.faction;
                goto L_20F7D30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(unit + 0xA8);
            x24 = this.faction;
            L_20F7D30:
            t6 = UnityEngine.Object.op_Inequality(x23, x24);
            if ((t6 & 1) == 0) goto L_20F7DE8;
            if (scanner == 0) {
                x0 = t6;
                goto L_20F7E04;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(unit + 0x20);
                x24 = MEM64(scanner + 0x20);
                goto L_20F7D60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(unit + 0x20);
            x24 = MEM64(scanner + 0x20);
            L_20F7D60:
            t7 = UnityEngine.Object.op_Equality(x23, x24);
            if ((t7 & 1) == 0) goto L_20F7DE8;
            t8 = Pixelfactor.IP.Engine.Factions.FactionIntelProcessor.IsTargetOutOfDetectionRange(scanner, unit, x2);
            if ((t8 & 1) != 0) goto L_20F7DE8;
            if (this.faction == 0) {
                x0 = t8;
                goto L_20F7E04;
            }
            if (MEM64(this.faction + 0xA0) == 0) {
                x0 = MEM64(this.faction + 0xA0);
                goto L_20F7E04;
            }
            t9 = Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(this.faction + 0xA0), unit, 1);
            if (t9 == 3) goto L_20F7DE8;
            if ((dist & 1) == 0) goto L_20F7DE8;
            if (this.faction == 0) {
                x0 = t9;
                goto L_20F7E04;
            }
            if (MEM64(this.faction + 0x90) == 0) {
                x0 = MEM64(this.faction + 0x90);
                x3 = t9;
                goto L_20F7E04;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntelScanner.OnNewUnitScanned(MEM64(this.faction + 0x90), scanner, unit, t9); // tail call
            return;
            L_20F7DE8:
            return;
            L_20F7E04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20F9FD4 Offset: 0x20F9FD4
        internal void ProcessAll()
        {
            if ((*(0x3B0BC32) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20FA00C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<FactionIntelProcessor.QueueItem>.get_Count()));
            *(0x3B0BC32) = 1;
            goto L_20FA00C;
            L_20FA004:
            Pixelfactor.IP.Engine.Factions.FactionIntelProcessor.ScanNextInQueue(this);
            L_20FA00C:
            if (this.scanQueue == 0) goto L_20FA02C;
            if (MEM32(this.scanQueue + 0x20) > 0) goto L_20FA004;
            return;
            L_20FA02C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
