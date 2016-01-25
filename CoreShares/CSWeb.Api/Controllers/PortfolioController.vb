Imports System.Net
Imports System.Web.Http

Public Class PortfolioController
  Inherits APIControllerBase(Of CSLib.Investors.Portfolio, CSLib.Investors.PortfolioList, Api.Models.Portfolio)

  Public Function GetPortfolio(ByVal guidString As String) As Api.Models.Portfolio

    Return GetItem(guidString)

  End Function

  Public Function GetPortfolioList() As List(Of Api.Models.Portfolio)

    Return GetList()

  End Function

  Public Function PostPortfolio(<FromBody()> ByVal Model As Api.Models.Portfolio) As APIResponse

    Return Post(Model)

  End Function

  Public Function PutPortfolio(ByVal guidString As String, <FromBody()> ByVal Model As Api.Models.Portfolio) As APIResponse

    Return Put(guidString, Model)

  End Function

  Public Sub DeletePortfolio(ByVal guidString As String)

    Delete(guidString)

  End Sub

  Protected Overrides Function GetItemFromBusinessObject(ByRef guid As Guid) As CSLib.Investors.Portfolio

    'Return CSLib.Investors.PortfolioList.GetPortfolioList(guid)

    Dim portfolioList As CSLib.Investors.PortfolioList = CSLib.Investors.PortfolioList.GetPortfolioList(guid)
    Dim portfolio As CSLib.Investors.Portfolio = Nothing
    If portfolioList.Count > 0 Then
      portfolio = portfolioList(0)
    End If
    Return portfolio

  End Function

  Protected Overrides Function GetListFromBusinessObject() As CSLib.Investors.PortfolioList

    Return CSLib.Investors.PortfolioList.GetPortfolioList()

  End Function

  Protected Overrides Function GetItemFromObjectList(ByRef List As CSLib.Investors.PortfolioList, guid As Guid) As CSLib.Investors.Portfolio

    Return CSLib.Investors.PortfolioList.GetPortfolioList().GetItem(guid)

  End Function
End Class
