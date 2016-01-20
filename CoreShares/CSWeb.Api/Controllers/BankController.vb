Imports System.Net
Imports System.Web.Http

Public Class BankController
  Inherits APIControllerBaseBase(Of CSLib.Maintenance.Bank, CSLib.Maintenance.BankList, Api.Models.Bank)

  Public Function GetBankList() As List(Of Api.Models.Bank)

    Return GetList()

  End Function

  Protected Overrides Function GetListFromBusinessObject() As CSLib.Maintenance.BankList

    Return CSLib.Maintenance.BankList.GetBankList()

  End Function

End Class
