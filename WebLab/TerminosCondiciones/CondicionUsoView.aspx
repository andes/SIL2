<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CondicionUsoView.aspx.cs" Inherits="WebLab.CondicionUsoVersion" %>
   <%@ Register Src="~/TerminosCondiciones/CondicionUso.ascx" TagPrefix="uc" TagName="CondicionUso" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css" />


    <link type="text/css" rel="stylesheet" href="../App_Themes/default/style.css" />
    <link type="text/css" rel="stylesheet" href="../script/jquery-ui-1.7.1.custom.css" />
    <link rel="stylesheet" href="../bootstrap-3.3.7-dist/css/bootstrap.min.css" />
    <script type="text/javascript" src="../script/jquery.min.js"></script>
    <script type="text/javascript" src="../script/jquery-ui.min.js"></script>


    <style type="text/css">
        body {
            background-color: #f4f6f9;
            color: #333333;
        }

        .condiciones-meta {
            margin-top: 10px;
        }

        .condiciones-body {
            max-height: calc(100vh - 170px);
            overflow-y: auto;
            padding: 15px;
        }


        .condiciones-html-content h1,
        .condiciones-html-content h2,
        .condiciones-html-content h3,
        .condiciones-html-content h4 {
            margin-top: 14px;
            margin-bottom: 8px;
            font-weight: 600;
        }

        .condiciones-html-content p,
        .condiciones-html-content ul,
        .condiciones-html-content ol {
            margin-bottom: 12px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">

        <div align="left" style="width: 800px" class="container form-inline">
            <div class="panel panel-default">
                <div class="panel-body">
                    <uc:CondicionUso ID="ucCondicionUso" runat="server" />
                </div>
            </div>
        </div>

    </form>
</body>
</html>
