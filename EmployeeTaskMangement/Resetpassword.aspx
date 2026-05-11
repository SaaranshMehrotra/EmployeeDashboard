<%@ Page Title="" Language="C#" MasterPageFile="~/master.Master" AutoEventWireup="true" CodeBehind="Resetpassword.aspx.cs" Inherits="EmployeeTaskMangement.Resetpassword" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

       <!-- ScriptManager -->
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

    <!-- SweetAlert -->
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

<style>

    body {
        background: #eef2f7;
        font-family: 'Segoe UI';
    }

    .reset-container {
        width: 100%;
        max-width: 420px;

        /* Top Navbar ke niche */
        margin: 30px auto;
    }

    .reset-card {
        background: #fff;
        border-radius: 18px;
        overflow: hidden;
        border: none;
    }

    .reset-top {
        background: linear-gradient(135deg, #dc3545, #ff4d6d);
        padding: 28px 20px;
        text-align: center;
        color: white;
    }

    .reset-top h2 {
        font-size: 26px;
        font-weight: 700;
        margin-bottom: 6px;
    }

    .reset-top p {
        margin: 0;
        opacity: 0.9;
        font-size: 14px;
    }

    .reset-body {
        padding: 30px;
    }

    .reset-body label {
        font-weight: 600;
        margin-bottom: 8px;
        display: block;
        color: #333;
    }

    .form-control {
        height: 48px;
        border-radius: 10px;
        border: 1px solid #dcdcdc;
        padding-left: 15px;
        box-shadow: none !important;
    }

    .form-control:focus {
        border-color: #dc3545;
    }

    .btn-reset {
        height: 48px;
        border-radius: 10px;
        font-size: 16px;
        font-weight: 600;
        margin-top: 10px;
    }

    .back-login {
        text-align: center;
        margin-top: 18px;
    }

    .back-login a {
        text-decoration: none;
        color: #dc3545;
        font-weight: 600;
    }

</style>

<div class="container">

    <div class="reset-container">

        <div class="card shadow reset-card">

            <!-- Header -->
            <div class="reset-top">

                <h2>Forgot Password</h2>

                <p>
                    Reset your account password
                </p>

            </div>

            <!-- Body -->
            <div class="reset-body">

                <!-- Email -->
                <div class="mb-4">

                    <label>Email Address</label>

                    <asp:TextBox ID="txtEmail"
                        runat="server"
                        CssClass="form-control"
                        Placeholder="Enter your email">
                    </asp:TextBox>

                </div>

                <!-- Password -->
                <div class="mb-4">

                    <label>New Password</label>

                    <asp:TextBox ID="txtPassword"
                        runat="server"
                        CssClass="form-control"
                        TextMode="Password"
                        Placeholder="Enter new password">
                    </asp:TextBox>

                </div>

                <!-- Button -->
                <asp:Button ID="btnReset"
                    runat="server"
                    Text="Reset Password"
                    CssClass="btn btn-danger btn-reset w-100"
                    OnClick="btnReset_Click" />

                <!-- Back -->
                <div class="back-login">

                    <a href="Login.aspx">
                        ← Back To Login
                    </a>

                </div>

            </div>

        </div>

    </div>

</div>


</asp:Content>
