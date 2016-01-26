Imports System.Net
Imports System.Web.Http

Public Class TradeRequestController
  Inherits APIControllerBase(Of CSLib.Trades.TradeRequest, CSLib.Trades.TradeRequestList, Api.Models.TradeRequest)

  Public Function GetTradeRequest(ByVal guidString As String) As Api.Models.TradeRequest

    Return GetItem(guidString)

  End Function

  Public Function GetTradeRequestList() As List(Of Api.Models.TradeRequest)

    Return GetList()

  End Function

  Public Function PostTradeRequest(<FromBody()> ByVal Model As Api.Models.TradeRequest) As APIResponse

    Return Post(Model)

  End Function

  'Public Function PutTradeRequest(ByVal guidString As String, <FromBody()> ByVal Model As Api.Models.TradeRequest) As APIResponse

  '  Return Put(guidString, Model)

  'End Function

  'Public Sub DeleteTradeRequest(ByVal guidString As String)

  '  Delete(guidString)

  'End Sub

  Protected Overrides Function GetItemFromBusinessObject(ByRef guid As Guid) As CSLib.Trades.TradeRequest

    'Return CSLib.Trades.TradeRequestList.GetTradeRequestList(guid)

    Dim tradeRequestList As CSLib.Trades.TradeRequestList = CSLib.Trades.TradeRequestList.GetTradeRequestList(guid)
    Dim tradeRequest As CSLib.Trades.TradeRequest = Nothing
    If tradeRequestList.Count > 0 Then
      tradeRequest = tradeRequestList(0)
    End If
    Return tradeRequest

  End Function

  Protected Overrides Function GetListFromBusinessObject() As CSLib.Trades.TradeRequestList

    Return CSLib.Trades.TradeRequestList.GetTradeRequestList()

  End Function

  Protected Overrides Function GetItemFromObjectList(ByRef List As CSLib.Trades.TradeRequestList, guid As Guid) As CSLib.Trades.TradeRequest

    Return CSLib.Trades.TradeRequestList.GetTradeRequestList().GetItem(guid)

  End Function
End Class
