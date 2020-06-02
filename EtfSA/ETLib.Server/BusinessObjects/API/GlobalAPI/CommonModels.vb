Namespace API.GlobalAPI

  Public Class CommonModels

    Public Enum InvestableTypes
      Instrument = 1
      ModelPortfolio = 2
    End Enum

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

      Public Sub New(InstrumentAmounts As Dictionary(Of String, Tuple(Of Decimal, Integer, String)), unit_code As String)
        Me.investable_selections = New c_investable_selections(InstrumentAmounts, unit_code)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.investmentchoice.InvestableChoice+json"
      Public Property investable_selections As c_investable_selections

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

    Public Class c_bank_account
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New(id As String)
        MyBase.New(id)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

    End Class

    Public Class c_investable_selections
      Inherits Base.GlobalAPIModelBase

      Public Sub New(InstrumentAmounts As Dictionary(Of String, Tuple(Of Decimal, Integer, String)), unit_code As String)

        For Each obj In InstrumentAmounts
          elements.Add(New c_element(obj.Key, Math.Abs(obj.Value.Item1), unit_code, obj.Value.Item2, obj.Value.Item3))
        Next

      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.UnpaginatedList+json"
      Public Property elements As New List(Of c_element)

    End Class

    Public Class c_element
      Inherits Base.GlobalAPIModelBase

      Public Sub New(instrument As String, percentage_allocation As Decimal, unit_code As String, InvestableTypeID As Integer, InstrumentName As String)
        Dim SelectedInstrumentColumn As String = IIf(InvestableTypeID = InvestableTypes.Instrument, instrument, InstrumentName)
        Me.investable = New c_investable(SelectedInstrumentColumn, CommonData.Lists.InvestableTypeList.GetItem(InvestableTypeID).InvestableType.ToLower)
        Me.percentage_allocation = New c_percentage_allocation(percentage_allocation.ToString("0.00"), unit_code)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.instrument.InvestableSelection+json"
      Public Property investable As c_investable
      Public Property percentage_allocation As c_percentage_allocation

    End Class

    Public Class c_investable
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New(instrument As String, Node As String)
        MyBase.New(Node, instrument)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

    End Class

    Public Class c_percentage_allocation
      Inherits Base.GlobalAPIModelBase

      Public Sub New(number As String, unit_code As String)
        Me.number = number
        Me.unit = New CommonModels.c_unit(unit_code)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Amount+json"
      Public Property number As String
      Public Property unit As CommonModels.c_unit

    End Class

    Public Class c_instruction_owner
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New(contract As String)
        MyBase.New("contract", contract)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

    End Class

    Public Class c_generic_with_id
      Inherits Base.GlobalAPIModelBase_WithID

      Public Sub New(id As String)
        MyBase.New(id)
      End Sub

      Public Sub New(NaturalURNKey As String, id As String)
        MyBase.New(NaturalURNKey, id)
      End Sub

      Public Overrides Property media_type As String = "application/vnd.net.lautus.gls.common.Reference+json"

    End Class

  End Class

End Namespace