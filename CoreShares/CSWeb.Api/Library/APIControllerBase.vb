Imports System.Net
Imports System.Web.Http

' NB: This is an API controller base class for normal (non-read-only) singular business objects (inherit Singular.SingularBusinessBase)
' that require full or partial CRUD functionality (not just Read functionality)

Public MustInherit Class APIControllerBase(Of O As {New, Singular.SingularBusinessBase(Of O)}, L As {New, Singular.SingularBusinessListBase(Of L, O)}, M As {New, Api.Models.APIModelBase})
  'Inherits ROAPIControllerBase(Of O, L, M)
  Inherits ApiController

  ' GET api/Object
  Protected Function GetItem(Obj As O) As M

    Try

      'Dim guid As Guid

      'guid = guid.Parse(guidString)

      'Dim Obj As O
      Dim Model As New M()

      'Obj = GetItemFromBusinessObject(Guid)
      If Obj Is Nothing Then
        Throw New HttpException(410, Name & " not found.")
      End If

      BuildModel(Model, Obj)

      Return Model
    Catch ArgNullEx As ArgumentNullException
      'If guidString = "" Then
      '  Throw New HttpException(400, "guidString argument cannot be empty.")
      'Else
      Throw ArgNullEx
      'End If
      'Catch ArgOOREx As ArgumentOutOfRangeException
      '  Throw New HttpException(410, "No " & Name & " exists for GUID " & guidString & ".")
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

  ' POST api/Object
  Protected Function Post(ByVal Model As M) As APIResponse

    Try

      Dim Obj As New O


      BuildObject(Obj, Model)
      'If Obj.Guid = Guid.Empty Then
      '  Dim GUID As Guid
      '  GUID = GUID.NewGuid()
      '  Obj.Guid = GUID
      'End If

      Dim Response As New APIResponse()
      Response.GUID = Obj.Guid
      Response.ObjectType = Obj.GetType.Name

      With Obj.TrySave(GetType(L))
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


  '' PUT api/Object
  'Protected Function Put(ByVal guidString As String, ByVal Model As M) As APIResponse
  '  Try

  '    Dim guid As Guid = guid.Parse(guidString)
  '    'Dim ObjectList As L = GetItemFromBusinessObject(guid)
  '    Dim Obj As O = GetItemFromBusinessObject(guid)

  '    'Obj = ObjectList(0)
  '    If Obj Is Nothing Then
  '      Throw New HttpException(410, Name & " not found.")
  '    End If

  '    Return Put(Obj, Model)

  '  Catch ArgNullEx As ArgumentNullException
  '    If guidString = "" Then
  '      Throw New HttpException(400, "guidString argument cannot be empty.")
  '    Else
  '      Throw ArgNullEx
  '    End If
  '  Catch ArgumentOutOfRangeEx As ArgumentOutOfRangeException
  '    Throw New HttpException(410, "No " & Name & " exists for GUID " & guidString & ".")
  '  Catch FormatEx As System.FormatException
  '    Throw Singular.Debug.GetBaseException(FormatEx)
  '  End Try


  'End Function

  ' PUT api/Object

  Protected Function Put(ByRef Obj As O, ByVal Model As M) As APIResponse

    Try

      'Dim guid As Guid = guid.Parse(guidString)
      'Dim ObjectList As L = GetItemFromBusinessObject(guid)
      'Dim Obj As O

      'Obj = ObjectList(0)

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

    Catch DataPortalEx As Csla.DataPortalException
      Dim InnerEx = DataPortalEx.InnerException
      If InnerEx.InnerException IsNot Nothing AndAlso InnerEx.InnerException.GetType() = GetType(System.Data.SqlClient.SqlException) Then
        Throw New HttpException(500, "A database error occured: (" + Singular.Debug.RecurseExceptionMessage(InnerEx) + ")")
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
  Protected Sub Delete(Obj As O)

    'Dim HttpResponse As System.Web.HttpResponse = HttpContext.Current.Response
    'APIHelpers.AddCustomResponseHeaders(HttpResponse)

    Try

      'Dim guid As Guid = guid.Parse(guidString)
      Dim ObjectList As New L ' = GetListFromBusinessObject()
      ObjectList.Add(Obj)

      ' This Might not work!!!
      Obj.MarkOld()

      'Dim Obj As O = GetItemFromObjectList(ObjectList, Guid)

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
      'If guidString = "" Then
      '  Throw New HttpException(400, "guidString argument cannot be empty.")
      'Else
      Throw ArgNullEx
      'End If
      'Catch ArgumentOutOfRangeEx As ArgumentOutOfRangeException
      '  Throw New HttpException(410, "No " & Name & " exists for GUID " & guidString & ".")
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


  Protected Friend Overridable Property Name As String = GetType(O).Name

  ' !!!!! NB: Any changes made to this Function should possibly be made in APIReadOnlyControllerBase as well. Please bare this in mind !!!!!
  ' GET api/ObjectList

  'Protected Function GetList() As List(Of M)

  '  Dim ObjectList As L = GetListFromBusinessObject()
  '  Return GetList(ObjectList)

  'End Function

  Protected Function GetList(ObjectList As L) As List(Of M)

    Try

      ' Dim ObjectList As L = GetListFromBusinessObject()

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

  ' !!!!! NB: Any changes made to this Function should possibly be made in APIReadOnlyControllerBase as well. Please bare this in mind !!!!!
  Protected Friend Sub BuildModel(ByRef Model As M, ByVal BusinessObject As O)

    SetModelCustomMappedProperties(Model, BusinessObject)
    APIHelpers.BuildModelFromObject(Model, BusinessObject)

  End Sub

  Protected Overridable Sub SetModelCustomMappedProperties(ByRef Model As M, ByVal BusinessObject As O)

  End Sub




  Private Sub BuildObject(ByRef BusinessObject As O, ByVal Model As M)

    SetObjectCustomMappedProperties(BusinessObject, Model)
    APIHelpers.BuildObjectFromModel(BusinessObject, Model)

  End Sub

  Protected Overridable Sub SetObjectCustomMappedProperties(ByRef BusinessObject As O, ByVal Model As M)

  End Sub

  'Protected MustOverride Function GetItemFromBusinessObject(ByRef guid As Guid) As O

  'Protected MustOverride Function GetItemFromObjectList(ByRef List As L, ByVal guid As Guid) As O

End Class
