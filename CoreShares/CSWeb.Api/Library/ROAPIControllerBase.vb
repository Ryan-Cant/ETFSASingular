'Imports System.Net
'Imports System.Web.Http

'' NB: This is an API controller base class for normal (non-read-only) singular business objects (inherit Singular.SingularBusinessBase) that must be read-only from a front-end API perspective
'' i.e. a maintenance object that can be updated from some back-end "maintenance" system but should not be editable by front end users

'Public MustInherit Class ROAPIControllerBase(Of O As {New, Singular.SingularBusinessBase(Of O)}, L As Singular.SingularBusinessListBase(Of L, O), M As {New, Api.Models.APIModelBase})
'  Inherits ApiController

'  Protected Friend Overridable Property Name As String = GetType(O).Name

'  ' !!!!! NB: Any changes made to this Function should possibly be made in APIReadOnlyControllerBase as well. Please bare this in mind !!!!!
'  ' GET api/ObjectList

'  'Protected Function GetList() As List(Of M)

'  '  Dim ObjectList As L = GetListFromBusinessObject()
'  '  Return GetList(ObjectList)

'  'End Function

'  Protected Function GetList(ObjectList As L) As List(Of M)

'    Try

'      ' Dim ObjectList As L = GetListFromBusinessObject()

'      Dim ModelList As New List(Of M)
'      Dim Model As New M

'      For Each Obj As O In ObjectList

'        Model = New M

'        BuildModel(Model, Obj)
'        ModelList.Add(Model)

'      Next

'      Return ModelList
'    Catch DataPortalEx As Csla.DataPortalException
'      Dim InnerEx = DataPortalEx.InnerException
'      If InnerEx.InnerException IsNot Nothing AndAlso InnerEx.InnerException.GetType() = GetType(System.Data.SqlClient.SqlException) Then
'        Throw New HttpException(500, "A database error occured.")
'      Else
'        Throw DataPortalEx
'      End If
'    Catch ex As Exception
'      Throw ex
'    End Try


'  End Function

'  ' !!!!! NB: Any changes made to this Function should possibly be made in APIReadOnlyControllerBase as well. Please bare this in mind !!!!!
'  Protected Friend Sub BuildModel(ByRef Model As M, ByVal BusinessObject As O)

'    SetModelCustomMappedProperties(Model, BusinessObject)
'    APIHelpers.BuildModelFromObject(Model, BusinessObject)

'  End Sub

'  Protected Overridable Sub SetModelCustomMappedProperties(ByRef Model As M, ByVal BusinessObject As O)

'  End Sub

'  'Protected Overridable Function GetItemFromBusinessObject(ByRef guid As Guid) As L

'  '  Throw New HttpException(501, "API Controller not implemented properly. Please contact Singular Systems.")

'  'End Function

'  'Protected Overridable Function GetItemFromBusinessObjectByID(ByRef ID As Integer) As L

'  'End Function

'  'Protected Overridable Function GetListFromBusinessObject() As L

'  'End Function


'  'Protected Overridable Function GetItemFromObjectList(ByRef List As L, ByVal guid As Guid) As O

'  '  Throw New HttpException(501, "API Controller not implemented properly. Please contact Singular Systems.")

'  'End Function

'End Class
