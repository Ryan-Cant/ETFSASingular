Public Class UpdatePassword
  Inherits APIModelBase

  ''' <summary>
  ''' The Query String that is included in the URL supplied in the Forgot Password Email.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property QueryString As String
  ''' <summary>
  ''' The user's new password.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property NewPassword As String

End Class
