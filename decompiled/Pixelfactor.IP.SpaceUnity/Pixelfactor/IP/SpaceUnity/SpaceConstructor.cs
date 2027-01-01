// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.SpaceUnity.dll
// Namespace: Pixelfactor.IP.SpaceUnity
// TypeDefIndex: 11660
// ============================================================================
namespace Pixelfactor.IP.SpaceUnity
{
    public class SpaceConstructor : MonoBehaviour
    {
        // ---- Fields ----
        public GameObject NebulaPrefab; // 0x18
        public StaticStars StaticStars; // 0x20
        public Transform NebulasTransform; // 0x28
        private NebulaColour[] nebulaColours; // 0x30

        // ---- Methods ----

        // RVA: 0x1E615D4 Offset: 0x1E615D4
        private bool HasMatchingNebulaColour(NebulaColour assetColours, NebulaColour requiredColours)
        {
            if (this.nebulaColours == 0) {
                x0 = this;
                x1 = assetColours;
                x2 = requiredColours;
                goto L_1E61628;
            }
            if (MEM32(this.nebulaColours + 0x18) < 1) goto L_1E61614;
            x10 = (this.nebulaColours + 0x20);
            x8 = MEM32(this.nebulaColours + 0x18);
            x9 = 0;
            L_1E615F4:
            if ((MEM32(x10[x9]) & assetColours) == 0) goto L_1E61608;
            if ((MEM32(x10[x9]) & requiredColours) == 0) goto L_1E6161C;
            L_1E61608:
            if ((x9 + 1) < x8) {
                x9 = (x9 + 1);
                goto L_1E615F4;
            }
            L_1E61614:
            x0 = 1;
            goto L_1E61620;
            L_1E6161C:
            x0 = 0;
            L_1E61620:
            return x0;
            L_1E61628:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E6162C Offset: 0x1E6162C
        public void Generate(int seed, SpaceConstructorSettings settings)
        {
            if ((*(0x3B0A3DA) & 1) != 0) {
                x1 = seed;
                x19 = this;
                x2 = settings;
                x20 = settings;
                x21 = seed;
                x23 = &slot(typeof(System.Random));
                goto L_1E6166C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Random));
            *(0x3B0A3DA) = 1;
            x23 = &slot(typeof(System.Random));
            L_1E6166C:
            il2cpp_helper_0xB0EBB0(MEM64(x23));
            if (x0 == 0) goto L_1E616B0;
            System.Random.ctor(x0, seed);
            t1 = Pixelfactor.IP.SpaceUnity.SpaceConstructor.GenerateParams(settings, x0);
            Pixelfactor.IP.SpaceUnity.SpaceConstructor.Generate(this, x0, t1); // tail call
            return;
            L_1E616B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E617BC Offset: 0x1E617BC
        public void Generate(Random random, SpaceConstructorParams constructorParams)
        {
            if ((*(0x3B0A3DB) & 1) != 0) {
                x1 = random;
                x19 = random;
                x2 = constructorParams;
                x20 = constructorParams;
                x21 = this;
                x26 = &slot(typeof(System.Collections.Generic.List<string>));
                goto L_1E61868;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<string>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<string>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Resources.LoadAll<NebulaAsset>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Resources.LoadAll<StarsAsset>()));
            IL2CPP_RUNTIME_CLASS_INIT("SpaceUnity/Prefabs/NebulaAssets" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("SpaceUnity/Textures/Stars/" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("SpaceUnity/Materials/Nebulas/" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("SpaceUnity/Prefabs/StarsAssets" /* string literal */);
            *(0x3B0A3DB) = 1;
            x26 = &slot(typeof(System.Collections.Generic.List<string>));
            L_1E61868:
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_1E61AFC;
            System.Collections.Generic.List<object>.ctor(x0);
            t1 = UnityEngine.Resources.LoadAll<object>("SpaceUnity/Prefabs/NebulaAssets" /* string literal */);
            if (t1 == 0) {
                x0 = t1;
                goto L_1E61AFC;
            }
            if (MEM32(t1 + 0x18) < 1) {
                x22 = x0;
                x25 = &slot(methodof(System.Collections.Generic.List<string>.Add()));
                x27 = &slot(methodof(System.Collections.Generic.List<string>..ctor()));
                goto L_1E619A0;
            }
            x0 = t1;
            x22 = x0;
            x23 = t1;
            x25 = &slot(methodof(System.Collections.Generic.List<string>.Add()));
            x27 = &slot(methodof(System.Collections.Generic.List<string>..ctor()));
            x28 = 0;
            x8 = MEM32(t1 + 0x18);
            L_1E618CC:
            if (x28 >= x8) goto L_1E61B00;
            if (MEM64((x23 + x28) + 0x20) == 0) goto L_1E61AFC;
            if (constructorParams == 0) goto L_1E61AFC;
            t2 = Pixelfactor.IP.SpaceUnity.SpaceConstructor.HasMatchingNebulaColour(this, MEM32(MEM64((x23 + x28) + 0x20) + 0x38), MEM32(constructorParams + 0x14));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1E61990;
            }
            if ((MEM32(constructorParams + 0x18) & MEM32(MEM64((x23 + x28) + 0x20) + 0x34)) == 0) {
                x0 = t2;
                goto L_1E61990;
            }
            if ((MEM32(constructorParams + 0x10) & MEM32(MEM64((x23 + x28) + 0x20) + 0x30)) == 0) {
                x0 = t2;
                goto L_1E61990;
            }
            t3 = UnityEngine.Object.get_name(MEM64((x23 + x28) + 0x20));
            t4 = System.String.Concat(local_b0, t3);
            MEM32(x22 + 0x1C) = (MEM32(x22 + 0x1C) + 1);
            if (MEM64(x22 + 0x10) == 0) {
                x0 = t4;
                goto L_1E61AFC;
            }
            if (MEM64(x22 + 0x18) >= MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x1 = t4;
                x9 = MEM64(x25);
                goto L_1E6197C;
            }
            MEM32(x22 + 0x18) = (MEM64(x22 + 0x18) + 1);
            MEM64((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20) = t4;
            IL2CPP_WRITE_BARRIER(((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20), t4);
            goto L_1E61990;
            L_1E6197C:
            System.Collections.Generic.List<object>.AddWithResize(x22, x1);
            L_1E61990:
            if ((x28 + 1) < MEM32(x23 + 0x18)) {
                x28 = (x28 + 1);
                x8 = MEM32(x23 + 0x18);
                goto L_1E618CC;
            }
            L_1E619A0:
            Pixelfactor.IP.UnityObjectHelper.DestroyChildren(this.NebulasTransform, 1);
            if (constructorParams == 0) goto L_1E61AFC;
            Pixelfactor.IP.SpaceUnity.NebulaConstructor.InstantiateNebulas(x22, this.NebulasTransform, this.NebulaPrefab, MEM32(constructorParams + 0x20), MEM32(constructorParams + 0x24), random);
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_1E61AFC;
            System.Collections.Generic.List<object>.ctor(x0);
            t5 = UnityEngine.Resources.LoadAll<object>("SpaceUnity/Prefabs/StarsAssets" /* string literal */);
            if (t5 == 0) {
                x0 = t5;
                goto L_1E61AFC;
            }
            if (MEM32(t5 + 0x18) < 1) {
                x0 = t5;
                x22 = x0;
                goto L_1E61AC8;
            }
            x0 = t5;
            x22 = x0;
            x23 = t5;
            x24 = 0;
            x26 = &slot("SpaceUnity/Textures/Stars/" /* string literal */);
            x8 = MEM32(t5 + 0x18);
            L_1E61A20:
            if (x24 >= x8) goto L_1E61B00;
            if (MEM64((x23 + x24) + 0x20) == 0) {
                x0 = MEM64((x23 + x24) + 0x20);
                goto L_1E61AFC;
            }
            if ((MEM32(constructorParams + 0x2C) & MEM32(MEM64((x23 + x24) + 0x20) + 0x18)) == 0) {
                x0 = MEM64((x23 + x24) + 0x20);
                goto L_1E61AB8;
            }
            t6 = UnityEngine.Object.get_name(MEM64((x23 + x24) + 0x20));
            t7 = System.String.Concat(MEM64(x26), t6);
            MEM32(x22 + 0x1C) = (MEM32(x22 + 0x1C) + 1);
            if (MEM64(x22 + 0x10) == 0) {
                x0 = t7;
                goto L_1E61AFC;
            }
            if (MEM64(x22 + 0x18) >= MEM32(MEM64(x22 + 0x10) + 0x18)) {
                x1 = t7;
                x9 = MEM64(x25);
                goto L_1E61AA4;
            }
            MEM32(x22 + 0x18) = (MEM64(x22 + 0x18) + 1);
            MEM64((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20) = t7;
            IL2CPP_WRITE_BARRIER(((MEM64(x22 + 0x10) + MEM64(x22 + 0x18)) + 0x20), t7);
            goto L_1E61AB8;
            L_1E61AA4:
            System.Collections.Generic.List<object>.AddWithResize(x22, x1);
            L_1E61AB8:
            if ((x24 + 1) < MEM32(x23 + 0x18)) {
                x24 = (x24 + 1);
                x8 = MEM32(x23 + 0x18);
                goto L_1E61A20;
            }
            L_1E61AC8:
            if (this.StaticStars == 0) {
                x1 = this.StaticStars;
                goto L_1E61AFC;
            }
            MEM32(this.StaticStars + 0x30) = MEM32(constructorParams + 0x28);
            Pixelfactor.IP.SpaceUnity.Stars.StarsConstructor.InstantiateStars(x22, this.StaticStars, random); // tail call
            return;
            L_1E61AFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1E61B00:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1E616B4 Offset: 0x1E616B4
        public static SpaceConstructorParams GenerateParams(SpaceConstructorSettings settings, Random random)
        {
            if ((*(0x3B0A3DC) & 1) != 0) {
                x1 = random;
                x19 = random;
                x20 = settings;
                x22 = &slot(typeof(Pixelfactor.IP.SpaceUnity.SpaceConstructorParams));
                goto L_1E616FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<SpaceConstructorNebulaColourSetting>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SpaceUnity.SpaceConstructorParams));
            *(0x3B0A3DC) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.SpaceUnity.SpaceConstructorParams));
            L_1E616FC:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1E617B8;
            MEM64(x0 + 0x18) = 0x3f19;
            MEM64(x0 + 0x10) = *(0x2B41F00);
            MEM64(x0 + 0x20) = *(0x2B41F08);
            MEM64(x0 + 0x28) = 0x3f800006;
            System.Object.ctor(x0);
            if (settings == 0) goto L_1E617B8;
            t1 = Pixelfactor.Maths.RandomFloatWithPower(random, 0, x2, x3);
            MEM32(x0 + 0x28) = t1;
            t2 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandomWeighted<object>(MEM64(settings + 0x18), random, -1);
            if (t2 == 0) {
                x0 = t2;
                goto L_1E617B8;
            }
            MEM32(x0 + 0x14) = MEM32(t2 + 0x10);
            t3 = Pixelfactor.Maths.RandomIntWithPower(random, MEM32(settings + 0x2C), MEM32(settings + 0x30), 0);
            MEM32(x0 + 0x20) = t3;
            return x0;
            L_1E617B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1E61CD0 Offset: 0x1E61CD0
        public void .ctor()
        {
            if ((*(0x3B0A3DD) & 1) != 0) {
                x19 = this;
                x20 = &slot(metadata(Field$<PrivateImplementationDetails>.D497FE3BD2BF635F521DD4F07BD17E285EB24A413CACA19647209909A5612ED1));
                x22 = &slot(typeof(Pixelfactor.IP.Common.NebulaColour[]));
                goto L_1E61D1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.NebulaColour[]));
            IL2CPP_RUNTIME_CLASS_INIT(metadata(Field$<PrivateImplementationDetails>.D497FE3BD2BF635F521DD4F07BD17E285EB24A413CACA19647209909A5612ED1));
            *(0x3B0A3DD) = 1;
            x20 = &slot(metadata(Field$<PrivateImplementationDetails>.D497FE3BD2BF635F521DD4F07BD17E285EB24A413CACA19647209909A5612ED1));
            x22 = &slot(typeof(Pixelfactor.IP.Common.NebulaColour[]));
            L_1E61D1C:
            il2cpp_helper_0xB0E9F0(MEM64(x22));
            System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(x0, MEM64(x20));
            this.nebulaColours = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
