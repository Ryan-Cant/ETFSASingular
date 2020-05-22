Imports System.Net
Imports System.Web.Http
Imports System.Net.Http


Public Class TradeCostsController
	Inherits ApiController

	''' <summary>
  ''' Returns all Trade Costs and Rates
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
	Public Function GetTradeCostsList() As Api.Models.TradeCost

    Dim Model As New ET.Api.Models.TradeCost()
    Dim obj = Singular.SystemSettings.GetSystemSetting(Of ETLib.SystemSettings.GeneralSettings)()

    Try
			Model.StrateCostPercentage = obj.StrateCostPercentage
			Model.StrateCostMin = obj.StrateCostMin
			Model.StrateCostMax = obj.StrateCostMax
			Model.InvestorProtectionLevy = obj.InvestorProtectionLevy	'
			Model.Vat = obj.Vat
			Model.STT = obj.STT
			Model.CSDPCost = obj.CSDPCost
      Model.Brokerage = obj.Brokerage
      Model.MoneyMarkedRate = obj.MoneyMarkedRate
      Model.MinLumpSumAmount = obj.MinLumpSumAmount
      Model.AnnualContributionLimit = obj.AnnualContributionLimit

      Return Model

		Catch ex As Exception
			Throw ex
		End Try



	End Function

End Class