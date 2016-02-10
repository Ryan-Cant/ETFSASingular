Imports System.Net
Imports System.Web.Http

Public Class PaymentMethodController
  Inherits APIReadOnlyControllerBase(Of CSLib.Maintenance.ROPaymentMethod, CSLib.Maintenance.ROPaymentMethodList, Api.Models.PaymentMethod)

  Public Function GetPaymentMethodList() As List(Of Api.Models.PaymentMethod)

    Return GetList(CSLib.Maintenance.ROPaymentMethodList.GetROPaymentMethodList())

  End Function

End Class
