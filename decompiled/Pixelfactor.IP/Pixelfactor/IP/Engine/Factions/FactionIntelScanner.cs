// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1982
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionIntelScanner : MonoBehaviour
    {
        // ---- Fields ----
        private Faction faction; // 0x18
        private float lastScanStartTime; // 0x20
        private Queue<Unit> scanQueue; // 0x28

        // ---- Methods ----

        // RVA: 0x20FA030 Offset: 0x20FA030
        public void Init(Faction faction)
        {
            this.faction = faction;
            IL2CPP_WRITE_BARRIER((this + 0x18), faction); // tail call
            return;
        }

        // RVA: 0x20F9D04 Offset: 0x20F9D04
        internal void OnNewUnitScanned(Unit scanner, Unit scanned, DiscoverUnitResult discoverUnitResult)
        {
            if ((*(0x3B0BC33) & 1) != 0) {
                x1 = scanner;
                x19 = discoverUnitResult;
                x2 = scanned;
                x20 = scanned;
                x21 = scanner;
                x22 = this;
                x3 = discoverUnitResult;
                goto L_20F9D68;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Expecting faction AI component" /* string literal */);
            *(0x3B0BC33) = 1;
            L_20F9D68:
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20F9FD0;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsAIFactionType(this.faction);
            if (this.faction == 0) {
                x0 = t1;
                goto L_20F9FD0;
            }
            if ((t1 & 1) == 0) {
                x25 = &slot(typeof(UnityEngine.Object));
                x8 = this.faction;
                goto L_20F9DF8;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x23 = MEM64(this.faction + 0x1A0);
                goto L_20F9DA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x23 = MEM64(this.faction + 0x1A0);
            L_20F9DA0:
            t2 = UnityEngine.Object.op_Equality(x23, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20F9EEC;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = this.faction;
                x20 = &slot("Expecting faction AI component" /* string literal */);
                goto L_20F9DD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = this.faction;
            x20 = &slot("Expecting faction AI component" /* string literal */);
            L_20F9DD8:
            UnityEngine.Debug.LogError(MEM64(x20), x19); // tail call
            return;
            L_20F9DF8:
            if (MEM32(x8 + 0x1B4) != 4) goto L_20F9FBC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20F9E1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20F9E1C:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_20F9E3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_20F9E3C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20F9E50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20F9E50:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20F9FD0;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x20 == 0) {
                x0 = t3;
                goto L_20F9FD0;
            }
            t4 = Pixelfactor.IP.Engine.Unit.IsHostileTo(x20, t3);
            if ((t4 & 1) == 0) goto L_20F9F24;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20F9E8C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20F9E8C:
            if (MEM8(x24 + 0x7FB) != 0) goto L_20F9EA8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_20F9EA8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20F9EBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20F9EBC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20F9FD0;
            }
            Pixelfactor.IP.Engine.EngineASX.OnPlayerScannedNewHostile(MEM64(MEM64(x0 + 0xB8) + 0x10), scanner, x20, x19); // tail call
            return;
            L_20F9EEC:
            if (this.faction == 0) goto L_20F9FD0;
            if (MEM64(this.faction + 0x1A0) == 0) {
                x0 = MEM64(this.faction + 0x1A0);
                goto L_20F9FD0;
            }
            goto MEM64(MEM64(MEM64(this.faction + 0x1A0)) + 0x198); // indirect jump / switch
            L_20F9F24:
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x22 = MEM64(x20 + 0xA8);
                goto L_20F9F38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x22 = MEM64(x20 + 0xA8);
            L_20F9F38:
            t5 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t5 & 1) == 0) goto L_20F9FBC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_20F9F5C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_20F9F5C:
            if (MEM8(x24 + 0x7FB) != 0) goto L_20F9F78;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_20F9F78:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_20F9F8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_20F9F8C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20F9FD0;
            }
            Pixelfactor.IP.Engine.EngineASX.OnPlayerScannedNewAbandonedUnit(MEM64(MEM64(x0 + 0xB8) + 0x10), scanner, x20, x19); // tail call
            return;
            L_20F9FBC:
            return;
            L_20F9FD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FA038 Offset: 0x20FA038
        public void PerformFullScanImmediate()
        {
            if ((*(0x3B0BC34) & 1) != 0) {
                x19 = this;
                goto L_20FA064;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Unit>.get_Count()));
            *(0x3B0BC34) = 1;
            L_20FA064:
            Pixelfactor.IP.Engine.Factions.FactionIntelScanner.StartScan(this);
            L_20FA06C:
            if (this.scanQueue == 0) goto L_20FA098;
            if (MEM32(this.scanQueue + 0x20) <= 0) goto L_20FA08C;
            Pixelfactor.IP.Engine.Factions.FactionIntelScanner.ScanNextInQueue(this);
            goto L_20FA06C;
            L_20FA08C:
            return;
            L_20FA098:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FA338 Offset: 0x20FA338
        private void ScanNextInQueue()
        {
            if ((*(0x3B0BC35) & 1) != 0) {
                x20 = this;
                goto L_20FA36C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Unit>.Dequeue()));
            *(0x3B0BC35) = 1;
            L_20FA36C:
            if (this.scanQueue == 0) {
                x0 = this.scanQueue;
                goto L_20FA428;
            }
            t1 = System.Collections.Generic.Queue<object>.Dequeue(this.scanQueue);
            t2 = Pixelfactor.IP.Engine.Factions.FactionIntelScanner.CanScanFromUnit(t1, t1);
            if ((t2 & 1) == 0) goto L_20FA414;
            if (this.faction == 0) {
                x0 = t2;
                goto L_20FA428;
            }
            if (t1 == 0) {
                x0 = t2;
                goto L_20FA428;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(t1) + 0x1B8))(t1, MEM64(MEM64(t1) + 0x1C0), x2, x3, x4, x5, x6, x7);
            if (MEM64(t1 + 0x88) == 0) {
                x0 = t3;
                goto L_20FA428;
            }
            if (MEM64(t1 + 0xE0) == 0) {
                x0 = MEM64(t1 + 0xE0);
                goto L_20FA428;
            }
            t4 = Pixelfactor.IP.Engine.UnitClass.get_ShieldRingRadius(MEM64(t1 + 0xE0));
            if (MEM64(this.faction + 0xA0) == 0) goto L_20FA428;
            Pixelfactor.IP.Engine.Factions.FactionIntel.PerformScan(MEM64(this.faction + 0xA0), MEM64(t1 + 0x20), t1, x3, x4); // tail call
            return;
            L_20FA414:
            return;
            L_20FA428:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FA42C Offset: 0x20FA42C
        private bool CanScanFromUnit(Unit unit)
        {
            if ((*(0x3B0BC36) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_20FA470;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC36) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_20FA470:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20FA480;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20FA480:
            t1 = UnityEngine.Object.op_Inequality(unit, 0);
            if ((t1 & 1) == 0) goto L_20FA58C;
            if (unit == 0) {
                x0 = t1;
                goto L_20FA5A0;
            }
            if (MEM8(unit + 0x30) == 0) goto L_20FA58C;
            t2 = Pixelfactor.IP.Engine.Unit.get_IsUnderConstructionOrDismantling(unit);
            if ((t2 & 1) != 0) goto L_20FA58C;
            t3 = Pixelfactor.IP.Engine.Unit.get_IsDocked(unit);
            if ((t3 & 1) != 0) goto L_20FA58C;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = MEM64(unit + 0x88);
                goto L_20FA4D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = MEM64(unit + 0x88);
            L_20FA4D4:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_20FA58C;
            if (MEM64(unit + 0x88) == 0) {
                x0 = t4;
                goto L_20FA5A0;
            }
            if (MEM32(MEM64(unit + 0x88) + 0x150) <= 0) goto L_20FA58C;
            t5 = UnityEngine.Time.get_time();
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = t5;
                f9 = MEM32(unit + 0x40);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_20FA524;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = t5;
            f9 = MEM32(unit + 0x40);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_20FA524:
            if (*(0x3B07B16) != 0) goto L_20FA544;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_20FA544:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20FA558;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20FA558:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20FA5A0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_20FA5A0;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) == 0) goto L_20FA5A0;
            if (f8 <= (f9 + MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xA0) + 0x84))) goto L_20FA58C;
            x0 = 1;
            goto L_20FA590;
            L_20FA58C:
            x0 = 0;
            L_20FA590:
            return x0;
            L_20FA5A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20FA09C Offset: 0x20FA09C
        private void StartScan()
        {
            if ((*(0x3B0BC37) & 1) != 0) {
                x19 = this;
                goto L_20FA11C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Unit>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Unit>.Enqueue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Unit>.get_Count()));
            *(0x3B0BC37) = 1;
            L_20FA11C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.scanQueue == 0) {
                x0 = this.scanQueue;
                goto L_20FA26C;
            }
            System.Collections.Generic.Queue<object>.Clear(this.scanQueue);
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20FA26C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(this.faction, 1);
            if (t1 == 0) {
                x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
                x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
                x24 = &slot(methodof(System.Collections.Generic.Queue<Unit>.Enqueue()));
                x25 = &slot(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
                goto L_20FA1C4;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(t1);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Unit>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.Queue<Unit>.Enqueue()));
            x25 = &slot(methodof(System.Collections.Generic.List<Unit>.GetEnumerator()));
            L_20FA190:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_20FA1B8;
            }
            if (this.scanQueue == 0) {
                x0 = this.scanQueue;
                goto L_20FA264;
            }
            System.Collections.Generic.Queue<object>.Enqueue(this.scanQueue, local_18);
            goto L_20FA190;
            L_20FA1B8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20FA1C4:
            if (this.faction == 0) {
                x0 = this.faction;
                goto L_20FA26C;
            }
            t4 = Pixelfactor.IP.Engine.Factions.Faction.GetUnitsByType(this.faction, 2);
            if (t4 == 0) {
                x0 = t4;
                goto L_20FA22C;
            }
            t5 = System.Collections.Generic.List<object>.GetEnumerator(t4);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t5;
            L_20FA1F8:
            t6 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_20FA220;
            }
            if (this.scanQueue == 0) {
                x0 = this.scanQueue;
                goto L_20FA268;
            }
            System.Collections.Generic.Queue<object>.Enqueue(this.scanQueue, local_18);
            goto L_20FA1F8;
            L_20FA220:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_20FA22C:
            if (this.scanQueue == 0) goto L_20FA26C;
            if (MEM32(this.scanQueue + 0x20) <= 0) goto L_20FA24C;
            t7 = UnityEngine.Time.get_time();
            this.lastScanStartTime = t7;
            L_20FA24C:
            return;
            L_20FA264:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FA268:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FA26C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_20FA280;
            L_20FA280:
            if (x1 != 1) {
                x20 = x0;
                goto L_20FA2B0;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t8) == 0) goto L_20FA22C;
            x20 = x0;
            x21 = MEM64(t8);
            goto L_20FA300;
            L_20FA2B0:
            x21 = 0;
            goto L_20FA2BC;
            L_20FA2BC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 == 0) goto L_20FA324;
            il2cpp_helper_0xAF5570(x21);
            if (x1 != 1) {
                x20 = x0;
                goto L_20FA308;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t10) == 0) goto L_20FA1C4;
            x20 = x0;
            x21 = MEM64(t10);
            L_20FA300:
            il2cpp_helper_0xAF5570(x21);
            L_20FA308:
            x21 = 0;
            goto L_20FA314;
            L_20FA314:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20FA32C;
            L_20FA324:
            _Unwind_Resume(x20);
            L_20FA32C:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20FA5A4 Offset: 0x20FA5A4
        public float get_LastScanStartTime()
        {
            return this;
        }

        // RVA: 0x20FA5AC Offset: 0x20FA5AC
        public void set_LastScanStartTime(float value)
        {
            this.lastScanStartTime = f0;
            return;
        }

        // RVA: 0x20FA5B4 Offset: 0x20FA5B4
        public void .ctor()
        {
            if ((*(0x3B0BC38) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Queue<Unit>));
                goto L_20FA5F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Queue<Unit>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Queue<Unit>));
            *(0x3B0BC38) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Queue<Unit>));
            L_20FA5F4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20FA63C;
            System.Collections.Generic.Queue<object>.ctor(x0, 0x64);
            this.scanQueue = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_20FA63C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
