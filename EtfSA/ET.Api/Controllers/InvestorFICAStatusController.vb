Imports System.Net
Imports System.Web.Http

Public Class InvestorFICAStatusController
  Inherits APIReadOnlyControllerBase(Of ETLib.Maintenance.ROInvestorFICAStatus, ETLib.Maintenance.ROInvestorFICAStatusList, Api.Models.InvestorFICAStatus)


  ''' <summary>
  ''' Returns all Investor FICA Statuses
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetInvestorFICAStatusList() As List(Of Api.Models.InvestorFicaStatus)

    Return GetList(ETLib.Maintenance.ROInvestorFICAStatusList.GetROInvestorFICAStatusList())

  End Function


End Class
