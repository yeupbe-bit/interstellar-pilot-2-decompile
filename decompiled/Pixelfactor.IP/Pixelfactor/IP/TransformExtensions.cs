// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 56
// ============================================================================
namespace Pixelfactor.IP
{
    public static class TransformExtensions
    {
        // ---- Methods ----

        // RVA: 0x1D6F490 Offset: 0x1D6F490
        public static void SetRandomLocalYRotation(Transform transform)
        {
            t1 = UnityEngine.Random.Range(0, x1);
            if (transform == 0) goto L_1D6F4CC;
            UnityEngine.Transform.set_localEulerAngles(transform, 0); // tail call
            return;
            L_1D6F4CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D6F4D0 Offset: 0x1D6F4D0
        public static void RemoveTranslationY(Transform transform)
        {
            if (transform == 0) {
                x0 = transform;
                goto L_1D6F4F8;
            }
            UnityEngine.Transform.get_position(transform);
            UnityEngine.Transform.set_position(transform, 0); // tail call
            return;
            L_1D6F4F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public static List<T> GetComponentsInImmediateChildren<T>(Transform transform, bool includeInactive = True) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: TransformExtensions.GetComponentsInImmediateChildren<object>
        // RVA: 0xDDE530 Offset: 0xDDE530
        public static List<T> GetComponentsInImmediateChildren<T>(Transform transform, bool includeInactive = True)
        {
            if (MEM64(x2 + 0x38) != 0) {
                x1 = includeInactive;
                x19 = x2;
                x20 = includeInactive;
                x21 = transform;
                x8 = MEM64(x2 + 0x38);
                goto L_DDE574;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            if (MEM64(x2 + 0x38) != 0) {
                x19 = x2;
                x8 = MEM64(x2 + 0x38);
                goto L_DDE574;
            }
            il2cpp_helper_0xAFFFA8(x2);
            x19 = x2;
            x8 = MEM64(x2 + 0x38);
            L_DDE574:
            if ((MEM8(MEM64(x8) + 0x132) & 1) != 0) {
                x0 = MEM64(x8);
                goto L_DDE584;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8));
            L_DDE584:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_DDE6C0;
            System.Collections.Generic.List<object>.ctor(x0);
            if (transform == 0) goto L_DDE6C0;
            t1 = UnityEngine.Transform.get_childCount(transform);
            if (t1 < 1) {
                x22 = x0;
                goto L_DDE6A8;
            }
            x22 = x0;
            x23 = 0;
            x25 = &slot(typeof(UnityEngine.Object));
            L_DDE5C0:
            t2 = UnityEngine.Transform.GetChild(transform, x23);
            if (t2 == 0) {
                x0 = t2;
                goto L_DDE6C0;
            }
            t3 = UnityEngine.Component.GetComponent<object>(t2);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x24 = t3;
                goto L_DDE5F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x24 = t3;
            L_DDE5F8:
            t4 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t4 & 1) == 0) goto L_DDE690;
            if ((includeInactive & 1) != 0) {
                x0 = t4;
                goto L_DDE630;
            }
            if (x24 == 0) {
                x0 = t4;
                goto L_DDE6C0;
            }
            t5 = UnityEngine.Component.get_gameObject(x24);
            if (t5 == 0) {
                x0 = t5;
                goto L_DDE6C0;
            }
            t6 = UnityEngine.GameObject.get_activeSelf(t5);
            if ((t6 & 1) == 0) goto L_DDE690;
            x0 = t6;
            L_DDE630:
            MEM32(x22 + 0x1C) = (MEM32(x22 + 0x1C) + 1);
            if (MEM64(x22 + 0x10) == 0) goto L_DDE6C0;
            if (MEM64(x22 + 0x18) >= MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x9 = MEM64(MEM64(x19 + 0x38) + 0x20);
                goto L_DDE678;
            }
            MEM32(x22 + 0x18) = (MEM64(x22 + 0x18) + 1);
            MEM64((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20) = x24;
            IL2CPP_WRITE_BARRIER(((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20), x24);
            goto L_DDE690;
            L_DDE678:
            System.Collections.Generic.List<object>.AddWithResize(x22, x24);
            L_DDE690:
            t7 = UnityEngine.Transform.get_childCount(transform);
            if ((x23 + 1) < t7) {
                x23 = (x23 + 1);
                goto L_DDE5C0;
            }
            L_DDE6A8:
            return x22;
            L_DDE6C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public static T GetComponentInImmediateChildren<T>(Transform transform) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: TransformExtensions.GetComponentInImmediateChildren<object>
        // RVA: 0xDDE300 Offset: 0xDDE300
        public static T GetComponentInImmediateChildren<T>(Transform transform)
        {
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x20 = transform;
                x8 = MEM64(x1 + 0x38);
                goto L_DDE33C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x8 = MEM64(x1 + 0x38);
                goto L_DDE33C;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x19 = x1;
            x8 = MEM64(x1 + 0x38);
            L_DDE33C:
            if ((MEM8(MEM64(x8) + 0x132) & 1) != 0) {
                x0 = MEM64(x8);
                goto L_DDE34C;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8));
            L_DDE34C:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_DDE400;
            System.Collections.Generic.List<object>.ctor(x0);
            if (transform == 0) goto L_DDE400;
            t1 = UnityEngine.Transform.get_childCount(transform);
            if (t1 < 1) goto L_DDE3E8;
            x21 = 0;
            x23 = &slot(typeof(UnityEngine.Object));
            L_DDE384:
            t2 = UnityEngine.Transform.GetChild(transform, x21);
            if (t2 == 0) {
                x0 = t2;
                goto L_DDE400;
            }
            t3 = UnityEngine.Component.GetComponent<object>(t2);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = t3;
                goto L_DDE3BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = t3;
            L_DDE3BC:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) != 0) goto L_DDE3EC;
            t5 = UnityEngine.Transform.get_childCount(transform);
            if ((x21 + 1) < t5) {
                x21 = (x21 + 1);
                goto L_DDE384;
            }
            L_DDE3E8:
            x22 = 0;
            L_DDE3EC:
            return x22;
            L_DDE400:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public static T GetComponentInImmediateChildren<T>(Transform transform, Func<Component, bool> predicate) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: TransformExtensions.GetComponentInImmediateChildren<object>
        // RVA: 0xDDE404 Offset: 0xDDE404
        public static T GetComponentInImmediateChildren<T>(Transform transform, Func<Component, bool> predicate)
        {
            if (MEM64(x2 + 0x38) != 0) {
                x1 = predicate;
                x19 = x2;
                x20 = predicate;
                x21 = transform;
                x8 = MEM64(x2 + 0x38);
                goto L_DDE448;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            if (MEM64(x2 + 0x38) != 0) {
                x19 = x2;
                x8 = MEM64(x2 + 0x38);
                goto L_DDE448;
            }
            il2cpp_helper_0xAFFFA8(x2);
            x19 = x2;
            x8 = MEM64(x2 + 0x38);
            L_DDE448:
            if ((MEM8(MEM64(x8) + 0x132) & 1) != 0) {
                x0 = MEM64(x8);
                goto L_DDE458;
            }
            il2cpp_helper_0xAFFF4C(MEM64(x8));
            L_DDE458:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_DDE52C;
            System.Collections.Generic.List<object>.ctor(x0);
            if (transform == 0) goto L_DDE52C;
            t1 = UnityEngine.Transform.get_childCount(transform);
            if (t1 < 1) goto L_DDE510;
            x22 = 0;
            x24 = &slot(typeof(UnityEngine.Object));
            L_DDE490:
            t2 = UnityEngine.Transform.GetChild(transform, x22);
            if (t2 == 0) {
                x0 = t2;
                goto L_DDE52C;
            }
            t3 = UnityEngine.Component.GetComponent<object>(t2);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x23 = t3;
                goto L_DDE4C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x23 = t3;
            L_DDE4C8:
            t4 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t4 & 1) == 0) goto L_DDE4F8;
            if (predicate == 0) {
                x0 = t4;
                goto L_DDE52C;
            }
            t5 = INDIRECT_CALL(MEM64(predicate + 0x18))(MEM64(predicate + 0x40), x23, MEM64(predicate + 0x28), x3, x4, x5, x6, x7);
            if ((t5 & 1) != 0) goto L_DDE514;
            L_DDE4F8:
            t6 = UnityEngine.Transform.get_childCount(transform);
            if ((x22 + 1) < t6) {
                x22 = (x22 + 1);
                goto L_DDE490;
            }
            L_DDE510:
            x23 = 0;
            L_DDE514:
            return x23;
            L_DDE52C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public static void AddComponentsInChildrenToList<T>(Transform transform, List<T> list) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: TransformExtensions.AddComponentsInChildrenToList<object>
        // RVA: 0xDDE1A4 Offset: 0xDDE1A4
        public static void AddComponentsInChildrenToList<T>(Transform transform, List<T> list)
        {
            L_DDE1A4:
            if (MEM64(x2 + 0x38) != 0) {
                x19 = x2;
                x20 = x1;
                x21 = x0;
                goto L_DDE1E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            if (MEM64(x2 + 0x38) != 0) {
                x19 = x2;
                x20 = x1;
                x21 = x0;
                goto L_DDE1E4;
            }
            il2cpp_helper_0xAFFFA8(x2);
            x19 = x2;
            x20 = x1;
            x21 = x0;
            L_DDE1E4:
            if (x21 == 0) goto L_DDE2FC;
            t1 = UnityEngine.Transform.get_childCount(x21);
            if (t1 < 1) goto L_DDE2E8;
            x22 = 0;
            x25 = &slot(typeof(UnityEngine.Object));
            L_DDE208:
            t2 = UnityEngine.Transform.GetChild(x21, x22);
            if (t2 == 0) {
                x0 = t2;
                goto L_DDE2FC;
            }
            t3 = UnityEngine.Component.GetComponent<object>(t2);
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = t2;
                x24 = t3;
                goto L_DDE244;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = t2;
            x24 = t3;
            L_DDE244:
            t4 = UnityEngine.Object.op_Inequality(x24, 0);
            if ((t4 & 1) == 0) goto L_DDE2BC;
            if (x20 == 0) {
                x0 = t4;
                goto L_DDE2FC;
            }
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t4;
                goto L_DDE2FC;
            }
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x9 = MEM64(MEM64(x19 + 0x38) + 0x18);
                goto L_DDE2A4;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = x24;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), x24);
            goto L_DDE2BC;
            L_DDE2A4:
            System.Collections.Generic.List<object>.AddWithResize(x20, x24);
            L_DDE2BC:
            Pixelfactor.IP.TransformExtensions.AddComponentsInChildrenToList<object>(x23, x20);
            t5 = UnityEngine.Transform.get_childCount(x21);
            if ((x22 + 1) < t5) {
                x22 = (x22 + 1);
                goto L_DDE208;
            }
            L_DDE2E8:
            return;
            L_DDE2FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
