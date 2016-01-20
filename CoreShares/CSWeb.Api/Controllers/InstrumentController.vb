Imports System.Net
Imports System.Web.Http

Public Class InstrumentController
  Inherits APIControllerBaseBase(Of CSLib.Maintenance.Instrument, CSLib.Maintenance.InstrumentList, Api.Models.Instrument)

  Public Function GetInstrumentList() As List(Of Api.Models.Instrument)

    Return GetList()

  End Function

  Protected Overrides Function GetListFromBusinessObject() As CSLib.Maintenance.InstrumentList

    Return CSLib.Maintenance.InstrumentList.GetInstrumentList()

  End Function

End Class
