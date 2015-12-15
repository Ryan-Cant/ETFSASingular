Imports System.Net
Imports System.Web.Http

Public Class InvestorController
  Inherits APIControllerBase(Of CSLib.Investors.Investor, CSLib.Investors.InvestorList, Api.Models.Investor)

  Protected Friend Overrides Function GetItemFromBusinessObject(ByRef guid As Guid) As CSLib.Investors.InvestorList

    Dim list As CSLib.Investors.InvestorList = CSLib.Investors.InvestorList.GetInvestorList(guid)
    Dim obj As CSLib.Investors.Investor = list(0)
    If obj.InvestorStatusID = CSLib.CommonData.Enums.InvestorStatus.FICAVerified Then
      'call API to fetch balances
      'call cmd proc
      'update status
      list = CSLib.Investors.InvestorList.GetInvestorList(guid)
    End If
    Return list

  End Function

  Protected Friend Overrides Function GetListFromBusinessObject() As CSLib.Investors.InvestorList

    Return CSLib.Investors.InvestorList.GetInvestorList()

  End Function

  Protected Friend Overrides Function GetListFromObjectList(ByRef List As CSLib.Investors.InvestorList, guid As Guid) As CSLib.Investors.Investor

    Return CSLib.Investors.InvestorList.GetInvestorList().GetItem(guid)

  End Function

  Protected Overrides Sub SetObjectCustomMappedProperties(ByRef BusinessObject As CSLib.Investors.Investor, ByVal Model As Api.Models.Investor)

    If BusinessObject.BankDetails IsNot Nothing Then
      With BusinessObject.BankDetails
        .BankID = Model.BankID
        .BranchCode = Model.BranchCode
        .AccountNo = Model.AccountNo
        .AccountName = Model.AccountName
        .BankDetailAuthorisedDate = Model.BankDetailAuthorisedDate
      End With
    Else
      If Not Singular.Misc.IsNullNothingOrEmpty(Model.AccountNo) Then
        BusinessObject.BankDetails = New CSLib.Investors.InvestorBankDetail() With {
          .BankID = Model.BankID,
          .BranchCode = Model.BranchCode,
          .AccountNo = Model.AccountNo
        }
      End If
    End If

  End Sub

  Protected Overrides Sub SetModelCustomMappedProperties(ByRef Model As Api.Models.Investor, ByVal BusinessObject As CSLib.Investors.Investor)

    If BusinessObject.BankDetails IsNot Nothing Then
      With Model
        .BankID = BusinessObject.BankDetails.BankID
        .BranchCode = BusinessObject.BankDetails.BranchCode
        .AccountNo = BusinessObject.BankDetails.AccountNo
        .AccountName = BusinessObject.BankDetails.AccountName
        .BankDetailAuthorisedDate = BusinessObject.BankDetails.BankDetailAuthorisedDate
      End With
    End If

  End Sub

End Class
