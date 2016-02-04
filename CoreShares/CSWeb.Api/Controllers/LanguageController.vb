Imports System.Net
Imports System.Web.Http

Public Class LanguageController
  Inherits APIControllerBase(Of CSLib.Maintenance.Language, CSLib.Maintenance.LanguageList, Api.Models.Language)

  Public Function GetLanguageList() As List(Of Api.Models.Language)

    Return GetList(CSLib.Maintenance.LanguageList.GetLanguageList())

  End Function


End Class
