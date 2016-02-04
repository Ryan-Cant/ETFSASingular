Namespace API.GlobalAPI

  Public Class CommonModels

    Public Class c_unit
      Inherits Base.GlobalAPIModelBase

      Public Sub New(code As String)
        Me.code = code
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Unit+json"
      Public Property code As String = ""
    End Class

    Public Class c_investable_choice
      Inherits Base.GlobalAPIModelBase
      Public Sub New(instrument As String, percentage_allocation As Integer, unit_code As String)
        Me.investable_selections = New c_investable_selections(instrument, percentage_allocation, unit_code)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.investmentchoice.InvestableChoice+json"
      Public Property investable_selections As c_investable_selections

      Public Class c_investable_selections
        Inherits Base.GlobalAPIModelBase
        Public Sub New(instrument As String, percentage_allocation As Integer, unit_code As String)
          elements.Add(New c_element(instrument, percentage_allocation, unit_code))
        End Sub

        Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.UnpaginatedList+json"
        Public Property elements As New List(Of c_element)

        Public Class c_element
          Inherits Base.GlobalAPIModelBase
          Public Sub New(instrument As String, percentage_allocation As Integer, unit_code As String)
            Me.investable = New c_investable(instrument)
            Me.percentage_allocation = New c_percentage_allocation(percentage_allocation, unit_code)
          End Sub

          Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.instrument.InvestableSelection+json"
          Public Property investable As c_investable
          Public Property percentage_allocation As c_percentage_allocation

          Public Class c_investable
            Inherits Base.GlobalAPIModelBase_WithID
            Public Sub New(instrument As String)
              MyBase.New("instrument", instrument)
            End Sub
            Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
          End Class

          Public Class c_percentage_allocation
            Inherits Base.GlobalAPIModelBase
            Public Sub New(number As Integer, unit_code As String)
              Me.number = number
              Me.unit = New CommonModels.c_unit(unit_code)
            End Sub
            Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Amount+json"
            Public Property number As String
            Public Property unit As CommonModels.c_unit

          End Class

        End Class

      End Class

    End Class

    Public Class c_escalation_percentage
      Inherits Base.GlobalAPIModelBase
      Public Sub New(EscalationPercentage As Decimal, unit_code As String)
        Me.number = EscalationPercentage.ToString("0.00")
        Me.unit = New CommonModels.c_unit(unit_code)
      End Sub
      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Amount+json"
      Public Property number As String
      Public Property unit As CommonModels.c_unit

    End Class

    Public Class c_frequency
      Inherits Base.GlobalAPIModelBase_WithID
      Public Sub New(Frequency As String)
        MyBase.New("frequency", Frequency)
      End Sub
      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"
    End Class

  End Class

End Namespace