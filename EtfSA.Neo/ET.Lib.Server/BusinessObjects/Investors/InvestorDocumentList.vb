' Generated 07 Sep 2015 11:15 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
Imports ET.Api.Models.Enums
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Investors

  <Serializable()>
  Public Class InvestorDocumentList
    Inherits ETBusinessListBase(Of InvestorDocumentList, InvestorDocument)

#Region " Business Methods "

    Public Function GetItem(InvestorDocumentID As Integer) As InvestorDocument

      For Each child As InvestorDocument In Me
        If child.InvestorDocumentID = InvestorDocumentID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Function GetItem(guid As Guid) As InvestorDocument

      For Each child As InvestorDocument In Me
        If child.Guid = guid Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "Investor Documents"

    End Function

#End Region

#Region " Data Access "

    <Serializable()>
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public GUID As Guid
      Public InvestorID As Integer
      Public DocumentTypeID As Integer?
      Public FetchAll As Boolean = False
      Public Sub New()


      End Sub

      Public Sub New(GUID)

        Me.GUID = GUID

      End Sub

    End Class

    Public Shared Function NewInvestorDocumentList() As InvestorDocumentList

      Return New InvestorDocumentList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

    Public Shared Function GetInvestorDocumentList() As InvestorDocumentList

      Return DataPortal.Fetch(Of InvestorDocumentList)(New Criteria())

    End Function

    Public Shared Function GetInvestorDocumentList(InvestorID As Integer) As InvestorDocumentList

      Return DataPortal.Fetch(Of InvestorDocumentList)(New Criteria() With {.InvestorID = InvestorID})

    End Function

    Public Shared Function GetInvestorDocumentList(InvestorID As Integer, DocumentTypeID As Integer) As InvestorDocumentList

      Return DataPortal.Fetch(Of InvestorDocumentList)(New Criteria() With {.InvestorID = InvestorID, .DocumentTypeID = DocumentTypeID, .FetchAll = True})

    End Function

    Public Shared Function GetInvestorDocumentList(ByVal guid As Guid) As InvestorDocumentList

      Return DataPortal.Fetch(Of InvestorDocumentList)(New Criteria(guid))

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      While sdr.Read
        Me.Add(InvestorDocument.GetInvestorDocument(sdr))
      End While
      Me.RaiseListChangedEvents = True

    End Sub

    Protected Overrides Sub DataPortal_Fetch(criteria As Object)

      Dim crit As Criteria = criteria
      Using cn As New SqlConnection(Singular.Settings.ConnectionString)
        cn.Open()
        Try
          Using cm As SqlCommand = cn.CreateCommand
            cm.CommandType = CommandType.StoredProcedure
            cm.CommandText = "GetProcs.getInvestorDocumentList"

            If Singular.Misc.IsNullNothing(crit.InvestorID, True) Then
              cm.Parameters.AddWithValue("@InvestorID", Security.ETWebSecurity.CurrentIdentity.InvestorID)
            Else
              cm.Parameters.AddWithValue("@InvestorID", crit.InvestorID)
            End If

            If Not crit.GUID = Guid.Empty Then
              cm.Parameters.AddWithValue("@RecordUID", Misc.NothingDBNull(crit.GUID))
            End If

            cm.Parameters.AddWithValue("@DocumentTypeID", Misc.NothingDBNull(crit.DocumentTypeID))
            cm.Parameters.AddWithValue("@FetchAll", crit.FetchAll)

            Using sdr As New SafeDataReader(cm.ExecuteReader)
              Fetch(sdr)
            End Using
          End Using
        Finally
          cn.Close()
        End Try
      End Using

    End Sub

#End Region

  End Class

End Namespace