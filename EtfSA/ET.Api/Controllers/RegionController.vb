
Public Class RegionController
  Inherits APIControllerBase(Of ETLib.Maintenance.Region, ETLib.Maintenance.RegionList, Api.Models.Region)

  ''' <summary>
  ''' Returns all the Regions
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetRegionList() As List(Of Api.Models.Region)

    Return GetList(ETLib.Maintenance.RegionList.GetRegionList())

  End Function

End Class
