Imports System.Net
Imports System.Web.Http

Public Class TradeRequestController
  Inherits APIControllerBase(Of CSLib.Trades.TradeRequest, CSLib.Trades.TradeRequestList, Api.Models.TradeRequest)






  Protected Friend Overrides Function GetItemFromBusinessObject(ByRef guid As Guid) As CSLib.Trades.TradeRequestList

    Return CSLib.Trades.TradeRequestList.GetTradeRequestList(guid)

  End Function

  Protected Friend Overrides Function GetListFromBusinessObject() As CSLib.Trades.TradeRequestList

    Return CSLib.Trades.TradeRequestList.GetTradeRequestList()

  End Function

  Protected Friend Overrides Function GetListFromObjectList(ByRef List As CSLib.Trades.TradeRequestList, guid As Guid) As CSLib.Trades.TradeRequest

    Return CSLib.Trades.TradeRequestList.GetTradeRequestList().GetItem(guid)

  End Function
End Class
