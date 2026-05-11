<%@ Page Title="" Language="C#" MasterPageFile="~/master.Master" AutoEventWireup="true" CodeBehind="Worktracker.aspx.cs" Inherits="EmployeeTaskMangement.Worktracker" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

         <asp:Repeater ID="rptTasks" runat="server">
    <HeaderTemplate>
        <div class="table-responsive pt-3">
        <table class="table table-bordered">
            <thead>
                <tr>
                    <th>SR No</th>
                    <th>Client Name</th>
                    <th>Assigned To</th>
                    <th>Work Type</th>
                    <th>Status</th>
                    <th>Work Allotted</th>
                    <th>Est. Time</th>
                    <th>Est. Review Time</th>
                    <th>Priority</th>
                    <th>Deadline</th>
                    <th>Work Description</th>
                    <th>Remarks</th>
                    <th>Action</th>
                </tr>
            </thead>
            <tbody>
    </HeaderTemplate>

    <ItemTemplate>
        <tr>
            <td><%# Container.ItemIndex + 1 %></td>
            <td><%# Eval("Client") %></td>
            <td><%# Eval("AssignedTo") %></td>
            <td><%# Eval("WorkType") %></td>
            <td><%# Eval("Status") %></td>
            <td><%# Eval("WorkAllotted") == DBNull.Value ? "" : 
                Convert.ToDateTime(Eval("WorkAllotted")).ToString("dd-MM-yyyy") %></td>
            <td><%# Eval("EstimatedTimeMinutes") %></td>
            <td><%# Eval("EstimatedReviewTimeMinutes") %></td>
            <td>
                <span class='<%# 
                    Eval("Priority") == null ? "badge bg-secondary" :
                    Eval("Priority").ToString().Trim().ToLower() == "high"   ? "badge bg-danger" :
                    Eval("Priority").ToString().Trim().ToLower() == "medium" ? "badge bg-warning" :
                    "badge bg-success" %>'>
                    <%# Eval("Priority") %>
                </span>
            </td>
            <td><%# Eval("Deadline", "{0:dd-MM-yyyy}") %></td>
            <td><%# Eval("WorkDescription") %></td>
            <td><%# Eval("Remark") ?? "" %></td>
            <td>
                <%-- ✅ Edit: visible to everyone --%>
                <asp:LinkButton ID="btnEdit" runat="server"
                    CssClass="btn btn-sm btn-primary"
                    CommandArgument='<%# Eval("Id") %>'
                    OnClick="btnEdit_Click">
                    Edit
                </asp:LinkButton>

                <%-- 🔴 Delete: Admin only --%>
              <asp:LinkButton ID="btnDelete" runat="server"
    CssClass="btn btn-sm btn-danger"
    CommandArgument='<%# Eval("Id") %>'
    OnClick="btnDelete_Click"
    OnClientClick="return confirmDelete(this);"
    Visible='<%# Session["Role"] != null && Session["Role"].ToString() == "Admin" %>'>

    <i class="mdi mdi-delete"></i> Delete

</asp:LinkButton>

                <asp:HiddenField ID="hfId" runat="server" />
                <asp:Label ID="lblId" runat="server"
                    Text='<%# Eval("Id") %>' Visible="false" />
            </td>
        </tr>
    </ItemTemplate>

    <FooterTemplate>
            </tbody>
        </table>
        </div>
    </FooterTemplate>
</asp:Repeater>


</asp:Content>
