// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.Engine
// TypeDefIndex: 1256
// ============================================================================
namespace Pixelfactor.IP.Engine
{
    public class DateAndTimeUtils
    {
        // ---- Fields ----
        public const float SecondsInOneGameDay = 1800;
        public string DateFormat; // 0x10
        public string DateFormatWithArg; // 0x18
        private EngineASX engine; // 0x20

        // ---- Methods ----

        // RVA: 0x1F6BCF0 Offset: 0x1F6BCF0
        public void .ctor(EngineASX engine)
        {
            if ((*(0x3B0AEC2) & 1) != 0) {
                x19 = engine;
                x20 = this;
                x21 = &slot("{0:yyyy-MM-dd HH:mm}" /* string literal */);
                x23 = &slot("yyyy-MM-dd HH:mm" /* string literal */);
                goto L_1F6BD40;
            }
            IL2CPP_RUNTIME_CLASS_INIT("{0:yyyy-MM-dd HH:mm}" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("yyyy-MM-dd HH:mm" /* string literal */);
            *(0x3B0AEC2) = 1;
            x21 = &slot("{0:yyyy-MM-dd HH:mm}" /* string literal */);
            x23 = &slot("yyyy-MM-dd HH:mm" /* string literal */);
            L_1F6BD40:
            this.DateFormat = MEM64(x23);
            IL2CPP_WRITE_BARRIER((this + 0x10), MEM64(x23));
            this.DateFormatWithArg = MEM64(x21);
            IL2CPP_WRITE_BARRIER((this + 0x18), MEM64(x21));
            System.Object.ctor(this);
            this.engine = engine;
            IL2CPP_WRITE_BARRIER((this + 0x20), engine); // tail call
            return;
        }

        // RVA: 0x1F6BD88 Offset: 0x1F6BD88
        public double get_GameWorldElapsedSeconds()
        {
            if (this.engine == 0) {
                x0 = this.engine;
                goto L_1F6BDC0;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F6BDC0;
            }
            return t1;
            L_1F6BDC0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6BDC4 Offset: 0x1F6BDC4
        public double GetGameWorldElapsedSeconds(double realSeconds)
        {
            if (this.engine == 0) {
                x0 = this.engine;
                x1 = realSeconds;
                goto L_1F6BDFC;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F6BDFC;
            }
            return t1;
            L_1F6BDFC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6BE00 Offset: 0x1F6BE00
        public TimeSpan GetGameWorldTimespanFromSeconds(double seconds, double otherSeconds)
        {
            if ((*(0x3B0AEC3) & 1) != 0) {
                f8 = f1;
                f9 = f0;
                x1 = seconds;
                x19 = this;
                x2 = otherSeconds;
                x21 = &slot(typeof(System.Math));
                goto L_1F6BE40;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0AEC3) = 1;
            f8 = f1;
            f9 = f0;
            x21 = &slot(typeof(System.Math));
            L_1F6BE40:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1F6BE50;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1F6BE50:
        }

        // RVA: 0x1F6BE68 Offset: 0x1F6BE68
        public TimeSpan GetGameWorldTimespanFromSeconds(double readSeconds)
        {
            if ((*(0x3B0AEC4) & 1) != 0) {
                f8 = f0;
                x1 = readSeconds;
                x19 = this;
                x20 = &slot(typeof(System.TimeSpan));
                goto L_1F6BEA4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.TimeSpan));
            *(0x3B0AEC4) = 1;
            f8 = f0;
            x20 = &slot(typeof(System.TimeSpan));
            L_1F6BEA4:
            t1 = Pixelfactor.IP.Engine.DateAndTimeUtils.GetGameWorldSeconds(this, x1);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = t1;
                goto L_1F6BEC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = t1;
            L_1F6BEC4:
            return System.TimeSpan.FromSeconds(0); // tail call
        }

        // RVA: 0x1F6BEDC Offset: 0x1F6BEDC
        public double GetGameWorldSeconds(double realSeconds)
        {
            if (this.engine == 0) {
                x0 = this.engine;
                x1 = realSeconds;
                goto L_1F6BF14;
            }
            t1 = Pixelfactor.IP.Engine.EngineASX.get_GameSettings(this.engine);
            if (t1 == 0) {
                x0 = t1;
                goto L_1F6BF14;
            }
            return t1;
            L_1F6BF14:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6BF18 Offset: 0x1F6BF18
        public string GetShortTimespanDescriptionFromRealSeconds(double realSeconds)
        {
            if ((*(0x3B0AEC5) & 1) != 0) {
                f8 = f0;
                x1 = realSeconds;
                x19 = this;
                x20 = &slot(typeof(System.TimeSpan));
                goto L_1F6BF54;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.TimeSpan));
            *(0x3B0AEC5) = 1;
            f8 = f0;
            x20 = &slot(typeof(System.TimeSpan));
            L_1F6BF54:
            t1 = Pixelfactor.IP.Engine.DateAndTimeUtils.GetGameWorldSeconds(this, x1);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = t1;
                goto L_1F6BF74;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = t1;
            L_1F6BF74:
            t2 = System.TimeSpan.FromSeconds(0);
        }

        // RVA: 0x1F6BF94 Offset: 0x1F6BF94
        public string GetShortTimespanDescription(TimeSpan timeSpan)
        {
            local_10 = x20;
            local_18 = timeSpan;
            if ((*(0x3B0AEC6) & 1) != 0) {
                x0 = this;
                goto L_1F6C02C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT("{0:N0} hours" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0:N0} secs" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("1 day" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("1 hour" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0:N0} days" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("1 min" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("{0:N0} mins" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("1 sec" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("now" /* string literal */);
            *(0x3B0AEC6) = 1;
            L_1F6C02C:
            t1 = System.TimeSpan.get_TotalDays((sp + 0x18));
            if ((t1 == 0x7ff0000000000000 ? -0x80000000 : ((int)(t1))) < 1) {
                x19 = &slot(typeof(int));
                x20 = -0x80000000;
                goto L_1F6C070;
            }
            if ((t1 == 0x7ff0000000000000 ? -0x80000000 : ((int)(t1))) != 1) {
                x19 = &slot(typeof(int));
                x8 = (t1 == 0x7ff0000000000000 ? -0x80000000 : ((int)(t1)));
                goto L_1F6C0A8;
            }
            x8 = &slot("1 day" /* string literal */);
            goto L_1F6C154;
            L_1F6C070:
            t2 = System.TimeSpan.get_TotalHours((sp + 0x18));
            if ((t2 == 0x7ff0000000000000 ? x20 : ((int)(t2))) < 1) goto L_1F6C0B8;
            if ((t2 == 0x7ff0000000000000 ? x20 : ((int)(t2))) != 1) {
                x8 = (t2 == 0x7ff0000000000000 ? x20 : ((int)(t2)));
                goto L_1F6C0F4;
            }
            x8 = &slot("1 hour" /* string literal */);
            goto L_1F6C154;
            L_1F6C0A8:
            x0 = MEM64(x19);
            x19 = &slot("{0:N0} days" /* string literal */);
            goto L_1F6C168;
            L_1F6C0B8:
            t3 = System.TimeSpan.get_TotalMinutes((sp + 0x18));
            if ((t3 == 0x7ff0000000000000 ? -0x80000000 : ((int)(t3))) < 1) {
                x20 = -0x80000000;
                goto L_1F6C104;
            }
            if ((t3 == 0x7ff0000000000000 ? -0x80000000 : ((int)(t3))) != 1) {
                x8 = (t3 == 0x7ff0000000000000 ? -0x80000000 : ((int)(t3)));
                goto L_1F6C13C;
            }
            x8 = &slot("1 min" /* string literal */);
            goto L_1F6C154;
            L_1F6C0F4:
            x0 = MEM64(x19);
            x19 = &slot("{0:N0} hours" /* string literal */);
            goto L_1F6C168;
            L_1F6C104:
            t4 = System.TimeSpan.get_TotalSeconds((sp + 0x18));
            if ((t4 == 0x7ff0000000000000 ? x20 : ((int)(t4))) < 1) goto L_1F6C14C;
            if ((t4 == 0x7ff0000000000000 ? x20 : ((int)(t4))) != 1) {
                x8 = (t4 == 0x7ff0000000000000 ? x20 : ((int)(t4)));
                goto L_1F6C15C;
            }
            x8 = &slot("1 sec" /* string literal */);
            goto L_1F6C154;
            L_1F6C13C:
            x0 = MEM64(x19);
            x19 = &slot("{0:N0} mins" /* string literal */);
            goto L_1F6C168;
            L_1F6C14C:
            x8 = &slot("now" /* string literal */);
            L_1F6C154:
            x0 = MEM64(x8);
            goto L_1F6C188;
            L_1F6C15C:
            x0 = MEM64(x19);
            x19 = &slot("{0:N0} secs" /* string literal */);
            L_1F6C168:
            local_c = x8;
            il2cpp_helper_0xB0EA88(x0);
            t5 = System.String.Format(MEM64(x19), x0);
            x0 = t5;
            L_1F6C188:
            return x0;
        }

        // RVA: 0x1F6C198 Offset: 0x1F6C198
        public int GetGameWorldElapsedDays()
        {
            if ((*(0x3B0AEC7) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.TimeSpan));
                goto L_1F6C1D0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.TimeSpan));
            *(0x3B0AEC7) = 1;
            x20 = &slot(typeof(System.TimeSpan));
            L_1F6C1D0:
            local_8 = 0;
            t1 = Pixelfactor.IP.Engine.DateAndTimeUtils.get_GameWorldElapsedSeconds(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = t1;
                goto L_1F6C1F0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = t1;
            L_1F6C1F0:
            t2 = System.TimeSpan.FromSeconds(0);
            local_8 = t2;
            t3 = System.TimeSpan.get_TotalDays((sp + 8));
            return (t3 == 0x7ff0000000000000 ? -0x80000000 : ((int)(t3)));
        }

        // RVA: 0x1F6C234 Offset: 0x1F6C234
        public int GetGameWorldDay()
        {
            if ((*(0x3B0AEC8) & 1) != 0) {
                x19 = this;
                x20 = &slot(typeof(System.TimeSpan));
                goto L_1F6C26C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.TimeSpan));
            *(0x3B0AEC8) = 1;
            x20 = &slot(typeof(System.TimeSpan));
            L_1F6C26C:
            local_8 = 0;
            t1 = Pixelfactor.IP.Engine.DateAndTimeUtils.get_GameWorldElapsedSeconds(this);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = t1;
                goto L_1F6C28C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = t1;
            L_1F6C28C:
            t2 = System.TimeSpan.FromSeconds(0);
            local_8 = t2;
            t3 = System.TimeSpan.get_TotalDays((sp + 8));
            if (*(0x3B0729D) != 0) {
                f8 = t3;
                goto L_1F6C2CC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = t3;
            L_1F6C2CC:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = ((int)(f8));
                goto L_1F6C2E8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = ((int)(f8));
            L_1F6C2E8:
            return ((((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) > 1 ? (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) : (0 + 1));
        }

        // RVA: 0x1F6C31C Offset: 0x1F6C31C
        public int GetGameWorldDay(double realSecondsElapsed)
        {
            if ((*(0x3B0AEC9) & 1) != 0) {
                f8 = f0;
                x1 = realSecondsElapsed;
                x19 = this;
                x20 = &slot(typeof(System.TimeSpan));
                goto L_1F6C358;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.TimeSpan));
            *(0x3B0AEC9) = 1;
            f8 = f0;
            x20 = &slot(typeof(System.TimeSpan));
            L_1F6C358:
            local_8 = 0;
            t1 = Pixelfactor.IP.Engine.DateAndTimeUtils.GetGameWorldElapsedSeconds(this, x1);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                f8 = t1;
                goto L_1F6C37C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            f8 = t1;
            L_1F6C37C:
            t2 = System.TimeSpan.FromSeconds(0);
            local_8 = t2;
            t3 = System.TimeSpan.get_TotalDays((sp + 8));
            if (*(0x3B0729D) != 0) {
                f8 = t3;
                goto L_1F6C3BC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Math));
            *(0x3B0729D) = 1;
            f8 = t3;
            L_1F6C3BC:
            if (MEM32(typeof(System.Math) + 0xE0) != 0) {
                f8 = ((int)(f8));
                goto L_1F6C3D8;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Math));
            f8 = ((int)(f8));
            L_1F6C3D8:
            return ((((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) > 1 ? (((int)(f8)) == 0x7f800000 ? -0x80000000 : x9) : (0 + 1));
        }

        // RVA: 0x1F6C40C Offset: 0x1F6C40C
        public DateTime GetGameWorldDateTimeFromElapsedRealSeconds(double realSeconds, DateTime gameStartDate)
        {
            local_8 = realSeconds;
            Pixelfactor.IP.Engine.DateAndTimeUtils.GetGameWorldElapsedSeconds(this, realSeconds);
            t1 = System.DateTime.AddSeconds((sp + 8), 0);
            return t1;
        }

        // RVA: 0x1F6C42C Offset: 0x1F6C42C
        public DateTime GetGameWorldDateTime()
        {
            t1 = Pixelfactor.IP.Engine.DateAndTimeUtils.get_GameWorldElapsedSeconds(this);
            t2 = Pixelfactor.IP.Engine.DateAndTimeUtils.get_GameWorldStartDate(this);
            local_8 = t2;
            t3 = System.DateTime.AddSeconds((sp + 8), 0);
            return t3;
        }

        // RVA: 0x1F6C468 Offset: 0x1F6C468
        public DateTime GetGameWorldDateTime(double gameWorldElapsedSeconds)
        {
            t1 = Pixelfactor.IP.Engine.DateAndTimeUtils.get_GameWorldStartDate(this);
            local_8 = t1;
            t2 = System.DateTime.AddSeconds((sp + 8), 0);
            return t2;
        }

        // RVA: 0x1F6C4A0 Offset: 0x1F6C4A0
        public DateTime get_GameWorldStartDate()
        {
            if (this.engine == 0) {
                x0 = this;
                goto L_1F6C4C0;
            }
            if (MEM64(this.engine + 0x678) == 0) {
                x0 = MEM64(this.engine + 0x678);
                goto L_1F6C4C0;
            }
            return Pixelfactor.IP.Engine.WorldBase.GetScenarioStartDateTime(MEM64(this.engine + 0x678)); // tail call
            L_1F6C4C0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6C4C4 Offset: 0x1F6C4C4
        public string GetFormattedGameWorldDateAndAgeFromRealElapsedSeconds(double realElapsedSeconds)
        {
            if ((*(0x3B0AECA) & 1) != 0) {
                f8 = f0;
                x1 = realElapsedSeconds;
                x19 = this;
                x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F6C538;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string[]));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            IL2CPP_RUNTIME_CLASS_INIT("ago" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT(" " /* string literal */);
            *(0x3B0AECA) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F6C538:
            local_8 = 0;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1F6C54C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1F6C54C:
            if (*(0x3B067FB) != 0) goto L_1F6C56C;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F6C56C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1F6C580;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1F6C580:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F6C774;
            t1 = Pixelfactor.IP.Engine.DateAndTimeUtils.GetGameWorldTimespanFromSeconds(this, x1);
            local_8 = t1;
            t2 = Pixelfactor.IP.Engine.DateAndTimeUtils.GetShortTimespanDescription(t1, t1);
            t3 = Pixelfactor.IP.Engine.DateAndTimeUtils.GetFormattedEngineTimeStampFromRealElapsedSeconds(this, x1);
            il2cpp_helper_0xB0E9F0(typeof(string[]));
            if (x0 == 0) goto L_1F6C774;
            if (t3 == 0) {
                x19 = x0;
                x20 = t2;
                x21 = t3;
                goto L_1F6C5F4;
            }
            il2cpp_helper_0xB0EA84(t3);
            if (x0 == 0) goto L_1F6C768;
            x19 = x0;
            x20 = t2;
            x21 = t3;
            L_1F6C5F4:
            if (MEM32(x19 + 0x18) == 0) goto L_1F6C764;
            MEM64(x19 + 0x20) = x21;
            IL2CPP_WRITE_BARRIER((x19 + 0x20), x21);
            if (" " /* string literal */ == 0) {
                x1 = " " /* string literal */;
                x22 = &slot(" " /* string literal */);
                goto L_1F6C640;
            }
            il2cpp_helper_0xB0EA84(" " /* string literal */);
            if (x0 == 0) goto L_1F6C768;
            x1 = " " /* string literal */;
            x22 = &slot(" " /* string literal */);
            x8 = " " /* string literal */;
            goto L_1F6C644;
            L_1F6C640:
            x8 = 0;
            L_1F6C644:
            if (MEM32(x19 + 0x18) <= 1) goto L_1F6C764;
            MEM64(x19 + 0x28) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x28), x1);
            if (x20 == 0) goto L_1F6C674;
            il2cpp_helper_0xB0EA84(x20);
            if (x0 == 0) goto L_1F6C768;
            L_1F6C674:
            if (MEM32(x19 + 0x18) <= 2) goto L_1F6C764;
            MEM64(x19 + 0x30) = x20;
            IL2CPP_WRITE_BARRIER((x19 + 0x30), x20);
            if (MEM64(x22) == 0) {
                x1 = MEM64(x22);
                goto L_1F6C6BC;
            }
            il2cpp_helper_0xB0EA84(MEM64(x22));
            if (x0 == 0) goto L_1F6C768;
            x1 = MEM64(x22);
            x8 = MEM64(x22);
            goto L_1F6C6C0;
            L_1F6C6BC:
            x8 = 0;
            L_1F6C6C0:
            if (MEM32(x19 + 0x18) <= 3) goto L_1F6C764;
            MEM64(x19 + 0x38) = x8;
            IL2CPP_WRITE_BARRIER((x19 + 0x38), x1);
            t4 = System.TimeSpan.get_TotalSeconds((sp + 8));
            if (t4 <= 0) goto L_1F6C6F8;
            x8 = &slot("ago" /* string literal */);
            goto L_1F6C708;
            L_1F6C6F8:
            x8 = MEM64(typeof(string) + 0xB8);
            L_1F6C708:
            if (MEM64(x8) == 0) {
                x20 = MEM64(x8);
                goto L_1F6C724;
            }
            il2cpp_helper_0xB0EA84(MEM64(x8));
            if (x0 == 0) goto L_1F6C768;
            x20 = MEM64(x8);
            L_1F6C724:
            if (MEM32(x19 + 0x18) <= 4) goto L_1F6C764;
            MEM64(x19 + 0x40) = x20;
            IL2CPP_WRITE_BARRIER((x19 + 0x40), x20);
            t5 = System.String.Concat(x19);
            return t5;
            L_1F6C764:
            il2cpp_helper_0xB0EBC8(x0);
            L_1F6C768:
            il2cpp_helper_0xB0EBE4(x0);
            il2cpp_helper_0xB0EA70(x0);
            L_1F6C774:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6C7C8 Offset: 0x1F6C7C8
        public string get_FormattedGameWorldDate()
        {
            t1 = Pixelfactor.IP.Engine.DateAndTimeUtils.GetGameWorldDateTime(this);
            local_8 = t1;
            t2 = System.DateTime.ToString((sp + 8), this.DateFormat);
            return t2;
        }

        // RVA: 0x1F6C7F8 Offset: 0x1F6C7F8
        public void GetFormattedGameWorldDateNonAlloc(StringBuilder stringBuilder)
        {
            if ((*(0x3B0AECB) & 1) != 0) {
                x1 = stringBuilder;
                x19 = stringBuilder;
                x20 = this;
                x21 = &slot(typeof(System.DateTime));
                goto L_1F6C834;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.DateTime));
            *(0x3B0AECB) = 1;
            x21 = &slot(typeof(System.DateTime));
            L_1F6C834:
            t1 = Pixelfactor.IP.Engine.DateAndTimeUtils.GetGameWorldDateTime(this);
            local_8 = t1;
            il2cpp_helper_0xB0EA88(MEM64(x21));
            if (stringBuilder == 0) goto L_1F6C87C;
            System.Text.StringBuilder.AppendFormat(stringBuilder, this.DateFormatWithArg, x0);
            return;
            L_1F6C87C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6C880 Offset: 0x1F6C880
        public void GetFormattedGameWorldDateAndDayNonAlloc(StringBuilder stringBuilder)
        {
            if ((*(0x3B0AECC) & 1) != 0) {
                x1 = stringBuilder;
                x19 = stringBuilder;
                x20 = this;
                x21 = &slot(typeof(System.DateTime));
                goto L_1F6C8E4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.DateTime));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(int));
            IL2CPP_RUNTIME_CLASS_INIT(" (Day {0})" /* string literal */);
            *(0x3B0AECC) = 1;
            x21 = &slot(typeof(System.DateTime));
            L_1F6C8E4:
            t1 = Pixelfactor.IP.Engine.DateAndTimeUtils.GetGameWorldDateTime(this);
            local_18 = t1;
            il2cpp_helper_0xB0EA88(MEM64(x21));
            if (stringBuilder == 0) goto L_1F6C9CC;
            System.Text.StringBuilder.AppendFormat(stringBuilder, this.DateFormatWithArg, x0);
            if (MEM32(typeof(Pixelfactor.IP.Engine.EngineASX) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
                goto L_1F6C934;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(Pixelfactor.IP.Engine.EngineASX));
            x21 = &slot(typeof(Pixelfactor.IP.Engine.EngineASX));
            L_1F6C934:
            if (*(0x3B067FB) != 0) goto L_1F6C954;
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.Engine.EngineASX));
            *(0x3B067FB) = 1;
            L_1F6C954:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1F6C968;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1F6C968:
            if (MEM64(MEM64(x0 + 0xB8) + 0x10) == 0) goto L_1F6C9CC;
            if (MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718) == 0) {
                x0 = MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718);
                goto L_1F6C9CC;
            }
            t2 = Pixelfactor.IP.Engine.DateAndTimeUtils.GetGameWorldDay(MEM64(MEM64(MEM64(x0 + 0xB8) + 0x10) + 0x718));
            local_c = t2;
            il2cpp_helper_0xB0EA88(typeof(int));
            System.Text.StringBuilder.AppendFormat(stringBuilder, " (Day {0})" /* string literal */, x0);
            return;
            L_1F6C9CC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1F6C778 Offset: 0x1F6C778
        public string GetFormattedEngineTimeStampFromRealElapsedSeconds(double realElapsedSeconds)
        {
            t1 = Pixelfactor.IP.Engine.DateAndTimeUtils.GetGameWorldSeconds(this, realElapsedSeconds);
            t2 = Pixelfactor.IP.Engine.DateAndTimeUtils.get_GameWorldStartDate(this);
            local_8 = t2;
            t3 = System.DateTime.AddSeconds((sp + 8), 0);
            local_8 = t3;
            t4 = System.DateTime.ToString((sp + 8), this.DateFormat);
            return t4;
        }
    }
}
