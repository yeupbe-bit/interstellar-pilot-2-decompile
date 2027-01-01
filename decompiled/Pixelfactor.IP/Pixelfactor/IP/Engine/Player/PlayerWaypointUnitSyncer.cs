// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Player
// TypeDefIndex: 1720
// ============================================================================
namespace Pixelfactor.IP.Engine.Player
{
    public class PlayerWaypointUnitSyncer : MonoBehaviour
    {
        // ---- Fields ----
        public Unit CustomWaypointPrefab; // 0x18
        public Unit MissionWaypointPrefab; // 0x20
        public const int MaxWaypointUnits = 8;
        private UnitWaypoint[] allWaypointUnits; // 0x28
        private List<UnitWaypoint> activeWaypointUnits; // 0x30
        private double nextCheckMissionWaypointsTime; // 0x38
        private double <SyncWithWaypointsInterval>k__BackingField; // 0x40

        // ---- Methods ----

        // RVA: 0x2063C50 Offset: 0x2063C50
        public double get_SyncWithWaypointsInterval()
        {
            return this;
        }

        // RVA: 0x2063C58 Offset: 0x2063C58
        public void set_SyncWithWaypointsInterval(double value)
        {
            this.<SyncWithWaypointsInterval>k__BackingField = f0;
            return;
        }

        // RVA: 0x2063C60 Offset: 0x2063C60
        private void Update()
        {
            if ((*(0x3B0B67C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2063CCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitWaypoint>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitWaypoint>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitWaypoint>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B67C) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2063CCC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2063CE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2063CE0:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_2063DDC;
            if (this.activeWaypointUnits == 0) {
                x0 = this.activeWaypointUnits;
                goto L_2063D98;
            }
            x0 = this.activeWaypointUnits;
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<UnitWaypoint>.get_Item()));
            x23 = &slot(typeof(UnityEngine.Object));
            x24 = &slot(methodof(System.Collections.Generic.List<UnitWaypoint>.RemoveAt()));
            L_2063D10:
            if (x20 >= MEM32(x0 + 0x18)) goto L_2063D9C;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t1;
                goto L_2063D40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t1;
            L_2063D40:
            t2 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t2 & 1) != 0) goto L_2063D74;
            t3 = Pixelfactor.IP.Engine.Player.PlayerWaypointUnitSyncer.IsWaypointUnitValid(this, x21);
            if ((t3 & 1) == 0) {
                x0 = t3;
                x1 = x21;
                goto L_2063D70;
            }
            Pixelfactor.IP.Engine.Player.PlayerWaypointUnitSyncer.UpdateWaypointUnit(t3, x21);
            goto L_2063D8C;
            L_2063D70:
            Pixelfactor.IP.Engine.Player.PlayerWaypointUnitSyncer.ReturnWaypointUnitToPool(x0, x1);
            L_2063D74:
            if (this.activeWaypointUnits == 0) {
                x0 = this.activeWaypointUnits;
                goto L_2063D98;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.activeWaypointUnits, x20);
            x20 = (x20 - 1);
            L_2063D8C:
            if (this.activeWaypointUnits != 0) {
                x0 = this.activeWaypointUnits;
                x20 = (x20 + 1);
                goto L_2063D10;
            }
            x0 = this.activeWaypointUnits;
            L_2063D98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2063D9C:
            t4 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            if (t4 <= this.nextCheckMissionWaypointsTime) goto L_2063DDC;
            t5 = UnityEngine.Time.get_realtimeSinceStartupAsDouble();
            this.nextCheckMissionWaypointsTime = (t5 + this.<SyncWithWaypointsInterval>k__BackingField);
            Pixelfactor.IP.Engine.Player.PlayerWaypointUnitSyncer.SyncWithPlayerWaypoints(this); // tail call
            return;
            L_2063DDC:
            return;
        }

        // RVA: 0x2063FA0 Offset: 0x2063FA0
        private void SyncWithPlayerWaypoints()
        {
            if ((*(0x3B0B67D) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2064018;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypointPath>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B67D) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2064018:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2064030;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2064030:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_2064050;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_2064050:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2064064;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2064064:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_206417C;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_206408C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
            L_206408C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2064168;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20640B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20640B0:
            if (MEM8(x22 + 0x7FB) != 0) goto L_20640CC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_20640CC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20640E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20640E0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_206417C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0);
                goto L_206417C;
            }
            t2 = Pixelfactor.IP.Engine.GamePlayer.get_WaypointController(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x4B0));
            if (t2 == 0) {
                x0 = t2;
                goto L_206417C;
            }
            Pixelfactor.IP.Engine.Player.PlayerWaypointUnitSyncer.CheckPath(this, MEM64(t2 + 0x18));
            if (MEM64(t2 + 0x30) == 0) {
                x0 = MEM64(t2 + 0x30);
                goto L_206417C;
            }
            t3 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(t2 + 0x30));
            x0 = t3;
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.Dispose()));
            L_206413C:
            t4 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_206415C;
            }
            Pixelfactor.IP.Engine.Player.PlayerWaypointUnitSyncer.CheckPath(this, 0);
            goto L_206413C;
            L_206415C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_2064168:
            return;
            L_206417C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2064184:
            if (x1 != 1) {
                x20 = x0;
                goto L_20641B8;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_2064168;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x20 = x0;
            L_20641B8:
            x19 = 0;
            goto L_20641C4;
            L_20641C4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x19 != 0) goto L_20641DC;
            _Unwind_Resume(x20);
            L_20641DC:
            il2cpp_helper_0xAF5570(x19);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20641E8 Offset: 0x20641E8
        private void CheckPath(PlayerWaypointPath path)
        {
            if ((*(0x3B0B67E) & 1) != 0) {
                x0 = this;
                x19 = this;
                x21 = path;
                goto L_2064230;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitWaypoint>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitWaypoint>.Contains()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B67E) = 1;
            L_2064230:
            t1 = Pixelfactor.IP.Engine.Player.PlayerWaypointUnitSyncer.IsWaypointRequiredForPath(x0, path);
            if ((t1 & 1) == 0) goto L_20642B0;
            t2 = Pixelfactor.IP.Engine.Player.PlayerWaypointUnitSyncer.GetOrCreateUnitForPath(this, path);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_2064268;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_2064268:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_20642B0;
            if (x20 == 0) {
                x0 = t3;
                goto L_2064334;
            }
            MEM64(x20 + 0x20) = path;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), path);
            if (this.activeWaypointUnits == 0) {
                x0 = this.activeWaypointUnits;
                goto L_2064334;
            }
            t4 = System.Collections.Generic.List<object>.Contains(this.activeWaypointUnits, x20);
            if ((t4 & 1) == 0) goto L_20642BC;
            L_20642B0:
            return;
            L_20642BC:
            if (this.activeWaypointUnits == 0) {
                x0 = this.activeWaypointUnits;
                goto L_2064334;
            }
            MEM32(this.activeWaypointUnits + 0x1C) = (MEM32(this.activeWaypointUnits + 0x1C) + 1);
            if (MEM64(this.activeWaypointUnits + 0x10) == 0) {
                x0 = this.activeWaypointUnits;
                goto L_2064334;
            }
            if (MEM64(this.activeWaypointUnits + 0x18) >= MEM32(MEM64(this.activeWaypointUnits + 0x10) + 0x18)) {
                x9 = methodof(System.Collections.Generic.List<UnitWaypoint>.Add());
                goto L_2064318;
            }
            MEM32(this.activeWaypointUnits + 0x18) = (MEM64(this.activeWaypointUnits + 0x18) + 1);
            MEM64((MEM64(this.activeWaypointUnits + 0x10) + MEM64(this.activeWaypointUnits + 0x18)) + 0x20) = x20;
            IL2CPP_WRITE_BARRIER(((MEM64(this.activeWaypointUnits + 0x10) + MEM64(this.activeWaypointUnits + 0x18)) + 0x20), x20); // tail call
            return;
            L_2064318:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(this.activeWaypointUnits + 0x10) + MEM64(this.activeWaypointUnits + 0x18)) + 0x20), x20); // tail call
            return;
            L_2064334:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2064338 Offset: 0x2064338
        public bool IsWaypointRequiredForPath(PlayerWaypointPath path)
        {
            if ((*(0x3B0B67F) & 1) != 0) {
                x0 = this;
                x1 = path;
                x19 = path;
                goto L_2064380;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B67F) = 1;
            L_2064380:
            local_40 = f0;
            local_48 = f0;
            local_30 = f0;
            if (path == 0) goto L_2064494;
            t1 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_HasWaypoint(path);
            if ((t1 & 1) == 0) goto L_2064478;
            local_40 = MEM64(path + 0x38);
            local_48 = MEM64(path + 0x48);
            local_30 = MEM64(path + 0x28);
            System.Nullable<PlayerWaypoint>.get_Value((sp + 0x30));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_20643E8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_20643E8:
            t2 = UnityEngine.Object.op_Inequality(path, 0);
            if ((t2 & 1) == 0) goto L_2064480;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2064414;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2064414:
            if (*(0x3B067FB) != 0) goto L_2064434;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2064434:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2064448;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2064448:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2064494;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t3 == 0) {
                x0 = t3;
                goto L_2064494;
            }
            if (MEM64(t3 + 0xA0) == 0) {
                x0 = MEM64(t3 + 0xA0);
                goto L_2064494;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionIntel.IsUnitDiscoveredUsingDefaultDiscoveryAge(MEM64(t3 + 0xA0), path);
            if ((t4 & 1) == 0) goto L_2064480;
            L_2064478:
            x0 = 0;
            goto L_2064484;
            L_2064480:
            x0 = 1;
            L_2064484:
            return x0;
            L_2064494:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2064498 Offset: 0x2064498
        private UnitWaypoint GetOrCreateUnitForPath(PlayerWaypointPath path)
        {
            if ((*(0x3B0B680) & 1) != 0) {
                x0 = this;
                x1 = path;
                x19 = path;
                x20 = this;
                goto L_20644C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B680) = 1;
            L_20644C8:
            if (path == 0) goto L_206454C;
            if (this.allWaypointUnits == 0) goto L_206454C;
            if (MEM64(path + 0x10) <= MEM32(this.allWaypointUnits + 0x18)) {
                x10 = MEM32(this.allWaypointUnits + 0x18);
                x8 = this.allWaypointUnits;
                x9 = MEM64(path + 0x10);
                goto L_20644EC;
            }
            x21 = 0;
            goto L_2064528;
            L_20644EC:
            if (x9 >= x10) goto L_2064550;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64((x8 + x9) + 0x20);
                goto L_2064514;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64((x8 + x9) + 0x20);
            L_2064514:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_2064538;
            L_2064528:
            return x21;
            L_2064538:
            return Pixelfactor.IP.Engine.Player.PlayerWaypointUnitSyncer.CreatUnitForPath(this, path); // tail call
            L_206454C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2064550:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2064554 Offset: 0x2064554
        private UnitWaypoint CreatUnitForPath(PlayerWaypointPath path)
        {
            if ((*(0x3B0B681) & 1) != 0) {
                x0 = this;
                x1 = path;
                x19 = path;
                x20 = this;
                goto L_20645A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<UnitWaypoint>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B681) = 1;
            L_20645A0:
            if (path == 0) goto L_2064680;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(this[(MEM8(path + 0x74) == 0 ? 0x20 : 0x18)]);
                x22 = &slot(methodof(UnityEngine.Object.Instantiate<Unit>()));
                goto L_20645DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(this[(MEM8(path + 0x74) == 0 ? 0x20 : 0x18)]);
            x22 = &slot(methodof(UnityEngine.Object.Instantiate<Unit>()));
            L_20645DC:
            t1 = UnityEngine.Object.Instantiate<object>(x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_2064680;
            }
            Pixelfactor.IP.Engine.Unit.Init(t1, 1);
            t2 = UnityEngine.Component.GetComponent<object>(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_2064680;
            }
            Pixelfactor.IP.Engine.Core.Units.UnitWaypoint.Init(t2);
            MEM64(t2 + 0x20) = path;
            IL2CPP_WRITE_BARRIER((t2 + 0x20), path);
            if (this.allWaypointUnits == 0) goto L_2064680;
            il2cpp_helper_0xB0EA84(t2);
            if (x0 == 0) goto L_2064684;
            if (MEM64(path + 0x10) >= MEM32(this.allWaypointUnits + 0x18)) goto L_2064690;
            MEM64((this.allWaypointUnits + MEM64(path + 0x10)) + 0x20) = t2;
            IL2CPP_WRITE_BARRIER(((this.allWaypointUnits + MEM64(path + 0x10)) + 0x20), t2);
            return t2;
            L_2064680:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2064684:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_2064690:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2063EAC Offset: 0x2063EAC
        private void UpdateWaypointUnit(UnitWaypoint waypointunit)
        {
            if ((*(0x3B0B682) & 1) != 0) {
                x0 = this;
                x1 = waypointunit;
                x19 = waypointunit;
                goto L_2063EDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>.get_Value()));
            *(0x3B0B682) = 1;
            L_2063EDC:
            local_80 = 0;
            local_60 = f0;
            local_68 = f0;
            local_40 = f0;
            local_48 = f0;
            local_30 = f0;
            if (waypointunit == 0) goto L_2063F9C;
            if (MEM64(waypointunit + 0x20) == 0) goto L_2063F9C;
            local_40 = MEM64(MEM64(waypointunit + 0x20) + 0x38);
            local_48 = MEM64(MEM64(waypointunit + 0x20) + 0x48);
            local_30 = MEM64(MEM64(waypointunit + 0x20) + 0x28);
            t1 = System.Nullable<PlayerWaypoint>.get_Value((sp + 0x30));
            local_60 = local_8;
            local_68 = local_18;
            local_80 = local_28;
            t2 = Pixelfactor.IP.Engine.PlayerWaypoint.GetTargetSector((sp + 0x60));
            if (MEM64(waypointunit + 0x18) == 0) {
                x0 = t2;
                goto L_2063F9C;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(MEM64(waypointunit + 0x18), t2);
            t3 = UnityEngine.Component.get_transform(MEM64(waypointunit + 0x18));
            t4 = Pixelfactor.IP.Engine.PlayerWaypoint.GetTargetSectorPosition((sp + 0x60));
            if (t3 == 0) {
                x0 = t4;
                goto L_2063F9C;
            }
            UnityEngine.Transform.set_localPosition(t3, 0);
            return;
            L_2063F9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2063E74 Offset: 0x2063E74
        private void ReturnWaypointUnitToPool(UnitWaypoint waypointunit)
        {
            if (waypointunit == 0) {
                x0 = this;
                x1 = waypointunit;
                goto L_2063EA8;
            }
            if (MEM64(waypointunit + 0x18) == 0) {
                x0 = MEM64(waypointunit + 0x18);
                goto L_2063EA8;
            }
            Pixelfactor.IP.Engine.SectorObject.set_Sector(MEM64(waypointunit + 0x18), 0);
            MEM64(waypointunit + 0x20) = 0;
            IL2CPP_WRITE_BARRIER((waypointunit + 0x20), 0); // tail call
            return;
            L_2063EA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2063DF0 Offset: 0x2063DF0
        private bool IsWaypointUnitValid(UnitWaypoint waypointunit)
        {
            if ((*(0x3B0B683) & 1) != 0) {
                x1 = waypointunit;
                x19 = waypointunit;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2063E24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B683) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_2063E24:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2063E34;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2063E34:
            t1 = UnityEngine.Object.op_Equality(waypointunit, 0);
            if ((t1 & 1) != 0) goto L_2063E60;
            if (waypointunit == 0) {
                x0 = t1;
                goto L_2063E70;
            }
            if (MEM64(waypointunit + 0x20) == 0) goto L_2063E60;
            return Pixelfactor.IP.Engine.Player.PlayerWaypointUnitSyncer.IsWaypointRequiredForPath(t1, MEM64(waypointunit + 0x20)); // tail call
            L_2063E60:
            return 0;
            L_2063E70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2064694 Offset: 0x2064694
        public void .ctor()
        {
            if ((*(0x3B0B684) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<UnitWaypoint>));
                x22 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitWaypoint[]));
                goto L_20646EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitWaypoint>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitWaypoint>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Core.Units.UnitWaypoint[]));
            *(0x3B0B684) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<UnitWaypoint>));
            x22 = &slot(typeof(Pixelfactor.IP.Engine.Core.Units.UnitWaypoint[]));
            L_20646EC:
            il2cpp_helper_0xB0E9F0(MEM64(x22));
            this.allWaypointUnits = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2064758;
            System.Collections.Generic.List<object>.ctor(x0);
            this.activeWaypointUnits = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            this.<SyncWithWaypointsInterval>k__BackingField = 0x4000000000000000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2064758:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
