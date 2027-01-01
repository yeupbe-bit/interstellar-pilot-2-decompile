// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.OutlawNames
// TypeDefIndex: 1735
// ============================================================================
namespace Pixelfactor.IP.Engine.OutlawNames
{
    public class OutlawNamesController : MonoBehaviour
    {
        // ---- Fields ----
        public TextAsset AdjectivesFile; // 0x18
        public TextAsset GroupNamesFile; // 0x20
        public TextAsset NameListFile; // 0x28
        private List<GeneratedPirateName> nextNames; // 0x30
        public int CacheCount; // 0x38
        private PirateNameData pirateNameData; // 0x40

        // ---- Methods ----

        // RVA: 0x2067050 Offset: 0x2067050
        public void LoadNames()
        {
            t1 = Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.Load(this);
            this.pirateNameData = t1;
            IL2CPP_WRITE_BARRIER((this + 0x40), t1); // tail call
            return;
        }

        // RVA: 0x2067070 Offset: 0x2067070
        private PirateNameData Load()
        {
            if ((*(0x3B0B697) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c__DisplayClass7_0));
                goto L_2067140;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<string, PirateGroupName>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Select<string, PirateName>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Skip<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToArray<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<PirateGroupName>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<PirateName>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<string, PirateName>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<string, PirateGroupName>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameData));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c.<Load>b__7_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c__DisplayClass7_0.<Load>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c__DisplayClass7_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c));
            *(0x3B0B697) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c__DisplayClass7_0));
            L_2067140:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2067328;
            System.Object.ctor(x0);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameData));
            if (x0 == 0) goto L_2067328;
            Pixelfactor.IP.OutlawNamesGenerator.PirateNameData.ctor(x0);
            MEM32(x0 + 0x10) = 0;
            t1 = Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.LoadLines(x0, this.AdjectivesFile);
            t2 = System.Linq.Enumerable.ToArray<object>(t1);
            MEM64(x0 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t2);
            t3 = Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.LoadLines(x0, this.GroupNamesFile);
            t4 = System.Linq.Enumerable.Skip<object>(t3, 1);
            if (MEM32(typeof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c) + 0xE0) != 0) {
                x20 = x0;
                x21 = x0;
                x22 = t4;
                x25 = &slot(methodof(System.Linq.Enumerable.Skip<string>()));
                x26 = &slot(typeof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c));
                x8 = typeof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c);
                goto L_20671E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c));
            x20 = x0;
            x21 = x0;
            x22 = t4;
            x25 = &slot(methodof(System.Linq.Enumerable.Skip<string>()));
            x26 = &slot(typeof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c));
            x8 = typeof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c);
            L_20671E4:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x23 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_2067250;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x23 = &slot(typeof(System.Func<string, PirateGroupName>));
                goto L_206720C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x23 = &slot(typeof(System.Func<string, PirateGroupName>));
            x8 = MEM64(x26);
            L_206720C:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_2067328;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c.<Load>b__7_0()));
            MEM64(MEM64(MEM64(x26) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x26) + 0xB8) + 0x8), x0);
            x23 = x0;
            L_2067250:
            t5 = System.Linq.Enumerable.Select<object, object>(x22, x23);
            t6 = System.Linq.Enumerable.ToList<object>(t5);
            MEM64(x20 + 0x18) = t6;
            IL2CPP_WRITE_BARRIER((x20 + 0x18), t6);
            t7 = Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.LoadLines(x0, this.NameListFile);
            t8 = System.Linq.Enumerable.Skip<object>(t7, 1);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<string, PirateName>));
            if (x0 == 0) goto L_2067328;
            System.Func<object, object>.ctor(x0, x21, methodof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c__DisplayClass7_0.<Load>b__1()));
            t9 = System.Linq.Enumerable.Select<object, object>(t8, x0);
            t10 = System.Linq.Enumerable.ToList<object>(t9);
            MEM64(x20 + 0x20) = t10;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), t10);
            return x20;
            L_2067328:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2067468 Offset: 0x2067468
        public PirateNameData get_PirateNameData()
        {
            return this.pirateNameData;
        }

        // RVA: 0x2067334 Offset: 0x2067334
        private IEnumerable<string> LoadLines(TextAsset textAsset)
        {
            if ((*(0x3B0B698) & 1) != 0) {
                x19 = textAsset;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c));
                goto L_206739C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<string, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c.<LoadLines>b__10_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c));
            *(0x3B0B698) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c));
            L_206739C:
            t1 = Pixelfactor.IP.IO.IOHelper.ReadAndSplitTextLines(textAsset);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t1;
                x8 = MEM64(x22);
                goto L_20673C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t1;
            x8 = MEM64(x22);
            L_20673C4:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_2067430;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<string, bool>));
                goto L_20673EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<string, bool>));
            x8 = MEM64(x22);
            L_20673EC:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_2067464;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c.<LoadLines>b__10_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_2067430:
            System.Linq.Enumerable.Where<object>(x19, x20);
            return System.Linq.Enumerable.ToList<object>(x0); // tail call
            L_2067464:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2067470 Offset: 0x2067470
        public void CacheNewNames()
        {
            if ((*(0x3B0B699) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c__DisplayClass11_0));
                goto L_2067530;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToHashSet<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<GeneratedPirateName>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<GeneratedPirateName>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<GeneratedPirateName, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GeneratedPirateName>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GeneratedPirateName>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GeneratedPirateName>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GeneratedPirateName>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GeneratedPirateName>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c__DisplayClass11_0.<CacheNewNames>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c__DisplayClass11_0));
            *(0x3B0B699) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c__DisplayClass11_0));
            L_2067530:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2067708;
            System.Object.ctor(x0);
            if (this.nextNames == 0) goto L_2067708;
            MEM32(this.nextNames + 0x18) = 0;
            MEM32(this.nextNames + 0x1C) = (MEM32(this.nextNames + 0x1C) + 1);
            if (MEM32(this.nextNames + 0x18) < 1) {
                x2 = MEM32(this.nextNames + 0x18);
                x20 = x0;
                x21 = &slot(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator));
                x22 = &slot(methodof(System.Linq.Enumerable.ToHashSet<string>()));
                goto L_2067584;
            }
            System.Array.Clear(MEM64(this.nextNames + 0x10), 0, MEM32(this.nextNames + 0x18));
            x20 = x0;
            x21 = &slot(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator));
            x22 = &slot(methodof(System.Linq.Enumerable.ToHashSet<string>()));
            L_2067584:
            t1 = Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.GetNamesInUse(x0);
            t2 = System.Linq.Enumerable.ToHashSet<object>(t1);
            MEM64(x20 + 0x10) = t2;
            IL2CPP_WRITE_BARRIER((x20 + 0x10), t2);
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2067708;
            Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.ctor(x0);
            t3 = Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.Generate(x0, this.pirateNameData, this.CacheCount);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<GeneratedPirateName, bool>));
            if (x0 == 0) goto L_2067708;
            System.Func<object, bool>.ctor(x0, x20, methodof(Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.<>c__DisplayClass11_0.<CacheNewNames>b__0()));
            t4 = System.Linq.Enumerable.Where<object>(t3, x0);
            t5 = System.Linq.Enumerable.ToList<object>(t4);
            if (this.nextNames == 0) {
                x0 = t5;
                goto L_2067708;
            }
            x0 = t5;
            x20 = t5;
            x22 = &slot(methodof(System.Collections.Generic.List<GeneratedPirateName>.get_Item()));
            x23 = &slot(methodof(System.Collections.Generic.List<GeneratedPirateName>.Add()));
            x24 = &slot(methodof(System.Collections.Generic.List<GeneratedPirateName>.RemoveAt()));
            x8 = this.nextNames;
            L_2067650:
            if (MEM32(x8 + 0x18) >= this.CacheCount) goto L_206770C;
            if (x20 == 0) goto L_2067708;
            if (MEM32(x20 + 0x18) <= 0) goto L_206770C;
            t6 = UnityEngine.Random.Range(0, MEM32(x20 + 0x18));
            t7 = System.Collections.Generic.List<object>.get_Item(x20, t6);
            if (this.nextNames == 0) {
                x0 = t7;
                goto L_2067708;
            }
            MEM32(this.nextNames + 0x1C) = (MEM32(this.nextNames + 0x1C) + 1);
            if (MEM64(this.nextNames + 0x10) == 0) {
                x0 = t7;
                goto L_2067708;
            }
            if (MEM64(this.nextNames + 0x18) >= MEM32(MEM64(this.nextNames + 0x10) + 0x18)) {
                x1 = t7;
                x10 = MEM64(x23);
                x21 = t6;
                x8 = this.nextNames;
                goto L_20676DC;
            }
            MEM32(this.nextNames + 0x18) = (MEM64(this.nextNames + 0x18) + 1);
            MEM64((MEM64(this.nextNames + 0x10) + MEM64(this.nextNames + 0x18)) + 0x20) = t7;
            IL2CPP_WRITE_BARRIER(((MEM64(this.nextNames + 0x10) + MEM64(this.nextNames + 0x18)) + 0x20), t7);
            x21 = t6;
            goto L_20676F0;
            L_20676DC:
            System.Collections.Generic.List<object>.AddWithResize(x8, x1);
            L_20676F0:
            System.Collections.Generic.List<object>.RemoveAt(x20, x21);
            if (this.nextNames != 0) {
                x8 = this.nextNames;
                goto L_2067650;
            }
            L_2067708:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_206770C:
            return;
        }

        // RVA: 0x2067728 Offset: 0x2067728
        public List<string> GetNamesInUse()
        {
            if ((*(0x3B0B69A) & 1) != 0) {
                x19 = &slot(typeof(System.Collections.Generic.List<string>));
                goto L_20677B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<string>));
            *(0x3B0B69A) = 1;
            x19 = &slot(typeof(System.Collections.Generic.List<string>));
            L_20677B4:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            il2cpp_helper_0xB0EBB0(MEM64(x19));
            if (x0 == 0) goto L_2067940;
            System.Collections.Generic.List<object>.ctor(x0, 0x14);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20677F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20677F8:
            if (*(0x3B067FB) != 0) goto L_2067818;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2067818:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_206782C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_206782C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2067940;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_2067940;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x21 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x23 = &slot(methodof(System.Collections.Generic.List<string>.Add()));
            L_206787C:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_206790C;
            }
            if (x20 == 0) {
                x0 = t2;
                goto L_2067930;
            }
            if (MEM32(x20 + 0x1B4) != 0x800) {
                x0 = t2;
                goto L_206787C;
            }
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_IsFreelancer(x20);
            if ((t3 & 1) != 0) {
                x0 = t3;
                goto L_206787C;
            }
            MEM32(x19 + 0x1C) = (MEM32(x19 + 0x1C) + 1);
            if (MEM64(x19 + 0x10) == 0) {
                x0 = t3;
                x1 = MEM64(x20 + 0x1C0);
                goto L_2067938;
            }
            if (MEM64(x19 + 0x18) >= MEM32(MEM64(x19 + 0x10) + 0x18)) {
                x1 = MEM64(x20 + 0x1C0);
                x9 = MEM64(x23);
                goto L_20678F4;
            }
            MEM32(x19 + 0x18) = (MEM64(x19 + 0x18) + 1);
            MEM64((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20) = MEM64(x20 + 0x1C0);
            IL2CPP_WRITE_BARRIER(((MEM64(x19 + 0x10) + MEM64(x19 + 0x18)) + 0x20), MEM64(x20 + 0x1C0));
            goto L_206787C;
            L_20678F4:
            System.Collections.Generic.List<object>.AddWithResize(x19, x1);
            goto L_206787C;
            L_206790C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_2067918:
            return x19;
            L_2067930:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2067938:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x22 = x21;
            L_2067940:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_2067958;
            L_2067958:
            if (x1 != 1) {
                x20 = x0;
                goto L_206798C;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t4) == 0) goto L_2067918;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x20 = x0;
            L_206798C:
            x21 = 0;
            goto L_2067998;
            L_2067998:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_20679B0;
            _Unwind_Resume(x20);
            L_20679B0:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x20679BC Offset: 0x20679BC
        public GeneratedPirateName PeekNextUniqueName()
        {
            if ((*(0x3B0B69B) & 1) != 0) {
                x19 = this;
                goto L_20679F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GeneratedPirateName>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GeneratedPirateName>.get_Item()));
            *(0x3B0B69B) = 1;
            L_20679F4:
            if (this.nextNames == 0) {
                x0 = this.nextNames;
                goto L_2067A48;
            }
            if (MEM32(this.nextNames + 0x18) != 0) {
                x0 = this.nextNames;
                goto L_2067A14;
            }
            Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.CacheNewNames(this);
            if (this.nextNames == 0) {
                x0 = this.nextNames;
                goto L_2067A48;
            }
            x0 = this.nextNames;
            L_2067A14:
            if (cond_LT) goto L_2067A38;
            return System.Collections.Generic.List<object>.get_Item(x0, (MEM32(x0 + 0x18) - 1)); // tail call
            L_2067A38:
            return 0;
            L_2067A48:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2067A4C Offset: 0x2067A4C
        public GeneratedPirateName GetAndRemoveUniqueName()
        {
            if ((*(0x3B0B69C) & 1) != 0) {
                x19 = this;
                goto L_2067A90;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GeneratedPirateName>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GeneratedPirateName>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GeneratedPirateName>.get_Item()));
            *(0x3B0B69C) = 1;
            L_2067A90:
            if (this.nextNames == 0) {
                x0 = this.nextNames;
                goto L_2067B0C;
            }
            if (MEM32(this.nextNames + 0x18) != 0) {
                x0 = this.nextNames;
                goto L_2067AB0;
            }
            Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.CacheNewNames(this);
            if (this.nextNames == 0) {
                x0 = this.nextNames;
                goto L_2067B0C;
            }
            x0 = this.nextNames;
            L_2067AB0:
            if (cond_LT) goto L_2067AF8;
            t1 = System.Collections.Generic.List<object>.get_Item(x0, (MEM32(x0 + 0x18) - 1));
            if (this.nextNames == 0) {
                x0 = t1;
                goto L_2067B0C;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.nextNames, (MEM32(this.nextNames + 0x18) - 1));
            x19 = t1;
            goto L_2067AFC;
            L_2067AF8:
            x19 = 0;
            L_2067AFC:
            return x19;
            L_2067B0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2067B10 Offset: 0x2067B10
        public void .ctor()
        {
            if ((*(0x3B0B69D) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<GeneratedPirateName>));
                goto L_2067B50;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<GeneratedPirateName>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<GeneratedPirateName>));
            *(0x3B0B69D) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<GeneratedPirateName>));
            L_2067B50:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2067BA0;
            System.Collections.Generic.List<object>.ctor(x0, 10);
            this.nextNames = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            this.CacheCount = 0x14;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_2067BA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
