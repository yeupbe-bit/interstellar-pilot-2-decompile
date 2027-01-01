// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.UniverseGameType
// TypeDefIndex: 385
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.UniverseGameType
{
    public class UniverseGameTypeListItem : ScrollListItem<UniverseGameTypeInfo>
    {
        // ---- Fields ----
        public Image IconImage; // 0x38
        public Text DescriptionLabel; // 0x40
        public Text NameLabel; // 0x48
        public RequiredProductItem RequiredProductItem; // 0x50

        // ---- Methods ----

        // RVA: 0x2183D14 Offset: 0x2183D14
        public override void Refresh()
        {
            if ((*(0x3B0C16D) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UniverseGameTypeInfo>.Refresh()));
                goto L_2183D48;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<UniverseGameTypeInfo>.Refresh()));
            *(0x3B0C16D) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UniverseGameTypeInfo>.Refresh()));
            L_2183D48:
            Pixelfactor.IP.UI.ScrollListItem<object>.Refresh(this);
            if (MEM64(this + 0x18) == 0) goto L_2183DB4;
            if (this.NameLabel == 0) {
                x0 = this.NameLabel;
                goto L_2183DB4;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.NameLabel) + 0x5E8))(this.NameLabel, MEM64(MEM64(this + 0x18) + 0x18), MEM64(MEM64(this.NameLabel) + 0x5F0), x3, x4, x5, x6, x7);
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_2183DB4;
            }
            if (this.DescriptionLabel == 0) {
                x0 = this.DescriptionLabel;
                goto L_2183DB4;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(this.DescriptionLabel) + 0x5E8))(this.DescriptionLabel, MEM64(MEM64(this + 0x18) + 0x30), MEM64(MEM64(this.DescriptionLabel) + 0x5F0), x3, x4, x5, x6, x7);
            Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeListItem.RefreshProductInfo(this);
            Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeListItem.RefreshIconImage(this); // tail call
            return;
            L_2183DB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2183EB4 Offset: 0x2183EB4
        private void RefreshIconImage()
        {
            if ((*(0x3B0C16E) & 1) != 0) {
                x19 = &slot(typeof(UnityEngine.Object));
                x20 = this;
                goto L_2183EF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C16E) = 1;
            x19 = &slot(typeof(UnityEngine.Object));
            L_2183EF8:
            t1 = Pixelfactor.IP.UI.Screens.UniverseGameType.UniverseGameTypeListItem.ItemUnitClass(this);
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x19 = t1;
                x21 = this.IconImage;
                goto L_2183F1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x19 = t1;
            x21 = this.IconImage;
            L_2183F1C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2183FC0;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x20 = this.IconImage;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_2183F4C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x20 = this.IconImage;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_2183F4C:
            if (*(0x3B067FB) != 0) goto L_2183F6C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_2183F6C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2183F80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2183F80:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_2183FD0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210);
                goto L_2183FD0;
            }
            t3 = Pixelfactor.IP.Engine.EngineResources.GetUnitClassRenderSpriteOrDefault(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x210), x19);
            if (x20 == 0) {
                x0 = t3;
                goto L_2183FD0;
            }
            UnityEngine.UI.Image.set_sprite(x20, t3); // tail call
            return;
            L_2183FC0:
            return;
            L_2183FD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2183FD4 Offset: 0x2183FD4
        private UnitClass ItemUnitClass()
        {
            if ((*(0x3B0C16F) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2184000;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C16F) = 1;
            L_2184000:
            if (MEM64(this + 0x18) == 0) goto L_2184058;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x18) + 0x20);
                goto L_2184024;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x18) + 0x20);
            L_2184024:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if (MEM64(this + 0x18) == 0) {
                x0 = t1;
                goto L_2184058;
            }
            if ((t1 & 1) != 0) {
                x8 = MEM64(this + 0x18);
                goto L_2184048;
            }
            if (MEM64(MEM64(this + 0x18) + 0x40) == 0) {
                x0 = t1;
                goto L_2184058;
            }
            x8 = MEM64(MEM64(this + 0x18) + 0x40);
            L_2184048:
            return MEM64(x8 + 0x20);
            L_2184058:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2183DB8 Offset: 0x2183DB8
        private void RefreshProductInfo()
        {
            if ((*(0x3B0C170) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_2183DFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<IPProduct>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ToList<IPProduct>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<IPProduct>.get_Count()));
            *(0x3B0C170) = 1;
            L_2183DFC:
            if (MEM64(this + 0x18) == 0) goto L_2183EB0;
            Pixelfactor.Unity.Utils.CollectionExtensions.TrimNulls<object>(MEM64(MEM64(this + 0x18) + 0x58));
            if (MEM64(this + 0x18) == 0) goto L_2183EB0;
            if (MEM64(MEM64(this + 0x18) + 0x58) == 0) goto L_2183EB0;
            if (this.RequiredProductItem == 0) {
                x0 = this.RequiredProductItem;
                goto L_2183EB0;
            }
            t1 = UnityEngine.Component.get_gameObject(this.RequiredProductItem);
            if (t1 == 0) {
                x0 = t1;
                goto L_2183EB0;
            }
            UnityEngine.GameObject.SetActive(t1, (MEM32(MEM64(MEM64(this + 0x18) + 0x58) + 0x18) > 0 ? 1 : 0));
            if (MEM32(MEM64(MEM64(this + 0x18) + 0x58) + 0x18) < 1) goto L_2183EA4;
            if (MEM64(this + 0x18) == 0) goto L_2183EB0;
            t2 = System.Linq.Enumerable.ToList<object>(MEM64(MEM64(this + 0x18) + 0x58));
            if (this.RequiredProductItem == 0) {
                x0 = t2;
                goto L_2183EB0;
            }
            MEM64(this.RequiredProductItem + 0x28) = t2;
            IL2CPP_WRITE_BARRIER((this.RequiredProductItem + 0x28), t2);
            if (this.RequiredProductItem == 0) {
                x0 = this.RequiredProductItem;
                goto L_2183EB0;
            }
            Pixelfactor.IP.UI.IAP.RequiredProductItem.Refresh(this.RequiredProductItem); // tail call
            return;
            L_2183EA4:
            return;
            L_2183EB0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x218405C Offset: 0x218405C
        public void .ctor()
        {
            if ((*(0x3B0C171) & 1) != 0) {
                x19 = this;
                x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UniverseGameTypeInfo>..ctor()));
                goto L_2184090;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollListItem<UniverseGameTypeInfo>..ctor()));
            *(0x3B0C171) = 1;
            x21 = &slot(methodof(Pixelfactor.IP.UI.ScrollListItem<UniverseGameTypeInfo>..ctor()));
            L_2184090:
            Pixelfactor.IP.UI.ScrollListItem<object>.ctor(this); // tail call
            return;
        }
    }
}
