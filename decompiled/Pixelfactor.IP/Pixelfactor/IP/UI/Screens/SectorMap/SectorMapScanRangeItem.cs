// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.SectorMap
// TypeDefIndex: 528
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.SectorMap
{
    public class SectorMapScanRangeItem : SectorMapItem
    {
        // ---- Fields ----
        public Unit Unit; // 0x30

        // ---- Methods ----

        // RVA: 0x21C0C08 Offset: 0x21C0C08
        protected override Nullable<Vector2> GetSize()
        {
            if ((*(0x3B0C3B7) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_21C0C54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<Vector2>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3B7) = 1;
            L_21C0C54:
            if (this.Unit == 0) goto L_21C0D70;
            if (MEM64(this.Unit + 0x88) == 0) goto L_21C0D70;
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                f8 = MEM32(MEM64(this.Unit + 0x88) + 0x150);
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_21C0C80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            f8 = MEM32(MEM64(this.Unit + 0x88) + 0x150);
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_21C0C80:
            if (*(0x3B07B16) != 0) goto L_21C0CA0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_21C0CA0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_21C0CB4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_21C0CB4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_21C0D70;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_21C0D70;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x100) == 0) goto L_21C0D70;
            if (this.Unit == 0) goto L_21C0D70;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                f9 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x100) + 0x20);
                x20 = MEM64(this.Unit + 0x58);
                goto L_21C0CF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            f9 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x100) + 0x20);
            x20 = MEM64(this.Unit + 0x58);
            L_21C0CF8:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) {
                f8 = (f8 + f9);
                goto L_21C0D30;
            }
            if (this.Unit == 0) {
                x0 = t1;
                goto L_21C0D70;
            }
            if (MEM64(this.Unit + 0x58) == 0) {
                x0 = t1;
                goto L_21C0D70;
            }
            if (MEM64(MEM64(this.Unit + 0x58) + 0x18) == 0) {
                x0 = t1;
                goto L_21C0D70;
            }
            f8 = ((f8 + f9) * MEM32(MEM64(MEM64(this.Unit + 0x58) + 0x18) + 0x18));
            L_21C0D30:
            local_8 = 0;
            local_0 = 0;
            System.Nullable<Vector2>.ctor(sp, methodof(System.Nullable<Vector2>..ctor()));
            return 0;
            L_21C0D70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C0D74 Offset: 0x21C0D74
        protected override Vector3 GetWorldPosition()
        {
            if (this.Unit == 0) {
                x0 = this.Unit;
                goto L_21C0D98;
            }
            t1 = UnityEngine.Component.get_transform(this.Unit);
            if (t1 == 0) {
                x0 = t1;
                goto L_21C0D98;
            }
            return UnityEngine.Transform.get_position(t1); // tail call
            L_21C0D98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C0D9C Offset: 0x21C0D9C
        protected override bool ShouldShowSprite()
        {
            if ((*(0x3B0C3B8) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(UnityEngine.Object));
                goto L_21C0DD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C3B8) = 1;
            x20 = &slot(typeof(UnityEngine.Object));
            L_21C0DD0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = this.Unit;
                goto L_21C0DE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = this.Unit;
            L_21C0DE4:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_21C0E10;
            if (MEM64(this + 0x28) == 0) {
                x0 = t1;
                goto L_21C0E20;
            }
            return Pixelfactor.IP.UI.Screens.SectorMap.SectorMap.ShouldShowScanRangeItemForUnit(t1, this.Unit); // tail call
            L_21C0E10:
            return 0;
            L_21C0E20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21C0E24 Offset: 0x21C0E24
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
