// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Components
// TypeDefIndex: 941
// ============================================================================
namespace Pixelfactor.IP.UI.Components
{
    public class ShipIconsController : MonoBehaviour
    {
        // ---- Fields ----
        private Image[] shipImages; // 0x18
        public Transform ShipImagesTransform; // 0x20
        public bool ColorByHealth; // 0x28
        public bool ReverseOrder; // 0x29

        // ---- Methods ----

        // RVA: 0x1EBECE4 Offset: 0x1EBECE4
        private void Awake()
        {
            if ((*(0x3B0A80C) & 1) != 0) {
                x19 = this;
                goto L_1EBED10;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentsInChildren<Image>()));
            *(0x3B0A80C) = 1;
            L_1EBED10:
            if (this.ShipImagesTransform == 0) {
                x0 = this.ShipImagesTransform;
                goto L_1EBED90;
            }
            t1 = UnityEngine.Component.GetComponentsInChildren<object>(this.ShipImagesTransform);
            this.shipImages = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            if (MEM64((this + 0x18)) == 0) goto L_1EBED90;
            if (MEM32(MEM64((this + 0x18)) + 0x18) < 1) goto L_1EBED80;
            x19 = MEM64((this + 0x18));
            x20 = 0;
            x8 = MEM32(MEM64((this + 0x18)) + 0x18);
            L_1EBED50:
            if (x20 >= x8) goto L_1EBED8C;
            if (MEM64((x19 + x20) + 0x20) == 0) {
                x0 = MEM64((x19 + x20) + 0x20);
                goto L_1EBED90;
            }
            UnityEngine.Behaviour.set_enabled(MEM64((x19 + x20) + 0x20), 0);
            if ((x20 + 1) < MEM32(x19 + 0x18)) {
                x20 = (x20 + 1);
                x8 = MEM32(x19 + 0x18);
                goto L_1EBED50;
            }
            L_1EBED80:
            return;
            L_1EBED8C:
            il2cpp_helper_0xB0EBC8(x0);
            L_1EBED90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1EBED94 Offset: 0x1EBED94
        public void RefreshShipImages(IList<ShipIconsController.ShipIconItem> shipIconItems)
        {
            if ((*(0x3B0A80D) & 1) != 0) {
                x19 = this;
                x20 = shipIconItems;
                x22 = &slot(methodof(System.Linq.Enumerable.Count<ShipIconsController.ShipIconItem>()));
                goto L_1EBEDF4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<ShipIconsController.ShipIconItem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IList<ShipIconsController.ShipIconItem>));
            *(0x3B0A80D) = 1;
            x22 = &slot(methodof(System.Linq.Enumerable.Count<ShipIconsController.ShipIconItem>()));
            L_1EBEDF4:
            t1 = System.Linq.Enumerable.Count<ShipIconsController.ShipIconItem>(shipIconItems);
            if (this.shipImages == 0) {
                x0 = t1;
                goto L_1EBF180;
            }
            if (this.ReverseOrder == 0) {
                x0 = t1;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x26 = (t1 < MEM32(this.shipImages + 0x18) ? t1 : MEM32(this.shipImages + 0x18));
                x27 = &slot(typeof(System.Collections.Generic.IList<ShipIconsController.ShipIconItem>));
                x28 = 0x3b06000;
                goto L_1EBEFB4;
            }
            if (t1 < 0) {
                x0 = t1;
                goto L_1EBF138;
            }
            if (shipIconItems == 0) {
                x0 = t1;
                goto L_1EBF180;
            }
            x0 = t1;
            x21 = 0;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = ((t1 < MEM32(this.shipImages + 0x18) ? t1 : MEM32(this.shipImages + 0x18)) - 1);
            x27 = &slot(typeof(System.Collections.Generic.IList<ShipIconsController.ShipIconItem>));
            x28 = 0x3b06000;
            L_1EBEE40:
            if (MEM16(MEM64(shipIconItems) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_1EBEE70;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(shipIconItems) + 0xB0) + 8);
            x8 = MEM64(shipIconItems);
            x9 = MEM16(MEM64(shipIconItems) + 0x12A);
            L_1EBEE58:
            if (MEM64(x10 - 0x8) == x1) goto L_1EBEE80;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EBEE58;
            }
            L_1EBEE70:
            il2cpp_helper_0xB00148(shipIconItems);
            goto L_1EBEE8C;
            L_1EBEE80:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EBEE8C:
            t2 = INDIRECT_CALL(MEM64(x0))(shipIconItems, x23, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (this.shipImages == 0) {
                x0 = t2;
                goto L_1EBF180;
            }
            if (x21 >= MEM32(this.shipImages + 0x18)) {
                x0 = t2;
                goto L_1EBF1A0;
            }
            if (MEM64((this.shipImages + x29) + 0x20) == 0) {
                x0 = MEM64((this.shipImages + x29) + 0x20);
                goto L_1EBF180;
            }
            UnityEngine.Behaviour.set_enabled(MEM64((this.shipImages + x29) + 0x20), 1);
            if (this.ColorByHealth == 0) {
                x24 = t2;
                goto L_1EBEF64;
            }
            if (this.shipImages == 0) goto L_1EBF180;
            if (x21 >= MEM32(this.shipImages + 0x18)) goto L_1EBF1A0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x24 = t2;
                x25 = x1;
                x26 = MEM64((this.shipImages + x29) + 0x20);
                goto L_1EBEF08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x24 = t2;
            x25 = x1;
            x26 = MEM64((this.shipImages + x29) + 0x20);
            L_1EBEF08:
            if (MEM8(x28 + 0x7FB) != 0) goto L_1EBEF20;
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x28 + 0x7FB) = 1;
            L_1EBEF20:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EBEF34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EBEF34:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EBF180;
            }
            t3 = Pixelfactor.IP.Engine.EngineASX.GetHullColor(MEM64(MEM64(x0 + 0xB8) + 0x10), 0);
            if (x26 == 0) {
                x0 = t3;
                goto L_1EBF180;
            }
            t4 = INDIRECT_CALL(MEM64(MEM64(x26) + 0x2A8))(x26, MEM64(MEM64(x26) + 0x2B0), x2, x3, x4, x5, x6, x7);
            x0 = t4;
            L_1EBEF64:
            if (this.shipImages == 0) goto L_1EBF180;
            if (x21 >= MEM32(this.shipImages + 0x18)) goto L_1EBF1A0;
            if (x24 == 0) goto L_1EBF180;
            t5 = Pixelfactor.IP.Engine.UnitClass.GetThumbnailIconSprite(x24);
            if (MEM64((this.shipImages + x29) + 0x20) == 0) {
                x0 = t5;
                goto L_1EBF180;
            }
            UnityEngine.UI.Image.set_sprite(MEM64((this.shipImages + x29) + 0x20), t5);
            if (x21 >= 0) {
                x21 = (x21 + 1);
                x23 = (x23 - 1);
                goto L_1EBEE40;
            }
            x21 = (x21 + 1);
            goto L_1EBF13C;
            L_1EBEFB4:
            if (x26 < 1) goto L_1EBF138;
            if (shipIconItems == 0) goto L_1EBF180;
            x21 = 0;
            L_1EBEFC4:
            if (MEM16(MEM64(shipIconItems) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_1EBEFF4;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(shipIconItems) + 0xB0) + 8);
            x8 = MEM64(shipIconItems);
            x9 = MEM16(MEM64(shipIconItems) + 0x12A);
            L_1EBEFDC:
            if (MEM64(x10 - 0x8) == x1) goto L_1EBF004;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1EBEFDC;
            }
            L_1EBEFF4:
            il2cpp_helper_0xB00148(shipIconItems);
            goto L_1EBF010;
            L_1EBF004:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1EBF010:
            t6 = INDIRECT_CALL(MEM64(x0))(shipIconItems, x21, MEM64(x0 + 0x8), x3, x4, x5, x6, x7);
            if (this.shipImages == 0) {
                x0 = t6;
                goto L_1EBF180;
            }
            if (x21 >= MEM32(this.shipImages + 0x18)) {
                x0 = t6;
                goto L_1EBF1A0;
            }
            if (MEM64((this.shipImages + x29) + 0x20) == 0) {
                x0 = MEM64((this.shipImages + x29) + 0x20);
                goto L_1EBF180;
            }
            UnityEngine.Behaviour.set_enabled(MEM64((this.shipImages + x29) + 0x20), 1);
            if (this.ColorByHealth == 0) {
                x23 = t6;
                goto L_1EBF0E8;
            }
            if (this.shipImages == 0) goto L_1EBF180;
            if (x21 >= MEM32(this.shipImages + 0x18)) goto L_1EBF1A0;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x23 = t6;
                x24 = x1;
                x25 = MEM64((this.shipImages + x29) + 0x20);
                goto L_1EBF08C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x23 = t6;
            x24 = x1;
            x25 = MEM64((this.shipImages + x29) + 0x20);
            L_1EBF08C:
            if (MEM8(x28 + 0x7FB) != 0) goto L_1EBF0A4;
            IL2CPP_RUNTIME_CLASS_INIT(x22);
            MEM8(x28 + 0x7FB) = 1;
            L_1EBF0A4:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1EBF0B8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1EBF0B8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1EBF180;
            }
            t7 = Pixelfactor.IP.Engine.EngineASX.GetHullColor(MEM64(MEM64(x0 + 0xB8) + 0x10), 0);
            if (x25 == 0) {
                x0 = t7;
                goto L_1EBF180;
            }
            t8 = INDIRECT_CALL(MEM64(MEM64(x25) + 0x2A8))(x25, MEM64(MEM64(x25) + 0x2B0), x2, x3, x4, x5, x6, x7);
            x0 = t8;
            L_1EBF0E8:
            if (this.shipImages == 0) goto L_1EBF180;
            if (x21 >= MEM32(this.shipImages + 0x18)) goto L_1EBF1A0;
            if (x23 == 0) goto L_1EBF180;
            t9 = Pixelfactor.IP.Engine.UnitClass.GetThumbnailIconSprite(x23);
            if (MEM64((this.shipImages + x29) + 0x20) == 0) {
                x0 = t9;
                goto L_1EBF180;
            }
            UnityEngine.UI.Image.set_sprite(MEM64((this.shipImages + x29) + 0x20), t9);
            if ((x21 + 1) < x26) {
                x21 = (x21 + 1);
                goto L_1EBEFC4;
            }
            x21 = (x21 + 1);
            goto L_1EBF13C;
            L_1EBF138:
            x21 = 0;
            L_1EBF13C:
            if (this.shipImages == 0) goto L_1EBF180;
            x20 = (((x21 & 0xFFFFFFFF) << 3) + 0x20);
            x8 = this.shipImages;
            L_1EBF14C:
            if (x21 >= MEM32(x8 + 0x18)) goto L_1EBF184;
            if (x21 >= MEM32(x8 + 0x18)) goto L_1EBF1A0;
            if (MEM64(x8[x20]) == 0) {
                x0 = MEM64(x8[x20]);
                goto L_1EBF180;
            }
            UnityEngine.Behaviour.set_enabled(MEM64(x8[x20]), 0);
            if (this.shipImages != 0) {
                x20 = (x20 + 8);
                x21 = (x21 + 1);
                x8 = this.shipImages;
                goto L_1EBF14C;
            }
            L_1EBF180:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1EBF184:
            return;
            L_1EBF1A0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1EBF1A4 Offset: 0x1EBF1A4
        public void .ctor()
        {
            this.ColorByHealth = 1;
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
