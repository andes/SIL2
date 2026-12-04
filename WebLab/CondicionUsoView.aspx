<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CondicionUsoView.aspx.cs" Inherits="WebLab.CondicionUsoVersion" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
      <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css"/>
   

  <link type="text/css"rel="stylesheet" href="../App_Themes/default/style.css" />  
  <link type="text/css"rel="stylesheet" href="../script/jquery-ui-1.7.1.custom.css" />  
      <link rel="stylesheet" href="../bootstrap-3.3.7-dist/css/bootstrap.min.css" />	
  <script type="text/javascript" src="../script/jquery.min.js"></script> 
  <script type="text/javascript" src="../script/jquery-ui.min.js"></script> 

    
       <style>
        body {
            background-color: #f4f6f9;
            color: #333333;
            /*font-family: "Helvetica Neue", Helvetica, Arial, sans-serif;*/
        }

        .condiciones-wrapper {
            margin-top: 25px;
            margin-bottom: 30px;
        }

        .condiciones-card {
            background-color: #ffffff;
            border: 1px solid #e0e4e8;
            border-radius: 6px;
            box-shadow: 0 2px 6px rgba(0, 0, 0, 0.05);
            overflow: hidden;
        }

        .condiciones-header {
            background-color: #f8f9fa;
            border-bottom: 1px solid #e0e4e8;
            padding: 16px 24px;
        }

        .condiciones-titulo {
            margin: 0;
            font-size: 20px;
            font-weight: 600;
            color: #2c3e50;
        }

        .condiciones-meta {
            margin-top: 10px;
        }

        .meta-pill {
            display: inline-block;
            background-color: #eef3f8;
            color: #334e68;
            border-radius: 4px;
            padding: 5px 10px;
            font-size: 13px;
            margin-right: 10px;
            margin-bottom: 6px;
        }

        .meta-pill .glyphicon {
            margin-right: 5px;
            color: #337ab7;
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

        .condiciones-footer {
            background-color: #f8f9fa;
            border-top: 1px solid #e0e4e8;
            padding: 16px 24px;
        }

        .btn-aceptar-centrado {
            min-width: 160px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container  condiciones-wrapper">
            <div class="row">
                <div class="col-md-8 col-md-offset-2" >
                    <div class="condiciones-card">

                        <div class="condiciones-header">
                            <h4 class="condiciones-titulo">Condiciones de Uso - Sistema Informático de Laboratorios</h4>
                            <asp:HiddenField ID="HFIdCondicion" runat="server" />
                            <span class="meta-pill">
                                <span class="glyphicon glyphicon-tag" aria-hidden="true"></span>
                                <strong>Versión:</strong>
                                <asp:Label ID="lblVersion" runat="server"></asp:Label>
                            </span>
                        </div>


                        <div class="condiciones-body">
                            <asp:Literal ID="litCondicionesUso" runat="server" Mode="PassThrough" />
                        </div>


                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
