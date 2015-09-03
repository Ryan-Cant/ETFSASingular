<%@ Page Title="Home Page" Language="vb" MasterPageFile="~/Site.Master" AutoEventWireup="false"
    CodeBehind="Default.aspx.vb" Inherits="CSWeb._Default" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <h2>
        Welcome to CoreShares.
    </h2>
    <p />

    <%If CSLib.Security.CSWebSecurity.HasAuthenticatedUser Then%>
    <div>
        Users will see this text when logged in.
    </div>
    <%End If%>

    <%If Not CSLib.Security.CSWebSecurity.HasAuthenticatedUser Then%>
    <div>
        Users will see this text when logged out.
    </div>
    <%End If%>

</asp:Content>
