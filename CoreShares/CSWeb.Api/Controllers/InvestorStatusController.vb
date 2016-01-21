Imports System.Net
Imports System.Web.Http

Public Class InvestorStatusController
  Inherits APIReadOnlyControllerBase(Of CSLib.Investors.ROInvestorStatus, CSLib.Investors.ROInvestorStatusList, Api.Models.InvestorStatus)

  Public Function GetInvestorStatusList() As List(Of Api.Models.InvestorStatus)

    Return GetList()

  End Function

  Protected Overrides Function GetListFromBusinessObject() As CSLib.Investors.ROInvestorStatusList

    Return CSLib.Investors.ROInvestorStatusList.GetROInvestorStatusList()

  End Function

End Class
