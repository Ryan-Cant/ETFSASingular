Imports System.Net
Imports System.Web.Http

Public Class BankAccountTypeController
  Inherits APIControllerBase(Of CSLib.Maintenance.BankAccountType, CSLib.Maintenance.BankAccountTypeList, Api.Models.BankAccountType)

  'Public Function GetBankAccountType(ByVal guidString As String) As Api.Models.BankAccountType

  '  Return GetItem(guidString)

  'End Function

  Public Function GetBankAccountTypeList() As List(Of Api.Models.BankAccountType)

    Return GetList()

  End Function

  'Public Function PostBankAccountType(<FromBody()> ByVal Model As Api.Models.BankAccountType) As APIResponse

  '  Return Post(Model)

  'End Function

  'Public Function PutBankAccountType(ByVal guidString As String, <FromBody()> ByVal Model As Api.Models.BankAccountType) As APIResponse

  '  Return Put(guidString, Model)

  'End Function

  'Public Sub DeleteBankAccountType(ByVal guidString As String)

  '  Delete(guidString)

  'End Sub

  Protected Friend Overrides Function GetItemFromBusinessObject(ByRef guid As Guid) As CSLib.Maintenance.BankAccountTypeList
    
    Return Nothing ' CSLib.Maintenance.BankAccountTypeList.GetBankAccountTypeList(guid)

  End Function

  Protected Friend Overrides Function GetListFromBusinessObject() As CSLib.Maintenance.BankAccountTypeList

    Return CSLib.Maintenance.BankAccountTypeList.GetBankAccountTypeList()

  End Function

  Protected Friend Overrides Function GetListFromObjectList(ByRef List As CSLib.Maintenance.BankAccountTypeList, guid As Guid) As CSLib.Maintenance.BankAccountType

    Return Nothing ' CSLib.Maintenance.BankAccountTypeList.GetBankAccountTypeList().GetItemByGuid(guid)

  End Function

End Class
