// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldObjectTemplates
// TypeDefIndex: 1509
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldObjectTemplates
{
    public class WorldObjectTemplateSeeder : MonoBehaviour
    {
        // ---- Fields ----
        public GameObject Prefab; // 0x18
        public WorldObjectTemplateSeedParams SeedParams; // 0x20
        public WorldObjectTemplateSeederSectorParams SectorParams; // 0x28

        // ---- Methods ----

        // RVA: 0x20047F4 Offset: 0x20047F4
        public void SeedLayer(WorldBase world)
        {
            if ((*(0x3B0B41B) & 1) != 0) {
                x0 = this;
                x1 = world;
                x19 = this;
                x20 = world;
                goto L_2004858;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("The world object template will not be spawned as no safe position can be found: {0}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Not implemented" /* string literal */);
            *(0x3B0B41B) = 1;
            L_2004858:
            local_18 = 0;
            local_10 = 0;
            local_8 = 0;
            if (this.SeedParams == 0) goto L_2004A18;
            if (MEM8(this.SeedParams + 0x18) == 0) goto L_2004898;
            if (world == 0) goto L_2004A18;
            if (MEM64(world + 0x70) == 0) goto L_2004A18;
            if (MEM64(MEM64(world + 0x70) + 0x18) == 0) goto L_2004A18;
            if (MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA8) == 0) goto L_2004A18;
            if (MEM8(MEM64(MEM64(MEM64(world + 0x70) + 0x18) + 0xA8) + 0x18) == 0) goto L_20049FC;
            L_2004898:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.Prefab;
                goto L_20048B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.Prefab;
            L_20048B4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20049FC;
            t2 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldObjectTemplates.WorldObjectTemplateSeeder.GetRadius(t1, this.Prefab);
            if (this.SectorParams == 0) {
                x0 = this.SectorParams;
                goto L_2004A18;
            }
            t3 = Pixelfactor.IP.Engine.WorldSeeding.WorldSeedingLayers.WorldObjectTemplates.WorldObjectTemplateSeederSectorParams.GetSectorAndPosition(this.SectorParams, (sp + 0x18), (sp + 8), x3);
            if ((t3 & 1) == 0) {
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_20049BC;
            }
            Pixelfactor.IP.Geometry.RandomYRotation();
            t4 = Pixelfactor.IP.Engine.WorldObjectTemplates.WorldObjectTemplateInitializer.InitObjectsInSector(this.Prefab, 0x3b0b000, 0, x3);
            if (this.SeedParams == 0) {
                x0 = t4;
                goto L_2004A18;
            }
            if (MEM8(this.SeedParams + 0x19) == 0) {
                x20 = &slot("Not implemented" /* string literal */);
                x22 = &slot(typeof(UnityEngine.Debug));
                x8 = this.SeedParams;
                goto L_2004990;
            }
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("Not implemented" /* string literal */);
                x22 = &slot(typeof(UnityEngine.Debug));
                goto L_2004978;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("Not implemented" /* string literal */);
            x22 = &slot(typeof(UnityEngine.Debug));
            L_2004978:
            UnityEngine.Debug.LogError(MEM64(x20), this);
            if (this.SeedParams == 0) goto L_2004A18;
            x8 = this.SeedParams;
            L_2004990:
            if (MEM8(x8 + 0x1A) == 0) goto L_20049FC;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_20049A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_20049A8:
            UnityEngine.Debug.LogError(MEM64(x20), this);
            goto L_20049FC;
            L_20049BC:
            t5 = System.String.Format("The world object template will not be spawned as no safe position can be found: {0}" /* string literal */, this);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t5;
                goto L_20049EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t5;
            L_20049EC:
            UnityEngine.Debug.LogWarning(x20, this);
            L_20049FC:
            return;
            L_2004A18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2004A1C Offset: 0x2004A1C
        private float GetRadius(GameObject prefab)
        {
            if ((*(0x3B0B41C) & 1) != 0) {
                x0 = this;
                x1 = prefab;
                x19 = prefab;
                goto L_2004A6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.GameObject.GetComponentsInChildren<Unit>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0B41C) = 1;
            L_2004A6C:
            if (prefab == 0) goto L_2004BD8;
            t1 = UnityEngine.GameObject.GetComponentsInChildren<object>(prefab);
            if (t1 == 0) {
                x0 = t1;
                goto L_2004BD8;
            }
            if (MEM32(t1 + 0x18) < 1) {
                x0 = t1;
                goto L_2004BA8;
            }
            f12 = *(0x2B42328);
            f8 = 0x42c80000;
            x0 = t1;
            x19 = t1;
            x20 = &slot(typeof(System.Math));
            x23 = 0;
            x24 = &slot(typeof(UnityEngine.Object));
            x25 = 0x3b06000;
            x26 = 1;
            x8 = MEM32(t1 + 0x18);
            L_2004AC4:
            if (x23 >= x8) goto L_2004BDC;
            if (MEM64((x19 + x23) + 0x20) == 0) goto L_2004BD8;
            t2 = UnityEngine.Component.get_transform(MEM64((x19 + x23) + 0x20));
            if (t2 == 0) {
                x0 = t2;
                goto L_2004BD8;
            }
            UnityEngine.Transform.get_localPosition(t2);
            if (MEM8(x25 + 0x7B8) != 0) {
                f10 = f0;
                f11 = f1;
                f9 = f2;
                x21 = MEM64((x19 + x23) + 0x20);
                goto L_2004B10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x20);
            MEM8(x25 + 0x7B8) = x26;
            f10 = f0;
            f11 = f1;
            f9 = f2;
            x21 = MEM64((x19 + x23) + 0x20);
            L_2004B10:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_2004B20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_2004B20:
            if (MEM64(x21 + 0xE0) == 0) goto L_2004BD8;
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                f10 = (MEM32(x21 + 0x60) * f12);
                f9 = sqrt(((f9 * f9) + ((f10 * f10) + (f11 * f11))));
                x22 = MEM64(MEM64(x21 + 0xE0) + 0x40);
                goto L_2004B5C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            f10 = (MEM32(x21 + 0x60) * f12);
            f9 = sqrt(((f9 * f9) + ((f10 * f10) + (f11 * f11))));
            x22 = MEM64(MEM64(x21 + 0xE0) + 0x40);
            L_2004B5C:
            t3 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t3 & 1) == 0) {
                f9 = (f9 + f10);
                x0 = t3;
                goto L_2004B8C;
            }
            if (MEM64(x21 + 0xE0) == 0) {
                x0 = t3;
                goto L_2004BD8;
            }
            if (MEM64(MEM64(x21 + 0xE0) + 0x40) == 0) {
                x0 = t3;
                goto L_2004BD8;
            }
            f9 = ((f9 + f10) + MEM32(MEM64(MEM64(x21 + 0xE0) + 0x40) + 0x6C));
            x0 = t3;
            L_2004B8C:
            if ((x23 + 1) < MEM32(x19 + 0x18)) {
                f8 = (f8 > f9 ? f8 : f9);
                x23 = (x23 + 1);
                x8 = MEM32(x19 + 0x18);
                goto L_2004AC4;
            }
            f8 = (f8 > f9 ? f8 : f9);
            goto L_2004BB0;
            L_2004BA8:
            f8 = 0x42c80000;
            L_2004BB0:
            return x0;
            L_2004BD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_2004BDC:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x2004D34 Offset: 0x2004D34
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
