<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="OperatorComments.aspx.vb" Inherits="CSWeb.OperatorComments" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

  <%Using h = Helpers
      
      
      With h.Toolbar
        '.Helpers.MessageHolder().Style.FloatRight()
        .Helpers.HTML.Heading1("Operator Comments")
        With h.MessageHolder()
          .AddBinding(Singular.Web.KnockoutBindingString.enable, "!$root.IsDirty()")
        End With
        
        
        With .Helpers.Button(Singular.Web.DefinedButtonType.Save)
          .AddBinding(Singular.Web.KnockoutBindingString.enable, "$root.IsDirty()")
        End With
        With .Helpers.Button(Singular.Web.DefinedButtonType.Undo)
          .AddBinding(Singular.Web.KnockoutBindingString.enable, "$root.IsDirty()")
        End With
        
        '.Helpers.HTML.NewLine()
        
        
        
        
      End With
    
        
        
     
      With h.Div

        
        With Helpers.TableFor(Of CSLib.CallCentre.UserComment)(Function(c) c.UserCommentList, True, True)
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
      
      With h.HTMLTag("p")
        .Style.Height = "30px"
      End With
      
        
      
      
    
    End Using%>

 
</asp:Content>
