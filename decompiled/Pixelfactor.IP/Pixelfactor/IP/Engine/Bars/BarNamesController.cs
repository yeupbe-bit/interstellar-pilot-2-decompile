// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Bars
// TypeDefIndex: 2283
// ============================================================================
namespace Pixelfactor.IP.Engine.Bars
{
    public class BarNamesController : MonoBehaviour
    {
        // ---- Fields ----
        public TextAsset NamesFile; // 0x18
        private List<BarName> nextBarNames; // 0x20
        private List<BarName> allNames; // 0x28
        public int CacheCount; // 0x30

        // ---- Methods ----

        // RVA: 0x2149648 Offset: 0x2149648
        public void LoadNames()
        {
            if ((*(0x3B0BF2A) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.Bars.BarNamesController.<>c));
                goto L_21496D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Bars.BarNamesController.<LoadNames>b__4_1()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<string, BarName>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<BarName>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<string, BarName>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<string, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Bars.BarNamesController.<>c.<LoadNames>b__4_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Bars.BarNamesController.<>c));
            *(0x3B0BF2A) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.Bars.BarNamesController.<>c));
            L_21496D4:
            t1 = Pixelfactor.IP.IO.IOHelper.ReadAndSplitTextLines(this.NamesFile);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t1;
                x8 = MEM64(x23);
                goto L_21496FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t1;
            x8 = MEM64(x23);
            L_21496FC:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x21 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_2149768;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x21 = &slot(typeof(System.Func<string, bool>));
                goto L_2149724;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x21 = &slot(typeof(System.Func<string, bool>));
            x8 = MEM64(x23);
            L_2149724:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21497FC;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.Bars.BarNamesController.<>c.<LoadNames>b__4_0()));
            MEM64(MEM64(MEM64(x23) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x23) + 0xB8) + 0x8), x0);
            x21 = x0;
            L_2149768:
            t2 = System.Linq.Enumerable.Where<object>(x20, x21);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<string, BarName>));
            if (x0 == 0) goto L_21497FC;
            System.Func<object, BarName>.ctor(x0, this, methodof(Pixelfactor.IP.Engine.Bars.BarNamesController.<LoadNames>b__4_1()));
            t3 = System.Linq.Enumerable.Select<object, BarName>(t2, x0);
            t4 = System.Linq.Enumerable.ToList<BarName>(t3);
            this.allNames = t4;
            IL2CPP_WRITE_BARRIER((this + 0x28), t4); // tail call
            return;
            L_21497FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2149800 Offset: 0x2149800
        private BarName ParseBarName(string e)
        {
            if ((*(0x3B0BF2B) & 1) != 0) {
                x0 = this;
                x1 = e;
                x19 = e;
                x20 = 0x3b0b000;
                goto L_2149830;
            }
            IL2CPP_RUNTIME_CLASS_INIT("," /* string literal */);
            *(0x3B0BF2B) = 1;
            x20 = 0x3b0b000;
            L_2149830:
            if (e == 0) goto L_21498A0;
            t1 = System.String.Split(e, "," /* string literal */, 0);
            if (t1 == 0) {
                x0 = t1;
                goto L_21498A0;
            }
            if (MEM32(t1 + 0x18) == 0) {
                x0 = t1;
                goto L_21498A4;
            }
            if (MEM32(t1 + 0x18) == 1) {
                x0 = t1;
                goto L_21498A4;
            }
            local_0 = MEM64(t1 + 0x20);
            local_8 = 0;
            IL2CPP_WRITE_BARRIER(sp, MEM64(t1 + 0x20));
            local_8 = MEM64(t1 + 0x28);
            IL2CPP_WRITE_BARRIER((sp + 8), MEM64(t1 + 0x28));
            return MEM64(t1 + 0x20);
            L_21498A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21498A4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x21498A8 Offset: 0x21498A8
        public void CacheNewNames()
        {
            if ((*(0x3B0BF2C) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Bars.BarNamesController.<>c__DisplayClass6_0));
                goto L_214995C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToHashSet<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<BarName>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<BarName>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<BarName, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<BarName>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<BarName>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<BarName>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<BarName>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<BarName>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.Bars.BarNamesController.<>c__DisplayClass6_0.<CacheNewNames>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Bars.BarNamesController.<>c__DisplayClass6_0));
            *(0x3B0BF2C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Bars.BarNamesController.<>c__DisplayClass6_0));
            L_214995C:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2149B0C;
            System.Object.ctor(x0);
            if (this.nextBarNames == 0) goto L_2149B0C;
            MEM32(this.nextBarNames + 0x18) = 0;
            MEM32(this.nextBarNames + 0x1C) = (MEM32(this.nextBarNames + 0x1C) + 1);
            if (MEM32(this.nextBarNames + 0x18) < 1) {
                x2 = MEM32(this.nextBarNames + 0x18);
                x20 = x0;
                x21 = &slot(methodof(System.Linq.Enumerable.ToHashSet<string>()));
                x22 = &slot(typeof(System.Func<BarName, bool>));
                goto L_21499B0;
            }
            System.Array.Clear(MEM64(this.nextBarNames + 0x10), 0, MEM32(this.nextBarNames + 0x18));
            x20 = x0;
            x21 = &slot(methodof(System.Linq.Enumerable.ToHashSet<string>()));
            x22 = &slot(typeof(System.Func<BarName, bool>));
            L_21499B0:
            t1 = Pixelfactor.IP.Engine.Bars.BarNamesController.GetNamesInUse(x0);
            t2 = System.Linq.Enumerable.ToHashSet<object>(t1);
            MEM64(x20 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x20 + 0x10), t2);
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_2149B0C;
            System.Func<BarName, bool>.ctor(x0, x20, methodof(Pixelfactor.IP.Engine.Bars.BarNamesController.<>c__DisplayClass6_0.<CacheNewNames>b__0()));
            t3 = System.Linq.Enumerable.Where<BarName>(this.allNames, x0);
            t4 = System.Linq.Enumerable.ToList<BarName>(t3);
            if (this.nextBarNames == 0) {
                x0 = t4;
                goto L_2149B0C;
            }
            x0 = t4;
            x20 = t4;
            x22 = &slot(methodof(System.Collections.Generic.List<BarName>.get_Item()));
            x23 = &slot(methodof(System.Collections.Generic.List<BarName>.Add()));
            x24 = &slot(methodof(System.Collections.Generic.List<BarName>.RemoveAt()));
            x8 = this.nextBarNames;
            L_2149A44:
            if (MEM32(x8 + 0x18) >= this.CacheCount) goto L_2149B10;
            if (x20 == 0) goto L_2149B0C;
            if (MEM32(x20 + 0x18) <= 0) goto L_2149B10;
            t5 = UnityEngine.Random.Range(0, MEM32(x20 + 0x18));
            t6 = System.Collections.Generic.List<BarName>.get_Item(x20, t5);
            if (this.nextBarNames == 0) {
                x0 = this.nextBarNames;
                goto L_2149B0C;
            }
            MEM32(this.nextBarNames + 0x1C) = (MEM32(this.nextBarNames + 0x1C) + 1);
            if (MEM64(this.nextBarNames + 0x10) == 0) {
                x0 = this.nextBarNames;
                goto L_2149B0C;
            }
            if (MEM64(this.nextBarNames + 0x18) >= MEM32(MEM64(this.nextBarNames + 0x10) + 0x18)) {
                x0 = this.nextBarNames;
                x10 = MEM64(x23);
                x2 = x1;
                x21 = t5;
                x8 = t6;
                goto L_2149AE0;
            }
            MEM32(this.nextBarNames + 0x18) = (MEM64(this.nextBarNames + 0x18) + 1);
            MEM64((MEM64(this.nextBarNames + 0x10) + MEM64(this.nextBarNames + 0x18)) + 0x20) = t6;
            MEM64(((MEM64(this.nextBarNames + 0x10) + MEM64(this.nextBarNames + 0x18)) + 0x20) + 0x8) = x1;
            IL2CPP_WRITE_BARRIER(((MEM64(this.nextBarNames + 0x10) + MEM64(this.nextBarNames + 0x18)) + 0x20), 0);
            x21 = t5;
            goto L_2149AF4;
            L_2149AE0:
            System.Collections.Generic.List<BarName>.AddWithResize(x0, x8);
            L_2149AF4:
            System.Collections.Generic.List<BarName>.RemoveAt(x20, x21);
            if (this.nextBarNames != 0) {
                x8 = this.nextBarNames;
                goto L_2149A44;
            }
            L_2149B0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2149B10:
            return;
        }

        // RVA: 0x2149B2C Offset: 0x2149B2C
        public List<string> GetNamesInUse()
        {
            if ((*(0x3B0BF2D) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<string>));
                goto L_2149BF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Sector>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<string>));
            *(0x3B0BF2D) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<string>));
            L_2149BF0:
            local_48 = 0;
            local_50 = 0;
            local_40 = 0;
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_2149E5C;
            System.Collections.Generic.List<object>.ctor(x0, 0x14);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2149C3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2149C3C:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_2149C5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_2149C5C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2149C70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_2149C70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2149E5C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8);
                goto L_2149E5C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8));
            local_40 = local_8;
            local_50 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Sector>.MoveNext()));
            x24 = &slot(methodof(System.Collections.Generic.HashSet<Unit>.GetEnumerator()));
            x25 = &slot(methodof(System.Collections.Generic.HashSet.Enumerator<Unit>.MoveNext()));
            x26 = &slot(methodof(System.Collections.Generic.List<string>.Add()));
            L_2149CD8:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x40));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2149DFC;
            }
            if (local_18 == 0) {
                x0 = local_18;
                goto L_2149E50;
            }
            t3 = Pixelfactor.IP.Engine.Sector.GetUnitsByType(local_18, 2);
            if (t3 == 0) {
                x0 = t3;
                goto L_2149CD8;
            }
            t4 = System.Collections.Generic.HashSet<object>.GetEnumerator(t3);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t4;
            L_2149D1C:
            t5 = System.Collections.Generic.HashSet.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_2149DA4;
            }
            if (local_18 == 0) {
                x0 = t5;
                goto L_2149DBC;
            }
            if (MEM64(local_18 + 0xE0) == 0) {
                x0 = t5;
                goto L_2149DC4;
            }
            if (MEM32(MEM64(local_18 + 0xE0) + 0x38) != 0x200) {
                x0 = t5;
                goto L_2149D1C;
            }
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x0 = t5;
                x1 = MEM64(local_18 + 0xE8);
                goto L_2149DCC;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x1 = MEM64(local_18 + 0xE8);
                x9 = MEM64(x26);
                goto L_2149D8C;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = MEM64(local_18 + 0xE8);
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), MEM64(local_18 + 0xE8));
            goto L_2149D1C;
            L_2149D8C:
            System.Collections.Generic.List<object>.AddWithResize(x19, x1);
            goto L_2149D1C;
            L_2149DA4:
            System.Collections.Generic.HashSet.Enumerator<object>.Dispose((sp + 0x20));
            if (0 == 0) {
                x20 = 0;
                goto L_2149CD8;
            }
            x20 = 0;
            goto L_2149E54;
            L_2149DBC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2149E50;
            L_2149DC4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2149E50;
            L_2149DCC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2149E50;
            L_2149DFC:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            L_2149E08:
            return x19;
            L_2149E50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2149E54:
            il2cpp_helper_0xAF5570(x20);
            L_2149E5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2149E80;
            L_2149E80:
            local_68 = x0;
            if (x1 != 1) goto L_2149EB4;
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (MEM64(t6) == 0) goto L_2149E08;
            il2cpp_helper_0xAF5570(MEM64(t6));
            L_2149EB4:
            x20 = 0;
            goto L_2149EC0;
            L_2149EC0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x40));
            if (x20 != 0) goto L_2149ED8;
            _Unwind_Resume(x0);
            L_2149ED8:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x2149EE4 Offset: 0x2149EE4
        public Nullable<BarName> PeekNextUniqueBarName()
        {
            if ((*(0x3B0BF2E) & 1) != 0) {
                x19 = x8;
                x20 = this;
                goto L_2149F2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<BarName>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<BarName>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<BarName>..ctor()));
            *(0x3B0BF2E) = 1;
            x19 = x8;
            L_2149F2C:
            if (this.nextBarNames == 0) {
                x0 = this.nextBarNames;
                goto L_2149FB0;
            }
            if (MEM32(this.nextBarNames + 0x18) != 0) {
                x0 = this.nextBarNames;
                goto L_2149F4C;
            }
            Pixelfactor.IP.Engine.Bars.BarNamesController.CacheNewNames(this);
            if (this.nextBarNames == 0) {
                x0 = this.nextBarNames;
                goto L_2149FB0;
            }
            x0 = this.nextBarNames;
            L_2149F4C:
            if (cond_LT) goto L_2149F9C;
            t1 = System.Collections.Generic.List<BarName>.get_Item(x0, (MEM32(x0 + 0x18) - 1));
            MEM64(x19 + 0x8) = 0;
            MEM64(x19 + 0x10) = 0;
            MEM64(x19) = 0;
            System.Nullable<BarName>.ctor(x19, t1); // tail call
            return x0;
            L_2149F9C:
            MEM64(x19) = 0;
            MEM64(x19 + 0x8) = 0;
            MEM64(x19 + 0x10) = 0;
            return x0;
            L_2149FB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2149FB4 Offset: 0x2149FB4
        public Nullable<BarName> GetAndRemoveUniqueBarName()
        {
            if ((*(0x3B0BF2F) & 1) != 0) {
                x19 = x8;
                x20 = this;
                goto L_214A00C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<BarName>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<BarName>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<BarName>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<BarName>..ctor()));
            *(0x3B0BF2F) = 1;
            x19 = x8;
            L_214A00C:
            if (this.nextBarNames == 0) {
                x0 = this.nextBarNames;
                goto L_214A0B8;
            }
            if (MEM32(this.nextBarNames + 0x18) != 0) {
                x0 = this.nextBarNames;
                goto L_214A02C;
            }
            Pixelfactor.IP.Engine.Bars.BarNamesController.CacheNewNames(this);
            if (this.nextBarNames == 0) {
                x0 = this.nextBarNames;
                goto L_214A0B8;
            }
            x0 = this.nextBarNames;
            L_214A02C:
            if (cond_LT) goto L_214A0A0;
            t1 = System.Collections.Generic.List<BarName>.get_Item(x0, (MEM32(x0 + 0x18) - 1));
            if (this.nextBarNames == 0) {
                x0 = this.nextBarNames;
                goto L_214A0B8;
            }
            System.Collections.Generic.List<BarName>.RemoveAt(this.nextBarNames, (MEM32(this.nextBarNames + 0x18) - 1));
            MEM64(x19) = 0;
            MEM64(x19 + 0x8) = 0;
            MEM64(x19 + 0x10) = 0;
            System.Nullable<BarName>.ctor(x19, t1); // tail call
            return x0;
            L_214A0A0:
            MEM64(x19) = 0;
            MEM64(x19 + 0x8) = 0;
            MEM64(x19 + 0x10) = 0;
            return x0;
            L_214A0B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214A0BC Offset: 0x214A0BC
        public void .ctor()
        {
            if ((*(0x3B0BF30) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<BarName>));
                goto L_214A100;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<BarName>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<BarName>));
            *(0x3B0BF30) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<BarName>));
            L_214A100:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_214A180;
            System.Collections.Generic.List<BarName>.ctor(x0, 10);
            this.nextBarNames = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_214A180;
            System.Collections.Generic.List<BarName>.ctor(x0, 0x1e);
            this.allNames = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            this.CacheCount = 0x14;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_214A180:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x214A184 Offset: 0x214A184
        private BarName <LoadNames>b__4_1(string e)
        {
            return Pixelfactor.IP.Engine.Bars.BarNamesController.ParseBarName(this, e); // tail call
        }
    }
}
