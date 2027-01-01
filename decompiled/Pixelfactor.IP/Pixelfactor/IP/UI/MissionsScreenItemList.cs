// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.UI
// TypeDefIndex: 232
// ============================================================================
namespace Pixelfactor.IP.UI
{
    public class MissionsScreenItemList : ScrollList<Mission>
    {
        // ---- Fields ----
        public Color CompletedTextColor; // 0xF8
        public Color DefaultTextColor; // 0x108
        public Color FailedTextColor; // 0x118
        private int lastActiveMissionCount; // 0x128
        public MissionsScreen MissionsUI; // 0x130
        public bool ShowCompletedMissions; // 0x138

        // ---- Methods ----

        // RVA: 0x20A35D0 Offset: 0x20A35D0
        protected override void OnRefreshing()
        {
            if ((*(0x3B0B90D) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.Collections.Generic.List<Mission>));
                x21 = 0x3b0b000;
                x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Mission>.OnRefreshing()));
                goto L_20A36CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.OrderBy<Mission, bool>()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Linq.Enumerable.ThenBy<Mission, double>()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Mission, double>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Func<Mission, bool>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerable<Mission>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.IEnumerator<Mission>));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.IEnumerator));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Mission>.Add()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(System.Collections.Generic.List<Mission>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Collections.Generic.List<Mission>));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Mission>.OnRefreshing()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Mission>.get_Engine()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.MissionsScreenItemList.<>c.<OnRefreshing>b__6_0()));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.MissionsScreenItemList.<>c.<OnRefreshing>b__6_1()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.MissionsScreenItemList.<>c));
            *(0x3B0B90D) = 1;
            x20 = &slot(typeof(System.Collections.Generic.List<Mission>));
            x21 = 0x3b0b000;
            x22 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Mission>.OnRefreshing()));
            L_20A36CC:
            Pixelfactor.IP.UI.ScrollList<object>.OnRefreshing(this);
            il2cpp_helper_0xB0EBB0(MEM64(x20));
            if (x0 == 0) goto L_20A3AFC;
            System.Collections.Generic.List<object>.ctor(x0);
            if (MEM64(this + 0x50) == 0) {
                x0 = MEM64(this + 0x50);
                x20 = x0;
                goto L_20A3AFC;
            }
            Pixelfactor.IP.Engine.EngineASX.AbortInvalidMissions(MEM64(this + 0x50));
            if (MEM64(this + 0x50) == 0) {
                x0 = MEM64(this + 0x50);
                x20 = x0;
                goto L_20A3AFC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_Missions(MEM64(this + 0x50));
            if (MEM32(typeof(Pixelfactor.IP.UI.MissionsScreenItemList.<>c) + 0xE0) != 0) {
                x20 = x0;
                x21 = t1;
                x24 = &slot(typeof(Pixelfactor.IP.UI.MissionsScreenItemList.<>c));
                x8 = typeof(Pixelfactor.IP.UI.MissionsScreenItemList.<>c);
                goto L_20A373C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.UI.MissionsScreenItemList.<>c));
            x20 = x0;
            x21 = t1;
            x24 = &slot(typeof(Pixelfactor.IP.UI.MissionsScreenItemList.<>c));
            x8 = typeof(Pixelfactor.IP.UI.MissionsScreenItemList.<>c);
            L_20A373C:
            if (MEM64(MEM64(x8 + 0xB8) + 0x8) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x8);
                goto L_20A37A8;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<Mission, bool>));
                goto L_20A3764;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = &slot(typeof(System.Func<Mission, bool>));
            x8 = MEM64(x24);
            L_20A3764:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) {
                x23 = MEM64(MEM64(x8 + 0xB8));
                goto L_20A3AFC;
            }
            System.Func<object, bool>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.MissionsScreenItemList.<>c.<OnRefreshing>b__6_0()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x8) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x8), x0);
            x22 = x0;
            x23 = MEM64(MEM64(x8 + 0xB8));
            L_20A37A8:
            t2 = System.Linq.Enumerable.OrderBy<object, bool>(x21, x22);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x21 = t2;
                x8 = MEM64(x24);
                goto L_20A37DC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = t2;
            x8 = MEM64(x24);
            L_20A37DC:
            if (MEM64(MEM64(x8 + 0xB8) + 0x10) != 0) {
                x22 = MEM64(MEM64(x8 + 0xB8) + 0x10);
                goto L_20A3848;
            }
            if (MEM32(x8 + 0xE0) != 0) {
                x22 = &slot(typeof(System.Func<Mission, double>));
                goto L_20A3804;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x8);
            x22 = &slot(typeof(System.Func<Mission, double>));
            x8 = MEM64(x24);
            L_20A3804:
            il2cpp_helper_0xB0EBB0(MEM64(x22));
            if (x0 == 0) {
                x23 = MEM64(MEM64(x8 + 0xB8));
                goto L_20A3AFC;
            }
            System.Func<object, double>.ctor(x0, MEM64(MEM64(x8 + 0xB8)), methodof(Pixelfactor.IP.UI.MissionsScreenItemList.<>c.<OnRefreshing>b__6_1()));
            MEM64(MEM64(MEM64(x24) + 0xB8) + 0x10) = x0;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x24) + 0xB8) + 0x10), x0);
            x22 = x0;
            x23 = MEM64(MEM64(x8 + 0xB8));
            L_20A3848:
            t3 = System.Linq.Enumerable.ThenBy<object, double>(x21, x22);
            if (t3 == 0) {
                x0 = t3;
                goto L_20A3AFC;
            }
            if (MEM16(MEM64(t3) + 0x12A) == 0) {
                x1 = typeof(System.Collections.Generic.IEnumerable<Mission>);
                x21 = t3;
                goto L_20A38A0;
            }
            x0 = t3;
            x1 = typeof(System.Collections.Generic.IEnumerable<Mission>);
            x10 = (MEM64(MEM64(t3) + 0xB0) + 8);
            x21 = t3;
            x8 = MEM64(t3);
            x9 = MEM16(MEM64(t3) + 0x12A);
            L_20A3888:
            if (MEM64(x10 - 0x8) == x1) goto L_20A38B0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20A3888;
            }
            L_20A38A0:
            il2cpp_helper_0xB00148(x21);
            goto L_20A38BC;
            L_20A38B0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20A38BC:
            t4 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t4 == 0) {
                x0 = t4;
                x21 = t4;
                x23 = &slot(typeof(System.IDisposable));
                goto L_20A3B00;
            }
            x0 = t4;
            x21 = t4;
            x23 = &slot(typeof(System.IDisposable));
            x24 = &slot(typeof(System.Collections.IEnumerator));
            x25 = &slot(typeof(System.Collections.Generic.IEnumerator<Mission>));
            x26 = &slot(methodof(System.Collections.Generic.List<Mission>.Add()));
            L_20A38F0:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x24);
                goto L_20A3920;
            }
            x1 = MEM64(x24);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_20A3908:
            if (MEM64(x10 - 0x8) == x1) goto L_20A3930;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20A3908;
            }
            L_20A3920:
            il2cpp_helper_0xB00148(x21);
            goto L_20A393C;
            L_20A3930:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20A393C:
            t5 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if ((t5 & 1) == 0) {
                x0 = t5;
                goto L_20A3A40;
            }
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x25);
                goto L_20A397C;
            }
            x0 = t5;
            x1 = MEM64(x25);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_20A3964:
            if (MEM64(x10 - 0x8) == x1) goto L_20A398C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20A3964;
            }
            L_20A397C:
            il2cpp_helper_0xB00148(x21);
            goto L_20A3998;
            L_20A398C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20A3998:
            t6 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (t6 == 0) {
                x0 = t6;
                x22 = t6;
                goto L_20A3AF4;
            }
            if (MEM8(t6 + 0x54) == 0) {
                x22 = t6;
                goto L_20A39BC;
            }
            if (this.ShowCompletedMissions == 0) {
                x0 = t6;
                goto L_20A38F0;
            }
            x22 = t6;
            L_20A39BC:
            t7 = INDIRECT_CALL(MEM64(MEM64(this) + 0x258))(this, x22, MEM64(MEM64(this) + 0x260), x3, x4, x5, x6, x7);
            if ((t7 & 1) == 0) {
                x0 = t7;
                goto L_20A38F0;
            }
            if (MEM8(x22 + 0x70) == 0) {
                x0 = t7;
                goto L_20A38F0;
            }
            MEM32(x20 + 0x1C) = (MEM32(x20 + 0x1C) + 1);
            if (MEM64(x20 + 0x10) == 0) {
                x0 = t7;
                goto L_20A3AF8;
            }
            if (MEM64(x20 + 0x18) >= MEM32(MEM64(x20 + 0x10) + 0x18)) {
                x9 = MEM64(x26);
                goto L_20A3A24;
            }
            MEM32(x20 + 0x18) = (MEM64(x20 + 0x18) + 1);
            MEM64((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20) = x22;
            IL2CPP_WRITE_BARRIER(((MEM64(x20 + 0x10) + MEM64(x20 + 0x18)) + 0x20), x22);
            goto L_20A38F0;
            L_20A3A24:
            System.Collections.Generic.List<object>.AddWithResize(x20, x22);
            goto L_20A38F0;
            L_20A3A40:
            if (x21 == 0) {
                x22 = 0;
                x24 = 7;
                goto L_20A3AA4;
            }
            x22 = 0;
            x24 = 7;
            L_20A3A4C:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_20A3A7C;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_20A3A64:
            if (MEM64(x10 - 0x8) == x1) goto L_20A3A8C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20A3A64;
            }
            L_20A3A7C:
            il2cpp_helper_0xB00148(x21);
            goto L_20A3A98;
            L_20A3A8C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20A3A98:
            t8 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20A3AA4:
            if (x22 != 0) goto L_20A3B04;
            if (x24 == 7) goto L_20A3AB4;
            if (x24 != 0) goto L_20A3ADC;
            L_20A3AB4:
            goto MEM64(MEM64(this) + 0x1E8); // indirect jump / switch
            L_20A3ADC:
            return;
            L_20A3AF4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A3AF8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A3AFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A3B00:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_20A3B04:
            il2cpp_helper_0xAF5570(x22);
            goto L_20A3B24;
            L_20A3B24:
            if (x1 != 1) goto L_20A3B44;
            t9 = __cxa_begin_catch(x0);
            t10 = __cxa_end_catch(t9);
            if (x21 != 0) {
                x0 = t10;
                x22 = MEM64(t9);
                x24 = 0;
                goto L_20A3A4C;
            }
            x22 = MEM64(t9);
            x24 = 0;
            goto L_20A3AA4;
            L_20A3B44:
            if (x21 == 0) {
                x19 = x0;
                x22 = 0;
                goto L_20A3BA8;
            }
            x19 = x0;
            x22 = 0;
            L_20A3B50:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x23);
                goto L_20A3B80;
            }
            x1 = MEM64(x23);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_20A3B68:
            if (MEM64(x10 - 0x8) == x1) goto L_20A3B90;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_20A3B68;
            }
            L_20A3B80:
            il2cpp_helper_0xB00148(x21);
            goto L_20A3B9C;
            L_20A3B90:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_20A3B9C:
            t11 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            L_20A3BA8:
            if (x22 != 0) goto L_20A3BB4;
            _Unwind_Resume(x19);
            L_20A3BB4:
            il2cpp_helper_0xAF5570(x22);
            if (x21 != 0) {
                x19 = x0;
                goto L_20A3B50;
            }
            x19 = x0;
            goto L_20A3BA8;
        }

        // RVA: 0x20A3BCC Offset: 0x20A3BCC
        protected override bool DetermineIsStale()
        {
            if ((*(0x3B0B90E) & 1) != 0) {
                x0 = this;
                x19 = this;
                goto L_20A3C04;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Object));
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Mission>.get_Engine()));
            *(0x3B0B90E) = 1;
            L_20A3C04:
            if (MEM64(this + 0x50) == 0) goto L_20A3C94;
            if (MEM32(typeof(UnityEngine.Object) + 0xE0) != 0) {
                x20 = MEM64(MEM64(this + 0x50) + 0x678);
                goto L_20A3C28;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Object));
            x20 = MEM64(MEM64(this + 0x50) + 0x678);
            L_20A3C28:
            t1 = UnityEngine.Object.op_Inequality(x20, 0);
            if ((t1 & 1) == 0) goto L_20A3C60;
            if (MEM64(this + 0x50) == 0) {
                x0 = t1;
                goto L_20A3C94;
            }
            if (MEM64(MEM64(this + 0x50) + 0x678) == 0) {
                x0 = MEM64(MEM64(this + 0x50) + 0x678);
                goto L_20A3C94;
            }
            t2 = Pixelfactor.IP.Engine.WorldBase.get_ActiveMissionCount(MEM64(MEM64(this + 0x50) + 0x678));
            if (this.lastActiveMissionCount != t2) {
                x0 = t2;
                goto L_20A3C68;
            }
            L_20A3C60:
            x0 = 0;
            goto L_20A3C88;
            L_20A3C68:
            if (MEM64(this + 0x50) == 0) goto L_20A3C94;
            if (MEM64(MEM64(this + 0x50) + 0x678) == 0) {
                x0 = MEM64(MEM64(this + 0x50) + 0x678);
                goto L_20A3C94;
            }
            t3 = Pixelfactor.IP.Engine.WorldBase.get_ActiveMissionCount(MEM64(MEM64(this + 0x50) + 0x678));
            this.lastActiveMissionCount = t3;
            x0 = 1;
            L_20A3C88:
            return x0;
            L_20A3C94:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x20A3C98 Offset: 0x20A3C98
        public void .ctor()
        {
            if ((*(0x3B0B90F) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<Mission>));
                x21 = (this + 0x108);
                goto L_20A3CE0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(methodof(Pixelfactor.IP.UI.ScrollList<Mission>..ctor()));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.UI.ScrollList<Mission>));
            *(0x3B0B90F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.UI.ScrollList<Mission>));
            x21 = (this + 0x108);
            L_20A3CE0:
            this.CompletedTextColor = *(0x2B421B0);
            MEM64(x21) = ?;
            MEM64(x21 + 0x8) = *(0x2B42000);
            this.lastActiveMissionCount = -1;
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Mission>..ctor()));
                goto L_20A3D1C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(methodof(Pixelfactor.IP.UI.ScrollList<Mission>..ctor()));
            L_20A3D1C:
            Pixelfactor.IP.UI.ScrollList<object>.ctor(this); // tail call
            return;
        }
    }
}
