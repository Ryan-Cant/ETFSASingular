
Public Class ChangePassword
  Inherits APIModelBase

  ''' <summary>
  ''' Current User Password.
  ''' Must match current user password
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property OldPassword As String

  ''' <summary>
  ''' New user Password.
  ''' Must be different from Current password.
  ''' </summary>
  ''' <value></value>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Property NewPassword As String

End Class