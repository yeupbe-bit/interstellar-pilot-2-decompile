// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.CompatibleComponents
// TypeDefIndex: 2205
// ============================================================================
namespace Pixelfactor.IP.Engine.CompatibleComponents
{
    public class CompatibleComponentsCacher : MonoBehaviour
    {
        // ---- Fields ----
        private Dictionary<int, UnitClassCompatibleComponents> unitClassCompatibleComponents; // 0x18
        private static List<ComponentClass> componentClassCache; // 0x0

        // ---- Methods ----

        // RVA: 0x21343F0 Offset: 0x21343F0
        public void Cache()
        {
            if ((*(0x3B0BE46) & 1) != 0) {
                x19 = this;
                goto L_2134428;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, UnitClassCompatibleComponents>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0BE46) = 1;
            L_2134428:
            if (this.unitClassCompatibleComponents == 0) {
                x0 = this.unitClassCompatibleComponents;
                goto L_213450C;
            }
            System.Collections.Generic.Dictionary<int, object>.Clear(this.unitClassCompatibleComponents);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2134458;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2134458:
            if (*(0x3B07B16) != 0) goto L_2134478;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2134478:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_213448C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_213448C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_213450C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x228) == 0) goto L_213450C;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x228) + 0x18) < 1) goto L_2134500;
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x228);
            x21 = 0;
            x8 = MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x228) + 0x18);
            L_21344B0:
            if (x21 >= x8) goto L_2134510;
            if (MEM64((x20 + x21) + 0x20) == 0) {
                x1 = MEM64((x20 + x21) + 0x20);
                goto L_213450C;
            }
            if (MEM8(MEM64((x20 + x21) + 0x20) + 0xA8) == 0) {
                x1 = MEM64((x20 + x21) + 0x20);
                goto L_21344F0;
            }
            if (MEM32(MEM64((x20 + x21) + 0x20) + 0xE0) == 2) {
                x1 = MEM64((x20 + x21) + 0x20);
                goto L_21344E8;
            }
            if (MEM32(MEM64((x20 + x21) + 0x20) + 0xE0) != 1) {
                x1 = MEM64((x20 + x21) + 0x20);
                goto L_21344F0;
            }
            if (MEM32(MEM64((x20 + x21) + 0x20) + 0xA0) != 0) {
                x1 = MEM64((x20 + x21) + 0x20);
                goto L_21344F0;
            }
            x1 = MEM64((x20 + x21) + 0x20);
            L_21344E8:
            Pixelfactor.IP.Engine.CompatibleComponents.CompatibleComponentsCacher.Cache(this, x1);
            L_21344F0:
            if ((x21 + 1) < MEM32(x20 + 0x18)) {
                x21 = (x21 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_21344B0;
            }
            L_2134500:
            return;
            L_213450C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2134510:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2134558 Offset: 0x2134558
        private void Cache(UnitClass unitClass)
        {
            if ((*(0x3B0BE47) & 1) != 0) {
                x0 = this;
                x19 = unitClass;
                x20 = this;
                goto L_2134588;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, UnitClassCompatibleComponents>.set_Item()));
            *(0x3B0BE47) = 1;
            L_2134588:
            t1 = Pixelfactor.IP.Engine.CompatibleComponents.CompatibleComponentsCacher.CreateUnitMods(x0, unitClass);
            if (t1 == 0) goto L_21345C0;
            if (unitClass == 0) {
                x0 = t1;
                goto L_21345CC;
            }
            if (this.unitClassCompatibleComponents == 0) {
                x0 = this.unitClassCompatibleComponents;
                x2 = t1;
                goto L_21345CC;
            }
            System.Collections.Generic.Dictionary<int, object>.set_Item(this.unitClassCompatibleComponents, MEM32(unitClass + 0xC4), t1); // tail call
            return;
            L_21345C0:
            return;
            L_21345CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2134904 Offset: 0x2134904
        public UnitClassCompatibleComponents GetUnitMods(UnitClass unitClass)
        {
            if ((*(0x3B0BE48) & 1) != 0) {
                x0 = this;
                x1 = unitClass;
                x19 = unitClass;
                x20 = this;
                goto L_2134934;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetItemOrDefault<int, UnitClassCompatibleComponents>()));
            *(0x3B0BE48) = 1;
            L_2134934:
            if (unitClass == 0) goto L_2134958;
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetItemOrDefault<int, object>(this.unitClassCompatibleComponents, MEM32(unitClass + 0xC4)); // tail call
            L_2134958:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x213495C Offset: 0x213495C
        public BayCompatibleComponents GetUnitBayComponents(UnitClass unitClass, int bayId)
        {
            t1 = Pixelfactor.IP.Engine.CompatibleComponents.CompatibleComponentsCacher.GetUnitMods(this, unitClass);
            if (t1 == 0) {
                x0 = t1;
                goto L_2134978;
            }
            return Pixelfactor.IP.Engine.CompatibleComponents.UnitClassCompatibleComponents.GetBayComponents(t1, bayId); // tail call
            L_2134978:
            return x0;
        }

        // RVA: 0x21345D0 Offset: 0x21345D0
        private UnitClassCompatibleComponents CreateUnitMods(UnitClass unitClass)
        {
            if ((*(0x3B0BE49) & 1) != 0) {
                x1 = unitClass;
                x19 = unitClass;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.CompatibleComponents.UnitClassCompatibleComponents));
                goto L_2134684;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CompatibleComponents.BayCompatibleComponents));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CompatibleComponents.CompatibleComponentsCacher));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<ComponentBay>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CompatibleComponents.UnitClassCompatibleComponents));
            *(0x3B0BE49) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.CompatibleComponents.UnitClassCompatibleComponents));
            L_2134684:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21348BC;
            Pixelfactor.IP.Engine.CompatibleComponents.UnitClassCompatibleComponents.ctor(x0);
            if (unitClass == 0) goto L_21348BC;
            if (MEM64(unitClass + 0xC8) == 0) {
                x0 = MEM64(unitClass + 0xC8);
                goto L_21348BC;
            }
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(MEM64(unitClass + 0xC8));
            if (t1 == 0) {
                x0 = t1;
                goto L_21348BC;
            }
            if (MEM64(t1 + 0x18) < 1) {
                x20 = x0;
                goto L_2134898;
            }
            x0 = t1;
            x20 = x0;
            x21 = t1;
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<ComponentClass>.Add()));
            x26 = 0;
            x27 = &slot(typeof(Pixelfactor.IP.Engine.CompatibleComponents.CompatibleComponentsCacher));
            x28 = &slot(typeof(Pixelfactor.IP.Engine.CompatibleComponents.BayCompatibleComponents));
            x8 = (MEM64(t1 + 0x18) & 0xffffffff);
            L_2134700:
            if (x26 >= x8) goto L_21348C0;
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x22 = MEM64((x21 + x26) + 0x20);
                goto L_2134720;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x22 = MEM64((x21 + x26) + 0x20);
            L_2134720:
            Pixelfactor.IP.Engine.CompatibleComponents.CompatibleComponentsCacher.PopulateCompatibleComponentCache(unitClass, x22);
            if (MEM64(MEM64(MEM64(x27) + 0xB8)) == 0) goto L_21348BC;
            if (MEM32(MEM64(MEM64(MEM64(x27) + 0xB8)) + 0x18) < 1) goto L_2134834;
            il2cpp_helper_0xB0EBB0(MEM64(x28));
            if (x0 == 0) goto L_21348BC;
            Pixelfactor.IP.Engine.CompatibleComponents.BayCompatibleComponents.ctor(x0);
            if (MEM32(MEM64(x27) + 0xE0) != 0) {
                x0 = MEM64(x27);
                x23 = x0;
                goto L_2134770;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x27));
            x0 = MEM64(x27);
            x23 = x0;
            L_2134770:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_21348BC;
            }
            t2 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(x0 + 0xB8)));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t2;
            L_2134798:
            t3 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_213480C;
            }
            if (MEM64(x23 + 0x10) == 0) {
                x0 = MEM64(x23 + 0x10);
                goto L_2134848;
            }
            MEM32(MEM64(x23 + 0x10) + 0x1C) = (MEM32(MEM64(x23 + 0x10) + 0x1C) + 1);
            if (MEM64(MEM64(x23 + 0x10) + 0x10) == 0) {
                x0 = MEM64(x23 + 0x10);
                x1 = local_18;
                goto L_2134850;
            }
            if (MEM64(MEM64(x23 + 0x10) + 0x18) >= MEM32(MEM64(MEM64(x23 + 0x10) + 0x10) + 0x18)) {
                x0 = MEM64(x23 + 0x10);
                x1 = local_18;
                x9 = MEM64(x25);
                goto L_21347F8;
            }
            MEM32(MEM64(x23 + 0x10) + 0x18) = (MEM64(MEM64(x23 + 0x10) + 0x18) + 1);
            MEM64((MEM64(MEM64(x23 + 0x10) + 0x10) + MEM64(MEM64(x23 + 0x10) + 0x18)) + 0x20) = local_18;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(x23 + 0x10) + 0x10) + MEM64(MEM64(x23 + 0x10) + 0x18)) + 0x20), local_18);
            goto L_2134798;
            L_21347F8:
            System.Collections.Generic.List<object>.AddWithResize(x0, x1);
            goto L_2134798;
            L_213480C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x22 == 0) goto L_21348BC;
            Pixelfactor.IP.Engine.CompatibleComponents.UnitClassCompatibleComponents.SetBayComponents(x20, MEM32(x22 + 0x2C), x23);
            L_2134834:
            if ((x26 + 1) < MEM32(x21 + 0x18)) {
                x26 = (x26 + 1);
                x8 = MEM32(x21 + 0x18);
                goto L_2134700;
            }
            goto L_2134898;
            L_2134848:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21348BC;
            L_2134850:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_21348BC;
            L_2134898:
            return x20;
            L_21348BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21348C0:
            il2cpp_helper_0xB0EBC8(x0);
            x19 = x0;
            x20 = 0;
            goto L_21348D8;
            L_21348D8:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_21348F8;
            _Unwind_Resume(x19);
            L_21348F8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2134A60 Offset: 0x2134A60
        private static void PopulateCompatibleComponentCache(UnitClass unitClass, ComponentBay componentBay)
        {
            if ((*(0x3B0BE4A) & 1) != 0) {
                x1 = componentBay;
                x19 = componentBay;
                x20 = unitClass;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.CompatibleComponents.CompatibleComponentsCacher));
                goto L_2134AF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CompatibleComponents.CompatibleComponentsCacher));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>.GetEnumerator()));
            *(0x3B0BE4A) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.CompatibleComponents.CompatibleComponentsCacher));
            L_2134AF8:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2134B14;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2134B14:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) goto L_2134CD8;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = 0;
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) < 1) {
                x2 = MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18);
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2134B4C;
            }
            System.Array.Clear(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10), 0, MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2134B4C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_2134B5C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_2134B5C:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_2134B7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_2134B7C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2134B90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2134B90:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2134CD8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x3C0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x3C0);
                goto L_2134CD8;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x3C0));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.Dispose()));
            x24 = &slot(methodof(System.Collections.Generic.List.Enumerator<ComponentClass>.MoveNext()));
            x25 = &slot(methodof(System.Collections.Generic.List<ComponentClass>.Add()));
            L_2134BE0:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2134CA0;
            }
            if (x21 == 0) {
                x0 = t2;
                goto L_2134CC4;
            }
            if (MEM8(x21 + 0x30) == 0) {
                x0 = t2;
                goto L_2134BE0;
            }
            if (unitClass == 0) {
                x0 = t2;
                goto L_2134CCC;
            }
            if (componentBay == 0) {
                x0 = t2;
                goto L_2134CC8;
            }
            t3 = Pixelfactor.IP.Engine.UnitComponents.ComponentBay.IsComponentClassCompatible(componentBay, x21, MEM32(unitClass + 0x9C));
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_2134BE0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_2134C34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_2134C34:
            if (MEM64(MEM64(x0 + 0xB8)) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_2134CD0;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) = (MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x1C) + 1);
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                goto L_2134CD4;
            }
            if (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) >= MEM32(MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + 0x18)) {
                x0 = MEM64(MEM64(x0 + 0xB8));
                x9 = MEM64(x25);
                goto L_2134C88;
            }
            MEM32(MEM64(MEM64(x0 + 0xB8)) + 0x18) = (MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18) + 1);
            MEM64((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20) = x21;
            IL2CPP_WRITE_BARRIER(((MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x10) + MEM64(MEM64(MEM64(x0 + 0xB8)) + 0x18)) + 0x20), x21);
            goto L_2134BE0;
            L_2134C88:
            System.Collections.Generic.List<object>.AddWithResize(x0, x21);
            goto L_2134BE0;
            L_2134CA0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2134CAC:
            return;
            L_2134CC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2134CC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2134CCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2134CD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2134CD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2134CD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2134CF8;
            L_2134CF8:
            if (x1 != 1) {
                x19 = x0;
                goto L_2134D2C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_2134CAC;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_2134D2C:
            x20 = 0;
            goto L_2134D38;
            L_2134D38:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_2134D50;
            _Unwind_Resume(x19);
            L_2134D50:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2134514 Offset: 0x2134514
        private bool NeedToCacheFor(UnitClass unitClass)
        {
            if (unitClass == 0) {
                x0 = this;
                x1 = unitClass;
                goto L_2134554;
            }
            if (MEM8(unitClass + 0xA8) == 0) goto L_213453C;
            if (MEM32(unitClass + 0xE0) != 1) {
                x8 = MEM32(unitClass + 0xE0);
                goto L_2134544;
            }
            goto L_2134548;
            L_213453C:
            x0 = 0;
            goto L_213454C;
            L_2134544:
            L_2134548:
            x0 = (x8 == 2 ? 1 : 0);
            L_213454C:
            return x0;
            L_2134554:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2134DC4 Offset: 0x2134DC4
        public void .ctor()
        {
            if ((*(0x3B0BE4B) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, UnitClassCompatibleComponents>));
                goto L_2134E04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, UnitClassCompatibleComponents>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, UnitClassCompatibleComponents>));
            *(0x3B0BE4B) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, UnitClassCompatibleComponents>));
            L_2134E04:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2134E4C;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 0x1e);
            this.unitClassCompatibleComponents = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2134E4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2134E50 Offset: 0x2134E50
        private static void .cctor()
        {
            if ((*(0x3B0BE4C) & 1) != 0) {
                x20 = &slot(typeof(System.Collections.Generic.List<ComponentClass>));
                goto L_2134E98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CompatibleComponents.CompatibleComponentsCacher));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<ComponentClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<ComponentClass>));
            *(0x3B0BE4C) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<ComponentClass>));
            L_2134E98:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2134EE4;
            System.Collections.Generic.List<object>.ctor(x0);
            MEM64(MEM64(typeof(Pixelfactor.IP.Engine.CompatibleComponents.CompatibleComponentsCacher) + 0xB8)) = x0;
            IL2CPP_WRITE_BARRIER(MEM64(typeof(Pixelfactor.IP.Engine.CompatibleComponents.CompatibleComponentsCacher) + 0xB8), x0); // tail call
            return;
            L_2134EE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
