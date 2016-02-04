Imports System.Net
Imports System.Web.Http

Public Class TradeTypeController
  Inherits APIControllerBase(Of CSLib.Maintenance.TradeType, CSLib.Maintenance.TradeTypeList, Api.Models.TradeType)

  Public Function GetTradeTypeList() As List(Of Api.Models.TradeType)

    Return GetList(CSLib.Maintenance.TradeTypeList.GetTradeTypeList())

  End Function


End Class
