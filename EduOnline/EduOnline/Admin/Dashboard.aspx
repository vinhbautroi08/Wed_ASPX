<%@ Page Title="Tổng quan - Quản trị" Language="C#" MasterPageFile="~/AdminMaster.master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="EduOnline.Admin.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h1 class="h3 mb-1">Xin chào, <asp:Label ID="lblName" runat="server" />!</h1>
    <p class="text-muted mb-4">Tổng quan hoạt động của hệ thống EduOnline.</p>

    <div class="row g-3 mb-4">
            <div class="col-6 col-lg-3">
                <div class="edu-card p-3 h-100">
                    <div class="text-muted small">Tổng người dùng</div>
                    <div class="h2 mb-0"><asp:Label ID="lblUsers" runat="server" /></div>
                </div>
            </div>
            <div class="col-6 col-lg-3">
                <div class="edu-card p-3 h-100">
                    <div class="text-muted small">Học viên</div>
                    <div class="h2 mb-0"><asp:Label ID="lblStudents" runat="server" /></div>
                </div>
            </div>
            <div class="col-6 col-lg-3">
                <div class="edu-card p-3 h-100">
                    <div class="text-muted small">Giảng viên</div>
                    <div class="h2 mb-0"><asp:Label ID="lblInstructors" runat="server" /></div>
                </div>
            </div>
            <div class="col-6 col-lg-3">
                <div class="edu-card p-3 h-100">
                    <div class="text-muted small">Tổng khóa học</div>
                    <div class="h2 mb-0"><asp:Label ID="lblCourses" runat="server" /></div>
                </div>
            </div>
            <div class="col-6 col-lg-3">
                <div class="edu-card p-3 h-100">
                    <div class="text-muted small">Khóa học chờ duyệt</div>
                    <div class="h2 mb-0"><asp:Label ID="lblPending" runat="server" /></div>
                    <a href="~/Admin/Courses.aspx?status=Pending" runat="server" class="small">Duyệt ngay →</a>
                </div>
            </div>
            <div class="col-6 col-lg-3">
                <div class="edu-card p-3 h-100">
                    <div class="text-muted small">Khóa học đã xuất bản</div>
                    <div class="h2 mb-0"><asp:Label ID="lblPublished" runat="server" /></div>
                </div>
            </div>
            <div class="col-6 col-lg-3">
                <div class="edu-card p-3 h-100">
                    <div class="text-muted small">Lượt đăng ký học</div>
                    <div class="h2 mb-0"><asp:Label ID="lblEnrollments" runat="server" /></div>
                </div>
            </div>
            <div class="col-6 col-lg-3">
                <div class="edu-card p-3 h-100">
                    <div class="text-muted small">Đánh giá của học viên</div>
                    <div class="h2 mb-0"><asp:Label ID="lblReviews" runat="server" /></div>
                </div>
            </div>
    </div>

    <div class="row g-4">
        <div class="col-lg-8">
            <div class="edu-card p-4">
                <h2 class="h6 mb-3">Đăng ký học và người dùng mới (6 tháng gần nhất)</h2>
                <div style="height:300px;"><canvas id="chartTrend"></canvas></div>
            </div>
        </div>
        <div class="col-lg-4">
            <div class="edu-card p-4">
                <h2 class="h6 mb-3">Khóa học theo trạng thái</h2>
                <div style="height:300px;"><canvas id="chartStatus"></canvas></div>
            </div>
        </div>
        <div class="col-12">
            <div class="edu-card p-4">
                <h2 class="h6 mb-3">Khóa học có nhiều học viên nhất</h2>
                <div style="height:280px;"><canvas id="chartTop"></canvas></div>
            </div>
        </div>
    </div>

    <asp:Literal ID="litCharts" runat="server" />
    <script src="https://cdn.jsdelivr.net/npm/chart.js@4.4.3/dist/chart.umd.min.js"></script>
    <script src='<%= ResolveUrl("~/Content/js/dashboard.js") %>'></script>

</asp:Content>
