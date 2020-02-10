Imports System.Net
Imports System.Web.Http

Public Class TradeTypeController
  Inherits APIControllerBase(Of ETLib.Maintenance.TradeType, ETLib.Maintenance.TradeTypeList, Api.Models.TradeType)

  ''' <summary>
  ''' Returns all Trade Types
  ''' <returns></returns>
  ''' <remarks></remarks>
  ''' </summary>
  Public Function GetTradeTypeList() As List(Of Api.Models.TradeType)

    Return GetList(ETLib.Maintenance.TradeTypeList.GetTradeTypeList())

  End Function


End Class
