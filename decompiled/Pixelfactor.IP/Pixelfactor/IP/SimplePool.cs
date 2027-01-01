// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP
// TypeDefIndex: 46
// ============================================================================
namespace Pixelfactor.IP
{
    public class SimplePool<T>
    {
        // ---- Fields ----
        private List<T> activeItems; // 0x0
        private List<T> inactiveItems; // 0x0
        public GameObject PoolRoot; // 0x0
        public T Prefab; // 0x0

        // ---- Methods ----

        public List<T> get_ActiveItems() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: SimplePool<object>.get_ActiveItems
        // RVA: 0x189A440 Offset: 0x189A440
        public List<T> get_ActiveItems()
        {
            return MEM64(this + 0x10);
        }

        public void AddItemsToPool(int count) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: SimplePool<object>.AddItemsToPool
        // RVA: 0x189A448 Offset: 0x189A448
        public void AddItemsToPool(int count)
        {
            if (count < 1) goto L_189A4E8;
            x19 = x2;
            x20 = count;
            x21 = this;
            L_189A464:
            t1 = Pixelfactor.IP.SimplePool<object>.CreateItem(this);
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_189A4F4;
            }
            MEM32(MEM64(this + 0x18) + 0x1C) = (MEM32(MEM64(this + 0x18) + 0x1C) + 1);
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) {
                x0 = t1;
                goto L_189A4F4;
            }
            if (MEM64(MEM64(this + 0x18) + 0x18) >= MEM32(MEM64(MEM64(this + 0x18) + 0x10) + 0x18)) {
                x1 = t1;
                x10 = MEM64(MEM64(MEM64(x19 + 0x20) + 0xC0) + 0x20);
                x8 = MEM64(this + 0x18);
                goto L_189A4CC;
            }
            MEM32(MEM64(this + 0x18) + 0x18) = (MEM64(MEM64(this + 0x18) + 0x18) + 1);
            MEM64((MEM64(MEM64(this + 0x18) + 0x10) + MEM64(MEM64(this + 0x18) + 0x18)) + 0x20) = t1;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this + 0x18) + 0x10) + MEM64(MEM64(this + 0x18) + 0x18)) + 0x20), t1);
            goto L_189A4E0;
            L_189A4CC:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_189A4E0:
            if (MEM64(MEM64(this + 0x18) + 0x18) != MEM32(MEM64(MEM64(this + 0x18) + 0x10) + 0x18)) {
                x20 = (count - 1);
                goto L_189A464;
            }
            L_189A4E8:
            return;
            L_189A4F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public T GetOrCreateItem() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: SimplePool<object>.GetOrCreateItem
        // RVA: 0x189A4F8 Offset: 0x189A4F8
        public T GetOrCreateItem()
        {
            if ((*(0x3B07B24) & 1) != 0) {
                x20 = x1;
                x21 = this;
                goto L_189A52C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B07B24) = 1;
            x20 = x1;
            L_189A52C:
            x19 = 0;
            x22 = &slot(typeof(UnityEngine.Object));
            L_189A538:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_189A548;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_189A548:
            t1 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t1 & 1) == 0) goto L_189A5AC;
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_189A668;
            }
            if (MEM32(MEM64(this + 0x18) + 0x18) <= 0) goto L_189A5AC;
            t2 = System.Collections.Generic.List<object>.get_Item(MEM64(this + 0x18), 0);
            if (MEM64(this + 0x18) == 0) {
                x0 = t2;
                goto L_189A668;
            }
            System.Collections.Generic.List<object>.RemoveAt(MEM64(this + 0x18), 0);
            x19 = t2;
            goto L_189A538;
            L_189A5AC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_189A5BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_189A5BC:
            t3 = UnityEngine.Object.op_Equality(x19, 0);
            if ((t3 & 1) == 0) goto L_189A5E8;
            t4 = Pixelfactor.IP.SimplePool<object>.CreateItem(this);
            x19 = t4;
            L_189A5E8:
            if (MEM64(this + 0x10) == 0) {
                x0 = MEM64(this + 0x10);
                goto L_189A668;
            }
            MEM32(MEM64(this + 0x10) + 0x1C) = (MEM32(MEM64(this + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(this + 0x10) + 0x10) == 0) {
                x0 = MEM64(this + 0x10);
                goto L_189A668;
            }
            if (MEM64(MEM64(this + 0x10) + 0x18) >= MEM32(MEM64(MEM64(this + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(this + 0x10);
                x9 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x20);
                goto L_189A640;
            }
            MEM32(MEM64(this + 0x10) + 0x18) = (MEM64(MEM64(this + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(this + 0x10) + 0x10) + MEM64(MEM64(this + 0x10) + 0x18)) + 0x20) = x19;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this + 0x10) + 0x10) + MEM64(MEM64(this + 0x10) + 0x18)) + 0x20), x19);
            goto L_189A654;
            L_189A640:
            System.Collections.Generic.List<object>.AddWithResize(x0, x19);
            L_189A654:
            return x19;
            L_189A668:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public void RepoolItem(T item) { /* no native body (RVA: -1) */ }

        // GenericInstMethod: SimplePool<object>.RepoolItem
        // RVA: 0x189A66C Offset: 0x189A66C
        public void RepoolItem(T item)
        {
            if ((*(0x3B07B25) & 1) != 0) {
                x1 = item;
                x19 = item;
                x20 = x2;
                x21 = this;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_189A6AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B07B25) = 1;
            x20 = x2;
            x23 = &slot(typeof(UnityEngine.Object));
            L_189A6AC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_189A6BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_189A6BC:
            t1 = UnityEngine.Object.op_Inequality(item, 0);
            if ((t1 & 1) == 0) goto L_189A74C;
            if (MEM64(this + 0x10) == 0) {
                x0 = MEM64(this + 0x10);
                goto L_189A77C;
            }
            System.Collections.Generic.List<object>.Remove(MEM64(this + 0x10), item);
            if (MEM64(this + 0x18) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_189A77C;
            }
            MEM32(MEM64(this + 0x18) + 0x1C) = (MEM32(MEM64(this + 0x18) + 0x1C) + 1);
            if (MEM64(MEM64(this + 0x18) + 0x10) == 0) {
                x0 = MEM64(this + 0x18);
                goto L_189A77C;
            }
            if (MEM64(MEM64(this + 0x18) + 0x18) >= MEM32(MEM64(MEM64(this + 0x18) + 0x10) + 0x18)) {
                x9 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x20);
                goto L_189A75C;
            }
            MEM32(MEM64(this + 0x18) + 0x18) = (MEM64(MEM64(this + 0x18) + 0x18) + 1);
            MEM64((MEM64(MEM64(this + 0x18) + 0x10) + MEM64(MEM64(this + 0x18) + 0x18)) + 0x20) = item;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(this + 0x18) + 0x10) + MEM64(MEM64(this + 0x18) + 0x18)) + 0x20), item); // tail call
            return;
            L_189A74C:
            return;
            L_189A75C:
            System.Collections.Generic.List<object>.AddWithResize(((MEM64(MEM64(this + 0x18) + 0x10) + MEM64(MEM64(this + 0x18) + 0x18)) + 0x20), item); // tail call
            return;
            L_189A77C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        private T CreateItem() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: SimplePool<object>.CreateItem
        // RVA: 0x189A780 Offset: 0x189A780
        private T CreateItem()
        {
            if ((*(0x3B07B26) & 1) != 0) {
                x19 = x1;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_189A7BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B07B26) = 1;
            x19 = x1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_189A7BC:
            t1 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(MEM64(this + 0x28), 0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t1;
                x21 = MEM64(this + 0x20);
                goto L_189A7F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t1;
            x21 = MEM64(this + 0x20);
            L_189A7F0:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_189A898;
            if (x19 == 0) {
                x0 = t2;
                goto L_189A8AC;
            }
            t3 = UnityEngine.Component.get_transform(x19);
            if (MEM64(this + 0x20) == 0) {
                x0 = t3;
                goto L_189A8AC;
            }
            t4 = UnityEngine.GameObject.get_transform(MEM64(this + 0x20));
            if (t3 == 0) {
                x0 = t4;
                goto L_189A8AC;
            }
            UnityEngine.Transform.SetParent(t3, t4);
            t5 = UnityEngine.Component.get_transform(x19);
            if (*(0x3B0666F) != 0) {
                x0 = t5;
                x20 = t5;
                goto L_189A870;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            x20 = t5;
            L_189A870:
            if (x20 == 0) goto L_189A8AC;
            UnityEngine.Transform.set_localPosition(x20, 0);
            L_189A898:
            return x19;
            L_189A8AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        public void .ctor() { /* no native body (RVA: -1) */ }

        // GenericInstMethod: SimplePool<object>..ctor
        // RVA: 0x189A8B0 Offset: 0x189A8B0
        public void .ctor()
        {
            if ((MEM8(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
                x19 = this;
                x20 = x1;
                x8 = MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x8);
                goto L_189A8E0;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x1 + 0x20) + 0xC0) + 0x8));
            x20 = x1;
            x8 = x0;
            L_189A8E0:
            il2cpp_helper_0xB0EBB0(x8);
            if (x0 == 0) goto L_189A968;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(this + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            if ((MEM8(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x8) + 0x132) & 1) != 0) {
                x0 = MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x8);
                goto L_189A928;
            }
            il2cpp_helper_0xAFFF4C(MEM64(MEM64(MEM64(x20 + 0x20) + 0xC0) + 0x8));
            L_189A928:
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 == 0) goto L_189A968;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(this + 0x18) = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            System.Object.ctor(this); // tail call
            return;
            L_189A968:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
