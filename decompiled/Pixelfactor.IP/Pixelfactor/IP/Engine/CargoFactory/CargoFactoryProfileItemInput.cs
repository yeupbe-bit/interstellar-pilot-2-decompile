// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.CargoFactory
// TypeDefIndex: 2270
// ============================================================================
namespace Pixelfactor.IP.Engine.CargoFactory
{
    public class CargoFactoryProfileItemInput : CargoFactoryProfileItemComponent
    {
        // ---- Methods ----

        // RVA: 0x214502C Offset: 0x214502C
        public int CalculateConsumerRevenue(EngineEconomySettings economySettings, float multiplier = 1)
        {
            if (*(0x3B09D98) != 0) {
                f8 = f0;
                x1 = economySettings;
                x19 = economySettings;
                x2 = multiplier;
                x20 = this;
                x22 = MEM32(this + 0x18);
                goto L_214506C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B09D98) = 1;
            f8 = f0;
            x22 = MEM32(this + 0x18);
            L_214506C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                x21 = &slot(typeof(System.Math));
                goto L_2145084;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            x21 = &slot(typeof(System.Math));
            L_2145084:
            if (MEM64(this + 0x10) == 0) goto L_2145178;
            if (economySettings == 0) goto L_2145178;
            if (*(0x3B06C10) != 0) {
                f9 = (MEM32(economySettings + 0xA4) * (float)((MEM32(MEM64(this + 0x10) + 0x28) * (x22 < 0 ? -x22 : x22))));
                goto L_21450CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B06C10) = 1;
            f9 = (MEM32(economySettings + 0xA4) * (float)((MEM32(MEM64(this + 0x10) + 0x28) * (x22 < 0 ? -x22 : x22))));
            L_21450CC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                f9 = (f9 * f8);
                x0 = MEM64(x21);
                goto L_21450E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            f9 = (f9 * f8);
            L_21450E0:
            modf((sp + 0x18));
            if (f9 >= 0) {
                f8 = ((int)(f9));
                goto L_2145110;
            }
            if (f0 != ?) {
                f1 = ?;
                f8 = ((int)(f9));
                goto L_2145138;
            }
            f0 = local_18;
            f1 = ?;
            goto L_2145124;
            L_2145110:
            if (f0 != ?) {
                f1 = ?;
                goto L_2145144;
            }
            f0 = local_18;
            f1 = ?;
            L_2145124:
            f0 = ((((int)(f0)) & 1) == 0 ? f0 : (f0 + f1));
            goto L_214514C;
            L_2145138:
            f0 = ((int)((f8 + f1)));
            goto L_214514C;
            L_2145144:
            f0 = ((int)((f8 + f1)));
            L_214514C:
            return (f0 == 0x7ff0000000000000 ? -0x80000000 : ((int)(f0)));
            L_2145178:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2145F6C Offset: 0x2145F6C
        public void .ctor()
        {
            MEM64(this + 0x18) = 0x3f80;
            System.Object.ctor(this); // tail call
            return;
        }
    }
}
