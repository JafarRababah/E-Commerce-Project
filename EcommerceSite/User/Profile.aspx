
<%@ Page Title="My Profile" Language="C#"
    MasterPageFile="~/User/User.Master"
    AutoEventWireup="true"
    CodeBehind="Profile.aspx.cs"
    Inherits="EcommerceSite.User.Profile" %>

<asp:Content ID="Content1"
    ContentPlaceHolderID="head"
    runat="server">

    <style>
        .profile-page {
            background: #f7f8fa;
            padding: 55px 0;
            min-height: 650px;
        }

        .profile-header {
            margin-bottom: 30px;
        }

        .profile-header h2 {
            font-weight: 700;
            color: #3d464d;
            margin-bottom: 8px;
        }

        .profile-header p {
            color: #888;
            margin: 0;
        }

        .profile-card {
            background: #fff;
            border-radius: 12px;
            padding: 30px;
            margin-bottom: 25px;
            box-shadow: 0 3px 18px rgba(0,0,0,.05);
            border: 1px solid #eee;
        }

        .section-heading {
            display: flex;
            align-items: center;
            border-bottom: 1px solid #eee;
            padding-bottom: 18px;
            margin-bottom: 25px;
        }

        .section-icon {
            width: 42px;
            height: 42px;
            background: #eaf2ff;
            color: #007bff;
            border-radius: 10px;
            display: flex;
            align-items: center;
            justify-content: center;
            margin-right: 15px;
            font-size: 18px;
        }

        .section-heading h4 {
            margin: 0;
            font-size: 19px;
            font-weight: 700;
            color: #3d464d;
        }

        .section-heading p {
            margin: 4px 0 0;
            color: #999;
            font-size: 13px;
        }

        .profile-label {
            color: #555;
            font-weight: 600;
            font-size: 14px;
            margin-bottom: 8px;
        }

        .profile-control {
            height: 46px;
            border: 1px solid #e5e5e5;
            border-radius: 7px;
            padding: 10px 14px;
            font-size: 14px;
            width: 100%;
        }

        .profile-control:focus {
            border-color: #007bff;
            box-shadow: 0 0 0 3px rgba(0,123,255,.08);
            outline: none;
        }

        .profile-control[readonly] {
            background: #f5f6f8;
            color: #888;
        }

        .profile-btn {
            padding: 11px 25px;
            border-radius: 7px;
            font-weight: 600;
            font-size: 14px;
        }

        .password-note {
            color: #999;
            font-size: 13px;
            margin-top: 5px;
        }

        @media(max-width:767px) {
            .profile-page {
                padding: 30px 0;
            }

            .profile-card {
                padding: 20px;
            }

            .profile-header h2 {
                font-size: 24px;
            }
        }
    </style>

</asp:Content>

<asp:Content ID="Content2"
    ContentPlaceHolderID="ContentPlaceHolder1"
    runat="server">

    <div class="profile-page">
        <div class="container">

            <!-- Page Header -->
            <div class="profile-header">
                <h2>
                    <i class="fas fa-user-circle text-primary mr-2"></i>
                    My Account
                </h2>
                <p>Manage your personal information and account security.</p>
            </div>

            <!-- Personal Information -->
            <div class="profile-card">

                <div class="section-heading">
                    <div class="section-icon">
                        <i class="fas fa-user"></i>
                    </div>
                    <div>
                        <h4>Personal Information</h4>
                        <p>Update your personal details.</p>
                    </div>
                </div>

                <asp:Label ID="lblMessage"
                    runat="server"
                    CssClass="d-block mb-3" />

                <div class="row">

                    <div class="col-md-6 form-group">
                        <label class="profile-label">Full Name</label>
                        <asp:TextBox ID="txtFullName"
                            runat="server"
                            CssClass="profile-control"
                            MaxLength="100" />
                    </div>

                    <div class="col-md-6 form-group">
                        <label class="profile-label">Username</label>
                        <asp:TextBox ID="txtUserName"
                            runat="server"
                            CssClass="profile-control"
                            ReadOnly="true" />
                    </div>

                    <div class="col-md-6 form-group">
                        <label class="profile-label">Email Address</label>
                        <asp:TextBox ID="txtEmail"
                            runat="server"
                            CssClass="profile-control"
                            TextMode="Email" />
                    </div>

                    <div class="col-md-6 form-group">
                        <label class="profile-label">Mobile Number</label>
                        <asp:TextBox ID="txtMobile"
                            runat="server"
                            CssClass="profile-control" />
                    </div>

                    <div class="col-md-6 form-group">
                        <label class="profile-label">Address</label>
                        <asp:TextBox ID="txtAddress"
                            runat="server"
                            CssClass="profile-control" />
                    </div>

                    <div class="col-md-6 form-group">
                        <label class="profile-label">Post Code</label>
                        <asp:TextBox ID="txtPostCode"
                            runat="server"
                            CssClass="profile-control" />
                    </div>

                </div>

                <div class="text-right mt-3">
                    <asp:Button ID="btnUpdate"
                        runat="server"
                        Text="Save Changes"
                        CssClass="btn btn-primary profile-btn"
                        OnClick="btnUpdate_Click" />
                </div>

            </div>

            <!-- Change Password -->
            <div class="profile-card">

                <div class="section-heading">
                    <div class="section-icon">
                        <i class="fas fa-lock"></i>
                    </div>
                    <div>
                        <h4>Change Password</h4>
                        <p>Keep your account secure by updating your password.</p>
                    </div>
                </div>

                <asp:Label ID="lblPasswordMessage"
                    runat="server"
                    CssClass="d-block mb-3" />

                <div class="row">

                    <div class="col-md-6 form-group">
                        <label class="profile-label">Current Password</label>
                        <asp:TextBox ID="txtCurrentPassword"
                            runat="server"
                            TextMode="Password"
                            CssClass="profile-control"
                            placeholder="Enter current password" />
                    </div>

                    <div class="col-md-6 form-group">
                        <label class="profile-label">New Password</label>
                        <asp:TextBox ID="txtNewPassword"
                            runat="server"
                            TextMode="Password"
                            CssClass="profile-control"
                            placeholder="Enter new password" />

                        <asp:RequiredFieldValidator
                            ID="rfvNewPassword"
                            runat="server"
                            ControlToValidate="txtNewPassword"
                            ErrorMessage="New password is required."
                            CssClass="text-danger"
                            Display="Dynamic"
                            ValidationGroup="ChangePassword" />

                        <div class="password-note">
                            Minimum 8 characters.
                        </div>
                    </div>

                    <div class="col-md-6 form-group">
                        <label class="profile-label">Confirm New Password</label>
                        <asp:TextBox ID="txtConfirmPassword"
                            runat="server"
                            TextMode="Password"
                            CssClass="profile-control"
                            placeholder="Confirm new password" />

                        <asp:CompareValidator
                            ID="cvConfirmPassword"
                            runat="server"
                            ControlToValidate="txtConfirmPassword"
                            ControlToCompare="txtNewPassword"
                            ErrorMessage="Passwords do not match."
                            CssClass="text-danger"
                            Display="Dynamic"
                            ValidationGroup="ChangePassword" />
                    </div>

                </div>

                <div class="mt-3">
                    <asp:Button ID="btnChangePassword"
                        runat="server"
                        Text="Update Password"
                        CssClass="btn btn-primary profile-btn"
                        OnClick="btnChangePassword_Click"
                        ValidationGroup="ChangePassword" />
                </div>

            </div>

        </div>
    </div>

</asp:Content>
