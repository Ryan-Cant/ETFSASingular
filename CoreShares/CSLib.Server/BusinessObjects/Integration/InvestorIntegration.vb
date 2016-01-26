Imports System

Namespace Integration

  Public Class InvestorIntegration

#Region " Methods "

    'TODO: Delete this, should be replaced with This is me API Function
    Private Shared Function ThisIsMe_VerifyFICA(IDNo As String, FirstName As String, Surname As String, EmailAddress As String, gender As String, title As String,
                                                CellNo As String, PostalCode As String, AddressLine1 As String, AddressLine2 As String,
                                                Suburb As String, City As String, Province As String, CountryID As String, FICADocs As Singular.Documents.DocumentList) As Boolean?
      'InvestorIntegration details as well

      Dim TIMFiles As New List(Of CSLib.API.ThisIsMeAPI.ThisIsMeFile)
      With TIMFiles
        For Each Doc In FICADocs
          .Add(New CSLib.API.ThisIsMeAPI.ThisIsMeFile(CSLib.API.ThisIsMeAPI.module.identity, Doc.Document, Doc.DocumentName))
        Next
      End With

      'EmailAddress = "cgunther@singular.co.za"

      CSLib.API.ThisIsMeAPI.Invite(IDNo, FirstName, Surname, EmailAddress, "Male", "Mr", CellNo, PostalCode, AddressLine1, AddressLine2, "Sunninghill", "Sandton", "Gauteng", "South Africa", TIMFiles, "", "", "")
      Return True





    End Function

    Public Shared Function SubmitFICAVerification() As CSLib.Investors.InvestorList

      Dim invList As CSLib.Investors.InvestorList = CSLib.Investors.InvestorList.GetInvestorList()
      Dim inv As CSLib.Investors.Investor = invList(0)

      ' TODO: Fix this puppy (Changed for testing)
      If 1 = 1 Then ' inv.InvestorStatusID = CSLib.CommonData.Enums.InvestorStatus.AllMandatesSigned Then

        'Fetch latest Investor documents for each type: PoD, ID & Bank Statement
        Dim FICADocs As New Singular.Documents.DocumentList

        Dim InvDocs = CSLib.Investors.InvestorDocumentList.GetInvestorDocumentList()
        With FICADocs
          For Each iDoc In InvDocs
            .Add(Documents.Document.GetDocument(iDoc.DocumentID))
          Next
        End With

        ' TODO: Use the investor Document list to find the documents and then get each of these
        ' This is just to test for the moment.
        'Dim Doc1 As Singular.Documents.Document = Documents.Document.GetDocument(5)
        'Dim Doc2 As Singular.Documents.Document = Documents.Document.GetDocument(6)
        'FICADocs.Add(Doc1)
        'FICADocs.Add(Doc2)

        'Call ThisIsMe API FICA Function that accepts investor info including, Proof of address, Copy Of ID and Bank Statement documents.
        'If ThisIsMe_VerifyFICA(inv.IDNo, inv.FirstName, inv.Surname, inv.EmailAddress, inv.gender, inv.title, inv.CellNo, inv.PostalCode, inv.AddressLine1, inv.AddressLine2,
        '                       inv.Suburb, inv.City, inv.Province, inv.CountryID, FICADocs) Then
        If ThisIsMe_VerifyFICA(inv.IDNo, inv.FirstName, inv.Surname, inv.EmailAddress, "", "", inv.CellNo, inv.PostalCode, inv.AddressLine1, inv.AddressLine2,
                               inv.Suburb, inv.City, CSLib.Maintenance.ROProvinceList.GetROProvinceList.Item(inv.ProvinceID).Province, "South Africa", FICADocs) Then


          ' Gender, Title, Suburb, City, Province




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