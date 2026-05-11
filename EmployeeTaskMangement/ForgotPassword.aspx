<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="ForgotPassword.aspx.cs"
    Inherits="EmployeeTaskMangement.ForgotPassword" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">

    <title>Forgot Password</title>

    <!-- Bootstrap -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css"
        rel="stylesheet" />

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

</head>

<body>

    <form id="form1" runat="server">

        <!-- ScriptManager -->
        <asp:ScriptManager ID="ScriptManager1"
            runat="server">
        </asp:ScriptManager>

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

    </form>

</body>

</html>