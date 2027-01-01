// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Scenarios
// TypeDefIndex: 986
// ============================================================================
namespace Pixelfactor.IP.Scenarios
{
    public class FactionSpawner : MonoBehaviour
    {
        // ---- Fields ----
        public FactionSpawnerSettings Settings; // 0x18
        private double nextFactionSpawnTime; // 0x20
        private double nextFreelancerSpawnTime; // 0x28
        private FactionSpawner.FactionTypeSpawnSettings compiledFactionTypeSpawnSettings; // 0x30

        // ---- Methods ----

        // RVA: 0x1ED2B94 Offset: 0x1ED2B94
        public void CompileFactionTypeSettings(WorldBase worldBase)
        {
            if ((*(0x3B0A8AD) & 1) != 0) {
                x19 = 0x3b0a000;
                x20 = worldBase;
                x21 = this;
                goto L_1ED2C58;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.Common.Factions.FactionFreelancerType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.Factions.FactionFreelancerType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.FactionSpawner.FactionTypeSpawnSettings));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.Common.Factions.FactionType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.Factions.FactionType));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<FactionType>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionTypeSpawnSetting>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            *(0x3B0A8AD) = 1;
            x19 = 0x3b0a000;
            L_1ED2C58:
            this.compiledFactionTypeSpawnSettings = 0;
            IL2CPP_WRITE_BARRIER((this + 0x30), 0);
            if (worldBase == 0) {
                x21 = (this + 0x30);
                goto L_1ED3288;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x19 = MEM64(worldBase + 0x160);
                x21 = (this + 0x30);
                goto L_1ED2C88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x19 = MEM64(worldBase + 0x160);
            x21 = (this + 0x30);
            L_1ED2C88:
            t1 = UnityEngine.Object.op_Inequality(x19, 0);
            if ((t1 & 1) == 0) goto L_1ED31D8;
            if (MEM64(worldBase + 0x160) == 0) {
                x0 = t1;
                goto L_1ED3288;
            }
            if (MEM64(MEM64(worldBase + 0x160) + 0x18) == 0) goto L_1ED31D8;
            if (MEM32(MEM64(MEM64(worldBase + 0x160) + 0x18) + 0x18) < 1) goto L_1ED31D8;
            il2cpp_helper_0xB0EBB0(typeof(Pixelfactor.IP.Scenarios.FactionSpawner.FactionTypeSpawnSettings));
            if (x0 == 0) goto L_1ED3288;
            Pixelfactor.IP.Scenarios.FactionSpawner.FactionTypeSpawnSettings.ctor(x0);
            MEM64(x21) = x0;
            IL2CPP_WRITE_BARRIER(x21, x0);
            if (MEM32(typeof(System.Type) + 0xE0) != 0) {
                x19 = typevar(Pixelfactor.IP.Common.Factions.FactionType);
                x26 = &slot(typeof(System.Enum));
                goto L_1ED2D10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x19 = typevar(Pixelfactor.IP.Common.Factions.FactionType);
            x26 = &slot(typeof(System.Enum));
            L_1ED2D10:
            t2 = System.Type.GetTypeFromHandle(x19);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x19 = t2;
                goto L_1ED2D34;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x19 = t2;
            L_1ED2D34:
            t3 = System.Enum.GetValues(x19);
            if (t3 == 0) {
                x0 = t3;
                goto L_1ED3288;
            }
            t4 = System.Array.GetEnumerator(t3);
            if (t4 == 0) {
                x0 = t4;
                x19 = t4;
                x25 = &slot(typeof(System.IDisposable));
                goto L_1ED328C;
            }
            x0 = t4;
            x19 = t4;
            x25 = &slot(typeof(System.IDisposable));
            x27 = &slot(typeof(Pixelfactor.IP.Common.Factions.FactionFreelancerType));
            x28 = &slot(typeof(System.Collections.IEnumerator));
            L_1ED2D74:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_1ED2DA4;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1ED2D8C:
            if (MEM64(x10 - 0x8) == x1) goto L_1ED2DB4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1ED2D8C;
            }
            L_1ED2DA4:
            il2cpp_helper_0xB00148(x19);
            goto L_1ED2DC0;
            L_1ED2DB4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1ED2DC0:
            t5 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) goto L_1ED3164;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_1ED2E00;
            }
            x0 = t5;
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1ED2DE8:
            if (MEM64(x10 - 0x8) == x1) goto L_1ED2E10;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1ED2DE8;
            }
            L_1ED2E00:
            il2cpp_helper_0xB00148(x19);
            goto L_1ED2E20;
            L_1ED2E10:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_1ED2E20:
            t6 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                goto L_1ED3274;
            }
            if (MEM64(MEM64(t6) + 0x40) != MEM64(typeof(Pixelfactor.IP.Common.Factions.FactionType) + 0x40)) {
                x0 = t6;
                x1 = typeof(Pixelfactor.IP.Common.Factions.FactionType);
                goto L_1ED327C;
            }
            il2cpp_helper_0xB0EA8C(t6);
            if (MEM32(typeof(System.Type) + 0xE0) != 0) {
                x22 = typevar(Pixelfactor.IP.Common.Factions.FactionFreelancerType);
                x23 = MEM32(x0);
                goto L_1ED2E80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x22 = typevar(Pixelfactor.IP.Common.Factions.FactionFreelancerType);
            x23 = MEM32(x0);
            L_1ED2E80:
            t7 = System.Type.GetTypeFromHandle(x22);
            if (MEM32(MEM64(x26) + 0xE0) != 0) {
                x22 = t7;
                goto L_1ED2EA0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x26));
            x22 = t7;
            L_1ED2EA0:
            t8 = System.Enum.GetValues(x22);
            if (t8 == 0) {
                x0 = t8;
                goto L_1ED3278;
            }
            t9 = System.Array.GetEnumerator(t8);
            if (t9 == 0) {
                x0 = t9;
                goto L_1ED3104;
            }
            x0 = t9;
            x22 = t9;
            L_1ED2EC0:
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_1ED2EF0;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1ED2ED8:
            if (MEM64(x10 - 0x8) == x1) goto L_1ED2F00;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1ED2ED8;
            }
            L_1ED2EF0:
            il2cpp_helper_0xB00148(x22);
            goto L_1ED2F0C;
            L_1ED2F00:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1ED2F0C:
            t10 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t10 & 1) == 0) goto L_1ED3034;
            if (MEM16(MEM64(x22) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_1ED2F4C;
            }
            x0 = t10;
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x22) + 0xB0) + 8);
            x8 = MEM64(x22);
            x9 = MEM16(MEM64(x22) + 0x12A);
            L_1ED2F34:
            if (MEM64(x10 - 0x8) == x1) goto L_1ED2F5C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1ED2F34;
            }
            L_1ED2F4C:
            il2cpp_helper_0xB00148(x22);
            goto L_1ED2F6C;
            L_1ED2F5C:
            x0 = ((x8 + (MEM32(x10) + 1)) + 0x138);
            L_1ED2F6C:
            t11 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t11 == 0) {
                x0 = t11;
                goto L_1ED30BC;
            }
            if (MEM64(MEM64(t11) + 0x40) != MEM64(MEM64(x27) + 0x40)) {
                x0 = t11;
                x1 = MEM64(x27);
                goto L_1ED30CC;
            }
            il2cpp_helper_0xB0EA8C(t11);
            if (MEM64(worldBase + 0x160) == 0) {
                x0 = MEM64(worldBase + 0x160);
                goto L_1ED30C4;
            }
            t12 = Pixelfactor.IP.Engine.WorldFactionSpawnSettings.IsFactionTypeEnabled(MEM64(worldBase + 0x160), x23, MEM32(x0));
            if ((t12 & 1) == 0) {
                x0 = t12;
                x24 = MEM32(x0);
                goto L_1ED2EC0;
            }
            if (MEM32(x0) == 1) {
                x0 = t12;
                x24 = MEM32(x0);
                goto L_1ED2FF4;
            }
            if (MEM32(x0) == 2) {
                x0 = t12;
                x24 = MEM32(x0);
                goto L_1ED3014;
            }
            if (MEM32(x0) != 4) {
                x0 = t12;
                x24 = MEM32(x0);
                goto L_1ED2EC0;
            }
            if (MEM64(x21) == 0) {
                x0 = t12;
                x24 = MEM32(x0);
                goto L_1ED30F4;
            }
            if (MEM64(MEM64(x21) + 0x20) == 0) {
                x0 = MEM64(MEM64(x21) + 0x20);
                x24 = MEM32(x0);
                goto L_1ED30D4;
            }
            t13 = System.Collections.Generic.HashSet<Int32Enum>.Add(MEM64(MEM64(x21) + 0x20), x23);
            x0 = t13;
            x24 = MEM32(x0);
            goto L_1ED2EC0;
            L_1ED2FF4:
            if (MEM64(x21) == 0) goto L_1ED30DC;
            if (MEM64(MEM64(x21) + 0x10) == 0) {
                x0 = MEM64(MEM64(x21) + 0x10);
                goto L_1ED30E4;
            }
            t14 = System.Collections.Generic.HashSet<Int32Enum>.Add(MEM64(MEM64(x21) + 0x10), x23);
            x0 = t14;
            goto L_1ED2EC0;
            L_1ED3014:
            if (MEM64(x21) == 0) goto L_1ED30FC;
            if (MEM64(MEM64(x21) + 0x18) == 0) {
                x0 = MEM64(MEM64(x21) + 0x18);
                goto L_1ED30EC;
            }
            t15 = System.Collections.Generic.HashSet<Int32Enum>.Add(MEM64(MEM64(x21) + 0x18), x23);
            x0 = t15;
            goto L_1ED2EC0;
            L_1ED3034:
            il2cpp_helper_0xB0EA84(x22);
            if (x0 == 0) {
                x23 = 3;
                x24 = 0;
                goto L_1ED30A8;
            }
            if (MEM16(MEM64(x0) + 0x12A) == 0) {
                x1 = MEM64(x25);
                x22 = x0;
                x23 = 3;
                x24 = 0;
                goto L_1ED3080;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x0) + 0xB0) + 8);
            x22 = x0;
            x23 = 3;
            x24 = 0;
            x8 = MEM64(x0);
            x9 = MEM16(MEM64(x0) + 0x12A);
            L_1ED3068:
            if (MEM64(x10 - 0x8) == x1) goto L_1ED3090;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1ED3068;
            }
            L_1ED3080:
            il2cpp_helper_0xB00148(x22);
            goto L_1ED309C;
            L_1ED3090:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1ED309C:
            t16 = INDIRECT_CALL(MEM64(x0))(x22, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            x0 = t16;
            L_1ED30A8:
            if (x24 != 0) goto L_1ED3280;
            if (x23 == 0) goto L_1ED2D74;
            if (x23 == 3) goto L_1ED2D74;
            goto L_1ED3164;
            L_1ED30BC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ED3274;
            L_1ED30C4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ED3274;
            L_1ED30CC:
            il2cpp_helper_0xB0EE7C(x0);
            goto L_1ED3274;
            L_1ED30D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ED3274;
            L_1ED30DC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ED3274;
            L_1ED30E4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ED3274;
            L_1ED30EC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ED3274;
            L_1ED30F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ED3274;
            L_1ED30FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ED3274;
            L_1ED3104:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ED327C;
            L_1ED3164:
            x21 = 0;
            L_1ED3168:
            il2cpp_helper_0xB0EA84(x19);
            if (x0 == 0) goto L_1ED31D4;
            if (MEM16(MEM64(x0) + 0x12A) == 0) {
                x1 = MEM64(x25);
                x19 = x0;
                goto L_1ED31AC;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x0) + 0xB0) + 8);
            x19 = x0;
            x8 = MEM64(x0);
            x9 = MEM16(MEM64(x0) + 0x12A);
            L_1ED3194:
            if (MEM64(x10 - 0x8) == x1) goto L_1ED31BC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1ED3194;
            }
            L_1ED31AC:
            il2cpp_helper_0xB00148(x19);
            goto L_1ED31C8;
            L_1ED31BC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1ED31C8:
            t17 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1ED31D4:
            if (x21 != 0) goto L_1ED3290;
            L_1ED31D8:
            return;
            L_1ED3274:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED3278:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED327C:
            il2cpp_helper_0xB0EE7C(x0);
            L_1ED3280:
            il2cpp_helper_0xAF5570(x24);
            L_1ED3288:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED328C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED3290:
            il2cpp_helper_0xAF5570(x21);
            goto L_1ED32CC;
            L_1ED32CC:
            if (x1 != 1) {
                x20 = x0;
                goto L_1ED32F0;
            }
            t18 = __cxa_begin_catch(x0);
            __cxa_end_catch(t18);
            x21 = MEM64(t18);
            goto L_1ED3168;
            L_1ED32F0:
            x21 = 0;
            L_1ED32F4:
            il2cpp_helper_0xB0EA84(x19);
            if (x0 == 0) {
                x19 = x0;
                goto L_1ED3360;
            }
            if (MEM16(MEM64(x0) + 0x12A) == 0) {
                x1 = MEM64(x25);
                x19 = x0;
                goto L_1ED3338;
            }
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x0) + 0xB0) + 8);
            x19 = x0;
            x8 = MEM64(x0);
            x9 = MEM16(MEM64(x0) + 0x12A);
            L_1ED3320:
            if (MEM64(x10 - 0x8) == x1) goto L_1ED3348;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1ED3320;
            }
            L_1ED3338:
            il2cpp_helper_0xB00148(x19);
            goto L_1ED3354;
            L_1ED3348:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1ED3354:
            t19 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1ED3360:
            if (x21 != 0) goto L_1ED336C;
            _Unwind_Resume(x20);
            L_1ED336C:
            il2cpp_helper_0xAF5570(x21);
            x20 = x0;
            goto L_1ED32F4;
        }

        // RVA: 0x1ED346C Offset: 0x1ED346C
        private bool IsSpawnTypeEnabled(FactionSpawnerSpawnType spawnType)
        {
            if ((*(0x3B0A8AE) & 1) != 0) {
                x0 = this;
                x1 = spawnType;
                x19 = spawnType;
                x20 = this;
                goto L_1ED349C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<FactionType>.Contains()));
            *(0x3B0A8AE) = 1;
            L_1ED349C:
            if (this.compiledFactionTypeSpawnSettings == 0) goto L_1ED34C8;
            if (spawnType == 0) goto L_1ED351C;
            if (MEM32(spawnType + 0xC4) != 1) {
                x9 = this.compiledFactionTypeSpawnSettings;
                goto L_1ED34D8;
            }
            if (MEM64(spawnType + 0x78) == 0) goto L_1ED351C;
            if (MEM64(this.compiledFactionTypeSpawnSettings + 0x10) != 0) {
                x8 = MEM64(spawnType + 0x78);
                goto L_1ED3500;
            }
            x0 = MEM64(this.compiledFactionTypeSpawnSettings + 0x10);
            goto L_1ED351C;
            L_1ED34C8:
            return 1;
            L_1ED34D8:
            if (MEM32(spawnType + 0xC4) <= 1) goto L_1ED34F0;
            if (MEM64(spawnType + 0x78) == 0) goto L_1ED351C;
            if (MEM64(x9 + 0x18) != 0) {
                x8 = MEM64(spawnType + 0x78);
                goto L_1ED3500;
            }
            x0 = MEM64(x9 + 0x18);
            goto L_1ED351C;
            L_1ED34F0:
            if (MEM64(spawnType + 0x78) == 0) goto L_1ED351C;
            if (MEM64(x9 + 0x20) == 0) {
                x0 = MEM64(x9 + 0x20);
                goto L_1ED351C;
            }
            x8 = MEM64(spawnType + 0x78);
            L_1ED3500:
            return System.Collections.Generic.HashSet<Int32Enum>.Contains(MEM64(x9 + 0x20), MEM32(x8 + 0x28)); // tail call
            L_1ED351C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED3544 Offset: 0x1ED3544
        private void Update()
        {
            if ((*(0x3B0A8AF) & 1) != 0) {
                x19 = this;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ED3590;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A8AF) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ED3590:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1ED35A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1ED35A4:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1ED37B0;
            if (MEM32(x0 + 0xE0) != 0) goto L_1ED35BC;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_1ED35BC:
            if (*(0x3B067FB) != 0) {
                x24 = 0x3b06000;
                goto L_1ED35DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x24 = 0x3b06000;
            L_1ED35DC:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1ED35F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1ED35F0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ED37C8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_1ED37C8;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x114) != 1) goto L_1ED37B0;
            t1 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
                x21 = t1;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_1ED363C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678);
            x21 = t1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_1ED363C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_1ED3668;
            t3 = Pixelfactor.IP.Engine.WorldBase.get_ScenarioOptions(x20);
            if (t3 == 0) {
                x0 = t3;
                goto L_1ED37C8;
            }
            if (MEM8(t3 + 0x18) == 0) goto L_1ED37B0;
            L_1ED3668:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1ED3678;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1ED3678:
            if (MEM8(x24 + 0x7FB) != 0) goto L_1ED3694;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x24 + 0x7FB) = 1;
            L_1ED3694:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1ED36A8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1ED36A8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ED37C8;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) <= this.nextFactionSpawnTime) {
                f8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
                f9 = ?;
                goto L_1ED3734;
            }
            if (this.Settings == 0) goto L_1ED37C8;
            t4 = Pixelfactor.IP.Scenarios.FactionSpawner.GetNewFactionSpawnType(this, MEM64(this.Settings + 0x28), 0);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                f8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
                f9 = ?;
                x20 = t4;
                goto L_1ED36F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            f8 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600);
            f9 = ?;
            x20 = t4;
            L_1ED36F8:
            t5 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t5 & 1) == 0) {
                f0 = f9;
                x0 = t5;
                goto L_1ED372C;
            }
            t6 = Pixelfactor.IP.Scenarios.FactionSpawner.TrySpawnFromType(this, x20);
            if (this.Settings == 0) {
                x0 = t6;
                goto L_1ED37C8;
            }
            f0 = ((int)(MEM32(this.Settings + 0x20)));
            x0 = t6;
            L_1ED372C:
            this.nextFactionSpawnTime = (f8 + f0);
            L_1ED3734:
            if (f8 <= this.nextFreelancerSpawnTime) goto L_1ED37B0;
            if (this.Settings == 0) goto L_1ED37C8;
            t7 = Pixelfactor.IP.Scenarios.FactionSpawner.GetNewFactionSpawnType(this, MEM64(this.Settings + 0x28), 1);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t7;
                goto L_1ED3770;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t7;
            L_1ED3770:
            t8 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t8 & 1) == 0) goto L_1ED37A8;
            t9 = Pixelfactor.IP.Scenarios.FactionSpawner.TrySpawnFromType(this, x20);
            if (this.Settings == 0) {
                x0 = t9;
                goto L_1ED37C8;
            }
            f0 = (f8 + ((int)(MEM32(this.Settings + 0x24))));
            goto L_1ED37AC;
            L_1ED37A8:
            f0 = (f8 + f9);
            L_1ED37AC:
            this.nextFreelancerSpawnTime = f0;
            L_1ED37B0:
            return;
            L_1ED37C8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED3EF4 Offset: 0x1ED3EF4
        private bool TrySpawnFromType(FactionSpawnerSpawnType spawnType)
        {
            if ((*(0x3B0A8B0) & 1) != 0) {
                x0 = this;
                x1 = spawnType;
                x19 = this;
                x21 = spawnType;
                goto L_1ED3F6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.LogWrapper));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("{0}: Spawned new faction: {1}" /* string literal */);
            *(0x3B0A8B0) = 1;
            L_1ED3F6C:
            if (spawnType == 0) goto L_1ED4288;
            if (MEM32(spawnType + 0xC0) != 1) {
                x0 = MEM64(spawnType + 0x78);
                x23 = &slot(typeof(UnityEngine.Object));
                goto L_1ED3F98;
            }
            x0 = MEM64(spawnType + 0x78);
            x23 = &slot(typeof(UnityEngine.Object));
            x8 = (MEM32(spawnType + 0xC4) == 1 ? 1 : 0);
            goto L_1ED3F9C;
            L_1ED3F98:
            x8 = 0;
            L_1ED3F9C:
            t1 = Pixelfactor.IP.Scenarios.FactionSpawner.GetBestHomeSectorForNewFactionType(x0, (x8 ^ 1));
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = t1;
                goto L_1ED3FBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = t1;
            L_1ED3FBC:
            t2 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t2 & 1) == 0) goto L_1ED4260;
            t3 = Pixelfactor.IP.Scenarios.FactionSpawner.CreateFactionAndAI(spawnType);
            Pixelfactor.IP.Scenarios.FactionSpawner.AssignNewFactionName(spawnType, t3);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = t3;
                goto L_1ED3FF8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = t3;
            L_1ED3FF8:
            t4 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t4 & 1) == 0) goto L_1ED4260;
            if (x20 == 0) {
                x0 = t4;
                goto L_1ED4288;
            }
            Pixelfactor.IP.Engine.Factions.Faction.ChangeHomeSector(x20, x22);
            MEM64(x20 + 0x210) = spawnType;
            IL2CPP_WRITE_BARRIER((x20 + 0x210), spawnType);
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1ED4048;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x24 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1ED4048:
            if (*(0x3B07B16) != 0) goto L_1ED4068;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1ED4068:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1ED407C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1ED407C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1ED4288;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1ED4288;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) == 0) goto L_1ED4288;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) + 0xA0);
                x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ED40B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x218) + 0xA0);
            x24 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ED40B4:
            if (*(0x3B067FB) != 0) {
                x25 = 0x3b06000;
                goto L_1ED40D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x25 = 0x3b06000;
            L_1ED40D4:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1ED40E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1ED40E8:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ED4288;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_1ED4288;
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x22 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70);
                goto L_1ED4110;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x22 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70);
            L_1ED4110:
            t5 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t5 & 1) == 0) goto L_1ED418C;
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_1ED4134;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_1ED4134:
            if (MEM8(x25 + 0x7FB) != 0) goto L_1ED4150;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x25 + 0x7FB) = 1;
            L_1ED4150:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1ED4164;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1ED4164:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ED4288;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) == 0) goto L_1ED4288;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) == 0) goto L_1ED4288;
            if (MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) + 0x18) == 0) goto L_1ED4288;
            x21 = MEM64(MEM64(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x678) + 0x70) + 0x18) + 0xA0);
            L_1ED418C:
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeederUnitDiscovery.SeedFactionStaticIntel(x20, MEM64(x20 + 0x70), x21, 0, 0);
            Pixelfactor.IP.Engine.WorldSeeding.WorldSeederUnitDiscovery.SeedFactionUnitIntel(x20, MEM64(x20 + 0x70), x21, 0, 0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.FactionExtensions) + 0xE0) != 0) {
                x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
                goto L_1ED41E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.FactionExtensions));
            x22 = &slot(typeof(Pixelfactor.IP.LogWrapper));
            L_1ED41E8:
            Pixelfactor.IP.Engine.FactionExtensions.DiscoverOwnUnits(x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) goto L_1ED4204;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            L_1ED4204:
            t6 = Pixelfactor.IP.LogWrapper.get_LogMsgs();
            if ((t6 & 1) == 0) goto L_1ED4280;
            t7 = System.String.Format("{0}: Spawned new faction: {1}" /* string literal */, this, x20);
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = t7;
                goto L_1ED4244;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = t7;
            L_1ED4244:
            Pixelfactor.IP.LogWrapper.Log(x20, this, 1);
            x21 = 1;
            goto L_1ED4264;
            L_1ED4260:
            x21 = 0;
            L_1ED4264:
            return x21;
            L_1ED4280:
            x21 = 1;
            goto L_1ED4264;
            L_1ED4288:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED428C Offset: 0x1ED428C
        public static Sector GetBestHomeSectorForNewFactionType(FactionTypeInfo factionTypeInfo, bool isMajorFaction)
        {
            if ((*(0x3B0A8B1) & 1) != 0) {
                x1 = isMajorFaction;
                x20 = isMajorFaction;
                x21 = factionTypeInfo;
                x22 = &slot(typeof(Pixelfactor.IP.Scenarios.FactionSpawner.<>c__DisplayClass9_0));
                goto L_1ED432C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.FirstOrDefault<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderByDescending<Sector, float>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Where<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, float>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.FactionSpawner.<>c__DisplayClass9_0.<GetBestHomeSectorForNewFactionType>b__0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.FactionSpawner.<>c__DisplayClass9_0.<GetBestHomeSectorForNewFactionType>b__1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.FactionSpawner.<>c__DisplayClass9_0));
            *(0x3B0A8B1) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Scenarios.FactionSpawner.<>c__DisplayClass9_0));
            L_1ED432C:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) goto L_1ED448C;
            System.Object.ctor(x0);
            MEM64(x0 + 0x10) = factionTypeInfo;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), factionTypeInfo);
            MEM8((x0 + 0x10) + 0x8) = (isMajorFaction & 1);
            MEM32((x0 + 0x10) + 0xC) = ((isMajorFaction & 1) != 0 ? ? : 0x42200000);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x19 = x0;
                x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ED4390;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x19 = x0;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ED4390:
            if (*(0x3B067FB) != 0) goto L_1ED43B0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1ED43B0:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1ED43C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1ED43C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ED448C;
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Sector, bool>));
            if (x0 == 0) goto L_1ED448C;
            System.Func<object, bool>.ctor(x0, x19, methodof(Pixelfactor.IP.Scenarios.FactionSpawner.<>c__DisplayClass9_0.<GetBestHomeSectorForNewFactionType>b__0()));
            t1 = System.Linq.Enumerable.Where<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Func<Sector, float>));
            if (x0 == 0) goto L_1ED448C;
            System.Func<object, float>.ctor(x0, x19, methodof(Pixelfactor.IP.Scenarios.FactionSpawner.<>c__DisplayClass9_0.<GetBestHomeSectorForNewFactionType>b__1()));
            System.Linq.Enumerable.OrderByDescending<object, float>(t1, x0);
            return System.Linq.Enumerable.FirstOrDefault<object>(x0); // tail call
            L_1ED448C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED44CC Offset: 0x1ED44CC
        private static float GetFactionHomeSectorScore(Sector sector, FactionTypeInfo factionTypeInfo, bool isMajorFaction)
        {
            return Pixelfactor.IP.Engine.Factions.FactionHomeScenePicker.GetHomeSectorScore(sector, factionTypeInfo, (isMajorFaction & 1), 0); // tail call
        }

        // RVA: 0x1ED4490 Offset: 0x1ED4490
        public Faction Spawn(FactionSpawnerSpawnType spawnType)
        {
            t1 = Pixelfactor.IP.Scenarios.FactionSpawner.CreateFactionAndAI(spawnType);
            Pixelfactor.IP.Scenarios.FactionSpawner.AssignNewFactionName(spawnType, t1);
            return t1;
        }

        // RVA: 0x1ED37CC Offset: 0x1ED37CC
        public FactionSpawnerSpawnType GetNewFactionSpawnType(IEnumerable<FactionSpawnerSpawnType> spawnTypes, bool freelancer)
        {
            if ((*(0x3B0A8B2) & 1) != 0) {
                x0 = this;
                x1 = spawnTypes;
                x19 = spawnTypes;
                x2 = freelancer;
                x21 = freelancer;
                x22 = this;
                goto L_1ED3874;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<FactionSpawnerSpawnType>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<FactionSpawnerSpawnType>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<BarName>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A8B2) = 1;
            L_1ED3874:
            local_2c = 0;
            if (spawnTypes == 0) goto L_1ED3DA8;
            if (MEM16(MEM64(spawnTypes) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<FactionSpawnerSpawnType>);
                goto L_1ED38B4;
            }
            x1 = typeof(System.Collections.Generic.IEnumerable<FactionSpawnerSpawnType>);
            x10 = (MEM64(MEM64(spawnTypes) + 0xB0) + 8);
            x8 = MEM64(spawnTypes);
            x9 = MEM16(MEM64(spawnTypes) + 0x12A);
            L_1ED389C:
            if (MEM64(x10 - 0x8) == x1) goto L_1ED38C4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1ED389C;
            }
            L_1ED38B4:
            il2cpp_helper_0xB00148(spawnTypes);
            goto L_1ED38D0;
            L_1ED38C4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1ED38D0:
            t1 = INDIRECT_CALL(MEM64(x0))(spawnTypes, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t1 == 0) {
                x0 = t1;
                x19 = t1;
                goto L_1ED3DAC;
            }
            local_0 = 0;
            f10 = ?;
            f11 = ?;
            f9 = 0;
            x0 = t1;
            x19 = t1;
            x20 = 1;
            x23 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x27 = 0x3b06000;
            x28 = &slot(typeof(System.Collections.IEnumerator));
            L_1ED3914:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = MEM64(x28);
                goto L_1ED3944;
            }
            x1 = MEM64(x28);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1ED392C:
            if (MEM64(x10 - 0x8) == x1) goto L_1ED3954;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1ED392C;
            }
            L_1ED3944:
            il2cpp_helper_0xB00148(x19);
            goto L_1ED3960;
            L_1ED3954:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1ED3960:
            t2 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1ED3CD8;
            }
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = local_b0;
                goto L_1ED39A0;
            }
            x0 = t2;
            x1 = local_b0;
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1ED3988:
            if (MEM64(x10 - 0x8) == x1) goto L_1ED39B0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1ED3988;
            }
            L_1ED39A0:
            il2cpp_helper_0xB00148(x19);
            goto L_1ED39BC;
            L_1ED39B0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1ED39BC:
            t3 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((freelancer & 1) == 0) {
                x0 = t3;
                x24 = t3;
                goto L_1ED39E4;
            }
            if (t3 == 0) {
                x0 = t3;
                goto L_1ED3D78;
            }
            if (MEM32(t3 + 0xC0) < 1) {
                x0 = t3;
                goto L_1ED3914;
            }
            x24 = t3;
            goto L_1ED39F4;
            L_1ED39E4:
            if (x24 == 0) goto L_1ED3D7C;
            if (MEM32(x24 + 0xC0) > 0) goto L_1ED3914;
            L_1ED39F4:
            t4 = Pixelfactor.IP.Scenarios.FactionSpawner.IsSpawnTypeEnabled(this, x24);
            if ((t4 & 1) == 0) {
                x0 = t4;
                goto L_1ED3914;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1ED3A14;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1ED3A14:
            if (MEM8(x27 + 0x7FB) != 0) goto L_1ED3A28;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x27 + 0x7FB) = x20;
            L_1ED3A28:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1ED3A3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1ED3A3C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ED3D80;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x600) <= MEM64(x24 + 0x20)) goto L_1ED3914;
            if (MEM64(x24 + 0x78) == 0) goto L_1ED3D84;
            t5 = Pixelfactor.IP.Scenarios.FactionSpawner.GetFactionsOfType(x0, MEM32(MEM64(x24 + 0x78) + 0x28));
            t6 = Pixelfactor.IP.Scenarios.FactionSpawner.GetRequiredFactionCountOfType(x24);
            if (t5 >= t6) {
                x0 = t6;
                goto L_1ED3914;
            }
            if (MEM8(x24 + 0xC9) == 0) {
                x0 = t6;
                goto L_1ED3AE4;
            }
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1ED3A94;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1ED3A94:
            if (MEM8(x27 + 0x7FB) != 0) goto L_1ED3AA8;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x27 + 0x7FB) = x20;
            L_1ED3AA8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1ED3ABC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1ED3ABC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ED3D88;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x168) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x168);
                goto L_1ED3D8C;
            }
            t7 = Pixelfactor.IP.Engine.Bars.BarNamesController.PeekNextUniqueBarName(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x168));
            if (local_8 == 0) {
                x0 = t7;
                goto L_1ED3914;
            }
            x0 = t7;
            L_1ED3AE4:
            if (MEM64(x24 + 0x78) == 0) goto L_1ED3D90;
            if (MEM32(MEM64(x24 + 0x78) + 0x28) != 0x800) {
                x25 = MEM64(x24 + 0x78);
                goto L_1ED3B6C;
            }
            if (MEM32(x24 + 0xC0) != 1) goto L_1ED3B10;
            if (MEM32(x24 + 0xC4) == 1) {
                x25 = MEM64(x24 + 0x78);
                goto L_1ED3B6C;
            }
            L_1ED3B10:
            if (MEM32(MEM64(x23) + 0xE0) != 0) goto L_1ED3B20;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            L_1ED3B20:
            if (MEM8(x27 + 0x7FB) != 0) goto L_1ED3B34;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x27 + 0x7FB) = x20;
            L_1ED3B34:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1ED3B48;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1ED3B48:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ED3D94;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x170) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x170);
                goto L_1ED3D98;
            }
            t8 = Pixelfactor.IP.Engine.OutlawNames.OutlawNamesController.PeekNextUniqueName(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x170));
            if (t8 == 0) {
                x0 = t8;
                goto L_1ED3914;
            }
            x25 = MEM64(x24 + 0x78);
            L_1ED3B6C:
            if (MEM32(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder) + 0xE0) != 0) {
                x26 = MEM32(x24 + 0xC0);
                goto L_1ED3B88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.Factions.FactionShipBuilder));
            x26 = MEM32(x24 + 0xC0);
            L_1ED3B88:
            t9 = Pixelfactor.IP.Engine.Factions.FactionShipBuilder.ShipCountWithinCapacity(x25, x26, 0, (sp + 0x2c));
            if ((t9 & 1) == 0) {
                x0 = t9;
                goto L_1ED3914;
            }
            t10 = UnityEngine.Random.get_value();
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                f12 = MEM32(x24 + 0x68);
                f8 = t10;
                goto L_1ED3BC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            f12 = MEM32(x24 + 0x68);
            f8 = t10;
            L_1ED3BC4:
            if (MEM8(x27 + 0x7FB) != 0) goto L_1ED3BD8;
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x27 + 0x7FB) = x20;
            L_1ED3BD8:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1ED3BEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1ED3BEC:
            if (MEM64(x24 + 0x78) == 0) goto L_1ED3D9C;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ED3DA0;
            }
            t11 = Pixelfactor.IP.Engine.EngineASX.GetShipCountByFactionType(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM32(MEM64(x24 + 0x78) + 0x28));
            if (MEM8(x27 + 0x7FB) != 0) {
                x25 = t11;
                goto L_1ED3C24;
            }
            IL2CPP_RUNTIME_CLASS_INIT(x23);
            MEM8(x27 + 0x7FB) = x20;
            x25 = t11;
            L_1ED3C24:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1ED3C38;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1ED3C38:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_1ED3DA4;
            }
            t12 = Pixelfactor.IP.Engine.EngineASX.GetFactionTypeShipCap(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM64(x24 + 0x78));
            if (x25 >= t12) {
                f8 = (f12 + (f8 * f10));
                goto L_1ED3C8C;
            }
            f8 = ((f12 + (f8 * f10)) + (((float)(x25) / (float)(t12)) >= 0 ? ((f11 - min(((float)(x25) / (float)(t12)), f11)) * 0x42c80000) : 0x42c80000));
            L_1ED3C8C:
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) goto L_1ED3CA4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            L_1ED3CA4:
            t13 = UnityEngine.Object.op_Equality(x25, 0);
            local_0 = ((((f8 > f9 ? 1 : 0) | t13) & 1) != 0 ? x24 : x25);
            f9 = ((((f8 > f9 ? 1 : 0) | t13) & 1) != 0 ? f8 : f9);
            x0 = t13;
            goto L_1ED3914;
            L_1ED3CD8:
            x22 = 0;
            L_1ED3CDC:
            if (x19 == 0) goto L_1ED3D44;
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1ED3D1C;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1ED3D04:
            if (MEM64(x10 - 0x8) == x1) goto L_1ED3D2C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1ED3D04;
            }
            L_1ED3D1C:
            il2cpp_helper_0xB00148(x19);
            goto L_1ED3D38;
            L_1ED3D2C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1ED3D38:
            t14 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1ED3D44:
            if (x22 != 0) goto L_1ED3DB0;
            return x20;
            L_1ED3D78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED3D7C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED3D80:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED3D84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED3D88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED3D8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED3D90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED3D94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED3D98:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED3D9C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED3DA0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED3DA4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED3DA8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED3DAC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED3DB0:
            il2cpp_helper_0xAF5570(x22);
            local_0 = 0;
            x21 = x0;
            x8 = x1;
            goto L_1ED3E4C;
            L_1ED3E4C:
            if (x8 != 1) goto L_1ED3E68;
            t15 = __cxa_begin_catch(x21);
            t16 = __cxa_end_catch(t15);
            x0 = t16;
            x22 = MEM64(t15);
            goto L_1ED3CDC;
            L_1ED3E68:
            if (x19 == 0) {
                x22 = 0;
                goto L_1ED3ED0;
            }
            x22 = 0;
            L_1ED3E70:
            if (MEM16(MEM64(x19) + 0x12A) == 0) {
                x1 = typeof(System.IDisposable);
                goto L_1ED3EA8;
            }
            x1 = typeof(System.IDisposable);
            x10 = (MEM64(MEM64(x19) + 0xB0) + 8);
            x8 = MEM64(x19);
            x9 = MEM16(MEM64(x19) + 0x12A);
            L_1ED3E90:
            if (MEM64(x10 - 0x8) == x1) goto L_1ED3EB8;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1ED3E90;
            }
            L_1ED3EA8:
            il2cpp_helper_0xB00148(x19);
            goto L_1ED3EC4;
            L_1ED3EB8:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1ED3EC4:
            t17 = INDIRECT_CALL(MEM64(x0))(x19, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_1ED3ED0:
            if (x22 != 0) goto L_1ED3EDC;
            _Unwind_Resume(x21);
            L_1ED3EDC:
            il2cpp_helper_0xAF5570(x22);
            if (x19 != 0) {
                x21 = x0;
                goto L_1ED3E70;
            }
            x21 = x0;
            goto L_1ED3ED0;
        }

        // RVA: 0x1ED4704 Offset: 0x1ED4704
        public static int GetRequiredFactionCountOfType(FactionSpawnerSpawnType factionSpawnType)
        {
            if ((*(0x3B0A8B3) & 1) != 0) {
                x19 = factionSpawnType;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ED4748;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            *(0x3B0A8B3) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ED4748:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1ED4758;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1ED4758:
            if (*(0x3B067FB) != 0) goto L_1ED4778;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1ED4778:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1ED478C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1ED478C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ED483C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_1ED483C;
            if (factionSpawnType == 0) goto L_1ED483C;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18) >= MEM32(factionSpawnType + 0x64)) goto L_1ED47BC;
            x0 = 0;
            goto L_1ED482C;
            L_1ED47BC:
            t1 = Pixelfactor.IP.Scenarios.FactionSpawner.GetRequiredFactionCountFromCountTYpe(MEM32(factionSpawnType + 0x70));
            if (*(0x3B0729D) != 0) {
                f8 = MEM32(factionSpawnType + 0x6C);
                f9 = (float)(t1);
                goto L_1ED47EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = MEM32(factionSpawnType + 0x6C);
            f9 = (float)(t1);
            L_1ED47EC:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f8 * f9);
                goto L_1ED4808;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f8 * f9);
            L_1ED4808:
            x0 = ((((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) > 1 ? (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) : (0 + 1));
            L_1ED482C:
            return x0;
            L_1ED483C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED4840 Offset: 0x1ED4840
        private static int GetRequiredFactionCountFromCountTYpe(FactionSpawnNumFactionsCountType countType)
        {
            if ((*(0x3B0A8B4) & 1) != 0) {
                x19 = countType;
                goto L_1ED48AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.Count<Sector>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Sector, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.Scenarios.FactionSpawner.<>c.<GetRequiredFactionCountFromCountTYpe>b__14_0()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Scenarios.FactionSpawner.<>c));
            *(0x3B0A8B4) = 1;
            L_1ED48AC:
            if (countType > 3) goto L_1ED4AF0;
            goto (0x1ed48d8 + MEM8(0x2b42370[countType])); // indirect jump / switch
            L_1ED4AF0:
            return 0;
        }

        // RVA: 0x1ED450C Offset: 0x1ED450C
        private int GetFactionsOfType(FactionType factionType)
        {
            if ((*(0x3B0A8B5) & 1) != 0) {
                x1 = factionType;
                x19 = factionType;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ED4588;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A8B5) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ED4588:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1ED45A0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1ED45A0:
            if (*(0x3B067FB) != 0) goto L_1ED45C0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1ED45C0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1ED45D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1ED45D4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ED468C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_1ED468C;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            x0 = t1;
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_1ED4618:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1ED4664;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = 0x3b06000;
                goto L_1ED463C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = 0x3b06000;
            L_1ED463C:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1ED4618;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_1ED4690;
            }
            x0 = t3;
            x20 = (MEM32(x21 + 0x1B4) == factionType ? (x20 + 1) : x20);
            goto L_1ED4618;
            L_1ED4664:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1ED4670:
            return x20;
            L_1ED468C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED4690:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ED46A0;
            L_1ED46A0:
            if (x1 != 1) {
                x19 = x0;
                goto L_1ED46D4;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1ED4670;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1ED46D4:
            x21 = 0;
            goto L_1ED46E0;
            L_1ED46E0:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_1ED46F8;
            _Unwind_Resume(x19);
            L_1ED46F8:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1ED4B08 Offset: 0x1ED4B08
        private static void AssignFactionNameFromGroupName(Faction faction, Fleet group)
        {
            if (group == 0) {
                x0 = faction;
                x1 = group;
                goto L_1ED4B24;
            }
            if (MEM64(group + 0x168) == 0) goto L_1ED4B24;
            Pixelfactor.IP.Scenarios.FactionSpawner.AssignFactionNameFromPilotName(faction, MEM64(MEM64(group + 0x168) + 0x58)); // tail call
            return;
            L_1ED4B24:
            IL2CPP_THROW_NULL_REFERENCE(faction);
        }

        // RVA: 0x1ED4B6C Offset: 0x1ED4B6C
        private static Person FindSingleFactionPilot(Faction faction)
        {
            if ((*(0x3B0A8B6) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_1ED4BA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.First<Person>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.HashSet<Person>.get_Count()));
            *(0x3B0A8B6) = 1;
            L_1ED4BA4:
            if (faction == 0) goto L_1ED4BE4;
            if (MEM64(faction + 0x208) == 0) {
                x0 = MEM64(faction + 0x208);
                goto L_1ED4BE4;
            }
            if (MEM32(MEM64(faction + 0x208) + 0x20) < 1) goto L_1ED4BD4;
            return System.Linq.Enumerable.First<object>(MEM64(faction + 0x208)); // tail call
            L_1ED4BD4:
            return 0;
            L_1ED4BE4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED4BE8 Offset: 0x1ED4BE8
        private static bool TryAssignFactionNameFromPilotName(Faction faction)
        {
            if ((*(0x3B0A8B7) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_1ED4C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A8B7) = 1;
            L_1ED4C14:
            if (faction == 0) goto L_1ED4C8C;
            if (MEM64(faction + 0x110) == 0) {
                x0 = MEM64(faction + 0x110);
                goto L_1ED4C8C;
            }
            t1 = Pixelfactor.IP.Engine.Factions.FactionAISettings.get_PreferSingleShip(MEM64(faction + 0x110));
            if ((t1 & 1) == 0) goto L_1ED4C7C;
            t2 = Pixelfactor.IP.Scenarios.FactionSpawner.FindSingleFactionPilot(faction);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_1ED4C54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_1ED4C54:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_1ED4C7C;
            Pixelfactor.IP.Scenarios.FactionSpawner.AssignFactionNameFromPilotName(faction, x20);
            x0 = 1;
            goto L_1ED4C80;
            L_1ED4C7C:
            x0 = 0;
            L_1ED4C80:
            return x0;
            L_1ED4C8C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ECFDC4 Offset: 0x1ECFDC4
        public static void AssignFactionName(Faction faction, FactionType factionType)
        {
            if ((*(0x3B0A8B8) & 1) != 0) {
                x0 = faction;
                x1 = factionType;
                x19 = faction;
                x20 = factionType;
                goto L_1ECFE54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Enum));
            IL2CPP_RUNTIME_CLASS_INIT(typevar(Pixelfactor.IP.Common.Factions.FactionType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Common.Factions.FactionType));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Type));
            IL2CPP_RUNTIME_CLASS_INIT("Failed to assign name to: {0}. FactionType {1} " /* string literal */);
            *(0x3B0A8B8) = 1;
            L_1ECFE54:
            if (faction == 0) goto L_1ED0044;
            Pixelfactor.IP.Engine.Factions.Faction.CreateAISettingsIfNull(faction);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(faction + 0x110);
                goto L_1ECFE80;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(faction + 0x110);
            L_1ECFE80:
            t1 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t1 & 1) == 0) {
                x0 = t1;
                goto L_1ECFEB4;
            }
            if (MEM64(faction + 0x110) == 0) {
                x0 = MEM64(faction + 0x110);
                goto L_1ED0044;
            }
            t2 = Pixelfactor.IP.Engine.Factions.FactionAISettings.get_PreferSingleShip(MEM64(faction + 0x110));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1ECFEB4;
            }
            t3 = Pixelfactor.IP.Scenarios.FactionSpawner.TryAssignFactionNameFromPilotName(faction);
            if ((t3 & 1) != 0) goto L_1ED002C;
            x0 = t3;
            L_1ECFEB4:
            if (MEM64(faction + 0x198) == 0) goto L_1ED0044;
            if (MEM64(MEM64(faction + 0x198) + 0x398) == 0) {
                x0 = MEM64(MEM64(faction + 0x198) + 0x398);
                goto L_1ED0044;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionNames.TryGenerateAndAssignName(MEM64(MEM64(faction + 0x198) + 0x398), faction, factionType);
            if ((t4 & 1) != 0) goto L_1ED002C;
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            t5 = UnityEngine.Component.get_gameObject(faction);
            if (t5 == 0) {
                x0 = t5;
                goto L_1ED0044;
            }
            t6 = UnityEngine.Object.get_name(t5);
            if (x0 == 0) {
                x0 = t6;
                goto L_1ED0044;
            }
            if (t6 == 0) {
                x0 = t6;
                x20 = x0;
                x21 = t6;
                goto L_1ECFF28;
            }
            il2cpp_helper_0xB0EA84(t6);
            if (x0 == 0) goto L_1ED004C;
            x20 = x0;
            x21 = t6;
            L_1ECFF28:
            if (MEM32(x20 + 0x18) == 0) goto L_1ED0048;
            MEM64(x20 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x20), x21);
            if (MEM32(typeof(System.Type) + 0xE0) != 0) {
                x21 = typevar(Pixelfactor.IP.Common.Factions.FactionType);
                x22 = &slot(typeof(System.Enum));
                x23 = &slot(typeof(Pixelfactor.IP.Common.Factions.FactionType));
                goto L_1ECFF74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Type));
            x21 = typevar(Pixelfactor.IP.Common.Factions.FactionType);
            x22 = &slot(typeof(System.Enum));
            x23 = &slot(typeof(Pixelfactor.IP.Common.Factions.FactionType));
            L_1ECFF74:
            t7 = System.Type.GetTypeFromHandle(x21);
            local_c = MEM32(faction + 0x1B4);
            il2cpp_helper_0xB0EA88(MEM64(x23));
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = t7;
                x22 = x0;
                goto L_1ECFFB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = t7;
            x22 = x0;
            L_1ECFFB0:
            t8 = System.Enum.GetName(x21, x22);
            if (t8 == 0) {
                x0 = t8;
                x21 = t8;
                goto L_1ECFFDC;
            }
            il2cpp_helper_0xB0EA84(t8);
            if (x0 == 0) goto L_1ED004C;
            x21 = t8;
            L_1ECFFDC:
            if (MEM32(x20 + 0x18) <= 1) goto L_1ED0048;
            MEM64(x20 + 0x28) = x21;
            IL2CPP_WRITE_BARRIER((x20 + 0x28), x21);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x22 = &slot("Failed to assign name to: {0}. FactionType {1} " /* string literal */);
                goto L_1ED0018;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x22 = &slot("Failed to assign name to: {0}. FactionType {1} " /* string literal */);
            L_1ED0018:
            UnityEngine.Debug.LogErrorFormat(faction, MEM64(x22), x20);
            L_1ED002C:
            return;
            L_1ED0044:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED0048:
            il2cpp_helper_0xB0EBC8(x0);
            L_1ED004C:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
        }

        // RVA: 0x1ED4B28 Offset: 0x1ED4B28
        public static void AssignFactionNameFromPilotName(Faction faction, Person person)
        {
            if (person == 0) {
                x0 = faction;
                x1 = person;
                goto L_1ED4B68;
            }
            if (faction == 0) goto L_1ED4B68;
            MEM64(faction + 0x1C0) = MEM64(person + 0xC8);
            IL2CPP_WRITE_BARRIER((faction + 0x1c0), MEM64(person + 0xC8));
            MEM64(faction + 0x1E8) = MEM64(person + 0xD0);
            IL2CPP_WRITE_BARRIER((faction + 0x1e8), MEM64(person + 0xD0)); // tail call
            return;
            L_1ED4B68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED4C90 Offset: 0x1ED4C90
        private int NumMajorFactionsOfType(FactionType type)
        {
            if ((*(0x3B0A8B9) & 1) != 0) {
                x1 = type;
                x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x20 = type;
                goto L_1ED4D0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A8B9) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ED4D0C:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1ED4D24;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1ED4D24:
            if (*(0x3B067FB) != 0) goto L_1ED4D44;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1ED4D44:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1ED4D58;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1ED4D58:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ED4E40;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_1ED4E40;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            local_20 = local_8;
            local_30 = local_18;
            x0 = t1;
            x19 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_1ED4DAC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 0x20));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1ED4E14;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = 0x3b06000;
                goto L_1ED4DD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = 0x3b06000;
            L_1ED4DD0:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1ED4DAC;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_1ED4E3C;
            }
            if (MEM32(x21 + 0x1B4) != type) {
                x0 = t3;
                goto L_1ED4DAC;
            }
            if (MEM64(x21 + 0x110) == 0) {
                x0 = MEM64(x21 + 0x110);
                goto L_1ED4E44;
            }
            t4 = Pixelfactor.IP.Engine.Factions.FactionAISettings.get_PreferSingleShip(MEM64(x21 + 0x110));
            x0 = t4;
            x19 = (x19 + ((-t4) & 1));
            goto L_1ED4DAC;
            L_1ED4E14:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            L_1ED4E20:
            return x19;
            L_1ED4E3C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED4E40:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED4E44:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ED4E5C;
            L_1ED4E5C:
            if (x1 != 1) {
                x20 = x0;
                goto L_1ED4E90;
            }
            t5 = __cxa_begin_catch(x0);
            t6 = __cxa_end_catch(t5);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (MEM64(t5) == 0) goto L_1ED4E20;
            il2cpp_helper_0xAF5570(MEM64(t5));
            x20 = x0;
            L_1ED4E90:
            x21 = 0;
            goto L_1ED4E9C;
            L_1ED4E9C:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 0x20));
            if (x21 != 0) goto L_1ED4EB4;
            _Unwind_Resume(x20);
            L_1ED4EB4:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1ED4EC0 Offset: 0x1ED4EC0
        private int NumFactionsOfType(FactionType type)
        {
            if ((*(0x3B0A8BA) & 1) != 0) {
                x1 = type;
                x19 = type;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ED4F3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List.Enumerator<Faction>.get_Current()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.GetEnumerator()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0A8BA) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ED4F3C:
            local_10 = 0;
            local_18 = 0;
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1ED4F54;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1ED4F54:
            if (*(0x3B067FB) != 0) goto L_1ED4F74;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1ED4F74:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1ED4F88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1ED4F88:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ED5040;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_1ED5040;
            }
            t1 = System.Collections.Generic.List<object>.GetEnumerator(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458));
            x0 = t1;
            x20 = 0;
            x22 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.Dispose()));
            x23 = &slot(methodof(System.Collections.Generic.List.Enumerator<Faction>.MoveNext()));
            x24 = &slot(typeof(UnityEngine.Object));
            L_1ED4FCC:
            t2 = System.Collections.Generic.List.Enumerator<object>.MoveNext((sp + 8));
            if ((t2 & 1) == 0) {
                x0 = t2;
                goto L_1ED5018;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = 0x3b06000;
                goto L_1ED4FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = 0x3b06000;
            L_1ED4FF0:
            t3 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t3 & 1) == 0) {
                x0 = t3;
                goto L_1ED4FCC;
            }
            if (x21 == 0) {
                x0 = t3;
                goto L_1ED5044;
            }
            x0 = t3;
            x20 = (MEM32(x21 + 0x1B4) == type ? (x20 + 1) : x20);
            goto L_1ED4FCC;
            L_1ED5018:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            L_1ED5024:
            return x20;
            L_1ED5040:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED5044:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            goto L_1ED5054;
            L_1ED5054:
            if (x1 != 1) {
                x19 = x0;
                goto L_1ED5088;
            }
            t4 = __cxa_begin_catch(x0);
            t5 = __cxa_end_catch(t4);
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (MEM64(t4) == 0) goto L_1ED5024;
            il2cpp_helper_0xAF5570(MEM64(t4));
            x19 = x0;
            L_1ED5088:
            x21 = 0;
            goto L_1ED5094;
            L_1ED5094:
            System.Collections.Generic.List.Enumerator<object>.Dispose((sp + 8));
            if (x21 != 0) goto L_1ED50AC;
            _Unwind_Resume(x19);
            L_1ED50AC:
            il2cpp_helper_0xAF5570(x21);
            il2cpp_helper_0x8B290C(x0);
        }

        // RVA: 0x1ED44DC Offset: 0x1ED44DC
        public static Faction CreateFactionAndAIAndAssignName(FactionSpawnerSpawnType spawnType)
        {
            t1 = Pixelfactor.IP.Scenarios.FactionSpawner.CreateFactionAndAI(spawnType);
            Pixelfactor.IP.Scenarios.FactionSpawner.AssignNewFactionName(spawnType, t1);
            return t1;
        }

        // RVA: 0x1ED50B8 Offset: 0x1ED50B8
        public static Faction CreateFactionAndAI(FactionSpawnerSpawnType spawnType)
        {
            if ((*(0x3B0A8BB) & 1) != 0) {
                x19 = spawnType;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1ED5170;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<PilotRankingSystem>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<AvatarProfile>.AddRange()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<PilotRankingSystem>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(object[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT("Faction type {0} has None faction type" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Faction type {0} has Player faction type" /* string literal */);
            *(0x3B0A8BB) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1ED5170:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1ED5180;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1ED5180:
            if (*(0x3B07B16) != 0) goto L_1ED51A0;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1ED51A0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1ED51B4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1ED51B4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1ED57A0;
            t1 = Pixelfactor.IP.UnityObjectHelper.InstantiateAndGetComponent<object>(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0xD0), 0);
            if (spawnType == 0) {
                x0 = t1;
                goto L_1ED57A0;
            }
            UnityEngine.Random.get_value();
            t2 = powf(f0, MEM32(spawnType + 0x90));
            if (t1 == 0) goto L_1ED57A0;
            MEM32(t1 + 0x150) = (MEM32(spawnType + 0x88) + ((MEM32(spawnType + 0x8C) - MEM32(spawnType + 0x88)) * (t2 >= 0 ? min(t2, ?) : 0)));
            Pixelfactor.IP.Engine.Factions.Faction.CreateAISettingsIfNull(t1);
            if (MEM8(spawnType + 0x2A) == 0) {
                f8 = ?;
                x20 = t1;
                goto L_1ED523C;
            }
            Pixelfactor.IP.Engine.Factions.Faction.FindOrCreateBountyBoard(t1);
            f8 = ?;
            x20 = t1;
            L_1ED523C:
            if (MEM64(x20 + 0x28) == 0) {
                x0 = MEM64(x20 + 0x28);
                goto L_1ED57A0;
            }
            System.Collections.Generic.List<object>.AddRange(MEM64(x20 + 0x28), MEM64(spawnType + 0x18));
            if (((MEM32(spawnType + 0xC0) >> 31) & 1) != 0) {
                x0 = MEM32(spawnType + 0xC0);
                goto L_1ED527C;
            }
            t3 = UnityEngine.Random.Range(MEM32(spawnType + 0xC0), (MEM32(spawnType + 0xC4) + 1));
            if (MEM64(x20 + 0x110) == 0) {
                x0 = t3;
                goto L_1ED57A0;
            }
            MEM32(MEM64(x20 + 0x110) + 0x6C) = t3;
            x0 = t3;
            L_1ED527C:
            if (MEM64(x20 + 0x110) == 0) goto L_1ED57A0;
            MEM8(MEM64(x20 + 0x110) + 0x35) = MEM8(spawnType + 0xC8);
            Pixelfactor.IP.Scenarios.FactionSpawner.SetSpawnedFactionCredits(spawnType, x20);
            MEM8(x20 + 0x180) = 1;
            MEM8(x20 + 0x1F0) = 1;
            UnityEngine.Random.get_value();
            t4 = powf(f0, *(0x2ADE7A0));
            MEM32(x20 + 0x154) = t4;
            t5 = UnityEngine.Random.get_value();
            MEM32(x20 + 0x158) = t5;
            t6 = Pixelfactor.IP.Scenarios.FactionSpawner.GetRandomTradeEfficiency();
            MEM32(x20 + 0x148) = t6;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                f9 = MEM32(x20 + 0x150);
                x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1ED52EC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            f9 = MEM32(x20 + 0x150);
            x22 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1ED52EC:
            if (*(0x3B067FB) != 0) {
                x23 = 0x3b06000;
                goto L_1ED530C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x23 = 0x3b06000;
            L_1ED530C:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1ED5320;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1ED5320:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ED57A0;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x440) == 0) goto L_1ED57A0;
            MEM8(x20 + 0x1F1) = (f9 < 0 ? 1 : 0);
            UnityEngine.Random.get_value();
            t7 = powf(f0, MEM32(spawnType + 0x9C));
            MEM32(x20 + 0x14C) = (MEM32(spawnType + 0x94) + ((MEM32(spawnType + 0x98) - MEM32(spawnType + 0x94)) * (t7 >= 0 ? min(t7, f8) : 0)));
            if (MEM64(spawnType + 0x78) == 0) goto L_1ED57A0;
            MEM32(x20 + 0x1B4) = MEM32(MEM64(spawnType + 0x78) + 0x28);
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x21 = MEM64(spawnType + 0xF8);
                goto L_1ED53A4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x21 = MEM64(spawnType + 0xF8);
            L_1ED53A4:
            t8 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t8 & 1) == 0) goto L_1ED53C0;
            x0 = t8;
            x1 = MEM64(spawnType + 0xF8);
            goto L_1ED53E8;
            L_1ED53C0:
            if (MEM64(spawnType + 0x100) == 0) {
                x0 = MEM64(spawnType + 0x100);
                goto L_1ED57A0;
            }
            if (MEM32(MEM64(spawnType + 0x100) + 0x18) < 1) {
                x0 = MEM64(spawnType + 0x100);
                goto L_1ED5790;
            }
            t9 = Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<object>(MEM64(spawnType + 0x100));
            x0 = t9;
            x1 = t9;
            L_1ED53E8:
            MEM64(x20 + 0x1D0) = x1;
            x0 = (x20 + 0x1d0);
            L_1ED53F0:
            IL2CPP_WRITE_BARRIER(x0, x1);
            UnityEngine.Random.get_value();
            t10 = powf(f0, MEM32(spawnType + 0xB0));
            if (MEM64(x20 + 0x110) == 0) goto L_1ED57A0;
            MEM32(MEM64(x20 + 0x110) + 0x40) = (MEM32(spawnType + 0xA8) + ((MEM32(spawnType + 0xAC) - MEM32(spawnType + 0xA8)) * (t10 >= 0 ? min(t10, f8) : 0)));
            UnityEngine.Random.get_value();
            t11 = powf(f0, MEM32(spawnType + 0xB0));
            if (MEM64(x20 + 0x110) == 0) goto L_1ED57A0;
            MEM32(MEM64(x20 + 0x110) + 0x44) = (MEM32(spawnType + 0xB4) + ((MEM32(spawnType + 0xB8) - MEM32(spawnType + 0xB4)) * (t11 >= 0 ? min(t11, f8) : 0)));
            if (MEM64(x20 + 0x110) == 0) goto L_1ED57A0;
            MEM64(MEM64(x20 + 0x110) + 0x50) = MEM64(spawnType + 0x80);
            t12 = UnityEngine.Random.get_value();
            MEM32(MEM64(x20 + 0x110) + 0x3C) = (MEM32(spawnType + 0x38) + ((MEM32(spawnType + 0x3C) - MEM32(spawnType + 0x38)) * (t12 >= 0 ? min(t12, f8) : 0)));
            if (MEM64(x20 + 0x110) == 0) goto L_1ED57A0;
            MEM32(MEM64(x20 + 0x110) + 0x64) = MEM32(spawnType + 0xCC);
            MEM32(MEM64(x20 + 0x110) + 0x70) = MEM32(spawnType + 0xD0);
            MEM32(MEM64(x20 + 0x110) + 0x18) = MEM32(spawnType + 0xF4);
            t13 = Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            MEM32(MEM64(x20 + 0x110) + 0x58) = t13;
            t14 = Pixelfactor.Maths.RandomFloatWithPower(0, x1, x2);
            if (MEM64(x20 + 0x110) == 0) goto L_1ED57A0;
            MEM32(MEM64(x20 + 0x110) + 0x74) = t14;
            t15 = UnityEngine.Random.Range(0, x1);
            if (MEM64(x20 + 0x110) == 0) goto L_1ED57A0;
            MEM32(MEM64(x20 + 0x110) + 0x5C) = t15;
            t16 = UnityEngine.Random.Range(0, x1);
            if (MEM64(x20 + 0x110) == 0) goto L_1ED57A0;
            MEM32(MEM64(x20 + 0x110) + 0x60) = t16;
            MEM64(x20 + 0xE4) = MEM64((spawnType + 0x114));
            Pixelfactor.IP.Engine.Factions.Faction.Init(x20);
            if (MEM64(spawnType + 0x78) == 0) {
                x0 = MEM64(spawnType + 0x78);
                goto L_1ED57A0;
            }
            if (MEM32(MEM64(spawnType + 0x78) + 0x2C) == 0) goto L_1ED5564;
            Pixelfactor.IP.Scenarios.FactionSpawner.CreateAndInitFactionAI(MEM64(spawnType + 0x78), x20);
            L_1ED5564:
            if (MEM64(x20 + 0x110) == 0) {
                x0 = MEM64(x20 + 0x110);
                goto L_1ED57A0;
            }
            t17 = Pixelfactor.IP.Engine.Factions.FactionAISettings.get_PreferSingleShip(MEM64(x20 + 0x110));
            if ((t17 & 1) == 0) goto L_1ED5640;
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = MEM64(x20 + 0x1A0);
                goto L_1ED558C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = MEM64(x20 + 0x1A0);
            L_1ED558C:
            if (MEM8(x23 + 0x7FB) != 0) goto L_1ED55A8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x23 + 0x7FB) = 1;
            L_1ED55A8:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x0 = MEM64(x22);
                goto L_1ED55BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x0 = MEM64(x22);
            L_1ED55BC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ED57A0;
            if (x21 == 0) goto L_1ED57A0;
            t18 = Pixelfactor.IP.Engine.Factions.FactionAIBase.SpawnAndInitialiseNpcPilotWithRandomName(x21, MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x278), 0);
            if (t18 == 0) {
                x0 = t18;
                goto L_1ED57A0;
            }
            if (MEM64(t18 + 0x58) == 0) {
                x0 = MEM64(t18 + 0x58);
                goto L_1ED57A0;
            }
            Pixelfactor.IP.Engine.Person.SyncPersonalityWithFaction(MEM64(t18 + 0x58), x20);
            MEM16(t18 + 0x44) = 0;
            Pixelfactor.IP.Engine.NpcPilot.Init(t18);
            if (MEM64(t18 + 0x58) == 0) {
                x0 = MEM64(t18 + 0x58);
                goto L_1ED57A0;
            }
            Pixelfactor.IP.Engine.Person.set_Faction(MEM64(t18 + 0x58), x20);
            if (MEM64(t18 + 0x58) == 0) {
                x0 = MEM64(t18 + 0x58);
                goto L_1ED57A0;
            }
            Pixelfactor.IP.Engine.Person.AssignFirstPilotRankIfNull(MEM64(t18 + 0x58));
            Pixelfactor.IP.Engine.Factions.Faction.set_LeaderPerson(x20, MEM64(t18 + 0x58));
            L_1ED5640:
            Pixelfactor.IP.Engine.Factions.Faction.SetSpawnTimeToCurrent(x20);
            if (MEM32(spawnType + 0xF0) < 1) {
                x1 = MEM32(spawnType + 0xF0);
                goto L_1ED5670;
            }
            t19 = UnityEngine.Random.Range(MEM32(spawnType + 0xEC), MEM32(spawnType + 0xF0));
            if (MEM64(x20 + 0x110) == 0) {
                x0 = t19;
                goto L_1ED57A0;
            }
            MEM32(MEM64(x20 + 0x110) + 0x48) = t19;
            L_1ED5670:
            t20 = Pixelfactor.IP.Scenarios.FactionSpawner.ShouldApplyTeamColour(x20);
            if ((t20 & 1) == 0) goto L_1ED5684;
            Pixelfactor.IP.Scenarios.FactionSpawner.ApplyTeamColour(x20);
            L_1ED5684:
            MEM8(x20 + 0x190) = 0;
            if (MEM32(x20 + 0x1B4) == 4) {
                x21 = &slot(typeof(UnityEngine.Debug));
                x8 = &slot(typeof(object[]));
                goto L_1ED5704;
            }
            if (MEM32(x20 + 0x1B4) != 0) goto L_1ED5774;
            il2cpp_helper_0xB0E9F0(typeof(object[]));
            if (x0 == 0) goto L_1ED57A0;
            il2cpp_helper_0xB0EA84(spawnType);
            if (x0 == 0) goto L_1ED57A4;
            if (MEM32(x0 + 0x18) == 0) goto L_1ED57B0;
            MEM64(x0 + 0x20) = spawnType;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), spawnType);
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = x0;
                goto L_1ED56F8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = x0;
            L_1ED56F8:
            x8 = &slot("Faction type {0} has None faction type" /* string literal */);
            goto L_1ED575C;
            L_1ED5704:
            il2cpp_helper_0xB0E9F0(MEM64(x8));
            if (x0 == 0) goto L_1ED57A0;
            il2cpp_helper_0xB0EA84(spawnType);
            if (x0 == 0) goto L_1ED57A4;
            if (MEM32(x0 + 0x18) == 0) goto L_1ED57B0;
            MEM64(x0 + 0x20) = spawnType;
            IL2CPP_WRITE_BARRIER((x0 + 0x20), spawnType);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = x0;
                goto L_1ED5754;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = x0;
            L_1ED5754:
            x8 = &slot("Faction type {0} has Player faction type" /* string literal */);
            L_1ED575C:
            UnityEngine.Debug.LogErrorFormat(spawnType, MEM64(x8), x20);
            x20 = 0;
            L_1ED5774:
            return x20;
            L_1ED5790:
            MEM64(x20 + 0x1D0) = 0;
            x0 = (x20 + 0x1d0);
            x1 = 0;
            goto L_1ED53F0;
            L_1ED57A0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1ED57A4:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1ED57B0:
            il2cpp_helper_0xB0EBC8(x0);
        }

        // RVA: 0x1ED04F0 Offset: 0x1ED04F0
        public static float GetRandomTradeEfficiency()
        {
            if ((*(0x3B0A8BC) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1ED0524;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0A8BC) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1ED0524:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1ED0534;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1ED0534:
            if (*(0x3B07B16) != 0) {
                x20 = 0x3b07000;
                goto L_1ED0554;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            x20 = 0x3b07000;
            L_1ED0554:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1ED0568;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1ED0568:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1ED061C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1ED061C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x38) == 0) goto L_1ED061C;
            t1 = UnityEngine.Random.get_value();
            if (MEM8(x20 + 0xB16) != 0) {
                f8 = t1;
                f9 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x38) + 0x18);
                goto L_1ED05B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            MEM8(x20 + 0xB16) = 1;
            f8 = t1;
            f9 = MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x38) + 0x18);
            L_1ED05B0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1ED05C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1ED05C4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1ED061C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1ED061C;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x38) == 0) goto L_1ED061C;
            t2 = powf(f8, MEM32(MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x38) + 0x1C));
            return x0;
            L_1ED061C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED57B4 Offset: 0x1ED57B4
        public static void AssignNewFactionName(FactionSpawnerSpawnType spawnType, Faction faction)
        {
            if ((*(0x3B0A8BD) & 1) != 0) {
                x0 = spawnType;
                x1 = faction;
                x19 = faction;
                x20 = spawnType;
                goto L_1ED5844;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<int>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<BarName>.get_HasValue()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Nullable<BarName>.get_Value()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator));
            IL2CPP_RUNTIME_CLASS_INIT("Could not create unique name for bar owner faction. Assigning generic name" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("Failed to generate name for outlaw faction" /* string literal */);
            *(0x3B0A8BD) = 1;
            L_1ED5844:
            local_28 = 0;
            local_30 = 0;
            local_20 = 0;
            local_48 = 0;
            if (spawnType == 0) goto L_1ED5B30;
            if (MEM8(spawnType + 0xC9) == 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x23 = &slot(typeof(UnityEngine.Debug));
                goto L_1ED592C;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                x23 = &slot(typeof(UnityEngine.Debug));
                goto L_1ED587C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            x23 = &slot(typeof(UnityEngine.Debug));
            L_1ED587C:
            if (*(0x3B067FB) != 0) goto L_1ED589C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1ED589C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1ED58B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1ED58B0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ED5B30;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x168) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x168);
                goto L_1ED5B30;
            }
            t1 = Pixelfactor.IP.Engine.Bars.BarNamesController.GetAndRemoveUniqueBarName(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x168));
            local_20 = local_8;
            local_30 = local_18;
            if (local_8 == 0) goto L_1ED5964;
            t2 = System.Nullable<BarName>.get_Value((sp + 0x20));
            if (faction == 0) {
                x0 = t2;
                goto L_1ED5B30;
            }
            MEM64(faction + 0x1C0) = t2;
            IL2CPP_WRITE_BARRIER((faction + 0x1c0), t2);
            t3 = System.Nullable<BarName>.get_Value((sp + 0x20));
            x0 = t3;
            L_1ED591C:
            MEM64(faction + 0x1E8) = x1;
            IL2CPP_WRITE_BARRIER((faction + 0x1e8), x1);
            goto L_1ED5998;
            L_1ED592C:
            if (MEM64(x20 + 0x78) == 0) goto L_1ED5B30;
            if (MEM32(MEM64(x20 + 0x78) + 0x28) != 0x800) goto L_1ED5958;
            if (MEM32(x20 + 0xC0) != 1) goto L_1ED59B0;
            if (MEM32(x20 + 0xC4) != 1) goto L_1ED59B0;
            L_1ED5958:
            if (faction == 0) goto L_1ED5B30;
            x1 = MEM32(faction + 0x1B4);
            goto L_1ED5990;
            L_1ED5964:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = &slot("Could not create unique name for bar owner faction. Assigning generic name" /* string literal */);
                goto L_1ED597C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = &slot("Could not create unique name for bar owner faction. Assigning generic name" /* string literal */);
            L_1ED597C:
            UnityEngine.Debug.LogWarning(MEM64(x20), faction);
            x1 = 1;
            L_1ED5990:
            Pixelfactor.IP.Scenarios.FactionSpawner.AssignFactionName(faction, x1);
            L_1ED5998:
            return;
            L_1ED59B0:
            t4 = UnityEngine.Random.get_value();
            if (t4 >= 0) goto L_1ED59E8;
            t5 = UnityEngine.Random.get_value();
            if (t5 >= 0) goto L_1ED59F4;
            if (faction != 0) {
                x20 = 2;
                goto L_1ED59FC;
            }
            goto L_1ED5B30;
            L_1ED59E8:
            if (faction != 0) {
                x20 = 0;
                goto L_1ED59FC;
            }
            goto L_1ED5B30;
            L_1ED59F4:
            if (faction == 0) goto L_1ED5B30;
            x20 = 1;
            L_1ED59FC:
            if (MEM64(faction + 0x110) == 0) goto L_1ED5B30;
            MEM32(MEM64(faction + 0x110) + 0x68) = x20;
            local_48 = 0;
            if ((MEM32(MEM64(faction + 0x110) + 0x6C) - 2) > 3) goto L_1ED5A54;
            t6 = UnityEngine.Random.get_value();
            if (t6 >= 0) goto L_1ED5A54;
            if (MEM64(faction + 0x110) == 0) goto L_1ED5B30;
            System.Nullable<int>.ctor((sp + 0x48), MEM32(MEM64(faction + 0x110) + 0x6C));
            L_1ED5A54:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1ED5A64;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1ED5A64:
            if (*(0x3B067FB) != 0) goto L_1ED5A84;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1ED5A84:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1ED5A98;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1ED5A98:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1ED5B30;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x170) == 0) goto L_1ED5B30;
            if (MEM32(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator) + 0xE0) != 0) {
                x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x170) + 0x40);
                x22 = 0x3b06000;
                goto L_1ED5ACC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator));
            x21 = MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x170) + 0x40);
            x22 = 0x3b06000;
            L_1ED5ACC:
            t7 = Pixelfactor.IP.OutlawNamesGenerator.PirateNameGenerator.GenerateName(x21, x22, x20, 0);
            if (t7 == 0) goto L_1ED5B04;
            MEM64(faction + 0x1C0) = MEM64(t7 + 0x10);
            IL2CPP_WRITE_BARRIER((faction + 0x1c0), MEM64(t7 + 0x10));
            x1 = MEM64(t7 + 0x18);
            goto L_1ED591C;
            L_1ED5B04:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x20 = &slot("Failed to generate name for outlaw faction" /* string literal */);
                goto L_1ED5B1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = &slot("Failed to generate name for outlaw faction" /* string literal */);
            L_1ED5B1C:
            UnityEngine.Debug.LogWarning(MEM64(x20), faction);
            goto L_1ED5998;
            L_1ED5B30:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED5C94 Offset: 0x1ED5C94
        public static void ApplyTeamColour(Faction faction)
        {
            t1 = Pixelfactor.IP.Scenarios.FactionSpawner.GetTeamColour(faction);
            if (faction == 0) {
                x0 = t1;
                goto L_1ED5CB4;
            }
            MEM64(faction + 0x50) = f0;
            MEM64(faction + 0x58) = f1;
            MEM64(faction + 0x58) = f2;
            MEM64(faction + 0x60) = f3;
            return;
            L_1ED5CB4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED5CB8 Offset: 0x1ED5CB8
        public static Color GetTeamColour(Faction faction)
        {
            if ((*(0x3B0A8BE) & 1) != 0) {
                x0 = faction;
                x19 = faction;
                goto L_1ED5CF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Color>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B0A8BE) = 1;
            L_1ED5CF0:
            if (faction == 0) goto L_1ED5E60;
            if (MEM32(faction + 0x1B4) == 0x40) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1ED5D78;
            }
            if (MEM32(faction + 0x1B4) != 0x20) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1ED5DE0;
            }
            if (MEM32(typeof(Pixelfactor.IP.Engine.GameController) + 0xE0) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
                goto L_1ED5D20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.GameController));
            x19 = &slot(typeof(Pixelfactor.IP.Engine.GameController));
            L_1ED5D20:
            if (*(0x3B07B16) != 0) goto L_1ED5D40;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1ED5D40:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1ED5D54;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1ED5D54:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1ED5E60;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1ED5E60;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x98) == 0) goto L_1ED5E60;
            x8 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x98) + 0x28);
            goto L_1ED5E44;
            L_1ED5D78:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1ED5D88;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1ED5D88:
            if (*(0x3B07B16) != 0) goto L_1ED5DA8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1ED5DA8:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1ED5DBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1ED5DBC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1ED5E60;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1ED5E60;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x98) == 0) goto L_1ED5E60;
            x8 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x98) + 0x30);
            goto L_1ED5E44;
            L_1ED5DE0:
            if (MEM32(MEM64(x19) + 0xE0) != 0) goto L_1ED5DF0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            L_1ED5DF0:
            if (*(0x3B07B16) != 0) goto L_1ED5E10;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.GameController));
            *(0x3B07B16) = 1;
            L_1ED5E10:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1ED5E24;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1ED5E24:
            if (MEM64(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_1ED5E60;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) == 0) goto L_1ED5E60;
            if (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x98) == 0) goto L_1ED5E60;
            x8 = (MEM64(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x8) + 0x268) + 0x98) + 0x38);
            L_1ED5E44:
            return Pixelfactor.Unity.Utils.CollectionExtensions.GetRandom<Color>(MEM64(x8)); // tail call
            L_1ED5E60:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED5C2C Offset: 0x1ED5C2C
        public static bool ShouldApplyTeamColour(Faction faction)
        {
            if (faction == 0) {
                x0 = faction;
                goto L_1ED5C90;
            }
            if (MEM32(faction + 0x1B4) == 0x20) {
                x0 = 1;
                goto L_1ED5C88;
            }
            if (MEM32(faction + 0x1B4) == 0x40) {
                x0 = 1;
                goto L_1ED5C88;
            }
            t1 = Pixelfactor.IP.Engine.Factions.Faction.get_IsMinor(faction);
            t2 = UnityEngine.Random.get_value();
            if ((t1 & 1) == 0) {
                f0 = t2;
                goto L_1ED5C78;
            }
            f0 = t2;
            f1 = *(0x2B421D8);
            goto L_1ED5C80;
            L_1ED5C78:
            f1 = *(0x2B42320);
            L_1ED5C80:
            x0 = (f0 < 0 ? 1 : 0);
            L_1ED5C88:
            return x0;
            L_1ED5C90:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED5B34 Offset: 0x1ED5B34
        public static void SetSpawnedFactionCredits(FactionSpawnerSpawnType spawnType, Faction faction)
        {
            if (spawnType == 0) {
                x0 = spawnType;
                x1 = faction;
                goto L_1ED5C00;
            }
            UnityEngine.Random.get_value();
            t1 = powf(f0, MEM32(spawnType + 0x4C));
            if (*(0x3B0729D) != 0) {
                f10 = (t1 >= 0 ? min(t1, ?) : 0);
                f8 = MEM32(spawnType + 0x50);
                f9 = MEM32(spawnType + 0x54);
                x19 = faction;
                goto L_1ED5B98;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f10 = (t1 >= 0 ? min(t1, ?) : 0);
            f8 = MEM32(spawnType + 0x50);
            f9 = MEM32(spawnType + 0x54);
            L_1ED5B98:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                x0 = typeof(System.Math);
                goto L_1ED5BB0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            L_1ED5BB0:
            if (faction == 0) goto L_1ED5C00;
            Pixelfactor.IP.Engine.Factions.Faction.set_Credits(faction, (((int)(((((float)(f9) - (float)(f8)) * f10) + (float)(f8)))) == 0x7f800000 ? -0x80000000 : ((int)(((int)(((((float)(f9) - (float)(f8)) * f10) + (float)(f8)))))))); // tail call
            return;
            L_1ED5C00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED5C04 Offset: 0x1ED5C04
        private static void CreateAndInitFactionAI(FactionTypeInfo factionTypeInfo, Faction faction)
        {
            if (factionTypeInfo == 0) {
                x0 = factionTypeInfo;
                x1 = faction;
                goto L_1ED5C28;
            }
            if (faction == 0) goto L_1ED5C28;
            Pixelfactor.IP.Engine.Factions.Faction.CreateAndInitFactionAIFromType(faction, MEM32(factionTypeInfo + 0x2C)); // tail call
            return;
            L_1ED5C28:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1ED5E64 Offset: 0x1ED5E64
        public double get_NextFactionSpawnTime()
        {
            return this;
        }

        // RVA: 0x1ED5E6C Offset: 0x1ED5E6C
        public void set_NextFactionSpawnTime(double value)
        {
            this.nextFactionSpawnTime = f0;
            return;
        }

        // RVA: 0x1ED5E74 Offset: 0x1ED5E74
        public double get_NextFreelancerSpawnTime()
        {
            return this;
        }

        // RVA: 0x1ED5E7C Offset: 0x1ED5E7C
        public void set_NextFreelancerSpawnTime(double value)
        {
            this.nextFreelancerSpawnTime = f0;
            return;
        }

        // RVA: 0x1ED5E84 Offset: 0x1ED5E84
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
