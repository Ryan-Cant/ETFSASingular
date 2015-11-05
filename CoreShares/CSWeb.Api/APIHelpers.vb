Public Class APIHelpers

  Public Shared Sub BuildErrorLists(ByRef RegErrorList As List(Of RegisterError), ByVal BusinessObject As Singular.ISingularBusinessBase)

    For Each br As Singular.ObjectErrors.BusinessObjectRuleNode In (New Singular.ObjectErrors.BusinessObjectRuleList(BusinessObject))
      Dim re = New RegisterError()
      re.Rule = GetRuleCategoryFromRuleName(br.BusinessRule.RuleName)
      re.Description = br.Description
      re.RegisterProperty = br.BusinessRule.Property

      RegErrorList.Add(re)
    Next

  End Sub

  Private Shared Function GetRuleCategoryFromRuleName(RuleName As String) As String

    'Dim Parts = RuleName.Split("/")
    'If Parts.Length >= 2 Then
    '  Return String.Concat(Parts(Parts.Length - 2), "/", Parts(Parts.Length - 1))
    'Else

    'End If
    'Dim ret2 = RuleName.Substring(RuleName.IndexOf("-") + 1, -RuleName.IndexOf("-") + RuleName.LastIndexOf("/") - 1)
    Return RuleName.Substring(RuleName.LastIndexOf(".") + 1)
    'Return ret2.Replace("/", "").ToLower()

  End Function

End Class
