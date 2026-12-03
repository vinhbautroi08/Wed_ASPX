<%@ Page Title="Học viên của tôi - Giảng viên" Language="C#" MasterPageFile="~/InstructorMaster.master" AutoEventWireup="true" CodeBehind="Students.aspx.cs" Inherits="EduOnline.Instructor.Students" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="h3 mb-1">Học viên của tôi</h1>
    <p class="text-muted mb-4">Danh sách học viên đã đăng ký các khóa học của bạn và tiến độ học tập.</p>

    <div class="edu-card p-3">
        <div class="row g-2 align-items-center mb-3">
            <div class="col-md-5">
                <asp:DropDownList ID="ddlCourse" runat="server" CssClass="form-select" AutoPostBack="true"
                    OnSelectedIndexChanged="ddlCourse_SelectedIndexChanged" />
            </div>
            <div class="col-md-7 text-muted small"><asp:Label ID="lblSummary" runat="server" /></div>
        </div>

        <div class="table-responsive">
            <table class="table table-edu align-middle mb-0">
                <thead>
                    <tr><th>Học viên</th><th>Khóa học</th><th>Ngày đăng ký</th><th style="min-width:180px;">Tiến độ</th><th>Điểm trắc nghiệm TB</th><th>Trạng thái</th></tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptStudents" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td><div class="fw-semibold"><%#: Eval("StudentName") %></div><div class="small text-muted"><%#: Eval("StudentEmail") %></div></td>
                                <td class="small"><%#: Eval("CourseName") %></td>
                                <td class="small"><%#: EduOnline.Helpers.FormatHelper.Date(Eval("EnrollDate")) %></td>
                                <td>
                                    <div class="progress" style="height:8px;">
                                        <div class="progress-bar bg-success" style='width:<%# Eval("ProgressPercent") %>%'></div>
                                    </div>
                                    <div class="small text-muted"><%# Eval("CompletedLessons") %>/<%# Eval("TotalLessons") %> bài · <%# Eval("ProgressPercent") %>%</div>
                                </td>
                                <td><%# Eval("AvgQuizPercent") == null ? "—" : ((decimal)Eval("AvgQuizPercent")).ToString("0.#") + "%" %></td>
                                <td><span class='badge <%# Eval("EnrollStatus").ToString() == "Completed" ? "bg-success" : "bg-primary" %>'><%# Eval("EnrollStatus").ToString() == "Completed" ? "Đã hoàn thành" : "Đang học" %></span></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="text-center text-muted py-4">
            Chưa có học viên nào đăng ký.
        </asp:Panel>
    </div>
</asp:Content>
