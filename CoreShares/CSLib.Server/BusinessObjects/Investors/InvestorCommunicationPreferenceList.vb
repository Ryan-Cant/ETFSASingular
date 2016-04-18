' Generated 14 Apr 2016 16:11 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Investors

  <Serializable()> _
  Public Class InvestorCommunicationPreferenceList
    Inherits CSBusinessListBase(Of InvestorCommunicationPreferenceList, InvestorCommunicationPreference)

#Region " Business Methods "

    Public Function GetItem(InvestorCommunicationPreferenceID As Integer) As InvestorCommunicationPreference

      For Each child As InvestorCommunicationPreference In Me
        If child.InvestorCommunicationPreferenceID = InvestorCommunicationPreferenceID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Function GetItemByType(CommunicationTypeID As Integer) As InvestorCommunicationPreference

      For Each child As InvestorCommunicationPreference In Me
        If child.CommunicationTypeID = CommunicationTypeID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "Investor Communication Preferences"

    End Function

#End Region

#Region " Data Access "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public Sub New()


      End Sub

    End Class

    Public Shared Function NewInvestorCommunicationPreferenceList() As InvestorCommunicationPreferenceList

      Return New InvestorCommunicationPreferenceList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

    Public Shared Function GetInvestorCommunicationPreferenceList() As InvestorCommunicationPreferenceList

      Return DataPortal.Fetch(Of InvestorCommunicationPreferenceList)(New Criteria())

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      While sdr.Read
        Me.Add(InvestorCommunicationPreference.GetInvestorCommunicationPreference(sdr))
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
            cm.CommandText = "GetProcs.getInvestorCommunicationPreferenceList"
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