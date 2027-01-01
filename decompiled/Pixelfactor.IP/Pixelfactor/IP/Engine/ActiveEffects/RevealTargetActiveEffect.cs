// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.ActiveEffects
// TypeDefIndex: 2303
// ============================================================================
namespace Pixelfactor.IP.Engine.ActiveEffects
{
    public class RevealTargetActiveEffect : ActiveEffectBase
    {
        // ---- Methods ----

        // RVA: 0x2150258 Offset: 0x2150258
        public override void ApplyToUnit(Unit unit, Faction sourceFaction)
        {
            if ((*(0x3B0BF6C) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x2 = sourceFaction;
                x20 = sourceFaction;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_2150294;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF6C) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_2150294:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_21502A4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_21502A4:
            t1 = UnityEngine.Object.op_Inequality(sourceFaction, 0);
            if ((t1 & 1) == 0) goto L_21502F4;
            if (unit == 0) {
                x0 = t1;
                goto L_2150304;
            }
            t2 = Pixelfactor.IP.Engine.Unit.get_IsDiscoverableType(unit);
            if ((t2 & 1) == 0) goto L_21502F4;
            if (sourceFaction == 0) {
                x0 = t2;
                goto L_2150304;
            }
            if (MEM64(sourceFaction + 0xA0) == 0) {
                x0 = MEM64(sourceFaction + 0xA0);
                goto L_2150304;
            }
            return Pixelfactor.IP.Engine.Factions.FactionIntel.DiscoverUnit(MEM64(sourceFaction + 0xA0), unit, 1); // tail call
            L_21502F4:
            return;
            L_2150304:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2150308 Offset: 0x2150308
        public override Nullable<LayerMask> get_TargetMask()
        {
            if ((*(0x3B0BF6D) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_2150344;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<LayerMask>..ctor()));
            *(0x3B0BF6D) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_2150344:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_2150354;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_2150354:
            if (*(0x3B07B16) != 0) goto L_2150374;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_2150374:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_2150388;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_2150388:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21503C0;
            local_8 = 0;
            System.Nullable<LayerMask>.ctor((sp + 8), MEM32(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x2C8));
            return 0;
            L_21503C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21503C4 Offset: 0x21503C4
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
