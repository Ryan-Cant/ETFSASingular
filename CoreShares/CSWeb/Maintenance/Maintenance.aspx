<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Maintenance.aspx.vb" Inherits="CSWeb.Maintenance" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

<style type="text/css">

.MainSection
{
  float: left;
  width: 250px;
  background-color: #f5f5f5;
  border-radius: 3px;
  margin: 5px;
}
.MainSection .Heading
{
  background-color: #00b3c3;
  border-radius: 3px 3px 0 0;
  padding: 5px;
  font-size:16px;
  font-variant:small-caps;
  color: #fff;
}
.MainSection a
{
  text-decoration:none; 
  font-size: 9.5pt;
  color: #4B6375;
}
.MainSection a:hover
{
  color: #00b3c3;
}
.MainSection li
{
  font-size:11pt;
}

</style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<% Using h = Helpers
    
    h.Control(New Singular.Web.MaintenanceHelpers.MaintenanceStateControl)
 
    
  End Using%>

</asp:Content>
