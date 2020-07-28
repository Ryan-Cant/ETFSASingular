Public Class InstrumentProviderController
  Inherits APIControllerBase(Of ETLib.Maintenance.InstrumentProvider, ETLib.Maintenance.InstrumentProviderList, Api.Models.InstrumentProvider)

  ''' <summary>
  ''' Returns all the Instrument Providers
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetInstrumentProviderList() As List(Of Api.Models.InstrumentProvider)

    Return GetList(ETLib.Maintenance.InstrumentProviderList.GetInstrumentProviderList())

  End Function
End Class
