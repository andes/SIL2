<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CondicionUso.ascx.cs" Inherits="WebLab.CondicionUsoControl" %>
<asp:HiddenField ID="HFIdCondicion" runat="server" />


<div class="panel panel-default">
    <div class="panel-heading">
        <h3 class="panel-title">
            <asp:Label ID="lblTitulo" runat="server" Text="CONDICIONES DE USO"></asp:Label>
        </h3>
    </div>

    <asp:Panel ID="pnlMiAceptacion" runat="server" Visible="false">
        <div class="condiciones-meta">
            <span class="meta-pill">
                <span class="glyphicon glyphicon-tag"></span>
                <strong>Versión:</strong>
                <asp:Label ID="lblVersion" runat="server"></asp:Label>
            </span>

            <span class="meta-pill">
                <span class="glyphicon glyphicon-calendar"></span>
                <strong>Fecha de aceptación:</strong>
                <asp:Label ID="lblFechaAceptacion" runat="server"></asp:Label>
            </span>
        </div>
    </asp:Panel>
</div>

<div class="condiciones-body">
    <asp:Literal ID="litCondicionesUso" runat="server" Mode="PassThrough" />
</div>

