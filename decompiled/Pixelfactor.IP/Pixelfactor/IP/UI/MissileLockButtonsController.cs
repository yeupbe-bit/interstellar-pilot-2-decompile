// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 181
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class MissileLockButtonsController : MonoBehaviour
    {
        // ---- Fields ----
        public SpriteSineColor SpriteSineColor; // 0x18
        private List<Missile> locksCache; // 0x20
        public List<MissileLockButton> Buttons; // 0x28
        public MissileLockButton MainMissileLockButton; // 0x30

        // ---- Methods ----

        // RVA: 0x1F8EA98 Offset: 0x1F8EA98
        private void Awake()
        {
            if ((*(0x3B0B029) & 1) != 0) {
                x19 = this;
                goto L_1F8EAEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissileLockButton>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissileLockButton>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<MissileLockButton>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissileLockButton>.GetEnumerator()));
            *(0x3B0B029) = 1;
            L_1F8EAEC:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (this.Buttons == 0) {
                x0 = this.Buttons;
                goto L_1F8EB78;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.Buttons);
            x0 = t1;
            x19 = &slot(methodof(System.Collections.Generic.List.Enumerator<MissileLockButton>.Dispose()));
            x20 = &slot(methodof(System.Collections.Generic.List.Enumerator<MissileLockButton>.MoveNext()));
            L_1F8EB20:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F8EB54;
            }
            if (0 == 0) {
                x0 = 0;
                goto L_1F8EB70;
            }
            t3 = UnityEngine.Component.get_gameObject(0);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F8EB74;
            }
            UnityEngine.GameObject.SetActive(t3, 0);
            goto L_1F8EB20;
            L_1F8EB54:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1F8EB60:
            return;
            L_1F8EB70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F8EB74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F8EB78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F8EB88;
            L_1F8EB88:
            if (x1 != 1) {
                x19 = x0;
                goto L_1F8EBC4;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1F8EB60;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1F8EBC4:
            x20 = 0;
            goto L_1F8EBD0;
            L_1F8EBD0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1F8EBF0;
            _Unwind_Resume(x19);
            L_1F8EBF0:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F8EBFC Offset: 0x1F8EBFC
        private void Update()
        {
            if ((*(0x3B0B02A) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F8EC30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0B02A) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F8EC30:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F8EC44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F8EC44:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1F8ECB8;
            if (MEM32(x0 + 0xE0) != 0) goto L_1F8EC5C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1F8EC5C:
            if (*(0x3B067FB) != 0) goto L_1F8EC7C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F8EC7C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F8EC90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F8EC90:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1F8ECC4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            Pixelfactor.IP.UI.MissileLockButtonsController.RefreshMissileLocks(this, t1); // tail call
            return;
            L_1F8ECB8:
            return;
            L_1F8ECC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8ECC8 Offset: 0x1F8ECC8
        private void RefreshMissileLocks(Unit playerUnit)
        {
            if ((*(0x3B0B02B) & 1) != 0) {
                x19 = this;
                x20 = playerUnit;
                goto L_1F8ED20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissileLockButton>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Missile>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Missile>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissileLockButton>.get_Item()));
            *(0x3B0B02B) = 1;
            L_1F8ED20:
            Pixelfactor.IP.UI.MissileLockButtonsController.PopulateMissileLockCache(this, playerUnit);
            if (this.Buttons == 0) {
                x0 = this.Buttons;
                goto L_1F8EE6C;
            }
            x0 = this.Buttons;
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List<Missile>.get_Item()));
            x23 = &slot(methodof(System.Collections.Generic.List<MissileLockButton>.get_Item()));
            L_1F8ED48:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F8EDF0;
            if (this.locksCache == 0) goto L_1F8EE6C;
            if (x20 >= MEM32(this.locksCache + 0x18)) goto L_1F8EDA8;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (this.locksCache == 0) {
                x0 = t1;
                goto L_1F8EE6C;
            }
            t2 = System.Collections.Generic.List<object>.get_Item(this.locksCache, x20);
            if (t1 == 0) {
                x0 = t2;
                goto L_1F8EE6C;
            }
            Pixelfactor.IP.UI.MissileLockButton.set_Missile(t1, t2);
            if (this.Buttons == 0) {
                x0 = this.Buttons;
                goto L_1F8EE6C;
            }
            x0 = this.Buttons;
            L_1F8EDA8:
            t3 = System.Collections.Generic.List<object>.get_Item(x0, x20);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F8EE6C;
            }
            t4 = UnityEngine.Component.get_gameObject(t3);
            if (this.locksCache == 0) {
                x0 = t4;
                goto L_1F8EE6C;
            }
            if (t4 == 0) {
                x0 = t4;
                goto L_1F8EE6C;
            }
            UnityEngine.GameObject.SetActive(t4, (x20 < MEM32(this.locksCache + 0x18) ? 1 : 0));
            if (this.Buttons != 0) {
                x0 = this.Buttons;
                x20 = (x20 + 1);
                goto L_1F8ED48;
            }
            x0 = this.Buttons;
            goto L_1F8EE6C;
            L_1F8EDF0:
            if (this.locksCache == 0) {
                x0 = this.locksCache;
                goto L_1F8EE6C;
            }
            if (MEM32(this.locksCache + 0x18) < 1) {
                x0 = this.locksCache;
                x20 = this.MainMissileLockButton;
                goto L_1F8EE20;
            }
            t5 = System.Collections.Generic.List<object>.get_Item(this.locksCache, 0);
            if (this.MainMissileLockButton != 0) {
                x1 = t5;
                x20 = this.MainMissileLockButton;
                goto L_1F8EE28;
            }
            x0 = t5;
            x1 = t5;
            goto L_1F8EE6C;
            L_1F8EE20:
            if (x20 == 0) {
                x1 = 0;
                goto L_1F8EE6C;
            }
            x1 = 0;
            L_1F8EE28:
            Pixelfactor.IP.UI.MissileLockButton.set_Missile(x20, x1);
            if (this.MainMissileLockButton == 0) {
                x0 = this.MainMissileLockButton;
                goto L_1F8EE6C;
            }
            t6 = UnityEngine.Component.get_gameObject(this.MainMissileLockButton);
            if (this.locksCache == 0) {
                x0 = t6;
                goto L_1F8EE6C;
            }
            if (t6 == 0) {
                x0 = t6;
                goto L_1F8EE6C;
            }
            UnityEngine.GameObject.SetActive(t6, (MEM32(this.locksCache + 0x18) > 0 ? 1 : 0)); // tail call
            return;
            L_1F8EE6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8EE70 Offset: 0x1F8EE70
        private void PopulateMissileLockCache(Unit playerUnit)
        {
            if ((*(0x3B0B02C) & 1) != 0) {
                x0 = this;
                x1 = playerUnit;
                x19 = this;
                x20 = playerUnit;
                goto L_1F8EEF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Missile>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Missile>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissileLockButton>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Missile>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Missile>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B02C) = 1;
            L_1F8EEF0:
            if (this.locksCache == 0) goto L_1F8F0B4;
            MEM32(this.locksCache + 0x18) = 0;
            MEM32(this.locksCache + 0x1C) = (MEM32(this.locksCache + 0x1C) + 1);
            if (MEM32(this.locksCache + 0x18) < 1) {
                x2 = MEM32(this.locksCache + 0x18);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F8EF24;
            }
            System.Array.Clear(MEM64(this.locksCache + 0x10), 0, MEM32(this.locksCache + 0x18));
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F8EF24:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F8EF34;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F8EF34:
            t1 = UnityEngine.Object.op_Inequality(playerUnit, 0);
            if ((t1 & 1) == 0) goto L_1F8F0A0;
            if (playerUnit == 0) {
                x0 = t1;
                goto L_1F8F0B4;
            }
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = MEM64(playerUnit + 0x70);
                goto L_1F8EF60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = MEM64(playerUnit + 0x70);
            L_1F8EF60:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F8F0A0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F8EF8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F8EF8C:
            if (*(0x3B067FB) != 0) goto L_1F8EFAC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F8EFAC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F8EFC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F8EFC0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F8F0B4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x6F8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x6F8);
                goto L_1F8F0B4;
            }
            t3 = Pixelfactor.IP.Engine.MissileLockController.GetMissileLocks(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x6F8), playerUnit);
            if (t3 == 0) goto L_1F8F0A0;
            if (MEM32(t3 + 0x18) < 1) goto L_1F8F0A0;
            if (this.Buttons == 0) {
                x0 = t3;
                goto L_1F8F0B4;
            }
            if ((MEM32(this.Buttons + 0x18) < MEM32(t3 + 0x18) ? MEM32(this.Buttons + 0x18) : MEM32(t3 + 0x18)) < 1) goto L_1F8F0A0;
            x20 = t3;
            x21 = 0;
            x23 = (MEM32(this.Buttons + 0x18) < MEM32(t3 + 0x18) ? MEM32(this.Buttons + 0x18) : MEM32(t3 + 0x18));
            x24 = &slot(methodof(System.Collections.Generic.List<Missile>.get_Item()));
            x25 = &slot(methodof(System.Collections.Generic.List<Missile>.Add()));
            L_1F8F024:
            t4 = System.Collections.Generic.List<object>.get_Item(x20, x21);
            if (this.locksCache == 0) {
                x0 = t4;
                goto L_1F8F0B4;
            }
            MEM32(this.locksCache + 0x1C) = (MEM32(this.locksCache + 0x1C) + 1);
            if (MEM64(this.locksCache + 0x10) == 0) {
                x0 = t4;
                goto L_1F8F0B4;
            }
            if (MEM64(this.locksCache + 0x18) >= MEM32(MEM64(this.locksCache + 0x10) + 0x18)) {
                x1 = t4;
                x22 = this.locksCache;
                x9 = MEM64(x25);
                goto L_1F8F080;
            }
            MEM32(this.locksCache + 0x18) = (MEM64(this.locksCache + 0x18) + 1);
            MEM64((MEM64(this.locksCache + 0x10) + MEM64(this.locksCache + 0x18)) + 0x20) = t4;
            IL2CPP_WRITE_BARRIER(((MEM64(this.locksCache + 0x10) + MEM64(this.locksCache + 0x18)) + 0x20), t4);
            goto L_1F8F094;
            L_1F8F080:
            System.Collections.Generic.List<object>.AddWithResize(x22, x1);
            L_1F8F094:
            if ((x21 + 1) < x23) {
                x21 = (x21 + 1);
                goto L_1F8F024;
            }
            L_1F8F0A0:
            return;
            L_1F8F0B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F8F0B8 Offset: 0x1F8F0B8
        public void .ctor()
        {
            if ((*(0x3B0B02D) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<Missile>));
                goto L_1F8F110;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Missile>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<MissileLockButton>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<MissileLockButton>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Missile>));
            *(0x3B0B02D) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<Missile>));
            L_1F8F110:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F8F18C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.locksCache = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<MissileLockButton>));
            if (x0 == 0) goto L_1F8F18C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Buttons = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F8F18C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
