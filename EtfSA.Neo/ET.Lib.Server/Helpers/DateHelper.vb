Public Class DateHelper

  Public Shared Function GetTaxYear(ofDate As Date)

    If ofDate.Month >= 3 Then
      Return ofDate.Year + 1
    Else
      Return ofDate.Year
    End If

  End Function

End Class