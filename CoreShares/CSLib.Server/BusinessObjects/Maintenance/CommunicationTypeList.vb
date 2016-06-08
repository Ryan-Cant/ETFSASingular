' Generated 14 Apr 2016 18:38 - Singular Systems Object Generator Version 2.2.677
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
  Public Class CommunicationTypeList
    Inherits CSBusinessListBase(Of CommunicationTypeList, CommunicationType)

#Region " Business Methods "

    Public Function GetItem(CommunicationTypeID As Integer) As CommunicationType

      For Each child As CommunicationType In Me
        If child.CommunicationTypeID = CommunicationTypeID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "Communication Types"

    End Function

    Public Function GetROAllowedCommunicationPreferenceType(AllowedCommunicationPreferenceTypeID As Integer) As ROAllowedCommunicationPreferenceType

      Dim obj As ROAllowedCommunicationPreferenceType = Nothing
      For Each parent As CommunicationType In Me
        obj = parent.ROAllowedCommunicationPreferenceTypeList.GetItem(AllowedCommunicationPreferenceTypeID)
        If obj IsNot Nothing Then
          Return obj
        End If
      Next
      Return Nothing

    End Function

    Public Function GetMessageFromTemplates(ByVal CommunicationType As CommonData.Enums.CommunicationTypes, ByVal Preference As CommonData.Enums.CommunicationPreferenceType, ByVal PlaceHolders As String(), ByVal Values As String()) As String

      Dim CommType = GetItem(CommunicationType)
      If CommType Is Nothing Then
        Throw New Exception("Error generating message: CommunicationType " & CommunicationType.ToString & " not found")
      End If
      Return CommType.GetMessageFromTemplate(Preference, PlaceHolders, Values)

    End Function


#End Region

#Region " Data Access "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public Sub New()


      End Sub

    End Class

    Public Shared Function NewCommunicationTypeList() As CommunicationTypeList

      Return New CommunicationTypeList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

    Public Shared Function GetCommunicationTypeList() As CommunicationTypeList

      Return DataPortal.Fetch(Of CommunicationTypeList)(New Criteria())

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      While sdr.Read
        Me.Add(CommunicationType.GetCommunicationType(sdr))
      End While
      Me.RaiseListChangedEvents = True

      Dim parent As CommunicationType = Nothing
      If sdr.NextResult() Then
        While sdr.Read
          If parent Is Nothing OrElse parent.CommunicationTypeID <> sdr.GetInt32(1) Then
            parent = Me.GetItem(sdr.GetInt32(1))
          End If
          parent.ROAllowedCommunicationPreferenceTypeList.RaiseListChangedEvents = False
          parent.ROAllowedCommunicationPreferenceTypeList.Add(ROAllowedCommunicationPreferenceType.GetROAllowedCommunicationPreferenceType(sdr))
          parent.ROAllowedCommunicationPreferenceTypeList.RaiseListChangedEvents = True
        End While
      End If


      For Each child As CommunicationType In Me
        child.CheckRules()
      Next

    End Sub

    Protected Overrides Sub DataPortal_Fetch(criteria As Object)

      Dim crit As Criteria = criteria
      Using cn As New SqlConnection(Singular.Settings.ConnectionString)
        cn.Open()
        Try
          Using cm As SqlCommand = cn.CreateCommand
            cm.CommandType = CommandType.StoredProcedure
            cm.CommandText = "GetProcs.getCommunicationTypeList"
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