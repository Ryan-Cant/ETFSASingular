' Generated 11 May 2016 12:00 - Singular Systems Object Generator Version 2.2.677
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
  Public Class ROInstrumentRiskRatingList
    Inherits CSReadOnlyListBase(Of ROInstrumentRiskRatingList, ROInstrumentRiskRating)

#Region " Business Methods "

    Public Function GetItem(InstrumentRiskRatingID As Integer) As ROInstrumentRiskRating

      For Each child As ROInstrumentRiskRating In Me
        If child.InstrumentRiskRatingID = InstrumentRiskRatingID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "RO Instrument Risk Ratings"

    End Function

#End Region

#Region " Data Access "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public Sub New()


      End Sub

    End Class

    Public Shared Function NewROInstrumentRiskRatingList() As ROInstrumentRiskRatingList

      Return New ROInstrumentRiskRatingList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

    Public Shared Function GetROInstrumentRiskRatingList() As ROInstrumentRiskRatingList

      Return DataPortal.Fetch(Of ROInstrumentRiskRatingList)(New Criteria())

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      Me.IsReadOnly = False
      While sdr.Read
        Me.Add(ROInstrumentRiskRating.GetROInstrumentRiskRating(sdr))
      End While
      Me.IsReadOnly = True
      Me.RaiseListChangedEvents = True

    End Sub

    Protected Overrides Sub DataPortal_Fetch(criteria As Object)

      Dim crit As Criteria = criteria
      Using cn As New SqlConnection(Singular.Settings.ConnectionString)
        cn.Open()
        Try
          Using cm As SqlCommand = cn.CreateCommand
            cm.CommandType = CommandType.StoredProcedure
            cm.CommandText = "GetProcs.getROInstrumentRiskRatingList"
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