<%@ Page Title="Chi tiết khóa học - EduOnline" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="CourseDetail.aspx.cs" Inherits="EduOnline.Pages.CourseDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <asp:Panel ID="pnlNotFound" runat="server" Visible="false" CssClass="container py-5 text-center">
        <h1 class="h3">Không tìm thấy khóa học</h1>
        <p class="text-muted">Khóa học không tồn tại hoặc chưa được xuất bản.</p>
        <a href="~/Pages/Courses.aspx" runat="server" class="btn btn-primary">Xem danh sách khóa học</a>
    </asp:Panel>

    <asp:Panel ID="pnlContent" runat="server">

        <asp:Panel ID="pnlPreview" runat="server" Visible="false" CssClass="alert alert-warning rounded-0 mb-0 text-center">
            Bạn đang xem trước. Trạng thái khóa học: <strong><asp:Label ID="lblStatus" runat="server" /></strong>.
            Học viên chỉ nhìn thấy khóa học sau khi được duyệt (Đã xuất bản).
        </asp:Panel>

        <section class="detail-hero">
            <div class="container">
                <div class="row">
                    <div class="col-lg-8">
                        <div class="mb-2">
                            <span class="badge bg-primary"><asp:Label ID="lblCategory" runat="server" /></span>
                            <asp:Label ID="lblLevel" runat="server" CssClass="badge" />
                        </div>
                        <h1 class="h2 fw-bold"><asp:Label ID="lblName" runat="server" /></h1>
                        <p class="text-muted-light mb-1">Giảng viên: <strong class="text-white"><asp:Label ID="lblInstructor" runat="server" /></strong></p>
                        <p class="text-muted-light mb-0">
                            <asp:Label ID="lblRating" runat="server" CssClass="text-warning fw-semibold" /> ·
                            <asp:Label ID="lblStudents" runat="server" /> học viên
                        </p>
                    </div>
                </div>
            </div>
        </section>

        <div class="container py-5">
            <div class="row g-4">
                <div class="col-lg-8">
                    <div class="edu-card p-4 mb-4">
                        <h2 class="h4">Giới thiệu khóa học</h2>
                        <div class="pre-line"><asp:Label ID="lblDescription" runat="server" /></div>
                    </div>

                    <div class="edu-card p-4">
                        <h2 class="h4 mb-3">Nội dung khóa học</h2>
                        <asp:Panel ID="pnlNoOutline" runat="server" Visible="false" CssClass="text-muted">
                            Giảng viên đang cập nhật nội dung bài giảng.
                        </asp:Panel>
                        <asp:Repeater ID="rptSections" runat="server" OnItemDataBound="rptSections_ItemDataBound">
                            <ItemTemplate>
                                <div class="border rounded-3 mb-3 overflow-hidden">
                                    <div class="bg-light px-3 py-2 fw-semibold"><%#: Eval("SectionName") %></div>
                                    <ul class="list-group list-group-flush">
                                        <asp:Repeater ID="rptLessons" runat="server">
                                            <ItemTemplate>
                                                <li class="list-group-item d-flex justify-content-between">
                                                    <span>▶ <%#: Eval("LessonTitle") %></span>
                                                    <span class="text-muted small"><%#: EduOnline.Helpers.FormatHelper.ClockTime(Eval("DurationSeconds")) %></span>
                                                </li>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                    </ul>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>

                    <div class="edu-card p-4 mt-4" id="reviews">
                        <h2 class="h4 mb-3">Đánh giá của học viên</h2>

                        <asp:Panel ID="pnlReviewForm" runat="server" Visible="false" CssClass="border rounded-3 p-3 mb-4 bg-light">
                            <asp:Panel ID="pnlReviewMsg" runat="server" Visible="false" CssClass="alert alert-success py-2 small">
                                <asp:Label ID="lblReviewMsg" runat="server" />
                            </asp:Panel>
                            <div class="fw-semibold mb-2">Đánh giá của bạn về khóa học</div>
                            <asp:DropDownList ID="ddlRating" runat="server" CssClass="form-select mb-2" Style="max-width:220px;" />
                            <asp:TextBox ID="txtComment" runat="server" CssClass="form-control mb-2" TextMode="MultiLine" Rows="3"
                                MaxLength="1000" placeholder="Chia sẻ cảm nhận của bạn (không bắt buộc)" />
                            <asp:Button ID="btnReview" runat="server" Text="Gửi đánh giá" CssClass="btn btn-primary btn-sm" OnClick="btnReview_Click" />
                        </asp:Panel>

                        <asp:Panel ID="pnlNoReviews" runat="server" Visible="false" CssClass="text-muted">Khóa học chưa có đánh giá nào.</asp:Panel>
                        <asp:Repeater ID="rptReviews" runat="server">
                            <ItemTemplate>
                                <div class="border-bottom py-3">
                                    <div class="d-flex justify-content-between">
                                        <span class="fw-semibold"><%#: Eval("StudentName") %></span>
                                        <span class="small text-muted"><%#: EduOnline.Helpers.FormatHelper.Date(Eval("CreatedAt")) %></span>
                                    </div>
                                    <div class="rating"><%# new string('★', (int)Eval("Rating")) + new string('☆', 5 - (int)Eval("Rating")) %></div>
                                    <div class="pre-line"><%#: Eval("Comment") %></div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>

                <div class="col-lg-4">
                    <div class="edu-card overflow-hidden sticky-card">
                        <asp:Image ID="imgThumb" runat="server" CssClass="course-thumb" AlternateText="" />
                        <div class="p-4">
                            <div class="h3 price-free mb-3">Miễn phí</div>
                            <ul class="list-unstyled text-muted mb-4">
                                <li class="mb-1">Tổng số bài học: <strong><asp:Label ID="lblLessons" runat="server" /></strong></li>
                                <li class="mb-1">Thời lượng: <strong><asp:Label ID="lblDuration" runat="server" /></strong></li>
                                <li>Cập nhật: <strong><asp:Label ID="lblUpdated" runat="server" /></strong></li>
                            </ul>

                            <!-- Khu vực đăng ký theo trạng thái người dùng -->
                            <asp:Panel ID="pnlGuest" runat="server" Visible="false">
                                <asp:HyperLink ID="hlLogin" runat="server" CssClass="btn btn-primary w-100" Text="Đăng nhập để đăng ký học" />
                            </asp:Panel>
                            <asp:Panel ID="pnlStudent" runat="server" Visible="false">
                                <asp:Panel ID="pnlEnrollMsg" runat="server" Visible="false" CssClass="alert alert-success py-2 small">
                                    <asp:Label ID="lblEnrollMsg" runat="server" />
                                </asp:Panel>
                                <asp:Button ID="btnEnroll" runat="server" Text="Đăng ký học miễn phí"
                                    CssClass="btn btn-primary w-100" OnClick="btnEnroll_Click" />
                                <asp:HyperLink ID="hlLearn" runat="server" CssClass="btn btn-success w-100"
                                    Text="Vào học" Visible="false" />
                            </asp:Panel>
                            <asp:Panel ID="pnlOther" runat="server" Visible="false" CssClass="text-muted small">
                                Chỉ tài khoản học viên mới đăng ký học được.
                            </asp:Panel>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
