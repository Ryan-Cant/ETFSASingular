<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master"
  CodeBehind="BankingDetailsAuthorisation.aspx.vb" Inherits="ET.Web.BankingDetailsAuthorisation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
  <link rel="text/javascript" href="../Scripts/Pages/BankDetailsAuthorisation.js" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

  <%
    Using h = Helpers

      With h.Toolbar()
        .Helpers.HTML.Heading2("Banking Details Authorisation")

      End With

      h.MessageHolder()

      With h.FieldSet("Find")
        .Helpers.EditorRowFor(Function(c) c.FindIDNo)
        .Helpers.EditorRowFor(Function(c) c.IncludeOld)

        With .Helpers.Button(Singular.Web.DefinedButtonType.Find)
          .AddBinding(Singular.Web.KnockoutBindingString.click, "Refetch()")
          .Attributes.Add("type", "submit")
          .Style.MarginVH(5, 0)
        End With
      End With


      With h.TableFor(Of ET.Lib.CallCentre.Documents.ROInvestor)(Function(c) c.ROInvestorList, False, False)

        .FirstRow.AddReadOnlyColumn(Function(c) c.InvestorName, 250)
        .FirstRow.AddReadOnlyColumn(Function(c) c.IDNo, 250)
        .FirstRow.AddReadOnlyColumn(Function(c) c.ThirdPartyInd, 50)

        With .FirstRow.AddColumn("")
          With .Helpers.Button("View")
            .AddBinding(Singular.Web.KnockoutBindingString.click, "ViewModel.SelectedInvestor($data)")
            .Image.SrcDefined = Singular.Web.DefinedImageType.BlankPage
          End With
        End With

        With .AddChildTable(Of ET.Lib.Investors.InvestorBankDetailDocument)(Function(c) c.InvestorBankDetailDocumentList, True, True)
          .AddNewButton.AddBinding(Singular.Web.KnockoutBindingString.disable, "DisAddBtn($data)")
          .RemoveButton.IsVisible = Function(c) c.AuthType = ET.Lib.CallCentre.Documents.AuthTypes.Rejected
          .RemoveButton.AddBinding(Singular.Web.KnockoutBindingString.click, "DeleteInvestorBankDetailDocument($data)")
          With .FirstRow.AddColumn(Function(c) c.DocumentTypeID, 200)
            .Editor.AddBinding(Singular.Web.KnockoutBindingString.enable, Function(c) c.CreatedBy Is Nothing)
          End With

          With .FirstRow.AddColumn("Document")
            With .Helpers.DocumentManager(Function(c) c.Document)
              .AllowOverwrite = False

            End With
            .AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.Done = 0)
            .AddBinding(Singular.Web.KnockoutBindingString.enable, Function(c) c.CreatedBy Is Nothing)
          End With
          With .FirstRow.AddColumn(Function(c) c.AuthType, 100)
            .Editor.AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) Not c.IsNew AndAlso c.Done <> 2 AndAlso c.CreatedBy <> ViewModel.currentUserID)
            .HeaderBindings.Add(Singular.Web.KnockoutBindingString.visible, "NotAllDone($data)")
            .Editor.AddBinding(Singular.Web.KnockoutBindingString.disable, Function(c) c.Done = 2)
          End With

          'Update
          With .FirstRow.AddColumn("")
            With .Helpers.Button("Update")
              .Image.SrcDefined = Singular.Web.DefinedImageType.Disk
              .AddBinding(Singular.Web.KnockoutBindingString.click, "Update($data)")
              .AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.Done = 0 AndAlso c.CreatedBy <> ViewModel.currentUserID)
            End With
            With .Helpers.HTMLTag("span", "Updating...")
              .AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.Done = 1)
            End With


            With .Helpers.HTMLTag("span", "You not authorised to reject/authorise this Document")
              .AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) Not c.CreatedBy Is Nothing AndAlso c.CreatedBy = ViewModel.currentUserID AndAlso c.Done <> 2)
            End With


            With .Helpers.Image
              .AddBinding(Singular.Web.KnockoutBindingString.src, "'../Singular/Images/' + (AuthType() == 1 ? 'IconAuth.png' : 'IconError.png')")
              .AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.Done = 2)
            End With
          End With

          'Save
          With .FirstRow.AddColumn("")
            With .Helpers.Button("Save")
              .Image.SrcDefined = Singular.Web.DefinedImageType.Disk
              .AddBinding(Singular.Web.KnockoutBindingString.click, "Save($data)")
              .AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.CreatedBy Is Nothing)
            End With
          End With
          '"$data.IsSelfDirty()"
          With .AddRow
            'Rejected Reason
            .IncludeInHeader = False
            .AddBinding(Singular.Web.KnockoutBindingString.if, Function(c) c.AuthType = ET.Lib.CallCentre.Documents.AuthTypes.Rejected AndAlso c.RejectedBy Is Nothing)

            With .AddColumn(Function(c) c.DocumentRejectionReasonID)
              .Editor.AddBinding(Singular.Web.KnockoutBindingString.enable, Function(c) c.Done = 0)
              .ColSpan = 4
            End With
          End With

          With .AddRow
            'Rejected Reason
            .IncludeInHeader = False
            .AddBinding(Singular.Web.KnockoutBindingString.if, Function(c) c.AuthType = ET.Lib.CallCentre.Documents.AuthTypes.Rejected AndAlso c.RejectedBy > 0)

            With .AddColumn(Function(c) c.RejectedReason)
              .Editor.AddBinding(Singular.Web.KnockoutBindingString.enable, Function(c) c.Done = 0)
              .ColSpan = 4
            End With
          End With

        End With
      End With

      With h.Dialog(Function(c) c.SelectedInvestor, Function(c) "Investor Details", "ViewModel.SelectedInvestor.Clear")
        .Style.Width = 500

        With .Helpers.With(Of ET.Lib.CallCentre.Documents.ROInvestor)(Function(c) c.SelectedInvestor)
          .AddClass("view-investor-details")
          With .Helpers.ReadOnlyRowFor(Function(c) c.InvestorName)
            .AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) Not c.ThirdPartyInd)
          End With
          .Helpers.ReadOnlyRowFor(Function(c) c.AccountName).AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.ThirdPartyInd)
          .Helpers.ReadOnlyRowFor(Function(c) c.IDNo).AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) Not c.ThirdPartyInd)
          .Helpers.ReadOnlyRowFor(Function(c) c.ThirdPartyIDNo).AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.ThirdPartyInd)
          .Helpers.ReadOnlyRowFor(Function(c) c.BankName)
          .Helpers.ReadOnlyRowFor(Function(c) c.AccountNo)
          .Helpers.ReadOnlyRowFor(Function(c) c.BranchCode)
          .Helpers.ReadOnlyRowFor(Function(c) c.FailedMessage)
          .Helpers.ReadOnlyRowFor(Function(c) c.OldInd)
          .Helpers.ReadOnlyRowFor(Function(c) c.ThirdPartyInd)


        End With

      End With

    End Using

  %>

  <script type="text/javascript">

    var DisAddBtn = function (ibd) {
      var authorisedCount = 0;
      for (var i = 0; i < ibd.InvestorBankDetailDocumentList().length; i++) {
        if (ibd.InvestorBankDetailDocumentList()[i].AuthType() != 2) {
          authorisedCount += 1
        }
      }
      return authorisedCount == 2
    }

    var NotAllDone = function (inv) {
      if (AllDone(inv) == true) {
        return false;
      } else {
        return true
      }
    }

    var DeleteInvestorBankDetailDocument = function (InvestorBankDetailDocument) {
      Singular.ShowMessageQuestion('Delete Document', 'Are you sure you want to delete this document?', function () {
        if (InvestorBankDetailDocument.InvestorBankDetailDocumentID()) {
          ViewModel.CallServerMethod('DeleteInvestorBankDetailDocument', { InvestorBankDetailDocumentID: InvestorBankDetailDocument.InvestorBankDetailDocumentID(), IDNo: ViewModel.IDNo() }, function (result) {
            if (result.Success) {
              ViewModel.ROInvestorList.Set(result.Data);
              Singular.ShowMessage('Deleted', 'Item Successfully deleted');
            } else {
              Singular.ShowMessage('Error Deleting', result.ErrorText);
            }
          });
        } else {
          Refetch(1);
        }
      }, true);
    }

    var showColumn = function (obj) {

      if (ViewModel.ROInvestorList().length == 1) {
        DisAddBtn();
        if (ViewModel.ROInvestorList()[0].InvestorBankDetailDocumentList().length == 1) {

          if (ViewModel.ROInvestorList()[0].InvestorBankDetailDocumentList()[0].CreatedBy() != null && ViewModel.ROInvestorList()[0].InvestorBankDetailDocumentList()[0].CreatedBy() != ViewModel.currentUserID()) {
            ViewModel.ViewColumnInd(true);
            return true;
          } else {
            ViewModel.ViewColumnInd(false);
            return false;
          }


        }
      }
    }



    var Update = function (doc) {
      if (!doc.Done()) {
        if (doc.AuthType()) {
          var Parent = doc.GetParent();
          if (doc.AuthType() == 2 && !doc.DocumentRejectionReasonID()) {
            Singular.ShowMessage('Update', 'Please select a rejected reason.');
          } else {
            doc.Done(1);
            ViewModel.CallServerMethod('Update',
              {
                InvestorBankDetailDocumentID: doc.InvestorBankDetailDocumentID(),
                AuthType: doc.AuthType(),
                RejectReason: doc.RejectReason(),
                IDNo: Parent.IDNo(),
                DocumentTypeID: doc.DocumentTypeID()
              },
              function (result) {
                if (result.Success) {

                  ViewModel.ROInvestorList.Set(result.Data);
                  doc.Done(2);
                } else {
                  Singular.ShowMessage('Error', result.ErrorText);
                  doc.Done(0);
                }
              });

          }
        } else {
          Singular.ShowMessage('Update', 'Please select Authorise or Reject first.');
        }
      }

    }

    var Save = function (InvestorBankDetailDocument) {
      var x = 1;
      var Parent = InvestorBankDetailDocument.GetParent();

      Singular.Validation.IfValid(InvestorBankDetailDocument, function () {
        ViewModel.CallServerMethod('SaveInvestorBankDetailDocument', {
          InvestorBankDetailDocument: InvestorBankDetailDocument.Serialise(),
          Investor: Parent.Serialise()
        }, function (result) {
          if (result.Success) {
            ViewModel.ROInvestorList.Set(result.Data);
            Singular.ShowMessage("Saved", "Investor saved Successfully");
          } else {
            Singular.ShowMessage("Error", result.ErrorText);
          }
        });
      }, true);
    }

    //var SaveDocuments = function () {
    //    ViewModel.CallServerMethod('SaveInvestor', { CurrentInvestor: ViewModel.CurrentInvestor.Serialise() }, function (result) {
    //        ViewModel.FilteredInvestorList(result.Data);
    //        ViewModel.SelectedHistory.Set(null);

    //    });
    //}         

    //RejectReason: doc.RejectReason(),

    var Refetch = function () {
      var id = arguments.length == 0 ? ViewModel.FindIDNo() : ViewModel.IDNo();

      ViewModel.CallServerMethod('FindInvestor', { IDNo: id, IncludeOld: ViewModel.IncludeOld() }, function (data) {
        if (data.Success) {
          ViewModel.ROInvestorList.Set(data.Data);
        }
      });
    };

    var saveClient = function () {
      Singular.SendCommand('Save');
    }

    var CheckInvestor = function (ROInvestor) {
      var x = 1;
      ViewModel.CallServerMethod('CheckPending', { InvestorID: ROInvestor.InvestorID() }, function (result) {
        if (result.Success) {
          GetInvestor(ROInvestor);
        } else {
          Singular.ShowMessage('Edit Investor', result.ErrorText);
        }
      })
    }

    var GetInvestor = function (ROInvestor) {
      ViewModel.CallServerMethod('GetInvestor', { InvestorID: ROInvestor.InvestorID() }, function (result) {
        ViewModel.SelectedHistory.Set(result.Data);

      });
    }


    var AllDone = function (emp) {
      for (var i = 0; i < emp.InvestorBankDetailDocumentList().length; i++) {
        if (emp.InvestorBankDetailDocumentList()[i].Done() != 2) return false;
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

    var OnDialogClose = function () {
      if (ViewModel.SelectedHistory()) {
        ViewModel.EditInd(false);
        ViewModel.ViewInd(false);
        ViewModel.SelectedHistory.Set(null);
      }
    }

  </script>
</asp:Content>
