<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/Site.Master" 
  CodeBehind="BankingDetailsAuthorisation.aspx.vb" Inherits="CSWeb.BankingDetailsAuthorisation" %>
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

          With h.FieldSet("Save")
              With Helpers.Button("Save")
                  .AddBinding(Singular.Web.KnockoutBindingString.click, "SaveDocuments()")
                  .Image.SrcDefined = Singular.Web.DefinedImageType.BlankPage
              End With
          End With


          With h.TableFor(Of CSLib.Investors.Investor)(Function(c) c.CurrentInvestor, False, False)

              .FirstRow.AddColumn(Function(c) c.FirstName, 250)
              .FirstRow.AddReadOnlyColumn(Function(c) c.IDNo, 250)

              With .FirstRow.AddColumn("")
                  With .Helpers.Button("View")
                      .AddBinding(Singular.Web.KnockoutBindingString.click, "ViewModel.CurrentInvestor($data)")
                      .Image.SrcDefined = Singular.Web.DefinedImageType.BlankPage
                  End With
              End With


                    With .AddChildTable(Of CSLib.Investors.InvestorBankDetail)(Function(c) c.InvestorBankDetailList, True, False)
                        .FirstRow.AddColumn(Function(c) c.AccountName, 200)
                        With .AddChildTable(Of CSLib.Investors.InvestorBankDetailDocument)(Function(c) c.InvestorBankDetailDocumentList, True, False)

                            .AddNewButton.AddBinding(Singular.Web.KnockoutBindingString.text, Function(c) "Upload")

                            'Document Type
                            '.FirstRow.AddColumn(Function(c) c.DocumentType, 200)
                            'Document link                
                            With .FirstRow.AddColumn("")
                                .Style.Width = 250
                                With .Helpers.DocumentManager(Function(c) c.Document)
                                    .AllowOverwrite = True
                                End With
                                ' .Helpers.LinkFor(, Function(c) c.DocumentName, "#").AddBinding(Singular.Web.KnockoutBindingString.click, "Singular.DoPostBack('GetDocument', DocumentID())")
                            End With
                            'Auth / Reject

                            'With .FirstRow.AddColumn(Function(c) c.RejectReason)
                            '    .Editor.AddBinding(Singular.Web.KnockoutBindingString.enable, Function(c) c.Done = 0)
                            '    .Editor.AddBinding(Singular.Web.KnockoutBindingString.visible, Function(c) c.AuthType = CSLib.CallCentre.Documents.AuthTypes.Rejected)
                            '    .Editor.AddBinding(Singular.Web.KnockoutBindingString.enable, Function(c) Not c.Done)
                            'End With


                            '    'Update
                            'With .FirstRow.AddColumn("")
                            '    With .Helpers.Button("Update")
                            '        .Image.SrcDefined = Singular.Web.DefinedImageType.Disk
                            '        .AddBinding(Singular.Web.KnockoutBindingString.click, "Update($data)")
                            '    End With
                            '    With .Helpers.HTMLTag("span", "Updating...")
                            '    End With
                            '    With .Helpers.Image
                            '        .AddBinding(Singular.Web.KnockoutBindingString.src, "'../Singular/Images/' + (AuthType() == 1 ? 'IconAuth.png' : 'IconError.png')")
                            '    End With
                            'End With
                            '"$data.IsSelfDirty()"
                        End With
                    End With
                End With


          With h.Button(Singular.Web.DefinedButtonType.Find, "Refetch", "Get more documents")
              .Style.Margin("10px")
              '.AddBinding(Singular.Web.KnockoutBindingString.visible, "AllInvestorsDone()")
          End With
          'Investor dialog
          With h.Div
              .Bindings.AddDialogBinding(Function(c) c.Document IsNot Nothing, Function(c) "Document Upload")
              .Style.Width = 500

              With .Helpers.With(Of CSLib.Investors.Document)(Function(c) c.Document)

                  .Helpers.EditorRowFor(Function(c) c.Document)
                  .Helpers.EditorRowFor(Function(c) c.DocumentName)
                  With .Helpers.Button("Upload")
                      .AddBinding(Singular.Web.KnockoutBindingString.click, "Save($data)")
                  End With

              End With
          End With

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

          With h.Div
              .Bindings.AddDialogBinding(Function(c) c.CurrentInvestor IsNot Nothing, Function(c) "Investor Details")
              .Style.Width = 500

              With .Helpers.With(Of CSLib.Investors.Investor)(Function(c) c.CurrentInvestor)

                  .Helpers.ReadOnlyRowFor(Function(c) c.FirstName)
                  .Helpers.ReadOnlyRowFor(Function(c) c.Surname)
                  .Helpers.ReadOnlyRowFor(Function(c) c.InvestorBankDetailList().Last().BankID)
                  .Helpers.ReadOnlyRowFor(Function(c) c.InvestorBankDetailList().Last().AccountNo)
                  .Helpers.ReadOnlyRowFor(Function(c) c.InvestorBankDetailList().Last().BranchCode)
                  .Helpers.ReadOnlyRowFor(Function(c) c.InvestorBankDetailList().Last().FailedMessage)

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

      var Save = function (Investor) {
          ViewModel.CallServerMethod('StoreHistory', { NewInvestorHistory: Investor.Serialise() }, function (result) {
              ViewModel.SelectedHistory.Set(result.Data);
              if (result = true)
                  alert("It has successfully saved");
              ViewModel.SelectedHistory(null);

          });
      }

      var SaveDocuments = function () {
          ViewModel.CallServerMethod('SaveInvestor', { CurrentInvestor: ViewModel.CurrentInvestor.Serialise() }, function (result) {
              ViewModel.FilteredInvestorList(result.Data);
              ViewModel.SelectedHistory(null);

          });
      }         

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

  </script>
</asp:Content>
