Imports System.Net
Imports System.Web.Http

Public Class BankController
  Inherits APIControllerBase(Of ETLib.Maintenance.Bank, ETLib.Maintenance.BankList, Api.Models.Bank)


  ''' <summary>
  ''' Returns all the Banks
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetBankList() As List(Of Api.Models.Bank)

    Return GetList(ETLib.Maintenance.BankList.GetBankList())

  End Function


End Class
