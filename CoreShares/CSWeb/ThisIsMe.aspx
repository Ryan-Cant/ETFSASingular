<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="ThisIsMe.aspx.vb" Inherits="CSWeb.ThisIsMe" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
  
  <% Using h = Helpers
          

      h.MessageHolder()

      With h.FieldSet("InvestorID").Helpers
        .EditorRowFor(Function(c) c.InvestorID)
        h.Button("Find", "Find")
 
      End With
          
      With h.FieldSet("Investor Details").Helpers
        .EditorRowFor(Function(c) c.Investor.InvestorID)
        .EditorRowFor(Function(c) c.Investor.UserID)
        .EditorRowFor(Function(c) c.Investor.FirstName)
        .EditorRowFor(Function(c) c.Investor.Surname)
        .EditorRowFor(Function(c) c.Investor.EmailAddress)
        .EditorRowFor(Function(c) c.Investor.OTPMethod)
        .EditorRowFor(Function(c) c.Investor.CellNo)
        .EditorRowFor(Function(c) c.Investor.IDNo)
        .EditorRowFor(Function(c) c.Investor.BirthDate)
        .EditorRowFor(Function(c) c.Investor.InvestorTypeID)
        .EditorRowFor(Function(c) c.Investor.TaxNumber)
        .EditorRowFor(Function(c) c.Investor.CountryID)
        .EditorRowFor(Function(c) c.Investor.ProvinceID)
        .EditorRowFor(Function(c) c.Investor.AddressLine1)
        .EditorRowFor(Function(c) c.Investor.AddressLine2)
        .EditorRowFor(Function(c) c.Investor.City)
        .EditorRowFor(Function(c) c.Investor.Suburb)
        .EditorRowFor(Function(c) c.Investor.PostalCode)
        .EditorRowFor(Function(c) c.Investor.FicaSubmittedDate)
        .EditorRowFor(Function(c) c.Investor.FicaFailedReason)
        .EditorRowFor(Function(c) c.Investor.FicaVerified)
        .EditorRowFor(Function(c) c.Investor.ReadyToInvest)
        .EditorRowFor(Function(c) c.InvestorStatusID)
      End With
      With h.FieldSet("TIM verification status").Helpers
        .EditorRowFor(Function(c) c.Investor.tim_id)
        h.Button("Check TIM Status", "Check TIM Status")
        .EditorRowFor(Function(c) c.TimStatus)
        h.Button("Submit to TIM", "Submit to TIM")
      End With
      With h.FieldSet("Error log").Helpers
        .EditorFor(Function(c) c.ErrorText).Style.Width = "100%"


        End With
   
    End Using%>

</asp:Content>
