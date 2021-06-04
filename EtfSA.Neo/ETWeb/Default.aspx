<%@ Page Title="Home Page" Language="vb" MasterPageFile="~/Site.Master" AutoEventWireup="false"
    CodeBehind="Default.aspx.vb" Inherits="ET.Web._Default" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <h2>
        Welcome to EtfSA.
    </h2>
    <p />

    <%If ET.Lib.Security.ETWebSecurity.HasAuthenticatedUser Then%>
    <div>
        Users will see this text when logged in.
    </div>
    <%End If%>

    <%If Not ET.Lib.Security.ETWebSecurity.HasAuthenticatedUser Then%>
    <div>
        Users will see this text when logged out.
    </div>
    <%End If%>

</asp:Content>
