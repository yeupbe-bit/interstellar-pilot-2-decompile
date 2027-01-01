// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1349
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class PlayerWaypointController : MonoBehaviour
    {
        // ---- Fields ----
        public const int CustomWaypointPathId = 0;
        private PlayerWaypointPath customPath; // 0x18
        public EngineASX Engine; // 0x20
        private List<PlayerWaypointPath> missionPathCache; // 0x28
        private List<PlayerWaypointPath> activeMissionPaths; // 0x30
        public int MaxMissionPaths; // 0x38
        private static List<PlayerWaypoint> waypointCache; // 0x0

        // ---- Methods ----

        // RVA: 0x1FBE6AC Offset: 0x1FBE6AC
        public List<PlayerWaypointPath> get_MissionPaths()
        {
            return this.activeMissionPaths;
        }

        // RVA: 0x1FBE6B4 Offset: 0x1FBE6B4
        public List<PlayerWaypointPath> get_MissionPathCache()
        {
            return this.missionPathCache;
        }

        // RVA: 0x1FBE6BC Offset: 0x1FBE6BC
        public GamePlayer get_Player()
        {
            if (this.Engine == 0) {
                x0 = this;
                goto L_1FBE6D4;
            }
            return MEM64(this.Engine + 0x4B0);
            L_1FBE6D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBE6D8 Offset: 0x1FBE6D8
        public Nullable<PlayerWaypoint> get_CustomPathWaypoint()
        {
            if (this.customPath == 0) {
                x0 = this;
                goto L_1FBE6F8;
            }
            MEM64(x8) = MEM64(this.customPath + 0x28);
            MEM64(x8 + 0x10) = MEM64(this.customPath + 0x38);
            MEM64(x8 + 0x18) = MEM64(this.customPath + 0x48);
            return this;
            L_1FBE6F8:
            MEM64(x8 + 0x10) = MEM64(this.customPath + 0x48);
            MEM64(x8 + 0x18) = MEM64(this.customPath + 0x48);
            MEM64(x8) = MEM64(this.customPath + 0x48);
            return this;
        }

        // RVA: 0x1FBE708 Offset: 0x1FBE708
        public void Init()
        {
            if ((*(0x3B0B21C) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.PlayerWaypointPath));
                goto L_1FBE750;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypointPath>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerWaypointPath));
            *(0x3B0B21C) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.PlayerWaypointPath));
            L_1FBE750:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FBE848;
            Pixelfactor.IP.Engine.PlayerWaypointPath.ctor(x0, this);
            MEM32(x0 + 0x10) = 0;
            MEM8(x0 + 0x74) = 1;
            this.customPath = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            if (MEM32((this + 0x18) + 0x20) < 1) goto L_1FBE834;
            x23 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List<PlayerWaypointPath>.Add()));
            L_1FBE7A0:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FBE848;
            Pixelfactor.IP.Engine.PlayerWaypointPath.ctor(x0, this);
            MEM8(x0 + 0x74) = 0;
            MEM32(x0 + 0x10) = (x23 + 1);
            if (this.missionPathCache == 0) goto L_1FBE848;
            MEM32(this.missionPathCache + 0x1C) = (MEM32(this.missionPathCache + 0x1C) + 1);
            if (MEM64(this.missionPathCache + 0x10) == 0) goto L_1FBE848;
            if (MEM64(this.missionPathCache + 0x18) >= MEM32(MEM64(this.missionPathCache + 0x10) + 0x18)) {
                x20 = this.missionPathCache;
                x21 = x0;
                x23 = (x23 + 1);
                x9 = MEM64(x24);
                goto L_1FBE810;
            }
            MEM32(this.missionPathCache + 0x18) = (MEM64(this.missionPathCache + 0x18) + 1);
            MEM64((MEM64(this.missionPathCache + 0x10) + MEM64(this.missionPathCache + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(this.missionPathCache + 0x10) + MEM64(this.missionPathCache + 0x18)) + 0x20), x0);
            x23 = (x23 + 1);
            goto L_1FBE828;
            L_1FBE810:
            System.Collections.Generic.List<object>.AddWithResize(x20, x21);
            L_1FBE828:
            if (x23 < this.MaxMissionPaths) goto L_1FBE7A0;
            L_1FBE834:
            return;
            L_1FBE848:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBE8F8 Offset: 0x1FBE8F8
        public PlayerWaypointPath get_CustomPath()
        {
            return this.customPath;
        }

        // RVA: 0x1FBE900 Offset: 0x1FBE900
        private void Update()
        {
            if ((*(0x3B0B21D) & 1) != 0) {
                x19 = this;
                goto L_1FBE954;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypointPath>.GetEnumerator()));
            *(0x3B0B21D) = 1;
            L_1FBE954:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            Pixelfactor.IP.Engine.PlayerWaypointController.UpdateMissionPathWaypoints(this);
            if (this.customPath == 0) {
                x0 = this.customPath;
                goto L_1FBE9E4;
            }
            Pixelfactor.IP.Engine.PlayerWaypointPath.UpdatePath(this.customPath, 0);
            if (this.activeMissionPaths == 0) {
                x0 = this.activeMissionPaths;
                goto L_1FBE9E4;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.activeMissionPaths);
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.MoveNext()));
            L_1FBE9A0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FBE9C4;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1FBE9E0;
            }
            Pixelfactor.IP.Engine.PlayerWaypointPath.UpdatePath(0, 0);
            goto L_1FBE9A0;
            L_1FBE9C4:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FBE9D0:
            return;
            L_1FBE9E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FBE9E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FBE9F0;
            L_1FBE9F0:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FBEA2C;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1FBE9D0;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_1FBEA2C:
            x20 = 0;
            goto L_1FBEA38;
            L_1FBEA38:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FBEA58;
            _Unwind_Resume(x19);
            L_1FBEA58:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FBEA64 Offset: 0x1FBEA64
        public void UpdateMissionPathWaypoints()
        {
            if (this.Engine == 0) {
                x0 = this;
                goto L_1FBEA88;
            }
            Pixelfactor.IP.Engine.PlayerWaypointController.RepopulateWaypointCache(this, MEM64(this.Engine + 0x4B0));
            Pixelfactor.IP.Engine.PlayerWaypointController.ApplyWaypointsToMissionPaths(this); // tail call
            return;
            L_1FBEA88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBF3F0 Offset: 0x1FBF3F0
        public void RefreshActiveMissionPaths()
        {
            if ((*(0x3B0B21E) & 1) != 0) {
                x19 = this;
                goto L_1FBF444;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypointPath>.GetEnumerator()));
            *(0x3B0B21E) = 1;
            L_1FBF444:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.activeMissionPaths == 0) {
                x0 = this.activeMissionPaths;
                goto L_1FBF4BC;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.activeMissionPaths);
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<PlayerWaypointPath>.MoveNext()));
            L_1FBF478:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1FBF49C;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1FBF4B8;
            }
            Pixelfactor.IP.Engine.PlayerWaypointPath.UpdatePath(0, 1);
            goto L_1FBF478;
            L_1FBF49C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1FBF4A8:
            return;
            L_1FBF4B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FBF4BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FBF4C8;
            L_1FBF4C8:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FBF504;
            }
            t3 = __cxa_begin_catch(x0);
            t4 = __cxa_end_catch(t3);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t3) == 0) goto L_1FBF4A8;
            il2cpp_helper_0xAF5570(MEM64(t3));
            x19 = x0;
            L_1FBF504:
            x20 = 0;
            goto L_1FBF510;
            L_1FBF510:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FBF530;
            _Unwind_Resume(x19);
            L_1FBF530:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FBF53C Offset: 0x1FBF53C
        public void RefreshAllPaths()
        {
            Pixelfactor.IP.Engine.PlayerWaypointController.RefreshActiveMissionPaths(this);
        }

        // RVA: 0x1FBF554 Offset: 0x1FBF554
        private void RefreshCustomPath()
        {
            if (this.customPath == 0) {
                x0 = this.customPath;
                goto L_1FBF56C;
            }
            Pixelfactor.IP.Engine.PlayerWaypointPath.UpdatePath(this.customPath, 1); // tail call
            return;
            L_1FBF56C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBF190 Offset: 0x1FBF190
        private void ApplyWaypointsToMissionPaths()
        {
            if ((*(0x3B0B21F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FBF224;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypointPath>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypointPath>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypointPath>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypoint>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypointPath>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypoint>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerWaypointController));
            *(0x3B0B21F) = 1;
            L_1FBF224:
            if (this.activeMissionPaths == 0) goto L_1FBF3EC;
            MEM32(this.activeMissionPaths + 0x18) = 0;
            MEM32(this.activeMissionPaths + 0x1C) = (MEM32(this.activeMissionPaths + 0x1C) + 1);
            if (MEM32(this.activeMissionPaths + 0x18) < 1) {
                x2 = MEM32(this.activeMissionPaths + 0x18);
                goto L_1FBF250;
            }
            System.Array.Clear(MEM64(this.activeMissionPaths + 0x10), 0, MEM32(this.activeMissionPaths + 0x18));
            L_1FBF250:
            if (this.missionPathCache == 0) goto L_1FBF3EC;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PlayerWaypointController) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.Engine.PlayerWaypointController);
                x20 = MEM32(this.missionPathCache + 0x18);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.PlayerWaypointController));
                goto L_1FBF278;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PlayerWaypointController));
            x0 = typeof(Pixelfactor.IP.Engine.PlayerWaypointController);
            x20 = MEM32(this.missionPathCache + 0x18);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.PlayerWaypointController));
            L_1FBF278:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1FBF3EC;
            if ((x20 < MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) ? x20 : MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18)) < 1) goto L_1FBF3CC;
            x20 = 0;
            x23 = (x20 < MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) ? x20 : MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            x24 = &slot(methodof(System.Collections.Generic.List<PlayerWaypointPath>.get_Item()));
            x25 = &slot(methodof(System.Collections.Generic.List<PlayerWaypoint>.get_Item()));
            x26 = &slot(methodof(System.Nullable<PlayerWaypoint>..ctor()));
            x27 = &slot(methodof(System.Collections.Generic.List<PlayerWaypointPath>.Add()));
            L_1FBF2BC:
            if (this.missionPathCache == 0) {
                x0 = this.missionPathCache;
                goto L_1FBF3EC;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(this.missionPathCache, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t1;
                x8 = MEM64(x22);
                goto L_1FBF2EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t1;
            x8 = MEM64(x22);
            L_1FBF2EC:
            if (MEM64(MEM64(x8 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x8 + 0xB8));
                goto L_1FBF3EC;
            }
            t2 = System.Collections.Generic.List<PlayerWaypoint>.get_Item(MEM64(MEM64(x8 + 0xB8)), x20);
            local_80 = f2;
            local_88 = f2;
            local_70 = f2;
            local_60 = local_90;
            local_40 = local_70;
            local_48 = local_78;
            local_a0 = local_70;
            local_a8 = local_78;
            local_c0 = local_90;
            System.Nullable<PlayerWaypoint>.ctor((sp + 0x70), (sp + 0xa0));
            if (x21 == 0) goto L_1FBF3EC;
            local_10 = f2;
            local_18 = local_78;
            local_30 = local_90;
            Pixelfactor.IP.Engine.PlayerWaypointPath.set_Waypoint(x21, (sp + 0x10));
            if (this.activeMissionPaths == 0) {
                x0 = this.activeMissionPaths;
                goto L_1FBF3EC;
            }
            MEM32(this.activeMissionPaths + 0x1C) = (MEM32(this.activeMissionPaths + 0x1C) + 1);
            if (MEM64(this.activeMissionPaths + 0x10) == 0) {
                x0 = this.activeMissionPaths;
                goto L_1FBF3EC;
            }
            if (MEM64(this.activeMissionPaths + 0x18) >= MEM32(MEM64(this.activeMissionPaths + 0x10) + 0x18)) {
                x0 = this.activeMissionPaths;
                x9 = MEM64(x27);
                goto L_1FBF3AC;
            }
            MEM32(this.activeMissionPaths + 0x18) = (MEM64(this.activeMissionPaths + 0x18) + 1);
            MEM64((MEM64(this.activeMissionPaths + 0x10) + MEM64(this.activeMissionPaths + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(this.activeMissionPaths + 0x10) + MEM64(this.activeMissionPaths + 0x18)) + 0x20), x21);
            goto L_1FBF3C0;
            L_1FBF3AC:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            L_1FBF3C0:
            if ((x20 + 1) < x23) {
                x20 = (x20 + 1);
                goto L_1FBF2BC;
            }
            L_1FBF3CC:
            return;
            L_1FBF3EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBF05C Offset: 0x1FBF05C
        private void RepopulateWaypointCache(GamePlayer player)
        {
            if ((*(0x3B0B220) & 1) != 0) {
                x1 = player;
                x19 = this;
                x20 = player;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.PlayerWaypointController));
                goto L_1FBF0B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypoint>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerWaypointController));
            *(0x3B0B220) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.PlayerWaypointController));
            L_1FBF0B0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FBF0C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FBF0C4:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_1FBF18C;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1FBF0FC;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            x21 = &slot(typeof(UnityEngine.Object));
            L_1FBF0FC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1FBF10C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1FBF10C:
            t1 = UnityEngine.Object.op_Inequality(player, 0);
            if ((t1 & 1) == 0) goto L_1FBF17C;
            if (this.Engine == 0) {
                x0 = t1;
                goto L_1FBF18C;
            }
            if (MEM64(this.Engine + 0x4B0) == 0) {
                x0 = t1;
                goto L_1FBF18C;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this.Engine + 0x4B0) + 0x20);
                goto L_1FBF144;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(this.Engine + 0x4B0) + 0x20);
            L_1FBF144:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1FBF17C;
            if (this.Engine == 0) {
                x0 = t2;
                goto L_1FBF18C;
            }
            if (MEM64(this.Engine + 0x4B0) == 0) {
                x0 = t2;
                goto L_1FBF18C;
            }
            Pixelfactor.IP.Engine.PlayerWaypointController.PopulateWaypointCacheFromMission(t2, MEM64(MEM64(this.Engine + 0x4B0) + 0x20)); // tail call
            return;
            L_1FBF17C:
            return;
            L_1FBF18C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBF618 Offset: 0x1FBF618
        public void PopulateWaypointCacheFromMission(Mission mission)
        {
            if ((*(0x3B0B221) & 1) != 0) {
                x1 = mission;
                x19 = mission;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.PlayerWaypointController));
                goto L_1FBF64C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerWaypointController));
            *(0x3B0B221) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.PlayerWaypointController));
            L_1FBF64C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FBF65C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FBF65C:
            if (mission == 0) goto L_1FBF688;
            goto MEM64(MEM64(mission) + 0x218); // indirect jump / switch
            L_1FBF688:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBF68C Offset: 0x1FBF68C
        public void .ctor()
        {
            if ((*(0x3B0B222) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<PlayerWaypointPath>));
                goto L_1FBF6D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypointPath>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<PlayerWaypointPath>));
            *(0x3B0B222) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<PlayerWaypointPath>));
            L_1FBF6D0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FBF750;
            System.Collections.Generic.List<object>.ctor(x0, 0x10);
            this.missionPathCache = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1FBF750;
            System.Collections.Generic.List<object>.ctor(x0, 0x10);
            this.activeMissionPaths = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            this.MaxMissionPaths = 8;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1FBF750:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBF754 Offset: 0x1FBF754
        private static void .cctor()
        {
            if ((*(0x3B0B223) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<PlayerWaypoint>));
                goto L_1FBF79C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PlayerWaypoint>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<PlayerWaypoint>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PlayerWaypointController));
            *(0x3B0B223) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<PlayerWaypoint>));
            L_1FBF79C:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_1FBF7E8;
            System.Collections.Generic.List<PlayerWaypoint>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.PlayerWaypointController) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.PlayerWaypointController) + 0xB8), x0); // tail call
            return;
            L_1FBF7E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
