<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="FAQ.aspx.vb" Inherits="CSWeb.FAQ" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

  <%Using h = Helpers
      
      With h.Toolbar
        .Helpers.HTML.Heading1("FREQUENTLY ASKED QUESTIONS")
        With h.MessageHolder()
          .AddBinding(Singular.Web.KnockoutBindingString.visible, "!$root.IsDirty()")
        End With
        
        
        With .Helpers.Button(Singular.Web.DefinedButtonType.Save)
         ' .AddBinding(Singular.Web.KnockoutBindingString.enable, "$root.IsDirty")
        End With
        
        With .Helpers.Button(Singular.Web.DefinedButtonType.Undo)
          .AddBinding(Singular.Web.KnockoutBindingString.enable, "$root.IsDirty")
        End With '
        
      End With
      
      With h.Div
        With Helpers.TableFor(Of CSLib.Maintenance.FAQ)(Function(c) c.FAQList, True, True)
          .Style.Width = "90%"
          With .FirstRow
            With .AddColumn(Function(c) c.Question)
              
              
            End With
            With .AddColumn(Function(c) c.Answer)
              
              
            End With
          End With
        End With
        
        With h.HTMLTag("p")
          .Style.Height = "30px"
        End With
      End With
      
    End Using%>
</asp:Content>
