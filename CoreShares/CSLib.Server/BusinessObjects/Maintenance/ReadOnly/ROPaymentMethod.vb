' Generated 10 Feb 2016 10:34 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Maintenance

  <Serializable()> _
  Public Class ROPaymentMethod
    Inherits CSReadOnlyBase(Of ROPaymentMethod)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared PaymentMethodIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.PaymentMethodID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property PaymentMethodID() As Integer
      Get
        Return GetProperty(PaymentMethodIDProperty)
      End Get
    End Property

    Public Shared PaymentMethodProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.PaymentMethod, "Payment Method", "")
    ''' <summary>
    ''' Gets the Payment Method value
    ''' </summary>
    <Display(Name:="Payment Method", Description:="")>
  Public ReadOnly Property PaymentMethod() As String
      Get
        Return GetProperty(PaymentMethodProperty)
      End Get
    End Property

    Public Shared SwitchIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.SwitchInd, "Switch", False)
    ''' <summary>
    ''' Gets the Switch value
    ''' </summary>
    <Display(Name:="Switch", Description:="Indicates that this payment method involves switching funds from the Money marked account.")>
  Public ReadOnly Property SwitchInd() As Boolean
      Get
        Return GetProperty(SwitchIndProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(PaymentMethodIDProperty)

    End Function

    Public Overrides Function ToString() As String

      Return Me.PaymentMethod

    End Function

#End Region

#End Region

#Region " Data Access & Factory Methods "

    Friend Shared Function GetROPaymentMethod(dr As SafeDataReader) As ROPaymentMethod

      Dim r As New ROPaymentMethod()
      r.Fetch(dr)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      With sdr
        LoadProperty(PaymentMethodIDProperty, .GetInt32(0))
        LoadProperty(PaymentMethodProperty, .GetString(1))
        LoadProperty(SwitchIndProperty, .GetBoolean(2))
      End With

    End Sub

#End Region

  End Class

End Namespace