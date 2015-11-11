Public Class APIHelpers

  Public Shared Sub BuildErrorLists(ByRef APIErrorList As List(Of APIValidationMessage), ByVal BusinessObject As Singular.ISingularBusinessBase)

    For Each br As Singular.ObjectErrors.BusinessObjectRuleNode In (New Singular.ObjectErrors.BusinessObjectRuleList(BusinessObject))
      Dim ae = New APIValidationMessage()
      ae.Detail = br.Description
      ae.PrimaryProperty = br.BusinessRule.Property

      APIErrorList.Add(ae)
    Next

  End Sub

  'Public Shared Sub BuildModelList(ByRef 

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

  Public Shared Sub AddCustomResponseHeaders(ByRef Response As System.Web.HttpResponse)

    Response.AddHeader("Access-Control-Allow-Origin", "*")
    Response.AddHeader("Access-Control-Allow-Methods", "POST, GET, OPTIONS")

  End Sub

End Class
