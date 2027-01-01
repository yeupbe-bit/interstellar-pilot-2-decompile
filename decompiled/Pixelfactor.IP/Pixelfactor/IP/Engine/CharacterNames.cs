// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1248
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class CharacterNames : MonoBehaviour
    {
        // ---- Fields ----
        private List<CharacterNames.CharacterFirstName> firstNames; // 0x18
        private List<CharacterNames.CharacterLastName> lastNames; // 0x20
        private Dictionary<CountryOrigin, Dictionary<bool, List<int>>> firstNamesByCountryAndGender; // 0x28
        private Dictionary<CountryOrigin, List<int>> lastNamesByCountry; // 0x30
        public TextAsset FirstNamesFile; // 0x38
        public TextAsset LastNamesFile; // 0x40
        private List<CharacterNames.CountryOfOriginWeighting> countryOrigins; // 0x48
        private bool hasInit; // 0x50

        // ---- Methods ----

        // RVA: 0x1F696DC Offset: 0x1F696DC
        public void Init()
        {
            if ((*(0x3B0AEAA) & 1) != 0) {
                x19 = this;
                goto L_1F69718;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CharacterNames.CountryOfOriginWeighting));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CharacterNames.CountryOfOriginWeighting>.Add()));
            *(0x3B0AEAA) = 1;
            L_1F69718:
            if (this.hasInit != 0) goto L_1F69980;
            Pixelfactor.IP.Engine.CharacterNames.ReadFirstNames(this, this.FirstNamesFile, this.firstNames);
            Pixelfactor.IP.Engine.CharacterNames.ReadLastNames(this, this.LastNamesFile, this.lastNames);
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.CharacterNames.CountryOfOriginWeighting));
            if (x0 == 0) goto L_1F69990;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = 0x4000;
            if (this.countryOrigins == 0) goto L_1F69990;
            MEM32(this.countryOrigins + 0x1C) = (MEM32(this.countryOrigins + 0x1C) + 1);
            if (MEM64(this.countryOrigins + 0x10) == 0) goto L_1F69990;
            if (MEM64(this.countryOrigins + 0x18) >= MEM32(MEM64(this.countryOrigins + 0x10) + 0x18)) {
                x20 = this.countryOrigins;
                x21 = x0;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.CharacterNames.CountryOfOriginWeighting));
                x23 = &slot(methodof(System.Collections.Generic.List<CharacterNames.CountryOfOriginWeighting>.Add()));
                x9 = methodof(System.Collections.Generic.List<CharacterNames.CountryOfOriginWeighting>.Add());
                goto L_1F697C0;
            }
            MEM32(this.countryOrigins + 0x18) = (MEM64(this.countryOrigins + 0x18) + 1);
            MEM64((MEM64(this.countryOrigins + 0x10) + MEM64(this.countryOrigins + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(this.countryOrigins + 0x10) + MEM64(this.countryOrigins + 0x18)) + 0x20), x0);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.CharacterNames.CountryOfOriginWeighting));
            x23 = &slot(methodof(System.Collections.Generic.List<CharacterNames.CountryOfOriginWeighting>.Add()));
            goto L_1F697D8;
            L_1F697C0:
            System.Collections.Generic.List<object>.AddWithResize(x20, x21);
            L_1F697D8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F69990;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = 0x4000;
            if (this.countryOrigins == 0) goto L_1F69990;
            MEM32(this.countryOrigins + 0x1C) = (MEM32(this.countryOrigins + 0x1C) + 1);
            if (MEM64(this.countryOrigins + 0x10) == 0) goto L_1F69990;
            if (MEM64(this.countryOrigins + 0x18) >= MEM32(MEM64(this.countryOrigins + 0x10) + 0x18)) {
                x20 = this.countryOrigins;
                x21 = x0;
                x9 = MEM64(x23);
                goto L_1F69848;
            }
            MEM32(this.countryOrigins + 0x18) = (MEM64(this.countryOrigins + 0x18) + 1);
            MEM64((MEM64(this.countryOrigins + 0x10) + MEM64(this.countryOrigins + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(this.countryOrigins + 0x10) + MEM64(this.countryOrigins + 0x18)) + 0x20), x0);
            goto L_1F69860;
            L_1F69848:
            System.Collections.Generic.List<object>.AddWithResize(x20, x21);
            L_1F69860:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F69990;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = 0x4000;
            if (this.countryOrigins == 0) goto L_1F69990;
            MEM32(this.countryOrigins + 0x1C) = (MEM32(this.countryOrigins + 0x1C) + 1);
            if (MEM64(this.countryOrigins + 0x10) == 0) goto L_1F69990;
            if (MEM64(this.countryOrigins + 0x18) >= MEM32(MEM64(this.countryOrigins + 0x10) + 0x18)) {
                x20 = this.countryOrigins;
                x21 = x0;
                x9 = MEM64(x23);
                goto L_1F698D0;
            }
            MEM32(this.countryOrigins + 0x18) = (MEM64(this.countryOrigins + 0x18) + 1);
            MEM64((MEM64(this.countryOrigins + 0x10) + MEM64(this.countryOrigins + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(this.countryOrigins + 0x10) + MEM64(this.countryOrigins + 0x18)) + 0x20), x0);
            goto L_1F698E8;
            L_1F698D0:
            System.Collections.Generic.List<object>.AddWithResize(x20, x21);
            L_1F698E8:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1F69990;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = 0x4000;
            if (this.countryOrigins == 0) goto L_1F69990;
            MEM32(this.countryOrigins + 0x1C) = (MEM32(this.countryOrigins + 0x1C) + 1);
            if (MEM64(this.countryOrigins + 0x10) == 0) goto L_1F69990;
            if (MEM64(this.countryOrigins + 0x18) >= MEM32(MEM64(this.countryOrigins + 0x10) + 0x18)) {
                x20 = this.countryOrigins;
                x21 = x0;
                x9 = MEM64(x23);
                goto L_1F69958;
            }
            MEM32(this.countryOrigins + 0x18) = (MEM64(this.countryOrigins + 0x18) + 1);
            MEM64((MEM64(this.countryOrigins + 0x10) + MEM64(this.countryOrigins + 0x18)) + 0x20) = x0;
            IL2CPP_WRITE_BARRIER(((MEM64(this.countryOrigins + 0x10) + MEM64(this.countryOrigins + 0x18)) + 0x20), x0);
            goto L_1F69970;
            L_1F69958:
            System.Collections.Generic.List<object>.AddWithResize(x20, x21);
            L_1F69970:
            Pixelfactor.IP.Engine.CharacterNames.CompileNamesAndRandomize(this);
            this.hasInit = 1;
            L_1F69980:
            return;
            L_1F69990:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F69D8C Offset: 0x1F69D8C
        private void CompileNamesAndRandomize()
        {
            if ((*(0x3B0AEAB) & 1) != 0) {
                x19 = this;
                goto L_1F69EB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(bool[]));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<bool, List<int>>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CountryOrigin, Dictionary<bool, List<int>>>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CountryOrigin, List<int>>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<bool, List<int>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CountryOrigin, Dictionary<bool, List<int>>>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CountryOrigin, List<int>>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<bool, List<int>>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<bool, List<int>>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CharacterNames.CountryOfOriginWeighting>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CharacterNames.CountryOfOriginWeighting>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<CharacterNames.CountryOfOriginWeighting>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CharacterNames.CountryOfOriginWeighting>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CharacterNames.CharacterLastName>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CharacterNames.CharacterFirstName>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CharacterNames.CharacterLastName>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CharacterNames.CharacterFirstName>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<int>));
            *(0x3B0AEAB) = 1;
            L_1F69EB0:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (this.countryOrigins == 0) {
                x0 = this.countryOrigins;
                goto L_1F6A220;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(this.countryOrigins);
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x24 = &slot(methodof(System.Collections.Generic.List<int>..ctor()));
            x25 = &slot(methodof(System.Collections.Generic.Dictionary<bool, List<int>>.Add()));
            x27 = &slot(typeof(System.Collections.Generic.List<int>));
            L_1F69EFC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F6A078;
            }
            if (x29 == 0) {
                x0 = t2;
                goto L_1F6A254;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<bool, List<int>>));
            if (x0 == 0) goto L_1F6A258;
            System.Collections.Generic.Dictionary<bool, object>.ctor(x0, 0x64);
            if (this.firstNamesByCountryAndGender == 0) goto L_1F6A25C;
            System.Collections.Generic.Dictionary<Int32Enum, object>.Add(this.firstNamesByCountryAndGender, local_b10, x0);
            il2cpp_helper_0xB0E9F0(typeof(bool[]));
            if (x0 == 0) goto L_1F6A260;
            if (MEM64(x0 + 0x18) == 0) goto L_1F6A264;
            MEM8(x0 + 0x20) = 1;
            if (MEM64(x0 + 0x18) < 1) goto L_1F6A02C;
            x20 = x0;
            x23 = (x0 + 0x20);
            x28 = 0;
            x8 = (MEM64(x0 + 0x18) & 0xffffffff);
            L_1F69FB4:
            if (x28 >= x8) goto L_1F6A244;
            if (this.firstNamesByCountryAndGender == 0) {
                x0 = this.firstNamesByCountryAndGender;
                goto L_1F6A248;
            }
            t3 = System.Collections.Generic.Dictionary<Int32Enum, object>.get_Item(this.firstNamesByCountryAndGender, local_b10);
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1F6A24C;
            System.Collections.Generic.List<int>.ctor(x0, 0x32);
            if (t3 == 0) goto L_1F6A250;
            System.Collections.Generic.Dictionary<bool, object>.Add(t3, (MEM8(x23[x28]) != 0 ? 1 : 0), x0);
            if ((x28 + 1) < MEM32(x20 + 0x18)) {
                x28 = (x28 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1F69FB4;
            }
            L_1F6A02C:
            il2cpp_helper_0xB0EBB0(MEM64(x27));
            if (x0 == 0) goto L_1F6A268;
            System.Collections.Generic.List<int>.ctor(x0, 0x64);
            if (this.lastNamesByCountry == 0) goto L_1F6A26C;
            System.Collections.Generic.Dictionary<Int32Enum, object>.Add(this.lastNamesByCountry, local_b10, x0);
            goto L_1F69EFC;
            L_1F6A078:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            x23 = &slot(methodof(System.Collections.Generic.List<int>.Add()));
            x24 = &slot(methodof(System.Collections.Generic.List<CharacterNames.CharacterLastName>.get_Item()));
            x25 = &slot(methodof(System.Collections.Generic.Dictionary<CountryOrigin, List<int>>.get_Item()));
            x26 = &slot(methodof(System.Collections.Generic.List<CharacterNames.CharacterFirstName>.get_Item()));
            x27 = &slot(methodof(System.Collections.Generic.Dictionary<bool, List<int>>.get_Item()));
            L_1F6A0B4:
            if (this.firstNames == 0) {
                x0 = this.firstNames;
                goto L_1F6A220;
            }
            x0 = this.firstNames;
            x20 = 0;
            L_1F6A0C0:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F6A184;
            System.Collections.Generic.List<CharacterNames.CharacterFirstName>.get_Item(x0, x20);
            if (this.firstNames == 0) {
                x0 = this.firstNames;
                goto L_1F6A220;
            }
            t4 = System.Collections.Generic.List<CharacterNames.CharacterFirstName>.get_Item(this.firstNames, x20);
            if (this.firstNamesByCountryAndGender == 0) {
                x0 = t4;
                goto L_1F6A220;
            }
            t5 = System.Collections.Generic.Dictionary<Int32Enum, object>.get_Item(this.firstNamesByCountryAndGender, (x1 >> 32));
            if (t5 == 0) {
                x0 = t5;
                goto L_1F6A220;
            }
            t6 = System.Collections.Generic.Dictionary<bool, object>.get_Item(t5, (x1 & 1));
            if (t6 == 0) {
                x0 = t6;
                goto L_1F6A220;
            }
            MEM32(t6 + 0x1C) = (MEM32(t6 + 0x1C) + 1);
            if (MEM64(t6 + 0x10) == 0) {
                x0 = t6;
                goto L_1F6A220;
            }
            if (MEM64(t6 + 0x18) >= MEM32(MEM64(t6 + 0x10) + 0x18)) {
                x0 = t6;
                x9 = MEM64(x23);
                goto L_1F6A160;
            }
            MEM32(t6 + 0x18) = (MEM64(t6 + 0x18) + 1);
            MEM32((MEM64(t6 + 0x10) + MEM64(t6 + 0x18)) + 0x20) = x20;
            goto L_1F6A174;
            L_1F6A160:
            System.Collections.Generic.List<int>.AddWithResize(x0, x20);
            L_1F6A174:
            if (this.firstNames != 0) {
                x0 = this.firstNames;
                x20 = (x20 + 1);
                goto L_1F6A0C0;
            }
            x0 = this.firstNames;
            goto L_1F6A220;
            L_1F6A184:
            if (this.lastNames == 0) {
                x0 = this.lastNames;
                goto L_1F6A220;
            }
            x0 = this.lastNames;
            x20 = 0;
            L_1F6A190:
            if (x20 >= MEM32(x0 + 0x18)) goto L_1F6A224;
            t7 = System.Collections.Generic.List<CharacterNames.CharacterLastName>.get_Item(x0, x20);
            if (this.lastNamesByCountry == 0) {
                x0 = t7;
                goto L_1F6A220;
            }
            t8 = System.Collections.Generic.Dictionary<Int32Enum, object>.get_Item(this.lastNamesByCountry, (x1 >> 32));
            if (t8 == 0) {
                x0 = t8;
                goto L_1F6A220;
            }
            MEM32(t8 + 0x1C) = (MEM32(t8 + 0x1C) + 1);
            if (MEM64(t8 + 0x10) == 0) {
                x0 = t8;
                goto L_1F6A220;
            }
            if (MEM64(t8 + 0x18) >= MEM32(MEM64(t8 + 0x10) + 0x18)) {
                x0 = t8;
                x9 = MEM64(x23);
                goto L_1F6A200;
            }
            MEM32(t8 + 0x18) = (MEM64(t8 + 0x18) + 1);
            MEM32((MEM64(t8 + 0x10) + MEM64(t8 + 0x18)) + 0x20) = x20;
            goto L_1F6A214;
            L_1F6A200:
            System.Collections.Generic.List<int>.AddWithResize(x0, x20);
            L_1F6A214:
            if (this.lastNames != 0) {
                x0 = this.lastNames;
                x20 = (x20 + 1);
                goto L_1F6A190;
            }
            x0 = this.lastNames;
            L_1F6A220:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6A224:
            return;
            L_1F6A244:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F6A248:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6A24C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6A250:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6A254:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6A258:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6A25C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6A260:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6A264:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F6A268:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F6A26C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F6A2A0;
            L_1F6A2A0:
            if (x1 != 1) goto L_1F6A2FC;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t9) == 0) {
                x23 = &slot(methodof(System.Collections.Generic.List<int>.Add()));
                x24 = &slot(methodof(System.Collections.Generic.List<CharacterNames.CharacterLastName>.get_Item()));
                x25 = &slot(methodof(System.Collections.Generic.Dictionary<CountryOrigin, List<int>>.get_Item()));
                x26 = &slot(methodof(System.Collections.Generic.List<CharacterNames.CharacterFirstName>.get_Item()));
                x27 = &slot(methodof(System.Collections.Generic.Dictionary<bool, List<int>>.get_Item()));
                goto L_1F6A0B4;
            }
            il2cpp_helper_0xAF5570(MEM64(t9));
            L_1F6A2FC:
            x19 = x0;
            x20 = 0;
            goto L_1F6A30C;
            L_1F6A30C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x20 != 0) goto L_1F6A32C;
            _Unwind_Resume(x19);
            L_1F6A32C:
            il2cpp_helper_0xAF5570(x20);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1F6A338 Offset: 0x1F6A338
        public bool TryGenerateName(bool isMale, out int firstNameIndex, out int lastNameIndex)
        {
            if ((*(0x3B0AEAC) & 1) != 0) {
                x19 = firstNameIndex;
                x20 = lastNameIndex;
                x21 = this;
                x22 = isMale;
                x23 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<CharacterNames.CountryOfOriginWeighting>()));
                x3 = lastNameIndex;
                goto L_1F6A380;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<CharacterNames.CountryOfOriginWeighting>()));
            *(0x3B0AEAC) = 1;
            x23 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<CharacterNames.CountryOfOriginWeighting>()));
            L_1F6A380:
            t1 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<object>(this.countryOrigins, -1);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F6A3E0;
            }
            t2 = Pixelfactor.IP.Engine.CharacterNames.GetFirstNameIndex(this, MEM32(t1 + 0x10), (isMale & 1));
            MEM32(firstNameIndex) = t2;
            t3 = Pixelfactor.IP.Engine.CharacterNames.GetLastNameIndex(this, MEM32(t1 + 0x10));
            MEM32(lastNameIndex) = t3;
            return ((-(t3 | MEM32(firstNameIndex))) >> 31);
            L_1F6A3E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6A654 Offset: 0x1F6A654
        public void GenerateName(Person person)
        {
            if ((*(0x3B0AEAD) & 1) != 0) {
                x0 = this;
                x1 = person;
                x19 = person;
                x20 = this;
                goto L_1F6A694;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT("Person {0} already has a name. Name will be overwritten" /* string literal */);
            *(0x3B0AEAD) = 1;
            L_1F6A694:
            local_8 = 0;
            if (person == 0) goto L_1F6A740;
            if (MEM8(person + 0xB0) == 0) goto L_1F6A6EC;
            t1 = System.String.Format("Person {0} already has a name. Name will be overwritten" /* string literal */, person);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x21 = t1;
                goto L_1F6A6DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x21 = t1;
            L_1F6A6DC:
            UnityEngine.Debug.LogWarning(x21, this);
            L_1F6A6EC:
            local_8 = -1;
            local_c = -1;
            t2 = Pixelfactor.IP.Engine.CharacterNames.TryGenerateName(this, MEM8(person + 0x91), (sp + 12), (sp + 8));
            if ((t2 & 1) == 0) goto L_1F6A730;
            MEM32(person + 0xB4) = -1;
            MEM8(person + 0xB0) = 1;
            MEM32(person + 0xB8) = -1;
            Pixelfactor.IP.Engine.Person.RefreshName(person);
            L_1F6A730:
            return;
            L_1F6A740:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6A3E4 Offset: 0x1F6A3E4
        private int GetFirstNameIndex(CountryOrigin countryOrigin, bool male)
        {
            if ((*(0x3B0AEAE) & 1) != 0) {
                x0 = this;
                x1 = countryOrigin;
                x19 = male;
                x2 = male;
                x20 = this;
                x21 = countryOrigin;
                goto L_1F6A460;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CountryOrigin, Dictionary<bool, List<int>>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<bool, List<int>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CharacterNames.CharacterFirstName>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CharacterNames.CharacterFirstName>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.get_Item()));
            *(0x3B0AEAE) = 1;
            L_1F6A460:
            local_0 = 0;
            local_8 = 0;
            if (this.firstNames == 0) goto L_1F6A578;
            if (MEM32(this.firstNames + 0x18) < 1) goto L_1F6A558;
            local_0 = 0;
            local_8 = 0;
            if (this.firstNamesByCountryAndGender == 0) {
                x0 = this.firstNamesByCountryAndGender;
                goto L_1F6A578;
            }
            t1 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(this.firstNamesByCountryAndGender, countryOrigin, sp);
            if ((t1 & 1) == 0) goto L_1F6A558;
            if (0 == 0) {
                x0 = 0;
                goto L_1F6A578;
            }
            t2 = System.Collections.Generic.Dictionary<bool, object>.TryGetValue(0, (male & 1), (sp + 8));
            if ((t2 & 1) == 0) goto L_1F6A558;
            if (0 == 0) {
                x0 = t2;
                goto L_1F6A578;
            }
            if (*(0x18) < 1) goto L_1F6A558;
            t3 = UnityEngine.Random.Range(0, *(0x18));
            x0 = t3;
            x21 = t3;
            x22 = t3;
            x24 = &slot(methodof(System.Collections.Generic.List<int>.get_Item()));
            x25 = &slot(methodof(System.Collections.Generic.List<CharacterNames.CharacterFirstName>.get_Item()));
            x8 = 0;
            L_1F6A500:
            if (x8 == 0) goto L_1F6A578;
            t4 = System.Collections.Generic.List<int>.get_Item(x8, x22);
            if (this.firstNames == 0) {
                x0 = t4;
                goto L_1F6A578;
            }
            t5 = System.Collections.Generic.List<CharacterNames.CharacterFirstName>.get_Item(this.firstNames, t4);
            if (((x1 ^ male) & 1) == 0) {
                x23 = t4;
                goto L_1F6A55C;
            }
            if (0 == 0) {
                x0 = t5;
                goto L_1F6A578;
            }
            if (((x22 + 1) < *(0x18) ? (x22 + 1) : 0) != x21) {
                x0 = t5;
                x22 = ((x22 + 1) < *(0x18) ? (x22 + 1) : 0);
                x8 = 0;
                goto L_1F6A500;
            }
            L_1F6A558:
            x23 = -1;
            L_1F6A55C:
            return x23;
            L_1F6A578:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6A57C Offset: 0x1F6A57C
        private int GetLastNameIndex(CountryOrigin countryOrigin)
        {
            if ((*(0x3B0AEAF) & 1) != 0) {
                x0 = this;
                x1 = countryOrigin;
                x19 = countryOrigin;
                x20 = this;
                goto L_1F6A5D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<int>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CountryOrigin, List<int>>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CharacterNames.CharacterFirstName>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<int>.get_Count()));
            *(0x3B0AEAF) = 1;
            L_1F6A5D4:
            local_8 = 0;
            if (this.firstNames == 0) goto L_1F6A650;
            if (MEM32(this.firstNames + 0x18) < 1) goto L_1F6A63C;
            local_8 = 0;
            if (this.lastNamesByCountry == 0) {
                x0 = this.lastNamesByCountry;
                goto L_1F6A650;
            }
            t1 = System.Collections.Generic.Dictionary<Int32Enum, object>.TryGetValue(this.lastNamesByCountry, countryOrigin, (sp + 8));
            if ((t1 & 1) == 0) goto L_1F6A63C;
            if (0 == 0) {
                x0 = 0;
                goto L_1F6A650;
            }
            if (*(0x18) < 1) goto L_1F6A63C;
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<int>(0);
            x0 = t2;
            goto L_1F6A640;
            L_1F6A63C:
            x0 = -1;
            L_1F6A640:
            return x0;
            L_1F6A650:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6A744 Offset: 0x1F6A744
        public string GetName(int firstNameIndex, int lastNameIndex)
        {
            if ((*(0x3B0AEB0) & 1) != 0) {
                x1 = firstNameIndex;
                x19 = lastNameIndex;
                x2 = lastNameIndex;
                x20 = this;
                x21 = firstNameIndex;
                x8 = *(0x3B0AEB0);
                goto L_1F6A7AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CharacterNames.CharacterLastName>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CharacterNames.CharacterFirstName>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CharacterNames.CharacterLastName>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CharacterNames.CharacterFirstName>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            *(0x3B0AEB0) = 1;
            x8 = 1;
            L_1F6A7AC:
            if ((((firstNameIndex | lastNameIndex) >> 31) & 1) != 0) goto L_1F6A83C;
            if (this.firstNames == 0) {
                x0 = this.firstNames;
                goto L_1F6A850;
            }
            if (MEM32(this.firstNames + 0x18) <= firstNameIndex) goto L_1F6A83C;
            if (this.lastNames == 0) {
                x0 = this.firstNames;
                goto L_1F6A850;
            }
            if (MEM32(this.lastNames + 0x18) <= lastNameIndex) goto L_1F6A83C;
            t1 = System.Collections.Generic.List<CharacterNames.CharacterFirstName>.get_Item(this.firstNames, firstNameIndex);
            if (this.lastNames == 0) {
                x0 = t1;
                goto L_1F6A850;
            }
            t2 = System.Collections.Generic.List<CharacterNames.CharacterLastName>.get_Item(this.lastNames, lastNameIndex);
            return System.String.Concat(t1, " " /* string literal */, t2); // tail call
            L_1F6A83C:
            return 0;
            L_1F6A850:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6A854 Offset: 0x1F6A854
        private CountryOrigin GetCountryOfOriginFromText(string text)
        {
            if ((*(0x3B0AEB1) & 1) != 0) {
                x19 = text;
                x21 = &slot("ENG" /* string literal */);
                goto L_1F6A8AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT("ITA" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("GER" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ESP" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("ENG" /* string literal */);
            *(0x3B0AEB1) = 1;
            x21 = &slot("ENG" /* string literal */);
            L_1F6A8AC:
            t1 = System.String.op_Equality(text, MEM64(x21));
            if ((t1 & 1) == 0) goto L_1F6A8C8;
            x0 = 1;
            goto L_1F6A934;
            L_1F6A8C8:
            t2 = System.String.op_Equality(text, "ITA" /* string literal */);
            if ((t2 & 1) == 0) goto L_1F6A8EC;
            x0 = 2;
            goto L_1F6A934;
            L_1F6A8EC:
            t3 = System.String.op_Equality(text, "ESP" /* string literal */);
            if ((t3 & 1) == 0) goto L_1F6A910;
            x0 = 3;
            goto L_1F6A934;
            L_1F6A910:
            t4 = System.String.op_Equality(text, "GER" /* string literal */);
            x0 = ((t4 & 1) != 0 ? 4 : 0);
            L_1F6A934:
            return x0;
        }

        // RVA: 0x1F69994 Offset: 0x1F69994
        private void ReadFirstNames(TextAsset t, List<CharacterNames.CharacterFirstName> names)
        {
            if ((*(0x3B0AEB2) & 1) != 0) {
                x19 = names;
                x2 = names;
                x20 = t;
                goto L_1F699F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CharacterNames.CharacterFirstName>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT("Found unknown country of origin in names: " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("F" /* string literal */);
            *(0x3B0AEB2) = 1;
            L_1F699F8:
            local_0 = 0;
            local_8 = 0;
            t1 = Pixelfactor.IP.IO.IOHelper.ReadAndSplitTextLines(t);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F69BA0;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_1F69B84;
            x0 = t1;
            x20 = t1;
            x23 = 0;
            x24 = &slot("Found unknown country of origin in names: " /* string literal */);
            x25 = &slot(typeof(UnityEngine.Debug));
            x26 = &slot("F" /* string literal */);
            x27 = &slot(methodof(System.Collections.Generic.List<CharacterNames.CharacterFirstName>.Add()));
            x8 = MEM32(t1 + 0x18);
            L_1F69A40:
            if (x23 >= x8) goto L_1F69BA4;
            if (MEM64((x20 + x23) + 0x20) == 0) {
                x0 = MEM64((x20 + x23) + 0x20);
                goto L_1F69BA0;
            }
            t2 = System.String.Split(MEM64((x20 + x23) + 0x20), 0x2c, 0);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F69BA0;
            }
            if (MEM32(t2 + 0x18) <= 1) {
                x0 = t2;
                goto L_1F69BA4;
            }
            t3 = Pixelfactor.IP.Engine.CharacterNames.GetCountryOfOriginFromText(t2, MEM64(t2 + 0x28));
            if (t3 == 0) {
                x0 = t3;
                x21 = t2;
                goto L_1F69B1C;
            }
            local_0 = 0;
            local_8 = 0;
            if (MEM32(t2 + 0x18) == 0) {
                x0 = t3;
                goto L_1F69BA4;
            }
            local_0 = MEM64(t2 + 0x20);
            IL2CPP_WRITE_BARRIER(sp, MEM64(t2 + 0x20));
            local_c = t3;
            if (MEM32(t2 + 0x18) <= 2) goto L_1F69BA4;
            t4 = System.String.op_Inequality(MEM64(t2 + 0x30), MEM64(x26));
            local_8 = (t4 & 1);
            if (names == 0) {
                x0 = t4;
                goto L_1F69BA0;
            }
            MEM32(names + 0x1C) = (MEM32(names + 0x1C) + 1);
            if (MEM64(names + 0x10) == 0) {
                x0 = t4;
                x1 = MEM64(t2 + 0x20);
                x2 = (t4 & 1);
                goto L_1F69BA0;
            }
            if (MEM64(names + 0x18) >= MEM32(MEM64(names + 0x10) + 0x18)) {
                x1 = MEM64(t2 + 0x20);
                x2 = (t4 & 1);
                x9 = MEM64(x27);
                goto L_1F69B60;
            }
            MEM32(names + 0x18) = (MEM64(names + 0x18) + 1);
            MEM64((MEM64(names + 0x10) + MEM64(names + 0x18)) + 0x20) = MEM64(t2 + 0x20);
            MEM64(((MEM64(names + 0x10) + MEM64(names + 0x18)) + 0x20) + 0x8) = (t4 & 1);
            IL2CPP_WRITE_BARRIER(((MEM64(names + 0x10) + MEM64(names + 0x18)) + 0x20), 0);
            goto L_1F69B74;
            L_1F69B1C:
            if (MEM32(x21 + 0x18) <= 1) goto L_1F69BA4;
            t5 = System.String.Concat(MEM64(x24), MEM64(x21 + 0x28));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t5;
                goto L_1F69B50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t5;
            L_1F69B50:
            UnityEngine.Debug.LogError(x21);
            goto L_1F69B74;
            L_1F69B60:
            System.Collections.Generic.List<CharacterNames.CharacterFirstName>.AddWithResize(names, x1);
            L_1F69B74:
            if ((x23 + 1) < MEM32(x20 + 0x18)) {
                x23 = (x23 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1F69A40;
            }
            L_1F69B84:
            return;
            L_1F69BA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F69BA4:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F69BA8 Offset: 0x1F69BA8
        private void ReadLastNames(TextAsset t, List<CharacterNames.CharacterLastName> names)
        {
            if ((*(0x3B0AEB3) & 1) != 0) {
                x19 = names;
                x2 = names;
                x20 = t;
                goto L_1F69C00;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CharacterNames.CharacterLastName>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT("Found unknown country of origin in names: " /* string literal */);
            *(0x3B0AEB3) = 1;
            L_1F69C00:
            local_0 = 0;
            local_8 = 0;
            t1 = Pixelfactor.IP.IO.IOHelper.ReadAndSplitTextLines(t);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F69D7C;
            }
            if (MEM32(t1 + 0x18) < 1) goto L_1F69D60;
            x0 = t1;
            x20 = t1;
            x23 = 0;
            x24 = &slot("Found unknown country of origin in names: " /* string literal */);
            x25 = &slot(typeof(UnityEngine.Debug));
            x26 = &slot(methodof(System.Collections.Generic.List<CharacterNames.CharacterLastName>.Add()));
            x8 = MEM32(t1 + 0x18);
            L_1F69C40:
            if (x23 >= x8) goto L_1F69D80;
            if (MEM64((x20 + x23) + 0x20) == 0) {
                x0 = MEM64((x20 + x23) + 0x20);
                goto L_1F69D7C;
            }
            t2 = System.String.Split(MEM64((x20 + x23) + 0x20), 0x2c, 0);
            if (t2 == 0) {
                x0 = t2;
                goto L_1F69D7C;
            }
            if (MEM32(t2 + 0x18) <= 1) {
                x0 = t2;
                goto L_1F69D80;
            }
            t3 = Pixelfactor.IP.Engine.CharacterNames.GetCountryOfOriginFromText(t2, MEM64(t2 + 0x28));
            if (t3 == 0) {
                x0 = t3;
                x21 = t2;
                goto L_1F69CF8;
            }
            local_0 = 0;
            local_8 = 0;
            if (MEM32(t2 + 0x18) == 0) {
                x0 = t3;
                goto L_1F69D80;
            }
            local_0 = MEM64(t2 + 0x20);
            IL2CPP_WRITE_BARRIER(sp, MEM64(t2 + 0x20));
            local_c = t3;
            if (names == 0) goto L_1F69D7C;
            MEM32(names + 0x1C) = (MEM32(names + 0x1C) + 1);
            if (MEM64(names + 0x10) == 0) {
                x1 = MEM64(t2 + 0x20);
                x2 = 0;
                goto L_1F69D7C;
            }
            if (MEM64(names + 0x18) >= MEM32(MEM64(names + 0x10) + 0x18)) {
                x1 = MEM64(t2 + 0x20);
                x2 = 0;
                x9 = MEM64(x26);
                goto L_1F69D3C;
            }
            MEM32(names + 0x18) = (MEM64(names + 0x18) + 1);
            MEM64((MEM64(names + 0x10) + MEM64(names + 0x18)) + 0x20) = MEM64(t2 + 0x20);
            MEM64(((MEM64(names + 0x10) + MEM64(names + 0x18)) + 0x20) + 0x8) = 0;
            IL2CPP_WRITE_BARRIER(((MEM64(names + 0x10) + MEM64(names + 0x18)) + 0x20), 0);
            goto L_1F69D50;
            L_1F69CF8:
            if (MEM32(x21 + 0x18) <= 1) goto L_1F69D80;
            t4 = System.String.Concat(MEM64(x24), MEM64(x21 + 0x28));
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x21 = t4;
                goto L_1F69D2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x21 = t4;
            L_1F69D2C:
            UnityEngine.Debug.LogError(x21);
            goto L_1F69D50;
            L_1F69D3C:
            System.Collections.Generic.List<CharacterNames.CharacterLastName>.AddWithResize(names, x1);
            L_1F69D50:
            if ((x23 + 1) < MEM32(x20 + 0x18)) {
                x23 = (x23 + 1);
                x8 = MEM32(x20 + 0x18);
                goto L_1F69C40;
            }
            L_1F69D60:
            return;
            L_1F69D7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F69D80:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1F6A940 Offset: 0x1F6A940
        public void .ctor()
        {
            if ((*(0x3B0AEB4) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<CharacterNames.CharacterFirstName>));
                goto L_1F6A9E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CountryOrigin, List<int>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<CountryOrigin, Dictionary<bool, List<int>>>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<CountryOrigin, Dictionary<bool, List<int>>>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<CountryOrigin, List<int>>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CharacterNames.CharacterFirstName>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CharacterNames.CharacterLastName>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<CharacterNames.CountryOfOriginWeighting>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CharacterNames.CharacterFirstName>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CharacterNames.CharacterLastName>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<CharacterNames.CountryOfOriginWeighting>));
            *(0x3B0AEB4) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<CharacterNames.CharacterFirstName>));
            L_1F6A9E0:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F6AB0C;
            System.Collections.Generic.List<CharacterNames.CharacterFirstName>.ctor(x0, 0xc8);
            this.firstNames = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<CharacterNames.CharacterLastName>));
            if (x0 == 0) goto L_1F6AB0C;
            System.Collections.Generic.List<CharacterNames.CharacterLastName>.ctor(x0, 0xc8);
            this.lastNames = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<CountryOrigin, Dictionary<bool, List<int>>>));
            if (x0 == 0) goto L_1F6AB0C;
            System.Collections.Generic.Dictionary<Int32Enum, object>.ctor(x0);
            this.firstNamesByCountryAndGender = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<CountryOrigin, List<int>>));
            if (x0 == 0) goto L_1F6AB0C;
            System.Collections.Generic.Dictionary<Int32Enum, object>.ctor(x0);
            this.lastNamesByCountry = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<CharacterNames.CountryOfOriginWeighting>));
            if (x0 == 0) goto L_1F6AB0C;
            System.Collections.Generic.List<object>.ctor(x0);
            this.countryOrigins = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F6AB0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
