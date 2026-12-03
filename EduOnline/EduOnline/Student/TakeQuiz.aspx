<%@ Page Title="Làm bài kiểm tra - EduOnline" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeBehind="TakeQuiz.aspx.cs" Inherits="EduOnline.Student.TakeQuiz" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="container py-5 text-center">
        <h1 class="h4"><asp:Label ID="lblError" runat="server" /></h1>
        <a href="~/Student/MyQuizzes.aspx" runat="server" class="btn btn-primary mt-3">Về danh sách bài kiểm tra</a>
    </asp:Panel>

    <asp:Panel ID="pnlQuiz" runat="server">
        <!-- Thanh thời gian cố định -->
        <div class="bg-dark text-white py-2 sticky-top" style="top:62px; z-index:900;">
            <div class="container d-flex justify-content-between align-items-center">
                <div class="fw-semibold"><asp:Label ID="lblQuizName" runat="server" /></div>
                <div>Thời gian còn lại: <span id="timer" class="badge bg-warning text-dark fs-6"
                    data-seconds="<%= RemainingSeconds %>">--:--</span></div>
            </div>
        </div>

        <div class="container py-4" style="max-width:860px;">
            <p class="text-muted"><asp:Label ID="lblInfo" runat="server" /></p>

            <asp:Repeater ID="rptQuestions" runat="server" OnItemDataBound="rptQuestions_ItemDataBound">
                <ItemTemplate>
                    <div class="edu-card p-4 mb-3">
                        <div class="fw-semibold mb-3">
                            Câu <%# Container.ItemIndex + 1 %>
                            <span class="badge bg-primary-subtle text-primary-emphasis"><%#: EduOnline.Helpers.InputHelper.ScoreText(Eval("Points")) %> điểm</span>
                            <div class="pre-line mt-1"><%#: Eval("QuestionContent") %></div>
                        </div>
                        <asp:Repeater ID="rptAnswers" runat="server">
                            <ItemTemplate>
                                <div class="form-check mb-2">
                                    <input class="form-check-input" type="radio" name='q_<%# Eval("QuestionID") %>'
                                           id='a_<%# Eval("AnswerID") %>' value='<%# Eval("AnswerID") %>' />
                                    <label class="form-check-label" for='a_<%# Eval("AnswerID") %>'><%#: Eval("AnswerContent") %></label>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </ItemTemplate>
            </asp:Repeater>

            <div class="text-center my-4">
                <asp:Button ID="btnSubmit" runat="server" Text="Nộp bài" CssClass="btn btn-primary btn-lg px-5"
                    OnClientClick="return window.autoSubmit || confirm('Bạn chắc chắn muốn nộp bài? Sau khi nộp sẽ không sửa được.');"
                    OnClick="btnSubmit_Click" />
                <div class="form-text mt-2">Câu bỏ trống sẽ không được tính điểm. Bài sẽ tự động nộp khi hết giờ.</div>
            </div>
        </div>

        <script>
            (function () {
                var el = document.getElementById('timer');
                if (!el) return;
                var left = parseInt(el.getAttribute('data-seconds'), 10) || 0;
                var btn = document.getElementById('<%= btnSubmit.ClientID %>');

                function fmt(s) {
                    var m = Math.floor(s / 60), r = s % 60;
                    return (m < 10 ? '0' : '') + m + ':' + (r < 10 ? '0' : '') + r;
                }
                function tick() {
                    el.textContent = fmt(Math.max(left, 0));
                    if (left <= 60) el.className = 'badge bg-danger fs-6';
                    if (left <= 0) {
                        window.autoSubmit = true;   // hết giờ: tự nộp, không hỏi xác nhận
                        if (btn) btn.click();
                        return;
                    }
                    left--;
                    setTimeout(tick, 1000);
                }
                tick();
            })();
        </script>
    </asp:Panel>
</asp:Content>
