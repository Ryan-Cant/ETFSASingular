Imports System.Net
Imports System.Web.Http

Public MustInherit Class APIGuidControllerBase(Of O As {New, Singular.SingularBusinessBase(Of O)}, L As Singular.SingularBusinessListBase(Of L, O), M As {New, Api.Models.APIModelBase})
  Inherits APIControllerBase(Of O, L, M)



End Class
