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

      If ObjectProperty IsNot Nothing Then

        Dim t As Type = ObjectProperty.PropertyType

        If IsCollection(t) Then

          ' TODO: Chase - Look into implimenting this functionality (Currently this is handled manually on our existing child lists.)

          ' ''	 IS an ICollection<>
          'Dim list As Object = Activator.CreateInstance(ModelProperty.PropertyType)

          ' ''For each collection in this collection - set the properties
          'For Each collectionItem As Object In ObjectProperty.GetValue(BusinessObject)
          '  'Dim newItem As Object = Activator.CreateInstance(ModelProperty.PropertyType.BaseType.GenericTypeArguments(0))
          '  Dim newItem As Object = Activator.CreateInstance(ModelProperty.PropertyType)
          '  SetNewItemProperties(newItem, collectionItem)
          '  list.Add(newItem)
          '  'For each child property - see if it contains a collection (via recursion)
          '  BuildModelFromObject(newItem, collectionItem)
          'Next

          'ModelProperty.SetValue(Model, list)

        Else
          ''	 is NOT an ICollection<>
          ModelProperty.SetValue(Model, ObjectProperty.GetValue(BusinessObject))
        End If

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

  Private Shared Function IsCollection(t As Type) As Boolean

    Dim tColl As Type = GetType(ICollection(Of ))  'System.Collections.Generic.ICollection

    If t.IsGenericType AndAlso tColl.IsAssignableFrom(t.GetGenericTypeDefinition()) OrElse t.GetInterfaces().Any(Function(c) c.IsGenericType AndAlso c.GetGenericTypeDefinition() = tColl) Then
      Return True
    Else
      Return False
    End If

  End Function

  ''' <summary>
  ''' Takes newly instantiated newItem - and sets the properties of this newItem from the collectionItem
  ''' The collectionItem will come from either a ObjectProperty or a ModelProperty, depending on the flow (whether it is a GET or a POST/PUT)
  ''' Common code between ModelToBusinessObject and BusinessObjectToModel
  ''' </summary>
  ''' <remarks></remarks>
  Private Shared Sub SetNewItemProperties(newItem As Object, collectionItem As Object)

    For Each ChildProperty As System.Reflection.PropertyInfo In newItem.GetType().GetProperties()

      Dim pi As Reflection.PropertyInfo = Singular.Reflection.GetProperty(collectionItem.GetType(), ChildProperty.Name)

      If pi IsNot Nothing Then
        ChildProperty.SetValue(newItem, pi.GetValue(collectionItem))
      End If

    Next

  End Sub

  Public Shared Function VerifyOTP(OTP As String) As APIResponse
    OTP = Trim(OTP)
    Dim Investor = CSLib.Investors.Investor.GetInvestor(CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)
    Dim result = CSLib.Integration.InvestorIntegration.VerifyOTP(Investor, Uri.EscapeDataString(OTP))

    Dim Response As New APIResponse()
    Response.ObjectType = "VerifyOTP"

    If result = "Success" Then
      Response.Success = True
    Else
      Response.Success = False

      Dim ae = New APIValidationMessage()
      ae.Detail = result
      ae.PrimaryProperty = "OTP"
      Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
      ApiErrorList.Add(ae)
      Response.APIValidationMessageList = ApiErrorList
    End If

    Return Response

  End Function


End Class
