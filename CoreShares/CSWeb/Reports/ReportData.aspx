<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ReportData.aspx.vb" Inherits="CSWeb.ReportData" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <% Using h = Helpers
                    
        Dim GridReport As New Singular.Web.CustomControls.SGrid.GridReportContainer
        h.Control(GridReport)
            
      End Using%>
</asp:Content>
