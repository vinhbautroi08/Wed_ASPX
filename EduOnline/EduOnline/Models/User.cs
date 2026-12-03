// File: Models/User.cs
using System;

namespace EduOnline.Models
{
    public class User
    {
        public int UserID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Phone { get; set; }
        public string Avatar { get; set; }
        public int RoleID { get; set; }
        public string RoleName { get; set; }   // lấy từ bảng Roles (JOIN)
        public bool Status { get; set; }       // true = hoạt động, false = bị khóa
        public DateTime CreatedAt { get; set; }
    }
}