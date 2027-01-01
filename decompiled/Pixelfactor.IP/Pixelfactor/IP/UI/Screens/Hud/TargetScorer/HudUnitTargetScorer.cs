// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Hud.TargetScorer
// TypeDefIndex: 710
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Hud.TargetScorer
{
    public class HudUnitTargetScorer : MonoBehaviour
    {
        // ---- Methods ----

        // RVA: 0x21FE17C Offset: 0x21FE17C
        public float GetSelectTargetScore(Unit unit)
        {
            if ((*(0x3B0C659) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21FE1B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C659) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21FE1B0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_21FE1C0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_21FE1C0:
            if (*(0x3B07B16) != 0) goto L_21FE1E0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21FE1E0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FE1F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FE1F4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FE224;
            if (unit == 0) goto L_21FE224;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21FE224;
            return Pixelfactor.IP.UI.Screens.Hud.TargetScorer.HudUnitTargetScorer.GetSelectTargetScore(x0, MEM64(unit + 0x70), x2, x3); // tail call
            L_21FE224:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FE228 Offset: 0x21FE228
        public float GetSelectTargetScore(ActiveUnit activeUnit, float distanceScore, float bearingScore)
        {
            if ((*(0x3B0C65A) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x0 = this;
                x1 = activeUnit;
                x19 = activeUnit;
                x2 = distanceScore;
                x3 = bearingScore;
                goto L_21FE268;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0C65A) = 1;
            f8 = f1;
            f9 = f0;
            L_21FE268:
            if (activeUnit == 0) goto L_21FE43C;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f10 = MEM32(activeUnit + 0x64);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21FE288;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f10 = MEM32(activeUnit + 0x64);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21FE288:
            if (*(0x3B07B16) != 0) {
                x21 = 0x3b07000;
                goto L_21FE2A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x21 = 0x3b07000;
            L_21FE2A8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FE2BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FE2BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FE43C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21FE43C;
            if (f10 >= 0) {
                f12 = 0;
                goto L_21FE2F8;
            }
            f12 = (((? - (f10 / MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x4B0))) * f9) + 0);
            L_21FE2F8:
            if (MEM32(x0 + 0xE0) != 0) goto L_21FE304;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_21FE304:
            if (MEM8(x21 + 0xB16) != 0) goto L_21FE320;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            L_21FE320:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FE334;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FE334:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FE43C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_21FE43C;
            }
            t1 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t1 == 0) {
                x0 = t1;
                goto L_21FE43C;
            }
            UnityEngine.Transform.get_position(t1);
            t2 = UnityEngine.Component.get_transform(activeUnit);
            if (t2 == 0) {
                x0 = t2;
                goto L_21FE43C;
            }
            UnityEngine.Transform.get_position(t2);
            t3 = Pixelfactor.IP.Engine.Unit.GetYBearing(0, x1);
            if (MEM8(x21 + 0xB16) != 0) {
                f9 = t3;
                goto L_21FE3C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x21 + 0xB16) = 1;
            f9 = t3;
            L_21FE3C0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21FE3D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21FE3D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21FE43C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0);
                goto L_21FE43C;
            }
            t4 = UnityEngine.Component.get_transform(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x1D0));
            if (t4 == 0) {
                x0 = t4;
                goto L_21FE43C;
            }
            UnityEngine.Transform.get_eulerAngles(t4);
            t5 = Pixelfactor.IP.Geometry.WrapDegreesForBearing(0);
            return x0;
            L_21FE43C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21FE440 Offset: 0x21FE440
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
