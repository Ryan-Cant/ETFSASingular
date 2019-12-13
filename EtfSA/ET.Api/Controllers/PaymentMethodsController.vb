Imports System.Net
Imports System.Web.Http

Public Class PaymentMethodController
  Inherits APIReadOnlyControllerBase(Of ETLib.Maintenance.ROPaymentMethod, ETLib.Maintenance.ROPaymentMethodList, Api.Models.PaymentMethod)


  ''' <summary>
  ''' Returns all Payment Methods
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Function GetPaymentMethodList() As List(Of Api.Models.PaymentMethod)

    Return GetList(ETLib.Maintenance.ROPaymentMethodList.GetROPaymentMethodList())

  End Function

End Class
