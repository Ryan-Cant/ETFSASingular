Imports System.Net
Imports System.Web.Http

Public Class BankAccountTypeController
  Inherits APIControllerBase(Of CSLib.Maintenance.BankAccountType, CSLib.Maintenance.BankAccountTypeList, Api.Models.BankAccountType)


  Public Function GetBankAccountTypeList() As List(Of Api.Models.BankAccountType)

    Return GetList(CSLib.Maintenance.BankAccountTypeList.GetBankAccountTypeList())

  End Function



End Class
