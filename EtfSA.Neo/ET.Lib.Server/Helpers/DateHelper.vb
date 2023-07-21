Public Class DateHelper

  Public Shared Function GetTaxYear(ofDate As Date)

    If ofDate.Month >= 3 Then
      Return ofDate.Year + 1
    End If

    Return ofDate.Year

  End Function

End Class