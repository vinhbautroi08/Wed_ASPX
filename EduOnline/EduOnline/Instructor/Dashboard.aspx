<%@ Page Title="Tổng quan - Giảng viên" Language="C#" MasterPageFile="~/InstructorMaster.master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="EduOnline.Instructor.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-center flex-wrap gap-2 mb-4">
        <div>
            <h1 class="h3 mb-1">Xin chào, <asp:Label ID="lblName" runat="server" />!</h1>
            <p class="text-muted mb-0">Tổng quan các khóa học và học viên của bạn.</p>
        </div>
        <div>
            <a href="~/Instructor/CourseCreate.aspx" runat="server" class="btn btn-primary">+ Tạo khóa học</a>
            <a href="~/Instructor/Students.aspx" runat="server" class="btn btn-outline-primary">Học viên của tôi</a>
        </div>
    </div>

    <div class="row g-3 mb-4">
            <div class="col-6 col-lg">
                <div class="edu-card p-3 h-100">
                    <div class="text-muted small">Tổng khóa học</div>
                    <div class="h2 mb-0"><asp:Label ID="lblCourses" runat="server" /></div>
                </div>
            </div>
            <div class="col-6 col-lg">
                <div class="edu-card p-3 h-100">
                    <div class="text-muted small">Đã xuất bản</div>
                    <div class="h2 mb-0"><asp:Label ID="lblPublished" runat="server" /></div>
                </div>
            </div>
            <div class="col-6 col-lg">
                <div class="edu-card p-3 h-100">
                    <div class="text-muted small">Tổng học viên</div>
                    <div class="h2 mb-0"><asp:Label ID="lblStudents" runat="server" /></div>
                </div>
            </div>
            <div class="col-6 col-lg">
                <div class="edu-card p-3 h-100">
                    <div class="text-muted small">Bài tập chờ chấm</div>
                    <div class="h2 mb-0"><asp:Label ID="lblUngraded" runat="server" /></div>
                </div>
            </div>
            <div class="col-6 col-lg">
                <div class="edu-card p-3 h-100">
                    <div class="text-muted small">Điểm trắc nghiệm TB</div>
                    <div class="h2 mb-0"><asp:Label ID="lblAvgQuiz" runat="server" /></div>
                </div>
            </div>
    </div>

    <div class="row g-4">
        <div class="col-lg-6">
            <div class="edu-card p-4">
                <h2 class="h6 mb-3">Số học viên theo khóa học</h2>
                <div style="height:280px;"><canvas id="chartStudents"></canvas></div>
            </div>
        </div>
        <div class="col-lg-6">
            <div class="edu-card p-4">
                <h2 class="h6 mb-3">Điểm trung bình từng bài kiểm tra (%)</h2>
                <div style="height:280px;"><canvas id="chartQuiz"></canvas></div>
                <asp:Panel ID="pnlNoQuiz" runat="server" Visible="false" CssClass="text-muted small text-center">
                    Chưa có học viên nào làm bài kiểm tra.
                </asp:Panel>
            </div>
        </div>

        <div class="col-12">
            <div class="edu-card p-4">
                <h2 class="h6 mb-3">Bài tập đang chờ chấm</h2>
                <asp:Panel ID="pnlNoRecent" runat="server" Visible="false" CssClass="text-muted">
                    Không có bài nộp nào đang chờ chấm.
                </asp:Panel>
                <div class="table-responsive">
                    <table class="table table-edu align-middle mb-0">
                        <tbody>
                            <asp:Repeater ID="rptRecent" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td class="fw-semibold"><%#: Eval("StudentName") %></td>
                                        <td><%#: Eval("AssignmentTitle") %></td>
                                        <td class="small text-muted"><%#: EduOnline.Helpers.InputHelper.DateTimeText(Eval("SubmittedAt")) %></td>
                                        <td class="text-end">
                                            <asp:HyperLink runat="server" CssClass="btn btn-sm btn-primary" Text="Chấm bài"
                                                NavigateUrl='<%# "~/Instructor/GradeSubmissions.aspx?assignmentId=" + Eval("AssignmentID") %>' />
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
            </div>
        </div>
    </div>

    <asp:Literal ID="litCharts" runat="server" />
    <script src="https://cdn.jsdelivr.net/npm/chart.js@4.4.3/dist/chart.umd.min.js"></script>
    <script src='<%= ResolveUrl("~/Content/js/dashboard.js") %>'></script>

</asp:Content>
