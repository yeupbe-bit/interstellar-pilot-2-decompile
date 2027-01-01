// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.ExplosionModifiers
// TypeDefIndex: 2044
// ============================================================================
namespace Pixelfactor.IP.Engine.ExplosionModifiers
{
    public class GasCloudInfluencedRadiusExplosionModifier : ExplosionModifier
    {
        // ---- Fields ----
        public float MaxInfluence01; // 0x18

        // ---- Methods ----

        // RVA: 0x210FAAC Offset: 0x210FAAC
        public override float GetMaxDistance(Sector sector, Vector3 sectorPosition, float distance)
        {
            if ((*(0x3B0BCDE) & 1) != 0) {
                f10 = f1;
                f11 = f0;
                f8 = f3;
                f9 = f2;
                x0 = this;
                x1 = sector;
                x19 = this;
                x2 = sectorPosition;
                x20 = sector;
                x3 = distance;
                goto L_210FB04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GasClouds.GasCloudHelper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BCDE) = 1;
            f10 = f1;
            f11 = f0;
            f8 = f3;
            f9 = f2;
            L_210FB04:
            if (sector == 0) goto L_210FBD4;
            Pixelfactor.IP.Engine.Sector.ToWorldPosition(sector, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GasClouds.GasCloudHelper) + 0xE0) != 0) {
                f10 = f1;
                f11 = f2;
                f9 = f0;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_210FB4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GasClouds.GasCloudHelper));
            f10 = f1;
            f11 = f2;
            f9 = f0;
            x21 = &slot(typeof(UnityEngine.Object));
            L_210FB4C:
            t1 = Pixelfactor.IP.Engine.GasClouds.GasCloudHelper.GetGasCloudAtWorldPosition(sector, 0);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_210FB7C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_210FB7C:
            t2 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_210FBB8;
            }
            if (x20 == 0) {
                x0 = t2;
                goto L_210FBD4;
            }
            if (MEM64(x20 + 0x18) == 0) {
                x0 = t2;
                goto L_210FBD4;
            }
            f8 = ((? - ((? - MEM32(MEM64(x20 + 0x18) + 0x18)) * this.MaxInfluence01)) * f8);
            x0 = t2;
            L_210FBB8:
            return x0;
            L_210FBD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x210FBD8 Offset: 0x210FBD8
        public void .ctor()
        {
            this.MaxInfluence01 = 0x3f400000;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
