Imports System.Net
Imports System.Web.Http

Public Class PortfolioController
  Inherits APIControllerBase(Of CSLib.Investors.Portfolio, CSLib.Investors.PortfolioList, Api.Models.Portfolio)

  Public Function GetPortfolio(ByVal guidString As String) As Api.Models.Portfolio

    Return GetItem(GetPortfolioObject(guidString))

  End Function

  Public Function GetPortfolioList() As List(Of Api.Models.Portfolio)

    Return GetList(CSLib.Investors.PortfolioList.GetPortfolioList())

  End Function

  Public Function PostPortfolio(<FromBody()> ByVal Model As Api.Models.Portfolio) As APIResponse

    Return Post(Model)

  End Function

  Public Function PutPortfolio(ByVal guidString As String, <FromBody()> ByVal Model As Api.Models.Portfolio) As APIResponse

    Return Put(GetPortfolioObject(guidString), Model)

  End Function

  Public Sub DeletePortfolio(ByVal guidString As String)

    Delete(GetPortfolioObject(guidString))

  End Sub


  Private Function GetPortfolioObject(guidString As String) As CSLib.Investors.Portfolio
    Return CSLib.Investors.PortfolioList.GetPortfolioList(Guid.Parse(guidString)).GetItem(Guid.Parse(guidString))
  End Function


End Class
