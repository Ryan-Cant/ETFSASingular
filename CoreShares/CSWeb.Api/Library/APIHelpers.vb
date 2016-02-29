Public Class APIHelpers

  Public Shared Sub BuildErrorLists(ByRef APIErrorList As List(Of APIValidationMessage), ByVal BusinessObject As Singular.ISingularBusinessBase)

    For Each br As Singular.ObjectErrors.BusinessObjectRuleNode In (New Singular.ObjectErrors.BusinessObjectRuleList(BusinessObject))
      Dim ae = New APIValidationMessage()
      ae.Detail = br.Description
      ae.PrimaryProperty = br.BusinessRule.Property

      APIErrorList.Add(ae)

    Next

    For Each ChildList As System.Reflection.PropertyInfo In BusinessObject.GetType().GetProperties().Where(Function(p) Singular.CSLALib.InheritsFromBusinessListBase(p.PropertyType))
      For Each Child As Singular.ISingularBusinessBase In CType(ChildList.GetValue(BusinessObject), Singular.ISingularBusinessListBase)
        BuildErrorLists(APIErrorList, Child)
      Next
    Next


  End Sub

  Public Shared Sub BuildObjectFromModel(ByRef BusinessObject As Singular.ISingularBusinessBase, ByVal Model As Api.Models.APIModelBase)

    For Each ModelProperty As System.Reflection.PropertyInfo In Model.GetType().GetProperties()

      Dim GuidProperty As System.Reflection.PropertyInfo = Model.GetType().GetProperty("Guid")


      Dim ObjectProperty As System.Reflection.PropertyInfo = BusinessObject.GetType().GetProperty(ModelProperty.Name)

      ' Comment:  We do not want need to get the guid from the model if we are not creating a new object.
      '           If we are craeting a new object, we only want to use the model's guid if one has been supplied, otherwise the SingularBusinessBase will generate a guid for us. 
      '           This allows the users of the API to decide whether they want to generate the guid themselves or they want us to generate the guid for them (they must simply not supply a guid).
      'If Model.
      If ObjectProperty IsNot Nothing AndAlso ObjectProperty.CanWrite AndAlso (Not ObjectProperty.PropertyType = GetType(Guid) OrElse (BusinessObject.IsNew AndAlso GuidProperty IsNot Nothing AndAlso Not GuidProperty.GetValue(Model) = Guid.Empty)) Then
        ObjectProperty.SetValue(BusinessObject, ModelProperty.GetValue(Model))
      End If

    Next

  End Sub


  Public Shared Sub BuildModelFromObject(ByRef Model As Api.Models.APIModelBase, ByVal BusinessObject As Object)

    For Each ModelProperty As System.Reflection.PropertyInfo In Model.GetType().GetProperties()

      Dim GuidProperty As System.Reflection.PropertyInfo = Model.GetType().GetProperty("Guid")

      Dim ObjectProperty As System.Reflection.PropertyInfo = BusinessObject.GetType().GetProperty(ModelProperty.Name)

      If ObjectProperty IsNot Nothing AndAlso Not ObjectProperty.PropertyType.IsClass Then
        ModelProperty.SetValue(Model, ObjectProperty.GetValue(BusinessObject))
      End If

    Next

  End Sub

  Public Shared Sub BuildReadOnlyModelFromObject(ByRef Model As Api.Models.APIModelBase, ByVal BusinessObject As Singular.ISingularReadOnlyBase)

    For Each ModelProperty As System.Reflection.PropertyInfo In Model.GetType().GetProperties()

      Dim ObjectProperty As System.Reflection.PropertyInfo = BusinessObject.GetType().GetProperty(ModelProperty.Name)

      If ObjectProperty IsNot Nothing Then
        ModelProperty.SetValue(Model, ObjectProperty.GetValue(BusinessObject))
      End If

    Next

  End Sub

  Private Shared Function GetRuleCategoryFromRuleName(RuleName As String) As String

    Return RuleName.Substring(RuleName.LastIndexOf(".") + 1)

  End Function


  'Public Shared Function BuildCustomAPIErrorList(ErrorMessages As String(), PropertyName As String) As List(Of APIValidationMessage)

  '  Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)

  '  For Each ErrorMessage In ErrorMessages
  '    Dim ae = New APIValidationMessage()
  '    ae.Detail = ErrorMessage
  '    ae.PrimaryProperty = PropertyName
  '    ApiErrorList.Add(ae)
  '  Next

  '  Return ApiErrorList

  'End Function


  'Public Shared Sub AddCustomResponseHeaders(ByRef Response As System.Web.HttpResponse)

  '  Response.AddHeader("Access-Control-Allow-Origin", "*")
  '  Response.AddHeader("Access-Control-Allow-Methods", "POST, GET, OPTIONS")

  'End Sub

End Class
