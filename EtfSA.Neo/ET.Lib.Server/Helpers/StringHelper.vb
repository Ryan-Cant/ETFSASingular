Public Class StringHelper
  Public Shared Function CompareIgnoreCaseAndSpaces(String1 As String, String2 As String) As Boolean

    Return String1.ToLower.Replace(" ", "") = String2.ToLower.Replace(" ", "")

  End Function
End Class
