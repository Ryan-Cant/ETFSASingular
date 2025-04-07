Public Class StringHelper
  Public Shared Function CompareIgnoreCaseAndSpaces(String1 As String, String2 As String) As Boolean

    Return String1.ToLower.Replace(" ", "") = String2.ToLower.Replace(" ", "")

  End Function

  Public Shared Function NormalizeSpaces(input As String) As String
    If String.IsNullOrWhiteSpace(input) Then
      Return String.Empty
    Else
      Return System.Text.RegularExpressions.Regex.Replace(input.Trim(), "\s+", " ")
    End If
  End Function
End Class
