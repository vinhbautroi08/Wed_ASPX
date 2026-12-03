// File: Admin/Categories.aspx.cs
using System;
using System.Web.UI.WebControls;
using EduOnline.BLL;
using EduOnline.Helpers;
using EduOnline.Models;

namespace EduOnline.Admin
{
    // Chỉ Admin được vào (AdminPage kiểm tra ở server; BLL kiểm tra lại quyền)
    public partial class Categories : AdminPage
    {
        private readonly CategoryBLL _bll = new CategoryBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadList();
        }

        private void LoadList()
        {
            rptCategories.DataSource = _bll.GetAll();
            rptCategories.DataBind();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            int id;
            int.TryParse(hfId.Value, out id);

            string error;
            bool ok = id > 0
                ? _bll.Update(id, txtName.Text, txtDesc.Text, out error)
                : _bll.Create(txtName.Text, txtDesc.Text, out error);

            if (ok)
            {
                ShowMessage(id > 0 ? "Đã cập nhật danh mục." : "Đã thêm danh mục.", true);
                ResetForm();
                LoadList();
            }
            else
            {
                ShowMessage(error, false);
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        protected void rptCategories_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            // CommandArgument đến từ trình duyệt nên phải kiểm tra; quyền Admin được BLL kiểm tra lại
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

            string error = null;
            switch (e.CommandName)
            {
                case "edit":
                    Category c = _bll.GetById(id);
                    if (c == null) { ShowMessage("Không tìm thấy danh mục.", false); return; }
                    hfId.Value = c.CategoryID.ToString();
                    txtName.Text = c.CategoryName;
                    txtDesc.Text = c.Description;
                    lblFormTitle.Text = "Sửa danh mục";
                    btnCancel.Visible = true;
                    return;

                case "hide":
                    if (_bll.SetStatus(id, false, out error)) ShowMessage("Đã ẩn danh mục.", true);
                    else ShowMessage(error, false);
                    break;

                case "show":
                    if (_bll.SetStatus(id, true, out error)) ShowMessage("Đã hiển thị lại danh mục.", true);
                    else ShowMessage(error, false);
                    break;

                case "delete":
                    if (_bll.Delete(id, out error)) ShowMessage("Đã xóa danh mục.", true);
                    else ShowMessage(error, false);
                    break;
            }
            LoadList();
        }

        private void ResetForm()
        {
            hfId.Value = "0";
            txtName.Text = "";
            txtDesc.Text = "";
            lblFormTitle.Text = "Thêm danh mục";
            btnCancel.Visible = false;
        }

        private void ShowMessage(string text, bool success)
        {
            pnlMessage.Visible = true;
            pnlMessage.CssClass = "alert " + (success ? "alert-success" : "alert-danger");
            lblMessage.Text = Server.HtmlEncode(text);
        }
    }
}
