Imports System.Net
Imports System.Web.Http

Public MustInherit Class APIControllerBase(Of O As {New, Singular.SingularBusinessBase(Of O)}, L As Singular.SingularBusinessListBase(Of L, O), M As {New, Api.Models.APIModelBase})
  Inherits APIControllerBaseBase(Of O, L, M)

  Protected MustOverride Overrides Function GetItemFromBusinessObject(ByRef guid As Guid) As L

  Protected MustOverride Overrides Function GetItemFromObjectList(ByRef List As L, ByVal guid As Guid) As O

End Class
