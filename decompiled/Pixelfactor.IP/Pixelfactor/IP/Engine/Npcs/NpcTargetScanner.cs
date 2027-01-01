// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Npcs
// TypeDefIndex: 1743
// ============================================================================
namespace Pixelfactor.IP.Engine.Npcs
{
    public class NpcTargetScanner
    {
        // ---- Fields ----
        private float nextTargetScanTime; // 0x10
        private List<AIGroupHostileTarget> hostileTargets; // 0x18
        private float nextTargetListUpdate; // 0x20
        private const float timeBetweenTargetListUpdates = 10;
        private NpcPilot npcPilot; // 0x28
        private int scanProgressIndex; // 0x30
        private int lastScanCount; // 0x34
        private List<Unit> scannedUnitIdCache; // 0x38

        // ---- Methods ----

        // RVA: 0x206AF38 Offset: 0x206AF38
        public void .ctor(NpcPilot npcPilot)
        {
            if ((*(0x3B0B6BB) & 1) != 0) {
                x1 = npcPilot;
                x19 = npcPilot;
                x20 = this;
                x22 = &slot(typeof(System.Collections.Generic.List<AIGroupHostileTarget>));
                goto L_206AF98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIGroupHostileTarget>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<AIGroupHostileTarget>));
            *(0x3B0B6BB) = 1;
            x22 = &slot(typeof(System.Collections.Generic.List<AIGroupHostileTarget>));
            L_206AF98:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_206B02C;
            System.Collections.Generic.List<AIGroupHostileTarget>.ctor(x0);
            this.hostileTargets = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Unit>));
            if (x0 == 0) goto L_206B02C;
            System.Collections.Generic.List<object>.ctor(x0, 0x28);
            this.scannedUnitIdCache = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            System.Object.ctor(this);
            this.npcPilot = npcPilot;
            IL2CPP_WRITE_BARRIER((this + 0x28), npcPilot); // tail call
            return;
            L_206B02C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206B030 Offset: 0x206B030
        public void Update(float elapsedTime)
        {
            Pixelfactor.IP.Engine.Npcs.NpcTargetScanner.UpdateTargetScanning(this, elapsedTime);
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextTargetListUpdate) goto L_206B06C;
            Pixelfactor.IP.Engine.Npcs.NpcTargetScanner.RemoveHostileTargets(this);
            t2 = UnityEngine.Time.get_time();
            this.nextTargetListUpdate = (t2 + ?);
            L_206B06C:
            return;
        }

        // RVA: 0x206B088 Offset: 0x206B088
        public void RemoveHostileTargets()
        {
            if ((*(0x3B0B6BC) & 1) != 0) {
                x19 = this;
                goto L_206B0E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIGroupHostileTarget>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIGroupHostileTarget>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIGroupHostileTarget>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6BC) = 1;
            L_206B0E8:
            if (this.hostileTargets == 0) {
                x0 = this.hostileTargets;
                goto L_206B1A4;
            }
            x0 = this.hostileTargets;
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<AIGroupHostileTarget>.get_Item()));
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = &slot(methodof(System.Collections.Generic.List<AIGroupHostileTarget>.RemoveAt()));
            L_206B10C:
            if (x20 >= MEM32(x0 + 0x18)) goto L_206B1A8;
            System.Collections.Generic.List<AIGroupHostileTarget>.get_Item(x0, x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_206B13C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_206B13C:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) != 0) goto L_206B180;
            t2 = UnityEngine.Time.get_time();
            if (this.hostileTargets == 0) {
                x0 = this.hostileTargets;
                goto L_206B1A4;
            }
            System.Collections.Generic.List<AIGroupHostileTarget>.get_Item(this.hostileTargets, x20);
            if (t2 <= local_14) goto L_206B198;
            L_206B180:
            if (this.hostileTargets == 0) {
                x0 = this.hostileTargets;
                goto L_206B1A4;
            }
            System.Collections.Generic.List<AIGroupHostileTarget>.RemoveAt(this.hostileTargets, x20);
            x20 = (x20 - 1);
            L_206B198:
            if (this.hostileTargets != 0) {
                x0 = this.hostileTargets;
                x20 = (x20 + 1);
                goto L_206B10C;
            }
            x0 = this.hostileTargets;
            L_206B1A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_206B1A8:
            return;
        }

        // RVA: 0x206B1C4 Offset: 0x206B1C4
        public List<AIGroupHostileTarget> get_HostileTargets()
        {
            return this.hostileTargets;
        }

        // RVA: 0x206B1CC Offset: 0x206B1CC
        private float GetIntelMaxAgeOfNonStaticTarget()
        {
            if ((*(0x3B0B6BD) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_206B1F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B6BD) = 1;
            L_206B1F8:
            if (this.npcPilot == 0) goto L_206B2A0;
            if (MEM64(this.npcPilot + 0x58) == 0) {
                x0 = MEM64(this.npcPilot + 0x58);
                goto L_206B2A0;
            }
            t1 = Pixelfactor.IP.Engine.Person.get_IsInActiveSector(MEM64(this.npcPilot + 0x58));
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = t1;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_206B230;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = t1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_206B230:
            if (*(0x3B07B16) != 0) goto L_206B250;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_206B250:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_206B264;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_206B264:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_206B2A0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_206B2A0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) == 0) goto L_206B2A0;
            return x0;
            L_206B2A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206B2A4 Offset: 0x206B2A4
        public void StartScanForTargets()
        {
            if ((*(0x3B0B6BE) & 1) != 0) {
                x19 = this;
                goto L_206B2FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6BE) = 1;
            L_206B2FC:
            this.scanProgressIndex = 0;
            if (this.npcPilot == 0) {
                x0 = this.npcPilot;
                goto L_206B404;
            }
            t1 = Pixelfactor.IP.Engine.NpcPilot.get_Faction(this.npcPilot);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_206B330;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_206B330:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_206B3F0;
            if (this.scannedUnitIdCache == 0) {
                x0 = t2;
                goto L_206B404;
            }
            MEM32(this.scannedUnitIdCache + 0x18) = 0;
            MEM32(this.scannedUnitIdCache + 0x1C) = (MEM32(this.scannedUnitIdCache + 0x1C) + 1);
            if (MEM32(this.scannedUnitIdCache + 0x18) < 1) {
                x2 = MEM32(this.scannedUnitIdCache + 0x18);
                goto L_206B370;
            }
            System.Array.Clear(MEM64(this.scannedUnitIdCache + 0x10), 0, MEM32(this.scannedUnitIdCache + 0x18));
            L_206B370:
            if (this.npcPilot == 0) {
                x0 = this.npcPilot;
                goto L_206B404;
            }
            t3 = Pixelfactor.IP.Engine.NpcPilot.get_Faction(this.npcPilot);
            if (t3 == 0) {
                x0 = t3;
                goto L_206B404;
            }
            if (this.npcPilot == 0) {
                x0 = t3;
                goto L_206B404;
            }
            t4 = Pixelfactor.IP.Engine.NpcPilot.get_Sector(this.npcPilot);
            Pixelfactor.IP.Engine.Npcs.NpcTargetScanner.GetIntelMaxAgeOfNonStaticTarget(this);
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            if (MEM64(t3 + 0xA0) == 0) goto L_206B404;
            Pixelfactor.IP.Engine.Factions.FactionIntel.GetDiscoveredUnitIdsInSectorNonAlloc(MEM64(t3 + 0xA0), t4, this.scannedUnitIdCache, 0);
            if (this.scannedUnitIdCache == 0) goto L_206B404;
            this.lastScanCount = MEM32(this.scannedUnitIdCache + 0x18);
            L_206B3F0:
            return;
            L_206B404:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206B408 Offset: 0x206B408
        private void ProcessScannedTargets(float elapsedTime)
        {
            if ((*(0x3B0B6BF) & 1) != 0) {
                f8 = f0;
                x1 = elapsedTime;
                x19 = this;
                x20 = 0x3b0b000;
                goto L_206B460;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Item()));
            *(0x3B0B6BF) = 1;
            f8 = f0;
            x20 = 0x3b0b000;
            L_206B460:
            local_8 = 0;
            local_0 = 0;
            if ((this.lastScanCount - this.scanProgressIndex) < 1) goto L_206B5EC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = (this.lastScanCount - this.scanProgressIndex);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_206B490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = (this.lastScanCount - this.scanProgressIndex);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_206B490:
            if (*(0x3B067FB) != 0) goto L_206B4B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_206B4B0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_206B4C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_206B4C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_206B608;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PerformanceSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_206B608;
            }
            if (*(0x3B0729D) != 0) {
                f9 = MEM32(t1 + 0x30);
                goto L_206B500;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f9 = MEM32(t1 + 0x30);
            L_206B500:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f9 * f8);
                goto L_206B51C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f9 * f8);
            L_206B51C:
            if (this.npcPilot == 0) {
                x0 = this.npcPilot;
                goto L_206B608;
            }
            t2 = Pixelfactor.IP.Engine.NpcPilot.get_Faction(this.npcPilot);
            if (this.npcPilot == 0) {
                x0 = t2;
                goto L_206B608;
            }
            t3 = Pixelfactor.IP.Engine.NpcPilot.get_Sector(this.npcPilot);
            if (this.npcPilot == 0) {
                x0 = t3;
                goto L_206B608;
            }
            Pixelfactor.IP.Engine.NpcPilot.get_SectorPosition(this.npcPilot);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            if ((x20 < (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8) ? x20 : (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8)) < 1) goto L_206B5EC;
            x1 = this.scanProgressIndex;
            x20 = t2;
            x21 = t3;
            x22 = (x20 < (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8) ? x20 : (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8));
            x23 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List<Unit>.get_Item()));
            L_206B5A0:
            if (this.scannedUnitIdCache == 0) {
                x0 = this.scannedUnitIdCache;
                goto L_206B608;
            }
            if (x1 >= MEM32(this.scannedUnitIdCache + 0x18)) goto L_206B5D8;
            t4 = System.Collections.Generic.List<object>.get_Item(this.scannedUnitIdCache, x1);
            Pixelfactor.IP.Engine.Npcs.NpcTargetScanner.ProcessScannedTarget(this, t4, x20, x21, sp);
            x1 = this.scanProgressIndex;
            L_206B5D8:
            this.scanProgressIndex = (x1 + 1);
            if ((x23 + 1) < x22) {
                x1 = (x1 + 1);
                x23 = (x23 + 1);
                goto L_206B5A0;
            }
            L_206B5EC:
            return;
            L_206B608:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206B844 Offset: 0x206B844
        public void NotifyHostileShipOrStationFound(Unit unit, float distance)
        {
            if ((*(0x3B0B6C0) & 1) != 0) {
                f8 = f0;
                x1 = unit;
                x19 = unit;
                x2 = distance;
                x20 = this;
                goto L_206B8C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIGroupHostileTarget>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIGroupHostileTarget>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIGroupHostileTarget>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIGroupHostileTarget>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6C0) = 1;
            f8 = f0;
            L_206B8C8:
            local_20 = 0;
            local_28 = 0;
            local_18 = 0;
            if (this.hostileTargets == 0) {
                x0 = this.hostileTargets;
                goto L_206B954;
            }
            x0 = this.hostileTargets;
            x21 = 0;
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = &slot(methodof(System.Collections.Generic.List<AIGroupHostileTarget>.set_Item()));
            x25 = &slot(methodof(System.Collections.Generic.List<AIGroupHostileTarget>.Add()));
            x26 = &slot(methodof(System.Collections.Generic.List<AIGroupHostileTarget>.get_Item()));
            x27 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_206B904:
            if (x21 >= MEM32(x0 + 0x18)) goto L_206B958;
            System.Collections.Generic.List<AIGroupHostileTarget>.get_Item(x0, x21);
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_206B934;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_206B934:
            t1 = UnityEngine.Object.op_Equality(x22, unit);
            if ((t1 & 1) != 0) {
                x0 = t1;
                goto L_206B95C;
            }
            if (this.hostileTargets != 0) {
                x0 = this.hostileTargets;
                x21 = (x21 + 1);
                goto L_206B904;
            }
            x0 = this.hostileTargets;
            L_206B954:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_206B958:
            x21 = -1;
            L_206B95C:
            local_20 = 0;
            local_28 = 0;
            local_18 = unit;
            IL2CPP_WRITE_BARRIER((sp + 0x18), unit);
            local_20 = f8;
            t2 = UnityEngine.Time.get_time();
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                f9 = t2;
                goto L_206B990;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            f9 = t2;
            L_206B990:
            if (*(0x3B067FB) != 0) goto L_206B9B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_206B9B0:
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                goto L_206B9C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x0 = MEM64(x27);
            L_206B9C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_206B954;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_206B954;
            }
            local_24 = (f9 + MEM32(t3 + 0x35C));
            if (x21 == 1) {
                x0 = this.hostileTargets;
                goto L_206BA54;
            }
            if (this.hostileTargets == 0) {
                x0 = this.hostileTargets;
                goto L_206B954;
            }
            System.Collections.Generic.List<AIGroupHostileTarget>.get_Item(this.hostileTargets, x21);
            local_20 = (local_58 < 0 ? local_58 : f8);
            local_40 = 0;
            local_30 = unit;
            if (this.hostileTargets == 0) {
                x0 = this.hostileTargets;
                goto L_206B954;
            }
            local_50 = unit;
            local_60 = 0;
            System.Collections.Generic.List<AIGroupHostileTarget>.set_Item(this.hostileTargets, x21, (sp + 0x50));
            goto L_206BAF4;
            L_206BA54:
            local_0 = unit;
            local_10 = 0;
            if (x0 == 0) goto L_206B954;
            local_30 = unit;
            local_40 = 0;
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) goto L_206B954;
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x10 = MEM64(x25);
                goto L_206BAD0;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM64((MEM64(x0 + 0x10) + (MEM64(x0 + 0x18) * 0x18)) + 0x30) = 0;
            MEM64((MEM64(x0 + 0x10) + (MEM64(x0 + 0x18) * 0x18)) + 0x20) = unit;
            IL2CPP_WRITE_BARRIER(((MEM64(x0 + 0x10) + (MEM64(x0 + 0x18) * 0x18)) + 0x20), 0);
            goto L_206BAF4;
            L_206BAD0:
            local_50 = unit;
            local_60 = 0;
            System.Collections.Generic.List<AIGroupHostileTarget>.AddWithResize(x0, (sp + 0x50));
            L_206BAF4:
            if (this.npcPilot == 0) {
                x0 = this.npcPilot;
                goto L_206B954;
            }
            t4 = Pixelfactor.IP.Engine.NpcPilot.get_Faction(this.npcPilot);
            if (t4 == 0) {
                x0 = t4;
                goto L_206B954;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(t4 + 0x1A0);
                goto L_206BB20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(t4 + 0x1A0);
            L_206BB20:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) == 0) goto L_206BB6C;
            if (this.npcPilot == 0) {
                x0 = this.npcPilot;
                goto L_206B954;
            }
            t6 = Pixelfactor.IP.Engine.NpcPilot.get_Faction(this.npcPilot);
            if (t6 == 0) {
                x0 = t6;
                goto L_206B954;
            }
            if (MEM64(t6 + 0x1A0) == 0) {
                x0 = MEM64(t6 + 0x1A0);
                goto L_206B954;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(MEM64(t6 + 0x1A0)) + 0x358))(MEM64(t6 + 0x1A0), this.npcPilot, unit, MEM64(MEM64(MEM64(t6 + 0x1A0)) + 0x360), x4, x5, x6, x7);
            L_206BB6C:
            return;
        }

        // RVA: 0x206BB8C Offset: 0x206BB8C
        private bool get_IsScanInProgress()
        {
            return (this.scanProgressIndex < this.lastScanCount ? 1 : 0);
        }

        // RVA: 0x206B074 Offset: 0x206B074
        private void UpdateTargetScanning(float elapsedTime)
        {
            if (this.scanProgressIndex >= this.lastScanCount) goto L_206B084;
            Pixelfactor.IP.Engine.Npcs.NpcTargetScanner.ProcessScannedTargets(this, elapsedTime); // tail call
            return;
            L_206B084:
            Pixelfactor.IP.Engine.Npcs.NpcTargetScanner.StartTargetScanPeriodically(this); // tail call
            return;
        }

        // RVA: 0x206BC88 Offset: 0x206BC88
        private float GetHostileTargetScanDelay()
        {
            if ((*(0x3B0B6C1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_206BCBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B6C1) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_206BCBC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_206BCCC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_206BCCC:
            if (*(0x3B067FB) != 0) goto L_206BCEC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_206BCEC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_206BD00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_206BD00:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_206BD54;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PerformanceSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (this.npcPilot == 0) {
                x0 = t1;
                goto L_206BD54;
            }
            if (MEM64(this.npcPilot + 0x58) == 0) {
                x0 = MEM64(this.npcPilot + 0x58);
                goto L_206BD54;
            }
            t2 = Pixelfactor.IP.Engine.Person.get_IsInActiveSector(MEM64(this.npcPilot + 0x58));
            if (t1 == 0) {
                x0 = t2;
                goto L_206BD54;
            }
            return t2;
            L_206BD54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206BB9C Offset: 0x206BB9C
        private void StartTargetScanPeriodically()
        {
            if ((*(0x3B0B6C2) & 1) != 0) {
                x19 = this;
                goto L_206BBCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B6C2) = 1;
            L_206BBCC:
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextTargetScanTime) goto L_206BC74;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_206BBF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_206BBF8:
            if (*(0x3B07B16) != 0) goto L_206BC18;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_206BC18:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_206BC2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_206BC2C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_206BC84;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_206BC84;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_206BC84;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x1A) == 0) goto L_206BC58;
            Pixelfactor.IP.Engine.Npcs.NpcTargetScanner.StartScanForTargets(this);
            L_206BC58:
            t2 = Pixelfactor.IP.Engine.Npcs.NpcTargetScanner.GetHostileTargetScanDelay(this);
            t3 = UnityEngine.Time.get_time();
            this.nextTargetScanTime = (t2 + t3);
            L_206BC74:
            return;
            L_206BC84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206B60C Offset: 0x206B60C
        private void ProcessScannedTarget(Unit targetUnit, Faction ourFaction, Sector ourSector, ref Vector3 ourSectorPosition)
        {
            if ((*(0x3B0B6C3) & 1) != 0) {
                x1 = targetUnit;
                x19 = this;
                x2 = ourFaction;
                x20 = targetUnit;
                x21 = ourSectorPosition;
                x22 = ourFaction;
                x23 = ourSector;
                x26 = &slot(typeof(UnityEngine.Object));
                x3 = ourSector;
                x4 = ourSectorPosition;
                goto L_206B684;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Not expecting faction to be null" /* string literal */);
            *(0x3B0B6C3) = 1;
            x26 = &slot(typeof(UnityEngine.Object));
            L_206B684:
            local_8 = 0;
            local_0 = 0;
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_206B69C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_206B69C:
            t1 = UnityEngine.Object.op_Equality(ourFaction, 0);
            if ((t1 & 1) == 0) goto L_206B6E8;
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = this.npcPilot;
                x20 = &slot("Not expecting faction to be null" /* string literal */);
                goto L_206B6D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = this.npcPilot;
            x20 = &slot("Not expecting faction to be null" /* string literal */);
            L_206B6D4:
            UnityEngine.Debug.LogError(MEM64(x20), x19);
            goto L_206B824;
            L_206B6E8:
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_206B6F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_206B6F8:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_206B824;
            if (x20 == 0) {
                x0 = t2;
                goto L_206B840;
            }
            if (MEM8(x20 + 0x30) == 0) goto L_206B824;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x24 = MEM64(x20 + 0xA8);
                goto L_206B72C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x24 = MEM64(x20 + 0xA8);
            L_206B72C:
            t3 = UnityEngine.Object.op_Inequality(x24, ourFaction);
            if ((t3 & 1) == 0) goto L_206B824;
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x25 = MEM64(x20 + 0x20);
                goto L_206B754;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x25 = MEM64(x20 + 0x20);
            L_206B754:
            t4 = UnityEngine.Object.op_Equality(x25, ourSector);
            if ((t4 & 1) == 0) goto L_206B824;
            t5 = Pixelfactor.IP.Engine.Unit.IsTargettable(x20, ourFaction);
            if ((t5 & 1) == 0) goto L_206B824;
            t6 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x1B8))(x20, MEM64(MEM64(x20) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_206B7A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_206B7A4:
            t7 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t7 & 1) == 0) goto L_206B7CC;
            if (ourFaction == 0) {
                x0 = t7;
                goto L_206B840;
            }
            Pixelfactor.IP.Engine.Factions.Faction.CreateAttitudeIfNone(ourFaction, x24);
            L_206B7CC:
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) goto L_206B7E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_206B7E4:
            t8 = Pixelfactor.IP.Engine.UnitExtensions.IsStationOrShip(x20);
            if ((t8 & 1) == 0) goto L_206B824;
            if (ourFaction == 0) {
                x0 = t8;
                goto L_206B840;
            }
            t9 = Pixelfactor.IP.Engine.Factions.Faction.IsHostileTo(ourFaction, x20);
            if ((t9 & 1) == 0) goto L_206B824;
            Pixelfactor.IP.Engine.Npcs.NpcTargetScanner.GetDistance2D(ourSectorPosition, sp);
            Pixelfactor.IP.Engine.Npcs.NpcTargetScanner.NotifyHostileShipOrStationFound(x19, x20, x2);
            L_206B824:
            return;
            L_206B840:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206BDD4 Offset: 0x206BDD4
        private static float GetDistance2D(Vector3 ourPosition, Vector3 targetPosition)
        {
            if (*(0x3B067AE) != 0) {
                f10 = f2;
                f11 = f0;
                f8 = f5;
                f9 = f3;
                x1 = targetPosition;
                goto L_206BE10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067AE) = 1;
            f10 = f2;
            f11 = f0;
            f8 = f5;
            f9 = f3;
            L_206BE10:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f10 - f8);
                f9 = (f11 - f9);
                x0 = typeof(System.Math);
                goto L_206BE30;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f10 - f8);
            f9 = (f11 - f9);
            L_206BE30:
            return x0;
        }

        // RVA: 0x206BD58 Offset: 0x206BD58
        private static float GetDistance2D(ref Vector3 ourPosition, ref Vector3 targetPosition)
        {
            if (*(0x3B067AE) != 0) {
                f10 = MEM32(targetPosition);
                f11 = MEM32(targetPosition + 0x8);
                f8 = MEM32(ourPosition);
                f9 = MEM32(ourPosition + 0x8);
                x1 = targetPosition;
                goto L_206BD94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067AE) = 1;
            f10 = MEM32(targetPosition);
            f11 = MEM32(targetPosition + 0x8);
            f8 = MEM32(ourPosition);
            f9 = MEM32(ourPosition + 0x8);
            L_206BD94:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f8 - f10);
                f8 = (f9 - f11);
                x0 = typeof(System.Math);
                goto L_206BDB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f8 - f10);
            f8 = (f9 - f11);
            L_206BDB4:
            return x0;
        }
    }
}
