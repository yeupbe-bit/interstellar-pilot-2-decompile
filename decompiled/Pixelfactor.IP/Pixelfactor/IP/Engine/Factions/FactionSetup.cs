// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine.Factions
// TypeDefIndex: 1998
// ============================================================================
namespace Pixelfactor.IP.Engine.Factions
{
    public class FactionSetup : MonoBehaviour
    {
        // ---- Fields ----
        public bool ApplyNow; // 0x18
        public List<FactionAttitudeSetupSpecific> Attitudes; // 0x20
        public bool ForceTwoWay; // 0x28
        public List<FactionAttitudeSetupGlobal> GlobalAttitudes; // 0x30
        private Faction sourceFaction; // 0x38

        // ---- Methods ----

        // RVA: 0x20FF6F4 Offset: 0x20FF6F4
        public void ApplyAttitudes()
        {
            if ((*(0x3B0BC63) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_20FF798;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitudeSetupSpecific>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitudeSetupGlobal>.RemoveAt()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitudeSetupGlobal>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitudeSetupSpecific>.get_Count()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitudeSetupSpecific>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitudeSetupGlobal>.get_Item()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT("FactionSetup: could not apply faction attitudes because can't find the engine" /* string literal */);
            *(0x3B0BC63) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_20FF798:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_20FF7A8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_20FF7A8:
            if (*(0x3B067FB) != 0) goto L_20FF7C8;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_20FF7C8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                x21 = &slot(typeof(UnityEngine.Object));
                goto L_20FF7E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            x21 = &slot(typeof(UnityEngine.Object));
            L_20FF7E4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
                goto L_20FF800;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = MEM64(MEM64(x0 + 0xB8) + 0x10);
            L_20FF800:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20FF87C;
            if (this.Attitudes == 0) {
                x0 = this.Attitudes;
                goto L_20FF914;
            }
            x0 = this.Attitudes;
            x21 = &slot(methodof(System.Collections.Generic.List<FactionAttitudeSetupSpecific>.get_Item()));
            x22 = &slot(methodof(System.Collections.Generic.List<FactionAttitudeSetupSpecific>.RemoveAt()));
            L_20FF82C:
            if (MEM32(x0 + 0x18) <= 0) goto L_20FF8B0;
            t2 = System.Collections.Generic.List<object>.get_Item(x0, 0);
            if (t2 == 0) {
                x0 = t2;
                goto L_20FF914;
            }
            Pixelfactor.IP.Engine.Factions.FactionAttitudeSetup.Apply(t2, x20, this.sourceFaction, this.ForceTwoWay);
            if (this.Attitudes == 0) {
                x0 = this.Attitudes;
                goto L_20FF914;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.Attitudes, 0);
            if (this.Attitudes != 0) {
                x0 = this.Attitudes;
                goto L_20FF82C;
            }
            x0 = this.Attitudes;
            goto L_20FF914;
            L_20FF87C:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x20 = &slot("FactionSetup: could not apply faction attitudes because can't find the engine" /* string literal */);
                goto L_20FF89C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x20 = &slot("FactionSetup: could not apply faction attitudes because can't find the engine" /* string literal */);
            L_20FF89C:
            UnityEngine.Debug.LogWarning(MEM64(x20), this);
            goto L_20FF918;
            L_20FF8B0:
            if (this.GlobalAttitudes == 0) {
                x0 = this.GlobalAttitudes;
                goto L_20FF914;
            }
            x0 = this.GlobalAttitudes;
            x21 = &slot(methodof(System.Collections.Generic.List<FactionAttitudeSetupGlobal>.get_Item()));
            x22 = &slot(methodof(System.Collections.Generic.List<FactionAttitudeSetupGlobal>.RemoveAt()));
            L_20FF8C8:
            if (MEM32(x0 + 0x18) < 1) goto L_20FF918;
            t3 = System.Collections.Generic.List<object>.get_Item(x0, 0);
            if (t3 == 0) {
                x0 = t3;
                goto L_20FF914;
            }
            Pixelfactor.IP.Engine.Factions.FactionAttitudeSetup.Apply(t3, x20, this.sourceFaction, this.ForceTwoWay);
            if (this.GlobalAttitudes == 0) {
                x0 = this.GlobalAttitudes;
                goto L_20FF914;
            }
            System.Collections.Generic.List<object>.RemoveAt(this.GlobalAttitudes, 0);
            if (this.GlobalAttitudes != 0) {
                x0 = this.GlobalAttitudes;
                goto L_20FF8C8;
            }
            x0 = this.GlobalAttitudes;
            L_20FF914:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20FF918:
            this.ApplyNow = 0;
            return;
        }

        // RVA: 0x20FF92C Offset: 0x20FF92C
        private void Awake()
        {
            if ((*(0x3B0BC64) & 1) != 0) {
                x19 = this;
                x22 = &slot(typeof(UnityEngine.Object));
                goto L_20FF970;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(UnityEngine.Component.GetComponent<Faction>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            *(0x3B0BC64) = 1;
            x22 = &slot(typeof(UnityEngine.Object));
            L_20FF970:
            if (MEM32(MEM64(x22) + 0xE0) != 0) {
                x20 = (this + 0x38);
                x21 = this.sourceFaction;
                goto L_20FF988;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x22));
            x20 = (this + 0x38);
            x21 = this.sourceFaction;
            L_20FF988:
            t1 = UnityEngine.Object.op_Equality(x21, 0);
            if ((t1 & 1) == 0) goto L_20FF9CC;
            t2 = UnityEngine.Component.GetComponent<object>(this);
            this.sourceFaction = t2;
            IL2CPP_WRITE_BARRIER(x20, t2); // tail call
            return;
            L_20FF9CC:
            return;
        }

        // RVA: 0x20FF9DC Offset: 0x20FF9DC
        private void Update()
        {
            if (this.ApplyNow == 0) goto L_20FF9E8;
            Pixelfactor.IP.Engine.Factions.FactionSetup.ApplyAttitudes(this); // tail call
            return;
            L_20FF9E8:
            return;
        }

        // RVA: 0x20FF9EC Offset: 0x20FF9EC
        public void .ctor()
        {
            if ((*(0x3B0BC65) & 1) != 0) {
                x19 = this;
                x21 = &slot(typeof(System.Collections.Generic.List<FactionAttitudeSetupSpecific>));
                goto L_20FFA44;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitudeSetupSpecific>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<FactionAttitudeSetupGlobal>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionAttitudeSetupGlobal>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<FactionAttitudeSetupSpecific>));
            *(0x3B0BC65) = 1;
            x21 = &slot(typeof(System.Collections.Generic.List<FactionAttitudeSetupSpecific>));
            L_20FFA44:
            il2cpp_helper_0xB0EBB0(MEM64(x21));
            if (x0 == 0) goto L_20FFAC0;
            System.Collections.Generic.List<object>.ctor(x0);
            this.Attitudes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x20), x0);
            il2cpp_helper_0xB0EBB0(typeof(System.Collections.Generic.List<FactionAttitudeSetupGlobal>));
            if (x0 == 0) goto L_20FFAC0;
            System.Collections.Generic.List<object>.ctor(x0);
            this.GlobalAttitudes = x0;
            IL2CPP_WRITE_BARRIER((this + 0x30), x0);
            UnityEngine.MonoBehaviour.ctor(this); // tail call
            return;
            L_20FFAC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }
    }
}
