// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 277
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class TestingChangePlayerShipcs : MonoBehaviour
    {
        // ---- Fields ----
        public int ButtonHeight; // 0x18
        public int ButtonWidth; // 0x1C
        private EngineASX engine; // 0x20
        public Vector3 PositionOffset; // 0x28

        // ---- Methods ----

        // RVA: 0x20AFAF0 Offset: 0x20AFAF0
        public void Awake()
        {
            if ((*(0x3B0B998) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20AFB24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B998) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20AFB24:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20AFB34;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20AFB34:
            if (*(0x3B067FB) != 0) goto L_20AFB54;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20AFB54:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20AFB68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20AFB68:
            this.engine = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER((this + 0x20), MEM64(MEM64(x0 + 0xB8) + 0x10)); // tail call
            return;
        }

        // RVA: 0x20AFB84 Offset: 0x20AFB84
        private void OnGUI()
        {
            if ((*(0x3B0B999) & 1) != 0) {
                x21 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20AFC14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.GUI));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B999) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20AFC14:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = (this + 0x20);
                x20 = this.engine;
                goto L_20AFC2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = (this + 0x20);
            x20 = this.engine;
            L_20AFC2C:
            t1 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t1 & 1) == 0) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = 0x3b06000;
                goto L_20AFCA0;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x25 = 0x3b06000;
                goto L_20AFC5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x25 = 0x3b06000;
            L_20AFC5C:
            if (MEM8(x25 + 0x7FB) != 0) goto L_20AFC78;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_20AFC78:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20AFC8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20AFC8C:
            MEM64(x19) = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER(x19, MEM64(MEM64(x0 + 0xB8) + 0x10));
            L_20AFCA0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(x19);
                goto L_20AFCB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(x19);
            L_20AFCB4:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_20AFF70;
            if (this.engine == 0) {
                x0 = t2;
                goto L_20AFFE8;
            }
            if (MEM64(this.engine + 0x618) == 0) {
                x0 = t2;
                x20 = MEM64(this.engine + 0x618);
                goto L_20AFFE8;
            }
            if (MEM16(MEM64(MEM64(this.engine + 0x618)) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<UnitClass>);
                x20 = MEM64(this.engine + 0x618);
                x27 = (this.PositionOffset == 0x7f800000 ? -0x80000000 : ((int)(this.PositionOffset)));
                x28 = (MEM32(this + 0x2C) == 0x7f800000 ? -0x80000000 : ((int)(MEM32(this + 0x2C))));
                goto L_20AFD38;
            }
            x0 = t2;
            x1 = typeof(System.Collections.Generic.IEnumerable<UnitClass>);
            x10 = (MEM64(MEM64(MEM64(this.engine + 0x618)) + 0xB0) + 8);
            x20 = MEM64(this.engine + 0x618);
            x27 = (this.PositionOffset == 0x7f800000 ? -0x80000000 : ((int)(this.PositionOffset)));
            x28 = (MEM32(this + 0x2C) == 0x7f800000 ? -0x80000000 : ((int)(MEM32(this + 0x2C))));
            x8 = MEM64(MEM64(this.engine + 0x618));
            x9 = MEM16(MEM64(MEM64(this.engine + 0x618)) + 0x12A);
            L_20AFD20:
            if (MEM64(x10 - 0x8) == x1) goto L_20AFD48;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20AFD20;
            }
            L_20AFD38:
            il2cpp_helper_0xB00148(x20);
            goto L_20AFD54;
            L_20AFD48:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20AFD54:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t3 == 0) {
                x0 = t3;
                x20 = t3;
                goto L_20AFFEC;
            }
            x0 = t3;
            x20 = t3;
            x26 = &slot(typeof(System.Collections.Generic.IEnumerator<UnitClass>));
            L_20AFD78:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_20AFDA8;
            }
            x1 = local_b0;
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_20AFD90:
            if (MEM64(x10 - 0x8) == x1) goto L_20AFDB8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20AFD90;
            }
            L_20AFDA8:
            il2cpp_helper_0xB00148(x20);
            goto L_20AFDC4;
            L_20AFDB8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20AFDC4:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_20AFEFC;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_20AFE04;
            }
            x0 = t4;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_20AFDEC:
            if (MEM64(x10 - 0x8) == x1) goto L_20AFE14;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20AFDEC;
            }
            L_20AFE04:
            il2cpp_helper_0xB00148(x20);
            goto L_20AFE20;
            L_20AFE14:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20AFE20:
            t5 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t5 == 0) {
                x0 = t5;
                goto L_20AFFE4;
            }
            if (MEM8(t5 + 0xA7) == 0) {
                x0 = t5;
                goto L_20AFD78;
            }
            t6 = UnityEngine.Screen.get_height();
            if ((this.ButtonHeight + x28) < t6) {
                x22 = t5;
                x8 = this.ButtonWidth;
                goto L_20AFE78;
            }
            x22 = t5;
            x27 = (this.ButtonWidth + x27);
            x28 = (MEM32(this + 0x2C) == 0x7f800000 ? -0x80000000 : ((int)(MEM32(this + 0x2C))));
            x8 = this.ButtonWidth;
            L_20AFE78:
            local_0 = 0;
            local_8 = 0;
            UnityEngine.Rect.ctor(sp, 0, x2, x3, x4);
            t7 = Pixelfactor.IP.Engine.UnitClass.GetClassAndSeriesName(x22, 0);
            if (MEM32(typeof(UnityEngine.GUI) + 0xE0) != 0) {
                x23 = t7;
                goto L_20AFEC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.GUI));
            x23 = t7;
            L_20AFEC8:
            t8 = UnityEngine.GUI.Button(x23, 0);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_20AFEEC;
            }
            Pixelfactor.IP.UI.TestingChangePlayerShipcs.TryChangePlayerShip(this, x22);
            L_20AFEEC:
            x28 = ((x28 + this.ButtonHeight) + 10);
            goto L_20AFD78;
            L_20AFEFC:
            if (x20 == 0) {
                x21 = 0;
                x22 = 8;
                goto L_20AFF68;
            }
            x21 = 0;
            x22 = 8;
            L_20AFF08:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_20AFF40;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_20AFF28:
            if (MEM64(x10 - 0x8) == x1) goto L_20AFF50;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20AFF28;
            }
            L_20AFF40:
            il2cpp_helper_0xB00148(x20);
            goto L_20AFF5C;
            L_20AFF50:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20AFF5C:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20AFF68:
            if (x21 != 0) goto L_20AFFF0;
            if (x22 != 0) goto L_20AFFC4;
            L_20AFF70:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20AFF80;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20AFF80:
            if (MEM8(x25 + 0x7FB) != 0) goto L_20AFF9C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_20AFF9C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_20AFFB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_20AFFB0:
            MEM64(x19) = MEM64(MEM64(x0 + 0xB8) + 0x10);
            IL2CPP_WRITE_BARRIER(x19, MEM64(MEM64(x0 + 0xB8) + 0x10));
            L_20AFFC4:
            return;
            L_20AFFE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20AFFE8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20AFFEC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20AFFF0:
            il2cpp_helper_0xAF5570(x21);
            goto L_20B0018;
            L_20B0018:
            if (x1 != 1) {
                x22 = x0;
                goto L_20B0040;
            }
            t10 = __cxa_begin_catch(x0);
            t11 = __cxa_end_catch(t10);
            if (x20 != 0) {
                x0 = t11;
                x21 = MEM64(t10);
                x22 = 0;
                goto L_20AFF08;
            }
            x21 = MEM64(t10);
            x22 = 0;
            goto L_20AFF68;
            L_20B0040:
            if (x20 == 0) {
                x21 = 0;
                goto L_20B00A8;
            }
            x21 = 0;
            L_20B0048:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_20B0080;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_20B0068:
            if (MEM64(x10 - 0x8) == x1) goto L_20B0090;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20B0068;
            }
            L_20B0080:
            il2cpp_helper_0xB00148(x20);
            goto L_20B009C;
            L_20B0090:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20B009C:
            t12 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20B00A8:
            if (x21 != 0) goto L_20B00B4;
            _Unwind_Resume(x22);
            L_20B00B4:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x22 = x0;
                goto L_20B0048;
            }
            x22 = x0;
            goto L_20B00A8;
        }

        // RVA: 0x20B00CC Offset: 0x20B00CC
        private void TryChangePlayerShip(UnitClass unitClass)
        {
            if ((*(0x3B0B99A) & 1) != 0) {
                x1 = unitClass;
                x19 = this;
                x21 = unitClass;
                goto L_20B0134;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponent<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<TurretComponent>.Refresh()));
            *(0x3B0B99A) = 1;
            L_20B0134:
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_20B0350;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(this.engine);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20B0164;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20B0164:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_20B02A4;
            }
            if (unitClass == 0) {
                x0 = t2;
                goto L_20B0350;
            }
            if (MEM64(unitClass + 0xC8) == 0) {
                x0 = MEM64(unitClass + 0xC8);
                goto L_20B0350;
            }
            t3 = UnityEngine.Component.get_gameObject(MEM64(unitClass + 0xC8));
            if (x20 == 0) {
                x0 = t3;
                goto L_20B0350;
            }
            t4 = UnityEngine.Component.get_transform(x20);
            if (t4 == 0) {
                x0 = t4;
                goto L_20B0350;
            }
            UnityEngine.Transform.get_position(t4);
            t5 = UnityEngine.Component.get_transform(x20);
            if (t5 == 0) {
                x0 = t5;
                goto L_20B0350;
            }
            UnityEngine.Transform.get_rotation(t5);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f14 = f3;
                f8 = f0;
                f9 = f1;
                x21 = t3;
                x23 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_20B01F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f14 = f3;
            f8 = f0;
            f9 = f1;
            x21 = t3;
            x23 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_20B01F8:
            t6 = UnityEngine.Object.Instantiate<object>(x21, MEM64(x23), x2);
            if (t6 == 0) {
                x0 = t6;
                goto L_20B0350;
            }
            t7 = UnityEngine.GameObject.GetComponent<object>(t6);
            if (t7 == 0) {
                x0 = t7;
                goto L_20B0350;
            }
            Pixelfactor.IP.Engine.Unit.Init(t7, 1);
            if (MEM64(t7 + 0x88) == 0) {
                x0 = MEM64(t7 + 0x88);
                goto L_20B0350;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.AutoAssignShipName(MEM64(t7 + 0x88));
            if (MEM64(t7 + 0x88) == 0) {
                x0 = MEM64(t7 + 0x88);
                goto L_20B0350;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.InstallDefaultComponents(MEM64(t7 + 0x88), 0);
            Pixelfactor.IP.Engine.SectorObject.set_Sector(t7, MEM64(x20 + 0x20));
            if (this.engine == 0) goto L_20B0350;
            if (MEM64(this.engine + 0x4B0) == 0) goto L_20B0350;
            if (MEM64(t7 + 0x88) == 0) {
                x0 = MEM64(t7 + 0x88);
                goto L_20B0350;
            }
            Pixelfactor.IP.Engine.UnitComponentHolder.set_PilotPerson(MEM64(t7 + 0x88), MEM64(MEM64(this.engine + 0x4B0) + 0x48));
            goto L_20B02A8;
            L_20B02A4:
            if (x20 == 0) goto L_20B0350;
            L_20B02A8:
            Pixelfactor.IP.Engine.Unit.SafeDestroy(x20);
            if (this.engine == 0) goto L_20B0350;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = MEM64(this.engine + 0x480);
                goto L_20B02D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = MEM64(this.engine + 0x480);
            L_20B02D0:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) goto L_20B0330;
            if (this.engine == 0) {
                x0 = t8;
                goto L_20B0350;
            }
            if (MEM64(this.engine + 0x480) == 0) {
                x0 = t8;
                goto L_20B0350;
            }
            if (MEM64(MEM64(this.engine + 0x480) + 0x108) == 0) {
                x0 = t8;
                goto L_20B0350;
            }
            if (MEM64(MEM64(MEM64(this.engine + 0x480) + 0x108) + 0x18) == 0) {
                x0 = MEM64(MEM64(MEM64(this.engine + 0x480) + 0x108) + 0x18);
                goto L_20B0350;
            }
            Pixelfactor.IP.UI.ScrollList<object>.Refresh(MEM64(MEM64(MEM64(this.engine + 0x480) + 0x108) + 0x18)); // tail call
            return;
            L_20B0330:
            return;
            L_20B0350:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20B0354 Offset: 0x20B0354
        public void .ctor()
        {
            this.ButtonHeight = *(0x2B445A8);
            if (*(0x3B0666F) != 0) {
                x19 = this;
                goto L_20B038C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_20B038C:
            this.PositionOffset = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x30) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
