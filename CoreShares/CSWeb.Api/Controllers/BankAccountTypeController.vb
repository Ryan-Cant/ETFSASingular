Imports System.Net
Imports System.Web.Http

Public Class BankAccountTypeController
  Inherits APIControllerBaseBase(Of CSLib.Maintenance.BankAccountType, CSLib.Maintenance.BankAccountTypeList, Api.Models.BankAccountType)

  'Public Function GetBankAccountType(ByVal ID As Integer) As Api.Models.BankAccountType

  '  Return GetItem(ID)

  'End Function

  Public Function GetBankAccountTypeList() As List(Of Api.Models.BankAccountType)

    Return GetList()

  End Function

  'Protected Overrides Function GetItemFromBusinessObjectByID(ByRef ID As Integer) As CSLib.Maintenance.BankAccountTypeList

  '  Return CSLib.Maintenance.BankAccountTypeList.GetBankAccountTypeList(ID)

  'End Function

  Protected Overrides Function GetListFromBusinessObject() As CSLib.Maintenance.BankAccountTypeList

    Return CSLib.Maintenance.BankAccountTypeList.GetBankAccountTypeList()

  End Function

End Class
