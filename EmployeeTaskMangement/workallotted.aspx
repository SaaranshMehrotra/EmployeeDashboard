<%@ Page Title="" Language="C#" MasterPageFile="~/master.Master" AutoEventWireup="true" CodeBehind="workallotted.aspx.cs" Inherits="EmployeeTaskMangement.workallotted" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

   <div class="col-12 grid-margin stretch-card">
  <div class="card">
    <div class="card-body">
      <h4 class="card-title">Work Allocation</h4>
      <p class="card-description">Assign and manage tasks</p>

   

        <!-- Client Name -->
        <div class="form-group">
          <label>Client</label>
          <asp:TextBox ID="txtClient" runat="server" CssClass="form-control" Placeholder="Enter client name"></asp:TextBox>
        </div>

        <!-- Work Type -->
       <div class="form-group">
  <label>Work Type</label>
  <asp:DropDownList ID="ddlWorkType" runat="server" CssClass="form-control">
      <asp:ListItem Text="Select Work Type" Value="" />

      <asp:ListItem Text="Audit" Value="Audit" />
      <asp:ListItem Text="GST Return Filing" Value="GST Return Filing" />
      <asp:ListItem Text="Income Tax Return" Value="Income Tax Return" />
      <asp:ListItem Text="TDS Filing" Value="TDS Filing" />
      <asp:ListItem Text="Accounting / Bookkeeping" Value="Accounting" />
      <asp:ListItem Text="ROC Compliance" Value="ROC Compliance" />
      <asp:ListItem Text="Company Registration" Value="Company Registration" />
      <asp:ListItem Text="Tax Planning" Value="Tax Planning" />
      <asp:ListItem Text="Consultation" Value="Consultation" />
  </asp:DropDownList>
</div>

        <!-- Description -->
        <div class="form-group">
          <label>Work Description</label>
          <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4"></asp:TextBox>
        </div>

        <!-- Assigned To -->
        <div class="form-group">
          <label>Assign To</label>
          <asp:DropDownList ID="ddlEmployee" runat="server" CssClass="form-control">
              <asp:ListItem Text="Select Employee" Value="" />
          </asp:DropDownList>
        </div>

        <asp:HiddenField ID="hfId" runat="server" />

        <!-- Date Allotted -->
        <div class="form-group">
          <label>Date Allotted</label>
          <asp:TextBox ID="txtDateAllotted" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
        </div>

        <!-- Deadline -->
        <div class="form-group">
          <label>Deadline</label>
          <asp:TextBox ID="txtDeadline" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
        </div>

        <!-- Status -->
        <div class="form-group">
          <label>Status</label>
          <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control">
              <asp:ListItem Text="Pending" />
              <asp:ListItem Text="In Progress" />
              <asp:ListItem Text="Completed" />
          </asp:DropDownList>
        </div>

        <!-- Completion % -->
        <div class="form-group">
          <label>Completion (%)</label>
          <asp:TextBox ID="txtCompletion" runat="server" CssClass="form-control" Placeholder="0 - 100"></asp:TextBox>
        </div>

        <div class="form-group">
  <label>Priority</label>
  <asp:DropDownList ID="ddlPriority" runat="server" CssClass="form-control">
      <asp:ListItem Text="Select Priority" Value="" />
      <asp:ListItem Text="Low" Value="Low" />
      <asp:ListItem Text="Medium" Value="Medium" />
      <asp:ListItem Text="High" Value="High" />
  </asp:DropDownList>
</div>

        <!-- Estimated Time -->
        <div class="form-group">
          <label>Estimated Time (Minutes)</label>
          <asp:TextBox ID="txtEstimatedTimeMinutes" runat="server" CssClass="form-control"></asp:TextBox>
        </div>
<div class="form-group">
    <label>Estimated Review Time (Minutes)</label>
    <asp:TextBox ID="txtEstimatedReviewTimeMinutes" runat="server" CssClass="form-control"></asp:TextBox>
</div>
        <div>
        <label>Remark</label>
      <asp:TextBox ID="txtremark" runat="server" CssClass="form-control"></asp:TextBox>
        </div>

        <!-- Buttons -->

      <div>
    <asp:Button ID="btnSubmit" runat="server" Text="Save"
        CssClass="btn btn-primary mr-2"
        OnClick="btnSubmit_Click"
        style="padding:12px 30px; font-size:16px; width:100%;" />
</div>


        <br />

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
                    <th> Work Description</th>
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
                <asp:LinkButton ID="btnEdit" runat="server"
    CssClass="btn btn-sm btn-primary"
    CommandArgument='<%# Eval("Id") %>'
   onclick="btnEdit_Click">
    Edit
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
     
    </div>
  </div>
</div>

</asp:Content>
