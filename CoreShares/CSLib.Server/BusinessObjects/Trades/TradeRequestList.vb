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
  Public Class TradeRequestList
    Inherits CSBusinessListBase(Of TradeRequestList, TradeRequest)

#Region " Business Methods "

    Public Function GetItem(TradeRequestID As Integer) As TradeRequest

      For Each child As TradeRequest In Me
        If child.TradeRequestID = TradeRequestID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "Trade Requests"

    End Function

#End Region

#Region " Data Access "

    Public Shared Function NewTradeRequestList() As TradeRequestList

      Return New TradeRequestList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

#End Region

  End Class

End Namespace