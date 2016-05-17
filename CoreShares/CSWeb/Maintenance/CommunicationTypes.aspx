<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="CommunicationTypes.aspx.vb" Inherits="CSWeb.CommunicationTypes" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
  <% Using h = Helpers
      
      With h.Toolbar
        .Helpers.HTML.Heading1("Communication Types")
        With h.MessageHolder()
          .AddBinding(Singular.Web.KnockoutBindingString.visible, "!$root.IsDirty()")
        End With
        
        With .Helpers.Button(Singular.Web.DefinedButtonType.Save)
          
        End With
        
        With .Helpers.Button(Singular.Web.DefinedButtonType.Undo)
          .AddBinding(Singular.Web.KnockoutBindingString.enable, "$root.IsDirty")
        End With
      End With
      With h.Div
        With h.TableFor(Of CSLib.Maintenance.CommunicationType)(Function(c) c.CommunicationTypeList, False, False)
          .Style.Width = "100%"
          .FirstRow.AddReadOnlyColumn(Function(c) c.CommunicationType).Style.Width = "237px"
          .FirstRow.AddColumn(Function(c) c.EmailTemplate)
          .FirstRow.AddColumn(Function(c) c.SMSTemplate)
        End With
      End With
      
      With h.HTMLTag("p")
        .Style.Height = "30px"
      End With
    
      
      
      
    End Using
    %>


</asp:Content>
