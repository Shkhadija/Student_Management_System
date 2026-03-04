<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="Mini_Student_Management_System.Register" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Register</title>
    <style>
        body{
            margin:0;
            font-family: Arial, sans-serif;
            background:#f3f6fb;
        }
        .wrap{
            min-height:100vh;
            display:flex;
            align-items:center;
            justify-content:center;
            padding:24px;
        }
        .card{
            width:420px;
            background:#fff;
            border-radius:16px;
            padding:28px 26px;
            box-shadow: 0 10px 30px rgba(0,0,0,0.08);
        }
        .title{
            margin:0 0 18px 0;
            text-align:center;
            font-size:28px;
            font-weight:800;
            color:#111827;
        }
        .label{
            display:block;
            margin:14px 0 6px;
            font-size:14px;
            color:#374151;
            font-weight:700;
        }
        .input{
            width:100%;
            box-sizing:border-box;
            padding:12px 14px;
            border:1px solid #d1d5db;
            border-radius:12px;
            outline:none;
            font-size:14px;
        }
        .input:focus{
            border-color:#2563eb;
            box-shadow: 0 0 0 4px rgba(37,99,235,0.12);
        }
        .btn{
            width:100%;
            margin-top:16px;
            padding:12px 14px;
            border:none;
            border-radius:12px;
            font-size:15px;
            font-weight:800;
            cursor:pointer;
        }
        .btnPrimary{
            background:#2563eb;
            color:#fff;
        }
        .btnPrimary:hover{
            background:#1d4ed8;
        }
        .msg{
            margin-top:10px;
            text-align:center;
            font-size:14px;
            font-weight:700;
            color:#dc2626;
        }
        .helper{
            margin-top:16px;
            text-align:center;
            font-size:13px;
            color:#6b7280;
        }
        .linkBtn{
            display:inline-block;
            margin-top:10px;
            padding:10px 14px;
            border-radius:12px;
            border:1px solid #c7d2fe;
            color:#2563eb;
            font-weight:800;
            background:#fff;
            text-decoration:none;
        }
        .linkBtn:hover{
            background:#eef2ff;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="wrap">
            <div class="card">

                <h2 class="title">Create Account</h2>

                <label class="label">Username</label>
                <asp:TextBox ID="txtUsername" runat="server" CssClass="input" />

                <label class="label">Password</label>
                <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="input" />

                <label class="label">Email</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="input" />

                <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn btnPrimary" OnClick="btnRegister_Click" />

                <asp:Label ID="lblMessage" runat="server" CssClass="msg" />

                <div class="helper">Already have an account?</div>
                <a class="linkBtn" href="Login.aspx">Go to login</a>

            </div>
        </div>
    </form>
</body>
</html>