<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Investors.aspx.vb" Inherits="ET.Web.InvestorEdit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
  <%= Singular.Web.Scripts.RenderScriptGroup(Singular.Web.Scripts.ScriptGroupType.SGrid.ToString)%>
  <%= Singular.Web.CSSFile.IncludeSGridStyles()%>
  <style type="text/css">
   fieldset.legend {
     margin-left: 5px;
   }
.container {
    display: flex;
}
.ticker {
  background-color: #162230;
  height: 0px;
}
fieldset, .block
{
  margin: 15px 0;
  padding: 15px;
  border: 1px solid #ddd;
  background: #F5F5F5;
}
fieldset.left {
  margin-left: -15px;
}
fieldset legend 
{
  font-weight: 600;
}

select, input[type='text'], input[type='password'], input[type='checkbox'], input[type='file'], textarea
{
  box-shadow: inset 0px 1px 1px rgba(0, 0, 0, 0.075);
  border: 1px solid #ccc;
  padding: 4px 6px;
  font: inherit;
  border-radius: 2px;
  color: #222;
  width: 180px;
}
textarea 
{
  vertical-align: middle;
}
  </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
  <%
    Using h = Helpers

      With h.Toolbar()
        .Helpers.HTML.Heading2("Investor Details")

      End With

      h.MessageHolder()

      With h.FieldSet("Find")
        .Helpers.EditorRowFor(Function(c) c.FindIDNo)
        With .Helpers.Button(Singular.Web.DefinedButtonType.Find)
          .AddBinding(Singular.Web.KnockoutBindingString.click, "Find()")
        End With
        With .Helpers.Button(Singular.Web.DefinedButtonType.Save)
          .AddBinding(Singular.Web.KnockoutBindingString.click, "Save()")
          .Enable = Function(c) c.SelectedInvestor IsNot Nothing AndAlso c.SelectedInvestor.IsDirty AndAlso c.SelectedInvestor.IsValid
        End With
      End With

      With h.TableFor(Of ET.Lib.Investors.Investor)(Function(c) c.InvestorList, False, False)
        .FirstRow.AddReadOnlyColumn(Function(c) c.FirstName, 250)
        .FirstRow.AddReadOnlyColumn(Function(c) c.IDNo, 250)

        With .FirstRow.AddColumn("")
          With .Helpers.Button("View")
            .AddBinding(Singular.Web.KnockoutBindingString.click, "ViewModel.SelectedInvestor($data)")
            .Image.SrcDefined = Singular.Web.DefinedImageType.BlankPage
          End With
        End With
        .IsVisible = Function(c) c.InvestorList IsNot Nothing
      End With

      With h.TableFor(Of ET.Lib.Investors.Investor)(Function(c) c.SelectedInvestor, False, False)
        .IsVisible = Function(c) c.SelectedInvestor IsNot Nothing
        With .Helpers.DivC("container")
          With .Helpers.DivC("col2")
            .Helpers.ReadOnlyRow("Name", Function(c) c.FirstName + " " + c.Surname)
            .Helpers.ReadOnlyRow("Regitration Number", Function(c) c.IDNo)
            .Helpers.ReadOnlyRow("Investor Type", Function(c) c.InvestorTypeID)
          End With
          With .Helpers.DivC("col2")
            .Helpers.ReadOnlyRowFor(Function(c) c.InvestorStatusID)
            .Helpers.ReadOnlyRowFor(Function(c) c.ReadyToInvest)
          End With
          With .Helpers.DivC("col2")
            .Helpers.ReadOnlyRowFor(Function(c) c.EmailAddress)
            .Helpers.ReadOnlyRowFor(Function(c) c.CellNo)
          End With
        End With

        With h.TabControl(Function(c) ViewModel.TabIndex)
          .IsVisible = Function(c) c.SelectedInvestor IsNot Nothing
          With .AddTab("Personal Details", "Personal Details")
            With .Helpers.With(Of ET.Lib.Investors.Investor)(Function(c) c.SelectedInvestor)
              With .Helpers.DivC("container")
                With .Helpers.DivC("col2")
                  .Helpers.ReadOnlyRowFor(Function(c) c.Title)
                  .Helpers.ReadOnlyRowFor(Function(c) c.FirstName)
                  .Helpers.ReadOnlyRowFor(Function(c) c.Surname)
                  .Helpers.ReadOnlyRowFor(Function(c) c.IDNo)
                  .Helpers.ReadOnlyRowFor(Function(c) c.BirthDate)
                  .Helpers.ReadOnlyRowFor(Function(c) c.Gender)
                  .Helpers.ReadOnlyRowFor(Function(c) c.CountryID)
                  .Helpers.ReadOnlyRowFor(Function(c) c.RequiresInvestmentAdvice)
                End With
                With .Helpers.DivC("col2")
                  .Helpers.ReadOnlyRowFor(Function(c) c.AddressLine1)
                  .Helpers.ReadOnlyRowFor(Function(c) c.AddressLine2)
                  .Helpers.ReadOnlyRowFor(Function(c) c.AddressLine3)
                  .Helpers.ReadOnlyRowFor(Function(c) c.City)
                  .Helpers.ReadOnlyRowFor(Function(c) c.Suburb)
                  .Helpers.ReadOnlyRowFor(Function(c) c.PostalCode)
                  .Helpers.ReadOnlyRowFor(Function(c) c.InvestorFICAStatusIDAddress)
                End With
              End With
            End With
          End With

          With .AddTab("Users", "Users")
            With .Helpers.With(Of ET.Lib.Investors.Investor)(Function(c) c.SelectedInvestor)
              With .Helpers.DivC("col2")
                .Helpers.ReadOnlyRowFor(Function(c) c.FirstName)
                .Helpers.ReadOnlyRowFor(Function(c) c.Username)
                .Helpers.ReadOnlyRowFor(Function(c) c.EmailAddress)
              End With
            End With
          End With

          With .AddTab("Polically Exposed", "PolicallyExposed")
            With .Helpers.TableFor(Of ET.Lib.Investors.Investor)(Function(c) c.SelectedInvestor, False, False)
              With .AddChildTable(Of ET.Lib.Investors.PoliticalSensitivity)(Function(c) c.PoliticalSensitivityList, True, True)
                .FirstRow.AddColumn(Function(c) c.AssociatedInd)
                .FirstRow.AddColumn(Function(c) c.Duration)
                .FirstRow.AddColumn(Function(c) c.Year)
                .FirstRow.AddColumn(Function(c) c.Position)
                .FirstRow.AddColumn(Function(c) c.Jurisdiction)
              End With

            End With
          End With
        End With
      End With
    End Using
    %>

  <script type="text/javascript">
    function Save() {
      Singular.SendCommand('Save', ViewModel.SelectedInvestor.Serialise(), function (result) {
      });
    }

    function Find() {
      Singular.SendROCommand('Find', ViewModel.FindIDNo(), function () {});
    };

  </script>
</asp:Content>
