// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Npcs
// TypeDefIndex: 1736
// ============================================================================
namespace Pixelfactor.IP.Engine.Npcs
{
    public class FleetTargetScanner
    {
        // ---- Fields ----
        private float nextTargetScanTime; // 0x10
        private List<AIGroupHostileTarget> hostileTargets; // 0x18
        private List<AIGroupHostileTarget> hostileTargetsStaging; // 0x20
        private const float timeBetweenTargetListUpdates = 10;
        private Fleet fleet; // 0x28
        private int scanProgressIndex; // 0x30
        private int lastScanCount; // 0x34
        private List<Unit> scannedUnitIdCache; // 0x38

        // ---- Methods ----

        // RVA: 0x2068048 Offset: 0x2068048
        public void .ctor(Fleet fleet)
        {
            if ((*(0x3B0B6A2) & 1) != 0) {
                x1 = fleet;
                x19 = fleet;
                x20 = this;
                x22 = &slot(typeof(System.Collections.Generic.List<AIGroupHostileTarget>));
                goto L_20680A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIGroupHostileTarget>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Unit>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<AIGroupHostileTarget>));
            *(0x3B0B6A2) = 1;
            x22 = &slot(typeof(System.Collections.Generic.List<AIGroupHostileTarget>));
            L_20680A8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2068164;
            System.Collections.Generic.List<AIGroupHostileTarget>.ctor(x0);
            this.hostileTargets = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2068164;
            System.Collections.Generic.List<AIGroupHostileTarget>.ctor(x0);
            this.hostileTargetsStaging = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Unit>));
            if (x0 == 0) goto L_2068164;
            System.Collections.Generic.List<object>.ctor(x0, 0x28);
            this.scannedUnitIdCache = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            System.Object.ctor(this);
            this.fleet = fleet;
            IL2CPP_WRITE_BARRIER((this + 0x28), fleet); // tail call
            return;
            L_2068164:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2068168 Offset: 0x2068168
        public void Update(float elapsedTime)
        {
        }

        // RVA: 0x20681B4 Offset: 0x20681B4
        public List<AIGroupHostileTarget> get_HostileTargets()
        {
            return this.hostileTargets;
        }

        // RVA: 0x20681BC Offset: 0x20681BC
        private float GetIntelMaxAgeOfNonStaticTarget()
        {
            if ((*(0x3B0B6A3) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20681E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B6A3) = 1;
            L_20681E8:
            if (this.fleet == 0) goto L_206827C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = MEM8(this.fleet + 0x18);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_206820C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = MEM8(this.fleet + 0x18);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_206820C:
            if (*(0x3B07B16) != 0) goto L_206822C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_206822C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2068240;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2068240:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_206827C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_206827C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) == 0) goto L_206827C;
            return x0;
            L_206827C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2068280 Offset: 0x2068280
        public void StartScanForTargets()
        {
            if ((*(0x3B0B6A4) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20682E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIGroupHostileTarget>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<float>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6A4) = 1;
            L_20682E4:
            this.scanProgressIndex = 0;
            if (this.hostileTargetsStaging == 0) goto L_20683F4;
            MEM32(this.hostileTargetsStaging + 0x18) = 0;
            MEM32(this.hostileTargetsStaging + 0x1C) = (MEM32(this.hostileTargetsStaging + 0x1C) + 1);
            if (MEM32(this.hostileTargetsStaging + 0x18) < 1) {
                x2 = MEM32(this.hostileTargetsStaging + 0x18);
                goto L_2068314;
            }
            System.Array.Clear(MEM64(this.hostileTargetsStaging + 0x10), 0, MEM32(this.hostileTargetsStaging + 0x18));
            L_2068314:
            if (this.fleet == 0) goto L_20683F4;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.fleet + 0x148);
                goto L_2068338;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.fleet + 0x148);
            L_2068338:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20683E0;
            if (this.scannedUnitIdCache == 0) {
                x0 = t1;
                goto L_20683F4;
            }
            MEM32(this.scannedUnitIdCache + 0x18) = 0;
            MEM32(this.scannedUnitIdCache + 0x1C) = (MEM32(this.scannedUnitIdCache + 0x1C) + 1);
            if (MEM32(this.scannedUnitIdCache + 0x18) < 1) {
                x0 = t1;
                x2 = MEM32(this.scannedUnitIdCache + 0x18);
                goto L_2068378;
            }
            System.Array.Clear(MEM64(this.scannedUnitIdCache + 0x10), 0, MEM32(this.scannedUnitIdCache + 0x18));
            L_2068378:
            if (this.fleet == 0) goto L_20683F4;
            if (MEM64(this.fleet + 0x148) == 0) goto L_20683F4;
            Pixelfactor.IP.Engine.Npcs.FleetTargetScanner.GetIntelMaxAgeOfNonStaticTarget(this);
            local_8 = 0;
            System.Nullable<float>.ctor((sp + 8), methodof(System.Nullable<float>..ctor()));
            if (MEM64(MEM64(this.fleet + 0x148) + 0xA0) == 0) goto L_20683F4;
            Pixelfactor.IP.Engine.Factions.FactionIntel.GetDiscoveredUnitIdsInSectorNonAlloc(MEM64(MEM64(this.fleet + 0x148) + 0xA0), MEM64(this.fleet + 0x20), this.scannedUnitIdCache, 0);
            if (this.scannedUnitIdCache == 0) goto L_20683F4;
            this.lastScanCount = MEM32(this.scannedUnitIdCache + 0x18);
            L_20683E0:
            return;
            L_20683F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20683F8 Offset: 0x20683F8
        public void PerformScanImmediate()
        {
            Pixelfactor.IP.Engine.Npcs.FleetTargetScanner.StartScanForTargets(this);
            if (this.scanProgressIndex >= this.lastScanCount) {
                x19 = this;
                goto L_2068434;
            }
            f8 = *(0x2ADDD84);
            L_206841C:
            Pixelfactor.IP.Engine.Npcs.FleetTargetScanner.ProcessScannedTargets(this, x1);
            if (this.scanProgressIndex < this.lastScanCount) goto L_206841C;
            L_2068434:
            Pixelfactor.IP.Engine.Npcs.FleetTargetScanner.OnScanFinished(this); // tail call
            return;
        }

        // RVA: 0x2068444 Offset: 0x2068444
        private void ProcessScannedTargets(float elapsedTime)
        {
            if ((*(0x3B0B6A5) & 1) != 0) {
                f8 = f0;
                x1 = elapsedTime;
                x19 = this;
                x20 = 0x3b0b000;
                goto L_206849C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.get_Item()));
            *(0x3B0B6A5) = 1;
            f8 = f0;
            x20 = 0x3b0b000;
            L_206849C:
            local_8 = 0;
            local_0 = 0;
            if ((this.lastScanCount - this.scanProgressIndex) < 1) goto L_2068604;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = (this.lastScanCount - this.scanProgressIndex);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20684CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = (this.lastScanCount - this.scanProgressIndex);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20684CC:
            if (*(0x3B067FB) != 0) goto L_20684EC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20684EC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2068500;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2068500:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2068620;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PerformanceSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_2068620;
            }
            if (*(0x3B0729D) != 0) {
                f9 = MEM32(t1 + 0x30);
                goto L_206853C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f9 = MEM32(t1 + 0x30);
            L_206853C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f9 * f8);
                goto L_2068558;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f9 * f8);
            L_2068558:
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_2068620;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.fleet) + 0x1B8))(this.fleet, MEM64(MEM64(this.fleet) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            if ((x20 < (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8) ? x20 : (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8)) < 1) goto L_2068604;
            x1 = this.scanProgressIndex;
            x20 = MEM64(this.fleet + 0x148);
            x21 = MEM64(this.fleet + 0x20);
            x22 = (x20 < (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8) ? x20 : (((int)(f8)) == 0x7f800000 ? -0x80000000 : x8));
            x23 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List<Unit>.get_Item()));
            L_20685B8:
            if (this.scannedUnitIdCache == 0) {
                x0 = this.scannedUnitIdCache;
                goto L_2068620;
            }
            if (x1 >= MEM32(this.scannedUnitIdCache + 0x18)) goto L_20685F0;
            t3 = System.Collections.Generic.List<object>.get_Item(this.scannedUnitIdCache, x1);
            Pixelfactor.IP.Engine.Npcs.FleetTargetScanner.ProcessScannedTarget(this, t3, x20, x21, sp);
            x1 = this.scanProgressIndex;
            L_20685F0:
            this.scanProgressIndex = (x1 + 1);
            if ((x23 + 1) < x22) {
                x1 = (x1 + 1);
                x23 = (x23 + 1);
                goto L_20685B8;
            }
            L_2068604:
            return;
            L_2068620:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x206884C Offset: 0x206884C
        public void NotifyHostileShipOrStationFound(Unit unit, float distanceFromFleet)
        {
            if ((*(0x3B0B6A6) & 1) != 0) {
                f8 = f0;
                x0 = this;
                x19 = unit;
                x2 = distanceFromFleet;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20688AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIGroupHostileTarget>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6A6) = 1;
            f8 = f0;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20688AC:
            local_20 = 0;
            local_28 = 0;
            local_18 = unit;
            IL2CPP_WRITE_BARRIER((sp + 0x18), unit);
            local_20 = f8;
            t1 = UnityEngine.Time.get_time();
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f9 = t1;
                goto L_20688E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f9 = t1;
            L_20688E0:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_2068900;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_2068900:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2068914;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2068914:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2068BA0;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_2068BA0;
            }
            local_28 = 0;
            local_24 = (f9 + MEM32(t2 + 0x35C));
            if (unit == 0) {
                x0 = t2;
                goto L_2068BA0;
            }
            t3 = Pixelfactor.IP.Engine.Unit.IsAttackingFleet(unit, this.fleet);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20689C0;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2068968;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2068968:
            if (MEM8(x22 + 0x7FB) != 0) goto L_2068984;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_2068984:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2068998;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2068998:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2068BA0;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t4 == 0) {
                x0 = t4;
                goto L_2068BA0;
            }
            if (MEM64(t4 + 0xF0) == 0) {
                x0 = t4;
                goto L_2068BA0;
            }
            f0 = MEM32(MEM64(t4 + 0xF0) + 0x48);
            goto L_2068A44;
            L_20689C0:
            if (this.fleet == 0) goto L_2068BA0;
            t5 = Pixelfactor.IP.Engine.Unit.IsAttackingFaction(unit, MEM64(this.fleet + 0x148));
            if ((t5 & 1) == 0) goto L_2068A4C;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20689F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20689F0:
            if (MEM8(x22 + 0x7FB) != 0) goto L_2068A0C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_2068A0C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2068A20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2068A20:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2068BA0;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t6 == 0) {
                x0 = t6;
                goto L_2068BA0;
            }
            if (MEM64(t6 + 0xF0) == 0) {
                x0 = t6;
                goto L_2068BA0;
            }
            f0 = MEM32(MEM64(t6 + 0xF0) + 0x4C);
            L_2068A44:
            local_28 = (f9 + f0);
            L_2068A4C:
            if (this.fleet == 0) {
                x0 = this.fleet;
                goto L_2068BA0;
            }
            t7 = Pixelfactor.IP.Engine.Fleet.GetAdditionalCombatTargetPriority(this.fleet, unit);
            local_28 = (f9 + t7);
            local_0 = unit;
            local_10 = (f9 + t7);
            if (this.hostileTargetsStaging == 0) {
                x0 = this.hostileTargetsStaging;
                goto L_2068BA0;
            }
            local_30 = unit;
            local_40 = (f9 + t7);
            MEM32(this.hostileTargetsStaging + 0x1C) = (MEM32(this.hostileTargetsStaging + 0x1C) + 1);
            if (MEM64(this.hostileTargetsStaging + 0x10) == 0) {
                x0 = this.hostileTargetsStaging;
                goto L_2068BA0;
            }
            if (MEM64(this.hostileTargetsStaging + 0x18) >= MEM32(MEM64(this.hostileTargetsStaging + 0x10) + 0x18)) {
                x0 = this.hostileTargetsStaging;
                x10 = methodof(System.Collections.Generic.List<AIGroupHostileTarget>.Add());
                goto L_2068AF4;
            }
            MEM32(this.hostileTargetsStaging + 0x18) = (MEM64(this.hostileTargetsStaging + 0x18) + 1);
            MEM64((MEM64(this.hostileTargetsStaging + 0x10) + (MEM64(this.hostileTargetsStaging + 0x18) * 0x18)) + 0x30) = (f9 + t7);
            MEM64((MEM64(this.hostileTargetsStaging + 0x10) + (MEM64(this.hostileTargetsStaging + 0x18) * 0x18)) + 0x20) = unit;
            IL2CPP_WRITE_BARRIER(((MEM64(this.hostileTargetsStaging + 0x10) + (MEM64(this.hostileTargetsStaging + 0x18) * 0x18)) + 0x20), 0);
            goto L_2068B18;
            L_2068AF4:
            local_50 = unit;
            local_60 = (f9 + t7);
            System.Collections.Generic.List<AIGroupHostileTarget>.AddWithResize(x0, (sp + 0x50));
            L_2068B18:
            if (this.fleet == 0) goto L_2068BA0;
            if (MEM64(this.fleet + 0x148) == 0) goto L_2068BA0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(MEM64(this.fleet + 0x148) + 0x1A0);
                goto L_2068B44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(MEM64(this.fleet + 0x148) + 0x1A0);
            L_2068B44:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) goto L_2068B88;
            if (this.fleet == 0) {
                x0 = t8;
                x1 = this.fleet;
                goto L_2068BA0;
            }
            if (MEM64(this.fleet + 0x148) == 0) {
                x0 = t8;
                x1 = this.fleet;
                goto L_2068BA0;
            }
            if (MEM64(MEM64(this.fleet + 0x148) + 0x1A0) == 0) {
                x0 = MEM64(MEM64(this.fleet + 0x148) + 0x1A0);
                x1 = this.fleet;
                goto L_2068BA0;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(this.fleet + 0x148) + 0x1A0)) + 0x348))(MEM64(MEM64(this.fleet + 0x148) + 0x1A0), this.fleet, unit, MEM64(MEM64(MEM64(MEM64(this.fleet + 0x148) + 0x1A0)) + 0x350), x4, x5, x6, x7);
            L_2068B88:
            return;
            L_2068BA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2068624 Offset: 0x2068624
        private bool get_IsScanInProgress()
        {
            return (this.scanProgressIndex < this.lastScanCount ? 1 : 0);
        }

        // RVA: 0x206816C Offset: 0x206816C
        private void UpdateTargetScanning(float elapsedTime)
        {
            if (this.scanProgressIndex >= this.lastScanCount) {
                x19 = this;
                goto L_206819C;
            }
            Pixelfactor.IP.Engine.Npcs.FleetTargetScanner.ProcessScannedTargets(this, elapsedTime);
            if (this.scanProgressIndex >= this.lastScanCount) goto L_20681A8;
            return;
            L_206819C:
            Pixelfactor.IP.Engine.Npcs.FleetTargetScanner.StartTargetScanPeriodically(this); // tail call
            return;
            L_20681A8:
            Pixelfactor.IP.Engine.Npcs.FleetTargetScanner.OnScanFinished(this); // tail call
            return;
        }

        // RVA: 0x2068634 Offset: 0x2068634
        private void OnScanFinished()
        {
            if ((*(0x3B0B6A7) & 1) != 0) {
                x19 = this;
                goto L_206866C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIGroupHostileTarget>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AIGroupHostileTarget>.Clear()));
            *(0x3B0B6A7) = 1;
            L_206866C:
            if (this.hostileTargets == 0) {
                x0 = this.hostileTargets;
                goto L_20686BC;
            }
            MEM32(this.hostileTargets + 0x18) = 0;
            MEM32(this.hostileTargets + 0x1C) = (MEM32(this.hostileTargets + 0x1C) + 1);
            if (MEM32(this.hostileTargets + 0x18) < 1) goto L_20686A0;
            System.Array.Clear(MEM64(this.hostileTargets + 0x10), 0, MEM32(this.hostileTargets + 0x18));
            if (this.hostileTargets == 0) {
                x0 = this.hostileTargets;
                goto L_20686BC;
            }
            L_20686A0:
            System.Collections.Generic.List<AIGroupHostileTarget>.AddRange(this.hostileTargets, this.hostileTargetsStaging); // tail call
            return;
            L_20686BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2068C90 Offset: 0x2068C90
        private float GetHostileTargetScanDelay()
        {
            if ((*(0x3B0B6A8) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2068CC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B6A8) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2068CC4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2068CD4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2068CD4:
            if (*(0x3B067FB) != 0) goto L_2068CF4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2068CF4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2068D08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2068D08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2068D4C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PerformanceSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (this.fleet == 0) {
                x0 = t1;
                goto L_2068D4C;
            }
            if (t1 == 0) {
                x0 = t1;
                goto L_2068D4C;
            }
            return t1;
            L_2068D4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2068BA4 Offset: 0x2068BA4
        private void StartTargetScanPeriodically()
        {
            if ((*(0x3B0B6A9) & 1) != 0) {
                x19 = this;
                goto L_2068BD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B6A9) = 1;
            L_2068BD4:
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextTargetScanTime) goto L_2068C7C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2068C00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2068C00:
            if (*(0x3B07B16) != 0) goto L_2068C20;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2068C20:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2068C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2068C34:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2068C8C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_2068C8C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) == 0) goto L_2068C8C;
            if (MEM8(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x1F8) + 0x19) == 0) goto L_2068C60;
            Pixelfactor.IP.Engine.Npcs.FleetTargetScanner.StartScanForTargets(this);
            L_2068C60:
            t2 = Pixelfactor.IP.Engine.Npcs.FleetTargetScanner.GetHostileTargetScanDelay(this);
            t3 = UnityEngine.Time.get_time();
            this.nextTargetScanTime = (t2 + t3);
            L_2068C7C:
            return;
            L_2068C8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2068D50 Offset: 0x2068D50
        public void SetNextTargetScanTime()
        {
            if ((*(0x3B0B6AA) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2068D88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B6AA) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2068D88:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_2068D98;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2068D98:
            if (*(0x3B067FB) != 0) goto L_2068DB8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2068DB8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2068DCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2068DCC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2068E18;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PerformanceSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_2068E18;
            }
            t2 = UnityEngine.Time.get_time();
            t3 = UnityEngine.Random.get_value();
            this.nextTargetScanTime = (t2 + (MEM32(t1 + 0x28) * t3));
            return;
            L_2068E18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20686C0 Offset: 0x20686C0
        private void ProcessScannedTarget(Unit targetUnit, Faction ourFaction, Sector ourSector, ref Vector3 ourSectorPosition)
        {
            if ((*(0x3B0B6AB) & 1) != 0) {
                x1 = targetUnit;
                x19 = targetUnit;
                x2 = ourFaction;
                x20 = this;
                x21 = ourSectorPosition;
                x22 = ourFaction;
                x23 = ourSector;
                x25 = &slot(typeof(UnityEngine.Object));
                x3 = ourSector;
                x4 = ourSectorPosition;
                goto L_2068710;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B6AB) = 1;
            x25 = &slot(typeof(UnityEngine.Object));
            L_2068710:
            local_8 = 0;
            local_0 = 0;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_2068728;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_2068728:
            t1 = UnityEngine.Object.op_Inequality(targetUnit, 0);
            if ((t1 & 1) == 0) goto L_2068830;
            if (targetUnit == 0) {
                x0 = t1;
                goto L_2068848;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_UnitType(targetUnit);
            if ((t2 - 1) > 1) goto L_2068830;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = MEM64(targetUnit + 0xA8);
                goto L_206876C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = MEM64(targetUnit + 0xA8);
            L_206876C:
            t3 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t3 & 1) == 0) goto L_2068830;
            if (MEM32(MEM64(x25) + 0xE0) != 0) goto L_2068790;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            L_2068790:
            t4 = UnityEngine.Object.op_Inequality(x24, ourFaction);
            if ((t4 & 1) == 0) goto L_2068830;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x25 = MEM64(targetUnit + 0x20);
                goto L_20687B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x25 = MEM64(targetUnit + 0x20);
            L_20687B8:
            t5 = UnityEngine.Object.op_Equality(x25, ourSector);
            if ((t5 & 1) == 0) goto L_2068830;
            t6 = Pixelfactor.IP.Engine.Unit.IsTargettableQuick(targetUnit);
            if ((t6 & 1) == 0) goto L_2068830;
            t7 = INDIRECT_CALL(MEM64(MEM64(targetUnit) + 0x1B8))(targetUnit, MEM64(MEM64(targetUnit) + 0x1C0), x2, x3, x4, x5, x6, x7);
            local_0 = f0;
            local_8 = f1;
            local_8 = f2;
            if (ourFaction == 0) {
                x0 = t7;
                goto L_2068848;
            }
            t8 = Pixelfactor.IP.Engine.Factions.Faction.GetAttitude(ourFaction, x24);
            if (t8 == 0) goto L_2068830;
            if (MEM32(t8 + 0x18) != 1) goto L_2068830;
            Pixelfactor.IP.Engine.Npcs.FleetTargetScanner.GetDistance2D(ourSectorPosition, sp);
            Pixelfactor.IP.Engine.Npcs.FleetTargetScanner.NotifyHostileShipOrStationFound(this, targetUnit, x2);
            L_2068830:
            return;
            L_2068848:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2068E98 Offset: 0x2068E98
        private static float GetDistance2D(Vector3 ourPosition, Vector3 targetPosition)
        {
            if (*(0x3B067AE) != 0) {
                f10 = f2;
                f11 = f0;
                f8 = f5;
                f9 = f3;
                x1 = targetPosition;
                goto L_2068ED4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067AE) = 1;
            f10 = f2;
            f11 = f0;
            f8 = f5;
            f9 = f3;
            L_2068ED4:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f10 - f8);
                f9 = (f11 - f9);
                x0 = typeof(System.Math);
                goto L_2068EF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f10 - f8);
            f9 = (f11 - f9);
            L_2068EF4:
            return x0;
        }

        // RVA: 0x2068E1C Offset: 0x2068E1C
        private static float GetDistance2D(ref Vector3 ourPosition, ref Vector3 targetPosition)
        {
            if (*(0x3B067AE) != 0) {
                f10 = MEM32(targetPosition);
                f11 = MEM32(targetPosition + 0x8);
                f8 = MEM32(ourPosition);
                f9 = MEM32(ourPosition + 0x8);
                x1 = targetPosition;
                goto L_2068E58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B067AE) = 1;
            f10 = MEM32(targetPosition);
            f11 = MEM32(targetPosition + 0x8);
            f8 = MEM32(ourPosition);
            f9 = MEM32(ourPosition + 0x8);
            L_2068E58:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f10 = (f8 - f10);
                f8 = (f9 - f11);
                x0 = typeof(System.Math);
                goto L_2068E78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f10 = (f8 - f10);
            f8 = (f9 - f11);
            L_2068E78:
            return x0;
        }
    }
}
