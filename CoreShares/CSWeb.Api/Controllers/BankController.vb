Imports System.Net
Imports System.Web.Http

Public Class BankController
  Inherits APIControllerBase(Of CSLib.Maintenance.Bank, CSLib.Maintenance.BankList, Api.Models.Bank)


    ''' <summary>
    ''' Returns all the Banks
    ''' </summary>
    ''' <returns></returns>
    ''' <remarks></remarks>
	Public Function GetBankList() As List(Of Api.Models.Bank)

		Return GetList(CSLib.Maintenance.BankList.GetBankList())

	End Function


End Class
