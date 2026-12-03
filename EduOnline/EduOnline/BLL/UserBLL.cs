// File: BLL/UserBLL.cs
using System;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using EduOnline.DAL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.BLL
{
    /// <summary>Nghiệp vụ tài khoản: đăng ký, đăng nhập, hồ sơ, đổi mật khẩu.</summary>
    public class UserBLL
    {
        private readonly UserDAL _dal = new UserDAL();

        // Email chỉ gồm ký tự ASCII vì cột Email trong DB là VARCHAR
        private static readonly Regex EmailRegex = new Regex(
            @"^[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}$", RegexOptions.Compiled);
        // Họ tên: chữ cái (có dấu tiếng Việt), khoảng trắng, dấu chấm, gạch ngang, nháy đơn
        private static readonly Regex NameRegex = new Regex(
            @"^[\p{L} .'\-]{2,100}$", RegexOptions.Compiled);
        private static readonly Regex PhoneRegex = new Regex(
            @"^(\+84|0)\d{9}$", RegexOptions.Compiled);

        // Hash giả để mất thời gian tương đương khi email không tồn tại (chống dò email qua thời gian phản hồi)
        private static readonly Lazy<string> DummyHash =
            new Lazy<string>(() => PasswordHasher.Hash("dummy-password-for-timing"));

        private const string InvalidLogin = "Email hoặc mật khẩu không đúng.";
        private const string SystemError = "Hệ thống đang gặp sự cố, vui lòng thử lại sau.";

        // ---------- Đăng ký ----------
        /// <summary>
        /// Đăng ký tài khoản công khai. Vai trò luôn là Student, KHÔNG nhận vai trò từ giao diện.
        /// </summary>
        public bool Register(string fullName, string email, string phone,
                             string password, string confirmPassword, out string error)
        {
            error = null;
            fullName = NormalizeName(fullName);
            email = (email ?? "").Trim().ToLowerInvariant();
            phone = (phone ?? "").Trim();

            if (!ValidateName(fullName, out error)) return false;

            if (email.Length == 0 || email.Length > 150 || !EmailRegex.IsMatch(email))
            {
                error = "Email không hợp lệ.";
                return false;
            }
            if (phone.Length > 0 && !PhoneRegex.IsMatch(phone))
            {
                error = "Số điện thoại không hợp lệ (ví dụ 0912345678).";
                return false;
            }
            if (!ValidatePassword(password, out error)) return false;
            if (password != confirmPassword)
            {
                error = "Mật khẩu xác nhận không khớp.";
                return false;
            }

            try
            {
                if (_dal.EmailExists(email))
                {
                    error = "Email này đã được đăng ký.";
                    return false;
                }

                User user = new User
                {
                    FullName = fullName,
                    Email = email,
                    Phone = phone.Length == 0 ? null : phone,
                    PasswordHash = PasswordHasher.Hash(password)
                };
                _dal.Insert(user, RoleNames.Student);
                return true;
            }
            catch (SqlException ex)
            {
                // 2627/2601: vi phạm UNIQUE (hai người đăng ký cùng email cùng lúc)
                if (ex.Number == 2627 || ex.Number == 2601)
                    error = "Email này đã được đăng ký.";
                else
                {
                    System.Diagnostics.Trace.TraceError(ex.ToString());
                    error = SystemError;
                }
                return false;
            }
        }

        // ---------- Đăng nhập ----------
        /// <summary>Trả về User nếu đúng, ngược lại trả về null và điền error.</summary>
        public User Login(string email, string password, out string error)
        {
            error = null;
            email = (email ?? "").Trim().ToLowerInvariant();
            password = password ?? "";

            if (email.Length == 0 || password.Length == 0)
            {
                error = "Vui lòng nhập email và mật khẩu.";
                return null;
            }

            User user;
            try
            {
                user = _dal.GetByEmail(email);
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                error = SystemError;
                return null;
            }

            if (user == null)
            {
                PasswordHasher.Verify(password, DummyHash.Value);
                error = InvalidLogin; // không tiết lộ email có tồn tại hay không
                return null;
            }
            if (!PasswordHasher.Verify(password, user.PasswordHash))
            {
                error = InvalidLogin;
                return null;
            }
            // Kiểm tra khóa SAU khi mật khẩu đúng
            if (!user.Status)
            {
                error = "Tài khoản của bạn đã bị khóa. Vui lòng liên hệ quản trị viên.";
                return null;
            }

            user.PasswordHash = null; // không giữ hash lâu hơn cần thiết
            return user;
        }

        public User GetById(int userId)
        {
            return _dal.GetById(userId);
        }

        public bool IsAccountActive(int userId)
        {
            return _dal.IsActive(userId);
        }

        // ---------- Hồ sơ ----------
        public bool UpdateProfile(int userId, string fullName, string phone, out string error)
        {
            fullName = NormalizeName(fullName);
            phone = (phone ?? "").Trim();

            if (!ValidateName(fullName, out error)) return false;
            if (phone.Length > 0 && !PhoneRegex.IsMatch(phone))
            {
                error = "Số điện thoại không hợp lệ (ví dụ 0912345678).";
                return false;
            }
            try
            {
                if (!_dal.UpdateProfile(userId, fullName, phone))
                {
                    error = "Không tìm thấy tài khoản.";
                    return false;
                }
                return true;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                error = SystemError;
                return false;
            }
        }

        public bool ChangePassword(int userId, string oldPassword, string newPassword,
                                   string confirmPassword, out string error)
        {
            error = null;
            if (string.IsNullOrEmpty(oldPassword))
            {
                error = "Vui lòng nhập mật khẩu hiện tại.";
                return false;
            }
            if (!ValidatePassword(newPassword, out error)) return false;
            if (newPassword != confirmPassword)
            {
                error = "Mật khẩu xác nhận không khớp.";
                return false;
            }
            if (newPassword == oldPassword)
            {
                error = "Mật khẩu mới phải khác mật khẩu hiện tại.";
                return false;
            }

            try
            {
                User user = _dal.GetById(userId);
                if (user == null || !PasswordHasher.Verify(oldPassword, user.PasswordHash))
                {
                    error = "Mật khẩu hiện tại không đúng.";
                    return false;
                }
                _dal.UpdatePassword(userId, PasswordHasher.Hash(newPassword));
                return true;
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                error = SystemError;
                return false;
            }
        }

        // ---------- Hàm kiểm tra dùng chung ----------
        private static string NormalizeName(string name)
        {
            return Regex.Replace((name ?? "").Trim(), @"\s+", " ");
        }

        private static bool ValidateName(string name, out string error)
        {
            error = null;
            if (!NameRegex.IsMatch(name))
            {
                error = "Họ tên từ 2 đến 100 ký tự, chỉ gồm chữ cái và khoảng trắng.";
                return false;
            }
            return true;
        }

        /// <summary>Mật khẩu 8-100 ký tự, có ít nhất 1 chữ cái và 1 chữ số.</summary>
        private static bool ValidatePassword(string password, out string error)
        {
            error = null;
            if (string.IsNullOrEmpty(password) || password.Length < 8 || password.Length > 100)
            {
                error = "Mật khẩu phải từ 8 đến 100 ký tự.";
                return false;
            }
            if (!Regex.IsMatch(password, @"[A-Za-z]") || !Regex.IsMatch(password, @"\d"))
            {
                error = "Mật khẩu phải có cả chữ cái và chữ số.";
                return false;
            }
            return true;
        }
    }
}