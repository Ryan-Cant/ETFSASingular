Imports System

Namespace Integration

  Public Class InvestorIntegration

#Region " Methods "

    'TODO: Delete this, should be replaced with This is me API Function
    Private Function ThisIsMe_VerifyFICA(AddressLine1 As String, AddressLine2 As String, CountryID As Integer, PostalCode As String, IDNo As String, BankID As Integer,
                                         BranchCode As String, AccountNo As String, AccountName As String, TaxNumber As String, FICADocs As Singular.Documents.DocumentList) As Boolean?
      'InvestorIntegration details as well

      Dim filename As String = "Andrew Cronwright ID.pdf"
      Dim files As New List(Of CSLib.API.ThisIsMeAPI.ThisIsMeFile)
      files.Add(New CSLib.API.ThisIsMeAPI.ThisIsMeFile(CSLib.API.ThisIsMeAPI.module.identity, IO.File.ReadAllBytes(filename), filename))
      CSLib.API.ThisIsMeAPI.Invite("", "", "", "", "", "", "", PostalCode, AddressLine1, AddressLine2, "", "", "", "", files, "", "", "")
      Return True

    End Function

    Public Function SubmitFICAVerification(ByRef guid As Guid) As CSLib.Investors.InvestorList

      Dim invList As CSLib.Investors.InvestorList = CSLib.Investors.InvestorList.GetInvestorList(guid)
      Dim inv As CSLib.Investors.Investor = invList(0)
      If inv.InvestorStatusID = CSLib.CommonData.Enums.InvestorStatus.AllMandatesSigned Then

        'Fetch latest Investor documents for each type: PoD, ID & Bank Statement
        Dim FICADocs As New Singular.Documents.DocumentList

        With FICADocs
          'For Each Doc In GetInvestorDocs

          '  .Add(Doc)

          'Next
        End With


        'Call ThisIsMe API FICA Function that accepts investor info including, Proof of address, Copy Of ID and Bank Statement documents.
        If ThisIsMe_VerifyFICA(inv.AddressLine1, inv.AddressLine2, inv.CountryID, inv.PostalCode, inv.IDNo, inv.InvestorBankDetailList(0).BankID,
                               inv.InvestorBankDetailList(0).BranchCode, inv.InvestorBankDetailList(0).AccountNo, inv.InvestorBankDetailList(0).AccountName, inv.TaxNumber, FICADocs) Then


          'If FICA status is verified immediately, then update FICA status on investor to true
          ' Then Submit Investor to GLOBAL with Documents


          ' CSLib.Investors.Investor.UpdateInvestorStatusHistory(inv.InvestorID)

        End If
        ' If false, then do not submit, status will be checked in "Investor Controller" next time the investor is fetched from the DB

      End If

      invList = CSLib.Investors.InvestorList.GetInvestorList(guid)

      Return invList

    End Function


#End Region

  End Class

End Namespace