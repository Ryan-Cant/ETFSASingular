<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Users.aspx.vb" Inherits="CSWeb.Users" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<%
  
  Using h = Helpers
    
    h.Control(New Singular.Web.Security.UsersControl(Of CSWeb.UsersVM, CSLib.Security.UserList, CSLib.Security.User))
    
    With h.HTMLTag("p")
      .Style.Height = "30px"
    End With
  End Using

  

  
  %>

  
</asp:Content>
