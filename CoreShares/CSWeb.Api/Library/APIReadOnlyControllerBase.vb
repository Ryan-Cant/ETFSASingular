Imports System.Net
Imports System.Web.Http

' NB: This is an API controller base class for read-only singular business objects (inherit Singular.SingularReadOnlyBase)

Public MustInherit Class APIReadOnlyControllerBase(Of O As {New, Singular.SingularReadOnlyBase(Of O)}, L As Singular.SingularReadOnlyListBase(Of L, O), M As {New, Api.Models.APIModelBaseBase})
  Inherits ApiController

  ' !!!!! NB: Any changes made to this Function should possibly be made in APIControllerBaseBase as well. Please bare this in mind !!!!!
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

  ' !!!!! NB: Any changes made to this Function should possibly be made in APIControllerBaseBase as well. Please bare this in mind !!!!!
  Protected Friend Sub BuildModel(ByRef Model As Api.Models.APIModelBaseBase, ByVal BusinessObject As Singular.ISingularReadOnlyBase)

    SetModelCustomMappedProperties(Model, BusinessObject)
    APIHelpers.BuildReadOnlyModelFromObject(Model, BusinessObject)

  End Sub

  Protected Overridable Sub SetModelCustomMappedProperties(ByRef Model As M, ByVal BusinessObject As O)

  End Sub

  Protected MustOverride Function GetListFromBusinessObject() As L

End Class
