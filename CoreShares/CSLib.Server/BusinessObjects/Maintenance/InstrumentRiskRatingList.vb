' Generated 11 May 2016 00:44 - Singular Systems Object Generator Version 2.2.677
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
  Public Class InstrumentRiskRatingList
    Inherits CSBusinessListBase(Of InstrumentRiskRatingList, InstrumentRiskRating)

#Region " Business Methods "

    Public Function GetItem(InstrumentRiskRatingID As Integer) As InstrumentRiskRating

      For Each child As InstrumentRiskRating In Me
        If child.InstrumentRiskRatingID = InstrumentRiskRatingID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "Instrument Risk Ratings"

    End Function

#End Region

#Region " Data Access "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public Sub New()


      End Sub

    End Class

    Public Shared Function NewInstrumentRiskRatingList() As InstrumentRiskRatingList

      Return New InstrumentRiskRatingList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

    Public Shared Function GetInstrumentRiskRatingList() As InstrumentRiskRatingList

      Return DataPortal.Fetch(Of InstrumentRiskRatingList)(New Criteria())

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      While sdr.Read
        Me.Add(InstrumentRiskRating.GetInstrumentRiskRating(sdr))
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
            cm.CommandText = "GetProcs.getInstrumentRiskRatingList"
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