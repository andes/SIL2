<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CondicionUsoList.aspx.cs" Inherits="WebLab.CondicionUsoList" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Condiciones de Uso</title>

    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css">
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/font-awesome/4.5.0/css/font-awesome.min.css">

    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.2.1/jquery.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/js/bootstrap.min.js"></script>


</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="row">
                <div class="col-md-8 col-md-offset-2" style="margin-top: 20px;">
                    <h4>Condiciones de Uso - Sistema Informático de Laboratorios</h4>
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <h5><strong> <asp:Label ID="lblTitulo" runat="server" Text="Mis aceptaciones"></asp:Label> </strong></h5>
                        </div>
                        <div class="panel panel-body">
                            <asp:GridView ID="gvLista" runat="server"
                                AutoGenerateColumns="False"
                                CssClass="table table-bordered bs-table"
                                DataKeyNames="idLogAcceso" Width="98%" CellPadding="0"
                                ForeColor="#666666" PageSize="1"
                                EmptyDataText="" BorderColor="#3A93D2"
                                BorderStyle="Solid" BorderWidth="1px" GridLines="Horizontal">
                                <RowStyle BackColor="#F7F6F3" ForeColor="#333333" Font-Names="Arial" Font-Size="8pt" />
                                <Columns>
                                    <asp:BoundField DataField="fecha" HeaderText="Fecha de Aceptacion">
                                        <ItemStyle Width="5%" HorizontalAlign="Center" />
                                    </asp:BoundField>
                                    <asp:BoundField DataField="version" HeaderText="Versión">
                                        <ItemStyle Width="25%" HorizontalAlign="Center" />
                                    </asp:BoundField>
                                </Columns>
                            </asp:GridView>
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
