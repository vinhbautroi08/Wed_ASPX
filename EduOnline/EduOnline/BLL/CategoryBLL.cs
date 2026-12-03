// File: BLL/CategoryBLL.cs
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using EduOnline.DAL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.BLL
{
    /// <summary>Nghiệp vụ danh mục khóa học. Thao tác thay đổi dữ liệu chỉ dành cho Admin.</summary>
    public class CategoryBLL
    {
        private readonly CategoryDAL _dal = new CategoryDAL();

        private const string SystemError = "Hệ thống đang gặp sự cố, vui lòng thử lại sau.";
        private const string NoPermission = "Bạn không có quyền thực hiện thao tác này.";

        private static bool IsAdmin
        {
            get { return AuthHelper.IsAuthenticated && AuthHelper.CurrentRole == RoleNames.Admin; }
        }

        // ---------- Đọc dữ liệu ----------
        /// <summary>Danh mục đang hiển thị (dùng cho trang công khai và form giảng viên).</summary>
        public List<Category> GetActive()
        {
            return _dal.GetAll(true);
        }

        /// <summary>Tất cả danh mục (kể cả đã ẩn) – dùng cho trang quản trị.</summary>
        public List<Category> GetAll()
        {
            return _dal.GetAll(false);
        }

        public Category GetById(int id)
        {
            return _dal.GetById(id);
        }

        // ---------- Thêm / sửa / ẩn / xóa (chỉ Admin) ----------
        public bool Create(string name, string description, out string error)
        {
            error = null;
            if (!IsAdmin) { error = NoPermission; return false; }

            name = Clean(name);
            description = Clean(description);
            if (!Validate(name, description, out error)) return false;

            try
            {
                if (_dal.NameExists(name, 0))
                {
                    error = "Tên danh mục đã tồn tại.";
                    return false;
                }
                _dal.Insert(name, description);
                return true;
            }
            catch (SqlException ex)
            {
                return Fail(ex, out error);
            }
        }

        public bool Update(int id, string name, string description, out string error)
        {
            error = null;
            if (!IsAdmin) { error = NoPermission; return false; }

            name = Clean(name);
            description = Clean(description);
            if (!Validate(name, description, out error)) return false;

            try
            {
                if (_dal.NameExists(name, id))
                {
                    error = "Tên danh mục đã tồn tại.";
                    return false;
                }
                if (!_dal.Update(id, name, description))
                {
                    error = "Không tìm thấy danh mục.";
                    return false;
                }
                return true;
            }
            catch (SqlException ex)
            {
                return Fail(ex, out error);
            }
        }

        /// <summary>Ẩn hoặc hiện danh mục. Danh mục bị ẩn không xuất hiện ở bộ lọc và form tạo khóa học mới.</summary>
        public bool SetStatus(int id, bool visible, out string error)
        {
            error = null;
            if (!IsAdmin) { error = NoPermission; return false; }
            try
            {
                if (!_dal.SetStatus(id, visible))
                {
                    error = "Không tìm thấy danh mục.";
                    return false;
                }
                return true;
            }
            catch (SqlException ex)
            {
                return Fail(ex, out error);
            }
        }

        /// <summary>Xóa danh mục. Danh mục đã có khóa học thì không được xóa (nên ẩn đi).</summary>
        public bool Delete(int id, out string error)
        {
            error = null;
            if (!IsAdmin) { error = NoPermission; return false; }
            try
            {
                if (!_dal.Delete(id))
                {
                    error = "Không tìm thấy danh mục.";
                    return false;
                }
                return true;
            }
            catch (SqlException ex)
            {
                // 547: vi phạm khóa ngoại – còn khóa học thuộc danh mục này
                if (ex.Number == 547)
                {
                    error = "Danh mục đang có khóa học nên không thể xóa. Hãy chọn \"Ẩn\" thay vì xóa.";
                    return false;
                }
                return Fail(ex, out error);
            }
        }

        // ---------- Hàm dùng chung ----------
        private static string Clean(string s)
        {
            return (s ?? "").Trim();
        }

        private static bool Validate(string name, string description, out string error)
        {
            error = null;
            if (name.Length < 2 || name.Length > 100)
            {
                error = "Tên danh mục phải từ 2 đến 100 ký tự.";
                return false;
            }
            if (description.Length > 500)
            {
                error = "Mô tả tối đa 500 ký tự.";
                return false;
            }
            return true;
        }

        private static bool Fail(SqlException ex, out string error)
        {
            if (ex.Number == 2627 || ex.Number == 2601)
            {
                error = "Tên danh mục đã tồn tại.";
            }
            else
            {
                System.Diagnostics.Trace.TraceError(ex.ToString());
                error = SystemError;
            }
            return false;
        }
    }
}
