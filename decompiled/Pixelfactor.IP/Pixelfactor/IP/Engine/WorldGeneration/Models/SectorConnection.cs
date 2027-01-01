// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.WorldGeneration.Models
// TypeDefIndex: 1596
// ============================================================================
namespace Pixelfactor.IP.Engine.WorldGeneration.Models
{
    public class SectorConnection
    {
        // ---- Fields ----
        public SectorBlueprint TargetSector; // 0x10

        // ---- Methods ----

        // RVA: 0x201F29C Offset: 0x201F29C
        public Vector3 GetDirection(SectorBlueprint node)
        {
            if (this.TargetSector == 0) {
                x0 = this;
                x1 = node;
                goto L_201F390;
            }
            if (node == 0) goto L_201F390;
            if (*(0x3B0670F) != 0) {
                f10 = MEM32(this.TargetSector + 0x18);
                f11 = MEM32(node + 0x14);
                f12 = MEM32(node + 0x18);
                f13 = MEM32(node + 0x1C);
                f8 = MEM32(this.TargetSector + 0x1C);
                f9 = MEM32(this.TargetSector + 0x14);
                goto L_201F2E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0670F) = 1;
            f10 = MEM32(this.TargetSector + 0x18);
            f11 = MEM32(node + 0x14);
            f12 = MEM32(node + 0x18);
            f13 = MEM32(node + 0x1C);
            f8 = MEM32(this.TargetSector + 0x1C);
            f9 = MEM32(this.TargetSector + 0x14);
            L_201F2E8:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f11 = (f9 - f11);
                f8 = (f8 - f13);
                f9 = (f10 - f12);
                x0 = typeof(System.Math);
                goto L_201F30C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f11 = (f9 - f11);
            f8 = (f8 - f13);
            f9 = (f10 - f12);
            L_201F30C:
            if (sqrt(((f8 * f8) + ((f11 * f11) + (f9 * f9)))) <= *(0x2ADDC54)) goto L_201F344;
            goto L_201F37C;
            L_201F344:
            if (*(0x3B0666F) != 0) goto L_201F364;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_201F364:
            L_201F37C:
            return x0;
            L_201F390:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x201F394 Offset: 0x201F394
        public void .ctor(SectorBlueprint target)
        {
            System.Object.ctor(this);
            this.TargetSector = target;
            IL2CPP_WRITE_BARRIER((this + 0x10), target); // tail call
            return;
        }
    }
}
