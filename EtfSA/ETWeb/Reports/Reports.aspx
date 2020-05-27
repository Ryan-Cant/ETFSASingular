<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Reports.aspx.vb" Inherits="ETWeb.Reports" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

  &nbsp;<% Using h = Helpers

            If Model.Report Is Nothing Then
              h.HTML.Heading2("Reports")
              h.HTML("Please select a report below.")
              h.HTML.NewLine()
              h.HTML.NewLine()
            End If

            h.Control(New Singular.Web.Reporting.ReportStateControl)

          End Using%>

</asp:Content>
