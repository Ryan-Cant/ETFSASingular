Namespace API.GlobalAPI.Models.ModelPortfolio
  Public Class ModelPortfolioInstrumentSelection
    Public Class InvestmentChoiceDateResponse
      Public Property media_type As String
      Public Property all_ids As List(Of String)
      Public Property id As String
      Public Property links As List(Of Link)
      Public Property ref_id As String
      Public Property instrument_selections As InstrumentSelections
      Public Property locked As Boolean
      Public Property effective_date As DateTime
    End Class

    Public Class InstrumentSelections
      Public Property media_type As String
      Public Property elements As List(Of InstrumentSelection)
      Public Property links As Object
      Public Property total As Integer
    End Class

    Public Class InstrumentSelection
      Public Property media_type As String
      Public Property all_ids As List(Of String)
      Public Property id As String
      Public Property links As List(Of Link)
      Public Property ref_id As String
      Public Property instrument As Instrument
      Public Property percentage_allocation As PercentageAllocation
    End Class

    Public Class PercentageAllocation
      Public Property media_type As String
      Public Property number As String
      Public Property unit As Unit
    End Class

  End Class

End Namespace