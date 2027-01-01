// ============================================================================
// Interstellar Pilot 2 - C#-like pseudocode (IL2CPP, arm64-v8a)
// Assembly: Assembly-CSharp.dll
// Namespace: Pixelfactor.IP.SecurePlayerPrefs
// TypeDefIndex: 11344
// ============================================================================
namespace Pixelfactor.IP.SecurePlayerPrefs
{
    public static class SPlayerPrefs
    {
        // ---- Fields ----
        private const int Iterations = 555;
        private static string encryptKey; // 0x0
        private static string encryptSalt; // 0x8

        // ---- Methods ----

        // RVA: 0xBAB168 Offset: 0xBAB168
        public static float GetFloat(string key)
        {
            local_c = 0;
            t1 = Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs.GetString(key);
            t2 = System.Single.TryParse(t1, (sp + 12));
            return t2;
        }

        // RVA: 0xBAB198 Offset: 0xBAB198
        public static float GetFloat(string key, float defaultValue, bool isDecrypt = True)
        {
            local_c = f0;
            t1 = Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs.GetString(key);
            t2 = System.Single.TryParse(t1, (sp + 12));
            return t2;
        }

        // RVA: 0xBAB20C Offset: 0xBAB20C
        public static int GetInt(string key)
        {
            local_c = 0;
            t1 = Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs.GetString(key);
            t2 = System.Int32.TryParse(t1, (sp + 12));
            return ((t2 & 1) != 0 ? 0 : 0);
        }

        // RVA: 0xBAB238 Offset: 0xBAB238
        public static int GetInt(string key, int defaultValue)
        {
            local_c = defaultValue;
            t1 = Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs.GetString(key);
            t2 = System.Int32.TryParse(t1, (sp + 12));
            return ((t2 & 1) != 0 ? defaultValue : defaultValue);
        }

        // RVA: 0xBAB1D8 Offset: 0xBAB1D8
        public static string GetString(string key)
        {
            if ((*(0x3B0665C) & 1) != 0) {
                x19 = key;
                goto L_BAB204;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            *(0x3B0665C) = 1;
            L_BAB204:
            Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs.GetEncryptedValue(key);
        }

        // RVA: 0xBAB270 Offset: 0xBAB270
        public static string GetEncryptedValue(string key)
        {
            if ((*(0x3B0665D) & 1) != 0) {
                x0 = key;
                x19 = key;
                goto L_BAB29C;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(string));
            *(0x3B0665D) = 1;
            L_BAB29C:
            Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs.ThrowIfNoKeySet();
            Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs.Encrypt(key);
        }

        // RVA: 0xBAB4A4 Offset: 0xBAB4A4
        public static bool HasKey(string key)
        {
            Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs.ThrowIfNoKeySet();
            Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs.Encrypt(key);
        }

        // RVA: 0xBAB4B8 Offset: 0xBAB4B8
        public static void Save()
        {
            Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs.ThrowIfNoKeySet();
            UnityEngine.PlayerPrefs.Save(); // tail call
            return;
        }

        // RVA: 0xBAB4CC Offset: 0xBAB4CC
        public static void SetFloat(string key, float value)
        {
            if ((*(0x3B0665E) & 1) != 0) {
                f8 = f0;
                x1 = value;
                x19 = key;
                x21 = &slot(typeof(System.Convert));
                goto L_BAB508;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Convert));
            *(0x3B0665E) = 1;
            f8 = f0;
            x21 = &slot(typeof(System.Convert));
            L_BAB508:
            il2cpp_helper_0x8B28FC(MEM64(x21));
            t1 = System.Convert.ToString(0);
            Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs.SetString(key, t1);
        }

        // RVA: 0xBAB53C Offset: 0xBAB53C
        public static void SetInt(string key, int value)
        {
            if ((*(0x3B0665F) & 1) != 0) {
                x1 = value;
                x19 = key;
                x20 = value;
                x22 = &slot(typeof(System.Convert));
                goto L_BAB578;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(System.Convert));
            *(0x3B0665F) = 1;
            x22 = &slot(typeof(System.Convert));
            L_BAB578:
            il2cpp_helper_0x8B28FC(MEM64(x22));
            t1 = System.Convert.ToString(value);
            Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs.SetString(key, t1);
        }

        // RVA: 0xBAB528 Offset: 0xBAB528
        public static void SetString(string key, string value)
        {
            Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs.ThrowIfNoKeySet();
            Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs.Encrypt(key);
        }

        // RVA: 0xBAB598 Offset: 0xBAB598
        public static void Initialize(string newKey, string newSalt)
        {
            if ((*(0x3B06660) & 1) != 0) {
                x19 = newSalt;
                x20 = newKey;
                x21 = &slot(typeof(Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs));
                goto L_BAB5D4;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs));
            *(0x3B06660) = 1;
            x21 = &slot(typeof(Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs));
            L_BAB5D4:
            MEM64(MEM64(MEM64(x21) + 0xB8)) = newKey;
            IL2CPP_WRITE_BARRIER(MEM64(MEM64(x21) + 0xB8), newKey);
            MEM64(MEM64(MEM64(x21) + 0xB8) + 0x8) = newSalt;
            IL2CPP_WRITE_BARRIER((MEM64(MEM64(x21) + 0xB8) + 0x8), newSalt); // tail call
            return;
        }

        // RVA: 0xBAB334 Offset: 0xBAB334
        private static void ThrowIfNoKeySet()
        {
            if ((*(0x3B06661) & 1) != 0) {
                x19 = &slot(typeof(Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs));
                goto L_BAB364;
            }
            IL2CPP_RUNTIME_CLASS_INIT(typeof(Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs));
            *(0x3B06661) = 1;
            x19 = &slot(typeof(Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs));
            L_BAB364:
            t1 = System.String.IsNullOrEmpty(MEM64(MEM64(MEM64(x19) + 0xB8)));
            if ((t1 & 1) != 0) goto L_BAB3A0;
            t2 = System.String.IsNullOrEmpty(MEM64(MEM64(MEM64(x19) + 0xB8) + 0x8));
            if ((t2 & 1) != 0) goto L_BAB3C4;
            return;
            L_BAB3A0:
            il2cpp_helper_0xB0E95C(typeof(System.ApplicationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("Key has not been set" /* string literal */);
            x19 = x0;
            goto L_BAB3E4;
            L_BAB3C4:
            il2cpp_helper_0xB0E95C(typeof(System.ApplicationException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            x0 = &slot("Salt has not been set" /* string literal */);
            x19 = x0;
            L_BAB3E4:
            il2cpp_helper_0xB0E95C(x0);
            System.ApplicationException.ctor(x19, x0);
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs.ThrowIfNoKeySet()));
            il2cpp_helper_0xB0EA70(x19);
        }

        // RVA: 0xBAB410 Offset: 0xBAB410
        private static string Encrypt(string text)
        {
            t1 = System.String.IsNullOrEmpty(text);
            if ((t1 & 1) == 0) goto L_BAB458;
            il2cpp_helper_0xB0E95C(typeof(System.NullReferenceException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("text is null or empty" /* string literal */);
            System.NullReferenceException.ctor(x0, x0);
            x19 = x0;
            goto L_BAB48C;
            L_BAB458:
            il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("SPlayerPrefs not supported on this platform" /* string literal */);
            System.NotSupportedException.ctor(x0, x0);
            x19 = x0;
            L_BAB48C:
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs.Encrypt()));
            il2cpp_helper_0xB0EA70(x19);
        }

        // RVA: 0xBAB2A8 Offset: 0xBAB2A8
        private static string Decrypt(string text)
        {
            if (text != 0) goto L_BAB2E8;
            il2cpp_helper_0xB0E95C(typeof(System.NullReferenceException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("text" /* string literal */);
            System.NullReferenceException.ctor(x0, x0);
            x19 = x0;
            goto L_BAB31C;
            L_BAB2E8:
            il2cpp_helper_0xB0E95C(typeof(System.NotSupportedException));
            il2cpp_helper_0xB0EBB0(x0);
            il2cpp_helper_0x8B28EC(x0);
            il2cpp_helper_0xB0E95C("SPlayerPrefs not supported on this platform" /* string literal */);
            System.NotSupportedException.ctor(x0, x0);
            x19 = x0;
            L_BAB31C:
            il2cpp_helper_0xB0E95C(methodof(Pixelfactor.IP.SecurePlayerPrefs.SPlayerPrefs.Decrypt()));
            il2cpp_helper_0xB0EA70(x19);
        }
    }
}
