Imports System.Net
Imports System.Web.Http

Public Class InstrumentRiskRatingController
  Inherits APIControllerBase(Of ETLib.Maintenance.InstrumentRiskRating, ETLib.Maintenance.InstrumentRiskRatingList, Api.Models.InstrumentRiskRating)

  ''' <summary>
  ''' Returns all Instrument Risk Ratings
  ''' <returns></returns>
  ''' <remarks></remarks>
  ''' </summary>
  Public Function GetInstrumentRiskRatingList() As List(Of Api.Models.InstrumentRiskRating)

    Return GetList(ETLib.Maintenance.InstrumentRiskRatingList.GetInstrumentRiskRatingList())

  End Function


End Class
