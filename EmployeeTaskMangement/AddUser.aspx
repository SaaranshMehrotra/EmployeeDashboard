<%@ Page Title="" Language="C#" MasterPageFile="~/master.Master" AutoEventWireup="true" CodeBehind="AddUser.aspx.cs" Inherits="EmployeeTaskMangement.AddUser" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager> 

            <!-- Name -->
        <div class="form-group">
          <label>User Name</label>
          <asp:TextBox ID="txtname" runat="server" CssClass="form-control" Placeholder="Enter client name"></asp:TextBox>
        </div>

        <!-- email -->
    <label>Email</label>
        <asp:TextBox ID="txtemail" 
    runat="server" 
    CssClass="form-control" 
    Placeholder="Enter Email" 
    TextMode="Email">
</asp:TextBox>

      <div class="form-group">
        <label>Password</label>
        <asp:TextBox ID="txtpassword" runat="server" CssClass="form-control" TextMode="Password" ></asp:TextBox>
</div> 
      
            <!-- Buttons -->

      <div>
    <asp:Button ID="btnSubmit" runat="server" Text="Save"
        CssClass="btn btn-primary mr-2"
        Onclick="btnSubmit_Click"
        style="padding:12px 30px; font-size:16px; width:100%;" />
</div>




</asp:Content>
