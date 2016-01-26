Imports System.Net
Imports System.Web.Http

Public Class ProvinceController
  Inherits APIReadOnlyControllerBase(Of CSLib.Maintenance.ROProvince, CSLib.Maintenance.ROProvinceList, Api.Models.Province)

  Public Function GetProvinceList() As List(Of Api.Models.Province)

    Return GetList()

  End Function

  Protected Overrides Function GetListFromBusinessObject() As CSLib.Maintenance.ROProvinceList

    Return CSLib.Maintenance.ROProvinceList.GetROProvinceList()

  End Function

End Class
