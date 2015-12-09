Imports System.Net
Imports System.Web.Http

Public Class InvestorController
  Inherits APIControllerBase(Of CSLib.Investors.Investor, CSLib.Investors.InvestorList, Api.Models.Investor)

  Protected Friend Overrides Function GetItemFromBusinessObject(ByRef guid As Guid) As CSLib.Investors.InvestorList

    Return CSLib.Investors.InvestorList.GetInvestorList(guid)

  End Function

  Protected Friend Overrides Function GetListFromBusinessObject() As CSLib.Investors.InvestorList

    Return CSLib.Investors.InvestorList.GetInvestorList()

  End Function

  Protected Friend Overrides Function GetListFromObjectList(ByRef List As CSLib.Investors.InvestorList, guid As Guid) As CSLib.Investors.Investor

    Return CSLib.Investors.InvestorList.GetInvestorList().GetItem(guid)

  End Function

  Public Overrides Sub SetObjectCustomMappedProperties(ByRef BusinessObject As CSLib.Investors.Investor, ByVal Model As Api.Models.Investor)

    With BusinessObject.BankDetails
      .BankID = Model.BankID
      .BranchCode = Model.BranchCode
      .AccountNo = Model.AccountNo
    End With

  End Sub

  Public Overrides Sub SetModelCustomMappedProperties(ByRef Model As Api.Models.Investor, ByVal BusinessObject As CSLib.Investors.Investor)

    With Model
      .BankID = BusinessObject.BankDetails.BankID
      .BranchCode = BusinessObject.BankDetails.BranchCode
      .AccountNo = BusinessObject.BankDetails.AccountNo
    End With

  End Sub

End Class
