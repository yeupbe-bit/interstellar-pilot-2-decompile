// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UniverseBlueprint
// TypeDefIndex: 392
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UniverseBlueprint
{
    public class UniverseBlueprintSectorIcons : MonoBehaviour
    {
        // ---- Fields ----
        public Image PlanetImage; // 0x18
        public Image AsteroidIconImage; // 0x20
        public Image GasCloudImage; // 0x28
        public SectorBlueprint SectorBlueprint; // 0x30

        // ---- Methods ----

        // RVA: 0x2186B6C Offset: 0x2186B6C
        public void Refresh()
        {
            Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintSectorIcons.RefreshAsteroidImage(this);
            Pixelfactor.IP.UI.Screens.UniverseBlueprint.UniverseBlueprintSectorIcons.RefreshPlanetImage(this); // tail call
            return;
        }

        // RVA: 0x2186CB8 Offset: 0x2186CB8
        private void RefreshPlanetImage()
        {
            if (this.PlanetImage == 0) {
                x0 = this.PlanetImage;
                goto L_2186D08;
            }
            t1 = UnityEngine.Component.get_gameObject(this.PlanetImage);
            if (this.SectorBlueprint == 0) {
                x19 = t1;
                goto L_2186D00;
            }
            t2 = Pixelfactor.IP.Engine.WorldGeneration.Models.SectorBlueprint.get_HasPlanets(this.SectorBlueprint);
            if (t1 == 0) {
                x0 = t2;
                goto L_2186D08;
            }
            x0 = t2;
            x19 = t1;
            L_2186CEC:
            UnityEngine.GameObject.SetActive(x19, (x0 & 1)); // tail call
            return;
            L_2186D00:
            if (x19 != 0) {
                x0 = 0;
                goto L_2186CEC;
            }
            x0 = 0;
            L_2186D08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2186B8C Offset: 0x2186B8C
        private void RefreshAsteroidImage()
        {
            if ((*(0x3B0C18A) & 1) != 0) {
                x19 = this;
                goto L_2186BB8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C18A) = 1;
            L_2186BB8:
            if (this.SectorBlueprint == 0) goto L_2186C08;
            t1 = Pixelfactor.IP.Engine.WorldGeneration.Models.SectorBlueprint.get_HasAsteroids(this.SectorBlueprint);
            if ((t1 & 1) == 0) goto L_2186C24;
            if (this.SectorBlueprint == 0) {
                x0 = t1;
                goto L_2186CB4;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(this.SectorBlueprint + 0x38);
                goto L_2186BF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(this.SectorBlueprint + 0x38);
            L_2186BF0:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            x20 = t2;
            goto L_2186C28;
            L_2186C08:
            if (this.AsteroidIconImage == 0) {
                x0 = this.AsteroidIconImage;
                goto L_2186CB4;
            }
            t3 = UnityEngine.Component.get_gameObject(this.AsteroidIconImage);
            if (t3 == 0) {
                x0 = t3;
                goto L_2186CB4;
            }
            goto L_2186CA4;
            L_2186C24:
            x20 = 0;
            L_2186C28:
            if (this.AsteroidIconImage == 0) {
                x0 = this.AsteroidIconImage;
                goto L_2186CB4;
            }
            t4 = UnityEngine.Component.get_gameObject(this.AsteroidIconImage);
            if (t4 == 0) {
                x0 = t4;
                goto L_2186CB4;
            }
            UnityEngine.GameObject.SetActive(t4, (x20 & 1));
            if ((x20 & 1) == 0) goto L_2186C78;
            if (this.SectorBlueprint == 0) goto L_2186CB4;
            if (MEM64(this.SectorBlueprint + 0x38) == 0) goto L_2186CB4;
            if (this.AsteroidIconImage == 0) {
                x0 = this.AsteroidIconImage;
                goto L_2186CB4;
            }
            UnityEngine.UI.Image.set_sprite(this.AsteroidIconImage, MEM64(MEM64(this.SectorBlueprint + 0x38) + 0x28));
            x20 = 0;
            goto L_2186C8C;
            L_2186C78:
            if (this.SectorBlueprint == 0) {
                x0 = this.SectorBlueprint;
                goto L_2186CB4;
            }
            t5 = Pixelfactor.IP.Engine.WorldGeneration.Models.SectorBlueprint.get_HasGasClouds(this.SectorBlueprint);
            x20 = t5;
            L_2186C8C:
            if (this.GasCloudImage == 0) {
                x0 = this.GasCloudImage;
                goto L_2186CB4;
            }
            t6 = UnityEngine.Component.get_gameObject(this.GasCloudImage);
            if (t6 == 0) {
                x0 = t6;
                goto L_2186CB4;
            }
            L_2186CA4:
            UnityEngine.GameObject.SetActive(t6, (x20 & 1)); // tail call
            return;
            L_2186CB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2186D0C Offset: 0x2186D0C
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
