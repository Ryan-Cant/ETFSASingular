Imports System.Net
Imports System.Web.Http

Public MustInherit Class ROAPIControllerBase(Of O As {New, Singular.SingularBusinessBase(Of O)}, L As Singular.SingularBusinessListBase(Of L, O), M As {New, Api.Models.APIModelBase})
  Inherits APIControllerBaseBase(Of O, L, M)

  'Protected MustOverride Overrides Function GetItemFromBusinessObjectByID(ByRef ID As Integer) As L

End Class
