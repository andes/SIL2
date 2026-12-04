<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CondicionUsoList.aspx.cs" Inherits="WebLab.CondicionUsoList" MasterPageFile="~/Site1.Master" %>

<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
    <%--<link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css" />
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/3.2.1/jquery.min.js"></script>
    <link href="../script/Resources/jquery-ui-1.8.20.css" rel="stylesheet" type="text/css" />

    <script src="../script/jquery-1.9.1.js" type="text/javascript"></script>
    <script src="../script/Resources/jQuery-ui-1.8.18.min.js" type="text/javascript"></script>
    <script type="text/javascript" src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/js/bootstrap.min.js"></script>--%>

     <script type="text/javascript" src="../script/jquery.min.js"></script> 
  <script type="text/javascript" src="../script/jquery-ui.min.js"></script> 
  <link href="../script/Resources/jquery-ui-1.8.20.css" rel="stylesheet"  type="text/css" />
    <script type="text/javascript">


        function CondicionUsoVersion(IdCondicionUso) {
           
            $('<iframe src="CondicionUsoView.aspx?IdCondicionUso=' + IdCondicionUso + '" />').dialog({
                title: 'Condiciones de uso',
                autoOpen: true,
                width: 800,
                height: 420,
                modal: true,
                resizable: false,
                autoResize: true,
                overlay: {
                    opacity: 0.5,
                    background: "black"
                }
            }).width(800);
        }
    </script>
</asp:Content>

<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server"> 
        
                <div  align="left" style="width: 600px" class="form-inline">
                   
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <h3 class="panel-title"> <asp:Label ID="lblTitulo" runat="server" Text="Mis aceptaciones"></asp:Label> </h3>
                        </div>
                        <div class="panel panel-body">

                            <asp:Label ID="CurrentPageLabel"
                                ForeColor="Blue"
                                runat="server" />

                            <asp:GridView ID="gvLista" runat="server"
                                AutoGenerateColumns="False"
                                CssClass="table table-bordered bs-table"
                                DataKeyNames="idLogAcceso" Width="98%" CellPadding="0"
                                ForeColor="#666666"  BorderColor="#3A93D2"
                                BorderStyle="Solid" BorderWidth="1px" GridLines="Horizontal"
                                  OnRowDataBound="gvLista_RowDataBound"
                                onpageindexchanging="gvLista_PageIndexChanging" PageSize="10" AllowPaging="True">
                                 <RowStyle BackColor="White" />
                               <Columns>
                                    <asp:TemplateField  HeaderText="Fecha de Aceptacion">
                                        <ItemStyle Width="15" HorizontalAlign="Center" />
                                        <ItemTemplate> <%# Eval("fecha") %></ItemTemplate>
                                    </asp:TemplateField>

                                   <asp:TemplateField HeaderText="Versión">
                                       <ItemStyle Width="15" HorizontalAlign="Center" />

                                       <ItemTemplate>
                                           <asp:LinkButton ID="lnkVer" runat="server" Text='<%# Eval("version").ToString().Replace(",", ".") %>'
                                               Width="20px" CommandArgument='<%# Eval("idCondicionUso") %> '></asp:LinkButton>
                                       </ItemTemplate>
                                   </asp:TemplateField>
                               </Columns>
                                <PagerSettings Mode="NumericFirstLast" PageButtonCount="20" Position="Top" />
            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
            <PagerStyle BackColor="#E6E6E6" ForeColor="Black" HorizontalAlign="Right"  
			BorderColor="White" VerticalAlign="Top" CssClass="GridPager"/>
			
			
			
            <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
            <HeaderStyle BackColor="#3A93D2" Font-Bold="False" ForeColor="White" 
                />
            <EditRowStyle BackColor="#999999" />
            <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
                            </asp:GridView>
                        </div>
                    </div>




                </div>
            
        <div>
            <asp:HyperLink ID="hlRegresar" runat="server" CssClass="myLink" Visible="false">Regresar</asp:HyperLink>
        </div>
    
    </asp:Content>
   