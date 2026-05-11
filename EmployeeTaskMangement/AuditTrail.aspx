<%@ Page Title="" Language="C#" MasterPageFile="~/master.Master" AutoEventWireup="true" CodeBehind="AuditTrail.aspx.cs" Inherits="EmployeeTaskMangement.AuditTrail" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:Repeater ID="rptAudit" runat="server">
    <HeaderTemplate>
        <table class="table table-bordered table-striped">
            <thead style="background-color:#343a40;color:white;">
                <tr>
                    <th>Task ID</th>
                    <th>Client</th>
                    <th>Action</th>
                    <th>User</th>
                    <th>Date</th>
                    <th>Description</th>
                </tr>
            </thead>
            <tbody>
    </HeaderTemplate>

    <ItemTemplate>
        <tr>
            <td><%# Eval("TaskId") %></td>
            <td><%# Eval("Client") %></td>

            <!-- 🎯 Action Badge -->
            <td>
                <span class='<%# GetActionClass(Eval("ActionType")) %>'>
                    <%# Eval("ActionType") %>
                </span>
            </td>

            <td><%# Eval("ChangedByName") %></td>

            <td>
                <%# Convert.ToDateTime(Eval("ChangeDate")).ToString("dd MMM yyyy hh:mm tt") %>
            </td>

            <td><%# Eval("Description") %></td>



        </tr>
    </ItemTemplate>

    <FooterTemplate>
            </tbody>
        </table>
    </FooterTemplate>
</asp:Repeater>

    <style>

.table {
    width: 100%;
    border-collapse: collapse;
}

.table th, .table td {
    padding: 10px;
    text-align: left;
}

.badge {
    padding: 5px 10px;
    border-radius: 5px;
    color: white;
    font-size: 12px;
}

.badge-insert { background-color: #28a745; }
.badge-update { background-color: #ffc107; color:white; }
.badge-delete { background-color: #dc3545; }
</style>

</asp:Content>
