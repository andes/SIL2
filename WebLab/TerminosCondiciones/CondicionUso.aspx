
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CondicionUso.aspx.cs" Inherits="WebLab.CondicionUso" %>
<%@ Register Src="~/TerminosCondiciones/CondicionUso.ascx" TagPrefix="uc" TagName="CondicionUso" %>


<!DOCTYPE html>
<html>
<head runat="server">
    <title>Sistema de Laboratorio</title>

    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css">
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/font-awesome/4.5.0/css/font-awesome.min.css">

    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.2.1/jquery.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/js/bootstrap.min.js"></script>

    <script type="text/javascript">
        function habilitarBotonAceptar() {
            check = document.getElementById('<%= cbAceptaTerminos.ClientID %>');
            btnAceptar = document.getElementById('<%= btnAceptarTerminosCondiciones.ClientID %>');
            if (check.checked) {
                btnAceptar.disabled = false;
            } else {
                btnAceptar.disabled = true;
            }

        }
    </script>
 
       <style type="text/css">
        body {
            background-color: #f4f6f9;
            color: #333333;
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

        .condiciones-meta {
            margin-top: 10px;
        }

        .condiciones-body {
            max-height: calc(100vh - 170px);
            overflow-y: auto;
            padding: 5px;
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

    </style>
</head>
<body>
    <form id="form1" runat="server">

        <div class="container  condiciones-wrapper">
            <div class="row">
                <div class="col-md-8 col-md-offset-2" style="margin-top: 20px;">
                    <div class="condiciones-card">
                     
                        <uc:CondicionUso ID="ucCondicionUso" runat="server" />

                        <asp:CheckBox runat="server" ID="cbAceptaTerminos"
                            Text= " Acepto las condiciones de uso del Sistema Informático de Laboratorios"
                            onchange="habilitarBotonAceptar();" />
                    
                    <div align="center" cssclass="condiciones-footer text-center">
                        <asp:Button runat="server" Enabled="false"
                            ID="btnAceptarTerminosCondiciones"
                            CssClass="btn btn-success"
                            Text="Aceptar"
                            OnClick="btn_aceptarTerminosCondiciones_Click"
                            UseSubmitBehavior="true"
                            CausesValidation="false"
                            Width="120px" />
                    </div>
                        </div>
                </div>
            </div>
        </div>

    </form>
</body>
</html>
