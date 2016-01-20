Imports System.Net
Imports System.Web.Http

Public Class TradeTypeController
  Inherits APIControllerBaseBase(Of CSLib.Maintenance.TradeType, CSLib.Maintenance.TradeTypeList, Api.Models.TradeType)

  Public Function GetTradeTypeList() As List(Of Api.Models.TradeType)

    Return GetList()

  End Function

  Protected Overrides Function GetListFromBusinessObject() As CSLib.Maintenance.TradeTypeList

    Return CSLib.Maintenance.TradeTypeList.GetTradeTypeList()

  End Function

End Class
