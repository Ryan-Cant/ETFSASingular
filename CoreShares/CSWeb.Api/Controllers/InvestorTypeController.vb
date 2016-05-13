Imports System.Net
Imports System.Web.Http

Public Class InvestorTypeController
  Inherits APIControllerBase(Of CSLib.Maintenance.InvestorType, CSLib.Maintenance.InvestorTypeList, Api.Models.InvestorType)

    ''' <summary>
    '''Returns all Investor Types
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
    ''' 
  Public Function GetInvestorTypeList() As List(Of Api.Models.InvestorType)

    Return GetList(CSLib.Maintenance.InvestorTypeList.GetInvestorTypeList())

  End Function


End Class
