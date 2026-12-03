<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CondicionUsoVersion.aspx.cs" Inherits="WebLab.CondicionUsoVersion" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
      <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css"/>
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/3.2.1/jquery.min.js"></script>
    <script type="text/javascript" src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/js/bootstrap.min.js"></script>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <div class="row">
                <div class="col-md-8 col-md-offset-2" style="margin-top: 20px;">
                    <h4>Condiciones de Uso - Sistema Informático de Laboratorios</h4>
                     Version: <strong><asp:Label ID="lblVersion" runat="server" ></asp:Label></strong>   
                      <br />

                    <asp:Literal ID="litCondicionesUso" runat="server" Mode="PassThrough" />
                    
                </div>
            </div>
        </div>
    </form>
</body>
</html>
