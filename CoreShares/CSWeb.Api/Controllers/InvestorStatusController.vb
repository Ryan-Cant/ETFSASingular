Imports System.Net
Imports System.Web.Http

Public Class InvestorStatusController
  Inherits APIReadOnlyControllerBase(Of CSLib.Investors.ROInvestorStatus, CSLib.Investors.ROInvestorStatusList, Api.Models.InvestorStatus)


    ''' <summary>
    ''' Returns all Investor Statuses
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>

  Public Function GetInvestorStatusList() As List(Of Api.Models.InvestorStatus)

    Return GetList(CSLib.Investors.ROInvestorStatusList.GetROInvestorStatusList())

  End Function


End Class
