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
              
        .EditorRowFor(Function(c) c.IdentityType)
        .EditorRowFor(Function(c) c.FirstName)
        .EditorRowFor(Function(c) c.SecondNames)
        .EditorRowFor(Function(c) c.LastName)
        
        .EditorRowFor(Function(c) c.CountryOfIssue)
        .EditorRowFor(Function(c) c.Citizenship)
        .EditorRowFor(Function(c) c.Gender)
        .EditorRowFor(Function(c) c.DeceasedStatus)
        .EditorRowFor(Function(c) c.Age)
        .EditorRowFor(Function(c) c.HasTIMProfile)


      End With
      With h.FieldSet("TIM verification status").Helpers
        .EditorRowFor(Function(c) c.TimID)
        .EditorRowFor(Function(c) c.TimStatus)
      End With
    
      With h.FieldSet("Address update status").Helpers
        h.Button("Update", "Update").Validate = True
        .EditorRowFor(Function(c) c.AddressUpdateStatus)
        .EditorRowFor(Function(c) c.AddressUpdateError)
      End With
          
   
    End Using%>

</asp:Content>
