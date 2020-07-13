Imports System.Web.Mvc

Public Class StrategyController
  Inherits APIControllerBase(Of ETLib.Maintenance.Strategy, ETLib.Maintenance.StrategyList, Api.Models.Strategy)

  ''' <summary>
  ''' Returns all the Strategies
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetStrategyList() As List(Of Api.Models.Strategy)

    Return GetList(ETLib.Maintenance.StrategyList.GetStrategyList())

  End Function

End Class
