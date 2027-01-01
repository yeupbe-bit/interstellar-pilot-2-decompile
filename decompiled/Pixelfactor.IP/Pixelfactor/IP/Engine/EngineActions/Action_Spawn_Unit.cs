// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2080
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Spawn_Unit : EngineAction
    {
        // ---- Fields ----
        public UnitClass UnitClass; // 0x18
        public SectorTarget Location; // 0x20

        // ---- Methods ----

        // RVA: 0x21135CC Offset: 0x21135CC
        public override ActionType get_Type()
        {
            return 0xeac4;
        }

        // RVA: 0x21135D4 Offset: 0x21135D4
        public override void Execute()
        {
            if ((*(0x3B0BD04) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_211361C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.WorldHelper));
            *(0x3B0BD04) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_211361C:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.UnitClass;
                goto L_211363C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.UnitClass;
            L_211363C:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21136F4;
            if (this.Location == 0) goto L_21136F4;
            t2 = Pixelfactor.IP.Engine.SectorTarget.IsValid(this.Location);
            if ((t2 & 1) == 0) goto L_21136F4;
            if (this.UnitClass == 0) {
                x0 = t2;
                goto L_2113708;
            }
            if (this.Location == 0) {
                x0 = this.Location;
                goto L_2113708;
            }
            t3 = Pixelfactor.IP.Engine.SectorTarget.GetTargetSector(this.Location);
            if (this.Location == 0) {
                x0 = t3;
                goto L_2113708;
            }
            Pixelfactor.IP.Engine.SectorTarget.GetTargetSectorPosition(this.Location);
            if (MEM32(typeof(Pixelfactor.IP.Engine.WorldHelper) + 0xE0) != 0) {
                f10 = f2;
                f8 = f0;
                f9 = f1;
                x19 = t3;
                x20 = MEM64(this.UnitClass + 0xC8);
                goto L_21136BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.WorldHelper));
            f10 = f2;
            f8 = f0;
            f9 = f1;
            x19 = t3;
            x20 = MEM64(this.UnitClass + 0xC8);
            L_21136BC:
            return Pixelfactor.IP.Engine.WorldHelper.SpawnUnitAndInstallComponentsAtSafePosition(x20, x19, 1, 0, 0, x5); // tail call
            L_21136F4:
            return;
            L_2113708:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x211370C Offset: 0x211370C
        public void .ctor()
        {
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
