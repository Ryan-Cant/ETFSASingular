Imports System.Net
Imports System.Web.Http

Public Class InstrumentController
  Inherits APIControllerBase(Of CSLib.Maintenance.Instrument, CSLib.Maintenance.InstrumentList, Api.Models.Instrument)

    ''' <summary>
    '''Returns all Intruments
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>

  Public Function GetInstrumentList() As List(Of Api.Models.Instrument)

    Dim InstrumentList = CSLib.Maintenance.InstrumentList.GetInstrumentList()
    CSLib.Integration.InvestorIntegration.UpdateInstrumentListPrices(InstrumentList)

    Return GetList(InstrumentList)

  End Function


	''' <summary>
	'''Returns all Tradabele Instruments of a specified InstrumentID
	''' </summary>
	''' <returns></returns>
	''' <remarks></remarks>
  Public Function GetTradeableInstrumentList(InstrumentID As Integer) As List(Of Api.Models.Instrument)

    Dim InstrumentList = CSLib.Maintenance.InstrumentList.GetInstrumentList(Nothing, True, False, False)
    CSLib.Integration.InvestorIntegration.UpdateInstrumentListPrices(InstrumentList)

    Return GetList(InstrumentList)

  End Function



End Class
