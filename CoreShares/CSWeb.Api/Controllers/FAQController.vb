Imports System.Net
Imports System.Web.Http

Public Class FAQController
  Inherits APIControllerBase(Of CSLib.Maintenance.FAQ, CSLib.Maintenance.FAQList, Api.Models.FAQ)
    ''' <summary>
    ''' Returns all Frequently asked questions
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
  Public Function GetFAQList() As List(Of Api.Models.FAQ)

    Return GetList(CSLib.Maintenance.FAQList.GetFAQList())

  End Function

End Class
