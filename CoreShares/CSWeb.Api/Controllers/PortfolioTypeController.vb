Imports System.Net
Imports System.Web.Http

Public Class PortfolioTypeController
  Inherits APIControllerBase(Of CSLib.Maintenance.PortfolioType, CSLib.Maintenance.PortfolioTypeList, Api.Models.PortfolioType)

    ''' <summary>
    ''' Returns all Portfolio Types
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
  Public Function GetPortfolioTypeList() As List(Of Api.Models.PortfolioType)

    Return GetList(CSLib.Maintenance.PortfolioTypeList.GetPortfolioTypeList())

  End Function


End Class
