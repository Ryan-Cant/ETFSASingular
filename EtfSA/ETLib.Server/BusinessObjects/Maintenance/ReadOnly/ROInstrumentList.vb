' Generated 04 Mar 2016 12:24 - Singular Systems Object Generator Version 2.1.676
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
  Public Class ROInstrumentList
    Inherits ETReadOnlyListBase(Of ROInstrumentList, ROInstrument)

#Region " Business Methods "

    Public Function GetItem(InstrumentID As Integer) As ROInstrument

      For Each child As ROInstrument In Me
        If child.InstrumentID = InstrumentID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Function GetItemByInstrumentName(InstrumentName As String) As ROInstrument

      For Each child As ROInstrument In Me
        If child.Instrument = InstrumentName Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "Instruments"

    End Function

#End Region

#Region " Data Access "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public Sub New()


      End Sub

    End Class

#Region " Common "

    Public Shared Function NewROInstrumentList() As ROInstrumentList

      Return New ROInstrumentList()

    End Function

    Public Shared Sub BeginGetROInstrumentList(criteria As Criteria, CallBack As EventHandler(Of DataPortalResult(Of ROInstrumentList)))

      Dim dp As New DataPortal(Of ROInstrumentList)()
      AddHandler dp.FetchCompleted, CallBack
      dp.BeginFetch(criteria)

    End Sub


    Public Shared Sub BeginGetROInstrumentList(CallBack As EventHandler(Of DataPortalResult(Of ROInstrumentList)))

      Dim dp As New DataPortal(Of ROInstrumentList)()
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

    Public Shared Function GetROInstrumentList() As ROInstrumentList

      Return DataPortal.Fetch(Of ROInstrumentList)(New Criteria())

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      Me.IsReadOnly = False
      While sdr.Read
        Me.Add(ROInstrument.GetROInstrument(sdr))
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
            cm.CommandText = "GetProcs.getROInstrumentList"
            Using sdr As New SafeDataReader(cm.ExecuteReader)
              Fetch(sdr)
            End Using
          End Using
        Finally
          cn.Close()
        End Try
      End Using

    End Sub

#End If

#End Region

#End Region

  End Class

End Namespace