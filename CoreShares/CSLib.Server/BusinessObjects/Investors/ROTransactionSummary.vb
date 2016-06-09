' Generated 17 May 2016 12:26 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports MySql.Data.MySqlClient
#End If

Namespace Investors

  <Serializable()> _
  Public Class ROTransactionSummary
    Inherits SingularReadOnlyBase(Of ROTransactionSummary)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared policy_noProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.policy_no, "ID", "")
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
    Public ReadOnly Property policy_no() As String
      Get
        Return GetProperty(policy_noProperty)
      End Get
    End Property

    Public Shared productProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.product, "product", "")
    ''' <summary>
    ''' Gets the product value
    ''' </summary>
    <Display(Name:="product", Description:="")>
    Public ReadOnly Property product() As String
      Get
        Return GetProperty(productProperty)
      End Get
    End Property

    Public Shared transaction_typeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.transaction_type, "transaction_type", "")
    ''' <summary>
    ''' Gets the transaction_type value
    ''' </summary>
    <Display(Name:="transaction_type", Description:="")>
    Public ReadOnly Property transaction_type() As String
      Get
        Return GetProperty(transaction_typeProperty)
      End Get
    End Property

    Public Shared total_amountProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.total_amount, "total_amount", 0)
    ''' <summary>
    ''' Gets the amount value
    ''' </summary>
    <Display(Name:="total_amount", Description:="")>
    Public ReadOnly Property total_amount() As Decimal
      Get
        Return GetProperty(total_amountProperty)
      End Get
    End Property

    Public Shared TaxFreeProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.TaxFree, "TaxFree", False)
    ''' <summary>
    ''' Gets the TaxFree value
    ''' </summary>
    <Display(Name:="TaxFree", Description:="")>
    Public ReadOnly Property TaxFree() As Boolean
      Get
        Return GetProperty(TaxFreeProperty)
      End Get
    End Property

#End Region

#Region " Methods "


#End Region

#End Region

#Region " Data Access & Factory Methods "

    Friend Shared Function GetROTransactionSummary(dr As SafeDataReader, TaxFree As Boolean) As ROTransactionSummary

      Dim r As New ROTransactionSummary()
      r.Fetch(dr, TaxFree)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader, TaxFree As Boolean)

      With sdr
        LoadProperty(policy_noProperty, .GetString(0))
        LoadProperty(productProperty, .GetString(1))
        LoadProperty(transaction_typeProperty, .GetString(2))
        LoadProperty(total_amountProperty, .GetString(3))
        LoadProperty(TaxFreeProperty, TaxFree)
      End With

    End Sub

#End Region

  End Class

End Namespace