Imports System.Web.Mvc

Public Class AssetClassController
  Inherits APIControllerBase(Of ETLib.Maintenance.AssetClass, ETLib.Maintenance.AssetClassList, Api.Models.AssetClass)

  ''' <summary>
  ''' Returns all the Asset Classes
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetAssetClassList() As List(Of Api.Models.AssetClass)

    Return GetList(ETLib.Maintenance.AssetClassList.GetAssetClassList())

  End Function

End Class