Imports System.Net
Imports System.Web.Http

Public MustInherit Class APIControllerBaseBase(Of O As {New, Singular.SingularBusinessBase(Of O)}, L As Singular.SingularBusinessListBase(Of L, O), M As {New, Api.Models.APIModelBaseBase})
  Inherits ApiController

  Protected Friend Overridable Property Name As String = GetType(O).Name

  ' GET api/Object
  Protected Function GetItem(ByVal guidString As String) As M

    Try

      Dim guid As Guid
      Dim ObjectList As L

      'If TypeOf ID Is String Then
      guid = guid.Parse(guidString)
      ObjectList = GetItemFromBusinessObject(guid)
      'ElseIf TypeOf ID Is Integer Then
      '  ObjectList = GetItemFromBusinessObjectByID(ID)
      'Else
      '  Throw New HttpException(400, "Invalid parameter type. Must be an Integer or a Guid.")
      'End If

      Dim Obj As O
      Dim Model As New M()

      Obj = ObjectList(0)

      BuildModel(Model, Obj)

      Return Model
    Catch ArgNullEx As ArgumentNullException
      If guidString = "" Then
        Throw New HttpException(400, "guidString argument cannot be empty.")
      Else
        Throw ArgNullEx
      End If
    Catch ArgOOREx As ArgumentOutOfRangeException
      Throw New HttpException(410, "No " & Name & " exists for GUID " & guidString & ".")
    Catch FormatEx As System.FormatException
      Throw Singular.Debug.GetBaseException(FormatEx)
    Catch DataPortalEx As Csla.DataPortalException
      Dim InnerEx = DataPortalEx.InnerException
      If InnerEx.InnerException IsNot Nothing AndAlso InnerEx.InnerException.GetType() = GetType(System.Data.SqlClient.SqlException) Then
        Throw New HttpException(500, "A database error occured.")
      Else
        Throw DataPortalEx
      End If
    Catch ex As Exception
      Throw ex
    End Try

  End Function

  ' GET api/ObjectList
  Protected Function GetList() As List(Of M)

    Try

      Dim ObjectList As L = GetListFromBusinessObject()

      Dim ModelList As New List(Of M)
      Dim Model As New M

      For Each Obj As O In ObjectList

        Model = New M

        BuildModel(Model, Obj)
        ModelList.Add(Model)

      Next

      Return ModelList
    Catch DataPortalEx As Csla.DataPortalException
      Dim InnerEx = DataPortalEx.InnerException
      If InnerEx.InnerException IsNot Nothing AndAlso InnerEx.InnerException.GetType() = GetType(System.Data.SqlClient.SqlException) Then
        Throw New HttpException(500, "A database error occured.")
      Else
        Throw DataPortalEx
      End If
    Catch ex As Exception
      Throw ex
    End Try


  End Function

  ' POST api/Object
  Protected Function Post(ByVal Model As M) As APIResponse

    Try

      Dim Obj As New O

      BuildObject(Obj, Model)
      If Obj.Guid = Guid.Empty Then
        Dim GUID As Guid
        GUID = GUID.NewGuid()
        Obj.Guid = GUID
      End If

      Dim Response As New APIResponse()

      With Obj.TrySave(GetType(L))
        Response.GUID = Obj.Guid
        Response.ObjectType = Obj.GetType.Name
        Response.Success = .Success
        If Not .Success Then

          Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
          APIHelpers.BuildErrorLists(ApiErrorList, Obj)

          Response.APIValidationMessageList = ApiErrorList
        End If
      End With

      Return Response

    Catch DataPortalEx As Csla.DataPortalException
      Dim InnerEx = DataPortalEx.InnerException
      If InnerEx.InnerException IsNot Nothing AndAlso InnerEx.InnerException.GetType() = GetType(System.Data.SqlClient.SqlException) Then
        Throw New HttpException(500, "A database error occured.")
      Else
        Throw DataPortalEx
      End If
    Catch ex As Exception
      Throw ex
    End Try

  End Function

  ' PUT api/Object
  Protected Function Put(ByVal guidString As String, ByVal Model As M) As APIResponse

    Try

      Dim guid As Guid = guid.Parse(guidString)
      Dim ObjectList As L = GetItemFromBusinessObject(guid)
      Dim Obj As O

      Obj = ObjectList(0)

      BuildObject(Obj, Model)

      Dim Response As New APIResponse()

      Dim Save As Singular.SaveHelper = Obj.TrySave(GetType(L))
      With Save
        Response.GUID = Obj.Guid
        Response.ObjectType = Obj.GetType.Name
        Response.Success = .Success
        If Not .Success Then

          If .Error IsNot Nothing Then
            Throw .Error
          End If

          Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)
          APIHelpers.BuildErrorLists(ApiErrorList, Obj)

          Response.APIValidationMessageList = ApiErrorList
        End If
      End With

      Return Response

    Catch ArgNullEx As ArgumentNullException
      If guidString = "" Then
        Throw New HttpException(400, "guidString argument cannot be empty.")
      Else
        Throw ArgNullEx
      End If
    Catch ArgumentOutOfRangeEx As ArgumentOutOfRangeException
      Throw New HttpException(410, "No " & Name & " exists for GUID " & guidString & ".")
    Catch FormatEx As System.FormatException
      Throw Singular.Debug.GetBaseException(FormatEx)
    Catch DataPortalEx As Csla.DataPortalException
      Dim InnerEx = DataPortalEx.InnerException
      If InnerEx.InnerException IsNot Nothing AndAlso InnerEx.InnerException.GetType() = GetType(System.Data.SqlClient.SqlException) Then
        Throw New HttpException(500, "A database error occured.")
      Else
        Throw DataPortalEx
      End If
      'Catch HttpEx As HttpException
      '  Throw HttpEx
    Catch ex As Exception
      Throw ex
    End Try

  End Function

  ' DELETE api/Object
  Protected Sub Delete(ByVal guidString As String)

    'Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
    'APIHelpers.AddCustomResponseHeaders(HttpResponse)

    Try

      Dim guid As Guid = guid.Parse(guidString)
      Dim ObjectList As L = GetListFromBusinessObject()
      Dim Obj As O = GetItemFromObjectList(ObjectList, guid)

      With Obj.CanDelete()
        If .CanDeleteResult <> Singular.CanDeleteArgs.CanDeleteResultType.CanDelete Then
          Throw New HttpException(400, "Cannot delete " & Name & ": " & .CanDeleteResult.ToString & ": " & .Detail & ".")
        Else
          ObjectList.Remove(Obj)
          With ObjectList.TrySave()
            If Not .Success Then
              Throw New HttpException(400, "Cannot delete " & Name & ": " & .Error.ToString & ".")
            End If
          End With
        End If
      End With

    Catch ArgNullEx As ArgumentNullException
      If guidString = "" Then
        Throw New HttpException(400, "guidString argument cannot be empty.")
      Else
        Throw ArgNullEx
      End If
    Catch ArgumentOutOfRangeEx As ArgumentOutOfRangeException
      Throw New HttpException(410, "No " & Name & " exists for GUID " & guidString & ".")
    Catch FormatEx As System.FormatException
      Throw Singular.Debug.GetBaseException(FormatEx)
    Catch DataPortalEx As Csla.DataPortalException
      Dim InnerEx = DataPortalEx.InnerException
      If InnerEx.InnerException IsNot Nothing AndAlso InnerEx.InnerException.GetType() = GetType(System.Data.SqlClient.SqlException) Then
        Throw New HttpException(500, "A database error occured.")
      Else
        Throw DataPortalEx
      End If
    Catch ex As Exception
      Throw ex
    End Try

  End Sub

  Private Sub BuildObject(ByRef BusinessObject As Singular.ISingularBusinessBase, ByVal Model As Api.Models.APIModelBaseBase)

    SetObjectCustomMappedProperties(BusinessObject, Model)
    APIHelpers.BuildObjectFromModel(BusinessObject, Model)

  End Sub

  Protected Friend Sub BuildModel(ByRef Model As Api.Models.APIModelBaseBase, ByVal BusinessObject As Singular.ISingularBusinessBase)

    SetModelCustomMappedProperties(Model, BusinessObject)
    APIHelpers.BuildModelFromObject(Model, BusinessObject)

  End Sub

  Protected Overridable Sub SetObjectCustomMappedProperties(ByRef BusinessObject As O, ByVal Model As M)

  End Sub

  Protected Overridable Sub SetModelCustomMappedProperties(ByRef Model As M, ByVal BusinessObject As O)

  End Sub

  Protected Overridable Function GetItemFromBusinessObject(ByRef guid As Guid) As L

  End Function

  'Protected Overridable Function GetItemFromBusinessObjectByID(ByRef ID As Integer) As L

  'End Function

  Protected MustOverride Function GetListFromBusinessObject() As L

  Protected Overridable Function GetItemFromObjectList(ByRef List As L, ByVal guid As Guid) As O

  End Function

End Class
