<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master"
  CodeBehind="InvestorDetails.aspx.vb" Inherits="ET.Web.InvestorDetails" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
  <style type="text/css">

     .boldText {
        font-weight : bold
     }

  </style>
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

      With h.Dialog(Function(c) c.InvestorChangeDetailList.Count > 0, Function(c) "Investor Details", "CloseHistoryDialog()")
        .Style.Width = 600

        With .Helpers.TableReadOnlyFor(Of ET.Lib.CallCentre.InvestorChangeDetails)(Function(c) c.InvestorChangeDetailList, "No investor data found")
          .FirstRow.AddReadOnlyColumn(Function(c) c.FieldName, 200).CellBindings.AddCSSClassBinding(Function(c) c.HasChanged, "boldText")
          .FirstRow.AddReadOnlyColumn(Function(c) c.OldValue, 200).CellBindings.AddCSSClassBinding(Function(c) c.HasChanged, "boldText")
          .FirstRow.AddReadOnlyColumn(Function(c) c.NewValue, 200).CellBindings.AddCSSClassBinding(Function(c) c.HasChanged, "boldText")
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
      ViewModel.SelectedHistory(data)
      ViewModel.CallServerMethod('GetSelectedInvestorData', { InvestorID: data.InvestorID(), selectedHistory: ViewModel.SelectedHistory.Serialise() }, function (data) {
        ViewModel.InvestorChangeDetailList.Set(data);
      }, true);
    }

    var CloseHistoryDialog = function () {
      ViewModel.InvestorChangeDetailList.Clear
    }

  </script>
</asp:Content>

