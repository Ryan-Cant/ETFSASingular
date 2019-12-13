Imports System.Net
Imports System.Web.Http

Public Class FAQController
  Inherits APIControllerBase(Of ETLib.Maintenance.FAQ, ETLib.Maintenance.FAQList, Api.Models.FAQ)
  ''' <summary>
  ''' Returns all Frequently asked questions
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetFAQList() As List(Of Api.Models.FAQ)

    Return GetList(ETLib.Maintenance.FAQList.GetFAQList())

  End Function

End Class
