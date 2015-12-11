<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="SystemSettings.aspx.vb" Inherits="CSWeb.SystemSettings" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

<style type="text/css">
.Heading
{
  background-color:#3A4F63;
  color: #fff;
  font-weight: bold;
  padding: 5px;
}
.Details
{
  background-color: #f5f5f5;
  padding: 10px;
}
.Section
{
  margin: 10px 0 10px 0;
  
}

</style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<%
  
  Using h = Helpers
    
    h.Control(New Singular.Web.SystemSettings.SystemSettingsControl)
        
  End Using
  
  %>

  </asp:Content>
