<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Students.aspx.cs" Inherits="Mini_Student_Management_System.Students" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Students</title>
    <style>
        body{
            margin:0;
            font-family: Arial, sans-serif;
            background:#f3f6fb;
        }
        .wrap{
            min-height:100vh;
            display:flex;
            align-items:flex-start;
            justify-content:center;
            padding:24px;
        }
        .card{
            width:860px;
            background:#fff;
            border-radius:16px;
            padding:26px 26px;
            box-shadow: 0 10px 30px rgba(0,0,0,0.08);
        }
        .topRow{
            display:flex;
            justify-content:space-between;
            align-items:center;
            gap:12px;
            margin-bottom:10px;
        }
        .title{
            margin:0;
            font-size:28px;
            font-weight:800;
            color:#111827;
        }
        .welcome{
            color:#374151;
            font-weight:600;
        }
        .msg{
            margin:10px 0 0 0;
            font-size:14px;
            font-weight:700;
        }

        .sectionTitle{
            margin:22px 0 10px 0;
            font-size:18px;
            font-weight:800;
            color:#111827;
        }

        .formGrid{
            display:grid;
            grid-template-columns: 1fr 1fr 1fr;
            gap:12px;
            align-items:end;
        }
        .field label{
            display:block;
            margin:0 0 6px 0;
            font-size:13px;
            font-weight:700;
            color:#374151;
        }
        .input{
            width:100%;
            box-sizing:border-box;
            padding:11px 12px;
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
            padding:11px 14px;
            border:none;
            border-radius:12px;
            font-size:14px;
            font-weight:800;
            cursor:pointer;
        }
        .btnPrimary{
            background:#2563eb;
            color:#fff;
            width:100%;
        }
        .btnPrimary:hover{ background:#1d4ed8; }

        .divider{
            height:1px;
            background:#e5e7eb;
            margin:18px 0;
        }

        .grid{
            width:100%;
            border-collapse:collapse;
            margin-top:8px;
        }
        .grid th{
            text-align:left;
            background:#f8fafc;
            color:#111827;
            font-weight:800;
            padding:10px 12px;
            border-bottom:1px solid #e5e7eb;
        }
        .grid td{
            padding:10px 12px;
            border-bottom:1px solid #eef2f7;
        }
        .grid tr:hover td{
            background:#fafcff;
        }

        .linkEdit{
            color:#2563eb;
            font-weight:800;
            text-decoration:none;
        }
        .linkEdit:hover{ text-decoration:underline; }

        .btnDanger{
            background:#ef4444;
            color:#fff;
            padding:8px 12px;
            border-radius:10px;
            border:none;
            cursor:pointer;
            font-weight:800;
        }
        .btnDanger:hover{ background:#dc2626; }

        .muted{
            color:#6b7280;
            font-size:13px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="wrap">
            <div class="card">

                <div class="topRow">
                    <h2 class="title">Student Management</h2>
                    <div class="welcome">
                        <asp:Label ID="lblWelcome" runat="server" />
                    </div>
                </div>

                <asp:Label ID="lblMsg" runat="server" CssClass="msg" />

                <div class="divider"></div>

                <div class="sectionTitle">Add New Student</div>

                <div class="formGrid">
                    <div class="field">
                        <label>First Name</label>
                        <asp:TextBox ID="txtName" runat="server" CssClass="input" />
                    </div>

                    <div class="field">
                        <label>Last Name</label>
                        <asp:TextBox ID="txtSurname" runat="server" CssClass="input" />
                    </div>

                    <div class="field">
                        <label>Student ID</label>
                        <asp:TextBox ID="txtNumber" runat="server" CssClass="input" />
                    </div>

                    <div class="field" style="grid-column: 1 / span 3;">
                        <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="btn btnPrimary" OnClick="btnAdd_Click" />
                        <div class="muted" style="margin-top:8px;">Note: Student ID must be unique.</div>
                    </div>
                </div>

                <div class="divider"></div>

                <div class="sectionTitle">Student List</div>

                <asp:GridView ID="gvStudents" runat="server"
                    AutoGenerateColumns="false"
                    CssClass="grid"
                    GridLines="None"
                    DataKeyNames="Number"
                    OnRowEditing="gvStudents_RowEditing"
                    OnRowCancelingEdit="gvStudents_RowCancelingEdit"
                    OnRowUpdating="gvStudents_RowUpdating">

                    <Columns>
                        <asp:BoundField DataField="Name" HeaderText="Surname" />
                        <asp:BoundField DataField="Surname" HeaderText="First Name" />
                        <asp:BoundField DataField="Number" HeaderText="Student ID" ReadOnly="true" />

                        <asp:CommandField ShowEditButton="true" />

                        <asp:TemplateField HeaderText="Delete">
                            <ItemTemplate>
                                <asp:Button ID="btnDelete" runat="server"
                                    Text="Delete"
                                    CommandArgument='<%# Eval("Number") %>'
                                    OnClick="btnDelete_Click"
                                    CssClass="btnDanger" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>

            </div>
        </div>
    </form>
</body>
</html>