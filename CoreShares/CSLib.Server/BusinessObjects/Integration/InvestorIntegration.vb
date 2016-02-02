Imports System

Namespace Integration

  Public Class InvestorIntegration

#Region " Methods "

    'TODO: Delete this, should be replaced with This is me API Function
    Private Shared Function ThisIsMe_VerifyFICA(IDNo As String, FirstName As String, Surname As String, EmailAddress As String, gender As String, title As String,
                                                CellNo As String, PostalCode As String, AddressLine1 As String, AddressLine2 As String,
                                                Suburb As String, City As String, Province As String, Country As String, FICADocs As Singular.Documents.DocumentList) As CSLib.API.ThisIsMeAPI.InviteResponse
      'InvestorIntegration details as well

      Dim TIMFiles As New List(Of CSLib.API.ThisIsMeAPI.ThisIsMeFile)
      With TIMFiles
        For Each Doc In FICADocs
          .Add(New CSLib.API.ThisIsMeAPI.ThisIsMeFile(CSLib.API.ThisIsMeAPI.module.identity, Doc.Document, Doc.DocumentName))
        Next
      End With


      Return CSLib.API.ThisIsMeAPI.Invite(IDNo, FirstName, Surname, EmailAddress, "", "", CellNo, PostalCode, AddressLine1, AddressLine2, Suburb, City, Province, Country, TIMFiles, "", "", "")


    End Function

    Public Shared Function SubmitFICAVerification(Investor As Investors.Investor) As Boolean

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

        Dim TIM_Response = ThisIsMe_VerifyFICA(Investor.IDNo, Investor.FirstName, Investor.Surname, Investor.EmailAddress, "", "", Investor.CellNo, Investor.PostalCode, Investor.AddressLine1, Investor.AddressLine2,
                               Investor.Suburb, Investor.City, CSLib.Maintenance.ROProvinceList.GetROProvinceList.Item(Investor.ProvinceID).Province, "South Africa", FICADocs)

        If Not IsNothing(TIM_Response) Then
          Try
            Dim FicaVerified As Boolean?

            If TIM_Response.status = "ERROR" Then
              FicaVerified = False
            ElseIf TIM_Response.status = "SUCCESS" Then
              FicaVerified = True
            Else
              FicaVerified = Nothing
            End If

            FicaVerified = TIM_Response.status <> "ERROR"
            Dim cProc As New Singular.CommandProc("[CmdProcs].[cmdUpdateFicaStatus]")
            cProc.Parameters.AddWithValue("@UserID", Singular.Security.CurrentIdentity.UserID)
            cProc.Parameters.AddWithValue("@FicaVerified", FicaVerified)
            cProc.Parameters.AddWithValue("@ErrorMessage", TIM_Response.response.description)
            cProc = cProc.Execute()

            Return True

          Catch ex As Exception
            Throw ex
          End Try
        End If

      End If

      Return False

    End Function


#End Region

  End Class

End Namespace