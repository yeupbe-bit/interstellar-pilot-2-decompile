// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2065
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Hud_FlashAndEnableComponent : EngineAction
    {
        // ---- Fields ----
        public List<HudComponent> Components; // 0x18
        public float Duration; // 0x20
        public bool RemoveExistingFlashComponents; // 0x24

        // ---- Methods ----

        // RVA: 0x2111A00 Offset: 0x2111A00
        public override ActionType get_Type()
        {
            return 0x1;
        }

        // RVA: 0x2111A0C Offset: 0x2111A0C
        public override void Execute()
        {
            if ((*(0x3B0BCF2) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0b000;
                goto L_2111AF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HudComponent>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HudComponent>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<HudComponent>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<AnimToggleGameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.AddComponent<DestroyOnScreenTouch>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.GameObject));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<AnimToggleGameObject>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<AnimToggleGameObject>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GameObject>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudComponent>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.FindComponents<AnimToggleGameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT("Hud_ComponentFlasher" /* string literal */);
            *(0x3B0BCF2) = 1;
            x20 = 0x3b0b000;
            L_2111AF0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (this.RemoveExistingFlashComponents == 0) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2111CF4;
            }
            t1 = Pixelfactor.IP.UnityObjectHelper.FindComponents<object>();
            if (t1 == 0) {
                x0 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2111EE0;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<AnimToggleGameObject>);
                x20 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2111B64;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<AnimToggleGameObject>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x20 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_2111B4C:
            if (MEM64(x10 - 0x8) == x1) goto L_2111B74;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2111B4C;
            }
            L_2111B64:
            il2cpp_helper_0xB00148(x20);
            goto L_2111B80;
            L_2111B74:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2111B80:
            t2 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x20 = t2;
                x23 = &slot(typeof(System.IDisposable));
                goto L_2111EE4;
            }
            x0 = t2;
            x20 = t2;
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<AnimToggleGameObject>));
            L_2111BAC:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_2111BDC;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_2111BC4:
            if (MEM64(x10 - 0x8) == x1) goto L_2111BEC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2111BC4;
            }
            L_2111BDC:
            il2cpp_helper_0xB00148(x20);
            goto L_2111BF8;
            L_2111BEC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2111BF8:
            t3 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2111C90;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_2111C38;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_2111C20:
            if (MEM64(x10 - 0x8) == x1) goto L_2111C48;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2111C20;
            }
            L_2111C38:
            il2cpp_helper_0xB00148(x20);
            goto L_2111C54;
            L_2111C48:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2111C54:
            t4 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_2111EDC;
            }
            t5 = UnityEngine.Component.get_gameObject(t4);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t5;
                goto L_2111C80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t5;
            L_2111C80:
            UnityEngine.Object.Destroy(x21);
            goto L_2111BAC;
            L_2111C90:
            x21 = 0;
            L_2111C94:
            if (x20 == 0) goto L_2111CF0;
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2111CC8;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_2111CB0:
            if (MEM64(x10 - 0x8) == x1) goto L_2111CD8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2111CB0;
            }
            L_2111CC8:
            il2cpp_helper_0xB00148(x20);
            goto L_2111CE4;
            L_2111CD8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2111CE4:
            t6 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2111CF0:
            if (x21 != 0) goto L_2111EE8;
            L_2111CF4:
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.GameObject));
            if (x0 == 0) goto L_2111EE0;
            UnityEngine.GameObject.ctor(x0, "Hud_ComponentFlasher" /* string literal */);
            t7 = UnityEngine.GameObject.AddComponent<object>(x0);
            t8 = UnityEngine.GameObject.get_gameObject(x0);
            if (t8 == 0) {
                x0 = t8;
                x20 = t7;
                x21 = x0;
                goto L_2111EE0;
            }
            t9 = UnityEngine.GameObject.AddComponent<object>(t8);
            if (t7 == 0) {
                x0 = t9;
                x20 = t7;
                x21 = x0;
                goto L_2111EE0;
            }
            t10 = UnityEngine.Component.get_gameObject(t7);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f8 = this.Duration;
                x20 = t7;
                x21 = t10;
                goto L_2111D84;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f8 = this.Duration;
            x20 = t7;
            x21 = t10;
            L_2111D84:
            UnityEngine.Object.Destroy(x21, 0);
            if (this.Components == 0) {
                x0 = this.Components;
                goto L_2111EE0;
            }
            t11 = System.Collections.Generic.List<Int32Enum>.GetEnumerator(this.Components);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t11;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<HudComponent>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<HudComponent>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<GameObject>.Add()));
            L_2111DD8:
            t12 = System.Collections.Generic.List.Enumerator<Int32Enum>.MoveNext((sp + 0x20));
            if ((t12 & 1) == 0) {
                x0 = t12;
                goto L_2111E9C;
            }
            t13 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(this);
            if (t13 == 0) {
                x0 = t13;
                goto L_2111EC4;
            }
            if (MEM64(t13 + 0x480) == 0) {
                x0 = MEM64(t13 + 0x480);
                goto L_2111EC8;
            }
            Pixelfactor.IP.UI.Screens.Hud.HudScreen.SetHudComponentVisible(MEM64(t13 + 0x480), x22, 1);
            t14 = Pixelfactor.IP.Engine.EngineActions.EngineAction.get_engine(this);
            if (t14 == 0) {
                x0 = t14;
                x21 = MEM64(x20 + 0x20);
                goto L_2111ECC;
            }
            if (MEM64(t14 + 0x480) == 0) {
                x0 = MEM64(t14 + 0x480);
                x21 = MEM64(x20 + 0x20);
                goto L_2111ED0;
            }
            t15 = Pixelfactor.IP.UI.Screens.Hud.HudScreen.GetHudComponent(MEM64(t14 + 0x480), x22);
            if (MEM64(x20 + 0x20) == 0) {
                x0 = t15;
                x1 = t15;
                x21 = MEM64(x20 + 0x20);
                goto L_2111ED4;
            }
            MEM32(MEM64(x20 + 0x20) + 0x1C) = (MEM32(MEM64(x20 + 0x20) + 0x1C) + 1);
            if (MEM64(MEM64(x20 + 0x20) + 0x10) == 0) {
                x0 = t15;
                x1 = t15;
                x21 = MEM64(x20 + 0x20);
                goto L_2111ED8;
            }
            if (MEM64(MEM64(x20 + 0x20) + 0x18) >= MEM32(MEM64(MEM64(x20 + 0x20) + 0x10) + 0x18)) {
                x1 = t15;
                x21 = MEM64(x20 + 0x20);
                x9 = MEM64(x25);
                goto L_2111E84;
            }
            MEM32(MEM64(x20 + 0x20) + 0x18) = (MEM64(MEM64(x20 + 0x20) + 0x18) + 1);
            MEM64((MEM64(MEM64(x20 + 0x20) + 0x10) + MEM64(MEM64(x20 + 0x20) + 0x18)) + 0x20) = t15;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x20 + 0x20) + 0x10) + MEM64(MEM64(x20 + 0x20) + 0x18)) + 0x20), t15);
            x21 = MEM64(x20 + 0x20);
            goto L_2111DD8;
            L_2111E84:
            System.Collections.Generic.List<object>.AddWithResize(x21, x1);
            goto L_2111DD8;
            L_2111E9C:
            System.Collections.Generic.List.Enumerator<Int32Enum>.Dispose((sp + 0x20));
            return;
            L_2111EC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2111EC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2111ECC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2111ED0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2111ED4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2111ED8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2111EDC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2111EE0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2111EE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2111EE8:
            il2cpp_helper_0xAF5570(x21);
            goto L_2111F24;
            L_2111F24:
            local_48 = x0;
            if (x1 != 1) goto L_2111F44;
            t16 = __cxa_begin_catch(x0);
            t17 = __cxa_end_catch(t16);
            x0 = t17;
            x21 = MEM64(t16);
            goto L_2111C94;
            L_2111F44:
            if (x20 == 0) {
                x21 = 0;
                goto L_2111FA4;
            }
            x21 = 0;
            L_2111F4C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2111F7C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_2111F64:
            if (MEM64(x10 - 0x8) == x1) goto L_2111F8C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2111F64;
            }
            L_2111F7C:
            il2cpp_helper_0xB00148(x20);
            goto L_2111F98;
            L_2111F8C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2111F98:
            t18 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2111FA4:
            if (x21 != 0) goto L_2111FB0;
            _Unwind_Resume(x0);
            L_2111FB0:
            il2cpp_helper_0xAF5570(x21);
            local_48 = x0;
            if (x20 != 0) goto L_2111F4C;
            goto L_2111FA4;
        }

        // RVA: 0x211201C Offset: 0x211201C
        public void .ctor()
        {
            if ((*(0x3B0BCF3) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<HudComponent>));
                goto L_211205C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<HudComponent>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<HudComponent>));
            *(0x3B0BCF3) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<HudComponent>));
            L_211205C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21120B0;
            System.Collections.Generic.List<Int32Enum>.ctor(x0);
            this.Components = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            this.Duration = 0x40a00000;
            this.RemoveExistingFlashComponents = 1;
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
            L_21120B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
