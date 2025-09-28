<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReportViewerWaveOff.aspx.cs" Inherits="Property_Management_System.Reports.ReportViewerWaveOff" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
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
            max-width: 1200px;
            margin: 20px auto;
            padding: 20px;
            background-color: #ffffff;
            box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);
            border-radius: 5px;
        }

       
    </style>
</head>
<body>
     <div class="navbar">
        <a href="../Home">Home</a>
    </div>

     <div class="container">
        <h1 style="text-align: center;">WaveOff Report</h1>
        <form id="form1" runat="server">

            
            <asp:Button ID="btnShowDetails" runat="server" CssClass="btn-filter" Text="Detailed Report" OnClick="btnShowMore_Click"/>

            <asp:ScriptManager runat="server"></asp:ScriptManager>
            <div class="report-container">
                <rsweb:ReportViewer ID="ReportViewer5" runat="server" Height="8in" Width="8in" ShowFindControls="False"></rsweb:ReportViewer>
            </div>
        </form>
    </div>
</body>
</html>
