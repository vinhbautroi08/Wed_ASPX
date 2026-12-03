// File: Helpers/PasswordHasher.cs
using System;
using System.Security.Cryptography;

namespace EduOnline.Helpers
{
    /// <summary>
    /// Băm mật khẩu bằng PBKDF2-SHA256, salt ngẫu nhiên riêng cho từng người dùng.
    /// Chuỗi lưu trong DB: PBKDF2$số vòng lặp$salt(base64)$hash(base64)
    /// Yêu cầu .NET Framework 4.7.2 trở lên (dự án dùng 4.8).
    /// </summary>
    public static class PasswordHasher
    {
        private const string Prefix = "PBKDF2";
        private const int Iterations = 100000;
        private const int SaltSize = 16;   // 16 byte
        private const int HashSize = 32;   // 32 byte

        /// <summary>Tạo chuỗi hash từ mật khẩu thường.</summary>
        public static string Hash(string password)
        {
            if (password == null) throw new ArgumentNullException("password");

            byte[] salt = new byte[SaltSize];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt); // salt ngẫu nhiên an toàn về mặt mật mã
            }
            byte[] hash = Derive(password, salt, Iterations, HashSize);

            return string.Format("{0}${1}${2}${3}", Prefix, Iterations,
                Convert.ToBase64String(salt), Convert.ToBase64String(hash));
        }

        /// <summary>Kiểm tra mật khẩu nhập vào có khớp chuỗi hash đã lưu hay không.</summary>
        public static bool Verify(string password, string stored)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(stored)) return false;

            string[] parts = stored.Split('$');
            if (parts.Length != 4 || parts[0] != Prefix) return false;

            int iterations;
            if (!int.TryParse(parts[1], out iterations) || iterations < 1) return false;

            try
            {
                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expected = Convert.FromBase64String(parts[3]);
                byte[] actual = Derive(password, salt, iterations, expected.Length);
                return FixedTimeEquals(expected, actual);
            }
            catch (FormatException)
            {
                return false; // dữ liệu hash trong DB bị sai định dạng
            }
        }

        private static byte[] Derive(string password, byte[] salt, int iterations, int length)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(
                password, salt, iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(length);
            }
        }

        /// <summary>So sánh thời gian cố định để tránh tấn công đo thời gian (timing attack).</summary>
        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int diff = 0;
            for (int i = 0; i < a.Length; i++) diff |= a[i] ^ b[i];
            return diff == 0;
        }
    }
}