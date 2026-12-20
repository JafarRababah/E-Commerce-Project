
<%@ Page Title="Login" Language="C#"
    MasterPageFile="~/User/User.Master"
    AutoEventWireup="true"
    CodeBehind="Login.aspx.cs"
    Inherits="EcommerceSite.User.Login" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <style>
        .login-container {
            max-width: 430px;
            margin: 70px auto;
            background: white;
            padding: 35px;
            border-radius: 12px;
            box-shadow: 0 5px 25px rgba(0,0,0,.08);
        }

        .login-title {
            text-align: center;
            margin-bottom: 25px;
            font-weight: bold;
        }

        .login-btn {
            width: 100%;
            background: #2874f0;
            color: white;
            font-weight: bold;
        }

        .login-btn:hover {
            background: #1558c0;
            color: white;
        }
    </style>

</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="container">

        <div class="login-container">

            <h3 class="login-title">Welcome Back</h3>

            <p class="text-center text-muted">
                Sign in to your account
            </p>

            <div class="form-group">
                <label>Username</label>

                <asp:TextBox ID="txtUserName"
                    runat="server"
                    CssClass="form-control"
                    placeholder="Enter your username"
                    MaxLength="100" />
            </div>

            <div class="form-group">
                <label>Password</label>

                <asp:TextBox ID="txtPassword"
                    runat="server"
                    TextMode="Password"
                    CssClass="form-control"
                    placeholder="Enter your password"
                    MaxLength="100" />
            </div>

            <asp:Label ID="lblMessage"
                runat="server"
                CssClass="text-danger d-block mb-3" />

            <asp:Button ID="btnLogin"
                runat="server"
                Text="Login"
                CssClass="btn login-btn"
                OnClick="btnLogin_Click" />

            <hr />

            <p class="text-center mb-0">
                Don't have an account?
                <a href="Registration.aspx">Register</a>
            </p>

        </div>

    </div>

</asp:Content>
