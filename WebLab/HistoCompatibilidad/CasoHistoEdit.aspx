<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CasoHistoEdit.aspx.cs" Inherits="WebLab.HistoCompatibilidad.CasoHistoEdit" MasterPageFile="~/Site1.Master" %>
<%@ Register Assembly="Anthem" Namespace="Anthem" TagPrefix="anthem" %>

<asp:Content ID="Content3" runat="server" ContentPlaceHolderID="head">
    <title>Caso de Histocompatibilidad</title>
    <%-- La master page debe cargar jQuery. Evitar cargar dos versiones. --%>
    <script type="text/javascript"
    src='<%= ResolveUrl("~/script/jquery.min.js") %>'></script>

<script type="text/javascript"
    src='<%= ResolveUrl("~/script/jquery-ui.min.js") %>'></script>

<link rel="stylesheet"
    href='<%= ResolveUrl("~/script/jquery-ui-1.7.1.custom.css") %>' />
   
</asp:Content>

<asp:Content ID="content2" runat="server" ContentPlaceHolderID="ContentPlaceHolder1">
    <input id="id" runat="server" type="hidden" value="0" />
    <input id="idServicio" runat="server" type="hidden" value="3" />
    <div style="width: 900px; max-width: 100%; margin: 20px 0 0 0;">
        <div class="panel panel-default">
            <div class="panel-heading">
                <h3 class="panel-title"><asp:Label ID="Label1" runat="server" Text="Nuevo Caso de Histocompatibilidad" /></h3>
            </div>
            <div class="panel-body">
                <asp:Panel ID="pnlNumeroCaso" runat="server" Visible="false">
                    <div class="form-group">
                        <asp:Label ID="lblNumero" runat="server" Text="Número de caso: " />
                        <asp:Label ID="lblTitulo" runat="server" Font-Bold="true" />
                    </div>
                </asp:Panel>
                <div class="form-group">
                    <label for="<%= txtNombre.ClientID %>">Carátula *</label>
                    <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control input-sm" Width="450px" MaxLength="250" ToolTip="Ingrese la carátula del caso" />
                    <asp:RequiredFieldValidator ID="rfvNombre" runat="server" ControlToValidate="txtNombre"
                        ErrorMessage="Debe ingresar la carátula" ValidationGroup="GuardarCaso" Display="Dynamic" ForeColor="Red">*</asp:RequiredFieldValidator>
                </div>

                <asp:Panel ID="pnlProtocolos" runat="server">
                 
                    <fieldset>
                        <legend>Protocolos / Muestras</legend>
                        <div class="form-group">
                            <label>Protocolo:</label>
                            <div class="form-inline">
                                <anthem:TextBox ID="txtCodigo" runat="server" AutoCallBack="true" OnTextChanged="txtCodigo_TextChanged1"
                                    Width="120px" CssClass="form-control input-sm" ToolTip="Número de protocolo" />
                                <anthem:Label ID="lblPaciente" runat="server" />
                            </div>
                        </div>
                        <div class="form-group">
                            <label>Parentesco:</label>
                            <div class="form-inline">
                                <anthem:DropDownList ID="ddlParentesco" runat="server" AutoCallBack="true"
                                    TextDuringCallBack="Cargando..." CssClass="form-control input-sm" />
                                <anthem:Button ID="btnAgregar" runat="server" Text="Agregar" CssClass="btn btn-success"
                                    Enabled="false" OnClick="btnAgregar_Click" CausesValidation="false" Width="80px" />
                            </div>
                        </div>
                        <asp:CustomValidator ID="cvListaDeterminaciones" runat="server" ValidationGroup="GuardarCaso"
                            ErrorMessage="Debe agregar al menos un protocolo" Display="Dynamic" ForeColor="Red"
                            OnServerValidate="cvListaDeterminaciones_ServerValidate1">Debe agregar al menos un protocolo</asp:CustomValidator>
                        <anthem:GridView ID="gvLista" runat="server" CssClass="table table-bordered bs-table"
                            AutoGenerateColumns="false" Width="100%" EmptyDataText="Agregue los protocolos correspondientes"
                            OnRowDataBound="gvLista_RowDataBound1" OnRowCommand="gvLista_RowCommand" Font-Size="9pt">
                            <Columns>
                                <asp:BoundField DataField="nombre" HeaderText="Parentesco" />
                                <asp:BoundField DataField="protocolo" HeaderText="Protocolo / Paciente" />
                                <asp:TemplateField HeaderText="Acciones">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="Eliminar" runat="server"
                                            ImageUrl="~/App_Themes/default/images/eliminar.jpg"
                                            CommandName="Eliminar" CausesValidation="false"
                                            OnClientClick="return confirm('¿Quitar este protocolo de la lista?');" />
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="70px" />
                                </asp:TemplateField>
                            </Columns>
                            <HeaderStyle BackColor="#339933" Font-Bold="true" ForeColor="White" />
                            <EmptyDataRowStyle ForeColor="Red" />
                        </anthem:GridView>
                    </fieldset>
                </asp:Panel>

                <hr />
                <div class="row">
                    <div class="col-sm-3">
                        <asp:LinkButton ID="lnkRegresar" runat="server" CssClass="btn btn-default" Width="80px"
                            CausesValidation="false" OnClick="lnkRegresar_Click">Regresar</asp:LinkButton>
                    </div>
                    <div class="col-sm-9 text-right">
                    <asp:Button ID="btnEliminar"
    runat="server"
    Text="Anular Caso"
    CssClass="btn btn-danger"
    Width="100px"
    CausesValidation="false"
    Visible="false"
    OnClientClick="return eliminarCaso();" />
                        <asp:Button ID="btnResultados0" runat="server" Text="Informar Resultados" CssClass="btn btn-primary" Width="150px"
                            CausesValidation="false" Visible="false" OnClick="btnResultados0_Click" />
                        <asp:Button ID="btnGuardar" runat="server" Text="Crear Caso" CssClass="btn btn-success" Width="150px"
                            ValidationGroup="GuardarCaso" OnClientClick="return confirmarGuardarCaso();" OnClick="btnGuardar_Click" />
                    </div>
                </div>
                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="GuardarCaso"
                    ShowMessageBox="true" ShowSummary="false" HeaderText="Debe completar los datos requeridos:" />
                <div style="margin-top:15px"><asp:Label ID="estatus" runat="server" ForeColor="Red" /></div>
            </div>
        </div>
    </div>
     <script type="text/javascript">
        function confirmarGuardarCaso() {
            var nuevo = document.getElementById('<%= id.ClientID %>').value === '0';
            return !nuevo || confirm('¿Está seguro de crear el caso con los protocolos indicados?');
        }
     function eliminarCaso() {

    var idCaso = document.getElementById('<%= id.ClientID %>').value;

    if (!idCaso || idCaso === '0')
        return false;

    var url = '<%= ResolveUrl("CasoEliminar.aspx") %>'
        + '?idCaso=' + encodeURIComponent(idCaso);

    var dialogo = $('<div></div>').append(
        $('<iframe></iframe>', {
            src: url,
            frameborder: 0,
            css: {
                width: '100%',
                height: '100%',
                border: '0'
            }
        })
    );

    dialogo.dialog({
        title: 'Anular caso N° ' + idCaso,
        modal: true,
        width: 550,
        height: 380,
        resizable: false,
        close: function () {
            dialogo.dialog('destroy').remove();
        },
        buttons: {
            'Cerrar': function () {
                dialogo.dialog('close');
                window.location.reload();
            }
        }
    });

    return false;
}
    </script>
</asp:Content>
