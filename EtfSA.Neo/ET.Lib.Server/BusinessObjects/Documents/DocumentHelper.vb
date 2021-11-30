Imports ET.Api.Models
Imports Singular.Documents

Namespace Documents

  Public Enum DocumentType
    Investor = 1
    Maintenance = 2
    Unchecked = 99
  End Enum

  Public Class DocumentHelper

    Public Shared Function GetInvestorDocument(DocumentId As Integer) As Document

      Return DataPortal.Fetch(Of Document)(
        New Criteria() With {
        .DocumentID = DocumentId,
        .DocumentType = DocumentType.Investor,
        .InvestorId = Security.ETWebSecurity.CurrentIdentity.InvestorID
        })

    End Function

    ''' <summary>
    ''' Asserts that the document belongs to the provided investor.
    ''' </summary>
    Public Shared Sub AssertInvestorDocument(DocumentId As Integer, InvestorID As Integer)

      Dim Info = DocumentInfo.Fetch(DocumentId)

      If Info.InvestorID <> InvestorID Then
        Throw New InvalidDomainOperationException("Invalid document reference")
      End If
    End Sub

    ''' <summary>
    ''' Gets a document without enforcing it's owner. Only call this if the document id did not come from the client.
    ''' </summary>
    ''' <returns></returns>
    Public Shared Function GetDocumentUnchecked(DocumentId As Integer) As Document

      Return DataPortal.Fetch(Of Document)(
        New Criteria() With {
        .DocumentID = DocumentId,
        .DocumentType = DocumentType.Unchecked
        })

    End Function

    Public Shared Sub Setup()

      Settings.AddParametersToFetch =
        Sub(Crit, Cmd)
          Dim Criteria As Criteria = Crit
          Cmd.Parameters.AddWithValue("@DocumentType", Criteria.DocumentType)
          Cmd.Parameters.AddWithValue("@InvestorID", Criteria.InvestorId)
        End Sub

      Document.AddAdditionalCommandParameters =
        Sub(Document, Cmd)
          If TypeOf Document Is InvestorDocumentFile Then
            Cmd.Parameters.AddWithValue("@InvestorID", CType(Document, InvestorDocumentFile).InvestorId)
          End If
        End Sub

    End Sub

    Private Class Criteria
      Inherits Document.Criteria

      Public Property InvestorId As Integer?

      Public Property DocumentType As DocumentType

    End Class

  End Class

End Namespace