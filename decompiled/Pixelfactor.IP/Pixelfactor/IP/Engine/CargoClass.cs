// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1064
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class CargoClass : MonoBehaviour
    {
        // ---- Fields ----
        public float Rarity; // 0x18
        public float AITradeSearchProfitabilityFudge; // 0x1C
        public float WorldSeedQuantityFudge; // 0x20
        public bool IsOre; // 0x24
        public bool IsReserved; // 0x25
        public int BasePrice; // 0x28
        public string ClassName; // 0x30
        public string ShortName; // 0x38
        public string Description; // 0x40
        public bool IsEquipment; // 0x48
        public bool IsDeployable; // 0x49
        public bool IsTraded; // 0x4A
        public bool Legal; // 0x4B
        public Cargo NonContainerPrefab; // 0x50
        public GameObject RelatedPrefab; // 0x58
        public int UniqueId; // 0x60
        public float Volume; // 0x64
        public string SpriteName; // 0x68
        public List<CargoClass> ConstituentCargoClasses; // 0x70

        // ---- Methods ----

        // RVA: 0x1F0D9A8 Offset: 0x1F0D9A8
        public string get_ShortNameIfAssigned()
        {
            t1 = System.String.IsNullOrEmpty(this.ShortName);
            return MEM64(this[((t1 & 1) != 0 ? 0x30 : 0x38)]);
        }

        // RVA: 0x1F0D9D8 Offset: 0x1F0D9D8
        public string GetShortNameElseLong()
        {
            t1 = System.String.IsNullOrEmpty(this.ShortName);
            return MEM64(this[((t1 & 1) != 0 ? 0x30 : 0x38)]);
        }

        // RVA: 0x1F0DA08 Offset: 0x1F0DA08
        public Sprite GetCargoSpriteOrDefault()
        {
            if ((*(0x3B0AAF6) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F0DA3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B0AAF6) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F0DA3C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F0DA4C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F0DA4C:
            if (*(0x3B067FB) != 0) goto L_1F0DA6C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F0DA6C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F0DA80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F0DA80:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F0DAA4;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_1F0DAA4;
            }
            return Pixelfactor.IP.Engine.EngineResources.GetCargoSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), this); // tail call
            L_1F0DAA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F0DB34 Offset: 0x1F0DB34
        public void .ctor()
        {
            this.WorldSeedQuantityFudge = 0x3f800000;
            this.IsTraded = 0x101;
            this.Rarity = *(0x2B41760);
            this.Volume = 0x3f800000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
