Imports System.Net
Imports System.Web.Http

Public Class InvestorFICAStatusController
  Inherits APIReadOnlyControllerBase(Of CSLib.Maintenance.ROInvestorFICAStatus, CSLib.Maintenance.ROInvestorFICAStatusList, Api.Models.InvestorFICAStatus)


    ''' <summary>
  ''' Returns all Investor FICA Statuses
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>

  Public Function GetInvestorFICAStatusList() As List(Of Api.Models.InvestorFicaStatus)

    Return GetList(CSLib.Maintenance.ROInvestorFICAStatusList.GetROInvestorFICAStatusList())

  End Function


End Class
