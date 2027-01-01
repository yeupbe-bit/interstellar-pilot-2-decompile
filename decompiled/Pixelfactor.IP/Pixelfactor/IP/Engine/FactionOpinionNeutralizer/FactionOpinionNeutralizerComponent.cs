// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.FactionOpinionNeutralizer
// TypeDefIndex: 1913
// ============================================================================
namespace Pixelfactor.IP.Engine.FactionOpinionNeutralizer
{
    public class FactionOpinionNeutralizerComponent : MonoBehaviour
    {
        // ---- Fields ----
        private int currentFactionIndex; // 0x18
        private Faction currentFaction; // 0x20
        private int currentFactionAttitudeIndex; // 0x28
        public FactionOpinionNeutralizerSettings Settings; // 0x30

        // ---- Methods ----

        // RVA: 0x20BFA54 Offset: 0x20BFA54
        private void Update()
        {
            if ((*(0x3B0BA21) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20BFAD0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitude>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA21) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20BFAD0:
            local_c = 0;
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20BFAE8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20BFAE8:
            if (MEM8(MEM64(x0 + 0xB8) + 0x8) == 0) goto L_20BFDFC;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = this.Settings;
                x24 = &slot(typeof(UnityEngine.Object));
                goto L_20BFB10;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = this.Settings;
            x24 = &slot(typeof(UnityEngine.Object));
            L_20BFB10:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20BFDFC;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_20BFB34;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_20BFB34:
            if (*(0x3B067FB) != 0) goto L_20BFB54;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20BFB54:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20BFB68;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20BFB68:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20BFE20;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) goto L_20BFE20;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) + 0x18) < 2) goto L_20BFDFC;
            if (this.Settings == 0) goto L_20BFE20;
            t2 = UnityEngine.Time.get_deltaTime();
            t3 = UnityEngine.Time.get_timeScale();
            if (*(0x3B0729D) != 0) {
                f8 = t3;
                f9 = (t2 * (float)(MEM32(this.Settings + 0x20)));
                goto L_20BFBD4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = t3;
            f9 = (t2 * (float)(MEM32(this.Settings + 0x20)));
            L_20BFBD4:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = (f9 * f8);
                goto L_20BFBF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = (f9 * f8);
            L_20BFBF0:
            if (((int)(f8)) < 0x7f800000) goto L_20BFDFC;
            f10 = ?;
            f9 = ?;
            x20 = (this + 0x20);
            x21 = this.currentFaction;
            x22 = this.currentFaction;
            x25 = ((((int)(f8)) == 0x7f800000 ? -0x80000000 : x8) - 1);
            x26 = &slot(methodof(System.Collections.Generic.List<FactionAttitude>.get_Item()));
            x27 = 0x3f800000;
            x28 = 0x42700000;
            L_20BFC3C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) goto L_20BFC4C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            L_20BFC4C:
            t4 = UnityEngine.Object.op_Inequality(x22, 0);
            if ((t4 & 1) == 0) goto L_20BFC74;
            if (MEM64(x20) == 0) {
                x0 = t4;
                goto L_20BFE20;
            }
            if (MEM32(MEM64(x20) + 0x1B4) != 4) {
                x8 = MEM64(x20);
                goto L_20BFCB4;
            }
            L_20BFC74:
            Pixelfactor.IP.Engine.FactionOpinionNeutralizer.FactionOpinionNeutralizerComponent.NextFaction(this);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = this.currentFaction;
                goto L_20BFC90;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = this.currentFaction;
            L_20BFC90:
            t5 = UnityEngine.Object.op_Equality(x22, x21);
            if ((t5 & 1) != 0) goto L_20BFDFC;
            L_20BFCA4:
            if (x25 == 0) goto L_20BFDFC;
            L_20BFCA8:
            x22 = MEM64(x20);
            x25 = (x25 - 1);
            goto L_20BFC3C;
            L_20BFCB4:
            if (MEM8(x8 + 0x15C) == 0) goto L_20BFD48;
            this.currentFactionAttitudeIndex = (this.currentFactionAttitudeIndex + 1);
            if (MEM64(x8 + 0x170) == 0) {
                x0 = MEM64(x8 + 0x170);
                x1 = (this.currentFactionAttitudeIndex + 1);
                goto L_20BFE20;
            }
            if ((this.currentFactionAttitudeIndex + 1) >= MEM32(MEM64(x8 + 0x170) + 0x18)) goto L_20BFD48;
            t6 = System.Collections.Generic.List<object>.get_Item(MEM64(x8 + 0x170), (this.currentFactionAttitudeIndex + 1));
            if (t6 == 0) {
                x0 = t6;
                goto L_20BFE20;
            }
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x22 = t6;
                x23 = MEM64(t6 + 0x28);
                goto L_20BFD00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x22 = t6;
            x23 = MEM64(t6 + 0x28);
            L_20BFD00:
            t7 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t7 & 1) == 0) goto L_20BFCA4;
            local_c = x27;
            if (MEM32(x22 + 0x18) == 0) goto L_20BFD60;
            if (MEM32(x22 + 0x18) != 1) {
                f8 = 0;
                goto L_20BFD74;
            }
            if (MEM32(x22 + 0x1C) <= 0) {
                f8 = f9;
                goto L_20BFD74;
            }
            local_c = x29;
            f8 = f9;
            goto L_20BFD74;
            L_20BFD48:
            MEM64(x20) = 0;
            IL2CPP_WRITE_BARRIER(x20, 0);
            if (x25 != 0) goto L_20BFCA8;
            goto L_20BFDFC;
            L_20BFD60:
            t8 = Pixelfactor.IP.Engine.FactionOpinionNeutralizer.FactionOpinionNeutralizerComponent.GetBaselineOpinion(MEM64(x20), MEM64(x22 + 0x28), (sp + 12));
            f8 = t8;
            L_20BFD74:
            if (MEM32(x22 + 0x1C) == f8) goto L_20BFCA4;
            t9 = UnityEngine.Time.get_time();
            if (this.Settings == 0) goto L_20BFE20;
            if ((t9 - MEM32(x22 + 0x38)) <= MEM32(this.Settings + 0x18)) goto L_20BFCA4;
            if ((((t9 - MEM32(x22 + 0x38)) / x28) / x28) <= (((((t9 - MEM32(x22 + 0x38)) / x28) / x28) * MEM32(this.Settings + 0x1C)) * x29)) goto L_20BFDE4;
            f8 = (MEM32(x22 + 0x1C) + ((((((t9 - MEM32(x22 + 0x38)) / x28) / x28) * MEM32(this.Settings + 0x1C)) * x29) * ((f8 - MEM32(x22 + 0x1C)) >= 0 ? f10 : f9)));
            L_20BFDE4:
            Pixelfactor.IP.Engine.Factions.FactionAttitude.SetOpinionAndRecordTimeOfChange(x22, MEM64(x20), 0);
            if (x25 != 0) goto L_20BFCA8;
            L_20BFDFC:
            return;
            L_20BFE20:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20BFE24 Offset: 0x20BFE24
        public static float GetBaselineOpinion(Faction currentFaction, Faction targetFaction, out float changeMultiplier)
        {
            if ((*(0x3B0BA22) & 1) != 0) {
                x0 = currentFaction;
                x1 = targetFaction;
                x19 = changeMultiplier;
                x2 = changeMultiplier;
                x20 = currentFaction;
                x21 = targetFaction;
                goto L_20BFE88;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Sector>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BA22) = 1;
            L_20BFE88:
            MEM32(changeMultiplier) = 0x3f800000;
            if (currentFaction == 0) goto L_20C014C;
            t1 = Pixelfactor.IP.Engine.Factions.Faction.GetNeutralityWith(currentFaction, targetFaction);
            if (t1 == 1) {
                x0 = t1;
                goto L_20BFEF8;
            }
            if (MEM32(currentFaction + 0x150) <= *(0x2B42E14)) {
                f0 = MEM32(currentFaction + 0x150);
                f1 = *(0x2B42E14);
                f10 = ?;
                f8 = ?;
                x0 = t1;
                goto L_20BFF00;
            }
            if (targetFaction == 0) {
                x0 = t1;
                goto L_20C014C;
            }
            f0 = MEM32(currentFaction + 0x150);
            f10 = ?;
            f8 = ?;
            x0 = t1;
            L_20BFEC8:
            if (f11 <= ?) {
                f12 = ?;
                f14 = MEM32(targetFaction + 0x150);
                goto L_20BFF30;
            }
            f9 = ((f11 + f10) * ?);
            L_20BFEE8:
            if (f9 > ?) goto L_20BFF58;
            goto L_20C00F4;
            L_20BFEF8:
            goto L_20C0128;
            L_20BFF00:
            if (targetFaction == 0) goto L_20C014C;
            if (MEM32(targetFaction + 0x150) < 0) goto L_20BFEC8;
            if (f0 < 0) goto L_20BFEC8;
            if (MEM32(targetFaction + 0x150) <= f1) {
                f9 = 0;
                goto L_20BFF58;
            }
            goto L_20BFEC8;
            L_20BFF30:
            if (f11 >= 0) {
                f9 = 0;
                goto L_20BFF58;
            }
            t2 = Pixelfactor.IP.Engine.Factions.Faction.get_IsCivilianFromFactionType(currentFaction);
            if (f14 >= f12) {
                f13 = *(0x2B421DC);
                x0 = t2;
                goto L_20C0020;
            }
            if ((t2 & 1) == 0) {
                f13 = *(0x2B421DC);
                x0 = t2;
                goto L_20C0020;
            }
            f9 = 0;
            L_20BFF58:
            t3 = Pixelfactor.IP.Engine.Factions.Faction.get_ControlledSectorCount(targetFaction);
            if (t3 < 1) {
                x0 = t3;
                goto L_20C00F4;
            }
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x22 = t3;
                x23 = MEM64(currentFaction + 0x70);
                x25 = &slot(typeof(UnityEngine.Object));
                goto L_20BFF88;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x22 = t3;
            x23 = MEM64(currentFaction + 0x70);
            x25 = &slot(typeof(UnityEngine.Object));
            L_20BFF88:
            t4 = UnityEngine.Object.op_Inequality(x23, 0);
            if ((t4 & 1) == 0) {
                x0 = t4;
                x24 = 0x2b42000;
                goto L_20C0034;
            }
            if (MEM64(currentFaction + 0x70) == 0) {
                x0 = t4;
                goto L_20C014C;
            }
            if (MEM32(MEM64(x25) + 0xE0) != 0) {
                x23 = MEM64(MEM64(currentFaction + 0x70) + 0x110);
                x24 = 0x2b42000;
                goto L_20BFFBC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x25));
            x23 = MEM64(MEM64(currentFaction + 0x70) + 0x110);
            x24 = 0x2b42000;
            L_20BFFBC:
            t5 = UnityEngine.Object.op_Equality(x23, targetFaction);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20C0034;
            }
            if (MEM32(currentFaction + 0x1B4) == 0x20) {
                x0 = t5;
                goto L_20C0030;
            }
            if (MEM32(currentFaction + 0x1B4) == 0x800) {
                x0 = t5;
                goto L_20BFFEC;
            }
            if (MEM32(currentFaction + 0x1B4) != 0x40) {
                x0 = t5;
                goto L_20C0034;
            }
            x0 = t5;
            L_20BFFEC:
            MEM32(changeMultiplier) = 0x40400000;
            f9 = (f9 - (MEM32(targetFaction + 0x150) + (MEM32(currentFaction + 0x158) >= 0 ? (MEM32(x24 + 0x588) - (min(MEM32(currentFaction + 0x158), f8) * MEM32(x24 + 0x588))) : MEM32(x24 + 0x588))));
            goto L_20C0034;
            L_20C0020:
            f9 = (((f13 - f11) / f13) * f12);
            goto L_20BFEE8;
            L_20C0030:
            f9 = (f9 + f10);
            L_20C0034:
            if (x22 < 2) goto L_20C00F4;
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20C0054;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20C0054:
            if (*(0x3B067FB) != 0) goto L_20C0074;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20C0074:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_20C0088;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_20C0088:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20C014C;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) == 0) goto L_20C014C;
            if (MEM32(currentFaction + 0x1B4) != 0x20) goto L_20C00F4;
            if (((float)(x22) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18))) <= ?) goto L_20C00F4;
            if (MEM32(currentFaction + 0x154) <= *(0x2ADDC60)) goto L_20C00F4;
            t6 = powf(((((float)(x22) / (float)(MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x5A8) + 0x18))) + ?) / ?), MEM32(x24 + 0x588));
            f9 = (f9 - t6);
            L_20C00F4:
            if (f9 >= 0) {
                f0 = ?;
                goto L_20C011C;
            }
            MEM32(changeMultiplier) = ((abs((f9 + f8)) * ?) + MEM32(changeMultiplier));
            f0 = ?;
            L_20C011C:
            if (f9 < 0) goto L_20C0128;
            L_20C0128:
            return x0;
            L_20C014C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C0150 Offset: 0x20C0150
        private void NextFaction()
        {
            if ((*(0x3B0BA23) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20C01A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Faction>.get_Item()));
            *(0x3B0BA23) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20C01A0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20C01B0;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20C01B0:
            if (*(0x3B067FB) != 0) {
                x21 = 0x3b06000;
                goto L_20C01D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            x21 = 0x3b06000;
            L_20C01D0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20C01E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20C01E4:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20C0318;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) goto L_20C0318;
            if (MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) + 0x18) < 1) goto L_20C02FC;
            this.currentFactionIndex = (this.currentFactionIndex + 1);
            if (MEM32(x0 + 0xE0) != 0) {
                x22 = (this.currentFactionIndex + 1);
                goto L_20C021C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x22 = (this.currentFactionIndex + 1);
            L_20C021C:
            if (MEM8(x21 + 0x7FB) != 0) goto L_20C0238;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_20C0238:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20C024C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20C024C:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20C0318;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) goto L_20C0318;
            if (x22 < MEM32(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) + 0x18)) goto L_20C0270;
            this.currentFactionIndex = 0;
            L_20C0270:
            if (MEM32(x0 + 0xE0) != 0) goto L_20C027C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            L_20C027C:
            if (MEM8(x21 + 0x7FB) != 0) goto L_20C0298;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            MEM8(x21 + 0x7FB) = 1;
            L_20C0298:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_20C02AC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_20C02AC:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_20C0318;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458);
                goto L_20C0318;
            }
            t1 = System.Collections.Generic.List<object>.get_Item(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x458), this.currentFactionIndex);
            this.currentFaction = t1;
            IL2CPP_WRITE_BARRIER((this + 0x20), t1);
            MEM32((this + 0x20) + 0x8) = -1;
            return;
            L_20C02FC:
            MEM64(x19 + 0x20) = 0;
            IL2CPP_WRITE_BARRIER((x19 + 0x20), 0); // tail call
            return;
            L_20C0318:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20C0400 Offset: 0x20C0400
        public void .ctor()
        {
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
        }
    }
}
