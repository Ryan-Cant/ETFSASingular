Public Class _Default
  Inherits CSPageBase(Of CSEmptyViewModel)

  Public Sub New()

    Dim x = CSLib.CommonData.Lists.ThisIsMe
    'x.GetAvailableModulesMethod()

    'Debug.Print(x.Verify("8303195068085", "acronwright@singular.co.za"))
    x.Invite()

  End Sub

End Class
