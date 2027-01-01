// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1237
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class Wormhole : MonoBehaviour
    {
        // ---- Fields ----
        private Sector actualTargetSector; // 0x18
        public float DistanceMultiplier; // 0x20
        private EngineASX engine; // 0x28
        public bool IsUnstable; // 0x30
        public Vector3 ManualTargetSectorPosition; // 0x34
        public Vector3 ManualTargetRotation; // 0x40
        private Sector manualTargetSector; // 0x50
        private double nextUnstableChgTargetTime; // 0x58
        public Wormhole TargetGate; // 0x60
        private Unit unit; // 0x68

        // ---- Methods ----

        // RVA: 0x1F670B8 Offset: 0x1F670B8
        public Sector get_ManualTargetSector()
        {
            return this.manualTargetSector;
        }

        // RVA: 0x1F670C0 Offset: 0x1F670C0
        public void set_ManualTargetSector(Sector value)
        {
            if ((*(0x3B0AE8F) & 1) != 0) {
                x1 = value;
                x19 = this;
                x20 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F670FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE8F) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F670FC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = (this + 0x50);
                x22 = this.manualTargetSector;
                goto L_1F67114;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = (this + 0x50);
            x22 = this.manualTargetSector;
            L_1F67114:
            t1 = UnityEngine.Object.op_Inequality(x22, value);
            if ((t1 & 1) == 0) goto L_1F67158;
            this.manualTargetSector = value;
            IL2CPP_WRITE_BARRIER(x21, value);
            t2 = Pixelfactor.IP.Engine.Wormhole.CalcTargetSector(this);
            Pixelfactor.IP.Engine.Wormhole.set_ActualTargetSector(this, t2); // tail call
            return;
            L_1F67158:
            return;
        }

        // RVA: 0x1F67184 Offset: 0x1F67184
        public Sector get_ActualTargetSector()
        {
            return this.actualTargetSector;
        }

        // RVA: 0x1F6718C Offset: 0x1F6718C
        private void set_ActualTargetSector(Sector value)
        {
            if ((*(0x3B0AE90) & 1) != 0) {
                x1 = value;
                x19 = this;
                x22 = value;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F671C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE90) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F671C8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = (this + 0x18);
                x21 = this.actualTargetSector;
                goto L_1F671E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = (this + 0x18);
            x21 = this.actualTargetSector;
            L_1F671E0:
            t1 = UnityEngine.Object.op_Inequality(x21, value);
            if ((t1 & 1) == 0) goto L_1F672CC;
            this.actualTargetSector = value;
            IL2CPP_WRITE_BARRIER(x20, value);
            t2 = Pixelfactor.IP.Engine.Wormhole.get_Sector(this);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = this.actualTargetSector;
                x22 = t2;
                goto L_1F67228;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = this.actualTargetSector;
            x22 = t2;
            L_1F67228:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) goto L_1F672CC;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F6724C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F6724C:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1F6727C;
            t5 = Pixelfactor.IP.Engine.Wormhole.get_Sector(this);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F672DC;
            }
            Pixelfactor.IP.Engine.Sector.RemoveNeighbor(t5, x21, this);
            L_1F6727C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x20);
                goto L_1F67290;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x20);
            L_1F67290:
            t6 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t6 & 1) == 0) goto L_1F672CC;
            t7 = Pixelfactor.IP.Engine.Wormhole.get_Sector(this);
            if (t7 == 0) {
                x0 = t7;
                goto L_1F672DC;
            }
            Pixelfactor.IP.Engine.Sector.AddNeighbor(t7, this.actualTargetSector, this); // tail call
            return;
            L_1F672CC:
            return;
            L_1F672DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F67360 Offset: 0x1F67360
        internal bool IsEnterable()
        {
            if ((*(0x3B0AE91) & 1) != 0) {
                x19 = this;
                goto L_1F6738C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE91) = 1;
            L_1F6738C:
            if (this.unit == 0) goto L_1F673D0;
            if (MEM8(this.unit + 0x30) == 0) goto L_1F673D0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = this.actualTargetSector;
                goto L_1F673B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = this.actualTargetSector;
            L_1F673B8:
            return UnityEngine.Object.op_Inequality(x19, 0); // tail call
            L_1F673D0:
            return 0;
        }

        // RVA: 0x1F673E0 Offset: 0x1F673E0
        public Unit get_Unit()
        {
            return this.unit;
        }

        // RVA: 0x1F672E0 Offset: 0x1F672E0
        public Sector get_Sector()
        {
            if ((*(0x3B0AE92) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F67314;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE92) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F67314:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.unit;
                goto L_1F67328;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.unit;
            L_1F67328:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F67350;
            }
            if (this.unit == 0) {
                x0 = 0;
                goto L_1F6735C;
            }
            x0 = MEM64(this.unit + 0x20);
            L_1F67350:
            return x0;
            L_1F6735C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F673E8 Offset: 0x1F673E8
        public void Init(Unit unit)
        {
            if ((*(0x3B0AE93) & 1) != 0) {
                x1 = unit;
                x19 = this;
                x20 = unit;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F67430;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE93) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F67430:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F67440;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F67440:
            if (*(0x3B067FB) != 0) goto L_1F67460;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F67460:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F67474;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F67474:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x28), MEM64(MEM64(x0 + 0xB8) + 0x10));
            this.unit = unit;
            IL2CPP_WRITE_BARRIER((this + 0x68), unit);
            if (MEM64((this + 0x68)) == 0) goto L_1F674FC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = (this + 0x68);
                x20 = MEM64(MEM64((this + 0x68)) + 0x90);
                goto L_1F674BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = (this + 0x68);
            x20 = MEM64(MEM64((this + 0x68)) + 0x90);
            L_1F674BC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F674EC;
            if (MEM64(x19) == 0) {
                x0 = t1;
                goto L_1F674FC;
            }
            if (MEM64(MEM64(x19) + 0x90) == 0) {
                x0 = t1;
                goto L_1F674FC;
            }
            MEM8(MEM64(MEM64(x19) + 0x90) + 0x2C) = 1;
            MEM8(MEM64(MEM64(x19) + 0x90) + 0x18) = 0;
            L_1F674EC:
            return;
            L_1F674FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F67500 Offset: 0x1F67500
        public void InitGateTargets()
        {
            if ((*(0x3B0AE94) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F67534;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE94) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F67534:
            t1 = Pixelfactor.IP.Engine.Wormhole.CalcTargetSector(this);
            Pixelfactor.IP.Engine.Wormhole.set_ActualTargetSector(this, t1);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TargetGate;
                goto L_1F6755C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TargetGate;
            L_1F6755C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F67580;
            Pixelfactor.IP.Engine.Wormhole.OnTargetGateChanged(this); // tail call
            return;
            L_1F67580:
            return;
        }

        // RVA: 0x1F6758C Offset: 0x1F6758C
        public void OnTargetGateChanged()
        {
            if ((*(0x3B0AE95) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F675C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE95) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F675C0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TargetGate;
                goto L_1F675D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TargetGate;
            L_1F675D4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F67604;
            if (this.TargetGate == 0) {
                x0 = t1;
                goto L_1F67620;
            }
            if (MEM64(this.TargetGate + 0x68) == 0) {
                x0 = MEM64(this.TargetGate + 0x68);
                goto L_1F67620;
            }
            Pixelfactor.IP.Engine.Unit.Init(MEM64(this.TargetGate + 0x68), 1);
            L_1F67604:
            t2 = Pixelfactor.IP.Engine.Wormhole.CalcTargetSector(this);
            Pixelfactor.IP.Engine.Wormhole.set_ActualTargetSector(this, t2); // tail call
            return;
            L_1F67620:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F67624 Offset: 0x1F67624
        public void ValidateTargetGate()
        {
            if ((*(0x3B0AE96) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F6768C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Array.Empty<object>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("My Target gate is myself!" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("My Target gate does not point back to me" /* string literal */);
            *(0x3B0AE96) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F6768C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = this.TargetGate;
                goto L_1F676A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = this.TargetGate;
            L_1F676A0:
            t1 = UnityEngine.Object.op_Equality(x20, this);
            if ((t1 & 1) == 0) {
                x0 = t1;
                x21 = &slot(typeof(UnityEngine.Debug));
                x23 = &slot(methodof(System.Array.Empty<object>()));
                goto L_1F67750;
            }
            if (MEM64(methodof(System.Array.Empty<object>()) + 0x38) != 0) {
                x20 = methodof(System.Array.Empty<object>());
                x21 = &slot(typeof(UnityEngine.Debug));
                x23 = &slot(methodof(System.Array.Empty<object>()));
                x8 = MEM64(methodof(System.Array.Empty<object>()) + 0x38);
                goto L_1F676DC;
            }
            il2cpp_helper_0xAFFFA8(methodof(System.Array.Empty<object>()));
            x20 = methodof(System.Array.Empty<object>());
            x21 = &slot(typeof(UnityEngine.Debug));
            x23 = &slot(methodof(System.Array.Empty<object>()));
            x8 = MEM64(methodof(System.Array.Empty<object>()) + 0x38);
            L_1F676DC:
            if ((MEM8(MEM64(x8 + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x10);
                goto L_1F676EC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x10));
            L_1F676EC:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F676F8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1F676F8:
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x20 + 0x38) + 0x10);
                x20 = &slot("My Target gate is myself!" /* string literal */);
                goto L_1F67714;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x10));
            x20 = &slot("My Target gate is myself!" /* string literal */);
            L_1F67714:
            t2 = System.String.Format(MEM64(x20), MEM64(MEM64(x0 + 0xB8)));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t2;
                goto L_1F67740;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t2;
            L_1F67740:
            UnityEngine.Debug.LogError(x20, this);
            L_1F67750:
            if (this.TargetGate == 0) goto L_1F67858;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.TargetGate + 0x60);
                goto L_1F6776C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.TargetGate + 0x60);
            L_1F6776C:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1F67848;
            if (this.TargetGate == 0) {
                x0 = t3;
                goto L_1F67858;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.TargetGate + 0x60);
                goto L_1F6779C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.TargetGate + 0x60);
            L_1F6779C:
            t4 = UnityEngine.Object.op_Inequality(x20, this);
            if ((t4 & 1) == 0) goto L_1F67848;
            if (MEM64(MEM64(x23) + 0x38) != 0) {
                x20 = MEM64(x23);
                x8 = MEM64(MEM64(x23) + 0x38);
                goto L_1F677C8;
            }
            il2cpp_helper_0xAFFFA8(MEM64(x23));
            x20 = MEM64(x23);
            x8 = MEM64(MEM64(x23) + 0x38);
            L_1F677C8:
            if ((MEM8(MEM64(x8 + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(x8 + 0x10);
                goto L_1F677D8;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8 + 0x10));
            L_1F677D8:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F677E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1F677E4:
            if ((MEM8(MEM64(MEM64(x20 + 0x38) + 0x10) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(x20 + 0x38) + 0x10);
                x20 = &slot("My Target gate does not point back to me" /* string literal */);
                goto L_1F67800;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x20 + 0x38) + 0x10));
            x20 = &slot("My Target gate does not point back to me" /* string literal */);
            L_1F67800:
            t5 = System.String.Format(MEM64(x20), MEM64(MEM64(x0 + 0xB8)));
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t5;
                goto L_1F6782C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t5;
            L_1F6782C:
            UnityEngine.Debug.LogError(x20, this); // tail call
            return;
            L_1F67848:
            return;
            L_1F67858:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F67168 Offset: 0x1F67168
        public void UpdateActualTargetScene()
        {
            t1 = Pixelfactor.IP.Engine.Wormhole.CalcTargetSector(this);
            Pixelfactor.IP.Engine.Wormhole.set_ActualTargetSector(this, t1); // tail call
            return;
        }

        // RVA: 0x1F67914 Offset: 0x1F67914
        public void AutoTransformGate(bool position = True, bool rotate = True)
        {
            t1 = Pixelfactor.IP.Engine.Wormhole.get_Sector(this);
            if (this.engine == 0) {
                x0 = t1;
                goto L_1F67954;
            }
            Pixelfactor.IP.Engine.Wormhole.AutoTransformGate(this, t1, MEM64(this.engine + 0x678), (position & 1), (rotate & 1)); // tail call
            return;
            L_1F67954:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F67958 Offset: 0x1F67958
        public void AutoTransformGate(Sector sector, WorldBase world, bool position, bool rotate)
        {
            if (sector == 0) {
                x0 = this;
                x1 = sector;
                x2 = world;
                x3 = position;
                x4 = rotate;
                goto L_1F679A0;
            }
            t1 = Pixelfactor.IP.Engine.Sector.GetActualGateDistance(sector, world);
            Pixelfactor.IP.Engine.Wormhole.AutoTransformGate(this, (position & 1), (rotate & 1), x3); // tail call
            return;
            L_1F679A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F679A4 Offset: 0x1F679A4
        public void AutoTransformGate(float gateDistance, bool position, bool rotate)
        {
            if ((*(0x3B0AE97) & 1) != 0) {
                f8 = f0;
                x19 = position;
                x2 = position;
                x20 = this;
                x21 = gateDistance;
                x3 = rotate;
                goto L_1F679FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Sector>()));
            *(0x3B0AE97) = 1;
            f8 = f0;
            L_1F679FC:
            if (this.IsUnstable != 0) goto L_1F67C54;
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t1);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t2;
                x23 = this.TargetGate;
                x24 = &slot(typeof(UnityEngine.Object));
                x25 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Sector>()));
                goto L_1F67A44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t2;
            x23 = this.TargetGate;
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Sector>()));
            L_1F67A44:
            t3 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t3 & 1) == 0) {
                x23 = 0;
                goto L_1F67A78;
            }
            if (this.TargetGate == 0) {
                x0 = this.TargetGate;
                goto L_1F67C74;
            }
            t4 = UnityEngine.Component.get_gameObject(this.TargetGate);
            t5 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t4);
            x23 = t5;
            L_1F67A78:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1F67A88;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1F67A88:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) goto L_1F67C54;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1F67AAC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1F67AAC:
            t7 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t7 & 1) == 0) goto L_1F67C54;
            if (x23 == 0) {
                x0 = t7;
                goto L_1F67C74;
            }
            if (*(0x3B0666E) != 0) {
                f10 = MEM32(x23 + 0xA4);
                f11 = MEM32(x23 + 0xA8);
                f9 = MEM32(x23 + 0xA0);
                x0 = t7;
                goto L_1F67AEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            f10 = MEM32(x23 + 0xA4);
            f11 = MEM32(x23 + 0xA8);
            f9 = MEM32(x23 + 0xA0);
            L_1F67AEC:
            if (x22 == 0) goto L_1F67C74;
            if ((((f11 - MEM32(x22 + 0xA8)) * (f11 - MEM32(x22 + 0xA8))) + (((f9 - MEM32(x22 + 0xA0)) * (f9 - MEM32(x22 + 0xA0))) + ((f10 - MEM32(x22 + 0xA4)) * (f10 - MEM32(x22 + 0xA4))))) < 0) {
                x22 = &slot(typeof(UnityEngine.Vector3));
                goto L_1F67B90;
            }
            if (*(0x3B0670F) != 0) {
                f10 = (f10 - MEM32(x22 + 0xA4));
                f11 = (f11 - MEM32(x22 + 0xA8));
                f12 = (((f11 - MEM32(x22 + 0xA8)) * (f11 - MEM32(x22 + 0xA8))) + (((f9 - MEM32(x22 + 0xA0)) * (f9 - MEM32(x22 + 0xA0))) + ((f10 - MEM32(x22 + 0xA4)) * (f10 - MEM32(x22 + 0xA4)))));
                f9 = (f9 - MEM32(x22 + 0xA0));
                x22 = &slot(typeof(UnityEngine.Vector3));
                goto L_1F67B50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = (f10 - MEM32(x22 + 0xA4));
            f11 = (f11 - MEM32(x22 + 0xA8));
            f12 = (((f11 - MEM32(x22 + 0xA8)) * (f11 - MEM32(x22 + 0xA8))) + (((f9 - MEM32(x22 + 0xA0)) * (f9 - MEM32(x22 + 0xA0))) + ((f10 - MEM32(x22 + 0xA4)) * (f10 - MEM32(x22 + 0xA4)))));
            f9 = (f9 - MEM32(x22 + 0xA0));
            x22 = &slot(typeof(UnityEngine.Vector3));
            L_1F67B50:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) goto L_1F67B68;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1F67B68:
            if (sqrt(f12) <= *(0x2ADDC54)) goto L_1F67BF8;
            if ((gateDistance & 1) == 0) {
                f10 = (f10 / sqrt(f12));
                f11 = (f11 / sqrt(f12));
                f9 = (f9 / sqrt(f12));
                goto L_1F67BA4;
            }
            f10 = (f10 / sqrt(f12));
            f11 = (f11 / sqrt(f12));
            f9 = (f9 / sqrt(f12));
            goto L_1F67C2C;
            L_1F67B90:
            if ((gateDistance & 1) != 0) {
                f10 = MEM32(MEM64(MEM64(x22) + 0xB8) + 0x4C);
                f11 = MEM32(MEM64(MEM64(x22) + 0xB8) + 0x50);
                f9 = MEM32(MEM64(MEM64(x22) + 0xB8) + 0x48);
                goto L_1F67C2C;
            }
            f10 = MEM32(MEM64(MEM64(x22) + 0xB8) + 0x4C);
            f11 = MEM32(MEM64(MEM64(x22) + 0xB8) + 0x50);
            f9 = MEM32(MEM64(MEM64(x22) + 0xB8) + 0x48);
            L_1F67BA4:
            if ((position & 1) == 0) goto L_1F67C54;
            L_1F67BA8:
            t8 = UnityEngine.Component.get_transform(this);
            t9 = UnityEngine.Quaternion.LookRotation(0);
            if (t8 == 0) {
                x0 = t9;
                goto L_1F67C74;
            }
            UnityEngine.Transform.set_rotation(t8, 0); // tail call
            return;
            L_1F67BF8:
            if (*(0x3B0666F) != 0) goto L_1F67C18;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F67C18:
            if ((gateDistance & 1) == 0) {
                f10 = MEM32(MEM64(MEM64(x22) + 0xB8) + 0x4);
                f11 = MEM32(MEM64(MEM64(x22) + 0xB8) + 0x8);
                f9 = MEM32(MEM64(MEM64(x22) + 0xB8));
                goto L_1F67BA4;
            }
            f10 = MEM32(MEM64(MEM64(x22) + 0xB8) + 0x4);
            f11 = MEM32(MEM64(MEM64(x22) + 0xB8) + 0x8);
            f9 = MEM32(MEM64(MEM64(x22) + 0xB8));
            L_1F67C2C:
            t10 = UnityEngine.Component.get_transform(this);
            if (t10 == 0) {
                x0 = t10;
                goto L_1F67C74;
            }
            UnityEngine.Transform.set_localPosition(t10, 0);
            if ((x19 & 1) != 0) goto L_1F67BA8;
            L_1F67C54:
            return;
            L_1F67C74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F67C78 Offset: 0x1F67C78
        public string GetEditorName(Sector sector, Sector targetSector)
        {
            if ((*(0x3B0AE98) & 1) != 0) {
                x1 = sector;
                x19 = sector;
                x2 = targetSector;
                x20 = this;
                x21 = targetSector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F67CF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("NULL" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Wormhole_{0}_{1}_to_{2}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unstable" /* string literal */);
            *(0x3B0AE98) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F67CF8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F67D08;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F67D08:
            t1 = UnityEngine.Object.op_Inequality(targetSector, 0);
            if ((t1 & 1) == 0) goto L_1F67D28;
            if (targetSector == 0) {
                x0 = t1;
                goto L_1F67DF4;
            }
            x8 = (targetSector + 0xb0);
            goto L_1F67D30;
            L_1F67D28:
            x8 = &slot("NULL" /* string literal */);
            L_1F67D30:
            t2 = UnityEngine.Component.GetComponent<object>(this);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F67DF4;
            }
            local_c = MEM32(t2 + 0xD8);
            il2cpp_helper_0xB0EA88(typeof(int));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = x0;
                x21 = MEM64((this.IsUnstable == 0 ? x8 : &slot("Unstable" /* string literal */)));
                x23 = &slot("Wormhole_{0}_{1}_to_{2}" /* string literal */);
                goto L_1F67D9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = x0;
            x21 = MEM64((this.IsUnstable == 0 ? x8 : &slot("Unstable" /* string literal */)));
            x23 = &slot("Wormhole_{0}_{1}_to_{2}" /* string literal */);
            L_1F67D9C:
            t3 = UnityEngine.Object.op_Inequality(sector, 0);
            if ((t3 & 1) == 0) {
                x8 = MEM64(x23);
                goto L_1F67DC0;
            }
            if (sector == 0) {
                x0 = t3;
                goto L_1F67DF4;
            }
            x8 = MEM64(x23);
            x9 = (sector + 0xb0);
            goto L_1F67DC8;
            L_1F67DC0:
            x9 = &slot("NULL" /* string literal */);
            L_1F67DC8:
            t4 = System.String.Format(x8, x20, MEM64(x9), x21);
            return t4;
            L_1F67DF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F67DF8 Offset: 0x1F67DF8
        public void AutoNameGameObject(Sector sector, Sector targetSector)
        {
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.Engine.Wormhole.GetEditorName(this, sector, targetSector);
            if (t1 == 0) {
                x0 = t2;
                goto L_1F67E4C;
            }
            UnityEngine.Object.set_name(t1, t2); // tail call
            return;
            L_1F67E4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F67E50 Offset: 0x1F67E50
        public void AutoNameGameObject()
        {
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.Engine.Wormhole.GetEditorName(this);
            if (t1 == 0) {
                x0 = t2;
                goto L_1F67E8C;
            }
            UnityEngine.Object.set_name(t1, t2); // tail call
            return;
            L_1F67E8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F67E90 Offset: 0x1F67E90
        public string GetEditorName()
        {
            if ((*(0x3B0AE99) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Sector>()));
                goto L_1F67EDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Sector>()));
            *(0x3B0AE99) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<Sector>()));
            L_1F67EDC:
            t1 = UnityEngine.Component.get_gameObject(this);
            t2 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t1);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t2;
                x21 = this.TargetGate;
                goto L_1F67F0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t2;
            x21 = this.TargetGate;
            L_1F67F0C:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F67F40;
            if (this.TargetGate == 0) {
                x0 = this.TargetGate;
                x2 = 0;
                goto L_1F67F58;
            }
            t4 = UnityEngine.Component.get_gameObject(this.TargetGate);
            t5 = Pixelfactor.IP.UnityObjectHelper.FindInParentsOrSelf<object>(t4);
            L_1F67F40:
            return Pixelfactor.IP.Engine.Wormhole.GetEditorName(this, x20, t5); // tail call
            L_1F67F58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F67F5C Offset: 0x1F67F5C
        public Vector3 GetSafeTargetSectorPosition(float entererRadius)
        {
            if ((*(0x3B0AE9A) & 1) != 0) {
                f11 = f0;
                x1 = entererRadius;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F67FA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE9A) = 1;
            f11 = f0;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F67FA4:
            Pixelfactor.IP.Engine.Wormhole.GetTargetSectorPosition(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x20 = this.TargetGate;
                goto L_1F67FCC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = this.TargetGate;
            L_1F67FCC:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F68094;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F680BC;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F680BC;
            }
            if (this.TargetGate == 0) {
                x0 = t2;
                goto L_1F680BC;
            }
            t3 = UnityEngine.Component.get_transform(this.TargetGate);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F680BC;
            }
            UnityEngine.Transform.get_rotation(t3);
            if (*(0x3B0666E) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f14 = f3;
                f15 = (MEM32(t2 + 0x430) + f11);
                goto L_1F6804C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f14 = f3;
            f15 = (MEM32(t2 + 0x430) + f11);
            L_1F6804C:
            t4 = UnityEngine.Quaternion.op_Multiply(0, x1);
            f10 = (f10 + f2);
            f8 = (f8 + f0);
            f9 = (f9 + f1);
            x0 = t4;
            L_1F68094:
            return x0;
            L_1F680BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F68154 Offset: 0x1F68154
        public Vector3 GetSafeTargetSectorPositionWithExitDistanceMultiplier(float multiplier)
        {
            if ((*(0x3B0AE9B) & 1) != 0) {
                f11 = f0;
                x1 = multiplier;
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F6819C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE9B) = 1;
            f11 = f0;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F6819C:
            Pixelfactor.IP.Engine.Wormhole.GetTargetSectorPosition(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x20 = this.TargetGate;
                goto L_1F681C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x20 = this.TargetGate;
            L_1F681C4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F6828C;
            }
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F682B4;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F682B4;
            }
            if (this.TargetGate == 0) {
                x0 = t2;
                goto L_1F682B4;
            }
            t3 = UnityEngine.Component.get_transform(this.TargetGate);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F682B4;
            }
            UnityEngine.Transform.get_rotation(t3);
            if (*(0x3B0666E) != 0) {
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f14 = f3;
                f15 = (MEM32(t2 + 0x430) * f11);
                goto L_1F68244;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666E) = 1;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f14 = f3;
            f15 = (MEM32(t2 + 0x430) * f11);
            L_1F68244:
            t4 = UnityEngine.Quaternion.op_Multiply(0, x1);
            f10 = (f10 + f2);
            f8 = (f8 + f0);
            f9 = (f9 + f1);
            x0 = t4;
            L_1F6828C:
            return x0;
            L_1F682B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F680C0 Offset: 0x1F680C0
        public Vector3 GetTargetSectorPosition()
        {
            if ((*(0x3B0AE9C) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F680F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE9C) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F680F4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TargetGate;
                goto L_1F68108;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TargetGate;
            L_1F68108:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1F6813C;
            }
            if (this.TargetGate == 0) {
                x0 = t1;
                goto L_1F68150;
            }
            if (MEM64(this.TargetGate + 0x68) == 0) {
                x0 = MEM64(this.TargetGate + 0x68);
                goto L_1F68150;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(MEM64(this.TargetGate + 0x68)) + 0x1B8))(MEM64(this.TargetGate + 0x68), MEM64(MEM64(MEM64(this.TargetGate + 0x68)) + 0x1C0), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            goto L_1F68144;
            L_1F6813C:
            L_1F68144:
            return x0;
            L_1F68150:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F682B8 Offset: 0x1F682B8
        public Vector3 GetTargetWorldPosition()
        {
            t1 = Pixelfactor.IP.Engine.Wormhole.GetTargetSectorPosition(this);
            if (this.actualTargetSector == 0) {
                x0 = t1;
                goto L_1F682D8;
            }
            return Pixelfactor.IP.Engine.Sector.ToWorldPosition(this.actualTargetSector, 0); // tail call
            L_1F682D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F682DC Offset: 0x1F682DC
        public Quaternion GetTargetRotation()
        {
            if ((*(0x3B0AE9D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_1F68310;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE9D) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_1F68310:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TargetGate;
                goto L_1F68324;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TargetGate;
            L_1F68324:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F6835C;
            if (this.TargetGate == 0) {
                x0 = this.TargetGate;
                goto L_1F68388;
            }
            t2 = UnityEngine.Component.get_transform(this.TargetGate);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F68388;
            }
            return UnityEngine.Transform.get_rotation(t2); // tail call
            L_1F6835C:
            return UnityEngine.Quaternion.Internal_FromEulerRad(0); // tail call
            L_1F68388:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6838C Offset: 0x1F6838C
        public void RandomizeTarget()
        {
            if ((*(0x3B0AE9E) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F6844C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.LastOrDefault<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<Sector, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Wormhole.<RandomizeTarget>b__38_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Wormhole.<RandomizeTarget>b__38_1()));
            *(0x3B0AE9E) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F6844C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F6845C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F6845C:
            if (*(0x3B067FB) != 0) goto L_1F6847C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F6847C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F68490;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F68490:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F686F8;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Sector, bool>));
            if (x0 == 0) goto L_1F686F8;
            System.Func<object, bool>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Wormhole.<RandomizeTarget>b__38_0()));
            t1 = System.Linq.Enumerable.Where<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Sector, float>));
            if (x0 == 0) goto L_1F686F8;
            System.Func<object, float>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Wormhole.<RandomizeTarget>b__38_1()));
            t2 = System.Linq.Enumerable.OrderBy<object, float>(t1, x0);
            t3 = System.Linq.Enumerable.LastOrDefault<object>(t2);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t3;
                goto L_1F68568;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t3;
            L_1F68568:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1F686CC;
            t5 = Pixelfactor.IP.Geometry.RandomXZUnitVector();
            if (x20 == 0) {
                x0 = t5;
                goto L_1F686F8;
            }
            t6 = Pixelfactor.IP.Engine.Sector.GetActualGateDistance(x20);
            t7 = UnityEngine.Random.get_value();
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = f2;
                f11 = t6;
                f12 = 0;
                f13 = (t7 >= 0 ? min(t7, ?) : 0);
                f8 = f0;
                f9 = f1;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1F685D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = f2;
            f11 = t6;
            f12 = 0;
            f13 = (t7 >= 0 ? min(t7, ?) : 0);
            f8 = f0;
            f9 = f1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1F685D8:
            if (*(0x3B07B16) != 0) goto L_1F685F8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1F685F8:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F6860C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F6860C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F686F8;
            if (MEM32(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder) + 0xE0) != 0) {
                f10 = (f10 * (((f11 * *(0x2ADDD90)) * f13) + f12));
                f8 = (f8 * (((f11 * *(0x2ADDD90)) * f13) + f12));
                f9 = (f9 * (((f11 * *(0x2ADDD90)) * f13) + f12));
                x21 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
                goto L_1F68654;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder));
            f10 = (f10 * (((f11 * *(0x2ADDD90)) * f13) + f12));
            f8 = (f8 * (((f11 * *(0x2ADDD90)) * f13) + f12));
            f9 = (f9 * (((f11 * *(0x2ADDD90)) * f13) + f12));
            x21 = MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2D4);
            L_1F68654:
            Pixelfactor.IP.Engine.PhysicsNonOverlappingPositionFinder.FindSectorPosition(x20, x21, 4, 0, x4);
            this.TargetGate = 0;
            IL2CPP_WRITE_BARRIER((this + 0x60), 0);
            Pixelfactor.IP.Engine.Wormhole.set_ManualTargetSector(this, x20);
            this.ManualTargetSectorPosition = f0;
            MEM64(this + 0x3C) = f1;
            MEM32(this + 0x3C) = f2;
            t8 = UnityEngine.Random.get_value();
            this.ManualTargetRotation = 0;
            MEM32(this + 0x44) = (t8 * 0x43b40000);
            MEM32(this + 0x48) = 0;
            L_1F686CC:
            Pixelfactor.IP.Engine.Wormhole.RemoveAllFactionIntelOfWormholeEntry(this);
            Pixelfactor.IP.Engine.Wormhole.OnTargetGateChanged(this); // tail call
            return;
            L_1F686F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F68914 Offset: 0x1F68914
        private bool SectorCanTargetOtherSectorWithUnstableWormhole(Sector sector, Sector otherSector)
        {
            if ((*(0x3B0AE9F) & 1) != 0) {
                x1 = sector;
                x19 = otherSector;
                x2 = otherSector;
                x20 = sector;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F68950;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AE9F) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F68950:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F68960;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F68960:
            t1 = UnityEngine.Object.op_Equality(sector, otherSector);
            if ((t1 & 1) != 0) goto L_1F689A4;
            if (sector == 0) {
                x0 = t1;
                goto L_1F689D4;
            }
            t2 = Pixelfactor.IP.Engine.Sector.IsNeighbourOfIncludingUnstable(sector, otherSector);
            if ((t2 & 1) != 0) goto L_1F689A4;
            if (otherSector == 0) {
                x0 = t2;
                goto L_1F689D4;
            }
            t3 = Pixelfactor.IP.Engine.Sector.IsNeighbourOfIncludingUnstable(otherSector, sector);
            if ((t3 & 1) == 0) goto L_1F689B8;
            L_1F689A4:
            x0 = 0;
            L_1F689A8:
            return x0;
            L_1F689B8:
            t4 = Pixelfactor.IP.Engine.Sector.GetJumpDistanceTo(sector, otherSector);
            x0 = (t4 > 1 ? 1 : 0);
            goto L_1F689A8;
            L_1F689D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F689D8 Offset: 0x1F689D8
        private float ScoreUnstableWormholeTargetSector(Sector sourceSector, Sector sector)
        {
            if ((*(0x3B0AEA0) & 1) != 0) {
                x0 = this;
                x1 = sourceSector;
                x19 = sector;
                x2 = sector;
                x20 = sourceSector;
                x21 = this;
                goto L_1F68A6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<SectorNeighbour>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AEA0) = 1;
            L_1F68A6C:
            local_50 = f0;
            local_58 = f0;
            if (sector == 0) goto L_1F68D58;
            if (MEM64(sector + 0xB8) == 0) goto L_1F68D58;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f8 = (float)((-MEM32(MEM64(sector + 0xB8) + 0x18)));
                f9 = ?;
                x26 = &slot(typeof(UnityEngine.Object));
                goto L_1F68AA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f8 = (float)((-MEM32(MEM64(sector + 0xB8) + 0x18)));
            f9 = ?;
            x26 = &slot(typeof(UnityEngine.Object));
            L_1F68AA8:
            t1 = UnityEngine.Object.op_Equality(sector, sourceSector);
            if ((t1 & 1) != 0) {
                f8 = (f8 * f9);
                goto L_1F68AD4;
            }
            t2 = Pixelfactor.IP.Engine.Sector.IsNeighbourOfIgnoringUnstable(sector, sourceSector);
            if ((t2 & 1) == 0) {
                f8 = (f8 * f9);
                goto L_1F68ADC;
            }
            f8 = (f8 * f9);
            L_1F68AD4:
            f8 = (f8 + ?);
            L_1F68ADC:
            UnityEngine.Random.get_value();
            t3 = powf(f0, ?);
            if (sourceSector == 0) goto L_1F68D58;
            if (MEM64(sourceSector + 0xB8) == 0) {
                x0 = MEM64(sourceSector + 0xB8);
                goto L_1F68D58;
            }
            local_c = ((f8 + (MEM32(sector + 0x120) * ?)) + (t3 * ?));
            t4 = System.Collections.Generic.List<SectorNeighbour>.GetEnumerator(MEM64(sourceSector + 0xB8));
            local_50 = local_30;
            local_58 = local_38;
            f10 = ?;
            f11 = *(0x2ADDC54);
            x0 = t4;
            x22 = &slot(typeof(System.Math));
            x23 = &slot(typeof(UnityEngine.Vector3));
            x25 = 0x3b06000;
            x27 = &slot(methodof(System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext()));
            x28 = 0x3b06000;
            L_1F68B60:
            t5 = System.Collections.Generic.List.Enumerator<SectorNeighbour>.MoveNext((sp + 0x50));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F68D08;
            }
            if (MEM32(MEM64(x26) + 0xE0) != 0) goto L_1F68B84;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            L_1F68B84:
            t6 = UnityEngine.Object.op_Inequality(x24, this);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F68B60;
            }
            if (x24 == 0) {
                x0 = t6;
                goto L_1F68D50;
            }
            t7 = UnityEngine.Component.get_transform(x24);
            if (t7 == 0) {
                x0 = t7;
                goto L_1F68D54;
            }
            UnityEngine.Transform.get_localPosition(t7);
            local_20 = f1;
            local_10 = f2;
            if (MEM8(x28 + 0x70F) != 0) {
                f9 = f0;
                goto L_1F68BD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x28 + 0x70F) = x29;
            f9 = f0;
            L_1F68BD4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F68BE4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F68BE4:
            if (sqrt(((f2 * f2) + ((f9 * f9) + (local_18 * local_18)))) <= f11) goto L_1F68C1C;
            f12 = (f2 / sqrt(((f2 * f2) + ((f9 * f9) + (local_18 * local_18)))));
            f9 = (f9 / sqrt(((f2 * f2) + ((f9 * f9) + (local_18 * local_18)))));
            goto L_1F68C40;
            L_1F68C1C:
            if (MEM8(x25 + 0x66F) != 0) goto L_1F68C30;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x25 + 0x66F) = x29;
            L_1F68C30:
            f12 = MEM64(MEM64(MEM64(x23) + 0xB8) + 0x4);
            f9 = MEM32(MEM64(MEM64(x23) + 0xB8));
            L_1F68C40:
            if (MEM8(x28 + 0x70F) != 0) {
                f13 = MEM32(sector + 0xA0);
                f14 = MEM64(sector + 0xA4);
                f15 = MEM32(sourceSector + 0xA0);
                f8 = MEM64(sourceSector + 0xA4);
                goto L_1F68C64;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x28 + 0x70F) = x29;
            f13 = MEM32(sector + 0xA0);
            f14 = MEM64(sector + 0xA4);
            f15 = MEM32(sourceSector + 0xA0);
            f8 = MEM64(sourceSector + 0xA4);
            L_1F68C64:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F68C74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F68C74:
            if (sqrt((((f14 - f8) * (f14 - f8)) + (((f13 - f15) * (f13 - f15)) + ((f14 - f8) * (f14 - f8))))) <= f11) goto L_1F68CAC;
            f0 = ((f14 - f8) / sqrt((((f14 - f8) * (f14 - f8)) + (((f13 - f15) * (f13 - f15)) + ((f14 - f8) * (f14 - f8))))));
            f1 = ((f13 - f15) / sqrt((((f14 - f8) * (f14 - f8)) + (((f13 - f15) * (f13 - f15)) + ((f14 - f8) * (f14 - f8))))));
            goto L_1F68CD0;
            L_1F68CAC:
            if (MEM8(x25 + 0x66F) != 0) goto L_1F68CC0;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x25 + 0x66F) = x29;
            L_1F68CC0:
            f0 = MEM64(MEM64(MEM64(x23) + 0xB8) + 0x4);
            f1 = MEM32(MEM64(MEM64(x23) + 0xB8));
            L_1F68CD0:
            if (((f12 * f0) + ((f9 * f1) + (f12 * f0))) <= f10) goto L_1F68B60;
            local_c = (((f8 + (MEM32(sector + 0x120) * ?)) + (t3 * ?)) + (((f12 * f0) + ((f9 * f1) + (f12 * f0))) * -0x3db80000));
            goto L_1F68B60;
            L_1F68D08:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x50));
            L_1F68D1C:
            return x0;
            L_1F68D50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F68D54:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F68D58:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F68D7C;
            L_1F68D7C:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F68DB8;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x50));
            if (MEM64(t8) == 0) goto L_1F68D1C;
            il2cpp_helper_0xAF5570(MEM64(t8));
            x19 = x0;
            L_1F68DB8:
            x20 = 0;
            goto L_1F68DC4;
            L_1F68DC4:
            System.Collections.Generic.List.Enumerator<SectorNeighbour>.Dispose((sp + 0x50));
            if (x20 != 0) goto L_1F68DE4;
            _Unwind_Resume(x19);
            L_1F68DE4:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F68DF0 Offset: 0x1F68DF0
        public void UpdateUnstableWormhole()
        {
            if ((*(0x3B0AEA1) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F68E24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AEA1) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F68E24:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F68E34;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F68E34:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1F68E54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1F68E54:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F68E68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F68E68:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F68F04;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) <= this.nextUnstableChgTargetTime) goto L_1F68EF8;
            if (MEM32(x0 + 0xE0) != 0) goto L_1F68E90;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1F68E90:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1F68EAC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1F68EAC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F68EC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F68EC0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F68F04;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) == 0) goto L_1F68F04;
            MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xCC) = (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x158) + 0xCC) + 1);
            Pixelfactor.IP.Engine.Wormhole.RandomizeTargetAndSetNextChangeTime(this);
            Pixelfactor.IP.Engine.Wormhole.RemoveAllFactionIntelOfWormholeEntry(this); // tail call
            return;
            L_1F68EF8:
            return;
            L_1F68F04:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F69090 Offset: 0x1F69090
        public void OnEnteredByPlayer()
        {
            return;
        }

        // RVA: 0x1F686FC Offset: 0x1F686FC
        public void RemoveAllFactionIntelOfWormholeEntry()
        {
            if ((*(0x3B0AEA2) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F68778;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AEA2) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F68778:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F68790;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F68790:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1F687B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1F687B0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F687C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F687C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F68898;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_1F68898;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F68814:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F6886C;
            }
            if (x24 == 0) {
                x0 = t2;
                goto L_1F68890;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = MEM64(x24 + 0xA0);
                goto L_1F68840;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = MEM64(x24 + 0xA0);
            L_1F68840:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F68814;
            }
            if (MEM64(x24 + 0xA0) == 0) {
                x0 = MEM64(x24 + 0xA0);
                goto L_1F68894;
            }
            Pixelfactor.IP.Engine.Factions.FactionIntel.RemoveWormholeEntry(MEM64(x24 + 0xA0), this);
            goto L_1F68814;
            L_1F6886C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F68878:
            return;
            L_1F68890:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F68894:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F68898:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F688B0;
            L_1F688B0:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F688E4;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_1F68878;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1F688E4:
            x20 = 0;
            goto L_1F688F0;
            L_1F688F0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F68908;
            _Unwind_Resume(x19);
            L_1F68908:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F68F08 Offset: 0x1F68F08
        public void RandomizeTargetAndSetNextChangeTime()
        {
            if ((*(0x3B0AEA3) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F68F44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AEA3) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F68F44:
            Pixelfactor.IP.Engine.Wormhole.RandomizeTarget(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F68F5C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F68F5C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1F68F7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1F68F7C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F68F90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F68F90:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F6908C;
            if (MEM8(x21 + 0x7FB) != 0) {
                f8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
                goto L_1F68FBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x21 + 0x7FB) = 1;
            f8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            x0 = MEM64(x20);
            L_1F68FBC:
            if (MEM32(x0 + 0xE0) != 0) goto L_1F68FCC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x20);
            L_1F68FCC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F6908C;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t1 == 0) {
                x0 = t1;
                goto L_1F6908C;
            }
            if (MEM64(t1 + 0x158) == 0) {
                x0 = t1;
                goto L_1F6908C;
            }
            if (MEM8(x21 + 0x7FB) != 0) {
                f9 = MEM32(MEM64(t1 + 0x158) + 0x18);
                goto L_1F6900C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            f9 = MEM32(MEM64(t1 + 0x158) + 0x18);
            L_1F6900C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F69020;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F69020:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F6908C;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t2 == 0) {
                x0 = t2;
                goto L_1F6908C;
            }
            if (MEM64(t2 + 0x158) == 0) {
                x0 = t2;
                goto L_1F6908C;
            }
            t3 = UnityEngine.Random.get_value();
            this.nextUnstableChgTargetTime = (f8 + ((int)((f9 + ((MEM32(MEM64(t2 + 0x158) + 0x1C) - f9) * (t3 >= 0 ? min(t3, ?) : 0))))));
            return;
            L_1F6908C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6785C Offset: 0x1F6785C
        private Sector CalcTargetSector()
        {
            if ((*(0x3B0AEA4) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F67890;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AEA4) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F67890:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.manualTargetSector;
                goto L_1F678A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.manualTargetSector;
            L_1F678A4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_1F678C0;
            x0 = this.manualTargetSector;
            goto L_1F67904;
            L_1F678C0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = this.TargetGate;
                goto L_1F678D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = this.TargetGate;
            L_1F678D4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = 0;
                goto L_1F67904;
            }
            if (this.TargetGate == 0) {
                x0 = this.TargetGate;
                goto L_1F67910;
            }
            return Pixelfactor.IP.Engine.Wormhole.get_Sector(this.TargetGate); // tail call
            L_1F67904:
            return x0;
            L_1F67910:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F69094 Offset: 0x1F69094
        public string GetUnexploredName()
        {
            if ((*(0x3B0AEA5) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_1F690C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT("Wormhole " /* string literal */);
            *(0x3B0AEA5) = 1;
            L_1F690C0:
            if (this.unit == 0) goto L_1F69120;
            t1 = System.String.IsNullOrWhiteSpace(MEM64(this.unit + 0xE8));
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F69120;
            }
            if ((t1 & 1) == 0) {
                x8 = this.unit;
                goto L_1F69110;
            }
            t2 = Pixelfactor.IP.Engine.Unit.GetDesignation(this.unit);
            return System.String.Concat("Wormhole " /* string literal */, t2); // tail call
            L_1F69110:
            return MEM64(x8 + 0xE8);
            L_1F69120:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F69124 Offset: 0x1F69124
        public string GetFriendlyName(bool shortName = False)
        {
            if ((*(0x3B0AEA6) & 1) != 0) {
                x0 = this;
                x1 = shortName;
                x19 = this;
                x20 = shortName;
                goto L_1F69184;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("Wormhole " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Wormhole to " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" to " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Unstable Wormhole " /* string literal */);
            *(0x3B0AEA6) = 1;
            L_1F69184:
            if (this.IsUnstable == 0) goto L_1F691B8;
            if (this.unit == 0) goto L_1F692B8;
            t1 = System.String.IsNullOrWhiteSpace(MEM64(this.unit + 0xE8));
            if (this.unit == 0) {
                x0 = t1;
                goto L_1F692B8;
            }
            if ((t1 & 1) == 0) {
                x8 = this.unit;
                goto L_1F69248;
            }
            x19 = &slot("Unstable Wormhole " /* string literal */);
            x8 = this.unit;
            goto L_1F69220;
            L_1F691B8:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(x19 + 0x18);
                goto L_1F691D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(x19 + 0x18);
            L_1F691D4:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F691F8;
            }
            if ((shortName & 1) == 0) {
                x0 = t2;
                goto L_1F69258;
            }
            if (x21 == 0) {
                x0 = t2;
                goto L_1F692B8;
            }
            x0 = MEM64(x21 + 0xB0);
            goto L_1F6924C;
            L_1F691F8:
            if (MEM64(x19 + 0x68) == 0) goto L_1F692B8;
            t3 = System.String.IsNullOrWhiteSpace(MEM64(MEM64(x19 + 0x68) + 0xE8));
            if (MEM64(x19 + 0x68) == 0) {
                x0 = t3;
                goto L_1F692B8;
            }
            if ((t3 & 1) == 0) {
                x8 = MEM64(x19 + 0x68);
                goto L_1F69248;
            }
            x19 = &slot("Wormhole " /* string literal */);
            x8 = MEM64(x19 + 0x68);
            L_1F69220:
            t4 = Pixelfactor.IP.Engine.Unit.GetDesignation(x8);
            L_1F69238:
            return System.String.Concat(MEM64(x19), t4); // tail call
            L_1F69248:
            x0 = MEM64(x8 + 0xE8);
            L_1F6924C:
            return x0;
            L_1F69258:
            if (MEM64(x19 + 0x68) == 0) goto L_1F692B8;
            t5 = System.String.IsNullOrWhiteSpace(MEM64(MEM64(x19 + 0x68) + 0xE8));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_1F69288;
            }
            if (x21 == 0) {
                x0 = t5;
                goto L_1F692B8;
            }
            goto L_1F69238;
            L_1F69288:
            if (MEM64(x19 + 0x68) == 0) goto L_1F692B8;
            if (x21 == 0) goto L_1F692B8;
            return System.String.Concat(MEM64(MEM64(x19 + 0x68) + 0xE8), " to " /* string literal */, MEM64(x21 + 0xB0)); // tail call
            L_1F692B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F692BC Offset: 0x1F692BC
        public double get_NextUnstableChgTargetTime()
        {
            return this;
        }

        // RVA: 0x1F692C4 Offset: 0x1F692C4
        public void set_NextUnstableChgTargetTime(double value)
        {
            this.nextUnstableChgTargetTime = f0;
            return;
        }

        // RVA: 0x1F692CC Offset: 0x1F692CC
        public void .ctor()
        {
            this.DistanceMultiplier = 0x3f800000;
            if (*(0x3B0666F) != 0) {
                x19 = this;
                goto L_1F69300;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_1F69300:
            this.ManualTargetSectorPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x3C) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            this.ManualTargetRotation = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x48) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x1F69348 Offset: 0x1F69348
        private bool <RandomizeTarget>b__38_0(Sector e)
        {
            t1 = Pixelfactor.IP.Engine.Wormhole.get_Sector(this);
            return Pixelfactor.IP.Engine.Wormhole.SectorCanTargetOtherSectorWithUnstableWormhole(t1, t1, e); // tail call
        }

        // RVA: 0x1F69364 Offset: 0x1F69364
        private float <RandomizeTarget>b__38_1(Sector e)
        {
            t1 = Pixelfactor.IP.Engine.Wormhole.get_Sector(this);
            return Pixelfactor.IP.Engine.Wormhole.ScoreUnstableWormholeTargetSector(this, t1, e); // tail call
        }
    }
}
