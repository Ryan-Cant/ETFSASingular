Imports System.Net
Imports System.Web.Http

Public Class InstrumentController
  Inherits APIControllerBase(Of CSLib.Maintenance.Instrument, CSLib.Maintenance.InstrumentList, Api.Models.Instrument)

  Public Function GetInstrumentList() As List(Of Api.Models.Instrument)

    Return GetList(CSLib.Maintenance.InstrumentList.GetInstrumentList())

  End Function

  Public Function GetTradeableInstrumentList(InstrumentID As Integer) As List(Of Api.Models.Instrument)

    Return GetList(CSLib.Maintenance.InstrumentList.GetInstrumentList(Nothing, True, False, False))

  End Function



End Class
