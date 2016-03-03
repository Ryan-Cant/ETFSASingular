<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="SystemSettings.aspx.vb" Inherits="CSWeb.SystemSettings" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

<style type="text/css">
.Heading
{
  background-color:#eaeef1;
  color: #2c3f50;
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

input[type='text']
{
  width:700px;
}


</style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

<%
  
  Using h = Helpers
    
    h.Control(New Singular.Web.SystemSettings.SystemSettingsControl)
    
    With h.HTMLTag("p")
      .Style.Height = "30px"
    End With
        
  End Using
  
  %>

  </asp:Content>
