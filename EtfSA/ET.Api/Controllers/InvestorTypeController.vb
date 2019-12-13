Imports System.Net
Imports System.Web.Http

Public Class InvestorTypeController
  Inherits APIControllerBase(Of ETLib.Maintenance.InvestorType, ETLib.Maintenance.InvestorTypeList, Api.Models.InvestorType)

  ''' <summary>
  ''' Returns all Investor Types
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetInvestorTypeList() As List(Of Api.Models.InvestorType)

    Return GetList(ETLib.Maintenance.InvestorTypeList.GetInvestorTypeList())

  End Function


End Class
