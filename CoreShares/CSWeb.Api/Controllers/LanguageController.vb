Imports System.Net
Imports System.Web.Http

Public Class LanguageController
  Inherits APIControllerBaseBase(Of CSLib.Maintenance.Language, CSLib.Maintenance.LanguageList, Api.Models.Language)

  Public Function GetLanguageList() As List(Of Api.Models.Language)

    Return GetList()

  End Function

  Protected Overrides Function GetListFromBusinessObject() As CSLib.Maintenance.LanguageList

    Return CSLib.Maintenance.LanguageList.GetLanguageList()

  End Function

End Class
