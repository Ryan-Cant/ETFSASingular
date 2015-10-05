<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ThisIsMe.aspx.vb" Inherits="CSWeb.ThisIsMe" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
  
  <% Using h = Helpers
          
      With h.Toolbar
        .Helpers.HTML.Heading2("Register")
        .Helpers.HTML("Enter your details below:")
      End With
      
      h.MessageHolder()
      With h.FieldSet("Check ID Number").Helpers
         .EditorRowFor(Function(c) c.IDNo)
   .Button(Singular.Web.DefinedButtonType.Find)
    End With
          
      With h.FieldSet("New User Details").Helpers
              
        .EditorRowFor(Function(c) c.InvestorTypeID)
        .EditorRowFor(Function(c) c.FirstName)
        .EditorRowFor(Function(c) c.LastName)
        .EditorRowFor(Function(c) c.CellNo)
        .EditorRowFor(Function(c) c.EmailAddress)
        .EditorRowFor(Function(c) c.Password)
              
      End With
          
      h.Button("Register", "Register").Validate = True
   
    End Using%>

</asp:Content>
