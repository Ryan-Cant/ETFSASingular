Imports System.Net
Imports System.Web.Http

Public Class BankAccountTypeController
  Inherits APIControllerBase(Of ETLib.Maintenance.BankAccountType, ETLib.Maintenance.BankAccountTypeList, Api.Models.BankAccountType)

  ''' <summary>
  ''' Returns all Bank Account Types
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetBankAccountTypeList() As List(Of Api.Models.BankAccountType)

    Return GetList(ETLib.Maintenance.BankAccountTypeList.GetBankAccountTypeList())

  End Function



End Class
