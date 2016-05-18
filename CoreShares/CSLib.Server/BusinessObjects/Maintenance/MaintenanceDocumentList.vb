' Generated 10 May 2016 12:52 - Singular Systems Object Generator Version 2.1.676
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Maintenance

  <Serializable()> _
  Public Class MaintenanceDocumentList
    Inherits Singular.Documents.DocumentProviderListBase(Of MaintenanceDocumentList, MaintenanceDocument)

#Region " Business Methods "

    Public Function GetItem(MaintenanceDocumentID As Integer) As MaintenanceDocument

      For Each child As MaintenanceDocument In Me
        If child.MaintenanceDocumentID = MaintenanceDocumentID Then
          Return child
        End If
      Next
      Return Nothing

    End Function


    Public Function GetItemByMaintenanceDocumentTypeID(MaintenanceDocTypeID As Integer) As MaintenanceDocument

      For Each child As MaintenanceDocument In Me
        If child.MaintenanceDocTypeID = MaintenanceDocTypeID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "Maintenance Documents"

    End Function

#End Region

#Region " Data Access "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      'Public Property MaintenanceDocTypeID As Integer

      Public Sub New()

      End Sub

    End Class

#Region " Common "

    Public Shared Function NewMaintenanceDocumentList() As MaintenanceDocumentList

      Return New MaintenanceDocumentList()

    End Function

    Public Shared Sub BeginGetMaintenanceDocumentList(CallBack As EventHandler(Of DataPortalResult(Of MaintenanceDocumentList)))

      Dim dp As New DataPortal(Of MaintenanceDocumentList)()
      AddHandler dp.FetchCompleted, CallBack
      dp.BeginFetch(New Criteria())

    End Sub

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

#End Region

#Region " Silverlight "

#If SILVERLIGHT Then

#End Region

#Region " .NET Data Access "

#Else

#End Region

#Region " .Net Data Access "

    Public Shared Function GetMaintenanceDocumentList() As MaintenanceDocumentList

      Return DataPortal.Fetch(Of MaintenanceDocumentList)(New Criteria())

    End Function

    'Public Shared Function GetMaintenanceDocumentList(MaintenanceDocumentTypeID As Integer) As MaintenanceDocumentList

    '	Return DataPortal.Fetch(Of MaintenanceDocumentList)(New Criteria() With {.MaintenanceDocTypeID = MaintenanceDocumentTypeID})

    'End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      While sdr.Read
        Me.Add(MaintenanceDocument.GetMaintenanceDocument(sdr))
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
            cm.CommandText = "GetProcs.getMaintenanceDocumentList"
            '	cm.Parameters.AddWithValue("@MaintenanceDocTypeID", Singular.Misc.ZeroNothingDBNull(crit.MaintenanceDocTypeID))
            Using sdr As New SafeDataReader(cm.ExecuteReader)
              Fetch(sdr)
            End Using
          End Using
        Finally
          cn.Close()
        End Try
      End Using

    End Sub

    Public Overloads Sub Update()

      Me.RaiseListChangedEvents = False
      Try
        ' Loop through each deleted child object and call its Update() method
        For Each Child As MaintenanceDocument In DeletedList
          Child.DeleteSelf()
        Next

        ' Then clear the list of deleted objects because they are truly gone now.
        DeletedList.Clear()

        ' Loop through each non-deleted child object and call its Update() method
        For Each Child As MaintenanceDocument In Me
          If Child.IsNew OrElse Child.MaintenanceDocumentID = 0 Then
            Child.Insert()
          Else
            Child.Update()
          End If
        Next
      Finally
        Me.RaiseListChangedEvents = True
      End Try

    End Sub

    Protected Overrides Sub DataPortal_Update()

      UpdateTransactional(AddressOf Update)

    End Sub

#End If

#End Region

#End Region

  End Class

End Namespace