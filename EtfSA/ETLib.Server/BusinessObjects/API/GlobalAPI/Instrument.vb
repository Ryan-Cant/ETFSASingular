Imports System
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Threading.Tasks
Imports System.Security.Cryptography

Namespace API.GlobalAPI

  Public Class Instrument

    Public Shared Function GetInstruments(Optional PriceDate? As Date = Nothing,
                                          Optional InstrumentList As ETLib.Maintenance.InstrumentList = Nothing) As List(Of Get_Instrument)

      If Not PriceDate.HasValue Then PriceDate = Now.Date
      Dim StartDate As Date = PriceDate.Value.AddDays(-1)

      Dim list As Get_InstrumentList,
          limit As Integer = Singular.SystemSettings.GetSystemSetting(Of ETLib.SystemSettings.APISettings).InstrumentLimit,
          result As String = GlobalAPI.GetResponseStreamResult(String.Format("/rest/instruments/?limit={0}", limit), HttpWebRequestType.GET)

      list = New Get_InstrumentList((From e In CType(System.Web.Helpers.Json.Decode(result).elements, System.Web.Helpers.DynamicJsonArray)
                                     Select New Get_Instrument With {.name = e.name,
                                                                     .text = e.text,
                                                                     .id = e.all_ids(0).split(":")(3),
                                                                     .instrument = e.all_ids(1).split(":")(4)}).ToList,
                                                                 Now)

      Dim GetInstrumentPriceAddress = "/rest/instruments/urn:tau:natural:instrument:{0}/prices?start_date={1}&end_date={2}"

      For Each APIInstrument In list
        If InstrumentList Is Nothing OrElse InstrumentList.FirstOrDefault(Function(i) i.InstrumentCode = APIInstrument.instrument) IsNot Nothing Then

          'try get the instrument prices from the day before
          result = GlobalAPI.GetResponseStreamResult(String.Format(GetInstrumentPriceAddress, APIInstrument.instrument, StartDate.ToString("yyyy-MM-dd"), PriceDate.Value.ToString("yyyy-MM-dd")), HttpWebRequestType.GET)
          Dim obj = System.Web.Helpers.Json.Decode(result)
          'if there are no prices then try from a week ago
          If obj.elements.Length = 0 Then
            result = GlobalAPI.GetResponseStreamResult(String.Format(GetInstrumentPriceAddress, APIInstrument.instrument, StartDate.AddDays(-7).ToString("yyyy-MM-dd"), PriceDate.Value.ToString("yyyy-MM-dd")), HttpWebRequestType.GET)
            obj = System.Web.Helpers.Json.Decode(result)

            'if there are still no prices then try from a year ago (this should only happen in test)
            If obj.elements.Length = 0 Then
              result = GlobalAPI.GetResponseStreamResult(String.Format(GetInstrumentPriceAddress, APIInstrument.instrument, StartDate.AddYears(-1).ToString("yyyy-MM-dd"), PriceDate.Value.ToString("yyyy-MM-dd")), HttpWebRequestType.GET)
              obj = System.Web.Helpers.Json.Decode(result)
            End If
          End If

          If String.IsNullOrEmpty(result) Or obj.elements.Length = 0 Then Continue For
          Decimal.TryParse(obj.elements(obj.elements.Length - 1).buy_price.number, APIInstrument.buy_price)
          Decimal.TryParse(obj.elements(obj.elements.Length - 1).sell_price.number, APIInstrument.sell_price)

        End If
      Next

      Return list

    End Function

    Public Class Get_InstrumentList
      Inherits List(Of Get_Instrument)

      Public Property LastFetched As Date

      Public Sub New(list As List(Of Get_Instrument), LastFetched As Date)

        Me.AddRange(list)
        Me.LastFetched = LastFetched

      End Sub

    End Class

    Public Class Get_Instrument

      Public Property name As String
      Public Property id As String
      Public Property instrument As String
      Public Property text As String
      Public Property buy_price As Decimal
      Public Property sell_price As Decimal

    End Class

  End Class

End Namespace