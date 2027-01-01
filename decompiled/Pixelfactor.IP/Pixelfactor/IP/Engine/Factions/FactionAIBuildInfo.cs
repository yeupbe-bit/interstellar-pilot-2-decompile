// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1930
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionAIBuildInfo
    {
        // ---- Fields ----
        public double CreationTime; // 0x10
        public int RpCost; // 0x18
        private List<UnitClass> unitClasses; // 0x20

        // ---- Methods ----

        // RVA: 0x20E3DE4 Offset: 0x20E3DE4
        public List<UnitClass> get_UnitClasses()
        {
            return this.unitClasses;
        }

        // RVA: 0x20E3DEC Offset: 0x20E3DEC
        public static FactionAIBuildInfo Create(EngineASX engine)
        {
            if ((*(0x3B0BB66) & 1) != 0) {
                x19 = engine;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBuildInfo));
                goto L_20E3E20;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBuildInfo));
            *(0x3B0BB66) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.Factions.FactionAIBuildInfo));
            L_20E3E20:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20E3E50;
            Pixelfactor.IP.Engine.Factions.FactionAIBuildInfo.ctor(x0);
            if (engine == 0) goto L_20E3E50;
            MEM64(x0 + 0x10) = MEM64(engine + 0x600);
            return x0;
            L_20E3E50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E3EDC Offset: 0x20E3EDC
        public override string ToString()
        {
            if ((*(0x3B0BB67) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20E3F24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitClass>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT("{0} ships. Cost: {1}" /* string literal */);
            *(0x3B0BB67) = 1;
            L_20E3F24:
            if (this.unitClasses == 0) goto L_20E3F90;
            local_c = MEM32(this.unitClasses + 0x18);
            il2cpp_helper_0xB0EA88(typeof(int));
            local_8 = this.RpCost;
            il2cpp_helper_0xB0EA88(typeof(int));
            t1 = System.String.Format("{0} ships. Cost: {1}" /* string literal */, x0, x0);
            return t1;
            L_20E3F90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20E3E54 Offset: 0x20E3E54
        public void .ctor()
        {
            if ((*(0x3B0BB68) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<UnitClass>));
                goto L_20E3E94;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<UnitClass>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<UnitClass>));
            *(0x3B0BB68) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<UnitClass>));
            L_20E3E94:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20E3ED8;
            System.Collections.Generic.List<object>.ctor(x0);
            this.unitClasses = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            System.Object.ctor(this); // tail call
            return;
            L_20E3ED8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
