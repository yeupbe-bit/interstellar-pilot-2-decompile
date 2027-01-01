// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.EngineActions
// TypeDefIndex: 2079
// ============================================================================
namespace Pixelfactor.IP.Engine.EngineActions
{
    public class Action_Spawn_BanditHorde : EngineAction
    {
        // ---- Fields ----
        public Sector TargetSector; // 0x18
        public Vector3 TargetSectorPosition; // 0x20

        // ---- Methods ----

        // RVA: 0x21134D4 Offset: 0x21134D4
        public override void Execute()
        {
            if ((*(0x3B0BD03) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_2113508;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BD03) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_2113508:
            Pixelfactor.IP.Engine.EngineActions.EngineAction.Execute(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.TargetSector;
                goto L_2113528;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.TargetSector;
            L_2113528:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_2113560;
            return Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnBanditHordesAtSectorPosition(this.TargetSector, 2, 5, 0); // tail call
            L_2113560:
            return;
        }

        // RVA: 0x211356C Offset: 0x211356C
        public void .ctor()
        {
            if (*(0x3B0666F) != 0) {
                x19 = this;
                goto L_2113598;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B0666F) = 1;
            L_2113598:
            this.TargetSectorPosition = MEM64(MEM64(typeof(UnityEngine.Vector3) + 0xB8));
            MEM32(this + 0x28) = MEM32(MEM64(typeof(UnityEngine.Vector3) + 0xB8) + 0x8);
            Pixelfactor.IP.Engine.EngineActions.EngineAction.ctor(this); // tail call
            return;
        }
    }
}
