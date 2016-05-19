Imports System.Net
Imports System.Web.Http
Imports System.Net.Http


Public Class TradeCostsController
	Inherits ApiController

	Public Function getTradeCostsList() As Api.Models.TradeCost
		Dim Model As New CSWeb.Api.Models.TradeCost()

		Model.StrateCostPercentage = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GeneralSettings).StrateCostPercentage
		Model.StrateCostMin = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GeneralSettings).StrateCostMin
		Model.StrateCostMax = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GeneralSettings).StrateCostMax
		Model.InvestorProtectionLevy = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GeneralSettings).InvestorProtectionLevy	'
		Model.Vat = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GeneralSettings).Vat
		Model.STT = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GeneralSettings).STT
		Model.CSDPCost = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GeneralSettings).CSDPCost
		Model.Brokerage = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GeneralSettings).Brokerage

		Return Model
	End Function

End Class