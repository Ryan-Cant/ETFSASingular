Imports System.Net
Imports System.Web.Http

Public Class InvestorTypeController
  Inherits APIControllerBase(Of CSLib.Maintenance.InvestorType, CSLib.Maintenance.InvestorTypeList, Api.Models.InvestorType)

  Public Function GetInvestorTypeList() As List(Of Api.Models.InvestorType)

    Return GetList(CSLib.Maintenance.InvestorTypeList.GetInvestorTypeList())

  End Function


End Class
