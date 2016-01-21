Imports System.Net
Imports System.Web.Http

Public Class InvestorController
  Inherits APIControllerBase(Of CSLib.Investors.Investor, CSLib.Investors.InvestorList, Api.Models.Investor)

  Public Function GetInvestor(ByVal guidString As String) As Api.Models.Investor

    Return GetItem(guidString)

  End Function

  Public Function PostInvestor(<FromBody()> ByVal Model As Api.Models.Investor) As APIResponse

    Return Post(Model)

  End Function

  Public Function PutInvestor(ByVal guidString As String, <FromBody()> ByVal Model As Api.Models.Investor) As APIResponse

    Return Put(guidString, Model)

  End Function

  Public Sub DeleteInvestor(ByVal guidString As String)

    Delete(guidString)

  End Sub

  Public Function GetFICAVerified() As CSLib.Investors.InvestorList

    Return CSLib.Integration.InvestorIntegration.SubmitFICAVerification(Guid.Parse("A088DD32-A3D9-4440-930F-88209F7EBE86"))


  End Function

  Protected Overrides Function GetItemFromBusinessObject(ByRef guid As Guid) As CSLib.Investors.InvestorList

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

  Protected Overrides Function GetListFromBusinessObject() As CSLib.Investors.InvestorList

    Return CSLib.Investors.InvestorList.GetInvestorList()

  End Function

  Protected Overrides Function GetItemFromObjectList(ByRef List As CSLib.Investors.InvestorList, guid As Guid) As CSLib.Investors.Investor

    Return CSLib.Investors.InvestorList.GetInvestorList().GetItemByGuid(guid)

  End Function

  Protected Overrides Sub SetObjectCustomMappedProperties(ByRef BusinessObject As CSLib.Investors.Investor, ByVal Model As Api.Models.Investor)

    If BusinessObject.InvestorBankDetailList IsNot Nothing AndAlso BusinessObject.InvestorBankDetailList.Count > 0 Then
      With BusinessObject.InvestorBankDetailList(0)
        .BankID = Model.BankID
        .AccountNo = Model.AccountNo
        .BankAccountTypeID = Model.BankAccountTypeID
        .BranchCode = Model.BranchCode

        '-- Don't need AccountName in the API, will just use the Investor's name
        '.AccountName = Model.AccountName

        '-- BankDetailAuthorisedDate should never be updated through this API, should be updated through Global API,
        '-- but will still be returned in the SetModelCustomMappedProperties so that the front end can see it
        '.BankDetailAuthorisedDate = Model.BankDetailAuthorisedDate
      End With
    Else
      If Not Singular.Misc.IsNullNothingOrEmpty(Model.AccountNo) Then
        Dim NewBD = BusinessObject.InvestorBankDetailList.AddNew
        With NewBD
          .BankID = Model.BankID
          .AccountNo = Model.AccountNo
          .BankAccountTypeID = Model.BankAccountTypeID
          .BranchCode = Model.BranchCode
        End With
      End If
    End If

  End Sub

  Protected Overrides Sub SetModelCustomMappedProperties(ByRef Model As Api.Models.Investor, ByVal BusinessObject As CSLib.Investors.Investor)

    If BusinessObject.InvestorBankDetailList IsNot Nothing AndAlso BusinessObject.InvestorBankDetailList.Count > 0 Then
      With Model
        .BankID = BusinessObject.InvestorBankDetailList(0).BankID
        .AccountNo = BusinessObject.InvestorBankDetailList(0).AccountNo
        .BranchCode = BusinessObject.InvestorBankDetailList(0).BranchCode
        .BankAccountTypeID = BusinessObject.InvestorBankDetailList(0).BankAccountTypeID

        '-- Don't need AccountName in the API, will just use the Investor's name
        '.AccountName = BusinessObject.InvestorBankDetailList(0).AccountName

        .BankDetailAuthorisedDate = BusinessObject.InvestorBankDetailList(0).BankDetailAuthorisedDate
      End With
    End If

  End Sub

End Class
