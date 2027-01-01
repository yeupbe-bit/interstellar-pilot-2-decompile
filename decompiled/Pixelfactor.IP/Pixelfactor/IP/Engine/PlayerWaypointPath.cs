// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1350
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class PlayerWaypointPath
    {
        // ---- Fields ----
        private int <UniqueId>k__BackingField; // 0x10
        public bool AutoRemoveWaypoint; // 0x14
        private Sector lastKnownPlayerScene; // 0x18
        private float nextWaypointPathCalc; // 0x20
        private Nullable<PlayerWaypoint> waypoint; // 0x28
        private PlayerWaypointController waypointController; // 0x58
        private bool waypointHasChanged; // 0x60
        private List<WorldNavpoint> waypointPath; // 0x68
        public float WaypointPathCalculationFrequency; // 0x70
        private bool <IsCustomPath>k__BackingField; // 0x74

        // ---- Methods ----

        // RVA: 0x1FBF7EC Offset: 0x1FBF7EC
        public int get_UniqueId()
        {
            return this.<UniqueId>k__BackingField;
        }

        // RVA: 0x1FBF7F4 Offset: 0x1FBF7F4
        public void set_UniqueId(int value)
        {
            this.<UniqueId>k__BackingField = value;
            return;
        }

        // RVA: 0x1FBF7FC Offset: 0x1FBF7FC
        public bool get_IsCustomPath()
        {
            return this.<IsCustomPath>k__BackingField;
        }

        // RVA: 0x1FBF804 Offset: 0x1FBF804
        public void set_IsCustomPath(bool value)
        {
            this.<IsCustomPath>k__BackingField = (value & 1);
            return;
        }

        // RVA: 0x1FBE84C Offset: 0x1FBE84C
        public void .ctor(PlayerWaypointController waypointController)
        {
            if ((*(0x3B0B224) & 1) != 0) {
                x1 = waypointController;
                x19 = waypointController;
                x20 = this;
                x22 = &slot(typeof(System.Collections.Generic.List<WorldNavpoint>));
                goto L_1FBE894;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<WorldNavpoint>));
            *(0x3B0B224) = 1;
            x22 = &slot(typeof(System.Collections.Generic.List<WorldNavpoint>));
            L_1FBE894:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1FBE8F4;
            System.Collections.Generic.List<WorldNavpoint>.ctor(x0);
            this.waypointPath = x0;
            IL2CPP_WRITE_BARRIER((this + 0x68), x0);
            this.WaypointPathCalculationFrequency = 0x40000000;
            System.Object.ctor(this);
            this.waypointController = waypointController;
            IL2CPP_WRITE_BARRIER((this + 0x58), waypointController); // tail call
            return;
            L_1FBE8F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBF810 Offset: 0x1FBF810
        public Color get_WaypointColor()
        {
            if ((*(0x3B0B225) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FBF844;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0B225) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FBF844:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = this.<IsCustomPath>k__BackingField;
                goto L_1FBF858;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = this.<IsCustomPath>k__BackingField;
            L_1FBF858:
            if (*(0x3B07B16) != 0) goto L_1FBF878;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FBF878:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FBF88C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FBF88C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FBF8EC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FBF8EC;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) == 0) goto L_1FBF8EC;
            if (x19 == 0) {
                x11 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8);
                x8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268);
                goto L_1FBF8C0;
            }
            x10 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) + 0xc8);
            x11 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) + 0xcc);
            x8 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) + 0xc0);
            x9 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0xE8) + 0xc4);
            goto L_1FBF8D0;
            L_1FBF8C0:
            x10 = (x11 + 0xb8);
            x11 = (x11 + 0xbc);
            x8 = (x11 + 0xb0);
            x9 = (x11 + 0xb4);
            L_1FBF8D0:
            return x0;
            L_1FBF8EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBF8F0 Offset: 0x1FBF8F0
        public Nullable<PlayerWaypoint> get_Waypoint()
        {
            MEM64(x8) = this.waypoint;
            MEM64(x8 + 0x10) = MEM64(this + 0x38);
            MEM64(x8 + 0x18) = MEM64(this + 0x48);
            return this;
        }

        // RVA: 0x1FBF570 Offset: 0x1FBF570
        public void set_Waypoint(Nullable<PlayerWaypoint> value)
        {
            if ((*(0x3B0B226) & 1) != 0) {
                x0 = this;
                x19 = this;
                x20 = value;
                goto L_1FBF5AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>.get_HasValue()));
            *(0x3B0B226) = 1;
            L_1FBF5AC:
            MEM64(this + 0x48) = MEM64(value + 0x18);
            MEM64(this + 0x38) = MEM64(value + 0x10);
            this.waypoint = MEM64(value);
            IL2CPP_WRITE_BARRIER((this + 0x38), 0);
            if (this.waypoint != 0) goto L_1FBF600;
            if (this.waypointPath == 0) goto L_1FBF614;
            MEM32(this.waypointPath + 0x18) = 0;
            MEM32(this.waypointPath + 0x1C) = (MEM32(this.waypointPath + 0x1C) + 1);
            if (MEM32(this.waypointPath + 0x18) < 1) goto L_1FBF600;
            System.Array.Clear(MEM64(this.waypointPath + 0x10), 0, MEM32(this.waypointPath + 0x18));
            L_1FBF600:
            this.waypointHasChanged = 1;
            return;
            L_1FBF614:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBF914 Offset: 0x1FBF914
        public List<WorldNavpoint> get_Waypoints()
        {
            return this.waypointPath;
        }

        // RVA: 0x1FBF91C Offset: 0x1FBF91C
        public bool get_HasValidPath()
        {
        }

        // RVA: 0x1FBF98C Offset: 0x1FBF98C
        public GamePlayer get_Player()
        {
            if (this.waypointController == 0) {
                x0 = this;
                goto L_1FBF9AC;
            }
            if (MEM64(this.waypointController + 0x20) == 0) goto L_1FBF9AC;
            return MEM64(MEM64(this.waypointController + 0x20) + 0x4B0);
            L_1FBF9AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBF9B0 Offset: 0x1FBF9B0
        public PlayerWaypointController get_WaypointController()
        {
            return this.waypointController;
        }

        // RVA: 0x1FBF9B8 Offset: 0x1FBF9B8
        public bool get_HasWaypoint()
        {
            if ((*(0x3B0B227) & 1) != 0) {
                x19 = this;
                goto L_1FBF9E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>.get_HasValue()));
            *(0x3B0B227) = 1;
            L_1FBF9E4:
            return this.waypoint;
        }

        // RVA: 0x1FBF920 Offset: 0x1FBF920
        public bool get_HasPath()
        {
            if ((*(0x3B0B228) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FBF958;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>.get_HasValue()));
            *(0x3B0B228) = 1;
            L_1FBF958:
            if (this.waypoint == 0) goto L_1FBF978;
            if (this.waypointPath == 0) goto L_1FBF988;
            x0 = (MEM32(this.waypointPath + 0x18) > 0 ? 1 : 0);
            goto L_1FBF97C;
            L_1FBF978:
            x0 = 0;
            L_1FBF97C:
            return x0;
            L_1FBF988:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBF908 Offset: 0x1FBF908
        public void NotifyWaypointChanged()
        {
            this.waypointHasChanged = 1;
            return;
        }

        // RVA: 0x1FBF9F4 Offset: 0x1FBF9F4
        public bool IsFirstNavpoint(Unit unit)
        {
            if ((*(0x3B0B229) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_1FBFA34;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B229) = 1;
            L_1FBFA34:
            t1 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_HasPath(this);
            if ((t1 & 1) == 0) goto L_1FBFA90;
            if (this.waypointPath == 0) {
                x0 = this.waypointPath;
                goto L_1FBFAA8;
            }
            System.Collections.Generic.List<WorldNavpoint>.get_Item(this.waypointPath, 0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1FBFA7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = &slot(typeof(UnityEngine.Object));
            L_1FBFA7C:
            t2 = UnityEngine.Object.op_Equality(x20, unit);
            x0 = t2;
            goto L_1FBFA94;
            L_1FBFA90:
            x0 = 0;
            L_1FBFA94:
            return (x0 & 1);
            L_1FBFAA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBFAAC Offset: 0x1FBFAAC
        public bool GetFirstWaypoint(ref WorldNavpoint n)
        {
            if ((*(0x3B0B22A) & 1) != 0) {
                x1 = n;
                x19 = n;
                x20 = this;
                goto L_1FBFAE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            *(0x3B0B22A) = 1;
            L_1FBFAE0:
            t1 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_HasPath(this);
            if ((t1 & 1) == 0) goto L_1FBFB3C;
            if (this.waypointPath == 0) {
                x0 = this.waypointPath;
                goto L_1FBFB50;
            }
            System.Collections.Generic.List<WorldNavpoint>.get_Item(this.waypointPath, 0);
            local_50 = local_28;
            local_30 = local_8;
            local_38 = local_18;
            MEM64(n + 0x20) = local_28;
            MEM64(n) = local_8;
            MEM64(n + 0x8) = local_18;
            IL2CPP_WRITE_BARRIER(n, 0);
            x0 = 1;
            goto L_1FBFB40;
            L_1FBFB3C:
            x0 = 0;
            L_1FBFB40:
            return x0;
            L_1FBFB50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBFB54 Offset: 0x1FBFB54
        public bool LostTrackOfCustomPathTarget(Unit unit)
        {
            if ((*(0x3B0B22B) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x20 = unit;
                goto L_1FBFBB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0B22B) = 1;
            L_1FBFBB4:
            if (unit == 0) goto L_1FBFD08;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = MEM8(unit + 0x18);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1FBFBD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = MEM8(unit + 0x18);
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1FBFBD4:
            if (*(0x3B07B16) != 0) goto L_1FBFBF4;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1FBFBF4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1FBFC08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1FBFC08:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1FBFD08;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1FBFD08;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120) == 0) goto L_1FBFD08;
            System.Nullable<PlayerWaypoint>.get_Value((this + 0x28));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f8 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120)[(x20 == 0 ? 0x18 : 0x24)]);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FBFC6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f8 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x120)[(x20 == 0 ? 0x18 : 0x24)]);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FBFC6C:
            if (*(0x3B067FB) != 0) goto L_1FBFC8C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FBFC8C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FBFCA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FBFCA0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FBFD08;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.UnitExtensions) + 0xE0) != 0) {
                x20 = t1;
                goto L_1FBFCD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            x20 = t1;
            L_1FBFCD4:
            t2 = Pixelfactor.IP.Engine.UnitExtensions.IsDiscoveredByFaction(this, x20, 0);
            return ((-t2) & 1);
            L_1FBFD08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBEA8C Offset: 0x1FBEA8C
        public void UpdatePath(bool forcePathRefresh = False)
        {
            if ((*(0x3B0B22C) & 1) != 0) {
                x1 = forcePathRefresh;
                x19 = this;
                x20 = forcePathRefresh;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_1FBEB2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Lost track of target waypoint" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Waypoint Reached" /* string literal */);
            *(0x3B0B22C) = 1;
            x24 = &slot(typeof(UnityEngine.Object));
            L_1FBEB2C:
            local_140 = 0;
            local_120 = f0;
            local_128 = f0;
            t1 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_Player(this);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t1;
                goto L_1FBEB58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t1;
            L_1FBEB58:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1FBF038;
            t3 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_Player(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FBF058;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = MEM64(t3 + 0x48);
                goto L_1FBEB90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = MEM64(t3 + 0x48);
            L_1FBEB90:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1FBF038;
            t5 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_Player(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1FBF058;
            }
            t6 = Pixelfactor.IP.Engine.GamePlayer.get_Sector(t5);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t6;
                goto L_1FBEBD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t6;
            L_1FBEBD0:
            t7 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t7 & 1) == 0) goto L_1FBF038;
            if (this.waypoint == 0) goto L_1FBF038;
            t8 = System.Nullable<PlayerWaypoint>.get_Value((this + 0x28));
            local_120 = local_f0;
            local_128 = local_f8;
            local_140 = local_110;
            t9 = Pixelfactor.IP.Engine.PlayerWaypoint.IsValid((sp + 0x120));
            if ((t9 & 1) == 0) goto L_1FBED6C;
            if (this.<IsCustomPath>k__BackingField == 0) goto L_1FBED80;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1FBEC3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1FBEC3C:
            t10 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t10 & 1) == 0) goto L_1FBED80;
            t11 = Pixelfactor.IP.Engine.PlayerWaypointPath.LostTrackOfCustomPathTarget(this, x21);
            if ((t11 & 1) == 0) goto L_1FBED80;
            if (*(0x3B067FC) != 0) {
                x0 = t11;
                goto L_1FBEC80;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1FBEC80:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1FBF058;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_1FBF058;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), "Lost track of target waypoint" /* string literal */, 0, 0);
            t12 = Pixelfactor.IP.Engine.PlayerWaypoint.GetTargetSector((sp + 0x120));
            t13 = Pixelfactor.IP.Engine.PlayerWaypoint.GetTargetSectorPosition((sp + 0x120));
            local_110 = 0;
            local_f0 = f0;
            local_f8 = f0;
            local_f8 = t12;
            IL2CPP_WRITE_BARRIER(((sp + 0xf0) | 8), t12);
            local_100 = f0;
            local_108 = f2;
            local_104 = f1;
            local_100 = f2;
            local_108 = f2;
            local_f0 = f2;
            local_e0 = 0;
            local_c0 = f0;
            local_c8 = t12;
            local_150 = f0;
            local_158 = t12;
            local_170 = 0;
            System.Nullable<PlayerWaypoint>.ctor((sp + 0xf0), (sp + 0x150));
            local_90 = f2;
            local_98 = t12;
            local_b0 = 0;
            Pixelfactor.IP.Engine.PlayerWaypointPath.set_Waypoint(this, (sp + 0x90));
            this.AutoRemoveWaypoint = 1;
            goto L_1FBF038;
            L_1FBED6C:
            local_10 = f0;
            local_18 = f0;
            local_0 = f0;
            x1 = sp;
            goto L_1FBEE00;
            L_1FBED80:
            t14 = Pixelfactor.IP.Engine.PlayerWaypointPath.IsPlayerAtWaypoint(this);
            if ((t14 & 1) == 0) {
                x0 = t14;
                goto L_1FBEE0C;
            }
            if (this.AutoRemoveWaypoint == 0) {
                x0 = t14;
                goto L_1FBEE0C;
            }
            if (*(0x3B067FC) != 0) {
                x0 = t14;
                goto L_1FBEDB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            L_1FBEDB4:
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) goto L_1FBF058;
            if (MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60) == 0) {
                x0 = MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60);
                goto L_1FBF058;
            }
            Pixelfactor.IP.UI.HudQuickMsg.AddMessage(MEM64(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) + 0x60), "Waypoint Reached" /* string literal */, 0, 0);
            local_70 = f0;
            local_78 = f0;
            local_60 = f0;
            x1 = (sp + 0x60);
            L_1FBEE00:
            Pixelfactor.IP.Engine.PlayerWaypointPath.set_Waypoint(this, x1);
            goto L_1FBF038;
            L_1FBEE0C:
            t15 = Pixelfactor.IP.Engine.PlayerWaypoint.get_IsMovingTarget((sp + 0x120));
            if ((t15 & 1) == 0) goto L_1FBEF28;
            if (&slot(methodof(System.Nullable<PlayerWaypoint>..ctor())) == 0) {
                x0 = t15;
                goto L_1FBF058;
            }
            t16 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_Player(this);
            if (t16 == 0) {
                x0 = t16;
                goto L_1FBF058;
            }
            t17 = Pixelfactor.IP.Engine.GamePlayer.get_Sector(t16);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = &slot(methodof(System.Nullable<PlayerWaypoint>..ctor()));
                x22 = MEM64(&slot(methodof(System.Nullable<PlayerWaypoint>..ctor())) + 0x20);
                x23 = t17;
                goto L_1FBEE50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = &slot(methodof(System.Nullable<PlayerWaypoint>..ctor()));
            x22 = MEM64(&slot(methodof(System.Nullable<PlayerWaypoint>..ctor())) + 0x20);
            x23 = t17;
            L_1FBEE50:
            t18 = UnityEngine.Object.op_Equality(x22, x23);
            if ((t18 & 1) == 0) goto L_1FBEF28;
            if (this.waypointPath == 0) {
                x0 = t18;
                goto L_1FBF058;
            }
            MEM32(this.waypointPath + 0x18) = 0;
            MEM32(this.waypointPath + 0x1C) = (MEM32(this.waypointPath + 0x1C) + 1);
            if (MEM32(this.waypointPath + 0x18) < 1) {
                x2 = MEM32(this.waypointPath + 0x18);
                x20 = this.waypointPath;
                x8 = (MEM32(this.waypointPath + 0x1C) + 1);
                goto L_1FBEE94;
            }
            System.Array.Clear(MEM64(this.waypointPath + 0x10), 0, MEM32(this.waypointPath + 0x18));
            x20 = this.waypointPath;
            L_1FBEE94:
            t19 = Pixelfactor.IP.Engine.WorldNavpoint.FromUnit(x21);
            local_30 = f2;
            local_38 = t12;
            local_50 = 0;
            if (x20 == 0) {
                x0 = t19;
                goto L_1FBF058;
            }
            local_150 = f2;
            local_158 = t12;
            local_170 = 0;
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t19;
                goto L_1FBF058;
            }
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x10 = methodof(System.Collections.Generic.List<WorldNavpoint>.Add());
                goto L_1FBEFEC;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + (MEM64(x20 + 0x18) * 0x28)) + 0x40) = 0;
            MEM64((MEM64(x20 + 0x10) + (MEM64(x20 + 0x18) * 0x28)) + 0x20) = f2;
            MEM64((MEM64(x20 + 0x10) + (MEM64(x20 + 0x18) * 0x28)) + 0x28) = t12;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + (MEM64(x20 + 0x18) * 0x28)) + 0x20), 0);
            goto L_1FBF014;
            L_1FBEF28:
            if ((x20 & 1) != 0) goto L_1FBEFA4;
            t20 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_Player(this);
            if (t20 == 0) {
                x0 = t20;
                goto L_1FBF058;
            }
            t21 = Pixelfactor.IP.Engine.GamePlayer.get_Sector(t20);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x20 = this.lastKnownPlayerScene;
                x21 = t21;
                goto L_1FBEF5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = this.lastKnownPlayerScene;
            x21 = t21;
            L_1FBEF5C:
            t22 = UnityEngine.Object.op_Inequality(x21, x20);
            if ((t22 & 1) != 0) goto L_1FBEF90;
            if (this.waypointHasChanged != 0) goto L_1FBEF90;
            t23 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_HasPath(this);
            if ((t23 & 1) == 0) goto L_1FBEF90;
            t24 = Pixelfactor.IP.Engine.PlayerWaypoint.get_IsMovingTarget((sp + 0x120));
            if ((t24 & 1) == 0) goto L_1FBF038;
            L_1FBEF90:
            t25 = UnityEngine.Time.get_time();
            if (t25 <= this.nextWaypointPathCalc) goto L_1FBF038;
            L_1FBEFA4:
            this.waypointHasChanged = 0;
            t26 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_Player(this);
            if (t26 == 0) {
                x0 = t26;
                goto L_1FBF058;
            }
            t27 = Pixelfactor.IP.Engine.GamePlayer.get_Sector(t26);
            this.lastKnownPlayerScene = t27;
            IL2CPP_WRITE_BARRIER((this + 0x18), t27);
            Pixelfactor.IP.Engine.PlayerWaypointPath.PathFind(this);
            t28 = UnityEngine.Time.get_time();
            this.nextWaypointPathCalc = (t28 + this.WaypointPathCalculationFrequency);
            goto L_1FBF038;
            L_1FBEFEC:
            local_f0 = f2;
            local_f8 = t12;
            local_110 = 0;
            System.Collections.Generic.List<WorldNavpoint>.AddWithResize(x20, (sp + 0xf0));
            L_1FBF014:
            t29 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_Player(this);
            if (t29 == 0) {
                x0 = t29;
                goto L_1FBF058;
            }
            t30 = Pixelfactor.IP.Engine.GamePlayer.get_Sector(t29);
            this.lastKnownPlayerScene = t30;
            IL2CPP_WRITE_BARRIER((this + 0x18), t30);
            L_1FBF038:
            return;
            L_1FBF058:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBFE24 Offset: 0x1FBFE24
        private void PathFind()
        {
            if ((*(0x3B0B22D) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1FBFEC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<WorldNavpoint>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT("Could not calculate player waypoint path" /* string literal */);
            *(0x3B0B22D) = 1;
            L_1FBFEC4:
            local_50 = 0;
            local_20 = 0;
            local_30 = f0;
            local_38 = f0;
            local_0 = f0;
            local_8 = f0;
            if (this.waypointPath == 0) goto L_1FC0150;
            MEM32(this.waypointPath + 0x18) = 0;
            MEM32(this.waypointPath + 0x1C) = (MEM32(this.waypointPath + 0x1C) + 1);
            if (MEM32(this.waypointPath + 0x18) < 1) {
                x2 = MEM32(this.waypointPath + 0x18);
                x20 = &slot(methodof(System.Nullable<PlayerWaypoint>.get_Value()));
                x8 = this.waypointPath;
                goto L_1FBFF0C;
            }
            System.Array.Clear(MEM64(this.waypointPath + 0x10), 0, MEM32(this.waypointPath + 0x18));
            x20 = &slot(methodof(System.Nullable<PlayerWaypoint>.get_Value()));
            L_1FBFF0C:
            System.Nullable<PlayerWaypoint>.get_Value((this + 0x28));
            local_30 = local_60;
            local_38 = local_68;
            local_50 = local_80;
            t1 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_Player(this);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FC0150;
            }
            t2 = Pixelfactor.IP.Engine.GamePlayer.get_Sector(t1);
            t3 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_Player(this);
            if (t3 == 0) {
                x0 = t3;
                goto L_1FC0150;
            }
            if (MEM64(t3 + 0x48) == 0) {
                x0 = t3;
                goto L_1FC0150;
            }
            if (MEM64(MEM64(t3 + 0x48) + 0x68) == 0) {
                x0 = MEM64(MEM64(t3 + 0x48) + 0x68);
                goto L_1FC0150;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(MEM64(MEM64(t3 + 0x48) + 0x68)) + 0x1B8))(MEM64(MEM64(t3 + 0x48) + 0x68), MEM64(MEM64(MEM64(MEM64(t3 + 0x48) + 0x68)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            t5 = Pixelfactor.IP.Engine.PlayerWaypoint.GetTargetSector((sp + 0x30));
            Pixelfactor.IP.Engine.PlayerWaypoint.GetTargetSectorPosition((sp + 0x30));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                x20 = t2;
                x21 = t5;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FBFFB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            x20 = t2;
            x21 = t5;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FBFFB0:
            if (*(0x3B067FB) != 0) goto L_1FBFFD0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1FBFFD0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1FBFFE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1FBFFE4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1FC0150;
            }
            t6 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder) + 0xE0) != 0) {
                x22 = this.waypointPath;
                x23 = t6;
                goto L_1FC001C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder));
            x22 = this.waypointPath;
            x23 = t6;
            L_1FC001C:
            t7 = Pixelfactor.IP.Engine.Pathfinding.AdvPathfinder.Pathfind(x20, x21, x23, 1, x22, 0, x6);
            if (((t7 >> 32) & 1) != 0) goto L_1FC00B8;
            if (MEM32(typeof(Pixelfactor.IP.LogWrapper) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1FC006C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.LogWrapper));
            x20 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1FC006C:
            t8 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t8 & 1) == 0) goto L_1FC0130;
            t9 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_Player(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t9;
                x21 = &slot("Could not calculate player waypoint path" /* string literal */);
                goto L_1FC00A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t9;
            x21 = &slot("Could not calculate player waypoint path" /* string literal */);
            L_1FC00A0:
            Pixelfactor.IP.LogWrapper.Log(MEM64(x21), x19, 2);
            goto L_1FC0130;
            L_1FC00B8:
            if (MEM64(x19 + 0x68) == 0) {
                x0 = MEM64(x19 + 0x68);
                goto L_1FC0150;
            }
            t10 = System.Collections.Generic.List<WorldNavpoint>.get_Item(MEM64(x19 + 0x68), (MEM32(MEM64(x19 + 0x68) + 0x18) - 1));
            local_0 = local_60;
            local_8 = local_68;
            local_18 = local_80;
            local_20 = local_80;
            IL2CPP_WRITE_BARRIER((sp + 0x18), local_80);
            if (MEM64(x19 + 0x68) == 0) {
                x0 = MEM64(x19 + 0x68);
                goto L_1FC0150;
            }
            local_60 = local_60;
            local_68 = local_68;
            local_80 = local_80;
            System.Collections.Generic.List<WorldNavpoint>.set_Item(MEM64(x19 + 0x68), (MEM32(MEM64(x19 + 0x68) + 0x18) - 1), (sp + 0x60));
            L_1FC0130:
            return;
            L_1FC0150:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1FBFD0C Offset: 0x1FBFD0C
        private bool IsPlayerAtWaypoint()
        {
            if ((*(0x3B0B22E) & 1) != 0) {
                x19 = 0x3b0b000;
                x20 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                x23 = &slot(methodof(System.Nullable<PlayerWaypoint>.get_Value()));
                x8 = *(0x3B0B22E);
                goto L_1FBFD5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<PlayerWaypoint>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B22E) = 1;
            x19 = 0x3b0b000;
            x22 = &slot(typeof(UnityEngine.Object));
            x23 = &slot(methodof(System.Nullable<PlayerWaypoint>.get_Value()));
            x8 = 1;
            L_1FBFD5C:
            System.Nullable<PlayerWaypoint>.get_Value((this + 0x28));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = (this + 0x28);
                goto L_1FBFD84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = (this + 0x28);
            L_1FBFD84:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1FBFE04;
            t2 = Pixelfactor.IP.Engine.PlayerWaypointPath.get_Player(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1FBFE20;
            }
            if (MEM64(t2 + 0x48) == 0) {
                x0 = t2;
                goto L_1FBFE20;
            }
            t3 = Pixelfactor.IP.Engine.Unit.GetRoot(MEM64(MEM64(t2 + 0x48) + 0x68));
            System.Nullable<PlayerWaypoint>.get_Value(x19);
            t4 = Pixelfactor.IP.Engine.Unit.GetRoot(local_28);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t4;
                x20 = t3;
                goto L_1FBFDF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t4;
            x20 = t3;
            L_1FBFDF0:
            t5 = UnityEngine.Object.op_Equality(x20, x19);
            x0 = t5;
            goto L_1FBFE08;
            L_1FBFE04:
            x0 = 0;
            L_1FBFE08:
            return (x0 & 1);
            L_1FBFE20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
