
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CondicionUso.aspx.cs" Inherits="WebLab.CondicionUso" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Condiciones de Uso</title>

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
       /* .condiciones-body {
            padding: 24px;
            max-height: 440px;
            overflow-y: auto;
            background-color: #ffffff;
            line-height: 1.6;
        }*/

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
                <div class="col-md-8 col-md-offset-2" style="margin-top: 20px;">
                    <div class="condiciones-card">
                        <div class="condiciones-header">
                            <h4 class="condiciones-titulo">Condiciones de Uso - Sistema Informático de Laboratorios</h4>
                        </div>
                        <asp:Panel ID="pnlMiAceptacion" runat="server" Visible="false">
                            <div class="condiciones-card">
                                <div class="condiciones-header">
                                    <h5 class="condiciones-titulo">
                                        <asp:Label ID="lblTitulo" runat="server"></asp:Label>

                                    </h5>
                                    <asp:HiddenField ID="HFIdCondicion" runat="server" />
                                    <span class="meta-pill">
                                        <span class="glyphicon glyphicon-tag" aria-hidden="true"></span>
                                        <strong>Versión:</strong>
                                        <asp:Label ID="lblVersion" runat="server"></asp:Label>
                                    </span>
                                    <span class="meta-pill">
                                        <span class="glyphicon glyphicon-calendar" aria-hidden="true"></span>
                                        <strong>Fecha de aceptación:</strong>
                                        <asp:Label ID="lblFechaAceptacion" runat="server" Text=""></asp:Label>
                                    </span>
                                </div>
                            </div>
                        </asp:Panel>


                        <div class="condiciones-body">
                            <asp:Literal ID="litCondicionesUso" runat="server" Mode="PassThrough" />
                        </div>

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

        
        <div>
             <asp:HyperLink ID="hlRegresar" runat="server" CssClass="myLink" Visible="false">Regresar</asp:HyperLink>
        </div>

    </form>
</body>
</html>
