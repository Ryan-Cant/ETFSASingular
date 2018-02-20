Namespace API.GlobalAPI.Models

  Public Class Link
    Public Property media_type As String
    Public Property rel As String
    Public Property href As String
  End Class

  Public Class Period
    Public Property media_type As String
    Public Property start_date As DateTime
    Public Property end_date As DateTime
  End Class

  Public Class TaxYear
    Public Property media_type As String
    Public Property links As Link()
    Public Property id As String
    Public Property all_ids As String()
    Public Property period As Period
    Public Property name As String
    Public Property open As Boolean
  End Class

  Public Class Instruction
    Public Property media_type As String
    Public Property links As Link()
    Public Property id As String
    Public Property all_ids As String()
    Public Property text As String
  End Class

  Public Class Unit
    Public Property media_type As String
    Public Property code As String
    Public Property display_format As String
    Public Property decimal_places As Integer
  End Class

  Public Class Premium
    Public Property media_type As String
    Public Property number As Decimal
    Public Property unit As Unit
  End Class

  Public Class Contributions_Element
    Public Property media_type As String
    Public Property instruction As Instruction
    Public Property instruction_type As String
    Public Property instruction_sub_type As String
    Public Property instruction_state As String
    Public Property premium_date As String
    Public Property cash_in_date As String
    Public Property premium As Premium
  End Class

  Public Class Contributions
    Public Property media_type As String
    Public Property total As Integer
    Public Property elements As Contributions_Element()
    Public Property links As Object
  End Class

  Public Class LifetimeTotal
    Public Property media_type As String
    Public Property number As Decimal
    Public Property unit As Unit
  End Class

  Public Class YearTotal
    Public Property media_type As String
    Public Property number As Decimal
    Public Property unit As Unit
  End Class

  Public Class Element
    Public Property media_type As String
    Public Property tax_year As TaxYear
    Public Property contributions As Contributions
    Public Property lifetime_total As LifetimeTotal
    Public Property year_total As YearTotal
  End Class

  Public Class tax_free_contributions
    Public Property media_type As String
    Public Property total As Integer
    Public Property elements As Element()
    Public Property links As Object

    Public Shared Function ReadJSON(json As String) As tax_free_contributions


      Dim obj As tax_free_contributions = Nothing

      Try
        obj = System.Web.Helpers.Json.Decode(Of tax_free_contributions)(json)
      Catch ex As Exception
        Throw New Exception("Error decoding tax_free_contributions", ex)
      End Try
      Return obj

    End Function

    Public Sub GetTotals(ByRef AnnualTotal As Decimal, ByRef LifetimeTotal As Decimal, CheckDate As DateTime)
      Dim query = (From item In Me.elements
                   Select item.tax_year.period.start_date, item.tax_year.period.end_date, year_total = item.year_total.number, lifetime_total = item.lifetime_total.number
                   Where CheckDate >= start_date And CheckDate <= end_date).FirstOrDefault

      If query IsNot Nothing Then
        AnnualTotal = query.year_total
        'LifetimeTotal = query.lifetime_total
      End If
      LifetimeTotal = (From item In Me.elements
                       Select item.lifetime_total.number).Sum()

    End Sub

  End Class

End Namespace