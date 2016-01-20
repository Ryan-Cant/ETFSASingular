Imports System.Net
Imports System.Web.Http

Public Class InvestorTypeController
  Inherits APIControllerBaseBase(Of CSLib.Maintenance.InvestorType, CSLib.Maintenance.InvestorTypeList, Api.Models.InvestorType)

  Public Function GetInvestorTypeList() As List(Of Api.Models.InvestorType)

    Return GetList()

  End Function

  Protected Overrides Function GetListFromBusinessObject() As CSLib.Maintenance.InvestorTypeList

    Return CSLib.Maintenance.InvestorTypeList.GetInvestorTypeList()

  End Function

End Class
