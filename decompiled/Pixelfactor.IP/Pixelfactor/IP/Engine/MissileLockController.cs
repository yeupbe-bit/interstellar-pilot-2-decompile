// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1118
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class MissileLockController
    {
        // ---- Fields ----
        internal Dictionary<int, List<Missile>> missileLocks; // 0x10
        private MissileLockController.MissileLockHandler EntityGotMissileLock; // 0x18
        private MissileLockController.MissileLockHandler EntityLostMissleLock; // 0x20

        // ---- Methods ----

        // RVA: 0x1F1E614 Offset: 0x1F1E614
        public void add_EntityGotMissileLock(MissileLockController.MissileLockHandler value)
        {
            if ((*(0x3B0AB87) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F1E648;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissileLockController.MissileLockHandler));
            *(0x3B0AB87) = 1;
            L_1F1E648:
            x20 = (this + 0x18);
            x21 = this.EntityGotMissileLock;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.MissileLockController.MissileLockHandler));
            L_1F1E654:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F1E67C;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F1E6A8;
            }
            x8 = t1;
            L_1F1E67C:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F1E654;
            }
            return;
            L_1F1E6A8:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F1E6B0 Offset: 0x1F1E6B0
        public void remove_EntityGotMissileLock(MissileLockController.MissileLockHandler value)
        {
            if ((*(0x3B0AB88) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F1E6E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissileLockController.MissileLockHandler));
            *(0x3B0AB88) = 1;
            L_1F1E6E4:
            x20 = (this + 0x18);
            x21 = this.EntityGotMissileLock;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.MissileLockController.MissileLockHandler));
            L_1F1E6F0:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F1E718;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F1E744;
            }
            x8 = t1;
            L_1F1E718:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F1E6F0;
            }
            return;
            L_1F1E744:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F1E74C Offset: 0x1F1E74C
        public void add_EntityLostMissleLock(MissileLockController.MissileLockHandler value)
        {
            if ((*(0x3B0AB89) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F1E780;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissileLockController.MissileLockHandler));
            *(0x3B0AB89) = 1;
            L_1F1E780:
            x20 = (this + 0x20);
            x21 = this.EntityLostMissleLock;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.MissileLockController.MissileLockHandler));
            L_1F1E78C:
            t1 = System.Delegate.Combine(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F1E7B4;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F1E7E0;
            }
            x8 = t1;
            L_1F1E7B4:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F1E78C;
            }
            return;
            L_1F1E7E0:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F1E7E8 Offset: 0x1F1E7E8
        public void remove_EntityLostMissleLock(MissileLockController.MissileLockHandler value)
        {
            if ((*(0x3B0AB8A) & 1) != 0) {
                x19 = value;
                x20 = this;
                goto L_1F1E81C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.MissileLockController.MissileLockHandler));
            *(0x3B0AB8A) = 1;
            L_1F1E81C:
            x20 = (this + 0x20);
            x21 = this.EntityLostMissleLock;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.MissileLockController.MissileLockHandler));
            L_1F1E828:
            t1 = System.Delegate.Remove(x21, value);
            if (t1 == 0) {
                x8 = t1;
                goto L_1F1E850;
            }
            if (MEM64(t1) != MEM64(x22)) {
                x1 = MEM64(x22);
                x8 = t1;
                goto L_1F1E87C;
            }
            x8 = t1;
            L_1F1E850:
            il2cpp_helper_0xAC2B68(x20);
            if (x21 != x0) {
                x21 = x0;
                goto L_1F1E828;
            }
            return;
            L_1F1E87C:
            il2cpp_helper_0xB0EE7C(x8);
        }

        // RVA: 0x1F1E884 Offset: 0x1F1E884
        public bool HasMissileLock(Unit unit)
        {
            if ((*(0x3B0AB8B) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_1F1E8B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<Missile>>.ContainsKey()));
            *(0x3B0AB8B) = 1;
            L_1F1E8B4:
            if (unit == 0) goto L_1F1E8DC;
            if (this.missileLocks == 0) {
                x0 = this.missileLocks;
                goto L_1F1E8DC;
            }
            return System.Collections.Generic.Dictionary<int, object>.ContainsKey(this.missileLocks, MEM32(unit + 0xD8)); // tail call
            L_1F1E8DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1E8E0 Offset: 0x1F1E8E0
        public List<Missile> GetMissileLocks(Unit unit)
        {
            if ((*(0x3B0AB8C) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_1F1E91C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<Missile>>.ContainsKey()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<Missile>>.get_Item()));
            *(0x3B0AB8C) = 1;
            L_1F1E91C:
            if (unit == 0) goto L_1F1E974;
            if (this.missileLocks == 0) {
                x0 = this.missileLocks;
                goto L_1F1E974;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.ContainsKey(this.missileLocks, MEM32(unit + 0xD8));
            if ((t1 & 1) == 0) goto L_1F1E964;
            if (this.missileLocks == 0) {
                x0 = this.missileLocks;
                goto L_1F1E974;
            }
            return System.Collections.Generic.Dictionary<int, object>.get_Item(this.missileLocks, MEM32(unit + 0xD8)); // tail call
            L_1F1E964:
            return 0;
            L_1F1E974:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1E978 Offset: 0x1F1E978
        public void RemoveMissileLocks(Unit unit)
        {
            if ((*(0x3B0AB8D) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_1F1E9A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<Missile>>.Remove()));
            *(0x3B0AB8D) = 1;
            L_1F1E9A8:
            if (unit == 0) goto L_1F1E9D0;
            if (this.missileLocks == 0) {
                x0 = this.missileLocks;
                goto L_1F1E9D0;
            }
            return System.Collections.Generic.Dictionary<int, object>.Remove(this.missileLocks, MEM32(unit + 0xD8)); // tail call
            L_1F1E9D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1E9D4 Offset: 0x1F1E9D4
        public Missile GetNearestMissileLock(Unit unit, out float nearestDist)
        {
            if ((*(0x3B0AB8E) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = nearestDist;
                x2 = nearestDist;
                x20 = unit;
                x21 = this;
                goto L_1F1EA38;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<Missile>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Missile>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Missile>.get_Item()));
            *(0x3B0AB8E) = 1;
            L_1F1EA38:
            local_38 = 0;
            MEM32(nearestDist) = 0x7f7fffff;
            if (unit == 0) goto L_1F1EB78;
            if (this.missileLocks == 0) {
                x0 = this.missileLocks;
                goto L_1F1EB78;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.missileLocks, MEM32(unit + 0xD8), (sp + 0x38));
            if ((t1 & 1) == 0) goto L_1F1EB7C;
            if (0 == 0) {
                x0 = t1;
                goto L_1F1EB78;
            }
            x21 = 0;
            x22 = &slot(typeof(System.Math));
            x23 = 0;
            x24 = &slot(methodof(System.Collections.Generic.List<Missile>.get_Item()));
            x25 = 0x3b06000;
            x26 = 1;
            x8 = 0;
            L_1F1EA94:
            if (x21 >= MEM32(x8 + 0x18)) goto L_1F1EB80;
            t2 = UnityEngine.Component.get_transform(unit);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F1EB78;
            }
            UnityEngine.Transform.get_position(t2);
            if (0 == 0) {
                x0 = 0;
                goto L_1F1EB78;
            }
            t3 = System.Collections.Generic.List<object>.get_Item(0, x21);
            if (t3 == 0) {
                x0 = t3;
                goto L_1F1EB78;
            }
            t4 = UnityEngine.Component.get_transform(t3);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F1EB78;
            }
            UnityEngine.Transform.get_position(t4);
            if (MEM8(x25 + 0x710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1F1EB10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x25 + 0x710) = x26;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_1F1EB10:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f11 = (f8 - f11);
                f8 = (f10 - f13);
                f9 = (f9 - f12);
                x0 = MEM64(x22);
                goto L_1F1EB2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f11 = (f8 - f11);
            f8 = (f10 - f13);
            f9 = (f9 - f12);
            L_1F1EB2C:
            if (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) >= 0) goto L_1F1EB6C;
            MEM32(nearestDist) = sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9))));
            if (0 == 0) {
                x0 = 0;
                goto L_1F1EB78;
            }
            t5 = System.Collections.Generic.List<object>.get_Item(0, x21);
            x0 = t5;
            x23 = t5;
            L_1F1EB6C:
            if (0 != 0) {
                x21 = (x21 + 1);
                x8 = 0;
                goto L_1F1EA94;
            }
            L_1F1EB78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F1EB7C:
            x23 = 0;
            L_1F1EB80:
            return x23;
        }

        // RVA: 0x1F1EBA8 Offset: 0x1F1EBA8
        public Missile GetNearestNonDisruptedMissileLock(Unit unit, out float nearestDist)
        {
            if ((*(0x3B0AB8F) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x2 = nearestDist;
                x20 = nearestDist;
                x21 = unit;
                goto L_1F1EC28;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<Missile>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Missile>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Missile>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Missile>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Missile>.GetEnumerator()));
            *(0x3B0AB8F) = 1;
            L_1F1EC28:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            local_38 = 0;
            MEM32(nearestDist) = 0x7f7fffff;
            if (unit == 0) goto L_1F1EDC8;
            if (this.missileLocks == 0) {
                x0 = this.missileLocks;
                goto L_1F1EDC8;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.missileLocks, MEM32(unit + 0xD8), (sp + 0x38));
            if ((t1 & 1) == 0) goto L_1F1ED7C;
            if (0 == 0) {
                x0 = 0;
                goto L_1F1EDC8;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(0);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            x19 = 0;
            x22 = &slot(typeof(System.Math));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<Missile>.Dispose()));
            x25 = &slot(methodof(System.Collections.Generic.List.Enumerator<Missile>.MoveNext()));
            x26 = 0x3b06000;
            x27 = 1;
            L_1F1ECB4:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F1ED84;
            }
            if (x23 == 0) {
                x0 = t3;
                goto L_1F1EDBC;
            }
            if (MEM8(x23 + 0x18) != 0) {
                x0 = t3;
                goto L_1F1ECB4;
            }
            t4 = UnityEngine.Component.get_transform(unit);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F1EDC4;
            }
            UnityEngine.Transform.get_position(t4);
            t5 = UnityEngine.Component.get_transform(x23);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F1EDC0;
            }
            UnityEngine.Transform.get_position(t5);
            if (MEM8(x26 + 0x710) != 0) {
                f10 = f2;
                f11 = f0;
                f12 = f1;
                f13 = f2;
                f8 = f0;
                f9 = f1;
                goto L_1F1ED30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x26 + 0x710) = x27;
            f10 = f2;
            f11 = f0;
            f12 = f1;
            f13 = f2;
            f8 = f0;
            f9 = f1;
            L_1F1ED30:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1F1ED40;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F1ED40:
            if (sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12))))) >= 0) goto L_1F1ECB4;
            MEM32(nearestDist) = sqrt((((f10 - f13) * (f10 - f13)) + (((f8 - f11) * (f8 - f11)) + ((f9 - f12) * (f9 - f12)))));
            x19 = x23;
            goto L_1F1ECB4;
            L_1F1ED7C:
            x19 = 0;
            goto L_1F1ED90;
            L_1F1ED84:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1F1ED90:
            return x19;
            L_1F1EDBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F1EDC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F1EDC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F1EDC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F1EDEC;
            L_1F1EDEC:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F1EE20;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t6) == 0) goto L_1F1ED90;
            il2cpp_helper_0xAF5570(MEM64(t6));
            x20 = x0;
            L_1F1EE20:
            x21 = 0;
            goto L_1F1EE2C;
            L_1F1EE2C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1F1EE44;
            _Unwind_Resume(x20);
            L_1F1EE44:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F1EE50 Offset: 0x1F1EE50
        internal void AddMissileLock(Missile projectile, Unit target)
        {
            if ((*(0x3B0AB90) & 1) != 0) {
                x0 = this;
                x1 = projectile;
                x19 = projectile;
                x2 = target;
                x20 = target;
                x21 = this;
                goto L_1F1EED0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<Missile>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<Missile>>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Missile>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Missile>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Missile>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Missile>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB90) = 1;
            L_1F1EED0:
            local_8 = 0;
            if (target == 0) goto L_1F1F050;
            if (this.missileLocks == 0) {
                x0 = this.missileLocks;
                goto L_1F1F050;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.missileLocks, MEM32(target + 0xD8), (sp + 8));
            if ((t1 & 1) != 0) goto L_1F1EF6C;
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<Missile>));
            if (x0 == 0) goto L_1F1F050;
            System.Collections.Generic.List<object>.ctor(x0, 8);
            local_8 = x0;
            if (this.missileLocks == 0) {
                x0 = this.missileLocks;
                goto L_1F1F050;
            }
            System.Collections.Generic.Dictionary<int, object>.set_Item(this.missileLocks, MEM32(target + 0xD8), x0);
            if (this.EntityGotMissileLock == 0) goto L_1F1EF6C;
            t2 = INDIRECT_CALL(MEM64(this.EntityGotMissileLock + 0x18))(MEM64(this.EntityGotMissileLock + 0x40), this, target, MEM64(this.EntityGotMissileLock + 0x28), x4, x5, x6, x7);
            L_1F1EF6C:
            if (x0 == 0) goto L_1F1F050;
            MEM32(x0 + 0x1C) = (MEM32(x0 + 0x1C) + 1);
            if (MEM64(x0 + 0x10) == 0) goto L_1F1F050;
            if (MEM64(x0 + 0x18) >= MEM32(MEM64(x0 + 0x10) + 0x18)) {
                x21 = &slot(typeof(UnityEngine.Object));
                x9 = methodof(System.Collections.Generic.List<Missile>.Add());
                goto L_1F1EFCC;
            }
            MEM32(x0 + 0x18) = (MEM64(x0 + 0x18) + 1);
            MEM64((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20) = projectile;
            IL2CPP_WRITE_BARRIER(((MEM64(x0 + 0x10) + MEM64(x0 + 0x18)) + 0x20), projectile);
            x21 = &slot(typeof(UnityEngine.Object));
            goto L_1F1EFE0;
            L_1F1EFCC:
            System.Collections.Generic.List<object>.AddWithResize(x0, projectile);
            L_1F1EFE0:
            t3 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(target);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t3;
                goto L_1F1F004;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t3;
            L_1F1F004:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1F1F040;
            t5 = Pixelfactor.IP.Engine.Unit.get_NpcPilot(target);
            if (x0 == 0) {
                x0 = t5;
                goto L_1F1F050;
            }
            if (t5 == 0) {
                x0 = t5;
                goto L_1F1F050;
            }
            Pixelfactor.IP.Engine.NpcPilot.NotifyMissileLock(t5, projectile, MEM32(x0 + 0x18));
            L_1F1F040:
            return;
            L_1F1F050:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1F054 Offset: 0x1F1F054
        internal void RemoveMissileLock(Missile projectile, Unit unit)
        {
            if ((*(0x3B0AB91) & 1) != 0) {
                x0 = this;
                x1 = projectile;
                x19 = unit;
                x2 = unit;
                x20 = this;
                x21 = projectile;
                goto L_1F1F0B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<Missile>>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<Missile>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Missile>.Remove()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Missile>.get_Count()));
            *(0x3B0AB91) = 1;
            L_1F1F0B0:
            local_8 = 0;
            if (unit == 0) goto L_1F1F154;
            if (this.missileLocks == 0) {
                x0 = this.missileLocks;
                goto L_1F1F154;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.missileLocks, MEM32(unit + 0xD8), (sp + 8));
            if ((t1 & 1) == 0) goto L_1F1F144;
            if (0 == 0) {
                x0 = 0;
                goto L_1F1F154;
            }
            t2 = System.Collections.Generic.List<object>.Remove(0, projectile);
            if (0 == 0) {
                x0 = t2;
                goto L_1F1F154;
            }
            if (*(0x18) != 0) goto L_1F1F144;
            if (this.missileLocks == 0) {
                x0 = this.missileLocks;
                goto L_1F1F154;
            }
            System.Collections.Generic.Dictionary<int, object>.Remove(this.missileLocks, MEM32(unit + 0xD8));
            if (this.EntityLostMissleLock == 0) goto L_1F1F144;
            t3 = INDIRECT_CALL(MEM64(this.EntityLostMissleLock + 0x18))(MEM64(this.EntityLostMissleLock + 0x40), this, unit, MEM64(this.EntityLostMissleLock + 0x28), x4, x5, x6, x7);
            L_1F1F144:
            return;
            L_1F1F154:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1F158 Offset: 0x1F1F158
        public void .ctor()
        {
            if ((*(0x3B0AB92) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, List<Missile>>));
                goto L_1F1F198;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, List<Missile>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, List<Missile>>));
            *(0x3B0AB92) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, List<Missile>>));
            L_1F1F198:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F1F1E0;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 10);
            this.missileLocks = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_1F1F1E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
