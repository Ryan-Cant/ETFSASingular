<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ChangePassword.aspx.vb" Inherits="CSWeb.ChangePassword" %>
<asp:Content ID="HeaderContent" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<% Using h = Helpers
    
    With h.Toolbar
      .Helpers.HTML.Heading2("Change Password")
      With .Helpers.HTMLTag("p")
        .Style.Width = 400
        .Helpers.HTML("Change Password")
      End With
    End With
    
    h.MessageHolder()
    
    h.CreateSettings(Singular.Web.ControlSettingType.Label).Width = "125px"
    h.EditorRowFor(Function(c) c.OldPassword)
    h.EditorRowFor(Function(c) c.NewPassword)
    h.EditorRowFor(Function(c) c.ConfirmPassword)
    
        With h.Button(Singular.Web.DefinedButtonType.Save, "Ok")
            .PostBackType = Singular.Web.PostBackType.Ajax
        End With
    
  End Using%>

</asp:Content>
