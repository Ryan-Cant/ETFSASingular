Imports System.Net
Imports System.Web.Http

Public Class InvestorController
  Inherits APIControllerBase(Of CSLib.Investors.Investor, CSLib.Investors.InvestorList, Api.Models.Investor)

  Protected Friend Overrides Function GetItemFromBusinessObject(ByRef guid As Guid) As CSLib.Investors.InvestorList

    Dim invList As CSLib.Investors.InvestorList = CSLib.Investors.InvestorList.GetInvestorList(guid)
    Dim inv As CSLib.Investors.Investor = invList(0)
    If inv.InvestorStatusID = CSLib.CommonData.Enums.InvestorStatus.FICAVerified Then
      ' Call Global API to fetch balances
      ' If Investor has a balance, first ensure the balance is updated in the DB
      ' then use Investor.UpdateInvestorStatusHistory sub to insert a new InvestorStatusHistory record
      CSLib.Investors.Investor.UpdateInvestorStatusHistory(inv.InvestorID)
      invList = CSLib.Investors.InvestorList.GetInvestorList(guid)
    End If
    Return invList

  End Function

  Protected Friend Overrides Function GetListFromBusinessObject() As CSLib.Investors.InvestorList

    Return CSLib.Investors.InvestorList.GetInvestorList()

  End Function

  Protected Friend Overrides Function GetListFromObjectList(ByRef List As CSLib.Investors.InvestorList, guid As Guid) As CSLib.Investors.Investor

    Return CSLib.Investors.InvestorList.GetInvestorList().GetItemByGuid(guid)

  End Function

  Protected Overrides Sub SetObjectCustomMappedProperties(ByRef BusinessObject As CSLib.Investors.Investor, ByVal Model As Api.Models.Investor)

    If BusinessObject.InvestorBankDetailList IsNot Nothing AndAlso BusinessObject.InvestorBankDetailList.Count > 0 Then
      With BusinessObject.InvestorBankDetailList(0)
        .BankID = Model.BankID
        .BranchCode = Model.BranchCode
        .AccountNo = Model.AccountNo
        '.AccountName = Model.AccountName
        .BankDetailAuthorisedDate = Model.BankDetailAuthorisedDate
      End With
    Else
      If Not Singular.Misc.IsNullNothingOrEmpty(Model.AccountNo) Then
        Dim NewBD = BusinessObject.InvestorBankDetailList.AddNew
        With NewBD
          .BankID = Model.BankID
          .BranchCode = Model.BranchCode
          .AccountNo = Model.AccountNo
        End With
      End If
    End If

  End Sub

  Protected Overrides Sub SetModelCustomMappedProperties(ByRef Model As Api.Models.Investor, ByVal BusinessObject As CSLib.Investors.Investor)

    If BusinessObject.InvestorBankDetailList IsNot Nothing AndAlso BusinessObject.InvestorBankDetailList.Count > 0 Then
      With Model
        .BankID = BusinessObject.InvestorBankDetailList(0).BankID
        .BranchCode = BusinessObject.InvestorBankDetailList(0).BranchCode
        .AccountNo = BusinessObject.InvestorBankDetailList(0).AccountNo
        '.AccountName = BusinessObject.InvestorBankDetailList(0).AccountName
        .BankDetailAuthorisedDate = BusinessObject.InvestorBankDetailList(0).BankDetailAuthorisedDate
      End With
    End If

  End Sub

End Class
