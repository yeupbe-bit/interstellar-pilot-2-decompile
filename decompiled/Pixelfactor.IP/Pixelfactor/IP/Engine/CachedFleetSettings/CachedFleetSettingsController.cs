// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.CachedFleetSettings
// TypeDefIndex: 2273
// ============================================================================
namespace Pixelfactor.IP.Engine.CachedFleetSettings
{
    public class CachedFleetSettingsController
    {
        // ---- Fields ----
        private Dictionary<int, CachedFleetSettingsItem> cachedSettingsByUnit; // 0x10
        private CachedFleetSettingsItem defaultFleetSettings; // 0x18

        // ---- Methods ----

        // RVA: 0x21473C4 Offset: 0x21473C4
        public bool get_HasDefaultFleetSettings()
        {
            return (this.defaultFleetSettings != 0 ? 1 : 0);
        }

        // RVA: 0x21473D4 Offset: 0x21473D4
        public CachedFleetSettingsItem get_DefaultFleetSettings()
        {
            return this.defaultFleetSettings;
        }

        // RVA: 0x21473DC Offset: 0x21473DC
        public void set_DefaultFleetSettings(CachedFleetSettingsItem value)
        {
            this.defaultFleetSettings = value;
            IL2CPP_WRITE_BARRIER((this + 0x18), value); // tail call
            return;
        }

        // RVA: 0x21473E4 Offset: 0x21473E4
        public void SetDefaultFleetSettings(Fleet fleet)
        {
            if ((*(0x3B0BF13) & 1) != 0) {
                x1 = fleet;
                x19 = this;
                x20 = fleet;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_214742C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BF13) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_214742C:
            t1 = Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsController.CreateFromFleet(fleet);
            this.defaultFleetSettings = t1;
            IL2CPP_WRITE_BARRIER((this + 0x18), t1);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = (this + 0x18);
                goto L_2147454;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = (this + 0x18);
            L_2147454:
            if (*(0x3B067FB) != 0) {
                x22 = 0x3b06000;
                goto L_2147474;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x22 = 0x3b06000;
            L_2147474:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2147488;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2147488:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21475B8;
            }
            t2 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = t2;
                goto L_21474BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = t2;
            L_21474BC:
            t3 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t3 & 1) == 0) goto L_21475A8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_21474E0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_21474E0:
            if (MEM8(x22 + 0x7FB) != 0) goto L_21474FC;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_21474FC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2147510;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2147510:
            if (MEM64(x19) == 0) goto L_21475B8;
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21475B8;
            }
            t4 = Pixelfactor.IP.Engine.EngineASX.GetFleetFormationById(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM32(MEM64(x19) + 0x20));
            if (t4 == 0) goto L_21475A8;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x19 = t4;
                goto L_2147548;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x19 = t4;
            L_2147548:
            if (MEM8(x22 + 0x7FB) != 0) goto L_2147564;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x22 + 0x7FB) = 1;
            L_2147564:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_2147578;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_2147578:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_21475B8;
            }
            t5 = Pixelfactor.IP.Engine.EngineASX.get_LocalFaction(MEM64(MEM64(x0 + 0xB8) + 0x10));
            if (t5 == 0) {
                x0 = t5;
                goto L_21475B8;
            }
            MEM64(t5 + 0x38) = MEM64(x19 + 0x10);
            IL2CPP_WRITE_BARRIER((t5 + 0x38), MEM64(x19 + 0x10)); // tail call
            return;
            L_21475A8:
            return;
            L_21475B8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21476B4 Offset: 0x21476B4
        public void RestoreFleetSettingsToDefault(Fleet fleet)
        {
            if (this.defaultFleetSettings == 0) goto L_21476C0;
            Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsController.ApplyToFleet(this.defaultFleetSettings, fleet); // tail call
            return;
            L_21476C0:
            return;
        }

        // RVA: 0x2147808 Offset: 0x2147808
        public void CacheForUnit(Unit unit)
        {
            if ((*(0x3B0BF14) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_214785C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, CachedFleetSettingsItem>.set_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            *(0x3B0BF14) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_214785C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2147874;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot(typeof(UnityEngine.Object));
            L_2147874:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(unit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t1;
                goto L_2147898;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t1;
            L_2147898:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_21478E4;
            t3 = Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsController.CreateFromFleet(x21);
            if (unit == 0) {
                x0 = t3;
                goto L_21478F4;
            }
            if (this.cachedSettingsByUnit == 0) {
                x0 = this.cachedSettingsByUnit;
                x2 = t3;
                goto L_21478F4;
            }
            System.Collections.Generic.Dictionary<int, object>.set_Item(this.cachedSettingsByUnit, MEM32(unit + 0xD8), t3); // tail call
            return;
            L_21478E4:
            return;
            L_21478F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21475BC Offset: 0x21475BC
        public static CachedFleetSettingsItem CreateFromFleet(Fleet fleet)
        {
            if ((*(0x3B0BF15) & 1) != 0) {
                x20 = fleet;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsItem));
                goto L_21475F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsItem));
            *(0x3B0BF15) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsItem));
            L_21475F4:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_21476B0;
            MEM32(x0 + 0x20) = -1;
            System.Object.ctor(x0);
            if (fleet == 0) goto L_21476B0;
            t1 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFleetSettings(MEM64(fleet + 0xC8));
            MEM64(x0 + 0x10) = t1;
            IL2CPP_WRITE_BARRIER((x0 + 0x10), t1);
            t2 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportFleetFormationId(fleet);
            MEM32((x0 + 0x10) + 0x10) = t2;
            t3 = Pixelfactor.IP.Engine.SaveGame.SaveGameModelExporter.ExportPlayerFleetSettings(fleet);
            if (MEM64((x0 + 0x10)) == 0) {
                x0 = t3;
                goto L_21476B0;
            }
            MEM64(MEM64((x0 + 0x10)) + 0x38) = t3;
            IL2CPP_WRITE_BARRIER((MEM64((x0 + 0x10)) + 0x38), t3);
            t4 = Pixelfactor.IP.Engine.Fleet.get_IsHomeBaseValid(fleet);
            if ((t4 & 1) == 0) {
                x19 = x0;
                goto L_214769C;
            }
            if (MEM64(fleet + 0x158) == 0) {
                x0 = MEM64(fleet + 0x158);
                goto L_21476B0;
            }
            t5 = Pixelfactor.IP.Engine.SectorTarget.Copy(MEM64(fleet + 0x158));
            MEM64(x0 + 0x18) = t5;
            IL2CPP_WRITE_BARRIER((x0 + 0x18), t5);
            x19 = x0;
            L_214769C:
            return x19;
            L_21476B0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2147908 Offset: 0x2147908
        public void SetItem(Unit unit, CachedFleetSettingsItem item)
        {
            if ((*(0x3B0BF16) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = item;
                x2 = item;
                x20 = unit;
                x21 = this;
                goto L_2147940;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, CachedFleetSettingsItem>.set_Item()));
            *(0x3B0BF16) = 1;
            L_2147940:
            if (unit == 0) goto L_2147970;
            if (this.cachedSettingsByUnit == 0) {
                x0 = this.cachedSettingsByUnit;
                goto L_2147970;
            }
            System.Collections.Generic.Dictionary<int, object>.set_Item(this.cachedSettingsByUnit, MEM32(unit + 0xD8), item); // tail call
            return;
            L_2147970:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2147974 Offset: 0x2147974
        public IEnumerable<KeyValuePair<int, CachedFleetSettingsItem>> get_Items()
        {
            return this.cachedSettingsByUnit;
        }

        // RVA: 0x214797C Offset: 0x214797C
        public void ForgetForUnit(Unit unit)
        {
            if ((*(0x3B0BF17) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_21479AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, CachedFleetSettingsItem>.Remove()));
            *(0x3B0BF17) = 1;
            L_21479AC:
            if (unit == 0) goto L_21479D4;
            if (this.cachedSettingsByUnit == 0) {
                x0 = this.cachedSettingsByUnit;
                goto L_21479D4;
            }
            return System.Collections.Generic.Dictionary<int, object>.Remove(this.cachedSettingsByUnit, MEM32(unit + 0xD8)); // tail call
            L_21479D4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21479D8 Offset: 0x21479D8
        public CachedFleetSettingsItem GetForUnit(Unit unit)
        {
            if ((*(0x3B0BF18) & 1) != 0) {
                x0 = this;
                x1 = unit;
                x19 = unit;
                x20 = this;
                goto L_2147A0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, CachedFleetSettingsItem>.TryGetValue()));
            *(0x3B0BF18) = 1;
            L_2147A0C:
            local_8 = 0;
            if (unit == 0) goto L_2147A50;
            if (this.cachedSettingsByUnit == 0) {
                x0 = this.cachedSettingsByUnit;
                goto L_2147A50;
            }
            t1 = System.Collections.Generic.Dictionary<int, object>.TryGetValue(this.cachedSettingsByUnit, MEM32(unit + 0xD8), (sp + 8));
            return ((t1 & 1) != 0 ? 0 : 0);
            L_2147A50:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x21476C4 Offset: 0x21476C4
        public static void ApplyToFleet(CachedFleetSettingsItem cachedSettings, Fleet fleet)
        {
            if ((*(0x3B0BF19) & 1) != 0) {
                x0 = cachedSettings;
                x1 = fleet;
                x19 = fleet;
                x20 = cachedSettings;
                goto L_2147704;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170));
            *(0x3B0BF19) = 1;
            L_2147704:
            if (fleet == 0) goto L_2147804;
            if (cachedSettings == 0) goto L_2147804;
            if (MEM32(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170) + 0xE0) != 0) {
                x21 = MEM64(fleet + 0xC8);
                x22 = MEM64(cachedSettings + 0x10);
                goto L_214772C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170));
            x21 = MEM64(fleet + 0xC8);
            x22 = MEM64(cachedSettings + 0x10);
            L_214772C:
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportFleetSettings(x21, x22);
            if (MEM64(cachedSettings + 0x10) == 0) goto L_2147804;
            Pixelfactor.IP.Engine.SaveGame.SaveGameModelImporter170.ImportPlayerFleetSettings(MEM64(MEM64(cachedSettings + 0x10) + 0x38), MEM64(fleet + 0xC8));
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_214776C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_214776C:
            if (*(0x3B067FB) != 0) goto L_214778C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_214778C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_21477A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_21477A0:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) {
                x0 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_2147804;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.GetFleetFormationById(MEM64(MEM64(x0 + 0xB8) + 0x10), MEM32(cachedSettings + 0x20));
            MEM64(fleet + 0x30) = t1;
            IL2CPP_WRITE_BARRIER((fleet + 0x30), t1);
            if (MEM64(cachedSettings + 0x18) == 0) {
                x0 = MEM64(cachedSettings + 0x18);
                goto L_21477E8;
            }
            t2 = Pixelfactor.IP.Engine.SectorTarget.Copy(MEM64(cachedSettings + 0x18));
            MEM64(fleet + 0x158) = t2;
            goto L_21477F4;
            L_21477E8:
            MEM64(fleet + 0x158) = 0;
            L_21477F4:
            IL2CPP_WRITE_BARRIER((fleet + 0x158), 0); // tail call
            return;
            L_2147804:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x2147A54 Offset: 0x2147A54
        public void ApplyDefaultSettingsToFleet(Fleet fleet)
        {
            if (this.defaultFleetSettings == 0) goto L_2147A60;
            Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsController.ApplyToFleet(this.defaultFleetSettings, fleet); // tail call
            return;
            L_2147A60:
            return;
        }

        // RVA: 0x2147A64 Offset: 0x2147A64
        public void ApplyCachedUnitFleetSettings(Unit unit)
        {
            if ((*(0x3B0BF1A) & 1) != 0) {
                x1 = unit;
                x19 = unit;
                x20 = this;
                x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
                goto L_2147AD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            IL2CPP_RUNTIME_CLASS_INIT("Expecting unit " /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" to have a fleet" /* string literal */);
            *(0x3B0BF1A) = 1;
            x22 = &slot(typeof(Pixelfactor.IP.Engine.UnitExtensions));
            L_2147AD0:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_2147AE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x21 = &slot(typeof(UnityEngine.Object));
            L_2147AE8:
            t1 = Pixelfactor.IP.Engine.UnitExtensions.GetFleet(unit);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = t1;
                goto L_2147B0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = t1;
            L_2147B0C:
            t2 = UnityEngine.Object.op_Inequality(x21, 0);
            if ((t2 & 1) == 0) goto L_2147B44;
            t3 = Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsController.GetForUnit(this, unit);
            if (t3 == 0) goto L_2147BC4;
            Pixelfactor.IP.Engine.CachedFleetSettings.CachedFleetSettingsController.ApplyToFleet(t3, x21); // tail call
            return;
            L_2147B44:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = &slot(typeof(UnityEngine.Debug));
                x21 = &slot(" to have a fleet" /* string literal */);
                x22 = &slot("Expecting unit " /* string literal */);
                goto L_2147B6C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = &slot(typeof(UnityEngine.Debug));
            x21 = &slot(" to have a fleet" /* string literal */);
            x22 = &slot("Expecting unit " /* string literal */);
            L_2147B6C:
            t4 = Pixelfactor.IP.Engine.UnitExtensions.GetFriendlyName(unit, 0);
            t5 = System.String.Concat(MEM64(x22), t4, MEM64(x21));
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x19 = t5;
                goto L_2147BAC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t5;
            L_2147BAC:
            UnityEngine.Debug.LogError(x19); // tail call
            return;
            L_2147BC4:
            return;
        }

        // RVA: 0x2147BD4 Offset: 0x2147BD4
        public void .ctor()
        {
            if ((*(0x3B0BF1B) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, CachedFleetSettingsItem>));
                goto L_2147C14;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.Dictionary<int, CachedFleetSettingsItem>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.Dictionary<int, CachedFleetSettingsItem>));
            *(0x3B0BF1B) = 1;
            x21 = &slot(typeof(System.Collections.Generic.Dictionary<int, CachedFleetSettingsItem>));
            L_2147C14:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_2147C5C;
            System.Collections.Generic.Dictionary<int, object>.ctor(x0, 8);
            this.cachedSettingsByUnit = x0;
            IL2CPP_WRITE_BARRIER((this + 0x10), x0);
            System.Object.ctor(this); // tail call
            return;
            L_2147C5C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
