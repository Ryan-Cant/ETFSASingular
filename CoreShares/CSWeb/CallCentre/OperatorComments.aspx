<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="OperatorComments.aspx.vb" Inherits="CSWeb.OperatorComments" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

  <%Using h = Helpers
      With h.Div
        .Helpers.HTML.Heading1("Operator Comments")
        .Helpers.HTML.NewLine()
        
        With Helpers.TableFor(Of CSLib.CallCentre.UserComment)(Function(c) c.OperatorCommentList, True, True)
          .Style.Width = "85%"
          With .FirstRow
            With .AddColumn(Function(c) c.CallTypeID, 150)
              .HeaderStyle.TextAlign = Singular.Web.TextAlign.left
            End With
            With .AddReadOnlyColumn(Function(c) c.CommentDate, 100)
              .HeaderStyle.TextAlign = Singular.Web.TextAlign.left
       
            End With
            With .AddColumn(Function(c) c.Comment)
              .HeaderStyle.TextAlign = Singular.Web.TextAlign.left
              .Editor.Style("width") = "100%"
 
              .Style("rows") = "200"
              .Style("cols") = "1000"
        
              
            End With
            
          End With
          'With .AddRow
          '  With .AddColumn(Function(c) c.Comment)
          '    .HeaderStyle.TextAlign = Singular.Web.TextAlign.left
          '    .Editor.Style("width") = "100%"
          '    .ColSpan = 2
          '  End With
          'End With
        End With
      End With
      
    
    End Using%>

 
</asp:Content>
