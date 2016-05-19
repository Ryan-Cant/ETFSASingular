Namespace API.GlobalAPI.JSON.LumpSumContribution

  Public Class Link
    Public Sub New()

    End Sub
    Public Property media_type As String
    Public Property rel As String
    Public Property href As String
  End Class

  Public Class InstructionOwner
    Public Sub New()

    End Sub
    Public Property media_type As String
    Public Property links As New List(Of Link)
    Public Property id As String
    Public Property all_ids As String()
    Public Property text As String
  End Class

  Public Class Unit
    Public Sub New()

    End Sub
    Public Property media_type As String
    Public Property code As String
    Public Property display_format As String
    Public Property decimal_places As Integer
  End Class

  Public Class LumpSumAmount
    Public Sub New()

    End Sub
    Public Property media_type As String
    Public Property number As Decimal
    Public Property unit As Unit
  End Class

  Public Class Investable
    Public Sub New()

    End Sub
    Public Property media_type As String
    Public Property links As New List(Of Link)
    Public Property id As String
    Public Property all_ids As String()
    Public Property text As String
  End Class

  Public Class PercentageAllocation
    Public Sub New()

    End Sub
    Public Property media_type As String
    Public Property number As Decimal
    Public Property unit As Unit
  End Class

  Public Class Element
    Public Sub New()

    End Sub
    Public Property media_type As String
    Public Property investable As Investable
    Public Property percentage_allocation As PercentageAllocation
  End Class

  Public Class InvestableSelections
    Public Sub New()

    End Sub
    Public Property media_type As String
    Public Property total As Integer
    Public Property elements As New List(Of Element)
    Public Property links As New List(Of Link)
  End Class

  Public Class InvestableChoice
    Public Sub New()

    End Sub
    Public Property media_type As String
    Public Property investable_selections As InvestableSelections
    Public Property locked As Boolean
  End Class

  Public Class MethodOfPayment
    Public Sub New()

    End Sub
    Public Property media_type As String
    Public Property links As New List(Of Link)
    Public Property id As String
    Public Property all_ids As String() = {}
    Public Property text As String
  End Class

  Public Class ContributionType
    Public Sub New()

    End Sub
    Public Property media_type As String
    Public Property links As New List(Of Link)
    Public Property id As String
    Public Property all_ids As String() = {}
    Public Property text As String
  End Class

  Public Class BankAccount
    Public Sub New()

    End Sub
    Public Property media_type As String
    Public Property links As New List(Of Link)
    Public Property id As String
    Public Property all_ids As String() = {}
    Public Property text As String
  End Class

  Public Class Trade
    Public Sub New()

    End Sub
    Public Property media_type As String
    Public Property links As New List(Of Link)
    Public Property id As String
    Public Property all_ids As String() = {}
    Public Property instruction_owner As InstructionOwner
    Public Property number As Decimal
    Public Property started As Boolean
    Public Property instruction_type As String
    Public Property creation_timestamp As DateTime
    Public Property done As Boolean
    Public Property instruction_state As String
    Public Property lump_sum_amount As LumpSumAmount
    Public Property contribution_date As Date?
    Public Property deposit_date As Date?
    Public Property investable_choice As InvestableChoice
    Public Property method_of_payment As MethodOfPayment
    Public Property contribution_type As ContributionType
    Public Property bank_account As BankAccount
    Public Property phase_in As Object
    Public Property phase_in_percentage As Object

  End Class

End Namespace
