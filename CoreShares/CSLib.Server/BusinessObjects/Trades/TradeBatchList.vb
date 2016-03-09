' Generated 09 Mar 2016 14:01 - Singular Systems Object Generator Version 2.2.677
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
  Public Class TradeBatchList
    Inherits CSBusinessListBase(Of TradeBatchList, TradeBatch)

#Region " Business Methods "

    Public Function GetItem(TradeBatchID As Integer) As TradeBatch

      For Each child As TradeBatch In Me
        If child.TradeBatchID = TradeBatchID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "Trade Batches"

    End Function

    Public Function GetTradeRequest(TradeRequestID As Integer) As TradeRequest

      Dim obj As TradeRequest = Nothing
      For Each parent As TradeBatch In Me
        obj = parent.TradeRequestList.GetItem(TradeRequestID)
        If obj IsNot Nothing Then
          Return obj
        End If
      Next
      Return Nothing

    End Function

#End Region

#Region " Data Access "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public Sub New()


      End Sub

    End Class

    Public Shared Function NewTradeBatchList() As TradeBatchList

      Return New TradeBatchList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

    Public Shared Function GetTradeBatchList() As TradeBatchList

      Return DataPortal.Fetch(Of TradeBatchList)(New Criteria())

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      While sdr.Read
        Me.Add(TradeBatch.GetTradeBatch(sdr))
      End While
      Me.RaiseListChangedEvents = True

      Dim parent As TradeBatch = Nothing
      If sdr.NextResult() Then
        While sdr.Read
          If parent Is Nothing OrElse parent.TradeBatchID <> sdr.GetInt32(2) Then
            parent = Me.GetItem(sdr.GetInt32(2))
          End If
          parent.TradeRequestList.RaiseListChangedEvents = False
          parent.TradeRequestList.Add(TradeRequest.GetTradeRequest(sdr))
          parent.TradeRequestList.RaiseListChangedEvents = True
        End While
      End If


      For Each child As TradeBatch In Me
        child.CheckRules()
        For Each TradeRequest As TradeRequest In child.TradeRequestList
          TradeRequest.CheckRules()
        Next
      Next

    End Sub

    Protected Overrides Sub DataPortal_Fetch(criteria As Object)

      Dim crit As Criteria = criteria
      Using cn As New SqlConnection(Singular.Settings.ConnectionString)
        cn.Open()
        Try
          Using cm As SqlCommand = cn.CreateCommand
            cm.CommandType = CommandType.StoredProcedure
            cm.CommandText = "GetProcs.getTradeBatchList"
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