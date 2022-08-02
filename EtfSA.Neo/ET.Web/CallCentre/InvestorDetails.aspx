<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master"
  CodeBehind="InvestorDetails.aspx.vb" Inherits="ET.Web.InvestorDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

  <%
    Using h = Helpers

      With h.Toolbar()
        .Helpers.HTML.Heading2("Investor Change Requests")

      End With

      h.MessageHolder()

      With h.FieldSet("Find")
        .Helpers.EditorRowFor(Function(c) c.FindIDNo)
        With .Helpers.Button(Singular.Web.DefinedButtonType.Find)
          .AddBinding(Singular.Web.KnockoutBindingString.click, "Refetch()")
        End With
      End With

      With h.TableFor(Of ET.Lib.Investors.InvestorHistory)(Function(c) c.InvestorHistoryList, False, False)

        .FirstRow.AddReadOnlyColumn(Function(c) c.FirstName, 250)
        .FirstRow.AddReadOnlyColumn(Function(c) c.IDNo, 250)
        .FirstRow.AddReadOnlyColumn(Function(c) c.ChangeStatusReadable, 60)

        With .FirstRow.AddColumn("")
          With .Helpers.Button("View")
            .AddBinding(Singular.Web.KnockoutBindingString.click, "AssignInvestorData($data)")
            .Image.SrcDefined = Singular.Web.DefinedImageType.BlankPage
          End With
        End With
        With .FirstRow.AddColumn("")
          With .Helpers.Button("Authorise")
            .AddBinding(Singular.Web.KnockoutBindingString.click, "CheckUserID($data)")
            .Image.SrcDefined = Singular.Web.DefinedImageType.BlankPage
          End With
        End With
        With .FirstRow.AddColumn("")
          With .Helpers.Button("Reject")
            .AddBinding(Singular.Web.KnockoutBindingString.click, "Reject($data)")
            .Image.SrcDefined = Singular.Web.DefinedImageType.BlankPage

          End With
        End With

      End With

      'Investor dialog
      'With h.Div
      '  .Bindings.AddDialogBinding(Function(c) c.SelectedHistory IsNot Nothing, Function(c) "Investor Details")
      '  .Style.Width = 500

      '  With .Helpers.With(Of ET.Lib.Investors.Investor)(Function(c) c.SelectedHistory)

      '    .Helpers.ReadOnlyRowFor(Function(c) c.FirstName)
      '    .Helpers.ReadOnlyRowFor(Function(c) c.Surname)
      '    .Helpers.ReadOnlyRowFor(Function(c) c.IDNo)
      '    .Helpers.ReadOnlyRowFor(Function(c) c.IDTypeID)
      '    .Helpers.ReadOnlyRowFor(Function(c) c.Title)
      '    .Helpers.ReadOnlyRowFor(Function(c) c.TaxNumber)
      '    .Helpers.ReadOnlyRowFor(Function(c) c.PostalCode)
      '    .Helpers.ReadOnlyRowFor(Function(c) c.AddressLine1)
      '    .Helpers.ReadOnlyRowFor(Function(c) c.AddressLine2)
      '    .Helpers.ReadOnlyRowFor(Function(c) c.AddressLine3)
      '    .Helpers.ReadOnlyRowFor(Function(c) c.City)
      '    .Helpers.ReadOnlyRowFor(Function(c) c.Suburb)
      '    .Helpers.ReadOnlyRowFor(Function(c) c.PostalCode)
      '    .Helpers.ReadOnlyRowFor(Function(c) c.EmailAddress)
      '    .Helpers.ReadOnlyRowFor(Function(c) c.UserName)
      '    .Helpers.ReadOnlyRowFor(Function(c) c.CellNo)
      '    .Helpers.ReadOnlyRowFor(Function(c) c.RequiresInvestmentAdvice)

      '  End With

      '  With h.Div()
      '    With .Helpers.With(Of ET.Lib.Investors.Investor)(Function(c) c.CurrentInvestor)

      '      .Helpers.ReadOnlyRowFor(Function(c) c.FirstName)
      '      .Helpers.ReadOnlyRowFor(Function(c) c.Surname)
      '      .Helpers.ReadOnlyRowFor(Function(c) c.IDNo)
      '      .Helpers.ReadOnlyRowFor(Function(c) c.IDTypeID)
      '      .Helpers.ReadOnlyRowFor(Function(c) c.Title)
      '      .Helpers.ReadOnlyRowFor(Function(c) c.TaxNumber)
      '      .Helpers.ReadOnlyRowFor(Function(c) c.PostalCode)
      '      .Helpers.ReadOnlyRowFor(Function(c) c.AddressLine1)
      '      .Helpers.ReadOnlyRowFor(Function(c) c.AddressLine2)
      '      .Helpers.ReadOnlyRowFor(Function(c) c.AddressLine3)
      '      .Helpers.ReadOnlyRowFor(Function(c) c.City)
      '      .Helpers.ReadOnlyRowFor(Function(c) c.Suburb)
      '      .Helpers.ReadOnlyRowFor(Function(c) c.PostalCode)
      '      .Helpers.ReadOnlyRowFor(Function(c) c.EmailAddress)
      '      .Helpers.ReadOnlyRowFor(Function(c) c.UserName)
      '      .Helpers.ReadOnlyRowFor(Function(c) c.CellNo)
      '      .Helpers.ReadOnlyRowFor(Function(c) c.RequiresInvestmentAdvice)
      '    End With
      '  End With
      'End With

      With h.Dialog(Function(c) c.InvestorInfoHistory.SelectedHistory IsNot Nothing, Function(c) "Investor Details", "CloseHistoryDialog")
        .Style.Width = 600

        With h.Div()
          With .Helpers.With(Of ET.Lib.CallCentre.InvestorHistoryInfo)(Function(c) c.InvestorInfoHistory)

            With .Helpers.With(Of ET.Lib.Investors.Investor)(Function(c) c.SelectedHistory)

              .Helpers.ReadOnlyRowFor(Function(c) c.FirstName)
              .Helpers.ReadOnlyRowFor(Function(c) c.Surname)
              .Helpers.ReadOnlyRowFor(Function(c) c.IDNo)
              .Helpers.ReadOnlyRowFor(Function(c) c.IDTypeID)
              .Helpers.ReadOnlyRowFor(Function(c) c.Title)
              .Helpers.ReadOnlyRowFor(Function(c) c.TaxNumber)
              .Helpers.ReadOnlyRowFor(Function(c) c.PostalCode)
              .Helpers.ReadOnlyRowFor(Function(c) c.AddressLine1)
              .Helpers.ReadOnlyRowFor(Function(c) c.AddressLine2)
              .Helpers.ReadOnlyRowFor(Function(c) c.AddressLine3)
              .Helpers.ReadOnlyRowFor(Function(c) c.City)
              .Helpers.ReadOnlyRowFor(Function(c) c.Suburb)
              .Helpers.ReadOnlyRowFor(Function(c) c.PostalCode)
              .Helpers.ReadOnlyRowFor(Function(c) c.EmailAddress)
              .Helpers.ReadOnlyRowFor(Function(c) c.UserName)
              .Helpers.ReadOnlyRowFor(Function(c) c.CellNo)
              .Helpers.ReadOnlyRowFor(Function(c) c.RequiresInvestmentAdvice)
            End With

            With .Helpers.With(Of ET.Lib.Investors.Investor)(Function(c) c.CurrentInvestor)

              .Helpers.ReadOnlyRowFor(Function(c) c.FirstName)
              .Helpers.ReadOnlyRowFor(Function(c) c.Surname)
              .Helpers.ReadOnlyRowFor(Function(c) c.IDNo)
              .Helpers.ReadOnlyRowFor(Function(c) c.IDTypeID)
              .Helpers.ReadOnlyRowFor(Function(c) c.Title)
              .Helpers.ReadOnlyRowFor(Function(c) c.TaxNumber)
              .Helpers.ReadOnlyRowFor(Function(c) c.PostalCode)
              .Helpers.ReadOnlyRowFor(Function(c) c.AddressLine1)
              .Helpers.ReadOnlyRowFor(Function(c) c.AddressLine2)
              .Helpers.ReadOnlyRowFor(Function(c) c.AddressLine3)
              .Helpers.ReadOnlyRowFor(Function(c) c.City)
              .Helpers.ReadOnlyRowFor(Function(c) c.Suburb)
              .Helpers.ReadOnlyRowFor(Function(c) c.PostalCode)
              .Helpers.ReadOnlyRowFor(Function(c) c.EmailAddress)
              .Helpers.ReadOnlyRowFor(Function(c) c.UserName)
              .Helpers.ReadOnlyRowFor(Function(c) c.CellNo)
              .Helpers.ReadOnlyRowFor(Function(c) c.RequiresInvestmentAdvice)
            End With

          End With
        End With

      End With

    End Using

  %>

  <script type="text/javascript">

    var Update = function (doc) {
      if (!doc.Done()) {
        if (doc.AuthType()) {
          var Parent = doc.GetParent();
          if (doc.AuthType() == 2 && !doc.DocumentRejectionReasonID()) {
            Singular.ShowMessage('Update', 'Please select a rejected reason.');
          } else if (doc.AuthType() == 1 && doc.DocumentTypeID() == 6 && (!Parent.BranchCode() || !Parent.AccountNo() || !Parent.BankID())) {
            Singular.ShowMessage('Update', 'Please enter the bank details that are in the document.');
          } else {
            doc.Done(1);
          ViewModel.CallServerMethod('Update', 
            {
              InvestorDocumentID: doc.InvestorDocumentID(), AuthType: doc.AuthType(), RejectReason: doc.RejectReason(),
            BranchCode: Parent.BranchCode(), AccNo: Parent.AccountNo(), BankID: Parent.BankID()
            },
              function (args) {
                if (args.Success) {
                  doc.Done(2);
                } else {
                  alert('Error: ' + args.ErrorText);
                  doc.Done(0);
                }
            });
          }
        } else {
          Singular.ShowMessage('Update', 'Please select Authorise or Reject first.');
        }
      }

    }

    var CheckUserID = function (InvestorHistory) {
        ViewModel.CallServerMethod('CheckUserID', { UserIDChanged: InvestorHistory.UserIDChanged() }, function (result) {
            if (result.Success) {
                Authorise(InvestorHistory);
            } else {
                Singular.ShowMessage('Authorisation Denied', result.ErrorText);
            }
        })
    }

    var Authorise = function(InvestorHistory){
        ViewModel.CallServerMethod('AuthoriseChange', { InvestorHistory: InvestorHistory.Serialise(), AuthoriseOrReject: 1 }, function (result) {
          if (result.Success) {
            ViewModel.SelectedHistory.Set(null);
            Refetch();
            Singular.ShowMessage('Authorisation Successful', 'The change request has been authorised.');
          } else {
            Singular.ShowMessage('Authorisation Denied', result.ErrorText);
          }
        });
    }

    var Reject = function(InvestorHistory){
        ViewModel.CallServerMethod('AuthoriseChange', { InvestorHistory: InvestorHistory.Serialise(), AuthoriseOrReject: 2 }, function (investorHistoryList) {
          ViewModel.InvestorHistoryList(investorHistoryList);
        },true);
}

    //RejectReason: doc.RejectReason(),
    var Refetch = function () {
      Singular.SendROCommand('Find', ViewModel.FindIDNo(), function (data) {
        var x = 1;
      });
    };

    var AllDone = function (emp){
      for (var i = 0; i < emp.RODocumentList().length; i++) {
        if (emp.RODocumentList()[i].Done() != 2) return false;
      }
      return true;
    }

    var AllInvestorsDone = function () {
      for (var i = 0; i < ViewModel.ROInvestorList().length; i++) {
        if (ViewModel.ROInvestorList()[i].Done() != 2) return false;
      }
      return true;
    }

    $(document).ready(function () {

      setTimeout(function () {

        ViewModel.CallServerMethod('RefreshLock', {}, function (args) {
          if (!args.Success) {
            alert('Error refreshing locks, page will now reload...')
            window.location = '.';
          }
        });

      }, 5 * 60 * 1000);

    });

    var AssignInvestorData = function (data) {
      console.log("here")
      ViewModel.InvestorInfoHistory.SelectedHistory.Set(data)
      console.log(ViewModel.InvestorInfoHistory())
      console.log(ViewModel.InvestorInfoHistory)

      ViewModel.CallServerMethod('GetSelectedInvestorData', { InvestorID: data.InvestorID() }, function (investor) {
        ViewModel.InvestorInfoHistory.CurrentInvestor.Set(investor);
      }, true);
    }

    var CloseHistoryDialog = function (data) {
      ViewModel.InvestorInfo.SelectedHistory.Set(null)
    }

  </script>
</asp:Content>

