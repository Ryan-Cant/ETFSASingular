Imports System.Net
Imports System.Web.Http

Public Class PortfolioTypeController
  Inherits APIControllerBaseBase(Of CSLib.Maintenance.PortfolioType, CSLib.Maintenance.PortfolioTypeList, Api.Models.PortfolioType)

  Public Function GetPortfolioTypeList() As List(Of Api.Models.PortfolioType)

    Return GetList()

  End Function

  Protected Overrides Function GetListFromBusinessObject() As CSLib.Maintenance.PortfolioTypeList

    Return CSLib.Maintenance.PortfolioTypeList.GetPortfolioTypeList()

  End Function

End Class
