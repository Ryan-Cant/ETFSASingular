<%@ Page Title="Home Page" Language="vb" MasterPageFile="~/Site.Master" AutoEventWireup="false"
    CodeBehind="Default.aspx.vb" Inherits="ET.Web._Default" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
<%
  Using h = Helpers

    With h.Toolbar()
      .Helpers.HTML.Heading2("EtfSA Investor Hub Statistics")
      .IsVisible = Function(c) ViewModel.HasStatisticsAccess
    End With
    If Not ViewModel.HasStatisticsAccess Then
      h.HTML.Heading2("Welcome to EtfSA")
    End If

    If ViewModel.HasStatisticsAccess Then
      With h.TableFor(Of ET.Web.ReportDetail)(Function(c) c.GridList, False, False)
        .Style.Width = "50%"
        .FirstRow.AddReadOnlyColumn(Function(c) c.Description)
        .FirstRow.AddReadOnlyColumn(Function(c) c.ValuePeriod)
        .FirstRow.AddReadOnlyColumn(Function(c) c.Value)
      End With
    End If

  End Using
%>
</asp:Content>
