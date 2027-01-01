// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.Unity.Utils.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 11593
// ============================================================================
namespace Pixelfactor.IP
{
    public static class UnityObjectHelper
    {
        // ---- Methods ----

        // RVA: 0x21FF1A0 Offset: 0x21FF1A0
        public static bool LayerMaskContainsLayer(ref LayerMask layerMask, int layer)
        {
            t1 = UnityEngine.LayerMask.op_Implicit(MEM32(layerMask));
            t2 = UnityEngine.LayerMask.op_Implicit(MEM32(layerMask));
            return (t1 == (t2 | (1 << layer)) ? 1 : 0);
        }

        public static T FindComponent<T>() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: UnityObjectHelper.FindComponent<object>
        // RVA: 0xDE0BF0 Offset: 0xDE0BF0
        public static T FindComponent<T>()
        {
            if (MEM64(x0 + 0x38) != 0) {
                x19 = x0;
                x8 = MEM64(x0 + 0x38);
                goto L_DE0C30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            if (MEM64(x0 + 0x38) != 0) {
                x19 = x0;
                x8 = MEM64(x0 + 0x38);
                goto L_DE0C30;
            }
            il2cpp_helper_0xAFFFA8(x0);
            x19 = x0;
            x8 = MEM64(x0 + 0x38);
            L_DE0C30:
            if (MEM32(typeof(System.Type) + 0xE0) != 0) {
                x20 = MEM64(x8);
                goto L_DE0C4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x20 = MEM64(x8);
            L_DE0C4C:
            t1 = System.Type.GetTypeFromHandle(x20);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_DE0C78;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_DE0C78:
            t2 = UnityEngine.Object.FindObjectOfType(x20);
            if ((MEM8(MEM64(MEM64(x19 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x1 = MEM64(MEM64(x19 + 0x38) + 0x8);
                x20 = t2;
                goto L_DE0CA4;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38) + 0x8));
            x1 = x0;
            x20 = t2;
            L_DE0CA4:
            il2cpp_helper_0xB0EA84(x20);
            if ((MEM8(MEM64(MEM64(x19 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x19 = MEM64(MEM64(x19 + 0x38) + 0x8);
                x20 = x0;
                goto L_DE0CCC;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38) + 0x8));
            x19 = x0;
            x20 = x0;
            L_DE0CCC:
            if (x20 == 0) goto L_DE0CEC;
            il2cpp_helper_0xB0EA84(x20);
            if (x0 != 0) goto L_DE0CF0;
            il2cpp_helper_0xB0EE7C(x20);
            L_DE0CEC:
            x0 = 0;
            L_DE0CF0:
            return x0;
        }

        public static IEnumerable<T> FindComponents<T>() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: UnityObjectHelper.FindComponents<object>
        // RVA: 0xDE0DA0 Offset: 0xDE0DA0
        public static IEnumerable<T> FindComponents<T>()
        {
            if (MEM64(x0 + 0x38) != 0) {
                x19 = x0;
                x8 = MEM64(x0 + 0x38);
                goto L_DE0DE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            if (MEM64(x0 + 0x38) != 0) {
                x19 = x0;
                x8 = MEM64(x0 + 0x38);
                goto L_DE0DE0;
            }
            il2cpp_helper_0xAFFFA8(x0);
            x19 = x0;
            x8 = MEM64(x0 + 0x38);
            L_DE0DE0:
            if (MEM32(typeof(System.Type) + 0xE0) != 0) {
                x20 = MEM64(x8);
                goto L_DE0DFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x20 = MEM64(x8);
            L_DE0DFC:
            t1 = System.Type.GetTypeFromHandle(x20);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_DE0E28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_DE0E28:
            UnityEngine.Object.FindObjectsOfType(x20);
            return System.Linq.Enumerable.Cast<object>(x0); // tail call
        }

        public static T FindComponent<T>(string gameObjectName) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: UnityObjectHelper.FindComponent<object>
        // RVA: 0xDE0CFC Offset: 0xDE0CFC
        public static T FindComponent<T>(string gameObjectName)
        {
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x20 = gameObjectName;
                goto L_DE0D30;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                goto L_DE0D30;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x19 = x1;
            L_DE0D30:
            t1 = UnityEngine.GameObject.Find(gameObjectName);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t1;
                goto L_DE0D5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t1;
            L_DE0D5C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) goto L_DE0D8C;
            if (x20 == 0) {
                x0 = t2;
                goto L_DE0D9C;
            }
            return UnityEngine.GameObject.GetComponent<object>(x20); // tail call
            L_DE0D8C:
            return 0;
            L_DE0D9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public static IEnumerable<T> FindResources<T>() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: UnityObjectHelper.FindResources<__Il2CppFullySharedGenericType>
        // RVA: 0xDE1078 Offset: 0xDE1078
        public static IEnumerable<T> FindResources<T>()
        {
            if (MEM64(x0 + 0x38) != 0) {
                x19 = x0;
                x8 = MEM64(x0 + 0x38);
                goto L_DE10B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            if (MEM64(x0 + 0x38) != 0) {
                x19 = x0;
                x8 = MEM64(x0 + 0x38);
                goto L_DE10B0;
            }
            il2cpp_helper_0xAFFFA8(x0);
            x19 = x0;
            x8 = MEM64(x0 + 0x38);
            L_DE10B0:
            if (MEM32(typeof(System.Type) + 0xE0) != 0) {
                x20 = MEM64(x8);
                goto L_DE10CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x20 = MEM64(x8);
            L_DE10CC:
            t1 = System.Type.GetTypeFromHandle(x20);
            t2 = UnityEngine.Resources.FindObjectsOfTypeAll(t1);
            local_8 = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x38) + 0x8) + 0x10))(MEM64(MEM64(MEM64(x19 + 0x38) + 0x8)), MEM64(MEM64(x19 + 0x38) + 0x8), 0, (sp + 8), (sp + 0x18), x5, x6, x7);
            return local_18;
        }

        public static IEnumerable<T> LoadAll<T>(string path) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: UnityObjectHelper.LoadAll<object>
        // RVA: 0xDE1438 Offset: 0xDE1438
        public static IEnumerable<T> LoadAll<T>(string path)
        {
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x20 = path;
                x8 = MEM64(x1 + 0x38);
                goto L_DE1470;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x8 = MEM64(x1 + 0x38);
                goto L_DE1470;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x19 = x1;
            x8 = MEM64(x1 + 0x38);
            L_DE1470:
            if (MEM32(typeof(System.Type) + 0xE0) != 0) {
                x21 = MEM64(x8);
                goto L_DE148C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x21 = MEM64(x8);
            L_DE148C:
            t1 = System.Type.GetTypeFromHandle(x21);
            UnityEngine.Resources.LoadAll(path, t1);
            return System.Linq.Enumerable.Cast<object>(x0); // tail call
        }

        // GenericInstMethod: UnityObjectHelper.LoadAll<__Il2CppFullySharedGenericType>
        // RVA: 0xDE14BC Offset: 0xDE14BC
        public static IEnumerable<T> LoadAll<T>(string path)
        {
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x20 = path;
                x8 = MEM64(x1 + 0x38);
                goto L_DE14F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x8 = MEM64(x1 + 0x38);
                goto L_DE14F8;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x19 = x1;
            x8 = MEM64(x1 + 0x38);
            L_DE14F8:
            if (MEM32(typeof(System.Type) + 0xE0) != 0) {
                x21 = MEM64(x8);
                goto L_DE1514;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x21 = MEM64(x8);
            L_DE1514:
            t1 = System.Type.GetTypeFromHandle(x21);
            t2 = UnityEngine.Resources.LoadAll(path, t1);
            local_0 = t2;
            t3 = INDIRECT_CALL(MEM64(MEM64(MEM64(x19 + 0x38) + 0x8) + 0x10))(MEM64(MEM64(MEM64(x19 + 0x38) + 0x8)), MEM64(MEM64(x19 + 0x38) + 0x8), 0, sp, (sp + 8), x5, x6, x7);
            return local_8;
        }

        // RVA: 0x21FF1F0 Offset: 0x21FF1F0
        public static GameObject NewGameObject(GameObject gameObject, Transform parent)
        {
            if ((*(0x3B0C660) & 1) != 0) {
                x1 = parent;
                x19 = parent;
                x20 = gameObject;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21FF238;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C660) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21FF238:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
                goto L_21FF250;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot(methodof(UnityEngine.Object.Instantiate<GameObject>()));
            L_21FF250:
            t1 = UnityEngine.Object.Instantiate<object>(gameObject);
            if (t1 == 0) {
                x0 = t1;
                goto L_21FF294;
            }
            t2 = UnityEngine.GameObject.get_transform(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_21FF294;
            }
            UnityEngine.Transform.SetParent(t2, parent, 1);
            return t1;
            L_21FF294:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public static T NewGameObject<T>() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: UnityObjectHelper.NewGameObject<object>
        // RVA: 0xDE156C Offset: 0xDE156C
        public static T NewGameObject<T>()
        {
            if (MEM64(x0 + 0x38) != 0) {
                x19 = x0;
                goto L_DE159C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.GameObject));
            if (MEM64(x0 + 0x38) != 0) {
                x19 = x0;
                goto L_DE159C;
            }
            il2cpp_helper_0xAFFFA8(x0);
            x19 = x0;
            L_DE159C:
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.GameObject));
            if (x0 == 0) goto L_DE15D4;
            UnityEngine.GameObject.ctor(x0);
            return UnityEngine.GameObject.AddComponent<object>(x0); // tail call
            L_DE15D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public static T NewGameObject<T>(Component parent) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: UnityObjectHelper.NewGameObject<object>
        // RVA: 0xDE15D8 Offset: 0xDE15D8
        public static T NewGameObject<T>(Component parent)
        {
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x20 = parent;
                goto L_DE160C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                goto L_DE160C;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x19 = x1;
            L_DE160C:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_DE1624;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_DE1624:
            t1 = UnityEngine.Object.op_Inequality(parent, 0);
            if ((t1 & 1) == 0) goto L_DE1650;
            if (parent == 0) {
                x0 = 0;
                goto L_DE1664;
            }
            UnityEngine.Component.get_transform(parent);
            L_DE1650:
            return Pixelfactor.IP.UnityObjectHelper.NewGameObject<object>(x0); // tail call
            L_DE1664:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public static T NewGameObject<T>(Transform parent) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: UnityObjectHelper.NewGameObject<object>
        // RVA: 0xDE1668 Offset: 0xDE1668
        public static T NewGameObject<T>(Transform parent)
        {
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x20 = parent;
                goto L_DE16AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.GameObject));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                goto L_DE16AC;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x19 = x1;
            L_DE16AC:
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.GameObject));
            if (x0 == 0) goto L_DE17B0;
            UnityEngine.GameObject.ctor(x0);
            t1 = UnityEngine.GameObject.AddComponent<object>(x0);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = t1;
                x21 = x0;
                goto L_DE16FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = t1;
            x21 = x0;
            L_DE16FC:
            t2 = UnityEngine.Object.op_Inequality(parent, 0);
            if ((t2 & 1) == 0) goto L_DE179C;
            t3 = UnityEngine.GameObject.get_transform(x21);
            if (parent == 0) {
                x0 = t3;
                goto L_DE17B0;
            }
            t4 = UnityEngine.Component.get_transform(parent);
            if (t3 == 0) {
                x0 = t4;
                goto L_DE17B0;
            }
            UnityEngine.Transform.SetParent(t3, t4);
            t5 = UnityEngine.GameObject.get_transform(x21);
            if (*(0x3B0666F) != 0) {
                x0 = t5;
                x20 = t5;
                goto L_DE1774;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = t5;
            L_DE1774:
            if (x20 == 0) goto L_DE17B0;
            UnityEngine.Transform.set_localPosition(x20, 0);
            L_DE179C:
            return x19;
            L_DE17B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public static T NewGameObject<T>(Type type) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: UnityObjectHelper.NewGameObject<object>
        // RVA: 0xDE17B4 Offset: 0xDE17B4
        public static T NewGameObject<T>(Type type)
        {
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x20 = type;
                goto L_DE17E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.GameObject));
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                goto L_DE17E8;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x19 = x1;
            L_DE17E8:
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.GameObject));
            if (x0 == 0) goto L_DE1868;
            UnityEngine.GameObject.ctor(x0);
            t1 = UnityEngine.GameObject.AddComponent(x0, type);
            if ((MEM8(MEM64(MEM64(x19 + 0x38)) + 0x132) & 1) != 0) {
                x19 = MEM64(MEM64(x19 + 0x38));
                x20 = t1;
                goto L_DE1838;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38)));
            x19 = x0;
            x20 = t1;
            L_DE1838:
            if (x20 == 0) goto L_DE1858;
            il2cpp_helper_0xB0EA84(x20);
            if (x0 != 0) goto L_DE185C;
            il2cpp_helper_0xB0EE7C(x20);
            L_DE1858:
            x0 = 0;
            L_DE185C:
            return x0;
            L_DE1868:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public static T FindInParent<T>(GameObject go) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: UnityObjectHelper.FindInParent<object>
        // RVA: 0xDE0E48 Offset: 0xDE0E48
        public static T FindInParent<T>(GameObject go)
        {
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x20 = go;
                goto L_DE0E7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                goto L_DE0E7C;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x19 = x1;
            L_DE0E7C:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_DE0E94;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = &slot(typeof(UnityEngine.Object));
            L_DE0E94:
            t1 = UnityEngine.Object.op_Equality(go, 0);
            if ((t1 & 1) != 0) goto L_DE0F0C;
            if (go == 0) {
                x0 = t1;
                goto L_DE0F1C;
            }
            t2 = UnityEngine.GameObject.get_transform(go);
            if (t2 == 0) {
                x0 = t2;
                goto L_DE0F1C;
            }
            t3 = UnityEngine.Transform.get_parent(t2);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t3;
                goto L_DE0EDC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t3;
            L_DE0EDC:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_DE0F0C;
            if (x20 == 0) {
                x0 = t4;
                goto L_DE0F1C;
            }
            return UnityEngine.Component.GetComponent<object>(x20); // tail call
            L_DE0F0C:
            return 0;
            L_DE0F1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public static T FindInParentsOrSelf<T>(GameObject go) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: UnityObjectHelper.FindInParentsOrSelf<object>
        // RVA: 0xDE0F20 Offset: 0xDE0F20
        public static T FindInParentsOrSelf<T>(GameObject go)
        {
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x21 = go;
                goto L_DE0F58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                goto L_DE0F58;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x19 = x1;
            L_DE0F58:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_DE0F70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = &slot(typeof(UnityEngine.Object));
            L_DE0F70:
            t1 = UnityEngine.Object.op_Equality(go, 0);
            if ((t1 & 1) != 0) {
                x20 = 0;
                goto L_DE1060;
            }
            if (go == 0) {
                x0 = t1;
                goto L_DE1074;
            }
            t2 = UnityEngine.GameObject.GetComponent<object>(go);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t2;
                goto L_DE0FB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t2;
            L_DE0FB4:
            t3 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t3 & 1) == 0) goto L_DE1060;
            t4 = UnityEngine.GameObject.get_transform(go);
            if (t4 == 0) {
                x0 = t4;
                goto L_DE1074;
            }
            x21 = t4;
            L_DE0FDC:
            t5 = UnityEngine.Transform.get_parent(x21);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t5;
                goto L_DE1000;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t5;
            L_DE1000:
            t6 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t6 & 1) == 0) goto L_DE1060;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_DE1024;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_DE1024:
            t7 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t7 & 1) == 0) goto L_DE1060;
            if (x21 == 0) {
                x0 = t7;
                goto L_DE1074;
            }
            t8 = UnityEngine.Component.get_gameObject(x21);
            if (t8 == 0) {
                x0 = t8;
                goto L_DE1074;
            }
            t9 = UnityEngine.GameObject.GetComponent<object>(t8);
            x20 = t9;
            goto L_DE0FDC;
            L_DE1060:
            return x20;
            L_DE1074:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public static T Load<T>(string path) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: UnityObjectHelper.Load<object>
        // RVA: 0xDE1378 Offset: 0xDE1378
        public static T Load<T>(string path)
        {
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x20 = path;
                x8 = MEM64(x1 + 0x38);
                goto L_DE13B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x8 = MEM64(x1 + 0x38);
                goto L_DE13B0;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x19 = x1;
            x8 = MEM64(x1 + 0x38);
            L_DE13B0:
            if (MEM32(typeof(System.Type) + 0xE0) != 0) {
                x21 = MEM64(x8);
                goto L_DE13CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x21 = MEM64(x8);
            L_DE13CC:
            t1 = System.Type.GetTypeFromHandle(x21);
            t2 = UnityEngine.Resources.Load(path, t1);
            if ((MEM8(MEM64(MEM64(x19 + 0x38) + 0x8) + 0x132) & 1) != 0) {
                x19 = MEM64(MEM64(x19 + 0x38) + 0x8);
                x20 = t2;
                goto L_DE1408;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(x19 + 0x38) + 0x8));
            x19 = x0;
            x20 = t2;
            L_DE1408:
            if (x20 == 0) goto L_DE1428;
            il2cpp_helper_0xB0EA84(x20);
            if (x0 != 0) goto L_DE142C;
            il2cpp_helper_0xB0EE7C(x20);
            L_DE1428:
            x0 = 0;
            L_DE142C:
            return x0;
        }

        // RVA: 0x21FF298 Offset: 0x21FF298
        public static void DestroyChildren(Component component, bool destroyImmediate)
        {
            if (component == 0) {
                x0 = component;
                x1 = destroyImmediate;
                goto L_21FF2B8;
            }
            UnityEngine.Component.get_gameObject(component);
            Pixelfactor.IP.UnityObjectHelper.DestroyChildren(x0, (destroyImmediate & 1)); // tail call
            return;
            L_21FF2B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FF2BC Offset: 0x21FF2BC
        public static void DestroyChildren(GameObject gameObject, bool destroyImmediate)
        {
            if ((*(0x3B0C661) & 1) != 0) {
                x0 = gameObject;
                x1 = destroyImmediate;
                x19 = destroyImmediate;
                x20 = 0x3b0c000;
                x21 = gameObject;
                goto L_21FF304;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.GameObject[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C661) = 1;
            x20 = 0x3b0c000;
            L_21FF304:
            if (gameObject == 0) goto L_21FF3EC;
            t1 = UnityEngine.GameObject.get_transform(gameObject);
            if (t1 == 0) {
                x0 = t1;
                goto L_21FF3EC;
            }
            t2 = UnityEngine.Transform.get_childCount(t1);
            il2cpp_helper_0xB0E9F0(typeof(UnityEngine.GameObject[]));
            t3 = UnityEngine.GameObject.get_transform(gameObject);
            if (t3 == 0) {
                x0 = t3;
                x20 = x0;
                goto L_21FF3EC;
            }
            x0 = t3;
            x20 = x0;
            x22 = 0;
            x23 = (x0 + 0x20);
            x25 = &slot(typeof(UnityEngine.Object));
            L_21FF35C:
            t4 = UnityEngine.Transform.get_childCount(x0);
            if (x22 >= t4) {
                x0 = t4;
                goto L_21FF3F0;
            }
            t5 = UnityEngine.GameObject.get_transform(gameObject);
            if (t5 == 0) {
                x0 = t5;
                goto L_21FF3EC;
            }
            t6 = UnityEngine.Transform.GetChild(t5, x22);
            if (t6 == 0) {
                x0 = t6;
                goto L_21FF3EC;
            }
            t7 = UnityEngine.Component.get_gameObject(t6);
            if (x20 == 0) {
                x0 = t7;
                goto L_21FF3EC;
            }
            if (t7 == 0) {
                x0 = t7;
                x24 = t7;
                goto L_21FF3B4;
            }
            il2cpp_helper_0xB0EA84(t7);
            if (x0 == 0) goto L_21FF46C;
            x24 = t7;
            L_21FF3B4:
            if (x22 >= MEM32(x20 + 0x18)) goto L_21FF468;
            IL2CPP_WRITE_BARRIER(x23, x24);
            t8 = UnityEngine.GameObject.get_transform(gameObject);
            if (t8 != 0) {
                x0 = t8;
                x22 = (x22 + 1);
                goto L_21FF35C;
            }
            x0 = t8;
            L_21FF3EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21FF3F0:
            if (x20 == 0) goto L_21FF3EC;
            if (MEM64(x20 + 0x18) < 1) goto L_21FF450;
            x22 = 0;
            x23 = (x20 + 0x20);
            x8 = (MEM64(x20 + 0x18) & 0xffffffff);
            L_21FF40C:
            if (x22 >= x8) goto L_21FF468;
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = MEM64(x23[x22]);
                goto L_21FF428;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = MEM64(x23[x22]);
            L_21FF428:
            if ((destroyImmediate & 1) == 0) {
                x0 = x21;
                x1 = 0;
                goto L_21FF43C;
            }
            UnityEngine.Object.DestroyImmediate(x21);
            goto L_21FF440;
            L_21FF43C:
            UnityEngine.Object.Destroy(x0);
            L_21FF440:
            if ((x22 + 1) < MEM32(x20 + 0x18)) {
                x22 = (x22 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_21FF40C;
            }
            L_21FF450:
            return;
            L_21FF468:
            il2cpp_helper_0xB0EBC8(x0);
            L_21FF46C:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        public static T GetComponentInChildrenInactive<T>(GameObject g) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: UnityObjectHelper.GetComponentInChildrenInactive<object>
        // RVA: 0xDE1118 Offset: 0xDE1118
        public static T GetComponentInChildrenInactive<T>(GameObject g)
        {
            L_DE1118:
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x20 = x0;
                goto L_DE1154;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            if (MEM64(x1 + 0x38) != 0) {
                x19 = x1;
                x20 = x0;
                goto L_DE1154;
            }
            il2cpp_helper_0xAFFFA8(x1);
            x19 = x1;
            x20 = x0;
            L_DE1154:
            if (x20 == 0) goto L_DE123C;
            t1 = UnityEngine.GameObject.get_transform(x20);
            if (t1 == 0) {
                x0 = t1;
                goto L_DE123C;
            }
            x0 = t1;
            x21 = 0;
            x24 = &slot(typeof(UnityEngine.Object));
            L_DE1174:
            t2 = UnityEngine.Transform.get_childCount(x0);
            if (x21 >= t2) goto L_DE1240;
            t3 = UnityEngine.GameObject.get_transform(x20);
            if (t3 == 0) {
                x0 = t3;
                goto L_DE123C;
            }
            t4 = UnityEngine.Transform.GetChild(t3, x21);
            if (t4 == 0) {
                x0 = t4;
                goto L_DE123C;
            }
            t5 = UnityEngine.Component.get_gameObject(t4);
            if (t5 == 0) {
                x0 = t5;
                goto L_DE123C;
            }
            t6 = UnityEngine.GameObject.GetComponent<object>(t5);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t6;
                x23 = t5;
                goto L_DE11D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t6;
            x23 = t5;
            L_DE11D8:
            t7 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t7 & 1) != 0) goto L_DE1244;
            t8 = Pixelfactor.IP.UnityObjectHelper.GetComponentInChildrenInactive<object>(x23);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t8;
                goto L_DE1214;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t8;
            L_DE1214:
            t9 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t9 & 1) != 0) goto L_DE1244;
            t10 = UnityEngine.GameObject.get_transform(x20);
            if (t10 != 0) {
                x0 = t10;
                x21 = (x21 + 1);
                goto L_DE1174;
            }
            x0 = t10;
            L_DE123C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_DE1240:
            x22 = 0;
            L_DE1244:
            return x22;
        }

        // RVA: 0x21FF478 Offset: 0x21FF478
        public static void ChangeLayerAndChildren(GameObject g, int layer)
        {
            if (g == 0) {
                x0 = g;
                x1 = layer;
                goto L_21FF4B0;
            }
            UnityEngine.GameObject.set_layer(g, layer);
            UnityEngine.GameObject.get_transform(g);
            Pixelfactor.IP.UnityObjectHelper.ChangeLayerOfChildren(x0, layer); // tail call
            return;
            L_21FF4B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FF4B4 Offset: 0x21FF4B4
        public static void ChangeLayerOfChildren(Transform t, int layer)
        {
            if (t == 0) {
                x0 = t;
                x1 = layer;
                goto L_21FF524;
            }
            t1 = UnityEngine.Transform.get_childCount(t);
            if (t1 < 1) goto L_21FF518;
            x19 = layer;
            x20 = t;
            x21 = 0;
            L_21FF4DC:
            t2 = UnityEngine.Transform.GetChild(t, x21);
            if (t2 == 0) {
                x0 = t2;
                goto L_21FF524;
            }
            t3 = UnityEngine.Component.get_gameObject(t2);
            Pixelfactor.IP.UnityObjectHelper.ChangeLayerAndChildren(t3, layer);
            t4 = UnityEngine.Transform.get_childCount(t);
            if ((x21 + 1) < t4) {
                x21 = (x21 + 1);
                goto L_21FF4DC;
            }
            L_21FF518:
            return;
            L_21FF524:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public static T InstantiateAndGetComponent<T>(T componentPrefab, Transform parent) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: UnityObjectHelper.InstantiateAndGetComponent<object>
        // RVA: 0xDE125C Offset: 0xDE125C
        public static T InstantiateAndGetComponent<T>(T componentPrefab, Transform parent)
        {
            if (MEM64(x2 + 0x38) != 0) {
                x1 = parent;
                x19 = parent;
                x20 = componentPrefab;
                x21 = x2;
                goto L_DE1298;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            if (MEM64(x2 + 0x38) != 0) {
                x21 = x2;
                goto L_DE1298;
            }
            il2cpp_helper_0xAFFFA8(x2);
            x21 = x2;
            L_DE1298:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_DE12B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = &slot(typeof(UnityEngine.Object));
            L_DE12B0:
            t1 = UnityEngine.Object.op_Inequality(parent, 0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x22 = t1;
                goto L_DE12D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x22 = t1;
            L_DE12D8:
            if ((x22 & 1) == 0) {
                x8 = MEM64(x21 + 0x38);
                goto L_DE12F4;
            }
            t2 = UnityEngine.Object.Instantiate<object>(componentPrefab, parent);
            x0 = t2;
            goto L_DE1300;
            L_DE12F4:
            t3 = UnityEngine.Object.Instantiate<object>(componentPrefab);
            x0 = t3;
            L_DE1300:
            if (x0 == 0) goto L_DE1374;
            t4 = UnityEngine.Component.get_transform(x0);
            if (*(0x3B0666F) != 0) {
                x0 = t4;
                x19 = x0;
                x20 = t4;
                goto L_DE1338;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x19 = x0;
            x20 = t4;
            L_DE1338:
            if (x20 == 0) goto L_DE1374;
            UnityEngine.Transform.set_localPosition(x20, 0);
            return x19;
            L_DE1374:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
