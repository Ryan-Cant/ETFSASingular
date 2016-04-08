Imports System.Net
Imports System.Web.Http

Public Class FAQController
  Inherits APIControllerBase(Of CSLib.Maintenance.FAQ, CSLib.Maintenance.FAQList, Api.Models.FAQ)

  Public Function GetFAQList() As List(Of Api.Models.FAQ)

    Return GetList(CSLib.Maintenance.FAQList.GetFAQList())

  End Function

End Class
