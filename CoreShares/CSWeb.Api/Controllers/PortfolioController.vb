Imports System.Net
Imports System.Web.Http

Public Class PortfolioController
  Inherits APIControllerBase(Of CSLib.Investors.Portfolio, CSLib.Investors.PortfolioList, Api.Models.Portfolio)






  Protected Friend Overrides Function GetItemFromBusinessObject(ByRef guid As Guid) As CSLib.Investors.PortfolioList

    Return CSLib.Investors.PortfolioList.GetPortfolioList(guid)

  End Function

  Protected Friend Overrides Function GetListFromBusinessObject() As CSLib.Investors.PortfolioList

    Return CSLib.Investors.PortfolioList.GetPortfolioList()

  End Function

  Protected Friend Overrides Function GetListFromObjectList(ByRef List As CSLib.Investors.PortfolioList, guid As Guid) As CSLib.Investors.Portfolio

    Return CSLib.Investors.PortfolioList.GetPortfolioList().GetItem(guid)

  End Function
End Class
