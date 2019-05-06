Imports System.Net
Imports System.Web.Http

Public Class InstrumentController
  Inherits APIControllerBase(Of CSLib.Maintenance.Instrument, CSLib.Maintenance.InstrumentList, Api.Models.Instrument)

  ''' <summary>
  '''Returns all Intruments Including Instrument information from Global.
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetInstrumentList() As List(Of Api.Models.Instrument)

    Dim InstrumentList = CSLib.Maintenance.InstrumentList.GetInstrumentList()
    'CSLib.Integration.InvestorIntegration.UpdateInstrumentListPrices(InstrumentList)
    'UpdateInstrumentListPrices()
    Return GetList(InstrumentList)

  End Function

  ''' <summary>
  '''Returns all Tradeable Instruments for a particular portfolio type.
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetTradeableInstrumentList(ByVal PortfolioTypeID As Integer) As List(Of Api.Models.Instrument)

    Dim InstrumentList = CSLib.Maintenance.InstrumentList.GetInstrumentList(Nothing, Nothing, False, False, PortfolioTypeID)
    'CSLib.Integration.InvestorIntegration.UpdateInstrumentListPrices(InstrumentList)

    Return GetList(InstrumentList)

  End Function

  ' Remove below method after restrictions on tradeable instruments per portfolio type is ready

  ''' <summary>
  '''Returns all Tradeable Instruments.
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetTradeableInstrumentList() As List(Of Api.Models.Instrument)

    Dim InstrumentList = CSLib.Maintenance.InstrumentList.GetInstrumentList(Nothing, Nothing, False, False)
    'CSLib.Integration.InvestorIntegration.UpdateInstrumentListPrices(InstrumentList)

    Return GetList(InstrumentList)

  End Function

End Class
