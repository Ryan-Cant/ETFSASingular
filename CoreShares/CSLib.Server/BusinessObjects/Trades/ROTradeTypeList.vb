' Generated 04 Mar 2016 12:21 - Singular Systems Object Generator Version 2.1.676
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Trades

  <Serializable()> _
  Public Class ROTradeTypeList
    Inherits CSReadOnlyListBase(Of ROTradeTypeList, ROTradeType)

#Region " Business Methods "

    Public Function GetItem(TradeTypeID As Integer) As ROTradeType

      For Each child As ROTradeType In Me
        If child.TradeTypeID = TradeTypeID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "Trade Types"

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

    Public Shared Function NewROTradeTypeList() As ROTradeTypeList

      Return New ROTradeTypeList()

    End Function

    Public Shared Sub BeginGetROTradeTypeList(criteria As Criteria, CallBack As EventHandler(Of DataPortalResult(Of ROTradeTypeList)))

      Dim dp As New DataPortal(Of ROTradeTypeList)()
      AddHandler dp.FetchCompleted, CallBack
      dp.BeginFetch(criteria)

    End Sub


    Public Shared Sub BeginGetROTradeTypeList(CallBack As EventHandler(Of DataPortalResult(Of ROTradeTypeList)))

      Dim dp As New DataPortal(Of ROTradeTypeList)()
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

    Public Shared Function GetROTradeTypeList() As ROTradeTypeList

      Return DataPortal.Fetch(Of ROTradeTypeList)(New Criteria())

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      Me.IsReadOnly = False
      While sdr.Read
        Me.Add(ROTradeType.GetROTradeType(sdr))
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
            cm.CommandText = "GetProcs.getROTradeTypeList"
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