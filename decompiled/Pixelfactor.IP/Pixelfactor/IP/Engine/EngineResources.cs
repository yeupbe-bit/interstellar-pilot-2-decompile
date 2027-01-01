// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1102
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class EngineResources : MonoBehaviour
    {
        // ---- Fields ----
        private Dictionary<string, GameObject> loadedActiveUnits; // 0x18
        private Dictionary<int, Sprite> loadedUnitThumbnailSprites; // 0x20
        private Dictionary<int, Sprite> loadedUnitRenderSprites; // 0x28
        private Dictionary<int, Sprite> loadedUnitIconSprites; // 0x30
        private Dictionary<int, Sprite> loadedCargoIcons; // 0x38
        private Dictionary<int, Sprite> loadedComponentClassIcons; // 0x40
        private Dictionary<int, Sprite> loadedComponentBayTypeIcons; // 0x48
        public Sprite DefaultCargoIconSprite; // 0x50
        public Sprite DefaultComponentIconSprite; // 0x58
        public Sprite DefaultUnitClassThumbnailSprite; // 0x60
        public Sprite DefaultUnitClassRenderSprite; // 0x68
        public Sprite DefaultComponentBayTypeSprite; // 0x70

        // ---- Methods ----

        // RVA: 0x1F10E2C Offset: 0x1F10E2C
        public static Texture LoadSkyTexture(string textureName)
        {
            if ((*(0x3B0AB09) & 1) != 0) {
                x19 = textureName;
                x20 = &slot(methodof(UnityEngine.Resources.Load<Texture>()));
                x22 = &slot("Textures/Backgrounds/" /* string literal */);
                goto L_1F10E78;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Resources.Load<Texture>()));
            IL2CPP_RUNTIME_CLASS_INIT("Textures/Backgrounds/" /* string literal */);
            *(0x3B0AB09) = 1;
            x20 = &slot(methodof(UnityEngine.Resources.Load<Texture>()));
            x22 = &slot("Textures/Backgrounds/" /* string literal */);
            L_1F10E78:
            System.String.Concat(MEM64(x22), textureName);
            return UnityEngine.Resources.Load<object>(x0); // tail call
        }

        // RVA: 0x1F10E9C Offset: 0x1F10E9C
        public void Load(EngineASX engine)
        {
            Pixelfactor.IP.Engine.EngineResources.LoadCargoSprites(this, engine);
            Pixelfactor.IP.Engine.EngineResources.LoadComponentTypeSprites(this, engine);
            Pixelfactor.IP.Engine.EngineResources.LoadComponentClassSprites(this, engine);
            Pixelfactor.IP.Engine.EngineResources.LoadUnitThumbnailSprites(this, engine);
            Pixelfactor.IP.Engine.EngineResources.LoadUnitRenderSprites(this, engine);
            Pixelfactor.IP.Engine.EngineResources.LoadUnitIconSprites(this, engine); // tail call
            return;
        }

        // RVA: 0x1F13750 Offset: 0x1F13750
        private void LoadActiveUnits(EngineASX engine)
        {
            if ((*(0x3B0AB0A) & 1) != 0) {
                x19 = 0x3b0a000;
                x20 = this;
                x21 = &slot("Prefabs/WorldData/ActiveUnits/" /* string literal */);
                x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<GameObject>()));
                goto L_1F137EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<string, GameObject>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<string, GameObject>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<GameObject>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<GameObject>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<GameObject>()));
            IL2CPP_RUNTIME_CLASS_INIT("Prefabs/WorldData/ActiveUnits/" /* string literal */);
            *(0x3B0AB0A) = 1;
            x19 = 0x3b0a000;
            x21 = &slot("Prefabs/WorldData/ActiveUnits/" /* string literal */);
            x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<GameObject>()));
            L_1F137EC:
            t1 = Pixelfactor.IP.UnityObjectHelper.LoadAll<object>(MEM64(x21));
            if (this.loadedActiveUnits == 0) {
                x0 = t1;
                goto L_1F13A10;
            }
            System.Collections.Generic.Dictionary<object, object>.Clear(this.loadedActiveUnits);
            if (t1 == 0) {
                x19 = t1;
                goto L_1F13A10;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<GameObject>);
                x19 = t1;
                goto L_1F13854;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<GameObject>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1F1383C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F13864;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F1383C;
            }
            L_1F13854:
            il2cpp_helper_0xB00148(x19);
            goto L_1F13870;
            L_1F13864:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F13870:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x23 = &slot(typeof(System.IDisposable));
                goto L_1F13A14;
            }
            x0 = t2;
            x19 = t2;
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<GameObject>));
            x26 = &slot(methodof(System.Collections.Generic.Dictionary<string, GameObject>.set_Item()));
            L_1F138A4:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_1F138D4;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F138BC:
            if (MEM64(x10 - 0x8) == x1) goto L_1F138E4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F138BC;
            }
            L_1F138D4:
            il2cpp_helper_0xB00148(x19);
            goto L_1F138F0;
            L_1F138E4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F138F0:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F1398C;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_1F13930;
            }
            x0 = t3;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F13918:
            if (MEM64(x10 - 0x8) == x1) goto L_1F13940;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F13918;
            }
            L_1F13930:
            il2cpp_helper_0xB00148(x19);
            goto L_1F1394C;
            L_1F13940:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F1394C:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                goto L_1F13A08;
            }
            t5 = UnityEngine.Object.get_name(t4);
            if (this.loadedActiveUnits == 0) {
                x0 = t5;
                x1 = t5;
                goto L_1F13A0C;
            }
            System.Collections.Generic.Dictionary<object, object>.set_Item(this.loadedActiveUnits, t5, t4);
            goto L_1F138A4;
            L_1F1398C:
            x20 = 0;
            L_1F13990:
            if (x19 == 0) goto L_1F139EC;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1F139C4;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F139AC:
            if (MEM64(x10 - 0x8) == x1) goto L_1F139D4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F139AC;
            }
            L_1F139C4:
            il2cpp_helper_0xB00148(x19);
            goto L_1F139E0;
            L_1F139D4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F139E0:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F139EC:
            if (x20 != 0) goto L_1F13A18;
            return;
            L_1F13A08:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F13A0C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F13A10:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F13A14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F13A18:
            il2cpp_helper_0xAF5570(x20);
            goto L_1F13A38;
            L_1F13A38:
            if (x1 != 1) goto L_1F13A50;
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x20 = MEM64(t7);
            goto L_1F13990;
            L_1F13A50:
            local_8 = x0;
            if (x19 == 0) {
                x20 = 0;
                goto L_1F13AB4;
            }
            x20 = 0;
            L_1F13A5C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_1F13A8C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F13A74:
            if (MEM64(x10 - 0x8) == x1) goto L_1F13A9C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F13A74;
            }
            L_1F13A8C:
            il2cpp_helper_0xB00148(x19);
            goto L_1F13AA8;
            L_1F13A9C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F13AA8:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F13AB4:
            if (x20 != 0) goto L_1F13AC0;
            _Unwind_Resume(x0);
            L_1F13AC0:
            il2cpp_helper_0xAF5570(x20);
            local_8 = x0;
            if (x19 != 0) goto L_1F13A5C;
            goto L_1F13AB4;
        }

        // RVA: 0x1F13AD8 Offset: 0x1F13AD8
        public GameObject GetActiveUnit(string className)
        {
            if ((*(0x3B0AB0B) & 1) != 0) {
                x1 = className;
                x19 = className;
                x20 = this;
                goto L_1F13B0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<string, GameObject>.TryGetValue()));
            *(0x3B0AB0B) = 1;
            L_1F13B0C:
            local_8 = 0;
            if (this.loadedActiveUnits == 0) {
                x0 = this.loadedActiveUnits;
                goto L_1F13B4C;
            }
            t1 = System.Collections.Generic.Dictionary<object, object>.TryGetValue(this.loadedActiveUnits, className, (sp + 8));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_1F13B4C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F12910 Offset: 0x1F12910
        private void LoadUnitRenderSprites(EngineASX engine)
        {
            if ((*(0x3B0AB0C) & 1) != 0) {
                x19 = 0x3b0a000;
                x20 = engine;
                x21 = this;
                x22 = &slot("Textures/UI/UnitRenders" /* string literal */);
                x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<Sprite>()));
                goto L_1F129FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Sprite>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Sprite>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Sprite>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Sprite>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass16_0.<LoadUnitRenderSprites>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass16_0));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<Sprite>()));
            IL2CPP_RUNTIME_CLASS_INIT("Textures/UI/UnitRenders" /* string literal */);
            *(0x3B0AB0C) = 1;
            x19 = 0x3b0a000;
            x22 = &slot("Textures/UI/UnitRenders" /* string literal */);
            x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<Sprite>()));
            L_1F129FC:
            t1 = Pixelfactor.IP.UnityObjectHelper.LoadAll<object>(MEM64(x22));
            if (this.loadedUnitRenderSprites == 0) {
                x0 = t1;
                goto L_1F12F30;
            }
            System.Collections.Generic.Dictionary<int, object>.Clear(this.loadedUnitRenderSprites);
            if (t1 == 0) {
                x19 = t1;
                goto L_1F12F30;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Sprite>);
                x19 = t1;
                goto L_1F12A64;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Sprite>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1F12A4C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F12A74;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F12A4C;
            }
            L_1F12A64:
            il2cpp_helper_0xB00148(x19);
            goto L_1F12A80;
            L_1F12A74:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F12A80:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            x19 = t2;
            x27 = &slot(methodof(System.Collections.Generic.Dictionary<int, Sprite>.set_Item()));
            x28 = &slot(typeof(System.Collections.IEnumerator));
            L_1F12AA8:
            if (x19 == 0) goto L_1F12F14;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_1F12ADC;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F12AC4:
            if (MEM64(x10 - 0x8) == x1) goto L_1F12AEC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F12AC4;
            }
            L_1F12ADC:
            il2cpp_helper_0xB00148(x19);
            goto L_1F12AF8;
            L_1F12AEC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F12AF8:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F12E18;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass16_0));
            if (x0 == 0) goto L_1F12F18;
            System.Object.ctor(x0);
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerator<Sprite>);
                x22 = x0;
                goto L_1F12B64;
            }
            x1 = typeof(System.Collections.Generic.IEnumerator<Sprite>);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x22 = x0;
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F12B4C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F12B74;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F12B4C;
            }
            L_1F12B64:
            il2cpp_helper_0xB00148(x19);
            goto L_1F12B80;
            L_1F12B74:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F12B80:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            MEM64(x22 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x22 + 0x10), t4);
            if (engine == 0) goto L_1F12F1C;
            if (MEM64(x22 + 0x18) != 0) {
                x23 = (x22 + 0x10);
                x24 = MEM64(engine + 0x618);
                x25 = MEM64(x22 + 0x18);
                goto L_1F12BF8;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitClass, bool>));
            if (x0 == 0) goto L_1F12F2C;
            System.Func<object, bool>.ctor(x0, x22, methodof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass16_0.<LoadUnitRenderSprites>b__0()));
            MEM64((x22 + 0x18)) = x0;
            IL2CPP_WRITE_BARRIER((x22 + 0x18), x0);
            x23 = (x22 + 0x10);
            x24 = MEM64(engine + 0x618);
            x25 = x0;
            L_1F12BF8:
            t5 = System.Linq.Enumerable.Where<object>(x24, x25);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F12F20;
            }
            if (MEM16(MEM64(t5) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<UnitClass>);
                x22 = t5;
                goto L_1F12C50;
            }
            x0 = t5;
            x1 = typeof(System.Collections.Generic.IEnumerable<UnitClass>);
            x10 = (MEM64(MEM64(t5) + 0xB0) + 8);
            x22 = t5;
            x8 = MEM64(t5);
            x9 = MEM16(MEM64(t5) + 0x12A);
            L_1F12C38:
            if (MEM64(x10 - 0x8) == x1) goto L_1F12C60;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F12C38;
            }
            L_1F12C50:
            il2cpp_helper_0xB00148(x22);
            goto L_1F12C6C;
            L_1F12C60:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F12C6C:
            t6 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F12DD8;
            }
            x0 = t6;
            x22 = t6;
            L_1F12C80:
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_1F12CB0;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1F12C98:
            if (MEM64(x10 - 0x8) == x1) goto L_1F12CC0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F12C98;
            }
            L_1F12CB0:
            il2cpp_helper_0xB00148(x22);
            goto L_1F12CCC;
            L_1F12CC0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F12CCC:
            t7 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F12D58;
            }
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_1F12D0C;
            }
            x0 = t7;
            x1 = local_b0;
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1F12CF4:
            if (MEM64(x10 - 0x8) == x1) goto L_1F12D1C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F12CF4;
            }
            L_1F12D0C:
            il2cpp_helper_0xB00148(x22);
            goto L_1F12D28;
            L_1F12D1C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F12D28:
            t8 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F12DC8;
            }
            if (this.loadedUnitRenderSprites == 0) {
                x0 = t8;
                goto L_1F12DD0;
            }
            System.Collections.Generic.Dictionary<int, object>.set_Item(this.loadedUnitRenderSprites, MEM32(t8 + 0xC4), MEM64(x23));
            goto L_1F12C80;
            L_1F12D58:
            if (x22 == 0) {
                x25 = 0;
                goto L_1F12DC0;
            }
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                x25 = 0;
                goto L_1F12D98;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x25 = 0;
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1F12D80:
            if (MEM64(x10 - 0x8) == x1) goto L_1F12DA8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F12D80;
            }
            L_1F12D98:
            il2cpp_helper_0xB00148(x22);
            goto L_1F12DB4;
            L_1F12DA8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F12DB4:
            t9 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t9;
            L_1F12DC0:
            if (x25 == 0) goto L_1F12AA8;
            goto L_1F12F24;
            L_1F12DC8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F12F14;
            L_1F12DD0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F12F14;
            L_1F12DD8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F12F2C;
            L_1F12E18:
            x20 = 0;
            L_1F12E1C:
            if (x19 == 0) goto L_1F12E80;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1F12E58;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F12E40:
            if (MEM64(x10 - 0x8) == x1) goto L_1F12E68;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F12E40;
            }
            L_1F12E58:
            il2cpp_helper_0xB00148(x19);
            goto L_1F12E74;
            L_1F12E68:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F12E74:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F12E80:
            if (x20 != 0) goto L_1F12F34;
            return;
            L_1F12F14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F12F18:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F12F1C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F12F20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F12F24:
            il2cpp_helper_0xAF5570(x25);
            L_1F12F2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F12F30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F12F34:
            il2cpp_helper_0xAF5570(x20);
            goto L_1F12F80;
            L_1F12F80:
            if (x1 != 1) {
                x23 = x0;
                goto L_1F12FA4;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            x0 = t12;
            x20 = MEM64(t11);
            goto L_1F12E1C;
            L_1F12FA4:
            if (x19 == 0) {
                x20 = 0;
                goto L_1F1300C;
            }
            x20 = 0;
            L_1F12FAC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1F12FE4;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F12FCC:
            if (MEM64(x10 - 0x8) == x1) goto L_1F12FF4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F12FCC;
            }
            L_1F12FE4:
            il2cpp_helper_0xB00148(x19);
            goto L_1F13000;
            L_1F12FF4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F13000:
            t13 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F1300C:
            if (x20 != 0) goto L_1F13018;
            _Unwind_Resume(x23);
            L_1F13018:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x23 = x0;
                goto L_1F12FAC;
            }
            x23 = x0;
            goto L_1F1300C;
        }

        // RVA: 0x1F13030 Offset: 0x1F13030
        private void LoadUnitIconSprites(EngineASX engine)
        {
            if ((*(0x3B0AB0D) & 1) != 0) {
                x19 = 0x3b0a000;
                x20 = engine;
                x21 = this;
                x22 = &slot("Textures/UI/UnitIcons" /* string literal */);
                x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<Sprite>()));
                goto L_1F1311C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Sprite>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Sprite>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Sprite>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Sprite>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass17_0.<LoadUnitIconSprites>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass17_0));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<Sprite>()));
            IL2CPP_RUNTIME_CLASS_INIT("Textures/UI/UnitIcons" /* string literal */);
            *(0x3B0AB0D) = 1;
            x19 = 0x3b0a000;
            x22 = &slot("Textures/UI/UnitIcons" /* string literal */);
            x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<Sprite>()));
            L_1F1311C:
            t1 = Pixelfactor.IP.UnityObjectHelper.LoadAll<object>(MEM64(x22));
            if (this.loadedUnitIconSprites == 0) {
                x0 = t1;
                goto L_1F13650;
            }
            System.Collections.Generic.Dictionary<int, object>.Clear(this.loadedUnitIconSprites);
            if (t1 == 0) {
                x19 = t1;
                goto L_1F13650;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Sprite>);
                x19 = t1;
                goto L_1F13184;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Sprite>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1F1316C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F13194;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F1316C;
            }
            L_1F13184:
            il2cpp_helper_0xB00148(x19);
            goto L_1F131A0;
            L_1F13194:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F131A0:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            x19 = t2;
            x27 = &slot(methodof(System.Collections.Generic.Dictionary<int, Sprite>.set_Item()));
            x28 = &slot(typeof(System.Collections.IEnumerator));
            L_1F131C8:
            if (x19 == 0) goto L_1F13634;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_1F131FC;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F131E4:
            if (MEM64(x10 - 0x8) == x1) goto L_1F1320C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F131E4;
            }
            L_1F131FC:
            il2cpp_helper_0xB00148(x19);
            goto L_1F13218;
            L_1F1320C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F13218:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F13538;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass17_0));
            if (x0 == 0) goto L_1F13638;
            System.Object.ctor(x0);
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerator<Sprite>);
                x22 = x0;
                goto L_1F13284;
            }
            x1 = typeof(System.Collections.Generic.IEnumerator<Sprite>);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x22 = x0;
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F1326C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F13294;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F1326C;
            }
            L_1F13284:
            il2cpp_helper_0xB00148(x19);
            goto L_1F132A0;
            L_1F13294:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F132A0:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            MEM64(x22 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x22 + 0x10), t4);
            if (engine == 0) goto L_1F1363C;
            if (MEM64(x22 + 0x18) != 0) {
                x23 = (x22 + 0x10);
                x24 = MEM64(engine + 0x618);
                x25 = MEM64(x22 + 0x18);
                goto L_1F13318;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitClass, bool>));
            if (x0 == 0) goto L_1F1364C;
            System.Func<object, bool>.ctor(x0, x22, methodof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass17_0.<LoadUnitIconSprites>b__0()));
            MEM64((x22 + 0x18)) = x0;
            IL2CPP_WRITE_BARRIER((x22 + 0x18), x0);
            x23 = (x22 + 0x10);
            x24 = MEM64(engine + 0x618);
            x25 = x0;
            L_1F13318:
            t5 = System.Linq.Enumerable.Where<object>(x24, x25);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F13640;
            }
            if (MEM16(MEM64(t5) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<UnitClass>);
                x22 = t5;
                goto L_1F13370;
            }
            x0 = t5;
            x1 = typeof(System.Collections.Generic.IEnumerable<UnitClass>);
            x10 = (MEM64(MEM64(t5) + 0xB0) + 8);
            x22 = t5;
            x8 = MEM64(t5);
            x9 = MEM16(MEM64(t5) + 0x12A);
            L_1F13358:
            if (MEM64(x10 - 0x8) == x1) goto L_1F13380;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F13358;
            }
            L_1F13370:
            il2cpp_helper_0xB00148(x22);
            goto L_1F1338C;
            L_1F13380:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F1338C:
            t6 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F134F8;
            }
            x0 = t6;
            x22 = t6;
            L_1F133A0:
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_1F133D0;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1F133B8:
            if (MEM64(x10 - 0x8) == x1) goto L_1F133E0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F133B8;
            }
            L_1F133D0:
            il2cpp_helper_0xB00148(x22);
            goto L_1F133EC;
            L_1F133E0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F133EC:
            t7 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F13478;
            }
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_1F1342C;
            }
            x0 = t7;
            x1 = local_b0;
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1F13414:
            if (MEM64(x10 - 0x8) == x1) goto L_1F1343C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F13414;
            }
            L_1F1342C:
            il2cpp_helper_0xB00148(x22);
            goto L_1F13448;
            L_1F1343C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F13448:
            t8 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F134E8;
            }
            if (this.loadedUnitIconSprites == 0) {
                x0 = t8;
                goto L_1F134F0;
            }
            System.Collections.Generic.Dictionary<int, object>.set_Item(this.loadedUnitIconSprites, MEM32(t8 + 0xC4), MEM64(x23));
            goto L_1F133A0;
            L_1F13478:
            if (x22 == 0) {
                x25 = 0;
                goto L_1F134E0;
            }
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                x25 = 0;
                goto L_1F134B8;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x25 = 0;
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1F134A0:
            if (MEM64(x10 - 0x8) == x1) goto L_1F134C8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F134A0;
            }
            L_1F134B8:
            il2cpp_helper_0xB00148(x22);
            goto L_1F134D4;
            L_1F134C8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F134D4:
            t9 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t9;
            L_1F134E0:
            if (x25 == 0) goto L_1F131C8;
            goto L_1F13644;
            L_1F134E8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F13634;
            L_1F134F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F13634;
            L_1F134F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F1364C;
            L_1F13538:
            x20 = 0;
            L_1F1353C:
            if (x19 == 0) goto L_1F135A0;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1F13578;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F13560:
            if (MEM64(x10 - 0x8) == x1) goto L_1F13588;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F13560;
            }
            L_1F13578:
            il2cpp_helper_0xB00148(x19);
            goto L_1F13594;
            L_1F13588:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F13594:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F135A0:
            if (x20 != 0) goto L_1F13654;
            return;
            L_1F13634:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F13638:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F1363C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F13640:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F13644:
            il2cpp_helper_0xAF5570(x25);
            L_1F1364C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F13650:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F13654:
            il2cpp_helper_0xAF5570(x20);
            goto L_1F136A0;
            L_1F136A0:
            if (x1 != 1) {
                x23 = x0;
                goto L_1F136C4;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            x0 = t12;
            x20 = MEM64(t11);
            goto L_1F1353C;
            L_1F136C4:
            if (x19 == 0) {
                x20 = 0;
                goto L_1F1372C;
            }
            x20 = 0;
            L_1F136CC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1F13704;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F136EC:
            if (MEM64(x10 - 0x8) == x1) goto L_1F13714;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F136EC;
            }
            L_1F13704:
            il2cpp_helper_0xB00148(x19);
            goto L_1F13720;
            L_1F13714:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F13720:
            t13 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F1372C:
            if (x20 != 0) goto L_1F13738;
            _Unwind_Resume(x23);
            L_1F13738:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x23 = x0;
                goto L_1F136CC;
            }
            x23 = x0;
            goto L_1F1372C;
        }

        // RVA: 0x1F121F0 Offset: 0x1F121F0
        private void LoadUnitThumbnailSprites(EngineASX engine)
        {
            if ((*(0x3B0AB0E) & 1) != 0) {
                x19 = 0x3b0a000;
                x20 = engine;
                x21 = this;
                x22 = &slot("Textures/UI/UnitThumbnails" /* string literal */);
                x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<Sprite>()));
                goto L_1F122DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Sprite>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Sprite>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<UnitClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<UnitClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Sprite>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<UnitClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Sprite>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass18_0.<LoadUnitThumbnailSprites>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass18_0));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<Sprite>()));
            IL2CPP_RUNTIME_CLASS_INIT("Textures/UI/UnitThumbnails" /* string literal */);
            *(0x3B0AB0E) = 1;
            x19 = 0x3b0a000;
            x22 = &slot("Textures/UI/UnitThumbnails" /* string literal */);
            x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<Sprite>()));
            L_1F122DC:
            t1 = Pixelfactor.IP.UnityObjectHelper.LoadAll<object>(MEM64(x22));
            if (this.loadedUnitThumbnailSprites == 0) {
                x0 = t1;
                goto L_1F12810;
            }
            System.Collections.Generic.Dictionary<int, object>.Clear(this.loadedUnitThumbnailSprites);
            if (t1 == 0) {
                x19 = t1;
                goto L_1F12810;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Sprite>);
                x19 = t1;
                goto L_1F12344;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Sprite>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1F1232C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F12354;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F1232C;
            }
            L_1F12344:
            il2cpp_helper_0xB00148(x19);
            goto L_1F12360;
            L_1F12354:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F12360:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            x19 = t2;
            x27 = &slot(methodof(System.Collections.Generic.Dictionary<int, Sprite>.set_Item()));
            x28 = &slot(typeof(System.Collections.IEnumerator));
            L_1F12388:
            if (x19 == 0) goto L_1F127F4;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_1F123BC;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F123A4:
            if (MEM64(x10 - 0x8) == x1) goto L_1F123CC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F123A4;
            }
            L_1F123BC:
            il2cpp_helper_0xB00148(x19);
            goto L_1F123D8;
            L_1F123CC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F123D8:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F126F8;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass18_0));
            if (x0 == 0) goto L_1F127F8;
            System.Object.ctor(x0);
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerator<Sprite>);
                x22 = x0;
                goto L_1F12444;
            }
            x1 = typeof(System.Collections.Generic.IEnumerator<Sprite>);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x22 = x0;
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F1242C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F12454;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F1242C;
            }
            L_1F12444:
            il2cpp_helper_0xB00148(x19);
            goto L_1F12460;
            L_1F12454:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F12460:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            MEM64(x22 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x22 + 0x10), t4);
            if (engine == 0) goto L_1F127FC;
            if (MEM64(x22 + 0x18) != 0) {
                x23 = (x22 + 0x10);
                x24 = MEM64(engine + 0x618);
                x25 = MEM64(x22 + 0x18);
                goto L_1F124D8;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<UnitClass, bool>));
            if (x0 == 0) goto L_1F1280C;
            System.Func<object, bool>.ctor(x0, x22, methodof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass18_0.<LoadUnitThumbnailSprites>b__0()));
            MEM64((x22 + 0x18)) = x0;
            IL2CPP_WRITE_BARRIER((x22 + 0x18), x0);
            x23 = (x22 + 0x10);
            x24 = MEM64(engine + 0x618);
            x25 = x0;
            L_1F124D8:
            t5 = System.Linq.Enumerable.Where<object>(x24, x25);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F12800;
            }
            if (MEM16(MEM64(t5) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<UnitClass>);
                x22 = t5;
                goto L_1F12530;
            }
            x0 = t5;
            x1 = typeof(System.Collections.Generic.IEnumerable<UnitClass>);
            x10 = (MEM64(MEM64(t5) + 0xB0) + 8);
            x22 = t5;
            x8 = MEM64(t5);
            x9 = MEM16(MEM64(t5) + 0x12A);
            L_1F12518:
            if (MEM64(x10 - 0x8) == x1) goto L_1F12540;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F12518;
            }
            L_1F12530:
            il2cpp_helper_0xB00148(x22);
            goto L_1F1254C;
            L_1F12540:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F1254C:
            t6 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F126B8;
            }
            x0 = t6;
            x22 = t6;
            L_1F12560:
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_1F12590;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1F12578:
            if (MEM64(x10 - 0x8) == x1) goto L_1F125A0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F12578;
            }
            L_1F12590:
            il2cpp_helper_0xB00148(x22);
            goto L_1F125AC;
            L_1F125A0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F125AC:
            t7 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F12638;
            }
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_1F125EC;
            }
            x0 = t7;
            x1 = local_b0;
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1F125D4:
            if (MEM64(x10 - 0x8) == x1) goto L_1F125FC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F125D4;
            }
            L_1F125EC:
            il2cpp_helper_0xB00148(x22);
            goto L_1F12608;
            L_1F125FC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F12608:
            t8 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F126A8;
            }
            if (this.loadedUnitThumbnailSprites == 0) {
                x0 = t8;
                goto L_1F126B0;
            }
            System.Collections.Generic.Dictionary<int, object>.set_Item(this.loadedUnitThumbnailSprites, MEM32(t8 + 0xC4), MEM64(x23));
            goto L_1F12560;
            L_1F12638:
            if (x22 == 0) {
                x25 = 0;
                goto L_1F126A0;
            }
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                x25 = 0;
                goto L_1F12678;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x25 = 0;
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1F12660:
            if (MEM64(x10 - 0x8) == x1) goto L_1F12688;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F12660;
            }
            L_1F12678:
            il2cpp_helper_0xB00148(x22);
            goto L_1F12694;
            L_1F12688:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F12694:
            t9 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t9;
            L_1F126A0:
            if (x25 == 0) goto L_1F12388;
            goto L_1F12804;
            L_1F126A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F127F4;
            L_1F126B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F127F4;
            L_1F126B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F1280C;
            L_1F126F8:
            x20 = 0;
            L_1F126FC:
            if (x19 == 0) goto L_1F12760;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1F12738;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F12720:
            if (MEM64(x10 - 0x8) == x1) goto L_1F12748;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F12720;
            }
            L_1F12738:
            il2cpp_helper_0xB00148(x19);
            goto L_1F12754;
            L_1F12748:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F12754:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F12760:
            if (x20 != 0) goto L_1F12814;
            return;
            L_1F127F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F127F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F127FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F12800:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F12804:
            il2cpp_helper_0xAF5570(x25);
            L_1F1280C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F12810:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F12814:
            il2cpp_helper_0xAF5570(x20);
            goto L_1F12860;
            L_1F12860:
            if (x1 != 1) {
                x23 = x0;
                goto L_1F12884;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            x0 = t12;
            x20 = MEM64(t11);
            goto L_1F126FC;
            L_1F12884:
            if (x19 == 0) {
                x20 = 0;
                goto L_1F128EC;
            }
            x20 = 0;
            L_1F1288C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1F128C4;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F128AC:
            if (MEM64(x10 - 0x8) == x1) goto L_1F128D4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F128AC;
            }
            L_1F128C4:
            il2cpp_helper_0xB00148(x19);
            goto L_1F128E0;
            L_1F128D4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F128E0:
            t13 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F128EC:
            if (x20 != 0) goto L_1F128F8;
            _Unwind_Resume(x23);
            L_1F128F8:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x23 = x0;
                goto L_1F1288C;
            }
            x23 = x0;
            goto L_1F128EC;
        }

        // RVA: 0x1F113B0 Offset: 0x1F113B0
        private void LoadComponentTypeSprites(EngineASX engine)
        {
            if ((*(0x3B0AB0F) & 1) != 0) {
                x19 = 0x3b0a000;
                x20 = engine;
                x21 = this;
                x22 = &slot("Textures/UI/ComponentBayTypeIcons" /* string literal */);
                x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<Sprite>()));
                goto L_1F1149C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Sprite>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Sprite>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ComponentBayType>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ComponentBayType, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Sprite>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ComponentBayType>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Sprite>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ComponentBayType>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass19_0.<LoadComponentTypeSprites>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass19_0));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<Sprite>()));
            IL2CPP_RUNTIME_CLASS_INIT("Textures/UI/ComponentBayTypeIcons" /* string literal */);
            *(0x3B0AB0F) = 1;
            x19 = 0x3b0a000;
            x22 = &slot("Textures/UI/ComponentBayTypeIcons" /* string literal */);
            x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<Sprite>()));
            L_1F1149C:
            t1 = Pixelfactor.IP.UnityObjectHelper.LoadAll<object>(MEM64(x22));
            if (this.loadedComponentBayTypeIcons == 0) {
                x0 = t1;
                goto L_1F119D0;
            }
            System.Collections.Generic.Dictionary<int, object>.Clear(this.loadedComponentBayTypeIcons);
            if (t1 == 0) {
                x19 = t1;
                goto L_1F119D0;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Sprite>);
                x19 = t1;
                goto L_1F11504;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Sprite>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1F114EC:
            if (MEM64(x10 - 0x8) == x1) goto L_1F11514;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F114EC;
            }
            L_1F11504:
            il2cpp_helper_0xB00148(x19);
            goto L_1F11520;
            L_1F11514:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F11520:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            x19 = t2;
            x27 = &slot(methodof(System.Collections.Generic.Dictionary<int, Sprite>.set_Item()));
            x28 = &slot(typeof(System.Collections.IEnumerator));
            L_1F11548:
            if (x19 == 0) goto L_1F119B4;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_1F1157C;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F11564:
            if (MEM64(x10 - 0x8) == x1) goto L_1F1158C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F11564;
            }
            L_1F1157C:
            il2cpp_helper_0xB00148(x19);
            goto L_1F11598;
            L_1F1158C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F11598:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F118B8;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass19_0));
            if (x0 == 0) goto L_1F119B8;
            System.Object.ctor(x0);
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerator<Sprite>);
                x22 = x0;
                goto L_1F11604;
            }
            x1 = typeof(System.Collections.Generic.IEnumerator<Sprite>);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x22 = x0;
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F115EC:
            if (MEM64(x10 - 0x8) == x1) goto L_1F11614;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F115EC;
            }
            L_1F11604:
            il2cpp_helper_0xB00148(x19);
            goto L_1F11620;
            L_1F11614:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F11620:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            MEM64(x22 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x22 + 0x10), t4);
            if (engine == 0) goto L_1F119BC;
            if (MEM64(x22 + 0x18) != 0) {
                x23 = (x22 + 0x10);
                x24 = MEM64(engine + 0x3D0);
                x25 = MEM64(x22 + 0x18);
                goto L_1F11698;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<ComponentBayType, bool>));
            if (x0 == 0) goto L_1F119CC;
            System.Func<object, bool>.ctor(x0, x22, methodof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass19_0.<LoadComponentTypeSprites>b__0()));
            MEM64((x22 + 0x18)) = x0;
            IL2CPP_WRITE_BARRIER((x22 + 0x18), x0);
            x23 = (x22 + 0x10);
            x24 = MEM64(engine + 0x3D0);
            x25 = x0;
            L_1F11698:
            t5 = System.Linq.Enumerable.Where<object>(x24, x25);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F119C0;
            }
            if (MEM16(MEM64(t5) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ComponentBayType>);
                x22 = t5;
                goto L_1F116F0;
            }
            x0 = t5;
            x1 = typeof(System.Collections.Generic.IEnumerable<ComponentBayType>);
            x10 = (MEM64(MEM64(t5) + 0xB0) + 8);
            x22 = t5;
            x8 = MEM64(t5);
            x9 = MEM16(MEM64(t5) + 0x12A);
            L_1F116D8:
            if (MEM64(x10 - 0x8) == x1) goto L_1F11700;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F116D8;
            }
            L_1F116F0:
            il2cpp_helper_0xB00148(x22);
            goto L_1F1170C;
            L_1F11700:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F1170C:
            t6 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F11878;
            }
            x0 = t6;
            x22 = t6;
            L_1F11720:
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_1F11750;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1F11738:
            if (MEM64(x10 - 0x8) == x1) goto L_1F11760;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F11738;
            }
            L_1F11750:
            il2cpp_helper_0xB00148(x22);
            goto L_1F1176C;
            L_1F11760:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F1176C:
            t7 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F117F8;
            }
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_1F117AC;
            }
            x0 = t7;
            x1 = local_b0;
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1F11794:
            if (MEM64(x10 - 0x8) == x1) goto L_1F117BC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F11794;
            }
            L_1F117AC:
            il2cpp_helper_0xB00148(x22);
            goto L_1F117C8;
            L_1F117BC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F117C8:
            t8 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F11868;
            }
            if (this.loadedComponentBayTypeIcons == 0) {
                x0 = t8;
                goto L_1F11870;
            }
            System.Collections.Generic.Dictionary<int, object>.set_Item(this.loadedComponentBayTypeIcons, MEM32(t8 + 0x18), MEM64(x23));
            goto L_1F11720;
            L_1F117F8:
            if (x22 == 0) {
                x25 = 0;
                goto L_1F11860;
            }
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                x25 = 0;
                goto L_1F11838;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x25 = 0;
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1F11820:
            if (MEM64(x10 - 0x8) == x1) goto L_1F11848;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F11820;
            }
            L_1F11838:
            il2cpp_helper_0xB00148(x22);
            goto L_1F11854;
            L_1F11848:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F11854:
            t9 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t9;
            L_1F11860:
            if (x25 == 0) goto L_1F11548;
            goto L_1F119C4;
            L_1F11868:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F119B4;
            L_1F11870:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F119B4;
            L_1F11878:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F119CC;
            L_1F118B8:
            x20 = 0;
            L_1F118BC:
            if (x19 == 0) goto L_1F11920;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1F118F8;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F118E0:
            if (MEM64(x10 - 0x8) == x1) goto L_1F11908;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F118E0;
            }
            L_1F118F8:
            il2cpp_helper_0xB00148(x19);
            goto L_1F11914;
            L_1F11908:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F11914:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F11920:
            if (x20 != 0) goto L_1F119D4;
            return;
            L_1F119B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F119B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F119BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F119C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F119C4:
            il2cpp_helper_0xAF5570(x25);
            L_1F119CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F119D0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F119D4:
            il2cpp_helper_0xAF5570(x20);
            goto L_1F11A20;
            L_1F11A20:
            if (x1 != 1) {
                x23 = x0;
                goto L_1F11A44;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            x0 = t12;
            x20 = MEM64(t11);
            goto L_1F118BC;
            L_1F11A44:
            if (x19 == 0) {
                x20 = 0;
                goto L_1F11AAC;
            }
            x20 = 0;
            L_1F11A4C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1F11A84;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F11A6C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F11A94;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F11A6C;
            }
            L_1F11A84:
            il2cpp_helper_0xB00148(x19);
            goto L_1F11AA0;
            L_1F11A94:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F11AA0:
            t13 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F11AAC:
            if (x20 != 0) goto L_1F11AB8;
            _Unwind_Resume(x23);
            L_1F11AB8:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x23 = x0;
                goto L_1F11A4C;
            }
            x23 = x0;
            goto L_1F11AAC;
        }

        // RVA: 0x1F11AD0 Offset: 0x1F11AD0
        private void LoadComponentClassSprites(EngineASX engine)
        {
            if ((*(0x3B0AB10) & 1) != 0) {
                x19 = 0x3b0a000;
                x20 = engine;
                x21 = this;
                x22 = &slot("Textures/UI/ComponentIcons" /* string literal */);
                x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<Sprite>()));
                goto L_1F11BBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Sprite>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Sprite>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<ComponentClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<ComponentClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<ComponentClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Sprite>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<ComponentClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Sprite>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass20_0.<LoadComponentClassSprites>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass20_0));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<Sprite>()));
            IL2CPP_RUNTIME_CLASS_INIT("Textures/UI/ComponentIcons" /* string literal */);
            *(0x3B0AB10) = 1;
            x19 = 0x3b0a000;
            x22 = &slot("Textures/UI/ComponentIcons" /* string literal */);
            x23 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<Sprite>()));
            L_1F11BBC:
            t1 = Pixelfactor.IP.UnityObjectHelper.LoadAll<object>(MEM64(x22));
            if (this.loadedComponentClassIcons == 0) {
                x0 = t1;
                goto L_1F120F0;
            }
            System.Collections.Generic.Dictionary<int, object>.Clear(this.loadedComponentClassIcons);
            if (t1 == 0) {
                x19 = t1;
                goto L_1F120F0;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Sprite>);
                x19 = t1;
                goto L_1F11C24;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Sprite>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1F11C0C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F11C34;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F11C0C;
            }
            L_1F11C24:
            il2cpp_helper_0xB00148(x19);
            goto L_1F11C40;
            L_1F11C34:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F11C40:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t2;
            x19 = t2;
            x27 = &slot(methodof(System.Collections.Generic.Dictionary<int, Sprite>.set_Item()));
            x28 = &slot(typeof(System.Collections.IEnumerator));
            L_1F11C68:
            if (x19 == 0) goto L_1F120D4;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_1F11C9C;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F11C84:
            if (MEM64(x10 - 0x8) == x1) goto L_1F11CAC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F11C84;
            }
            L_1F11C9C:
            il2cpp_helper_0xB00148(x19);
            goto L_1F11CB8;
            L_1F11CAC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F11CB8:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F11FD8;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass20_0));
            if (x0 == 0) goto L_1F120D8;
            System.Object.ctor(x0);
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerator<Sprite>);
                x22 = x0;
                goto L_1F11D24;
            }
            x1 = typeof(System.Collections.Generic.IEnumerator<Sprite>);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x22 = x0;
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F11D0C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F11D34;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F11D0C;
            }
            L_1F11D24:
            il2cpp_helper_0xB00148(x19);
            goto L_1F11D40;
            L_1F11D34:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F11D40:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            MEM64(x22 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x22 + 0x10), t4);
            if (engine == 0) goto L_1F120DC;
            if (MEM64(x22 + 0x18) != 0) {
                x23 = (x22 + 0x10);
                x24 = MEM64(engine + 0x3C0);
                x25 = MEM64(x22 + 0x18);
                goto L_1F11DB8;
            }
            il2cpp_helper_0xB0EBB0(typeof(System.Func<ComponentClass, bool>));
            if (x0 == 0) goto L_1F120EC;
            System.Func<object, bool>.ctor(x0, x22, methodof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass20_0.<LoadComponentClassSprites>b__0()));
            MEM64((x22 + 0x18)) = x0;
            IL2CPP_WRITE_BARRIER((x22 + 0x18), x0);
            x23 = (x22 + 0x10);
            x24 = MEM64(engine + 0x3C0);
            x25 = x0;
            L_1F11DB8:
            t5 = System.Linq.Enumerable.Where<object>(x24, x25);
            if (t5 == 0) {
                x0 = t5;
                goto L_1F120E0;
            }
            if (MEM16(MEM64(t5) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<ComponentClass>);
                x22 = t5;
                goto L_1F11E10;
            }
            x0 = t5;
            x1 = typeof(System.Collections.Generic.IEnumerable<ComponentClass>);
            x10 = (MEM64(MEM64(t5) + 0xB0) + 8);
            x22 = t5;
            x8 = MEM64(t5);
            x9 = MEM16(MEM64(t5) + 0x12A);
            L_1F11DF8:
            if (MEM64(x10 - 0x8) == x1) goto L_1F11E20;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F11DF8;
            }
            L_1F11E10:
            il2cpp_helper_0xB00148(x22);
            goto L_1F11E2C;
            L_1F11E20:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F11E2C:
            t6 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                goto L_1F11F98;
            }
            x0 = t6;
            x22 = t6;
            L_1F11E40:
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_1F11E70;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1F11E58:
            if (MEM64(x10 - 0x8) == x1) goto L_1F11E80;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F11E58;
            }
            L_1F11E70:
            il2cpp_helper_0xB00148(x22);
            goto L_1F11E8C;
            L_1F11E80:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F11E8C:
            t7 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_1F11F18;
            }
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_1F11ECC;
            }
            x0 = t7;
            x1 = local_b0;
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1F11EB4:
            if (MEM64(x10 - 0x8) == x1) goto L_1F11EDC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F11EB4;
            }
            L_1F11ECC:
            il2cpp_helper_0xB00148(x22);
            goto L_1F11EE8;
            L_1F11EDC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F11EE8:
            t8 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t8 == 0) {
                x0 = t8;
                goto L_1F11F88;
            }
            if (this.loadedComponentClassIcons == 0) {
                x0 = t8;
                goto L_1F11F90;
            }
            System.Collections.Generic.Dictionary<int, object>.set_Item(this.loadedComponentClassIcons, MEM32(t8 + 0x84), MEM64(x23));
            goto L_1F11E40;
            L_1F11F18:
            if (x22 == 0) {
                x25 = 0;
                goto L_1F11F80;
            }
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                x25 = 0;
                goto L_1F11F58;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x25 = 0;
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1F11F40:
            if (MEM64(x10 - 0x8) == x1) goto L_1F11F68;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F11F40;
            }
            L_1F11F58:
            il2cpp_helper_0xB00148(x22);
            goto L_1F11F74;
            L_1F11F68:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F11F74:
            t9 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t9;
            L_1F11F80:
            if (x25 == 0) goto L_1F11C68;
            goto L_1F120E4;
            L_1F11F88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F120D4;
            L_1F11F90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F120D4;
            L_1F11F98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1F120EC;
            L_1F11FD8:
            x20 = 0;
            L_1F11FDC:
            if (x19 == 0) goto L_1F12040;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1F12018;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F12000:
            if (MEM64(x10 - 0x8) == x1) goto L_1F12028;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F12000;
            }
            L_1F12018:
            il2cpp_helper_0xB00148(x19);
            goto L_1F12034;
            L_1F12028:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F12034:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F12040:
            if (x20 != 0) goto L_1F120F4;
            return;
            L_1F120D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F120D8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F120DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F120E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F120E4:
            il2cpp_helper_0xAF5570(x25);
            L_1F120EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F120F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F120F4:
            il2cpp_helper_0xAF5570(x20);
            goto L_1F12140;
            L_1F12140:
            if (x1 != 1) {
                x23 = x0;
                goto L_1F12164;
            }
            t11 = __cxa_begin_catch(x0);
            t12 = __cxa_end_catch(t11);
            x0 = t12;
            x20 = MEM64(t11);
            goto L_1F11FDC;
            L_1F12164:
            if (x19 == 0) {
                x20 = 0;
                goto L_1F121CC;
            }
            x20 = 0;
            L_1F1216C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1F121A4;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F1218C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F121B4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F1218C;
            }
            L_1F121A4:
            il2cpp_helper_0xB00148(x19);
            goto L_1F121C0;
            L_1F121B4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F121C0:
            t13 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F121CC:
            if (x20 != 0) goto L_1F121D8;
            _Unwind_Resume(x23);
            L_1F121D8:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x23 = x0;
                goto L_1F1216C;
            }
            x23 = x0;
            goto L_1F121CC;
        }

        // RVA: 0x1F10EF4 Offset: 0x1F10EF4
        private void LoadCargoSprites(EngineASX engine)
        {
            local_8 = this;
            if ((*(0x3B0AB11) & 1) != 0) {
                x19 = 0x3b0a000;
                x20 = engine;
                x21 = &slot("Textures/UI/CargoIcons" /* string literal */);
                x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<Sprite>()));
                goto L_1F10FD8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Sprite>.Clear()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Sprite>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Sprite>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Sprite>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass21_0.<LoadCargoSprites>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass21_0));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<Sprite>()));
            IL2CPP_RUNTIME_CLASS_INIT("Textures/UI/CargoIcons" /* string literal */);
            *(0x3B0AB11) = 1;
            x19 = 0x3b0a000;
            x21 = &slot("Textures/UI/CargoIcons" /* string literal */);
            x22 = &slot(methodof(Pixelfactor.IP.UnityObjectHelper.LoadAll<Sprite>()));
            L_1F10FD8:
            t1 = Pixelfactor.IP.UnityObjectHelper.LoadAll<object>(MEM64(x21));
            if (this.loadedCargoIcons == 0) {
                x0 = t1;
                goto L_1F112C0;
            }
            System.Collections.Generic.Dictionary<int, object>.Clear(this.loadedCargoIcons);
            if (t1 == 0) {
                x19 = t1;
                goto L_1F112C0;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Sprite>);
                x19 = t1;
                goto L_1F11044;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<Sprite>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_1F1102C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F11054;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F1102C;
            }
            L_1F11044:
            il2cpp_helper_0xB00148(x19);
            goto L_1F11060;
            L_1F11054:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F11060:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                goto L_1F112C4;
            }
            x0 = t2;
            x19 = t2;
            x21 = &slot(methodof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass21_0.<LoadCargoSprites>b__0()));
            x26 = &slot(typeof(System.Func<CargoClass, bool>));
            x27 = &slot(typeof(System.Collections.IEnumerator));
            x28 = &slot(methodof(System.Linq.Enumerable.FirstOrDefault<CargoClass>()));
            L_1F1109C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x27);
                goto L_1F110CC;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F110B4:
            if (MEM64(x10 - 0x8) == x1) goto L_1F110DC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F110B4;
            }
            L_1F110CC:
            il2cpp_helper_0xB00148(x19);
            goto L_1F110E8;
            L_1F110DC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F110E8:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F11220;
            }
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Engine.EngineResources.<>c__DisplayClass21_0));
            if (x0 == 0) goto L_1F112AC;
            System.Object.ctor(x0);
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerator<Sprite>);
                x22 = x0;
                goto L_1F11154;
            }
            x1 = typeof(System.Collections.Generic.IEnumerator<Sprite>);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x22 = x0;
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F1113C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F11164;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F1113C;
            }
            L_1F11154:
            il2cpp_helper_0xB00148(x19);
            goto L_1F11170;
            L_1F11164:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F11170:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            MEM64(x22 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x22 + 0x10), t4);
            if (engine == 0) goto L_1F112B0;
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_1F112B4;
            System.Func<object, bool>.ctor(x0, x22, MEM64(x21));
            t5 = System.Linq.Enumerable.FirstOrDefault<object>(MEM64(engine + 0x360), x0);
            if (MEM32(local_b0 + 0xE0) != 0) {
                x22 = t5;
                x23 = (x22 + 0x10);
                goto L_1F111E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(local_b0);
            x22 = t5;
            x23 = (x22 + 0x10);
            L_1F111E0:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) {
                x0 = t6;
                goto L_1F1109C;
            }
            if (x22 == 0) {
                x0 = t6;
                goto L_1F112B8;
            }
            if (this.loadedCargoIcons == 0) {
                x0 = this.loadedCargoIcons;
                goto L_1F112BC;
            }
            System.Collections.Generic.Dictionary<int, object>.set_Item(this.loadedCargoIcons, MEM32(x22 + 0x60), MEM64(x23));
            goto L_1F1109C;
            L_1F11220:
            x21 = 0;
            L_1F11224:
            if (x19 == 0) goto L_1F11288;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1F11260;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F11248:
            if (MEM64(x10 - 0x8) == x1) goto L_1F11270;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F11248;
            }
            L_1F11260:
            il2cpp_helper_0xB00148(x19);
            goto L_1F1127C;
            L_1F11270:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F1127C:
            t7 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F11288:
            if (x21 != 0) goto L_1F112C8;
            return;
            L_1F112AC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F112B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F112B4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F112B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F112BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F112C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F112C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1F112C8:
            il2cpp_helper_0xAF5570(x21);
            goto L_1F11304;
            L_1F11304:
            if (x1 != 1) {
                x20 = x0;
                goto L_1F11324;
            }
            t8 = __cxa_begin_catch(x0);
            t9 = __cxa_end_catch(t8);
            x0 = t9;
            x21 = MEM64(t8);
            goto L_1F11224;
            L_1F11324:
            if (x19 == 0) {
                x21 = 0;
                goto L_1F1138C;
            }
            x21 = 0;
            L_1F1132C:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1F11364;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1F1134C:
            if (MEM64(x10 - 0x8) == x1) goto L_1F11374;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1F1134C;
            }
            L_1F11364:
            il2cpp_helper_0xB00148(x19);
            goto L_1F11380;
            L_1F11374:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1F11380:
            t10 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1F1138C:
            if (x21 != 0) goto L_1F11398;
            _Unwind_Resume(x20);
            L_1F11398:
            il2cpp_helper_0xAF5570(x21);
            if (x19 != 0) {
                x20 = x0;
                goto L_1F1132C;
            }
            x20 = x0;
            goto L_1F1138C;
        }

        // RVA: 0x1F0DAA8 Offset: 0x1F0DAA8
        public Sprite GetCargoSpriteOrDefault(CargoClass cargoClass)
        {
            if ((*(0x3B0AB12) & 1) != 0) {
                x19 = this;
                x20 = cargoClass;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F0DAE4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB12) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F0DAE4:
            t1 = Pixelfactor.IP.Engine.EngineResources.GetCargoSprite(this, cargoClass);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F0DB08;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1F0DB08:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F0DB20;
            x20 = this.DefaultCargoIconSprite;
            L_1F0DB20:
            return x20;
        }

        // RVA: 0x1F13C40 Offset: 0x1F13C40
        public Sprite GetComponentBayTypeSprite(ComponentBayType componentBayType)
        {
            if ((*(0x3B0AB13) & 1) != 0) {
                x1 = componentBayType;
                x19 = componentBayType;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F13C88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Sprite>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB13) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F13C88:
            local_8 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F13C9C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F13C9C:
            t1 = UnityEngine.Object.op_Inequality(componentBayType, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F13CEC;
            }
            local_8 = 0;
            if (componentBayType == 0) {
                x0 = 0;
                goto L_1F13CFC;
            }
            if (this.loadedComponentBayTypeIcons == 0) {
                x0 = this.loadedComponentBayTypeIcons;
                goto L_1F13CFC;
            }
            t2 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.loadedComponentBayTypeIcons, MEM32(componentBayType + 0x18), (sp + 8));
            x0 = ((t2 & 1) != 0 ? 0 : 0);
            L_1F13CEC:
            return x0;
            L_1F13CFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F13D00 Offset: 0x1F13D00
        public Sprite GetComponentBayTypeSpriteOrDefault(ComponentBayType componentBayType)
        {
            if ((*(0x3B0AB14) & 1) != 0) {
                x19 = this;
                x20 = componentBayType;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F13D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB14) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F13D3C:
            t1 = Pixelfactor.IP.Engine.EngineResources.GetComponentBayTypeSprite(this, componentBayType);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F13D60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1F13D60:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F13D78;
            x20 = this.DefaultComponentBayTypeSprite;
            L_1F13D78:
            return x20;
        }

        // RVA: 0x1F13B80 Offset: 0x1F13B80
        public Sprite GetCargoSprite(CargoClass cargoClass)
        {
            if ((*(0x3B0AB15) & 1) != 0) {
                x1 = cargoClass;
                x19 = cargoClass;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F13BC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Sprite>.TryGetValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB15) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F13BC8:
            local_8 = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F13BDC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F13BDC:
            t1 = UnityEngine.Object.op_Inequality(cargoClass, 0);
            if ((t1 & 1) == 0) {
                x0 = 0;
                goto L_1F13C2C;
            }
            local_8 = 0;
            if (cargoClass == 0) {
                x0 = 0;
                goto L_1F13C3C;
            }
            if (this.loadedCargoIcons == 0) {
                x0 = this.loadedCargoIcons;
                goto L_1F13C3C;
            }
            t2 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.loadedCargoIcons, MEM32(cargoClass + 0x60), (sp + 8));
            x0 = ((t2 & 1) != 0 ? 0 : 0);
            L_1F13C2C:
            return x0;
            L_1F13C3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F13D8C Offset: 0x1F13D8C
        public Sprite GetComponentSpriteOrDefault(ComponentBase component)
        {
            if ((*(0x3B0AB16) & 1) != 0) {
                x1 = component;
                x19 = this;
                x20 = component;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F13DC8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB16) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F13DC8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F13DD8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F13DD8:
            t1 = UnityEngine.Object.op_Inequality(component, 0);
            if ((t1 & 1) == 0) goto L_1F13E18;
            if (component == 0) {
                x0 = t1;
                goto L_1F13E2C;
            }
            t2 = INDIRECT_CALL(MEM64(MEM64(component) + 0x178))(component, MEM64(MEM64(component) + 0x180), x2, x3, x4, x5, x6, x7);
            return Pixelfactor.IP.Engine.EngineResources.GetComponentClassSpriteOrDefault(this, t2); // tail call
            L_1F13E18:
            return this.DefaultComponentIconSprite;
            L_1F13E2C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F13EBC Offset: 0x1F13EBC
        public Sprite GetBayComponentOrAmmoSprite(ComponentBay componentBay, ComponentClass installedComponentClass)
        {
            if ((*(0x3B0AB17) & 1) != 0) {
                x1 = componentBay;
                x19 = this;
                x2 = installedComponentClass;
                x20 = componentBay;
                x21 = installedComponentClass;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F13EFC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB17) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F13EFC:
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F13F0C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F13F0C:
            t1 = UnityEngine.Object.op_Inequality(componentBay, 0);
            if ((t1 & 1) == 0) goto L_1F13FBC;
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F13F30;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F13F30:
            t2 = UnityEngine.Object.op_Inequality(componentBay, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F13FA0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1F13F54;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1F13F54:
            t3 = UnityEngine.Object.op_Inequality(installedComponentClass, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1F13FA0;
            }
            t4 = Pixelfactor.IP.Engine.EngineResources.GetComponentClassSprite(this, installedComponentClass);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t4;
                goto L_1F13F8C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t4;
            L_1F13F8C:
            t5 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t5 & 1) != 0) goto L_1F13FC0;
            x0 = t5;
            L_1F13FA0:
            if (componentBay == 0) goto L_1F13FD4;
            return Pixelfactor.IP.Engine.EngineResources.GetComponentBayTypeSpriteOrDefault(this, MEM64(componentBay + 0x18)); // tail call
            L_1F13FBC:
            x21 = this.DefaultComponentBayTypeSprite;
            L_1F13FC0:
            return x21;
            L_1F13FD4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F14054 Offset: 0x1F14054
        public Sprite GetBayComponentOrAmmoSprite(ComponentBay componentBay)
        {
            if ((*(0x3B0AB18) & 1) != 0) {
                x1 = componentBay;
                x19 = this;
                x20 = componentBay;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1F1409C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent));
            *(0x3B0AB18) = 1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_1F1409C:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F140AC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F140AC:
            t1 = UnityEngine.Object.op_Inequality(componentBay, 0);
            if ((t1 & 1) == 0) goto L_1F14140;
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F140D0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F140D0:
            t2 = UnityEngine.Object.op_Inequality(componentBay, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F14158;
            }
            if (componentBay == 0) {
                x0 = t2;
                goto L_1F14298;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = MEM64(componentBay + 0x38);
                goto L_1F140FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = MEM64(componentBay + 0x38);
            L_1F140FC:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) goto L_1F1415C;
            if (MEM64(componentBay + 0x38) == 0) goto L_1F14138;
            if (MEM8(MEM64(MEM64(componentBay + 0x38)) + 0x12C) >= MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C)) {
                x10 = MEM64(MEM64(componentBay + 0x38));
                x11 = MEM8(typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent) + 0x12C);
                x8 = MEM64(componentBay + 0x38);
                x9 = typeof(Pixelfactor.IP.Engine.UnitComponents.ProjectileTurretComponent);
                goto L_1F14174;
            }
            L_1F14138:
            x21 = 0;
            goto L_1F14188;
            L_1F14140:
            x21 = this.DefaultComponentBayTypeSprite;
            L_1F14144:
            return x21;
            L_1F14158:
            if (componentBay == 0) goto L_1F14298;
            L_1F1415C:
            return Pixelfactor.IP.Engine.EngineResources.GetComponentBayTypeSpriteOrDefault(this, MEM64(componentBay + 0x18)); // tail call
            L_1F14174:
            x21 = (MEM64((MEM64(x10 + 0xC8) + x11) - 0x8) == x9 ? x8 : 0);
            L_1F14188:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1F14198;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1F14198:
            t4 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t4 & 1) == 0) goto L_1F14248;
            if (x21 == 0) {
                x0 = t4;
                goto L_1F14298;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(x21 + 0x80);
                goto L_1F141C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(x21 + 0x80);
            L_1F141C4:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) goto L_1F14248;
            if (MEM64(x21 + 0x80) == 0) {
                x0 = t5;
                goto L_1F14298;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(MEM64(x21 + 0x80) + 0x38);
                goto L_1F141F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(MEM64(x21 + 0x80) + 0x38);
            L_1F141F4:
            t6 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t6 & 1) == 0) goto L_1F14248;
            if (MEM64(x21 + 0x80) == 0) {
                x0 = t6;
                goto L_1F14298;
            }
            t7 = Pixelfactor.IP.Engine.EngineResources.GetCargoSprite(this, MEM64(MEM64(x21 + 0x80) + 0x38));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t7;
                goto L_1F14234;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t7;
            L_1F14234:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) != 0) goto L_1F14144;
            L_1F14248:
            if (MEM64(componentBay + 0x38) == 0) {
                x0 = MEM64(componentBay + 0x38);
                goto L_1F14298;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(MEM64(componentBay + 0x38)) + 0x178))(MEM64(componentBay + 0x38), MEM64(MEM64(MEM64(componentBay + 0x38)) + 0x180), x2, x3, x4, x5, x6, x7);
            t10 = Pixelfactor.IP.Engine.EngineResources.GetComponentClassSprite(this, t9);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x21 = t10;
                goto L_1F14280;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x21 = t10;
            L_1F14280:
            t11 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t11 & 1) != 0) goto L_1F14144;
            goto L_1F1415C;
            L_1F14298:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F1429C Offset: 0x1F1429C
        public Sprite GetUnitClassThumbnailIconSpriteOrDefault(UnitClass unitClass)
        {
            if ((*(0x3B0AB19) & 1) != 0) {
                x0 = this;
                x1 = unitClass;
                x19 = this;
                x20 = unitClass;
                goto L_1F142D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Sprite>.TryGetValue()));
            *(0x3B0AB19) = 1;
            L_1F142D0:
            local_8 = 0;
            if (unitClass == 0) goto L_1F1431C;
            if (this.loadedUnitThumbnailSprites == 0) {
                x0 = this.loadedUnitThumbnailSprites;
                goto L_1F1431C;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.loadedUnitThumbnailSprites, MEM32(unitClass + 0xC4), (sp + 8));
            return MEM64(((t1 & 1) != 0 ? (sp + 8) : (this + 0x60)));
            L_1F1431C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F14320 Offset: 0x1F14320
        public Sprite GetUnitClassRenderSpriteOrDefault(UnitClass unitClass)
        {
            if ((*(0x3B0AB1A) & 1) != 0) {
                x0 = this;
                x1 = unitClass;
                x19 = this;
                x20 = unitClass;
                goto L_1F14354;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Sprite>.TryGetValue()));
            *(0x3B0AB1A) = 1;
            L_1F14354:
            local_8 = 0;
            if (unitClass == 0) goto L_1F143A0;
            if (this.loadedUnitRenderSprites == 0) {
                x0 = this.loadedUnitRenderSprites;
                goto L_1F143A0;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.loadedUnitRenderSprites, MEM32(unitClass + 0xC4), (sp + 8));
            return MEM64(((t1 & 1) != 0 ? (sp + 8) : (this + 0x68)));
            L_1F143A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F143A4 Offset: 0x1F143A4
        public Sprite GetUnitClassIconSpriteOrDefault(UnitClass unitClass)
        {
            if ((*(0x3B0AB1B) & 1) != 0) {
                x0 = this;
                x1 = unitClass;
                x19 = this;
                x20 = unitClass;
                goto L_1F143D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Sprite>.TryGetValue()));
            *(0x3B0AB1B) = 1;
            L_1F143D8:
            local_8 = 0;
            if (unitClass == 0) goto L_1F14424;
            if (this.loadedUnitIconSprites == 0) {
                x0 = this.loadedUnitIconSprites;
                goto L_1F14424;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.loadedUnitIconSprites, MEM32(unitClass + 0xC4), (sp + 8));
            return MEM64(((t1 & 1) != 0 ? (sp + 8) : (this + 0x68)));
            L_1F14424:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F13FD8 Offset: 0x1F13FD8
        public Sprite GetComponentClassSprite(ComponentClass componentClass)
        {
            if ((*(0x3B0AB1C) & 1) != 0) {
                x0 = this;
                x1 = componentClass;
                x19 = componentClass;
                x20 = this;
                goto L_1F1400C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Sprite>.TryGetValue()));
            *(0x3B0AB1C) = 1;
            L_1F1400C:
            local_8 = 0;
            if (componentClass == 0) goto L_1F14050;
            if (this.loadedComponentClassIcons == 0) {
                x0 = this.loadedComponentClassIcons;
                goto L_1F14050;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.loadedComponentClassIcons, MEM32(componentClass + 0x84), (sp + 8));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_1F14050:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F14428 Offset: 0x1F14428
        public Sprite GetComponentClassOrBaySpriteOrDefault(ComponentClass componentClass)
        {
            if ((*(0x3B0AB1D) & 1) != 0) {
                x19 = this;
                x20 = componentClass;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F14464;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB1D) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F14464:
            t1 = Pixelfactor.IP.Engine.EngineResources.GetComponentClassSprite(this, componentClass);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t1;
                goto L_1F14488;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t1;
            L_1F14488:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1F144B0;
            }
            return x21;
            L_1F144B0:
            if (componentClass == 0) goto L_1F144CC;
            return Pixelfactor.IP.Engine.EngineResources.GetComponentBayTypeSpriteOrDefault(this, MEM64(componentClass + 0x38)); // tail call
            L_1F144CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F13E30 Offset: 0x1F13E30
        public Sprite GetComponentClassSpriteOrDefault(ComponentClass componentClass)
        {
            if ((*(0x3B0AB1E) & 1) != 0) {
                x19 = this;
                x20 = componentClass;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_1F13E6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB1E) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_1F13E6C:
            t1 = Pixelfactor.IP.Engine.EngineResources.GetComponentClassSprite(this, componentClass);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1F13E90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1F13E90:
            t2 = UnityEngine.Object.op_Equality(x20, 0);
            if ((t2 & 1) == 0) goto L_1F13EA8;
            x20 = this.DefaultComponentIconSprite;
            L_1F13EA8:
            return x20;
        }

        // RVA: 0x1F144D0 Offset: 0x1F144D0
        public Sprite GetUnitThumbnailSpriteOrCargoClassSprite(Unit unit)
        {
            if ((*(0x3B0AB1F) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = this;
                x20 = unit;
                goto L_1F14504;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0AB1F) = 1;
            L_1F14504:
            if (unit == 0) goto L_1F145A0;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(unit + 0x80);
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1F14524;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(unit + 0x80);
            x22 = &slot(typeof(UnityEngine.Object));
            L_1F14524:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) goto L_1F14588;
            if (MEM64(unit + 0x80) == 0) {
                x0 = t1;
                goto L_1F145A0;
            }
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(MEM64(unit + 0x80) + 0x18);
                goto L_1F14554;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(MEM64(unit + 0x80) + 0x18);
            L_1F14554:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1F14588;
            if (MEM64(unit + 0x80) == 0) {
                x0 = t2;
                goto L_1F145A0;
            }
            return Pixelfactor.IP.Engine.EngineResources.GetCargoSpriteOrDefault(this, MEM64(MEM64(unit + 0x80) + 0x18)); // tail call
            L_1F14588:
            return Pixelfactor.IP.Engine.EngineResources.GetUnitClassThumbnailIconSpriteOrDefault(this, MEM64(unit + 0xE0)); // tail call
            L_1F145A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F145A4 Offset: 0x1F145A4
        public void .ctor()
        {
            if ((*(0x3B0AB20) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<string, GameObject>));
                goto L_1F14600;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<string, GameObject>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, Sprite>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<string, GameObject>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, Sprite>));
            *(0x3B0AB20) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<string, GameObject>));
            L_1F14600:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_1F14748;
            System.Collections.Generic.Dictionary<object, object>.ctor(x0);
            this.loadedActiveUnits = x0;
            IL2CPP_WRITE_BARRIER((this + 0x18), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, Sprite>));
            if (x0 == 0) goto L_1F14748;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.loadedUnitThumbnailSprites = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, Sprite>));
            if (x0 == 0) goto L_1F14748;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.loadedUnitRenderSprites = x0;
            IL2CPP_WRITE_BARRIER((this + 0x28), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, Sprite>));
            if (x0 == 0) goto L_1F14748;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.loadedUnitIconSprites = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, Sprite>));
            if (x0 == 0) goto L_1F14748;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.loadedCargoIcons = x0;
            IL2CPP_WRITE_BARRIER((this + 0x38), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, Sprite>));
            if (x0 == 0) goto L_1F14748;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.loadedComponentClassIcons = x0;
            IL2CPP_WRITE_BARRIER((this + 0x40), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.Dictionary<int, Sprite>));
            if (x0 == 0) goto L_1F14748;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0);
            this.loadedComponentBayTypeIcons = x0;
            IL2CPP_WRITE_BARRIER((this + 0x48), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_1F14748:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
