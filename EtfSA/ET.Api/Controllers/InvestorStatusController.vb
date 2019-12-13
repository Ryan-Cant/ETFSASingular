Imports System.Net
Imports System.Web.Http

Public Class InvestorStatusController
  Inherits APIReadOnlyControllerBase(Of ETLib.Investors.ROInvestorStatus, ETLib.Investors.ROInvestorStatusList, Api.Models.InvestorStatus)


  ''' <summary>
  ''' Returns all Investor Statuses
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetInvestorStatusList() As List(Of Api.Models.InvestorStatus)

    Return GetList(ETLib.Investors.ROInvestorStatusList.GetROInvestorStatusList())

  End Function


End Class
