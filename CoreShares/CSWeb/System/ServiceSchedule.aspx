<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ServiceSchedule.aspx.vb" Inherits="CSWeb.ServiceSchedule" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">

  <style type="text/css">

    .sch-Group {
      background-color: #f7f7f7;
      padding: 5px;
      border: 1px solid #ddd;
      margin-bottom: 10px;
    }
    div.sch-WeekLabel {
      display: inline-block;
    }
    div.sch-WeekLabel label {
      width: auto;
      padding-right: 0px;
      margin-left: 10px;
    }
    div.sch-WeekLabel:first-child label {
      margin-left: 0px;
    }
    .sch-Group h3 {
      font-weight: 600;
      margin: 0;
      padding: 0 0 10px 0;
    }

    .TableNoData {
      margin-top: 30px;
      color: #555;
    }

  </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

  <% Using h = Helpers
      
      h.Control(New Singular.Web.ServiceHelpers.ServiceSetup)
      
    End Using%>

</asp:Content>
