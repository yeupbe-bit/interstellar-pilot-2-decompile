// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.SectorNaming
// TypeDefIndex: 1682
// ============================================================================
namespace Pixelfactor.IP.Engine.SectorNaming
{
    public class SectorNamer : MonoBehaviour
    {
        // ---- Fields ----
        public double PrefixProbability; // 0x18
        public double NumberPosfixProbability; // 0x20
        public TextAsset FirstPartsFile; // 0x28
        public TextAsset LastPartsFile; // 0x30
        public TextAsset PrefixesFile; // 0x38
        private List<string> firstParts; // 0x40
        private List<string> lastParts; // 0x48
        private List<string> prefixes; // 0x50
        private bool hasInit; // 0x58
        public int SceneNameSimilarityTolerance; // 0x5C

        // ---- Methods ----

        // RVA: 0x2026624 Offset: 0x2026624
        public void Awake()
        {
            if (this.hasInit != 0) goto L_2026640;
            Pixelfactor.IP.Engine.SectorNaming.SectorNamer.LoadNames(this);
            this.hasInit = 1;
            L_2026640:
            return;
        }

        // RVA: 0x2026648 Offset: 0x2026648
        public void LoadNames()
        {
            t1 = Pixelfactor.IP.Engine.SectorNaming.SectorNamer.ReadNames(this, this.FirstPartsFile);
            this.firstParts = t1;
            IL2CPP_WRITE_BARRIER((this + 0x40), t1);
            t2 = Pixelfactor.IP.Engine.SectorNaming.SectorNamer.ReadNames(x0, this.LastPartsFile);
            this.lastParts = t2;
            IL2CPP_WRITE_BARRIER((this + 0x48), t2);
            t3 = Pixelfactor.IP.Engine.SectorNaming.SectorNamer.ReadNames(x0, this.PrefixesFile);
            this.prefixes = t3;
            IL2CPP_WRITE_BARRIER((this + 0x50), t3); // tail call
            return;
        }

        // RVA: 0x202669C Offset: 0x202669C
        private List<string> ReadNames(TextAsset t)
        {
            if ((*(0x3B0B517) & 1) != 0) {
                x19 = t;
                x20 = &slot(methodof(System.Linq.Enumerable.ToList<string>()));
                goto L_20266D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<string>()));
            *(0x3B0B517) = 1;
            x20 = &slot(methodof(System.Linq.Enumerable.ToList<string>()));
            L_20266D0:
            Pixelfactor.IP.IO.IOHelper.ReadAndSplitTextLines(t);
            return System.Linq.Enumerable.ToList<object>(x0); // tail call
        }

        // RVA: 0x20266EC Offset: 0x20266EC
        public string GenerateShortName(Random random)
        {
            if ((*(0x3B0B518) & 1) != 0) {
                x19 = random;
                x20 = this;
                x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
                goto L_2026728;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
            *(0x3B0B518) = 1;
            x21 = &slot(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
            L_2026728:
            t1 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(this.firstParts, random);
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(this.lastParts, random);
            return System.String.Concat(t1, t2); // tail call
        }

        // RVA: 0x202676C Offset: 0x202676C
        public string GenerateLongName(double prefixProb, double numberPostfixProb, Random random)
        {
            if ((*(0x3B0B519) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x19 = prefixProb;
                x2 = numberPostfixProb;
                x21 = this;
                x3 = random;
                goto L_20267D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<string>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0} {1:000}" /* string literal */);
            *(0x3B0B519) = 1;
            f8 = f1;
            f9 = f0;
            L_20267D0:
            t1 = Pixelfactor.IP.Engine.SectorNaming.SectorNamer.GenerateShortName(this, prefixProb);
            t2 = Pixelfactor.Unity.Utils.RandExtensions.NextFloat(prefixProb);
            if (((int)(t2)) >= 0) {
                x20 = t1;
                goto L_2026838;
            }
            Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(this.prefixes, prefixProb);
            return System.String.Concat(x0, " " /* string literal */, t1); // tail call
            L_2026838:
            t3 = Pixelfactor.Unity.Utils.RandExtensions.NextFloat(prefixProb);
            if (((int)(t3)) >= 0) goto L_20268B0;
            if (prefixProb == 0) goto L_20268C8;
            t4 = INDIRECT_CALL(MEM64(MEM64(prefixProb) + 0x198))(prefixProb, 0, 0x368, MEM64(MEM64(prefixProb) + 0x1A0), x4, x5, x6, x7);
            local_1c = (t4 + 0x64);
            il2cpp_helper_0xB0EA88(typeof(int));
            t5 = System.String.Format("{0} {1:000}" /* string literal */, x20, x0);
            x20 = t5;
            L_20268B0:
            return x20;
            L_20268C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20268CC Offset: 0x20268CC
        public bool TryGenerateName(IEnumerable<string> existingNames, int maxAttempts, double prefixProb, double numberPostfixProb, Random random, out string name)
        {
            f8 = f1;
            f9 = f0;
            x19 = numberPostfixProb;
            x2 = maxAttempts;
            x20 = prefixProb;
            x21 = maxAttempts;
            x22 = existingNames;
            x23 = this;
            x24 = 0;
            x3 = prefixProb;
            x4 = numberPostfixProb;
            x5 = random;
            x6 = name;
            L_2026900:
            t1 = Pixelfactor.IP.Engine.SectorNaming.SectorNamer.GenerateLongName(this, prefixProb, maxAttempts, prefixProb);
            MEM64(numberPostfixProb) = t1;
            IL2CPP_WRITE_BARRIER(numberPostfixProb, t1);
            t2 = Pixelfactor.IP.Engine.SectorNaming.SectorNamer.MatchesExisting(x0, MEM64(numberPostfixProb), existingNames, this.SceneNameSimilarityTolerance);
            if ((t2 & 1) == 0) goto L_202694C;
            if ((x24 + 1) < maxAttempts) {
                x24 = (x24 + 1);
                goto L_2026900;
            }
            x0 = 0;
            goto L_2026950;
            L_202694C:
            x0 = 1;
            L_2026950:
            return x0;
        }

        // RVA: 0x2026968 Offset: 0x2026968
        public bool MatchesExisting(string str, IEnumerable<string> existingNames, int similarityTolerance)
        {
            if ((*(0x3B0B51A) & 1) != 0) {
                x0 = this;
                x19 = existingNames;
                x2 = existingNames;
                x20 = similarityTolerance;
                x21 = str;
                x3 = similarityTolerance;
                goto L_20269D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LevenshteinDistance));
            *(0x3B0B51A) = 1;
            L_20269D8:
            if (existingNames == 0) goto L_2026A24;
            if (MEM16(MEM64(existingNames) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<string>);
                goto L_2026A14;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<string>);
            x10 = (MEM64(MEM64(existingNames) + 0xB0) + 8);
            x8 = MEM64(existingNames);
            x9 = MEM16(MEM64(existingNames) + 0x12A);
            L_20269FC:
            if (MEM64(x10 - 0x8) == x1) goto L_2026A2C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20269FC;
            }
            L_2026A14:
            il2cpp_helper_0xB00148(existingNames);
            goto L_2026A38;
            L_2026A24:
            x0 = 0;
            goto L_2026BD8;
            L_2026A2C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2026A38:
            t1 = INDIRECT_CALL(MEM64(x0))(existingNames, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                x23 = &slot(typeof(System.IDisposable));
                goto L_2026BF0;
            }
            x0 = t1;
            x19 = t1;
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<string>));
            x26 = &slot(typeof(Pixelfactor.IP.LevenshteinDistance));
            L_2026A6C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_2026A9C;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2026A84:
            if (MEM64(x10 - 0x8) == x1) goto L_2026AAC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2026A84;
            }
            L_2026A9C:
            il2cpp_helper_0xB00148(x19);
            goto L_2026AB8;
            L_2026AAC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2026AB8:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_2026B60;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_2026AF8;
            }
            x0 = t2;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2026AE0:
            if (MEM64(x10 - 0x8) == x1) goto L_2026B08;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2026AE0;
            }
            L_2026AF8:
            il2cpp_helper_0xB00148(x19);
            goto L_2026B14;
            L_2026B08:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2026B14:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t3;
                goto L_2026B34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t3;
            L_2026B34:
            t4 = Pixelfactor.IP.LevenshteinDistance.Dist(str, x22);
            if (t4 > similarityTolerance) {
                x0 = t4;
                goto L_2026A6C;
            }
            if (x19 != 0) {
                x0 = t4;
                x20 = 0;
                x21 = 1;
                x22 = 5;
                goto L_2026B70;
            }
            x0 = t4;
            x20 = 0;
            x21 = 1;
            x22 = 5;
            goto L_2026BC8;
            L_2026B60:
            if (x19 == 0) {
                x20 = 0;
                x21 = 0;
                x22 = 2;
                goto L_2026BC8;
            }
            x20 = 0;
            x21 = 0;
            x22 = 2;
            L_2026B70:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2026BA0;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2026B88:
            if (MEM64(x10 - 0x8) == x1) goto L_2026BB0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2026B88;
            }
            L_2026BA0:
            il2cpp_helper_0xB00148(x19);
            goto L_2026BBC;
            L_2026BB0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2026BBC:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t5;
            L_2026BC8:
            if (x20 != 0) goto L_2026BF4;
            x0 = ((x22 == 5 ? 1 : 0) & x21);
            L_2026BD8:
            return x0;
            L_2026BF0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2026BF4:
            il2cpp_helper_0xAF5570(x20);
            goto L_2026C0C;
            L_2026C0C:
            if (x1 != 1) {
                x21 = x0;
                goto L_2026C38;
            }
            t6 = __cxa_begin_catch(x0);
            t7 = __cxa_end_catch(t6);
            if (x19 != 0) {
                x0 = t7;
                x20 = MEM64(t6);
                x21 = 0;
                x22 = 0;
                goto L_2026B70;
            }
            x0 = t7;
            x20 = MEM64(t6);
            x21 = 0;
            x22 = 0;
            goto L_2026BC8;
            L_2026C38:
            if (x19 == 0) {
                x20 = 0;
                goto L_2026C98;
            }
            x20 = 0;
            L_2026C40:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_2026C70;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_2026C58:
            if (MEM64(x10 - 0x8) == x1) goto L_2026C80;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_2026C58;
            }
            L_2026C70:
            il2cpp_helper_0xB00148(x19);
            goto L_2026C8C;
            L_2026C80:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_2026C8C:
            t8 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_2026C98:
            if (x20 != 0) goto L_2026CA4;
            _Unwind_Resume(x21);
            L_2026CA4:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_2026C40;
            }
            x21 = x0;
            goto L_2026C98;
        }

        // RVA: 0x2026CBC Offset: 0x2026CBC
        public void .ctor()
        {
            this.SceneNameSimilarityTolerance = 3;
            this.PrefixProbability = *(0x2B43CF0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
