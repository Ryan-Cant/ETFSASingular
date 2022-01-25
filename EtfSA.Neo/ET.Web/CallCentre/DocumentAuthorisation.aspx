<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master"
  CodeBehind="DocumentAuthorisation.aspx.vb" Inherits="ET.Web.DocumentAuthorisation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

  <%
    Using h = Helpers

      With h.Toolbar()
        .Helpers.HTML.Heading2("Document Authorisation")

      End With

      h.MessageHolder()

      With h.FieldSet("Find")
        .Helpers.EditorRowFor(Function(c) c.FindIDNo)
        With .Helpers.Button(Singular.Web.DefinedButtonType.Find)
          .AddBinding(Singular.Web.KnockoutBindingString.click, "Refetch()")
        End With
      End With

      With h.TableFor(Of ET.Lib.CallCentre.Documents.ROInvestor)(Function(c) c.ROInvestorList, False, False)
        .FirstRow.AddReadOnlyColumn(Function(c) c.InvestorName, 250)
        .FirstRow.AddReadOnlyColumn(Function(c) c.IDNo, 250)
        .FirstRow.AddReadOnlyColumn(Function(c) c.Done, 60)
        .FirstRow.AddReadOnlyColumn(Function(c) c.ThirdPartyInd, 60)

        With .FirstRow.AddColumn("")
          With .Helpers.Button("View")
            .AddBinding(Singular.Web.KnockoutBindingString.click, "ViewModel.SelectedInvestor($data)")
            .Image.SrcDefined = Singular.Web.DefinedImageType.BlankPage
          End With
          With .Helpers.Button("Edit")
            .AddBinding(Singular.Web.KnockoutBindingString.click, "CheckInvestor($data)")
            .Image.SrcDefined = Singular.Web.DefinedImageType.BlankPage
            .AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) Not c.ThirdPartyInd)
          End With
          With .Helpers.Button("CreateTAUProfile", "Create TAU Profile")
            .AddBinding(Singular.Web.KnockoutBindingString.enable, Function(c) c.CanCreateTAUProfileInd = True)
            .AddBinding(Singular.Web.KnockoutBindingString.click, "CreateTAUProfile($data)")
            .Image.SrcDefined = Singular.Web.DefinedImageType.BlankPage
            .AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) Not c.ThirdPartyInd)
          End With
        End With

        With .AddChildTable(Of ET.Lib.CallCentre.Documents.RODocument)(Function(c) c.RODocumentList, ViewModel.UserIsInRollInd, False)

          'Document Type
          With .FirstRow.AddColumn(Function(c) c.DocumentTypeID, 200)
            .Editor.AddBinding(Singular.Web.KnockoutBindingString.disable, Function(c) Not c.IsNew)
          End With

          'Document link
          With .FirstRow.AddColumn("Document")
            .Style.Width = 350
            .Helpers.DocumentManager(Function(c) c.Document)
          End With
          With .FirstRow.AddColumn("")

            With .Helpers.Button("Reject")
              .Image.SrcDefined = Singular.Web.DefinedImageType.Disk
              .AddBinding(Singular.Web.KnockoutBindingString.click, "RejectOrAuthorise($data, 2)")
              .AddBinding(Singular.Web.KnockoutBindingString.visible, "CanAuthoriseDocumentType($data)")
            End With

            With .Helpers.Button("Authorise")
              .Image.SrcDefined = Singular.Web.DefinedImageType.Right
              .AddBinding(Singular.Web.KnockoutBindingString.click, "RejectOrAuthorise($data, 1)")
              .AddBinding(Singular.Web.KnockoutBindingString.visible, "CanAuthoriseDocumentType($data)")
            End With

            With .Helpers.HTMLTag("span", "Please navigate to <a href=./BankingDetailsAuthorisation.aspx>Banking Detail Authorisation screen<a/> to update these details.")
              .AddBinding(Singular.Web.KnockoutBindingString.visible, "CantAuthoriseDocumentType($data)")
            End With

            With .Helpers.HTMLTag("span", "Updating...")
              .AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.Done = ET.Lib.CommonData.Enums.DocumentUploadStage.Busy)
            End With
            With .Helpers.Image
              .AddBinding(Singular.Web.KnockoutBindingString.src, "AuthorisationIcon($data)")
              .AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.Done = ET.Lib.CommonData.Enums.DocumentUploadStage.Done)
            End With
          End With

          With .FirstRow.AddColumn("")
            With .Helpers.Button("Clear")
              .Image.SrcDefined = Singular.Web.DefinedImageType.Clear
              .AddBinding(Singular.Web.KnockoutBindingString.click, "DeleteCurrentRow($parent, $data)")
              .AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.IsNew)
            End With
          End With

          '"$data.IsSelfDirty()"
          With .AddRow
            .AddBinding(Singular.Web.KnockoutBindingString.visible, "HideRejectionReason($data)")
            'Rejected Reason
            .IncludeInHeader = False
            .AddBinding(Singular.Web.KnockoutBindingString.if, Function(c) Not c.IsNew AndAlso Not c.Done)

            With .AddColumn(Function(c) c.DocumentRejectionReasonID)
              .Editor.AddBinding(Singular.Web.KnockoutBindingString.enable, Function(c) c.Done = ET.Lib.CommonData.Enums.DocumentUploadStage.NotBusy)
              .ColSpan = 4
            End With
          End With

          With .AddRow
            .AddBinding(Singular.Web.KnockoutBindingString.visible, "HideRejectionReason($data)")

            'Rejected Reason
            .IncludeInHeader = False
            .AddBinding(Singular.Web.KnockoutBindingString.if, Function(c) Not c.IsNew AndAlso c.Done)

            With .AddColumn(Function(c) c.RejectReason)
              .Editor.AddBinding(Singular.Web.KnockoutBindingString.enable, Function(c) c.Done = ET.Lib.CommonData.Enums.DocumentUploadStage.NotBusy)
              .ColSpan = 4
            End With
          End With

          With .AddRow
            'Bank details
            .IncludeInHeader = False
            .AddBinding(Singular.Web.KnockoutBindingString.if, Function(c) c.IsBankStatement)

            With .AddColumn("")
              .ColSpan = 4
              .AddBinding(Singular.Web.KnockoutBindingString.enableChildren, Function(c) c.Done = 0)
              .Helpers.EditorRowFor(Function(c) c.GetParent.BankID).Editor.Style.Width = 150
              .Helpers.EditorRowFor(Function(c) c.GetParent.BranchCode).Editor.Style.Width = 150
              .Helpers.EditorRowFor(Function(c) c.GetParent.AccountNo).Editor.Style.Width = 150

            End With

          End With

        End With

      End With

      With h.Button(Singular.Web.DefinedButtonType.Find, "Refetch", "Refresh")
        .Style.Margin("10px")
        '.AddBinding(Singular.Web.KnockoutBindingString.visible, "AllInvestorsDone()")
      End With

      With h.Button(Singular.Web.DefinedButtonType.Save, "Save new document")
        .AddBinding(Singular.Web.KnockoutBindingString.click, "SaveList($data)")
        .AddBinding(Singular.Web.KnockoutBindingString.enable, "$root.IsDirty")
      End With

      'Investor dialog
      With h.Div
        .Bindings.AddDialogBinding(Function(c) c.SelectedHistory IsNot Nothing, Function(c) "Investor Details")
        .Style.Width = 500

        With .Helpers.With(Of ET.Lib.Investors.Investor)(Function(c) c.SelectedHistory)

          .Helpers.EditorRowFor(Function(c) c.FirstName)
          .Helpers.EditorRowFor(Function(c) c.Surname)
          .Helpers.EditorRowFor(Function(c) c.IDNo)
          .Helpers.EditorRowFor(Function(c) c.IDTypeID)
          .Helpers.EditorRowFor(Function(c) c.Title)
          .Helpers.EditorRowFor(Function(c) c.TaxNumber)
          .Helpers.EditorRowFor(Function(c) c.ProvinceID)
          .Helpers.EditorRowFor(Function(c) c.AddressLine1)
          .Helpers.EditorRowFor(Function(c) c.AddressLine2)
          .Helpers.EditorRowFor(Function(c) c.AddressLine3)
          .Helpers.EditorRowFor(Function(c) c.City)
          .Helpers.EditorRowFor(Function(c) c.Suburb)
          .Helpers.EditorRowFor(Function(c) c.PostalCode)
          .Helpers.EditorRowFor(Function(c) c.EmailAddress)
          .Helpers.EditorRowFor(Function(c) c.CellNo)
          .Helpers.EditorRowFor(Function(c) c.RequiresInvestmentAdvice)
          With .Helpers.Button("Save")
            .AddBinding(Singular.Web.KnockoutBindingString.click, "checkDuplicate($data)")
          End With

        End With

      End With

      With h.Div
        .Bindings.AddDialogBinding(Function(c) c.SelectedInvestor IsNot Nothing, Function(c) "Investor Details")
        .Style.Width = 500

        With .Helpers.With(Of ET.Lib.CallCentre.Documents.ROInvestor)(Function(c) c.SelectedInvestor)
          .AddClass("view-investor-details")
          .Helpers.ReadOnlyRowFor(Function(c) c.InvestorName).AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) Not c.ThirdPartyInd)
          .Helpers.ReadOnlyRowFor(Function(c) c.AccountName).AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.ThirdPartyInd)
          .Helpers.ReadOnlyRowFor(Function(c) c.ThirdPartyIDNo).AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.ThirdPartyInd)
          .Helpers.ReadOnlyRowFor(Function(c) c.IDNo).AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) Not c.ThirdPartyInd)
          .Helpers.ReadOnlyRowFor(Function(c) c.IDTypeID).AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) Not c.ThirdPartyInd)
          .Helpers.ReadOnlyRowFor(Function(c) c.EmailAddress).AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) Not c.ThirdPartyInd)
          .Helpers.ReadOnlyRowFor(Function(c) c.CellPhone).AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) Not c.ThirdPartyInd)
          .Helpers.ReadOnlyRowFor(Function(c) c.ResidentialAddress).AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) Not c.ThirdPartyInd)
          .Helpers.ReadOnlyRowFor(Function(c) c.PostalCode).AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) Not c.ThirdPartyInd)
          .Helpers.ReadOnlyRowFor(Function(c) c.TaxNumber).AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) Not c.ThirdPartyInd)
          .Helpers.ReadOnlyRowFor(Function(c) c.BankName)
          .Helpers.ReadOnlyRowFor(Function(c) c.BranchCode)
          .Helpers.ReadOnlyRowFor(Function(c) c.AccountNo)
        End With

      End With

    End Using

  %>

  <script type="text/javascript">

    const ValidDocumentTypes = [1, 2, 5];

    var AuthorisationIcon = function (doc) {

      if (doc.AuthType._latestValue && doc.AuthType._latestValue === 1) {
        return '../Singular/Images/IconAuth.png';
      } else if (doc.AuthType._latestValue && doc.AuthType._latestValue === 2) {
        return '../Singular/Images/IconError.png';
      } else if (doc.AuthType && doc.AuthType === 1) {
        return '../Singular/Images/IconAuth.png';
      } else if (doc.AuthType && doc.AuthType === 2) {
        return '../Singular/Images/IconError.png';
      } else if (doc.AuthType() && doc.AuthType() === 1) {
        return '../Singular/Images/IconAuth.png';
      } else {
        return '../Singular/Images/IconError.png';
      }
    }

    var HideRejectionReason = function (doc) {
      if (doc.AuthType && doc.AuthType === 1) {
        return false;
      } else if (doc.AuthType && doc.AuthType === 2) {
        return true
      } else if (doc.AuthType() && doc.AuthType === 1) {
        return false;
      }
      return ValidDocumentTypes.indexOf(doc.DocumentTypeID()) !== -1 || doc.AuthType() === 1;
    }

    var CantAuthoriseDocumentType = function (doc) {
      return ValidDocumentTypes.indexOf(doc.DocumentTypeID()) === -1 && doc.Done() !== 2 && doc.IsNew() === false;
    }

    var CanAuthoriseDocumentType = function (doc) {
      if (doc) {
        return doc.Done() === 0 && ValidDocumentTypes.indexOf(doc.DocumentTypeID()) !== -1;
      } else {
        return false
      }
    }

    var RejectOrAuthorise = function (doc, authtype) {
      var Action
      doc.AuthType = authtype
      if (doc.AuthType == 1) {
        Action = "Authorise"
      }
      else if (doc.AuthType == 2) {
        Action = "Reject"
      }
      Singular.ShowMessageQuestion(Action, 'Are you sure you want to ' + Action.toLowerCase() + ' this document?', function () {
        Update(doc)
      }, true);
    }

    var investorModalName = function (investor) {
      if (investor.ThirdPartyInd() == true) {
        return "Investor's Third Party Details"
      } else {
        return "Investor Details"
      }
    }

    var Update = function (doc) {
      if (!doc.Done()) {
        if (doc.DocumentTypeID() !== 0) {
          var Parent = doc.GetParent();
          if (doc.AuthType == 2 && !doc.DocumentRejectionReasonID()) {
            Singular.ShowMessage('Update', 'Please select a rejected reason.');
          } else if (doc.AuthType == 1 && doc.DocumentTypeID() == 6 && (!Parent.BranchCode() || !Parent.AccountNo() || !Parent.BankID())) {
            Singular.ShowMessage('Update', 'Please enter the bank details that are in the document.');
          } else {
            doc.Done(1);
            ViewModel.CallServerMethod('Update',
              {
                InvestorDocumentID: doc.InvestorDocumentID(), AuthType: doc.AuthType, RejectReason: doc.RejectReason(),
                BranchCode: Parent.BranchCode(), AccNo: Parent.AccountNo(), BankID: Parent.BankID(), CreatedBy: doc.CreatedBy()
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
          Singular.ShowMessage('Update', 'Please select a document type.');
        }
      }
    }

    var Save = function (Investor) {
      ViewModel.CallServerMethod('StoreHistory', { NewInvestorHistory: Investor.Serialise() }, function (result) {
        ViewModel.SelectedHistory.Set(result.Data);
        ViewModel.SelectedHistory(null);

      });
    }

    var checkDuplicate = function (Investor) {
      ViewModel.CallServerMethod('CheckDuplicate', { NewInvestorHistory: Investor.Serialise() }, function (result) {
        if (!result.Success) {
          Singular.ShowMessage("Error", result.ErrorText);
        } else {
          Save(Investor);
        }
      });
    }

    function DeleteCurrentRow(ROInvestor, RODocument) {
      ROInvestor.RODocumentList.RemoveNoCheck(RODocument);
    };

    //RejectReason: doc.RejectReason(),
    var Refetch = function () {
      Singular.SendROCommand('Find', ViewModel.FindIDNo(), function (data) {
        var x = 1;
      });
    };

    var CheckInvestor = function (ROInvestor) {
      ViewModel.CallServerMethod('CheckPending', { InvestorID: ROInvestor.InvestorID() }, function (result) {
        if (result.Success) {
          GetInvestor(ROInvestor);
        } else {
          Singular.ShowMessage('Edit Investor', result.ErrorText);
        }
      })
    }

    var CreateTAUProfile = function (ROInvestor) {
      ViewModel.CallServerMethod('CreateTAUProfile', { InvestorID: ROInvestor.InvestorID(), ShowLoadingBar: true }, function (result) {
        if (result.Success) {
          Singular.ShowMessage("Successfull", result.ErrorText)
        } else {
          Singular.ShowMessage("Error", result.ErrorText);
        }
      })
    }

    function SaveList(data) {
      ViewModel.CallServerMethod('SaveInvestorDocumentList', { ROInvestorList: ViewModel.ROInvestorList.Serialise() }, function (result) {
        if (result.Success) {
          ViewModel.ROInvestorList.Set(result.Data);
          Singular.AddMessage(3, 'Save', 'Saved Successfully.').Fade(2000);
          setTimeout(Refetch(data.InvestorID), 2000)
        } else {
          Singular.AddMessage(2, 'Warning', 'Please make sure the document type is selected and that the document is loaded before saving.').Fade(5000);
        }
      });
    }

    var GetInvestor = function (ROInvestor) {
      ViewModel.CallServerMethod('GetInvestor', { InvestorID: ROInvestor.InvestorID() }, function (result) {
        ViewModel.SelectedHistory.Set(result.Data);
      });
    }

    var AllDone = function (emp) {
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

  </script>
</asp:Content>
