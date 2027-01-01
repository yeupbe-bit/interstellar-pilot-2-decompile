// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 184
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class MissileLockItemList : ScrollList<Missile>
    {
        // ---- Fields ----
        private const int maxVisibleCount = 4;
        private List<Missile> missileLocks; // 0xF8
        private float nextUpdate; // 0x100

        // ---- Methods ----

        // RVA: 0x1F8F484 Offset: 0x1F8F484
        protected override void update()
        {
            if ((*(0x3B0B031) & 1) != 0) {
                x19 = this;
                x20 = 0x3b0b000;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Missile>.update()));
                goto L_1F8F55C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<Missile, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Missile, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Missile>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Missile>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Missile>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Missile>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Missile>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Missile>.get_Engine()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Missile>.update()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.MissileLockItemList.<>c__DisplayClass3_0.<update>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.MissileLockItemList.<>c__DisplayClass3_0));
            *(0x3B0B031) = 1;
            x20 = 0x3b0b000;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Missile>.update()));
            L_1F8F55C:
            Pixelfactor.IP.UI.ScrollList<object>.update(this);
            t1 = UnityEngine.Time.get_time();
            if (t1 <= this.nextUpdate) goto L_1F8F904;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.UI.MissileLockItemList.<>c__DisplayClass3_0));
            if (x0 == 0) goto L_1F8F924;
            System.Object.ctor(x0);
            if (this.missileLocks == 0) {
                x20 = x0;
                goto L_1F8F924;
            }
            MEM32(this.missileLocks + 0x18) = 0;
            MEM32(this.missileLocks + 0x1C) = (MEM32(this.missileLocks + 0x1C) + 1);
            if (MEM32(this.missileLocks + 0x18) < 1) {
                x2 = MEM32(this.missileLocks + 0x18);
                x20 = x0;
                goto L_1F8F5C8;
            }
            System.Array.Clear(MEM64(this.missileLocks + 0x10), 0, MEM32(this.missileLocks + 0x18));
            x20 = x0;
            L_1F8F5C8:
            if (MEM64(this + 0x50) == 0) {
                x0 = MEM64(this + 0x50);
                goto L_1F8F924;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(this + 0x50));
            MEM64(x20 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x20 + 0x10), t2);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64((x20 + 0x10));
                goto L_1F8F608;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64((x20 + 0x10));
            L_1F8F608:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F8F8DC;
            if (MEM64(this + 0x50) == 0) {
                x0 = MEM64(this + 0x50);
                goto L_1F8F924;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_PlayerUnit(MEM64(this + 0x50));
            if (MEM64(MEM64(this + 0x50) + 0x6F8) == 0) {
                x0 = t4;
                x21 = MEM64(MEM64(this + 0x50) + 0x6F8);
                goto L_1F8F924;
            }
            t5 = Pixelfactor.IP.Engine.MissileLockController.GetMissileLocks(MEM64(MEM64(this + 0x50) + 0x6F8), t4);
            if (t5 == 0) goto L_1F8F8DC;
            if (MEM64(x20 + 0x18) != 0) {
                x21 = t5;
                x22 = MEM64(x20 + 0x18);
                x23 = (x20 + 0x18);
                goto L_1F8F698;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Missile, float>));
            if (x0 == 0) {
                x21 = t5;
                x23 = (x20 + 0x18);
                goto L_1F8F924;
            }
            System.Func<object, float>.ctor(x0, x20, methodof(Pixelfactor.IP.UI.MissileLockItemList.<>c__DisplayClass3_0.<update>b__0()));
            MEM64(x20 + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((x20 + 0x18), x0);
            x21 = t5;
            x22 = x0;
            x23 = (x20 + 0x18);
            L_1F8F698:
            t6 = System.Linq.Enumerable.OrderBy<object, float>(x21, x22);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F8F924;
            }
            if (MEM16(MEM64(t6) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Missile>);
                x20 = t6;
                goto L_1F8F6F0;
            }
            x0 = t6;
            x1 = typeof(System.Collections.Generic.IEnumerable<Missile>);
            x10 = (MEM64(MEM64(t6) + 0xB0) + 8);
            x20 = t6;
            x8 = MEM64(t6);
            x9 = MEM16(MEM64(t6) + 0x12A);
            L_1F8F6D8:
            if (MEM64(x10 - 0x8) == x1) goto L_1F8F700;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F8F6D8;
            }
            L_1F8F6F0:
            il2cpp_helper_0xB00148(x20);
            goto L_1F8F70C;
            L_1F8F700:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F8F70C:
            t7 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t7 == 0) {
                x0 = t7;
                x20 = t7;
                x23 = &slot(typeof(System.IDisposable));
                goto L_1F8F928;
            }
            x0 = t7;
            x20 = t7;
            x21 = &slot(typeof(System.Collections.IEnumerator));
            x22 = &slot(typeof(System.Collections.Generic.IEnumerator<Missile>));
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(methodof(System.Collections.Generic.List<Missile>.Add()));
            L_1F8F740:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x21);
                goto L_1F8F770;
            }
            x1 = MEM64(x21);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1F8F758:
            if (MEM64(x10 - 0x8) == x1) goto L_1F8F780;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F8F758;
            }
            L_1F8F770:
            il2cpp_helper_0xB00148(x20);
            goto L_1F8F78C;
            L_1F8F780:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F8F78C:
            t8 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t8 & 1) == 0) {
                x0 = t8;
                goto L_1F8F868;
            }
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x22);
                goto L_1F8F7CC;
            }
            x0 = t8;
            x1 = MEM64(x22);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1F8F7B4:
            if (MEM64(x10 - 0x8) == x1) goto L_1F8F7DC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F8F7B4;
            }
            L_1F8F7CC:
            il2cpp_helper_0xB00148(x20);
            goto L_1F8F7E8;
            L_1F8F7DC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F8F7E8:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (this.missileLocks == 0) {
                x0 = this.missileLocks;
                x1 = t9;
                goto L_1F8F918;
            }
            MEM32(this.missileLocks + 0x1C) = (MEM32(this.missileLocks + 0x1C) + 1);
            if (MEM64(this.missileLocks + 0x10) == 0) {
                x0 = this.missileLocks;
                x1 = t9;
                goto L_1F8F91C;
            }
            if (MEM64(this.missileLocks + 0x18) >= MEM32(MEM64(this.missileLocks + 0x10) + 0x18)) {
                x0 = this.missileLocks;
                x1 = t9;
                x9 = MEM64(x24);
                goto L_1F8F844;
            }
            MEM32(this.missileLocks + 0x18) = (MEM64(this.missileLocks + 0x18) + 1);
            MEM64((MEM64(this.missileLocks + 0x10) + MEM64(this.missileLocks + 0x18)) + 0x20) = t9;
            IL2CPP_WRITE_BARRIER(((MEM64(this.missileLocks + 0x10) + MEM64(this.missileLocks + 0x18)) + 0x20), t9);
            goto L_1F8F854;
            L_1F8F844:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            L_1F8F854:
            if (this.missileLocks == 0) goto L_1F8F920;
            if (MEM32(this.missileLocks + 0x18) != 4) goto L_1F8F740;
            L_1F8F868:
            if (x20 == 0) {
                x21 = 0;
                x22 = 3;
                goto L_1F8F8CC;
            }
            x21 = 0;
            x22 = 3;
            L_1F8F874:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1F8F8A4;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1F8F88C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F8F8B4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F8F88C;
            }
            L_1F8F8A4:
            il2cpp_helper_0xB00148(x20);
            goto L_1F8F8C0;
            L_1F8F8B4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F8F8C0:
            t10 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F8F8CC:
            if (x21 != 0) goto L_1F8F92C;
            if (x22 == 3) goto L_1F8F8DC;
            if (x22 != 0) goto L_1F8F904;
            L_1F8F8DC:
            t11 = INDIRECT_CALL(MEM64(MEM64(this) + 0x1E8))(this, this.missileLocks, MEM64(MEM64(this) + 0x1F0), x3, x4, x5, x6, x7);
            t12 = UnityEngine.Time.get_time();
            this.nextUpdate = (t12 + ?);
            L_1F8F904:
            return;
            L_1F8F918:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F8F91C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F8F920:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F8F924:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F8F928:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F8F92C:
            il2cpp_helper_0xAF5570(x21);
            goto L_1F8F948;
            L_1F8F948:
            if (x1 != 1) {
                x22 = x0;
                goto L_1F8F970;
            }
            t13 = __cxa_begin_catch(x0);
            t14 = __cxa_end_catch(t13);
            if (x20 != 0) {
                x0 = t14;
                x21 = MEM64(t13);
                x22 = 0;
                goto L_1F8F874;
            }
            x21 = MEM64(t13);
            x22 = 0;
            goto L_1F8F8CC;
            L_1F8F970:
            if (x20 == 0) {
                x21 = 0;
                goto L_1F8F9D0;
            }
            x21 = 0;
            L_1F8F978:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1F8F9A8;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1F8F990:
            if (MEM64(x10 - 0x8) == x1) goto L_1F8F9B8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F8F990;
            }
            L_1F8F9A8:
            il2cpp_helper_0xB00148(x20);
            goto L_1F8F9C4;
            L_1F8F9B8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F8F9C4:
            t15 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F8F9D0:
            if (x21 != 0) goto L_1F8F9DC;
            _Unwind_Resume(x22);
            L_1F8F9DC:
            il2cpp_helper_0xAF5570(x21);
            if (x20 != 0) {
                x22 = x0;
                goto L_1F8F978;
            }
            x22 = x0;
            goto L_1F8F9D0;
        }

        // RVA: 0x1F8F9FC Offset: 0x1F8F9FC
        public void .ctor()
        {
            if ((*(0x3B0B032) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<Missile>));
                goto L_1F8FA58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Missile>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Missile>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Missile>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<Missile>));
            *(0x3B0B032) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<Missile>));
            L_1F8FA58:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F8FAC0;
            System.Collections.Generic.List<object>.ctor(x0);
            this.missileLocks = x0;
            IL2CPP_WRITE_BARRIER((this + 0xF8), x0);
            if (MEM32(typeof(Pixelfactor.IP.UI.ScrollList<Missile>) + 0xE0) != 0) {
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Missile>..ctor()));
                goto L_1F8FAA8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.ScrollList<Missile>));
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Missile>..ctor()));
            L_1F8FAA8:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
            L_1F8FAC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
