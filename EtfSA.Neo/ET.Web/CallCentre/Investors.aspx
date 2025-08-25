<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" CodeBehind="Investors.aspx.vb" Inherits="ET.Web.InvestorEdit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
  <%= Singular.Web.Scripts.RenderScriptGroup(Singular.Web.Scripts.ScriptGroupType.SGrid.ToString)%>
  <%= Singular.Web.CSSFile.IncludeSGridStyles()%>
  <style type="text/css">
    div.row span.display {
      border: 1px solid #e5e5e5;
      border-radius: 2px;
      padding: 3px;
      width: 150px;
      margin-right:14px;
    }

      div.row span.display:empty:before {
        content: '-';
      }

    div.row span.label, div.row label {
      display: inline-block;
      text-align: left;
      width: 150px;
      padding-right: 10px;
      color: #444;
    }

    div.row {
      overflow: hidden;
      padding: 3px 0;
      display: block;
    }

    .align-ind-rows {
      height: 33px;
    }

    fieldset, .block {
      margin: 15px 0;
      padding: 15px;
      border: 1px solid #ddd;
      background: #F5F5F5;
    }

      fieldset.left {
        margin-left: -15px;
      }

      fieldset legend {
        font-weight: 600;
      }

    input[type='checkbox'] {
      position: relative;
      top: 2px;
      width: auto;
    }

    .Grid .Grid-ChildCell.order-contact {
      padding: 15px 10px !important;
    }

    .container {
      display: flex;
      padding: 10px 0;
    }

    .gap {
      margin: 30px 0;
      border-top: 1px solid #ddd;
    }

    div.row input[type=text] {
      position : relative;
      width: 157px;
      margin-right:14px;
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

      With h.Div
        .Style.FloatLeft()

        If Singular.Misc.InSafe(ET.Lib.Security.ETWebSecurity.CurrentIdentity.AuthenticationType) Then
          With .Helpers.FindScreen(Of ET.Lib.Investors.ROInvestorSearchList)("Find", "Find Investor", , , , , "PreFetchInvestor", "FetchInvestor")
            .Button.ButtonSize = Singular.Web.ButtonSize.Small
            .Dialog.CriteriaGroup.AddClass("Container3")
          End With
        End If

      End With
      With h.FieldSet("Find")
        .Helpers.LabelFor(Function(c) c.InvestorCriteria.FirstName)
        .Helpers.EditorFor(Function(c) c.InvestorCriteria.FirstName).Style.MarginVH(0, 8)
        .Helpers.LabelFor(Function(c) c.InvestorCriteria.Surname)
        .Helpers.EditorFor(Function(c) c.InvestorCriteria.Surname).Style.MarginVH(0, 8)
        .Helpers.LabelFor(Function(c) c.InvestorCriteria.IDNo)
        .Helpers.EditorFor(Function(c) c.InvestorCriteria.IDNo).Style.MarginVH(0, 8)
        .Helpers.LabelFor(Function(c) c.InvestorCriteria.CellNo)
        .Helpers.EditorFor(Function(c) c.InvestorCriteria.CellNo).Style.MarginVH(0, 8)
        .Helpers.LabelFor(Function(c) c.InvestorCriteria.EmailAddress)
        .Helpers.EditorFor(Function(c) c.InvestorCriteria.EmailAddress).Style.MarginVH(0, 8)

        With .Helpers.Button(Singular.Web.DefinedButtonType.Find)
          .AddBinding(Singular.Web.KnockoutBindingString.click, "Find()")
        End With
        With .Helpers.Button("Reset Criteria", Singular.Web.ButtonMainStyle.Primary, Singular.Web.ButtonSize.Normal, Singular.Web.FontAwesomeIcon.eraser)
          .AddBinding(Singular.Web.KnockoutBindingString.click, "ViewModel.InvestorCriteria.Set({ IDNo: '', CellNo: '', FirstName: '', Surname: '', EmailAddress: ''})")
        End With
        With .Helpers.Button(Singular.Web.DefinedButtonType.Save)
          .AddBinding(Singular.Web.KnockoutBindingString.click, "Save()")
          .Enable = Function(c) c.SelectedInvestor IsNot Nothing AndAlso c.SelectedInvestor.IsDirty AndAlso c.SelectedInvestor.IsValid
        End With
      End With

      With h.TableFor(Of ET.Lib.Investors.Investor)(Function(c) c.InvestorList, False, False)
        .FirstRow.AddReadOnlyColumn(Function(c) c.FirstName + " " + c.Surname, 250, "Investor Name")
        .FirstRow.AddReadOnlyColumn(Function(c) c.IDNo, 250, "Registration Number")
        .FirstRow.AddReadOnlyColumn(Function(c) c.InvestorTypeID, 250)
        .FirstRow.AddReadOnlyColumn(Function(c) c.CellNo, 250)
        .FirstRow.AddReadOnlyColumn(Function(c) c.EmailAddress, 250)

        With .FirstRow.AddColumn("")
          With .Helpers.Button("View")
            .AddBinding(Singular.Web.KnockoutBindingString.click, "View($data)")
            .Image.SrcDefined = Singular.Web.DefinedImageType.BlankPage
          End With
        End With
        .IsVisible = Function(c) c.InvestorList IsNot Nothing AndAlso c.SelectedInvestor Is Nothing
      End With

      h.DivC("gap").IsVisible = Function(c) c.SelectedInvestor IsNot Nothing

      With h.With(Of ET.Lib.Investors.Investor)(Function(c) c.SelectedInvestor)
        .IsVisible = Function(c) c.SelectedInvestor IsNot Nothing
        With .Helpers.DivC("container")
          With .Helpers.Div()
            .Helpers.ReadOnlyRow("Name", Function(c) c.FirstName + " " + c.Surname)
            .Helpers.ReadOnlyRow("Regitration Number", Function(c) c.IDNo)
            .Helpers.ReadOnlyRowFor(Function(c) c.InvestorTypeID)
          End With

          With .Helpers.Div()
            .Helpers.ReadOnlyRowFor(Function(c) c.InvestorStatusID)
            .Helpers.ReadOnlyRowFor(Function(c) c.ReadyToInvest).AddClass("align-ind-rows")
            .Helpers.ReadOnlyRowFor(Function(c) c.FicaVerified)
          End With

          With .Helpers.Div()
            .Helpers.ReadOnlyRowFor(Function(c) c.EmailAddress)
            .Helpers.ReadOnlyRowFor(Function(c) c.CellNo)
          End With

          With .Helpers.Div()
            .Helpers.ReadOnlyRowFor(Function(c) c.TaxNumber)
            .Helpers.ReadOnlyRowFor(Function(c) c.InvestorFICAStatusIDTaxNumber)
            .Helpers.ReadOnlyRowFor(Function(c) c.TaxFailedReason)
          End With

        End With

        h.DivC("gap").IsVisible = Function(c) c.SelectedInvestor IsNot Nothing

        With h.TabControl(Function(c) ViewModel.TabIndex)
          .IsVisible = Function(c) c.SelectedInvestor IsNot Nothing
          With .AddTab("Personal Details", "Personal Details")
            With .Helpers.With(Of ET.Lib.Investors.Investor)(Function(c) c.SelectedInvestor)
              With .Helpers.DivC("container")
                With .Helpers.Div()
                  .Helpers.ReadOnlyRowFor(Function(c) c.Title)
                  .Helpers.ReadOnlyRowFor(Function(c) c.FirstName)
                  .Helpers.ReadOnlyRowFor(Function(c) c.Surname)
                  .Helpers.ReadOnlyRowFor(Function(c) c.IDNo)
                  .Helpers.ReadOnlyRowFor(Function(c) c.IDTypeID)
                  .Helpers.ReadOnlyRowFor(Function(c) c.PassportCountryOfIssueID)
                  .Helpers.ReadOnlyRowFor(Function(c) c.InvestorFICAStatusIDIdentity)
                  .Helpers.ReadOnlyRowFor(Function(c) c.IdentityFailedReason)
                  .Helpers.ReadOnlyRowFor(Function(c) c.BirthDate)
                  .Helpers.ReadOnlyRowFor(Function(c) c.Gender)
                  .Helpers.ReadOnlyRowFor(Function(c) c.RequiresInvestmentAdvice).AddClass("align-ind-rows")
                End With
                With .Helpers.Div()
                  .Helpers.ReadOnlyRowFor(Function(c) c.AddressLine1)
                  .Helpers.ReadOnlyRowFor(Function(c) c.AddressLine2)
                  .Helpers.ReadOnlyRowFor(Function(c) c.AddressLine3)
                  .Helpers.ReadOnlyRowFor(Function(c) c.City)
                  .Helpers.ReadOnlyRowFor(Function(c) c.Suburb)
                  .Helpers.ReadOnlyRowFor(Function(c) c.PostalCode)
                  .Helpers.ReadOnlyRowFor(Function(c) c.ProvinceID)
                  .Helpers.ReadOnlyRowFor(Function(c) c.CountryID)
                  .Helpers.ReadOnlyRowFor(Function(c) c.InvestorFICAStatusIDAddress)
                  .Helpers.ReadOnlyRowFor(Function(c) c.AddressFailedReason)
                  .Helpers.ReadOnlyRowFor(Function(c) c.ImportName)
                End With
              End With
            End With
          End With

          With .AddTab("Users")
            With .Helpers.With(Of ET.Lib.Investors.Investor)(Function(c) c.SelectedInvestor)
              With .Helpers.Div()
                .Helpers.ReadOnlyRowFor(Function(c) c.FirstName)
                .Helpers.ReadOnlyRowFor(Function(c) c.UserName)
                .Helpers.ReadOnlyRowFor(Function(c) c.EmailAddress)
                With .Helpers.ReadOnlyRowFor(Function(c) c.Inactive)
                  With .Helpers.Button("Options", Singular.Web.ButtonMainStyle.Warning, Singular.Web.ButtonSize.ExtraSmall, Singular.Web.FontAwesomeIcon.cog)
                    .Style.MarginI(, , , 10)
                    .IsVisible = Function(c) ViewModel.HasUserInactivityRole
                    .ClickJS = "ShowInactiveOptions(e)"
                  End With
                End With
              End With
            End With
          End With

          With .AddTab("Portfolios")
            With .Helpers.TableFor(Of ET.Lib.Investors.Investor)(Function(c) c.SelectedInvestor, False, False)
              With .AddButton("Fetch Contributions")
                .AddBinding(Singular.Web.KnockoutBindingString.click, "FetchContributions()")
                .Style.MarginVH(10, 0)
              End With
              With .AddChildTable(Of ET.Lib.Investors.ReadOnly.ROPortfolio)(Function(c) c.ROPortfolioList, False, False)
                .FirstRow.AddReadOnlyColumn(Function(c) c.PortfolioTypeID, 150)
                .FirstRow.AddReadOnlyColumn(Function(c) c.PrimaryInd, 150).AddClass("align-ind-rows")
                .FirstRow.AddReadOnlyColumn(Function(c) c.TermsAcceptedDate, 150)
                .FirstRow.AddReadOnlyColumn(Function(c) c.ClosedDate, 150)
                .FirstRow.AddReadOnlyColumn(Function(c) c.ReinvestDividends, 150).AddClass("align-ind-rows")
                .FirstRow.AddReadOnlyColumn(Function(c) c.CurrentTaxYearContributions, 250)
                .FirstRow.AddReadOnlyColumn(Function(c) c.TotalContributions, 150)
              End With
            End With
          End With

          With .AddTab("Politically Exposed")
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

          With .AddTab("Foreign Tax Details")
            With .Helpers.TableFor(Of ET.Lib.Investors.Investor)(Function(c) c.SelectedInvestor, False, False)
              With .AddChildTable(Of ET.Lib.Investors.InvestorForeignTax)(Function(c) c.InvestorForeignTaxList, True, True)
                .FirstRow.AddColumn(Function(c) c.CountryID)
                .FirstRow.AddColumn(Function(c) c.TaxNumber)
              End With
            End With
          End With

          With .AddTab("Other Documents")
            With .Helpers.Button("Fetch Debit Order Mandates")
              .AddBinding(Singular.Web.KnockoutBindingString.click, "FetchDebitOrderMandates()")
              .Style.MarginVH(10, 0)
            End With

            With .Helpers.ForEach(Of ET.Lib.CallCentre.TAUDebitOrder)(Function(c) ViewModel.DebitOrderList)
              With .Helpers.Div()
                .Helpers.ReadOnlyFor(Function(c) c.DocumentName)
                With .Helpers.Button("Download")
                  .AddBinding(Singular.Web.KnockoutBindingString.click, "DownloadDebitOrderMandate($data.ContractNo, $data.SelfLink)")
                End With
              End With
            End With
          End With

          If Singular.Security.HasAccess("Call Centre Admin.Communication Preferences") Then
            With .AddTab("Communication Preferences")
              With .Helpers.With(Of ET.Lib.Investors.Investor)(Function(c) c.SelectedInvestor)
                With .Helpers.DivC("container")
                  With .Helpers.Div()
                    .Helpers.LabelFor(Function(c) c.MainCommunicationPreferenceTypeID)
                    .Helpers.EditorFor(Function(c) c.MainCommunicationPreferenceTypeID)
                  End With
                End With
              End With
            End With
          End If

          If Singular.Security.HasAccess("Maintenance.Linked Investors") Then
            With .AddTab("Linked Investors")

              .Helpers.HTMLTag("h3").Text = Function(c) "Investors linked to " & If(c.SelectedInvestor IsNot Nothing, c.SelectedInvestor.FirstName & " " & c.SelectedInvestor.Surname, "")
              With .Helpers.TableFor(Of ET.Lib.Investors.Investor)(Function(c) c.SelectedInvestor, False, False)
                With .AddChildTable(Of ET.Lib.Investors.InvestorLink)(Function(c) c.InvestorLinkList, False, False)
                  .FirstRow.AddReadOnlyColumn(Function(c) c.LinkedFirstName)
                  .FirstRow.AddReadOnlyColumn(Function(c) c.LinkedSurname)
                  .FirstRow.AddReadOnlyColumn(Function(c) c.LinkedIDNo)
                  .FirstRow.AddColumn(Function(c) c.Capacity)
                  .FirstRow.AddColumn(Function(c) c.IsAuthorisedPerson)
                  .FirstRow.AddColumn(Function(c) c.IsMember)
                  .FirstRow.AddColumn(Function(c) c.IsControllingMember)
                  .FirstRow.AddColumn(Function(c) c.OwnershipPercentage)
                  .FirstRow.AddReadOnlyColumn(Function(c) c.InactiveDate)
                  With .FirstRow.AddColumn
                    .Style.PaddingAll("1px")
                    .Style.TextAlign = Singular.Web.TextAlign.center

                    With .Helpers.LinkFor(Function(c) "Investors.aspx?id=" & c.LinkedInvestorID, , , , Singular.Web.LinkTargetType._blank)
                      .Style("text-decoration") = "none"
                      .Helpers.Button("View Investor", Singular.Web.ButtonMainStyle.Default, Singular.Web.ButtonSize.Tiny, Singular.Web.FontAwesomeIcon.eye).PostBackType = Singular.Web.PostBackType.None
                    End With

                    With .Helpers.Button("Mark as Active/Inactive", Singular.Web.ButtonMainStyle.Warning, Singular.Web.ButtonSize.ExtraSmall, Singular.Web.FontAwesomeIcon.cog)
                      .Style.MarginI(, , , 10)
                      .ClickJS = "InactiveDate() == null ? InactiveDate(new Date()) : InactiveDate(null)"
                    End With
                  End With
                End With
              End With

              With .Helpers.Button("Link Investor", Singular.Web.ButtonMainStyle.Info, Singular.Web.ButtonSize.Small, Singular.Web.FontAwesomeIcon.userPlus)
                .AddBinding(Singular.Web.KnockoutBindingString.click, "LinkNewInvestor()")
                .Style.Margin("15px", "0", "0", "0")
              End With

              With .Helpers.DivC("gap")
              End With
              .Helpers.HTMLTag("h3").Text = Function(c) "" & If(c.SelectedInvestor IsNot Nothing, c.SelectedInvestor.FirstName & " " & c.SelectedInvestor.Surname + " Is Linked To:", "")
              With .Helpers.TableFor(Of ET.Lib.Investors.Investor)(Function(c) c.SelectedInvestor, False, False)
                With .AddChildTable(Of ET.Lib.Investors.ROInvestorLinkedTo)(Function(c) c.ROInvestorLinkedToList, False, False)
                  .FirstRow.AddReadOnlyColumn(Function(c) c.LinkedFirstName)
                  .FirstRow.AddReadOnlyColumn(Function(c) c.LinkedSurname)
                  .FirstRow.AddReadOnlyColumn(Function(c) c.LinkedIDNo)
                  .FirstRow.AddReadOnlyColumn(Function(c) c.Capacity)
                  .FirstRow.AddReadOnlyColumn(Function(c) c.IsAuthorisedPerson)
                  .FirstRow.AddReadOnlyColumn(Function(c) c.IsMember)
                  .FirstRow.AddReadOnlyColumn(Function(c) c.IsControllingMember)
                  .FirstRow.AddReadOnlyColumn(Function(c) c.OwnershipPercentage)
                  .FirstRow.AddReadOnlyColumn(Function(c) c.InactiveDate)
                  With .FirstRow.AddColumn
                    .Style.PaddingAll("1px")
                    .Style.TextAlign = Singular.Web.TextAlign.center

                    With .Helpers.LinkFor(Function(c) "Investors.aspx?id=" & c.InvestorID, , , , Singular.Web.LinkTargetType._blank)
                      .Style("text-decoration") = "none"
                      .Helpers.Button("View Investor", Singular.Web.ButtonMainStyle.Default, Singular.Web.ButtonSize.Tiny, Singular.Web.FontAwesomeIcon.eye).PostBackType = Singular.Web.PostBackType.None
                    End With
                  End With
                End With
              End With
            End With
          End If

        End With
      End With

      h.SearchDialog(Of ET.Lib.Investors.ROInvestorSearchList.CriteriaBase)("Link Investor")

    End Using
  %>

  <script type="text/javascript">

    function Find() {
      if (HasCriteria()) {
        ViewModel.CallServerMethod('FindInvestor', {
          IDNo: ViewModel.InvestorCriteria().IDNo().trim(),
          FirstName: ViewModel.InvestorCriteria().FirstName().trim(),
          Surname: ViewModel.InvestorCriteria().Surname().trim(),
          CellNo: ViewModel.InvestorCriteria().CellNo().trim(),
          Email: ViewModel.InvestorCriteria().EmailAddress().trim(), ShowLoadingBar: true
        }, function (result) {
          if (result.Success) {
            ViewModel.InvestorList.Set(result.Data)
          } else {
            Singular.AddMessage(1, 'Find Investor', result.Error).Fade(2000);
          }
        });
        ViewModel.SelectedInvestor.Set(null);
      } else {
        Singular.AddMessage(2, 'Investor Search', 'Please populate at least one of the search criteria...').Fade(8000);
      }
    }

    function View(data) {

      ViewModel.CallServerMethod('ViewInvestor', {
        InvestorID: data.InvestorID()
      }, function (result) {
        if (result.Success) {
          ViewModel.SelectedInvestor.Set(result.Data);
        } else {
          Singular.AddMessage(1, 'View Investor', result.Error).Fade(2000);
        }
      });
    }

    function Save() {
      ViewModel.CallServerMethod('SaveInvestor', { SelectedInvestor: ViewModel.SelectedInvestor.Serialise(), ShowLoadingBar: true}, function (result) {
        if (result.Success) {
          Singular.AddMessage(3, 'Save', 'Saved Successfully.').Fade(2000);
        } else {
          Singular.AddMessage(1, 'Error Saving', result.ErrorText).Fade(2000);
        }
      });
    }

    function HasCriteria() {
      if(ViewModel.InvestorCriteria().Serialise()) {
        if (ViewModel.InvestorCriteria().FirstName().trim() == ""
          && ViewModel.InvestorCriteria().Surname().trim() == ""
          && ViewModel.InvestorCriteria().IDNo().trim() == ""
          && ViewModel.InvestorCriteria().CellNo().trim() == ""
          && ViewModel.InvestorCriteria().EmailAddress().trim() == "") {
          return false;
        }
      }
      return true;
    }

    function FetchContributions() {
      ViewModel.CallServerMethod('FetchContributions', { InvestorID: ViewModel.SelectedInvestor().InvestorID(), ROPortfolioList: ViewModel.SelectedInvestor().ROPortfolioList.Serialise(), ShowLoadingBar: true }, function (result) {
        if (!result.Data) {
          Singular.AddMessage(1, 'Fetching Investor Contributions', result.ErrorText).Fade(5000);
        } else {
          ViewModel.SelectedInvestor().ROPortfolioList.Set(result.Data)
        }
      })
    }

    function FetchDebitOrderMandates() {
      ViewModel.CallServerMethod('FetchDebitOrderMandates', { InvestorID: ViewModel.SelectedInvestor().InvestorID(), ROPortfolioList: ViewModel.SelectedInvestor().ROPortfolioList.Serialise(), ShowLoadingBar: true }, function (result) {
        if (!result.Data) {
          Singular.AddMessage(1, 'Fetching Debit Order Mandates', result.ErrorText).Fade(5000);
        } else {
          ViewModel.DebitOrderList.Set(result.Data)
        }
      })
    }

    function DownloadDebitOrderMandate(ContractNo, SelfLink) {
      ViewModel.DownloadFile('DownloadDebitOrderMandate', {
        ContractNo: ContractNo,
        SelfLink: SelfLink,
        IDNo: ViewModel.SelectedInvestor().IDNo(),
        ShowLoadingBar: true
      }, function () { })
    }

    function ShowComTypeChangeDiag() {
      if (ViewModel.SelectedInvestor().IsDirty() && !ViewModel.HasConfirmedComChange() && ViewModel.TabIndex() == 6) {
        Singular.ShowMessage("Confirm Change", "Changing the investor's main communication preference type will update their communication preferences for the following communication types: <li>OTP <li>Trade Instruction Notification <li>Cash Deposits/Withdrawals Notification <li>Login Notification");
        ViewModel.HasConfirmedComChange(true);
      }
    }

    function ShowInactiveOptions(e) {
      Singular.ContextMenu.Show([
        { Text: 'Mark As Inactive', Key: true, Icon: 'fa fa-thumbs-down' },
        { Text: 'Mark As Active', Key: false, Icon: 'fa fa-thumbs-up' }
      ], e.target, function (item, e) {
        Singular.ContextMenu.Hide();
        ViewModel.SelectedInvestor().Inactive(item.Key);
      });
    }

    function PreFetchInvestor(obj) {
      ViewModel.ROInvestorSearchListCriteria();
      obj.FindDialog.width(900);
    }

    function FetchInvestor(ID, Obj, Dlg) {

      if (Dlg) Dlg.dialog('close');

      ViewModel.CallServerMethod('GetInvestorFull', { InvestorID: ID, ShowLoadingBar: true }, function (data) {
        // new full fetch
        ViewModel.SelectedInvestor.Set(data.Investor);
        ViewModel.HasUserInactivityRole(data.HasUserInactivityRole);

        ViewModel.TabIndex(0);

        if (ViewModel.SelectedInvestor().Task() != null) {
          let task = ViewModel.SelectedInvestor().Task();
          EnableTaskStatusField(
            task,
            ClientData.TaskStatusSubTypeList.find(c => c.TaskStatusSubTypeID === task.TaskStatusSubTypeID())
          )
        }
      }, true);
    }

    function LinkNewInvestor() {

      Singular.ShowScreenFind(ViewModel, ViewModel.ROInvestorSearchListCriteria, 'ROInvestorSearchListFind', false, false, function () {
        // pre request
        ViewModel.ROInvestorSearchListCriteria();
      }, false, function (ID, Obj, Dlg) {
        // on row select
        Dlg.dialog('close');
        var il = ViewModel.SelectedInvestor().InvestorLinkList.AddNew();
        il.InvestorID(ViewModel.SelectedInvestor().InvestorID());
        il.LinkedInvestorID(Obj.InvestorID);
        il.LinkedFirstName(Obj.FirstName);
        il.LinkedSurname(Obj.Surname);
        il.LinkedIDNo(Obj.IDNo);
      });

    }

  </script>
</asp:Content>
