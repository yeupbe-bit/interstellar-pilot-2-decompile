// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI.Screens.Test
// TypeDefIndex: 460
// ============================================================================
namespace Pixelfactor.IP.UI.Screens.Test
{
    public class SpawnCargoContainerOptions : MonoBehaviour
    {
        // ---- Fields ----
        public float SliderPower; // 0x18
        public int MinQuantity; // 0x1C
        public int MaxQuantity; // 0x20
        public TargetFactionOptions TargetFactionOptions; // 0x28
        public Transform ButtonsTransform; // 0x30
        public Button ButtonPrefab; // 0x38
        public Slider QuantitySlider; // 0x40
        public TextMeshProUGUI CountSliderText; // 0x48
        public Vector2 PreferredButtonSize; // 0x50

        // ---- Methods ----

        // RVA: 0x21A0908 Offset: 0x21A0908
        public int get_SpawnQuantity()
        {
            if (this.QuantitySlider == 0) {
                x0 = this.QuantitySlider;
                goto L_21A09C0;
            }
            t1 = INDIRECT_CALL(MEM64(MEM64(this.QuantitySlider) + 0x418))(this.QuantitySlider, MEM64(MEM64(this.QuantitySlider) + 0x420), x2, x3, x4, x5, x6, x7);
            t2 = powf(f0, this.SliderPower);
            if (*(0x3B0729D) != 0) {
                f8 = (float)(this.MinQuantity);
                f9 = (((float)(this.MaxQuantity) - (float)(this.MinQuantity)) * (t2 >= 0 ? min(t2, ?) : 0));
                goto L_21A097C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = (float)(this.MinQuantity);
            f9 = (((float)(this.MaxQuantity) - (float)(this.MinQuantity)) * (t2 >= 0 ? min(t2, ?) : 0));
            L_21A097C:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f9 + f8);
                goto L_21A0998;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f9 + f8);
            L_21A0998:
            return (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9);
            L_21A09C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A09C4 Offset: 0x21A09C4
        private void Awake()
        {
            if ((*(0x3B0C27E) & 1) != 0) {
                x19 = this;
                goto L_21A0A08;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.<Awake>b__11_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction<float>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Events.UnityEvent<float>.AddListener()));
            *(0x3B0C27E) = 1;
            L_21A0A08:
            Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.CreateButtons(this);
            Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.RefreshQuantitySldierText(this);
            if (this.QuantitySlider == 0) goto L_21A0A84;
            il2cpp_helper_0xB0EBB0(typeof(UnityEngine.Events.UnityAction<float>));
            if (x0 == 0) goto L_21A0A84;
            UnityEngine.Events.UnityAction<float>.ctor(x0, this, methodof(Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.<Awake>b__11_0()));
            if (MEM64(this.QuantitySlider + 0x120) == 0) goto L_21A0A84;
            UnityEngine.Events.UnityEvent<float>.AddListener(MEM64(this.QuantitySlider + 0x120), x0);
            if (this.TargetFactionOptions == 0) {
                x0 = this.TargetFactionOptions;
                goto L_21A0A84;
            }
            Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.Refresh(this.TargetFactionOptions); // tail call
            return;
            L_21A0A84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A0E58 Offset: 0x21A0E58
        private void RefreshQuantitySldierText()
        {
            t1 = Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.get_SpawnQuantity(this);
            local_c = t1;
            t2 = System.Int32.ToString((sp + 12));
            if (this.CountSliderText == 0) {
                x0 = t2;
                goto L_21A0EA0;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(this.CountSliderText) + 0x558))(this.CountSliderText, t2, MEM64(MEM64(this.CountSliderText) + 0x560), x3, x4, x5, x6, x7);
            return;
            L_21A0EA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A0A88 Offset: 0x21A0A88
        private void CreateButtons()
        {
            if ((*(0x3B0C27F) & 1) != 0) {
                x0 = this;
                x19 = 0x3b0c000;
                x20 = this;
                goto L_21A0B0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<CargoClass>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.<>c__DisplayClass13_0.<CreateButtons>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.<>c__DisplayClass13_0));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Events.UnityAction));
            *(0x3B0C27F) = 1;
            x19 = 0x3b0c000;
            L_21A0B0C:
            t1 = Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.GetSpawnableCargoClasses(x0);
            if (t1 == 0) {
                x0 = t1;
                goto L_21A0D84;
            }
            if (MEM16(MEM64(t1) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<CargoClass>);
                x19 = t1;
                goto L_21A0B50;
            }
            x0 = t1;
            x1 = typeof(System.Collections.Generic.IEnumerable<CargoClass>);
            x10 = (MEM64(MEM64(t1) + 0xB0) + 8);
            x19 = t1;
            x8 = MEM64(t1);
            x9 = MEM16(MEM64(t1) + 0x12A);
            L_21A0B38:
            if (MEM64(x10 - 0x8) == x1) goto L_21A0B60;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21A0B38;
            }
            L_21A0B50:
            il2cpp_helper_0xB00148(x19);
            goto L_21A0B6C;
            L_21A0B60:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21A0B6C:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t2 == 0) {
                x0 = t2;
                x19 = t2;
                x24 = &slot(typeof(System.IDisposable));
                goto L_21A0D88;
            }
            x0 = t2;
            x19 = t2;
            x24 = &slot(typeof(System.IDisposable));
            x25 = &slot(typeof(System.Collections.IEnumerator));
            x26 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.<>c__DisplayClass13_0));
            x27 = &slot(typeof(System.Collections.Generic.IEnumerator<CargoClass>));
            x28 = &slot(typeof(UnityEngine.Events.UnityAction));
            L_21A0BB0:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_21A0BE0;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21A0BC8:
            if (MEM64(x10 - 0x8) == x1) goto L_21A0BF0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21A0BC8;
            }
            L_21A0BE0:
            il2cpp_helper_0xB00148(x19);
            goto L_21A0BFC;
            L_21A0BF0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21A0BFC:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_21A0CF4;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x26));
            if (x0 == 0) goto L_21A0D74;
            System.Object.ctor(x0);
            MEM64(x0 + 0x18) = this;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), this);
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x27);
                x21 = x0;
                goto L_21A0C68;
            }
            x1 = MEM64(x27);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x21 = x0;
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21A0C50:
            if (MEM64(x10 - 0x8) == x1) goto L_21A0C78;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21A0C50;
            }
            L_21A0C68:
            il2cpp_helper_0xB00148(x19);
            goto L_21A0C84;
            L_21A0C78:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21A0C84:
            t4 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            MEM64(x21 + 0x10) = t4;
            IL2CPP_WRITE_BARRIER((x21 + 0x10), t4);
            t5 = Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.CreateButtonForCargoClass(this, MEM64((x21 + 0x10)));
            if (t5 == 0) {
                x0 = t5;
                goto L_21A0D78;
            }
            il2cpp_helper_0xB0EBB0(MEM64(x28));
            if (x0 == 0) goto L_21A0D7C;
            UnityEngine.Events.UnityAction.ctor(x0, x21, local_b0);
            if (MEM64(t5 + 0xF8) == 0) goto L_21A0D80;
            UnityEngine.Events.UnityEvent.AddListener(MEM64(t5 + 0xF8), x0);
            goto L_21A0BB0;
            L_21A0CF4:
            x20 = 0;
            L_21A0CF8:
            if (x19 == 0) goto L_21A0D54;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21A0D2C;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21A0D14:
            if (MEM64(x10 - 0x8) == x1) goto L_21A0D3C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21A0D14;
            }
            L_21A0D2C:
            il2cpp_helper_0xB00148(x19);
            goto L_21A0D48;
            L_21A0D3C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21A0D48:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21A0D54:
            if (x20 != 0) goto L_21A0D8C;
            return;
            L_21A0D74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A0D78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A0D7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A0D80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A0D84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A0D88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A0D8C:
            il2cpp_helper_0xAF5570(x20);
            goto L_21A0DB8;
            L_21A0DB8:
            if (x1 != 1) goto L_21A0DD0;
            t7 = __cxa_begin_catch(x0);
            t8 = __cxa_end_catch(t7);
            x0 = t8;
            x20 = MEM64(t7);
            goto L_21A0CF8;
            L_21A0DD0:
            if (x19 == 0) {
                x20 = 0;
                x21 = x0;
                goto L_21A0E34;
            }
            x20 = 0;
            x21 = x0;
            L_21A0DDC:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_21A0E0C;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_21A0DF4:
            if (MEM64(x10 - 0x8) == x1) goto L_21A0E1C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_21A0DF4;
            }
            L_21A0E0C:
            il2cpp_helper_0xB00148(x19);
            goto L_21A0E28;
            L_21A0E1C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_21A0E28:
            t9 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_21A0E34:
            if (x20 != 0) goto L_21A0E40;
            _Unwind_Resume(x21);
            L_21A0E40:
            il2cpp_helper_0xAF5570(x20);
            if (x19 != 0) {
                x21 = x0;
                goto L_21A0DDC;
            }
            x21 = x0;
            goto L_21A0E34;
        }

        // RVA: 0x21A12F8 Offset: 0x21A12F8
        private Unit TrySpawnCargoContainer(CargoClass cargoClass, int quantity, out Faction spawnFaction)
        {
            if ((*(0x3B0C280) & 1) != 0) {
                x19 = spawnFaction;
                x2 = quantity;
                x20 = cargoClass;
                x21 = this;
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x3 = spawnFaction;
                goto L_21A1348;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0C280) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A1348:
            MEM64(spawnFaction) = 0;
            IL2CPP_WRITE_BARRIER(spawnFaction, 0);
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_21A1368;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_21A1368:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_21A1388;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_21A1388:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_21A139C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_21A139C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A15A4;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnit(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t1;
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_21A13CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t1;
            x23 = &slot(typeof(UnityEngine.Object));
            L_21A13CC:
            t2 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t2 & 1) != 0) goto L_21A1588;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_21A13F0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_21A13F0:
            if (MEM8(x25 + 0x7FB) != 0) goto L_21A140C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_21A140C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_21A1420;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_21A1420:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21A15A8;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
                goto L_21A1440;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x2C8);
            L_21A1440:
            t3 = UnityEngine.Object.op_Equality(x22, 0);
            if ((t3 & 1) != 0) goto L_21A1588;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_21A1464;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_21A1464:
            if (MEM8(x25 + 0x7FB) != 0) goto L_21A1480;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_21A1480:
            if (MEM32(MEM64(x24) + 0xE0) == 0) {
                x0 = MEM64(x24);
                goto L_21A1498;
            }
            x0 = MEM64(x24);
            x22 = MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10);
            goto L_21A14CC;
            L_21A1498:
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            if (MEM8(x25 + 0x7FB) != 0) {
                x0 = MEM64(x24);
                x22 = MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10);
                goto L_21A14CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            x0 = typeof(Pixelfactor.IP.Engine.EngineASX);
            x22 = MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10);
            L_21A14CC:
            if (MEM32(x0 + 0xE0) != 0) goto L_21A14DC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x24);
            L_21A14DC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21A15E0;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.get_LocalUnitSector(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (x22 == 0) {
                x0 = t4;
                x1 = t4;
                goto L_21A15E4;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.CanSpawnUnitsInSector(x22, t4, 4, 1);
            if ((t5 & 1) == 0) goto L_21A15E8;
            if (this.TargetFactionOptions == 0) {
                x0 = t5;
                goto L_21A1604;
            }
            t6 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.get_Ownership(this.TargetFactionOptions);
            t7 = Pixelfactor.IP.UI.Screens.Test.TargetFactionOptions.GetOrCreateTargetFaction(this.TargetFactionOptions, t6);
            MEM64(spawnFaction) = t7;
            IL2CPP_WRITE_BARRIER(spawnFaction, t7);
            t8 = Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.get_SpawnQuantity(this);
            if (t8 <= 0) goto L_21A1758;
            t9 = Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.get_SpawnQuantity(this);
            t10 = Pixelfactor.IP.Testing.Spawning.SpawnUtils.SpawnCargoContainerNearLocalUnit(cargoClass, t9, 0);
            if (t10 == 0) {
                x0 = t10;
                goto L_21A1608;
            }
            Pixelfactor.IP.Engine.Unit.set_Faction(t10, MEM64(spawnFaction));
            x20 = t10;
            goto L_21A175C;
            L_21A1588:
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 != 0) {
                x19 = x0;
                goto L_21A15AC;
            }
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x19 = x0;
            L_21A15A4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A15A8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A15AC:
            il2cpp_helper_0xB0E95C("Cannot determine location to spawn" /* string literal */);
            System.Exception.ctor(x19, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.TrySpawnCargoContainer()));
            il2cpp_helper_0xB0EA70(x19);
            L_21A15E0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A15E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A15E8:
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EBB0(x0);
            if (x0 != 0) {
                x19 = x0;
                goto L_21A160C;
            }
            IL2CPP_THROW_NULL_REFERENCE(x0);
            x19 = x0;
            L_21A1604:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A1608:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A160C:
            il2cpp_helper_0xB0E95C("Cannnot spawn: too many units in sector" /* string literal */);
            System.Exception.ctor(x19, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.TrySpawnCargoContainer()));
            il2cpp_helper_0xB0EA70(x19);
            goto L_21A1688;
            L_21A1688:
            if (x1 != 1) {
                x19 = x0;
                goto L_21A17A0;
            }
            t11 = __cxa_begin_catch(x0);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x19 = t11;
                goto L_21A1778;
            }
            t12 = __cxa_end_catch(x0);
            if (*(0x3B067FC) != 0) {
                x0 = t12;
                x19 = MEM64(t11);
                goto L_21A16E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.UIController));
            *(0x3B067FC) = 1;
            x19 = MEM64(t11);
            L_21A16E4:
            if (x19 == 0) goto L_21A1774;
            t13 = INDIRECT_CALL(MEM64(MEM64(x19) + 0x188))(x19, MEM64(MEM64(x19) + 0x190), x2, x3, x4, x5, x6, x7);
            if (MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)) == 0) {
                x0 = t13;
                goto L_21A1774;
            }
            Pixelfactor.IP.UI.UIController.ShowMessageBox(MEM64(MEM64(typeof(Pixelfactor.IP.UI.UIController) + 0xB8)), t13, 1, 0, 2, 0, 0x202);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) goto L_21A174C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_21A174C:
            UnityEngine.Debug.LogException(x19);
            L_21A1758:
            x20 = 0;
            L_21A175C:
            return x20;
            L_21A1774:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_21A1778:
            t14 = __cxa_allocate_exception(8);
            MEM64(t14) = MEM64(x19);
            t15 = __cxa_throw(t14);
            __cxa_end_catch(t15);
            x19 = t15;
            L_21A17A0:
            t16 = _Unwind_Resume(x19);
            il2cpp_helper_0x8B290C(t16);
        }

        // RVA: 0x21A10D4 Offset: 0x21A10D4
        private Button CreateButtonForCargoClass(CargoClass cargoClass)
        {
            if ((*(0x3B0C281) & 1) != 0) {
                x1 = cargoClass;
                x19 = cargoClass;
                x20 = this;
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_21A1150;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponentInChildren<LayoutElement>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Object.Instantiate<Button>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.TransformExtensions.GetComponentInImmediateChildren<Image>()));
            IL2CPP_RUNTIME_CLASS_INIT("{0}\n<size=75%>ID: {1}" /* string literal */);
            *(0x3B0C281) = 1;
            x21 = &slot(typeof(UnityEngine.Object));
            L_21A1150:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = this.ButtonPrefab;
                x22 = &slot(methodof(UnityEngine.Object.Instantiate<Button>()));
                goto L_21A116C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = this.ButtonPrefab;
            x22 = &slot(methodof(UnityEngine.Object.Instantiate<Button>()));
            L_21A116C:
            t1 = UnityEngine.Object.Instantiate<object>(x21);
            if (t1 == 0) {
                x0 = t1;
                goto L_21A12F4;
            }
            t2 = UnityEngine.Component.get_transform(t1);
            if (t2 == 0) {
                x0 = t2;
                goto L_21A12F4;
            }
            UnityEngine.Transform.SetParent(t2, this.ButtonsTransform);
            t3 = UnityEngine.Component.get_transform(t1);
            if (*(0x3B07B17) != 0) {
                x0 = t3;
                x21 = t1;
                x22 = t3;
                goto L_21A11C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Vector3));
            *(0x3B07B17) = 1;
            x21 = t1;
            x22 = t3;
            L_21A11C8:
            if (x22 == 0) goto L_21A12F4;
            UnityEngine.Transform.set_localScale(x22, 0);
            if (cargoClass == 0) goto L_21A12F4;
            local_c = MEM32(cargoClass + 0x60);
            il2cpp_helper_0xB0EA88(typeof(int));
            t4 = System.String.Format("{0}\n<size=75%>ID: {1}" /* string literal */, MEM64(cargoClass + 0x30), x0);
            Pixelfactor.IP.UI.Extensions.ButtonExtensions.SetText(x21, t4);
            t5 = UnityEngine.Component.GetComponentInChildren<object>(x21);
            if (t5 == 0) {
                x0 = t5;
                goto L_21A12F4;
            }
            t6 = INDIRECT_CALL(MEM64(MEM64(t5) + 0x378))(t5, MEM64(MEM64(t5) + 0x380), x2, x3, x4, x5, x6, x7);
            t7 = INDIRECT_CALL(MEM64(MEM64(t5) + 0x398))(t5, MEM64(MEM64(t5) + 0x3A0), x2, x3, x4, x5, x6, x7);
            t8 = UnityEngine.Component.get_transform(x21);
            t9 = Pixelfactor.IP.TransformExtensions.GetComponentInImmediateChildren<object>(t8);
            t10 = UnityEngine.Object.op_Inequality(t9, 0);
            if ((t10 & 1) == 0) goto L_21A12DC;
            t11 = Pixelfactor.IP.Engine.CargoClass.GetCargoSpriteOrDefault(cargoClass);
            if (t9 == 0) {
                x0 = t11;
                goto L_21A12F4;
            }
            UnityEngine.UI.Image.set_sprite(t9, t11);
            L_21A12DC:
            return x21;
            L_21A12F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A0EA4 Offset: 0x21A0EA4
        private IEnumerable<CargoClass> GetSpawnableCargoClasses()
        {
            if ((*(0x3B0C282) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_21A0F2C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<CargoClass, string>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<CargoClass>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, string>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<CargoClass, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.<>c.<GetSpawnableCargoClasses>b__16_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.<>c.<GetSpawnableCargoClasses>b__16_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.<>c));
            *(0x3B0C282) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_21A0F2C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_21A0F3C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_21A0F3C:
            if (*(0x3B067FB) != 0) goto L_21A0F5C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_21A0F5C:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_21A0F70;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_21A0F70:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_21A10C8;
            if (MEM32(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.<>c) + 0xE0) != 0) {
                x0 = typeof(Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.<>c);
                x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360);
                x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.<>c));
                goto L_21A0F9C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.<>c));
            x0 = typeof(Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.<>c);
            x19 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x360);
            x22 = &slot(typeof(Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.<>c));
            L_21A0F9C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x8);
                goto L_21A1004;
            }
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<CargoClass, bool>));
                goto L_21A0FC0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x0 = MEM64(x22);
            x20 = &slot(typeof(System.Func<CargoClass, bool>));
            L_21A0FC0:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21A10C8;
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x0 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.<>c.<GetSpawnableCargoClasses>b__16_0()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x8), x0);
            x20 = x0;
            L_21A1004:
            t1 = System.Linq.Enumerable.Where<object>(x19, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x19 = t1;
                x8 = MEM64(x22);
                goto L_21A1038;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x19 = t1;
            x8 = MEM64(x22);
            L_21A1038:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x20 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_21A10A4;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x20 = &slot(typeof(System.Func<CargoClass, string>));
                goto L_21A1060;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x20 = &slot(typeof(System.Func<CargoClass, string>));
            x8 = MEM64(x22);
            L_21A1060:
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_21A10C8;
            System.Func<object, object>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.<>c.<GetSpawnableCargoClasses>b__16_1()));
            MEM64(MEM64(MEM64(x22) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x22) + 0xB8) + 0x10), x0);
            x20 = x0;
            L_21A10A4:
            return System.Linq.Enumerable.OrderBy<object, object>(x19, x20); // tail call
            L_21A10C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21A17C8 Offset: 0x21A17C8
        public void .ctor()
        {
            this.SliderPower = 0x40800000;
            this.MinQuantity = *(0x2B453F8);
            this.PreferredButtonSize = *(0x2B45400);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }

        // RVA: 0x21A17F0 Offset: 0x21A17F0
        private void <Awake>b__11_0(float value)
        {
            Pixelfactor.IP.UI.Screens.Test.SpawnCargoContainerOptions.RefreshQuantitySldierText(this); // tail call
            return;
        }
    }
}
