<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="EmployeeTaskMangement.login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Login - Task Manager</title>

    <!-- Bootstrap -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />

    <!-- Icons -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap-icons/font/bootstrap-icons.css" rel="stylesheet" />

    <style>
        body {
            background: linear-gradient(135deg, #4e73df, #1cc88a);
            height: 100vh;
        }

        .login-container {
            height: 100vh;
        }

        .login-card {
            width: 100%;
            max-width: 400px;
            border-radius: 12px;
            padding: 30px;
            background: #fff;
            box-shadow: 0 10px 25px rgba(0,0,0,0.2);
        }

        .login-title {
            font-weight: 600;
        }

        .form-control {
            border-radius: 8px;
        }

        .btn-login {
            border-radius: 8px;
            font-weight: 500;
        }
    </style>
</head>

<body>
<form id="form1" runat="server">

    <div class="container d-flex justify-content-center align-items-center login-container">

        <div class="login-card">

            <div class="text-center mb-4">
                <i class="bi bi-person-circle" style="font-size: 50px; color:#4e73df;"></i>
                <h4 class="login-title mt-2">Welcome Back</h4>
                <p class="text-muted">Login to your account</p>
            </div>


            
            <div class="mb-3">
    <label class="form-label">Email</label>
    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" Value="admin@gmail.com" Placeholder="Enter email"></asp:TextBox>
</div>

            <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>

            <!-- Role Dropdown -->
    <%-- <div class="mb-3">
        <label class="form-label">Login As</label>
        <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-control">
        <asp:ListItem Text="Select Role" Value="" />
        <asp:ListItem Text="Admin" Value="Admin" />
        <asp:ListItem Text="Staff" Value="Staff" />
      </asp:DropDownList>
   </div>--%>

            <!-- Password -->
            <div class="mb-3">
                <label class="form-label">Password</label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" Value="123" Placeholder="Enter password"></asp:TextBox>
            </div>

            <!-- Login Button -->
            <asp:Button ID="btnLogin" runat="server" Text="Login" 
                CssClass="btn btn-primary w-100 btn-login" OnClick ="btnLogin_Click"/>

            <!-- Error -->
            <asp:Label ID="lblError" runat="server" CssClass="text-danger mt-2 d-block text-center"></asp:Label>

            <!-- Extra Links -->
            <div class="text-center mt-3">
                <small class="text-muted">Don't have an account? <a href="ForgotPassword.aspx">ForgotPassword</a></small>
            </div>

        </div>

    </div>

</form>
</body>
</html>