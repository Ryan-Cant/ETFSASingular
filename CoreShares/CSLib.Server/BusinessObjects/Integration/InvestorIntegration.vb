Imports System

Namespace Integration

  Public Class InvestorIntegration

#Region " Methods "

    'TODO: Delete this, should be replaced with This is me API Function
    Private Shared Function ThisIsMe_VerifyFICA(IDNo As String, FirstName As String, Surname As String, EmailAddress As String, gender As String, title As String,
                                                CellNo As String, PostalCode As String, AddressLine1 As String, AddressLine2 As String,
                                                Suburb As String, City As String, Province As String, Country As String, FICADocs As Singular.Documents.DocumentList) As Boolean?
      'InvestorIntegration details as well

      Dim TIMFiles As New List(Of CSLib.API.ThisIsMeAPI.ThisIsMeFile)
      With TIMFiles
        For Each Doc In FICADocs
          .Add(New CSLib.API.ThisIsMeAPI.ThisIsMeFile(CSLib.API.ThisIsMeAPI.module.identity, Doc.Document, Doc.DocumentName))
        Next
      End With

      ' TODO Put this back
      'Dim Result = CSLib.API.ThisIsMeAPI.Invite(IDNo, FirstName, Surname, EmailAddress, "", "", CellNo, PostalCode, AddressLine1, AddressLine2, Suburb, City, Province, Country, TIMFiles, "", "", "")

      ' Return Boolean result

      Return False


    End Function

    Public Shared Function SubmitFICAVerification() As CSLib.Investors.InvestorList

      Dim invList As CSLib.Investors.InvestorList = CSLib.Investors.InvestorList.GetInvestorList()
      Dim inv As CSLib.Investors.Investor = invList(0)

      ' TODO: Fix this puppy (Changed for testing)
      'If inv.InvestorStatusID = CSLib.CommonData.Enums.InvestorStatus.AllMandatesSigned _
      '  OrElse inv.InvestorStatusID = CSLib.CommonData.Enums.InvestorStatus.FICAFailed Then
      If 1 = 1 Then
        'Fetch latest Investor documents for each type: PoD, ID & Bank Statement
        Dim FICADocs As New Singular.Documents.DocumentList

        Dim InvDocs = CSLib.Investors.InvestorDocumentList.GetInvestorDocumentList()
        With FICADocs
          For Each iDoc In InvDocs
            .Add(Documents.Document.GetDocument(iDoc.DocumentID))
          Next
        End With


        If ThisIsMe_VerifyFICA(inv.IDNo, inv.FirstName, inv.Surname, inv.EmailAddress, "", "", inv.CellNo, inv.PostalCode, inv.AddressLine1, inv.AddressLine2,
                               inv.Suburb, inv.City, CSLib.Maintenance.ROProvinceList.GetROProvinceList.Item(inv.ProvinceID).Province, "South Africa", FICADocs) Then


          'Cancel this: Add a timer and poll the DB for updated status

          'If FICA status is verified immediately, then update FICA status on investor to true
          ' Then Submit Investor to GLOBAL with Documents


          ' CSLib.Investors.Investor.UpdateInvestorStatusHistory(inv.InvestorID)

        End If
        ' If false, then do not submit, status will be checked in "Investor Controller" next time the investor is fetched from the DB

      End If

      invList = CSLib.Investors.InvestorList.GetInvestorList()

      Return invList

    End Function


#End Region

  End Class

End Namespace