<%@ Page Title="Register" Language="vb" MasterPageFile="~/Site.Master" AutoEventWireup="false"
  CodeBehind="Register.aspx.vb" Inherits="CSWeb.Register" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">


  <% Using h = Helpers
          
      With h.Toolbar
        .Helpers.HTML.Heading2("Register")
        .Helpers.HTML("Enter your details below:")
      End With
      
      h.MessageHolder()
          
      With h.FieldSet("New User Details").Helpers
              
        .EditorRowFor(Function(c) c.InvestorTypeID)
        .EditorRowFor(Function(c) c.Title)
        .EditorRowFor(Function(c) c.FirstName)
        .EditorRowFor(Function(c) c.LastName)
        .EditorRowFor(Function(c) c.IDNo)
        .EditorRowFor(Function(c) c.CellNo)
        .EditorRowFor(Function(c) c.EmailAddress)
        .EditorRowFor(Function(c) c.Password)
              
      End With
          
      h.Button("Register", "Register").Validate = True
   
    End Using%>
</asp:Content>
