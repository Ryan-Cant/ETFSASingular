<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="DynamicReportSetup.aspx.vb" Inherits="ETWeb.DynamicReportSetup" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

  <style type="text/css">

    .EditReport
    {
      margin-bottom: 20px;
    }
    .EditReport div.row label
    {
      width:150px;
    }
    .EditReport input[type=text]
    {
      width: 300px;
    }
  </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

  <%
    
    Using h = helpers
      
      h.Control(New Singular.Web.Reporting.DynamicReportSetupControl)
      
    End Using
    
    %>

</asp:Content>
