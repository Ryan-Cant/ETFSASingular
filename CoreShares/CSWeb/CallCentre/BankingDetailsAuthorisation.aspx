<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" 
  CodeBehind="BankingDetailsAuthorisation.aspx.vb" Inherits="CSWeb.BankingDetailsAuthorisation" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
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
              With .Helpers.Button(Singular.Web.DefinedButtonType.Find)
                  .AddBinding(Singular.Web.KnockoutBindingString.click, "Refetch()")
              End With
          End With

      'With h.FieldSet("Save")
      '    With Helpers.Button("Save")
      '        .AddBinding(Singular.Web.KnockoutBindingString.click, "SaveDocuments()")
      '        .Image.SrcDefined = Singular.Web.DefinedImageType.BlankPage
      '    End With
      'End With


      With h.TableFor(Of CSLib.CallCentre.Documents.ROInvestor)(Function(c) c.ROInvestorList, False, False)

        .FirstRow.AddColumn(Function(c) c.InvestorName, 250)
        .FirstRow.AddReadOnlyColumn(Function(c) c.IDNo, 250)
        

        With .FirstRow.AddColumn("")
          With .Helpers.Button("View")
            .AddBinding(Singular.Web.KnockoutBindingString.click, "ViewModel.SelectedInvestor($data);ViewModel.ViewInd(true)")
            .Image.SrcDefined = Singular.Web.DefinedImageType.BlankPage
          End With
        End With
        
        'With .FirstRow.AddColumn("")
        '  With .Helpers.Button("Edit")
        '    .AddBinding(Singular.Web.KnockoutBindingString.click, "GetInvestor($data);ViewModel.EditInd(true)")
        '    .Image.SrcDefined = Singular.Web.DefinedImageType.BlankPage
        '  End With
        'End With


        With .AddChildTable(Of CSLib.Investors.InvestorBankDetailDocument)(Function(c) c.InvestorBankDetailDocumentList, True, True)
          .AddNewButton.AddBinding(Singular.Web.KnockoutBindingString.disable, "DisAddBtn()")
          .RemoveButton.AddBinding(Singular.Web.KnockoutBindingString.click, "DeleteInvestorBankDetailDocument($data)")
          With .FirstRow.AddColumn(Function(c) c.DocumentTypeID, 200)
            .Editor.AddBinding(Singular.Web.KnockoutBindingString.enable, Function(c) c.CreatedBy Is Nothing)
          End With
                
          'With .FirstRow.AddColumn("Document")
          '  .Style.Width = 250
          '  .Helpers.LinkFor(, Function(c) c.DocumentName, "#").AddBinding(Singular.Web.KnockoutBindingString.click, "Singular.DoPostBack('GetDocument', DocumentID())")
          'End With
          
          With .FirstRow.AddColumn("Document")
            With .Helpers.DocumentManager()
              .AllowOverwrite = True
            
            End With
            .AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.Done = 0)
            .AddBinding(Singular.Web.KnockoutBindingString.enable, Function(c) c.CreatedBy Is Nothing)
          End With
          With .FirstRow.AddColumn(Function(c) c.AuthType, 100)
            .Editor.AddBinding(Singular.Web.KnockoutBindingString.visible, "showColumn($data)")
            .HeaderBindings.Add(Singular.Web.KnockoutBindingString.visible, "showColumn($data)")
            .Editor.AddBinding(Singular.Web.KnockoutBindingString.disable, Function(c) c.Done = 2)
          End With

          'With .FirstRow.AddColumn(Function(c) c.RejectReason)
          '  .Editor.AddBinding(Singular.Web.KnockoutBindingString.enable, Function(c) c.Done = 0)
          '  '.Editor.AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.AuthType = CSLib.CallCentre.Documents.AuthTypes.Rejected)
          '  '.Editor.AddBinding(Singular.Web.KnockoutBindingString.enable, Function(c) Not c.Done)
          'End With
          'Function(c) c.Done = 0 AndAlso 
       

          'Update
          With .FirstRow.AddColumn("")
            With .Helpers.Button("Update")
              .Image.SrcDefined = Singular.Web.DefinedImageType.Disk
              .AddBinding(Singular.Web.KnockoutBindingString.click, "Update($data)")
              .AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.Done = 0 AndAlso ViewModel.ViewColumnInd())
            End With
            With .Helpers.HTMLTag("span", "Updating...")
              .AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.Done = 1)
            End With
              
          
            With .Helpers.HTMLTag("span", "You not Authorired to reject/authorise this Document")
              .AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) Not c.CreatedBy Is Nothing AndAlso c.CreatedBy = ViewModel.currentUserID)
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
            .AddBinding(Singular.Web.KnockoutBindingString.if, Function(c) c.AuthType = CSLib.CallCentre.Documents.AuthTypes.Rejected AndAlso c.RejectedBy Is Nothing)

            With .AddColumn(Function(c) c.DocumentRejectionReasonID)
              '.Editor.AddBinding(Singular.Web.KnockoutBindingString.InlineLabel, "'Rejected Reason'")
              '.Editor.AddBinding(Singular.Web.KnockoutBindingString.enable, Function(c) c.Done = 0)
              '.Editor.AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.AuthType = CSLib.CallCentre.Documents.AuthTypes.Rejected AndAlso "$data.IsDirty()")
              .Editor.AddBinding(Singular.Web.KnockoutBindingString.enable, Function(c) c.Done = 0)
              '.Editor.AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.AuthType = CSLib.CallCentre.Documents.AuthTypes.Rejected AndAlso Not c.Done)
              .ColSpan = 4
            End With
          End With

          With .AddRow
            'Rejected Reason
            .IncludeInHeader = False
            .AddBinding(Singular.Web.KnockoutBindingString.if, Function(c) c.AuthType = CSLib.CallCentre.Documents.AuthTypes.Rejected AndAlso c.RejectedBy > 0)

            With .AddColumn(Function(c) c.RejectedReason)
              '.Editor.AddBinding(Singular.Web.KnockoutBindingString.InlineLabel, "'Rejected Reason'")
              '.Editor.AddBinding(Singular.Web.KnockoutBindingString.enable, Function(c) c.Done = 0)
              ' .Editor.AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.AuthType = CSLib.CallCentre.Documents.AuthTypes.Rejected AndAlso "!$data.IsDirty()")
              .Editor.AddBinding(Singular.Web.KnockoutBindingString.enable, Function(c) c.Done = 0)
              '.Editor.AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.AuthType = CSLib.CallCentre.Documents.AuthTypes.Rejected AndAlso c.Done)
              .ColSpan = 4
            End With
          End With
     
        End With
      End With


      'With h.Button(Singular.Web.DefinedButtonType.Find, "Refetch", "Get more documents")
      '    .Style.Margin("10px")
      '    '.AddBinding(Singular.Web.KnockoutBindingString.visible, "AllInvestorsDone()")
      'End With
      ''Investor dialog
      'With h.Div
      '    .Bindings.AddDialogBinding(Function(c) c.Document IsNot Nothing, Function(c) "Document Upload")
      '    .Style.Width = 500

      '    With .Helpers.With(Of CSLib.Investors.Document)(Function(c) c.Document)

      '        .Helpers.EditorRowFor(Function(c) c.Document)
      '        .Helpers.EditorRowFor(Function(c) c.DocumentName)
      '        With .Helpers.Button("Upload")
      '            .AddBinding(Singular.Web.KnockoutBindingString.click, "Save($data)")
      '        End With

      '    End With
      'End With

      'With h.Div
      '    .Bindings.AddDialogBinding(Function(c) c.InvestorBankDetailDocument IsNot Nothing, Function(c) "Document Record")
      '    .Style.Width = 500

      '    With .Helpers.With(Of CSLib.Investors.InvestorBankDetailDocument)(Function(c) c.InvestorBankDetailDocument)

      '        .Helpers.EditorRowFor(Function(c) c.InvestorBankDetailID)
      '        .Helpers.EditorRowFor(Function(c) c.DocumentID)
      '        .Helpers.EditorRowFor(Function(c) c.DocumentTypeID)
      '        With .Helpers.Button("Upload")
      '            .AddBinding(Singular.Web.KnockoutBindingString.click, "Save($data)")
      '        End With

      '    End With
      'End With
      
      
      'Investor dialog
      'With h.Div
      '  .Bindings.AddDialogBinding(Function(c) c.EditInd, Function(c) "Investor Details", "OnDialogClose")
      '  .Style.Width = 500

      '  With .Helpers.With(Of CSLib.Investors.Investor)(Function(c) c.SelectedHistory)

      '    .Helpers.EditorRowFor(Function(c) c.FirstName)
      '    .Helpers.EditorRowFor(Function(c) c.Surname)
      '    .Helpers.EditorRowFor(Function(c) c.IDNo)
      '    .Helpers.EditorRowFor(Function(c) c.Title)
      '    .Helpers.EditorRowFor(Function(c) c.TaxNumber)
      '    .Helpers.EditorRowFor(Function(c) c.ProvinceID)
      '    .Helpers.EditorRowFor(Function(c) c.AddressLine1)
      '    .Helpers.EditorRowFor(Function(c) c.AddressLine2)
      '    .Helpers.EditorRowFor(Function(c) c.City)
      '    .Helpers.EditorRowFor(Function(c) c.Suburb)
      '    .Helpers.EditorRowFor(Function(c) c.PostalCode)
     
      '    '.Helpers.DocumentManager().AllowOverwrite = True
       
       
      '    With .Helpers.Button("Save")
      '      ' .AddBinding(Singular.Web.KnockoutBindingString.click, "Save($data)")
      '      .AddBinding(Singular.Web.KnockoutBindingString.click, "Singular.SendCommand('Save')")
      '      .AddBinding(Singular.Web.KnockoutBindingString.enable, "ViewModel.SelectedHistory().IsDirty() && ViewModel.SelectedHistory().IsValid()")
      '    End With

      '  End With
      'End With

      With h.Div
        .Bindings.AddDialogBinding(Function(c) c.ViewInd, Function(c) "Investor Details", "OnDialogClose")
        .Style.Width = 500

        With .Helpers.With(Of CSLib.CallCentre.Documents.ROInvestor)(Function(c) c.SelectedInvestor)

          .Helpers.ReadOnlyRowFor(Function(c) c.InvestorName)
          .Helpers.ReadOnlyRowFor(Function(c) c.IDNo)
          .Helpers.ReadOnlyRowFor(Function(c) c.BankName)
          .Helpers.ReadOnlyRowFor(Function(c) c.AccountNo)
          .Helpers.ReadOnlyRowFor(Function(c) c.BranchCode)
          .Helpers.ReadOnlyRowFor(Function(c) c.FailedMessage)
         

        End With

      End With

    End Using

    %>

  <script type="text/javascript">

    //Function(c) (Not c.CreatedBy Is Nothing And c.CreatedBy <> ViewModel.currentUserID)
    var DisAddBtn = function () {
      if (ViewModel.ROInvestorList()[0].InvestorBankDetailDocumentList().length == 1) {
        return true;
      } else {
        return false;
      }
    }
    var DeleteInvestorBankDetailDocument = function (InvestorBankDetailDocument) {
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
          }  else {
            doc.Done(1);
          ViewModel.CallServerMethod('Update', 
            {
              InvestorBankDetailDocumentID: doc.InvestorBankDetailDocumentID(), AuthType: doc.AuthType(), RejectReason: doc.RejectReason(), IDNo: Parent.IDNo()
            },
              function (result) {
                if (result.Success) {
                  
                  ViewModel.ROInvestorList.Set(result.Data);
                  doc.Done(2);
                } else {
                  Singular.ShowMessage('Error',  result.ErrorText);
                  doc.Done(0);
                }
              });
          
          }
        } else {
          Singular.ShowMessage('Update', 'Please select Authorise or Reject first.');
        }
      }

      }

    var Save = function (Investor) {
      var x = 1;
      Singular.Validation.IfValid(ViewModel.ROInvestorList()[0].InvestorBankDetailDocumentList()[0], function () {  
        ViewModel.CallServerMethod('SaveInvestor', { mROInvestor: ViewModel.ROInvestorList()[0].Serialise() }, function (result) {
          if (result.Success) {
            ViewModel.ROInvestorList.Set(result.Data);
            Singular.ShowMessage("Saved", "Investor saved Successfully");
          }
          //if (result = true)
          //  alert("It has successfully saved");
        

        });
      },true);
      }

      //var SaveDocuments = function () {
      //    ViewModel.CallServerMethod('SaveInvestor', { CurrentInvestor: ViewModel.CurrentInvestor.Serialise() }, function (result) {
      //        ViewModel.FilteredInvestorList(result.Data);
      //        ViewModel.SelectedHistory.Set(null);

      //    });
      //}         

    //RejectReason: doc.RejectReason(),

    var Refetch = function () {
      var IDNo = arguments.length == 0 ? ViewModel.FindIDNo() : ViewModel.IDNo();
      Singular.SendROCommand('Find', arguments.length == 0 ? ViewModel.FindIDNo() : ViewModel.IDNo(), function (data) {
        var x = 1;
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

    var OnDialogClose = function () {
      if (ViewModel.SelectedHistory()) {
        ViewModel.EditInd(false);
        ViewModel.ViewInd(false);
        ViewModel.SelectedHistory.Set(null);
      }
    }

  </script>
</asp:Content>
