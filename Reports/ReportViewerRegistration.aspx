<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReportViewerRegistration.aspx.cs" Inherits="Property_Management_System.Reports.ReportViewerRegistration" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Registration Report Viewer</title>
    <style>
      body {
            font-family: 'Public Sans', sans-serif;
            margin: 10px; 
            padding: 10px; 
            background-color: #f8f9fa;
        }

        .navbar {
            background-color: #007bff;
            padding: 10px;
            margin: 10px;
            text-align: left;
            margin-bottom: 20px;
        }

        .navbar a {
            color: #fff;
            text-decoration: none;
            margin-right: 20px;
            font-size: 16px;
        }

        .container {
            max-width: 900px;
            margin: 20px auto;
            padding: 20px;
            background-color: #ffffff;
            box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);
            border-radius: 5px;
            text-align: center;
        }

        .date-filter {
            display: flex;
            gap: 10px;
            justify-content: center;
            align-items: center;
            margin-bottom: 20px;
        }

        .date-filter label {
            display: block;
            margin-right: 5px;
            color: #555;
        }

        .date-filter input {
            width: 150px;
            padding: 8px;
            border: 1px solid #ccc;
            border-radius: 4px;
            box-sizing: border-box;
            transition: border-color 0.3s ease;
        }

        .chk-active-container {
            display: flex;
            align-items: center;
            margin-left: 0; 
        }

        .chk-active-container label {
            margin-left: 0px;
            color: #555;
        }

        .btn-filter {
            background-color: #007bff;
            color: #fff;
            border: none;
            padding: 10px 20px;
            border-radius: 4px;
            cursor: pointer;
            transition: background-color 0.3s ease;
        }

        .report-container {
            text-align: center;
        }
    </style>
</head>
<body>
     <div class="navbar">
        <a href="../Home">Home</a>
    </div>
    <div class="container">
        <h1>Registration Report Viewer</h1>
        <form id="form1" runat="server">
            <div class="date-filter">
                <label for="startDate">Start Date:</label>
                <asp:TextBox ID="startDateTextBox" runat="server" TextMode="Date"></asp:TextBox>

                <label for="endDate">End Date:</label>
                <asp:TextBox ID="endDateTextBox" runat="server" TextMode="Date"></asp:TextBox>

                <div class="chk-active-container">
                    <asp:CheckBox ID="chkActiveFilter" runat="server" />
                    <label for="chkActiveFilter">Active</label>
                </div>

                <asp:Button ID="btnFilter" runat="server" CssClass="btn-filter" Text="Filter" OnClick="btnFilter_Click" />
            </div>

            <asp:ScriptManager runat="server"></asp:ScriptManager>

            <div class="report-container">
                <rsweb:ReportViewer ID="ReportViewer4" runat="server" Height="8in" Width="8in" ShowFindControls="False"></rsweb:ReportViewer>
            </div>
        </form>
    </div>
</body>
</html>
