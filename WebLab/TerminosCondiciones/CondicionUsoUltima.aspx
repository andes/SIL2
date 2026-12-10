<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CondicionUsoUltima.aspx.cs" Inherits="WebLab.TerminosCondiciones.MisAceptaciones" MasterPageFile="~/Site1.Master" %>
   <%@ Register Src="~/TerminosCondiciones/CondicionUso.ascx" TagPrefix="uc" TagName="CondicionUso" %>
<asp:Content ID="content1" ContentPlaceHolderID="head" runat="server">
      <style>
     

        .condiciones-wrapper {
            margin-bottom: 30px;
        }

       .condiciones-card {
    background-color: #fff;
    border: 1px solid #ddd;
    border-radius: 0;
    box-shadow: none;
    overflow: hidden;
}

.condiciones-header {
    background-color: #f5f5f5;
    border-bottom: 1px solid #ddd;
    padding: 12px 15px;
}

.condiciones-titulo {
    margin: 0;
    font-family: Arial;
    font-size: 16px;
    font-weight: normal;
    color: #333;
    text-transform: uppercase;
}


       .condiciones-meta {
    margin-top: 10px;
}

.meta-pill {
    display: inline-block;
    background-color: #eef3f8;
    color: #334e68;
    border-radius: 3px;
    padding: 4px 8px;
    font-family: Arial;
    font-size: 13px;
    margin-right: 8px;
    margin-bottom: 5px;
}
     
        .condiciones-body {
           /* max-height: calc(100vh - 170px);*/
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
</asp:Content>
<asp:Content ID="content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">  
    <div class=" condiciones-wrapper">
            <div class="row">
                <div class="col-md-10" style="margin-top: 20px;">
                     <div class="condiciones-card">
                          <uc:CondicionUso ID="ucCondicionUso" runat="server" />
                    </div>
                    </div>
                </div>
        </div>
    </asp:Content>