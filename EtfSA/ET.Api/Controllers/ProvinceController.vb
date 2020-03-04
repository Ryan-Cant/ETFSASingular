Imports System.Net
Imports System.Web.Http

Public Class ProvinceController
  Inherits APIReadOnlyControllerBase(Of ETLib.Maintenance.ROProvince, ETLib.Maintenance.ROProvinceList, Api.Models.Province)

  ''' <summary>
  ''' Returns all Provinces
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetProvinceList() As List(Of Api.Models.Province)

    Return GetList(ETLib.Maintenance.ROProvinceList.GetROProvinceList())

  End Function

End Class
