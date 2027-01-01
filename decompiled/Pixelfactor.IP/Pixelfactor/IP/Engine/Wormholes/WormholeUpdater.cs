// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Wormholes
// TypeDefIndex: 1430
// ============================================================================
namespace Pixelfactor.IP.Engine.Wormholes
{
    public class WormholeUpdater
    {
        // ---- Fields ----
        private int currentSectorIndex; // 0x10

        // ---- Methods ----

        // RVA: 0x1FE5D40 Offset: 0x1FE5D40
        public void Update()
        {
            if ((*(0x3B0B365) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1FE5DC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Item()));
            *(0x3B0B365) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1FE5DC4:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1FE5DDC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1FE5DDC:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_1FE5DFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_1FE5DFC:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FE5E10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FE5E10:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FE5F94;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_1FE5F94;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18) == 0) goto L_1FE5F78;
            this.currentSectorIndex = (this.currentSectorIndex + 1);
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = (this.currentSectorIndex + 1);
                goto L_1FE5E44;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x22 = (this.currentSectorIndex + 1);
            L_1FE5E44:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1FE5E60;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1FE5E60:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FE5E74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FE5E74:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FE5F94;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_1FE5F94;
            if (x22 < MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18)) goto L_1FE5E98;
            this.currentSectorIndex = 0;
            L_1FE5E98:
            if (MEM32(x0 + 0xE0) != 0) goto L_1FE5EA4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1FE5EA4:
            if (MEM8(x21 + 0x7FB) != 0) goto L_1FE5EC0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_1FE5EC0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1FE5ED4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1FE5ED4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1FE5F94;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_1FE5F94;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8), this.currentSectorIndex);
            if (t1 == 0) {
                x0 = t1;
                goto L_1FE5F94;
            }
            t2 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(t1, 8);
            if (t2 == 0) goto L_1FE5F78;
            t3 = System.Collections.Generic.HashSet<object>.GetEnumerator(t2);
            x0 = t3;
            x19 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x21 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            L_1FE5F34:
            t4 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 8));
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1FE5F6C;
            }
            if (0 == 0) {
                x0 = t4;
                goto L_1FE5F8C;
            }
            if (*(0xB8) == 0) {
                x0 = t4;
                goto L_1FE5F90;
            }
            if (MEM8(*(0xB8) + 0x30) == 0) {
                x0 = t4;
                goto L_1FE5F34;
            }
            Pixelfactor.IP.Engine.Wormhole.UpdateUnstableWormhole(*(0xB8));
            goto L_1FE5F34;
            L_1FE5F6C:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            L_1FE5F78:
            return;
            L_1FE5F8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE5F90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1FE5F94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1FE5FA4;
            L_1FE5FA4:
            if (x1 != 1) {
                x19 = x0;
                goto L_1FE5FD8;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t5) == 0) goto L_1FE5F78;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x19 = x0;
            L_1FE5FD8:
            x20 = 0;
            goto L_1FE5FE4;
            L_1FE5FE4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 8));
            if (x20 != 0) goto L_1FE5FFC;
            _Unwind_Resume(x19);
            L_1FE5FFC:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1FE6008 Offset: 0x1FE6008
        public void .ctor()
        {
            this.currentSectorIndex = -1;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
