// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Pixelfactor.IP.dll
// Namespace: Pixelfactor.IP.ZFrame
// TypeDefIndex: 67
// ============================================================================
namespace Pixelfactor.IP.ZFrame
{
    public static class ZPlayerPrefs
    {
        // ---- Fields ----
        public static bool useSecure; // 0x0
        private const int Iterations = 555;
        private static string strPassword; // 0x8
        private static string strSalt; // 0x10
        private static bool hasSetPassword; // 0x18

        // ---- Methods ----

        // RVA: 0x1D73F1C Offset: 0x1D73F1C
        public static void DeleteAll()
        {
            UnityEngine.PlayerPrefs.DeleteAll(); // tail call
            return;
        }

        // RVA: 0x1D73F24 Offset: 0x1D73F24
        public static void DeleteKey(string key)
        {
            UnityEngine.PlayerPrefs.DeleteKey(key); // tail call
            return;
        }

        // RVA: 0x1D73F2C Offset: 0x1D73F2C
        public static float GetFloat(string key)
        {
            if ((*(0x3B09D30) & 1) != 0) {
                x19 = key;
                x21 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
                goto L_1D73F60;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            *(0x3B09D30) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            L_1D73F60:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1D73F70;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1D73F70:
        }

        // RVA: 0x1D73F88 Offset: 0x1D73F88
        public static float GetFloat(string key, float defaultValue, bool isDecrypt = True)
        {
            if ((*(0x3B09D31) & 1) != 0) {
                f8 = f0;
                x1 = defaultValue;
                x19 = key;
                x2 = isDecrypt;
                x20 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
                goto L_1D73FC4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            *(0x3B09D31) = 1;
            f8 = f0;
            x20 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            L_1D73FC4:
            local_c = f8;
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1D73FD8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1D73FD8:
            t1 = Pixelfactor.IP.ZFrame.ZPlayerPrefs.GetString(key);
            t2 = System.Single.TryParse(t1, (sp + 12));
            return t2;
        }

        // RVA: 0x1D740A0 Offset: 0x1D740A0
        public static int GetInt(string key)
        {
            if ((*(0x3B09D32) & 1) != 0) {
                x19 = key;
                x21 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
                goto L_1D740D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            *(0x3B09D32) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            L_1D740D4:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1D740E4;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1D740E4:
        }

        // RVA: 0x1D740FC Offset: 0x1D740FC
        public static int GetInt(string key, int defaultValue, bool isDecrypt = True)
        {
            if ((*(0x3B09D33) & 1) != 0) {
                x1 = defaultValue;
                x19 = defaultValue;
                x2 = isDecrypt;
                x20 = key;
                x21 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
                goto L_1D74138;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            *(0x3B09D33) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            L_1D74138:
            local_c = defaultValue;
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1D7414C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1D7414C:
            t1 = Pixelfactor.IP.ZFrame.ZPlayerPrefs.GetString(key);
            t2 = System.Int32.TryParse(t1, (sp + 12));
            return ((t2 & 1) != 0 ? defaultValue : defaultValue);
        }

        // RVA: 0x1D74008 Offset: 0x1D74008
        public static string GetString(string key)
        {
            if ((*(0x3B09D34) & 1) != 0) {
                x19 = key;
                x20 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
                goto L_1D7403C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            *(0x3B09D34) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            L_1D7403C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) goto L_1D7404C;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1D7404C:
            t1 = Pixelfactor.IP.ZFrame.ZPlayerPrefs.GetRowString(key);
            t2 = System.String.IsNullOrEmpty(t1);
            if ((t2 & 1) == 0) {
                x19 = t1;
                goto L_1D74074;
            }
            return t1;
            L_1D74074:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1D74088;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x0 = MEM64(x20);
            L_1D74088:
            return Pixelfactor.IP.ZFrame.ZPlayerPrefs.Decrypt(x19, MEM64(MEM64(x0 + 0xB8) + 0x8)); // tail call
        }

        // RVA: 0x1D7417C Offset: 0x1D7417C
        public static string GetRowString(string key)
        {
            if ((*(0x3B09D35) & 1) != 0) {
                x19 = key;
                x20 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
                goto L_1D741B0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            *(0x3B09D35) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            L_1D741B0:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1D741C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1D741C0:
            Pixelfactor.IP.ZFrame.ZPlayerPrefs.CheckPasswordSet();
            Pixelfactor.IP.ZFrame.ZPlayerPrefs.Encrypt(key, MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8));
            return UnityEngine.PlayerPrefs.GetString(x0); // tail call
        }

        // RVA: 0x1D74FB4 Offset: 0x1D74FB4
        public static string GetString(string key, string defaultValue)
        {
            if ((*(0x3B09D36) & 1) != 0) {
                x1 = defaultValue;
                x19 = defaultValue;
                x20 = key;
                x21 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
                goto L_1D74FF0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            *(0x3B09D36) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            L_1D74FF0:
            if (MEM32(MEM64(x21) + 0xE0) != 0) goto L_1D75000;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1D75000:
            Pixelfactor.IP.ZFrame.ZPlayerPrefs.GetRowString(key, defaultValue);
            return Pixelfactor.IP.ZFrame.ZPlayerPrefs.Decrypt(x0, MEM64(MEM64(MEM64(x21) + 0xB8) + 0x8)); // tail call
        }

        // RVA: 0x1D75028 Offset: 0x1D75028
        public static string GetRowString(string key, string defaultValue)
        {
            if ((*(0x3B09D37) & 1) != 0) {
                x1 = defaultValue;
                x19 = defaultValue;
                x20 = key;
                x21 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
                goto L_1D75064;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            *(0x3B09D37) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            L_1D75064:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1D75074;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1D75074:
            Pixelfactor.IP.ZFrame.ZPlayerPrefs.CheckPasswordSet();
            t1 = Pixelfactor.IP.ZFrame.ZPlayerPrefs.Encrypt(key, MEM64(MEM64(MEM64(x21) + 0xB8) + 0x8));
            t2 = Pixelfactor.IP.ZFrame.ZPlayerPrefs.Encrypt(defaultValue, MEM64(MEM64(MEM64(x21) + 0xB8) + 0x8));
            return UnityEngine.PlayerPrefs.GetString(t1, t2); // tail call
        }

        // RVA: 0x1D750C0 Offset: 0x1D750C0
        public static bool HasKey(string key)
        {
            if ((*(0x3B09D38) & 1) != 0) {
                x19 = key;
                x20 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
                goto L_1D750F4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            *(0x3B09D38) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            L_1D750F4:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1D75104;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1D75104:
            Pixelfactor.IP.ZFrame.ZPlayerPrefs.CheckPasswordSet();
            Pixelfactor.IP.ZFrame.ZPlayerPrefs.Encrypt(key, MEM64(MEM64(MEM64(x20) + 0xB8) + 0x8));
            return UnityEngine.PlayerPrefs.HasKey(x0); // tail call
        }

        // RVA: 0x1D7512C Offset: 0x1D7512C
        public static void Save()
        {
            if ((*(0x3B09D39) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
                goto L_1D7515C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            *(0x3B09D39) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            L_1D7515C:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = MEM64(x20);
                goto L_1D7516C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            L_1D7516C:
            Pixelfactor.IP.ZFrame.ZPlayerPrefs.CheckPasswordSet();
            UnityEngine.PlayerPrefs.Save(); // tail call
            return;
        }

        // RVA: 0x1D75180 Offset: 0x1D75180
        public static void SetFloat(string key, float value)
        {
            if ((*(0x3B09D3A) & 1) != 0) {
                f8 = f0;
                x1 = value;
                x19 = key;
                x20 = &slot(typeof(System.Convert));
                goto L_1D751C8;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Convert));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            *(0x3B09D3A) = 1;
            f8 = f0;
            x20 = &slot(typeof(System.Convert));
            L_1D751C8:
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
                goto L_1D751E0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            L_1D751E0:
            t1 = System.Convert.ToString(0);
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x20 = t1;
                goto L_1D75204;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x20 = t1;
            L_1D75204:
        }

        // RVA: 0x1D752B4 Offset: 0x1D752B4
        public static void SetInt(string key, int value)
        {
            if ((*(0x3B09D3B) & 1) != 0) {
                x1 = value;
                x19 = key;
                x20 = value;
                x21 = &slot(typeof(System.Convert));
                goto L_1D752FC;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Convert));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            *(0x3B09D3B) = 1;
            x21 = &slot(typeof(System.Convert));
            L_1D752FC:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x21 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
                goto L_1D75314;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x21 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            L_1D75314:
            t1 = System.Convert.ToString(value);
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x20 = t1;
                goto L_1D75338;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x20 = t1;
            L_1D75338:
            Pixelfactor.IP.ZFrame.ZPlayerPrefs.SetString(key, x20); // tail call
            return;
        }

        // RVA: 0x1D7521C Offset: 0x1D7521C
        public static void SetString(string key, string value)
        {
            if ((*(0x3B09D3C) & 1) != 0) {
                x1 = value;
                x19 = value;
                x20 = key;
                x21 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
                goto L_1D75258;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            *(0x3B09D3C) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            L_1D75258:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1D75268;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            L_1D75268:
            Pixelfactor.IP.ZFrame.ZPlayerPrefs.CheckPasswordSet();
            t1 = Pixelfactor.IP.ZFrame.ZPlayerPrefs.Encrypt(key, MEM64(MEM64(MEM64(x21) + 0xB8) + 0x8));
            t2 = Pixelfactor.IP.ZFrame.ZPlayerPrefs.Encrypt(value, MEM64(MEM64(MEM64(x21) + 0xB8) + 0x8));
            UnityEngine.PlayerPrefs.SetString(t1, t2); // tail call
            return;
        }

        // RVA: 0x1D75350 Offset: 0x1D75350
        public static void Initialize(string newPassword, string newSalt)
        {
            if ((*(0x3B09D3D) & 1) != 0) {
                x1 = newSalt;
                x19 = newSalt;
                x20 = newPassword;
                x21 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
                goto L_1D7538C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            *(0x3B09D3D) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            L_1D7538C:
            if (MEM32(MEM64(x21) + 0xE0) != 0) {
                x0 = MEM64(x21);
                goto L_1D753A0;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x21));
            x0 = MEM64(x21);
            L_1D753A0:
            MEM64(MEM64(x0 + 0xB8) + 0x8) = newPassword;
            IL2CPP_WRITE_BARRIER((MEM64(x0 + 0xB8) + 0x8), newPassword);
            MEM64(MEM64(MEM64(x21) + 0xB8) + 0x10) = newSalt;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x21) + 0xB8) + 0x10), newSalt);
            MEM8(MEM64(MEM64(x21) + 0xB8) + 0x18) = 1;
            return;
        }

        // RVA: 0x1D748D8 Offset: 0x1D748D8
        private static void CheckPasswordSet()
        {
            if ((*(0x3B09D3E) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
                goto L_1D74920;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(UnityEngine.Debug));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            IL2CPP_RUNTIME_CLASS_INIT("Set Your Own Password & Salt!!!" /* string literal */);
            *(0x3B09D3E) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            L_1D74920:
            if (MEM32(MEM64(x19) + 0xE0) != 0) {
                x0 = MEM64(x19);
                goto L_1D74934;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x19));
            x0 = MEM64(x19);
            L_1D74934:
            if (MEM8(MEM64(x0 + 0xB8) + 0x18) == 0) goto L_1D7494C;
            return;
            L_1D7494C:
            if (MEM32(typeof(UnityEngine.Debug) + 0xE0) != 0) {
                x19 = &slot("Set Your Own Password & Salt!!!" /* string literal */);
                goto L_1D7496C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(UnityEngine.Debug));
            x19 = &slot("Set Your Own Password & Salt!!!" /* string literal */);
            L_1D7496C:
            UnityEngine.Debug.LogWarning(MEM64(x19)); // tail call
            return;
        }

        // RVA: 0x1D753E4 Offset: 0x1D753E4
        private static byte[] GetIV()
        {
            if ((*(0x3B09D3F) & 1) != 0) {
                x20 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
                goto L_1D75414;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            *(0x3B09D3F) = 1;
            x20 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            L_1D75414:
            t1 = System.Text.Encoding.get_UTF8();
            if (MEM32(MEM64(x20) + 0xE0) != 0) {
                x0 = t1;
                x19 = t1;
                goto L_1D75434;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x20));
            x19 = t1;
            L_1D75434:
            if (x19 == 0) goto L_1D75460;
            goto MEM64(MEM64(x19) + 0x248); // indirect jump / switch
            L_1D75460:
            IL2CPP_THROW_NULL_REFERENCE(x0);
        }

        // RVA: 0x1D74980 Offset: 0x1D74980
        private static string Encrypt(string strPlain, string password)
        {
            if ((*(0x3B09D40) & 1) != 0) {
                x1 = password;
                x19 = strPlain;
                x20 = password;
                x24 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
                goto L_1D74A0C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Convert));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Security.Cryptography.CryptoStream));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Security.Cryptography.DESCryptoServiceProvider));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.MemoryStream));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Security.Cryptography.Rfc2898DeriveBytes));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            *(0x3B09D40) = 1;
            x24 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            L_1D74A0C:
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                goto L_1D74A20;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x0 = MEM64(x24);
            L_1D74A20:
            if (MEM8(MEM64(x0 + 0xB8)) == 0) goto L_1D74D48;
            il2cpp_helper_0xB0EBB0(typeof(System.Security.Cryptography.DESCryptoServiceProvider));
            if (x0 == 0) {
                x21 = x0;
                goto L_1D74D68;
            }
            System.Security.Cryptography.DESCryptoServiceProvider.ctor(x0);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                x21 = x0;
                goto L_1D74A60;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = x0;
            L_1D74A60:
            t1 = Pixelfactor.IP.ZFrame.ZPlayerPrefs.GetIV();
            il2cpp_helper_0xB0EBB0(typeof(System.Security.Cryptography.Rfc2898DeriveBytes));
            if (x0 == 0) {
                x22 = x0;
                goto L_1D74D6C;
            }
            System.Security.Cryptography.Rfc2898DeriveBytes.ctor(x0, password, t1, 0x22b);
            t2 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x188))(x0, 8, MEM64(MEM64(x0) + 0x190), x3, x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(System.IO.MemoryStream));
            if (x0 == 0) {
                x20 = x0;
                x22 = t2;
                goto L_1D74D70;
            }
            System.IO.MemoryStream.ctor(x0);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                x20 = x0;
                x22 = t2;
                x26 = &slot(typeof(System.IDisposable));
                goto L_1D74AEC;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x20 = x0;
            x22 = t2;
            x26 = &slot(typeof(System.IDisposable));
            L_1D74AEC:
            t3 = Pixelfactor.IP.ZFrame.ZPlayerPrefs.GetIV();
            t4 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x288))(x21, x22, t3, MEM64(MEM64(x21) + 0x290), x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(System.Security.Cryptography.CryptoStream));
            if (x0 == 0) {
                x21 = x0;
                x22 = t4;
                goto L_1D74D74;
            }
            System.Security.Cryptography.CryptoStream.ctor(x0, x20, t4, 1);
            if (MEM32(MEM64(x24) + 0xE0) != 0) {
                x0 = MEM64(x24);
                x21 = x0;
                goto L_1D74B50;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x24));
            x21 = x0;
            L_1D74B50:
            t5 = Pixelfactor.IP.ZFrame.ZPlayerPrefs.GetIV();
            t6 = Pixelfactor.IP.ZFrame.ZPlayerPrefs.GetIV();
            if (t6 == 0) {
                x0 = t6;
                x22 = t5;
                goto L_1D74D78;
            }
            t7 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x358))(x20, t5, 0, MEM32(t6 + 0x18), MEM64(MEM64(x20) + 0x360), x5, x6, x7);
            t8 = System.Text.Encoding.get_UTF8();
            if (t8 == 0) {
                x0 = t8;
                x22 = t5;
                goto L_1D74D84;
            }
            t9 = INDIRECT_CALL(MEM64(MEM64(t8) + 0x248))(t8, strPlain, MEM64(MEM64(t8) + 0x250), x3, x4, x5, x6, x7);
            if (t9 == 0) {
                x0 = t9;
                x1 = t9;
                x22 = t5;
                goto L_1D74D88;
            }
            t10 = INDIRECT_CALL(MEM64(MEM64(x21) + 0x358))(x21, t9, 0, MEM32(t9 + 0x18), MEM64(MEM64(x21) + 0x360), x5, x6, x7);
            System.Security.Cryptography.CryptoStream.FlushFinalBlock(x21);
            t11 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x3B8))(x20, MEM64(MEM64(x20) + 0x3C0), x2, x3, x4, x5, x6, x7);
            if (MEM32(typeof(System.Convert) + 0xE0) != 0) {
                x22 = t11;
                goto L_1D74C00;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Convert));
            x22 = t11;
            L_1D74C00:
            t12 = System.Convert.ToBase64String(x22);
            x0 = t12;
            x22 = 0;
            x23 = 3;
            x24 = t12;
            L_1D74C18:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_1D74C48;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1D74C30:
            if (MEM64(x10 - 0x8) == x1) goto L_1D74C58;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D74C30;
            }
            L_1D74C48:
            il2cpp_helper_0xB00148(x21);
            goto L_1D74C64;
            L_1D74C58:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D74C64:
            t13 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x22 != 0) goto L_1D74D8C;
            if (x23 != 0) {
                x0 = t13;
                x21 = 0;
                goto L_1D74C84;
            }
            x0 = t13;
            x21 = 0;
            L_1D74C7C:
            x22 = x21;
            x23 = 0;
            L_1D74C84:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_1D74CB4;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1D74C9C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D74CC4;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D74C9C;
            }
            L_1D74CB4:
            il2cpp_helper_0xB00148(x20);
            goto L_1D74CD0;
            L_1D74CC4:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D74CD0:
            t14 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x22 != 0) goto L_1D74D7C;
            if (x23 != 0) goto L_1D74D4C;
            il2cpp_helper_0xB0E95C("Encrypt Exception: " /* string literal */);
            L_1D74CF0:
            il2cpp_helper_0xB0E95C("Encrypt Exception: " /* string literal */);
            t15 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x168))(x20, MEM64(MEM64(x20) + 0x170), x2, x3, x4, x5, x6, x7);
            x1 = t15;
            x21 = x0;
            L_1D74D14:
            t16 = System.String.Concat(x21, x1);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = t16;
                goto L_1D74D3C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x20 = t16;
            L_1D74D3C:
            UnityEngine.Debug.LogWarning(x20);
            L_1D74D48:
            x24 = strPlain;
            L_1D74D4C:
            return strPlain;
            L_1D74D68:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D74D6C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D74D70:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D74D74:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D74D78:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D74D7C:
            il2cpp_helper_0xAF5570(x22);
            L_1D74D84:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D74D88:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D74D8C:
            il2cpp_helper_0xAF5570(x22);
            goto L_1D74DE0;
            L_1D74DE0:
            if (x1 != 1) {
                x23 = x1;
                x25 = x0;
                goto L_1D74E0C;
            }
            t17 = __cxa_begin_catch(x0);
            t18 = __cxa_end_catch(t17);
            x0 = t18;
            x22 = MEM64(t17);
            x23 = 0;
            x24 = 0;
            goto L_1D74C18;
            L_1D74E0C:
            x22 = 0;
            L_1D74E10:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_1D74E40;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1D74E28:
            if (MEM64(x10 - 0x8) == x1) goto L_1D74E50;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D74E28;
            }
            L_1D74E40:
            il2cpp_helper_0xB00148(x21);
            goto L_1D74E5C;
            L_1D74E50:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D74E5C:
            t19 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x22 == 0) {
                x0 = t19;
                goto L_1D74E88;
            }
            il2cpp_helper_0xAF5570(x22);
            x23 = x1;
            x25 = x0;
            goto L_1D74E10;
            L_1D74E88:
            if (x23 != 1) goto L_1D74EA8;
            t20 = __cxa_begin_catch(x25);
            t21 = __cxa_end_catch(t20);
            x0 = t21;
            x21 = MEM64(t20);
            x24 = 0;
            goto L_1D74C7C;
            L_1D74EA8:
            x21 = 0;
            L_1D74EAC:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_1D74EDC;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1D74EC4:
            if (MEM64(x10 - 0x8) == x1) goto L_1D74EEC;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D74EC4;
            }
            L_1D74EDC:
            il2cpp_helper_0xB00148(x20);
            goto L_1D74EF8;
            L_1D74EEC:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D74EF8:
            t22 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x21 == 0) goto L_1D74F2C;
            il2cpp_helper_0xAF5570(x21);
            x23 = x1;
            x25 = x0;
            goto L_1D74EAC;
            L_1D74F2C:
            if (x23 != 1) goto L_1D74FA8;
            t23 = __cxa_begin_catch(x25);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x20 = t23;
                goto L_1D74F80;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C("Encrypt Exception: " /* string literal */);
            if (MEM64(t23) != 0) {
                x20 = MEM64(t23);
                goto L_1D74CF0;
            }
            x1 = 0;
            x21 = x0;
            goto L_1D74D14;
            L_1D74F80:
            t24 = __cxa_allocate_exception(8);
            MEM64(t24) = MEM64(x20);
            t25 = __cxa_throw(t24);
            __cxa_end_catch(t25);
            x25 = t25;
            L_1D74FA8:
            t26 = _Unwind_Resume(x25);
            il2cpp_helper_0x8B290C(t26);
        }

        // RVA: 0x1D741E8 Offset: 0x1D741E8
        private static string Decrypt(string strEncript, string password)
        {
            if ((*(0x3B09D41) & 1) != 0) {
                x1 = password;
                x19 = strEncript;
                x21 = password;
                x23 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
                goto L_1D74280;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Convert));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Security.Cryptography.CryptoStream));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Security.Cryptography.DESCryptoServiceProvider));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IDisposable));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.MemoryStream));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Security.Cryptography.Rfc2898DeriveBytes));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.IO.StreamReader));
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            *(0x3B09D41) = 1;
            x23 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            L_1D74280:
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                goto L_1D74294;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x0 = MEM64(x23);
            L_1D74294:
            if (MEM8(MEM64(x0 + 0xB8)) == 0) goto L_1D745D0;
            if (MEM32(typeof(System.Convert) + 0xE0) != 0) goto L_1D742B8;
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(typeof(System.Convert));
            L_1D742B8:
            t1 = System.Convert.FromBase64String(strEncript);
            il2cpp_helper_0xB0EBB0(typeof(System.IO.MemoryStream));
            if (x0 == 0) {
                x20 = x0;
                goto L_1D745F0;
            }
            System.IO.MemoryStream.ctor(x0, t1);
            il2cpp_helper_0xB0EBB0(typeof(System.Security.Cryptography.DESCryptoServiceProvider));
            if (x0 == 0) {
                x20 = x0;
                x26 = &slot(typeof(System.IDisposable));
                goto L_1D745F4;
            }
            System.Security.Cryptography.DESCryptoServiceProvider.ctor(x0);
            if (MEM32(MEM64(x23) + 0xE0) != 0) {
                x0 = MEM64(x23);
                x20 = x0;
                x22 = x0;
                x26 = &slot(typeof(System.IDisposable));
                goto L_1D7432C;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(MEM64(x23));
            x20 = x0;
            x22 = x0;
            x26 = &slot(typeof(System.IDisposable));
            L_1D7432C:
            t2 = Pixelfactor.IP.ZFrame.ZPlayerPrefs.GetIV();
            if (t2 == 0) {
                x0 = t2;
                x23 = t2;
                goto L_1D745F8;
            }
            t3 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x328))(x20, t2, 0, MEM32(t2 + 0x18), MEM64(MEM64(x20) + 0x330), x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(System.Security.Cryptography.Rfc2898DeriveBytes));
            if (x0 == 0) {
                x23 = t2;
                goto L_1D745FC;
            }
            System.Security.Cryptography.Rfc2898DeriveBytes.ctor(x0, password, t2, 0x22b);
            t4 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x188))(x0, 8, MEM64(MEM64(x0) + 0x190), x3, x4, x5, x6, x7);
            t5 = INDIRECT_CALL(MEM64(MEM64(x22) + 0x2A8))(x22, t4, t2, MEM64(MEM64(x22) + 0x2B0), x4, x5, x6, x7);
            il2cpp_helper_0xB0EBB0(typeof(System.Security.Cryptography.CryptoStream));
            if (x0 == 0) {
                x23 = t2;
                goto L_1D74608;
            }
            System.Security.Cryptography.CryptoStream.ctor(x0, x20, t5, 0);
            il2cpp_helper_0xB0EBB0(typeof(System.IO.StreamReader));
            if (x0 == 0) {
                x23 = t2;
                goto L_1D7460C;
            }
            System.IO.StreamReader.ctor(x0, x0);
            t6 = INDIRECT_CALL(MEM64(MEM64(x0) + 0x208))(x0, MEM64(MEM64(x0) + 0x210), x2, x3, x4, x5, x6, x7);
            if (MEM16(MEM64(x0) + 0x12A) == 0) {
                x1 = MEM64(x26);
                x21 = x0;
                x22 = t6;
                x23 = 0;
                x24 = 3;
                x25 = x0;
                goto L_1D74464;
            }
            x0 = t6;
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x0) + 0xB0) + 8);
            x21 = x0;
            x22 = t6;
            x23 = 0;
            x24 = 3;
            x25 = x0;
            x8 = MEM64(x0);
            x9 = MEM16(MEM64(x0) + 0x12A);
            L_1D7444C:
            if (MEM64(x10 - 0x8) == x1) goto L_1D74474;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D7444C;
            }
            L_1D74464:
            il2cpp_helper_0xB00148(x25);
            goto L_1D74480;
            L_1D74474:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D74480:
            t7 = INDIRECT_CALL(MEM64(x0))(x25, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x23 != 0) goto L_1D74618;
            if (x24 != 0) {
                x0 = t7;
                goto L_1D744A0;
            }
            x0 = t7;
            x23 = 0;
            x24 = 0;
            L_1D744A0:
            if (MEM16(MEM64(x21) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_1D744D0;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x21) + 0xB0) + 8);
            x8 = MEM64(x21);
            x9 = MEM16(MEM64(x21) + 0x12A);
            L_1D744B8:
            if (MEM64(x10 - 0x8) == x1) goto L_1D744E0;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D744B8;
            }
            L_1D744D0:
            il2cpp_helper_0xB00148(x21);
            goto L_1D744EC;
            L_1D744E0:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D744EC:
            t8 = INDIRECT_CALL(MEM64(x0))(x21, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x23 != 0) goto L_1D74610;
            if (x24 != 0) {
                x0 = t8;
                goto L_1D7450C;
            }
            x0 = t8;
            x21 = 0;
            L_1D74504:
            x23 = x21;
            x24 = 0;
            L_1D7450C:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_1D7453C;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1D74524:
            if (MEM64(x10 - 0x8) == x1) goto L_1D7454C;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D74524;
            }
            L_1D7453C:
            il2cpp_helper_0xB00148(x20);
            goto L_1D74558;
            L_1D7454C:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D74558:
            t9 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x23 != 0) goto L_1D74600;
            if (x24 != 0) goto L_1D745D4;
            il2cpp_helper_0xB0E95C("Decrypt Exception: " /* string literal */);
            L_1D74578:
            il2cpp_helper_0xB0E95C("Decrypt Exception: " /* string literal */);
            t10 = INDIRECT_CALL(MEM64(MEM64(x20) + 0x168))(x20, MEM64(MEM64(x20) + 0x170), x2, x3, x4, x5, x6, x7);
            x1 = t10;
            x21 = x0;
            L_1D7459C:
            t11 = System.String.Concat(x21, x1);
            il2cpp_helper_0xB0E95C(typeof(UnityEngine.Debug));
            if (MEM32(x0 + 0xE0) != 0) {
                x20 = t11;
                goto L_1D745C4;
            }
            IL2CPP_RUNTIME_CLASS_INIT_SLOW(x0);
            x20 = t11;
            L_1D745C4:
            UnityEngine.Debug.LogWarning(x20);
            L_1D745D0:
            x22 = strEncript;
            L_1D745D4:
            return strEncript;
            L_1D745F0:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D745F4:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D745F8:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D745FC:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D74600:
            il2cpp_helper_0xAF5570(x23);
            L_1D74608:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D7460C:
            IL2CPP_THROW_NULL_REFERENCE(x0);
            L_1D74610:
            il2cpp_helper_0xAF5570(x23);
            L_1D74618:
            il2cpp_helper_0xAF5570(x23);
            goto L_1D747B4;
            L_1D747B4:
            if (x1 != 1) {
                x23 = x0;
                x24 = x1;
                goto L_1D747DC;
            }
            t12 = __cxa_begin_catch(x0);
            t13 = __cxa_end_catch(t12);
            x0 = t13;
            x21 = MEM64(t12);
            x22 = 0;
            goto L_1D74504;
            L_1D747DC:
            x21 = 0;
            L_1D747E0:
            if (MEM16(MEM64(x20) + 0x12A) == 0) {
                x1 = MEM64(x26);
                goto L_1D74810;
            }
            x1 = MEM64(x26);
            x10 = (MEM64(MEM64(x20) + 0xB0) + 8);
            x8 = MEM64(x20);
            x9 = MEM16(MEM64(x20) + 0x12A);
            L_1D747F8:
            if (MEM64(x10 - 0x8) == x1) goto L_1D74820;
            if (MEM64(x10 - 0x8) != x1) {
                x10 = (x10 + 0x10);
                x9 = (x9 - 1);
                goto L_1D747F8;
            }
            L_1D74810:
            il2cpp_helper_0xB00148(x20);
            goto L_1D7482C;
            L_1D74820:
            x0 = ((x8 + MEM64(x10)) + 0x138);
            L_1D7482C:
            t14 = INDIRECT_CALL(MEM64(x0))(x20, MEM64(x0 + 0x8), x2, x3, x4, x5, x6, x7);
            if (x21 != 0) goto L_1D748B0;
            if (x24 != 1) goto L_1D748CC;
            t15 = __cxa_begin_catch(x23);
            il2cpp_helper_0xB0E95C(typeof(System.Exception));
            il2cpp_helper_0xB0EEE4(x0);
            if ((x0 & 1) == 0) {
                x20 = t15;
                goto L_1D74890;
            }
            __cxa_end_catch(x0);
            il2cpp_helper_0xB0E95C("Decrypt Exception: " /* string literal */);
            if (MEM64(t15) != 0) {
                x20 = MEM64(t15);
                goto L_1D74578;
            }
            x1 = 0;
            x21 = x0;
            goto L_1D7459C;
            L_1D74890:
            t16 = __cxa_allocate_exception(8);
            MEM64(t16) = MEM64(x20);
            __cxa_throw(t16);
            L_1D748B0:
            il2cpp_helper_0xAF5570(x21);
            x23 = x0;
            x24 = x1;
            goto L_1D747E0;
            L_1D748CC:
            t17 = _Unwind_Resume(x23);
            il2cpp_helper_0x8B290C(t17);
        }

        // RVA: 0x1D75464 Offset: 0x1D75464
        private static void .cctor()
        {
            if ((*(0x3B09D42) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
                x20 = &slot("IvmD123A12" /* string literal */);
                x21 = &slot("IamZETOwow!123" /* string literal */);
                goto L_1D754C0;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            IL2CPP_RUNTIME_CLASS_INIT("IvmD123A12" /* string literal */);
            IL2CPP_RUNTIME_CLASS_INIT("IamZETOwow!123" /* string literal */);
            *(0x3B09D42) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.ZFrame.ZPlayerPrefs));
            x20 = &slot("IvmD123A12" /* string literal */);
            x21 = &slot("IamZETOwow!123" /* string literal */);
            L_1D754C0:
            MEM8(MEM64(MEM64(x19) + 0xB8)) = 1;
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x8) = MEM64(x21);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x8), MEM64(x21));
            MEM64(MEM64(MEM64(x19) + 0xB8) + 0x10) = MEM64(x20);
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x19) + 0xB8) + 0x10), MEM64(x20));
            MEM8(MEM64(MEM64(x19) + 0xB8) + 0x18) = 0;
            return;
        }
    }
}
