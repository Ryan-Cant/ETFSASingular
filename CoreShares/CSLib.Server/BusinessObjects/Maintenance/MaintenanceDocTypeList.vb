' Generated 10 May 2016 12:57 - Singular Systems Object Generator Version 2.1.676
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
  Public Class MaintenanceDocTypeList
    Inherits CSBusinessListBase(Of MaintenanceDocTypeList, MaintenanceDocType)

#Region " Business Methods "

    Public Function GetItem(MaintenanceDocTypeID As Integer) As MaintenanceDocType

      For Each child As MaintenanceDocType In Me
        If child.MaintenanceDocTypeID = MaintenanceDocTypeID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "Maintenance Doc Types"

    End Function

#End Region

#Region " Data Access "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public Property MaintenanceDocumentTypeID As Integer


      Public Sub New()


      End Sub

    End Class

#Region " Common "

    Public Shared Function NewMaintenanceDocTypeList() As MaintenanceDocTypeList

      Return New MaintenanceDocTypeList()

    End Function

    Public Shared Sub BeginGetMaintenanceDocTypeList(CallBack As EventHandler(Of DataPortalResult(Of MaintenanceDocTypeList)))

      Dim dp As New DataPortal(Of MaintenanceDocTypeList)()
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

    Public Shared Function GetMaintenanceDocTypeList() As MaintenanceDocTypeList

      Return DataPortal.Fetch(Of MaintenanceDocTypeList)(New Criteria())

    End Function

    Public Shared Function GetMaintenanceDocTypeList(MaintenanceDocumentTypeID As Integer) As MaintenanceDocTypeList

      Return DataPortal.Fetch(Of MaintenanceDocTypeList)(New Criteria() With {.MaintenanceDocumentTypeID = MaintenanceDocumentTypeID})

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      While sdr.Read
        Me.Add(MaintenanceDocType.GetMaintenanceDocType(sdr))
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
            cm.CommandText = "GetProcs.getMaintenanceDocTypeList"
            cm.Parameters.AddWithValue("@MaintenanceDocTypeID", Singular.Misc.ZeroNothingDBNull(crit.MaintenanceDocumentTypeID))

            Using sdr As New SafeDataReader(cm.ExecuteReader)
              Fetch(sdr)
            End Using
          End Using
        Finally
          cn.Close()
        End Try
      End Using

    End Sub

    Friend Sub Update()

      Me.RaiseListChangedEvents = False
      Try
        ' Loop through each deleted child object and call its Update() method
        For Each Child As MaintenanceDocType In DeletedList
          Child.DeleteSelf()
        Next

        ' Then clear the list of deleted objects because they are truly gone now.
        DeletedList.Clear()

        ' Loop through each non-deleted child object and call its Update() method
        For Each Child As MaintenanceDocType In Me
          If Child.IsNew Then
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