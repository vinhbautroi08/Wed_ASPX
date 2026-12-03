<%@ Page Title="EduOnline - Học tập không giới hạn" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="EduOnline.Pages.Home" %>
<%@ Register Src="~/Controls/CourseGrid.ascx" TagPrefix="edu" TagName="CourseGrid" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <!-- Banner + ô tìm kiếm -->
    <section class="hero">
        <div class="container">
            <div class="row">
                <div class="col-lg-8">
                    <h1 class="display-5">Học tập không giới hạn –<br />Kiến thức trong tầm tay</h1>
                    <p class="lead mb-4">Hàng loạt khóa học video miễn phí từ các giảng viên. Học mọi lúc, theo dõi tiến độ và nhận kết quả ngay.</p>
                    <asp:Panel ID="pnlSearch" runat="server" DefaultButton="btnSearch" CssClass="hero-search">
                        <div class="input-group">
                            <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" MaxLength="100"
                                placeholder="Bạn muốn học gì hôm nay?" />
                            <asp:Button ID="btnSearch" runat="server" Text="Tìm khóa học" CssClass="btn" OnClick="btnSearch_Click" />
                        </div>
                    </asp:Panel>
                </div>
            </div>
        </div>
    </section>

    <!-- Số liệu thống kê (lấy từ database) -->
    <section class="container">
        <div class="edu-card mt-n5 p-3" style="margin-top:-40px; position:relative;">
            <div class="row">
                <div class="col-6 col-md-3 stat-box"><div class="num"><asp:Label ID="lblCourses" runat="server" /></div><div class="text-muted">Khóa học</div></div>
                <div class="col-6 col-md-3 stat-box"><div class="num"><asp:Label ID="lblLessons" runat="server" /></div><div class="text-muted">Bài giảng video</div></div>
                <div class="col-6 col-md-3 stat-box"><div class="num"><asp:Label ID="lblInstructors" runat="server" /></div><div class="text-muted">Giảng viên</div></div>
                <div class="col-6 col-md-3 stat-box"><div class="num"><asp:Label ID="lblStudents" runat="server" /></div><div class="text-muted">Học viên</div></div>
            </div>
        </div>
    </section>

    <!-- Danh mục -->
    <section class="container py-5">
        <h2 class="h3 mb-4">Danh mục khóa học</h2>
        <div class="row g-3">
            <asp:Repeater ID="rptCategories" runat="server">
                <ItemTemplate>
                    <div class="col-6 col-md-4 col-lg-3">
                        <a class="cat-chip" href='<%# ResolveUrl("~/Pages/Courses.aspx?cat=" + Eval("CategoryID")) %>'>
                            <div class="fw-semibold"><%#: Eval("CategoryName") %></div>
                            <div class="small text-muted"><%# Eval("PublishedCount") %> khóa học</div>
                        </a>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </section>

    <!-- Khóa học nổi bật -->
    <section class="container pb-5">
        <div class="d-flex justify-content-between align-items-end mb-4">
            <h2 class="h3 mb-0">Khóa học nổi bật</h2>
            <a href="~/Pages/Courses.aspx?sort=popular" runat="server">Xem tất cả →</a>
        </div>
        <edu:CourseGrid ID="cgPopular" runat="server" />
    </section>

    <!-- Khóa học mới nhất -->
    <section class="container pb-5">
        <div class="d-flex justify-content-between align-items-end mb-4">
            <h2 class="h3 mb-0">Khóa học mới nhất</h2>
            <a href="~/Pages/Courses.aspx" runat="server">Xem tất cả →</a>
        </div>
        <edu:CourseGrid ID="cgNewest" runat="server" />
    </section>

    <!-- Giới thiệu nền tảng -->
    <section class="container pb-4">
        <div class="edu-card p-4 p-md-5">
            <h2 class="h3 mb-4 text-center">Vì sao chọn EduOnline?</h2>
            <div class="row g-4">
                <div class="col-md-4">
                    <div class="feature-ico mb-3">▶</div>
                    <h3 class="h5">Học qua video</h3>
                    <p class="text-muted mb-0">Xem bài giảng mọi lúc, hệ thống ghi nhớ vị trí bạn đang học dở.</p>
                </div>
                <div class="col-md-4">
                    <div class="feature-ico mb-3">✔</div>
                    <h3 class="h5">Kiểm tra và bài tập</h3>
                    <p class="text-muted mb-0">Làm trắc nghiệm có điểm ngay, nộp bài tự luận và nhận nhận xét từ giảng viên.</p>
                </div>
                <div class="col-md-4">
                    <div class="feature-ico mb-3">★</div>
                    <h3 class="h5">100% miễn phí</h3>
                    <p class="text-muted mb-0">Không thanh toán, không phí ẩn. Chỉ cần đăng ký tài khoản học viên.</p>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
