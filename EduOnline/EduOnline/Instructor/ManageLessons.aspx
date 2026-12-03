<%@ Page Title="Bài giảng - Giảng viên" Language="C#" MasterPageFile="~/InstructorMaster.master" AutoEventWireup="true" CodeBehind="ManageLessons.aspx.cs" Inherits="EduOnline.Instructor.ManageLessons" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-between align-items-start flex-wrap gap-2 mb-4">
        <div>
            <h1 class="h3 mb-1">Bài giảng video</h1>
            <div class="text-muted">
                Khóa học: <asp:Label ID="lblCourseName" runat="server" CssClass="fw-semibold" /> ·
                Chương: <asp:Label ID="lblSectionName" runat="server" CssClass="fw-semibold" />
            </div>
        </div>
        <asp:HyperLink ID="hlBack" runat="server" CssClass="btn btn-outline-secondary" Text="← Danh sách chương" />
    </div>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" CssClass="alert alert-success">
        <asp:Label ID="lblMessage" runat="server" />
    </asp:Panel>

    <div class="row g-4">
        <!-- Form thêm / sửa bài giảng -->
        <div class="col-lg-5">
            <div class="edu-card p-4">
                <h2 class="h5 mb-3"><asp:Label ID="lblFormTitle" runat="server" Text="Thêm bài giảng" /></h2>
                <asp:HiddenField ID="hfId" runat="server" Value="0" />

                <div class="mb-3">
                    <label class="form-label" for="<%= txtTitle.ClientID %>">Tiêu đề bài giảng</label>
                    <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" MaxLength="200" />
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtTitle" Display="Dynamic"
                        ValidationGroup="Les" CssClass="text-danger small" ErrorMessage="Vui lòng nhập tiêu đề." />
                </div>
                <div class="mb-3">
                    <label class="form-label" for="<%= txtVideoUrl.ClientID %>">Đường dẫn video</label>
                    <asp:TextBox ID="txtVideoUrl" runat="server" CssClass="form-control" MaxLength="1000"
                        placeholder="https://www.youtube.com/watch?v=..." />
                    <div class="form-text">Hỗ trợ liên kết https của YouTube, Vimeo hoặc tệp .mp4 / .webm / .ogg.</div>
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="txtVideoUrl" Display="Dynamic"
                        ValidationGroup="Les" CssClass="text-danger small" ErrorMessage="Vui lòng nhập đường dẫn video." />
                </div>
                <div class="row g-2 mb-3">
                    <div class="col-6">
                        <label class="form-label" for="<%= txtMinutes.ClientID %>">Thời lượng (phút)</label>
                        <asp:TextBox ID="txtMinutes" runat="server" CssClass="form-control" MaxLength="3" Text="0" />
                    </div>
                    <div class="col-6">
                        <label class="form-label" for="<%= txtSeconds.ClientID %>">(giây)</label>
                        <asp:TextBox ID="txtSeconds" runat="server" CssClass="form-control" MaxLength="2" Text="0" />
                    </div>
                </div>
                <div class="mb-3">
                    <label class="form-label" for="<%= txtDescription.ClientID %>">Mô tả (không bắt buộc)</label>
                    <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" MaxLength="5000" />
                </div>
                <asp:Button ID="btnSave" runat="server" Text="Lưu bài giảng" CssClass="btn btn-primary" ValidationGroup="Les" OnClick="btnSave_Click" />
                <asp:Button ID="btnCancel" runat="server" Text="Hủy" CssClass="btn btn-outline-secondary" Visible="false"
                    CausesValidation="false" OnClick="btnCancel_Click" />
            </div>
        </div>

        <!-- Danh sách bài giảng -->
        <div class="col-lg-7">
            <div class="edu-card p-3">
                <div class="table-responsive">
                    <table class="table table-edu align-middle mb-0">
                        <thead>
                            <tr><th style="width:40px;">#</th><th>Bài giảng</th><th>Video</th><th>Thời lượng</th><th class="text-end">Thao tác</th></tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptLessons" runat="server" OnItemCommand="rptLessons_ItemCommand">
                                <ItemTemplate>
                                    <tr>
                                        <td><%# Container.ItemIndex + 1 %></td>
                                        <td style="min-width:160px;" class="fw-semibold"><%#: Eval("LessonTitle") %></td>
                                        <td>
                                            <span class="badge bg-secondary-subtle text-secondary-emphasis"><%#: EduOnline.Helpers.VideoHelper.KindName(Eval("VideoURL")) %></span>
                                            <a href='<%# EduOnline.Helpers.VideoHelper.SafeLink(Eval("VideoURL")) %>' target="_blank"
                                               rel="noopener noreferrer" class="small">Mở</a>
                                        </td>
                                        <td><%#: EduOnline.Helpers.FormatHelper.ClockTime(Eval("DurationSeconds")) %></td>
                                        <td class="text-end text-nowrap">
                                            <asp:LinkButton runat="server" CommandName="up" CommandArgument='<%# Eval("LessonID") %>'
                                                CssClass="btn btn-sm btn-outline-secondary" ToolTip="Lên">↑</asp:LinkButton>
                                            <asp:LinkButton runat="server" CommandName="down" CommandArgument='<%# Eval("LessonID") %>'
                                                CssClass="btn btn-sm btn-outline-secondary" ToolTip="Xuống">↓</asp:LinkButton>
                                            <asp:LinkButton runat="server" CommandName="edit" CommandArgument='<%# Eval("LessonID") %>'
                                                CssClass="btn btn-sm btn-outline-primary">Sửa</asp:LinkButton>
                                            <asp:LinkButton runat="server" CommandName="delete" CommandArgument='<%# Eval("LessonID") %>'
                                                OnClientClick="return confirm('Xóa bài giảng này? Tiến độ học của học viên với bài này cũng bị xóa.');"
                                                CssClass="btn btn-sm btn-outline-danger">Xóa</asp:LinkButton>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
                <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="text-center text-muted py-4">
                    Chương này chưa có bài giảng nào.
                </asp:Panel>
            </div>
        </div>
    </div>
</asp:Content>
