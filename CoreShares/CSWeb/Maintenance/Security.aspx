<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Security.aspx.vb" Inherits="CSWeb.Security" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

  <%
    
    Using h = Helpers
      
      h.Control(New Singular.Web.Security.SecurityControl)
      
      With h.HTMLTag("p")
        .Style.Height = "30px"
      End With
      
    End Using
    
    %>

</asp:Content>
