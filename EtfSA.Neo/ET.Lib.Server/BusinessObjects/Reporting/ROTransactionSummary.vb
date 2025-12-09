' Generated 17 May 2016 12:26 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Investors

  <Serializable()> _
  Public Class ROTransactionSummary
    Inherits SingularReadOnlyBase(Of ROTransactionSummary)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared PolicyNoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.PolicyNo, "PolicyNo", "")
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
    Public ReadOnly Property PolicyNo() As String
      Get
        Return GetProperty(PolicyNoProperty)
      End Get
    End Property

    Public Shared ProductProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Product, "Product", "")
    ''' <summary>
    ''' Gets the product value
    ''' </summary>
    <Display(Name:="product", Description:="")>
    Public ReadOnly Property Product() As String
      Get
        Return GetProperty(ProductProperty)
      End Get
    End Property

    Public Shared TransactionTypeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.TransactionType, "TransactionType", "")
    ''' <summary>
    ''' Gets the transaction_type value
    ''' </summary>
    <Display(Name:="transaction_type", Description:="")>
    Public ReadOnly Property TransactionType() As String
      Get
        Return GetProperty(TransactionTypeProperty)
      End Get
    End Property

    Public Shared TotalAmountProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.TotalAmount, "TotalAmount", 0)
    ''' <summary>
    ''' Gets the amount value
    ''' </summary>
    <Display(Name:="total_amount", Description:="")>
    Public ReadOnly Property TotalAmount() As Decimal
      Get
        Return GetProperty(TotalAmountProperty)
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
        LoadProperty(PolicyNoProperty, .GetString(0))
        LoadProperty(ProductProperty, .GetString(1))
        LoadProperty(TransactionTypeProperty, .GetString(2))
        LoadProperty(TotalAmountProperty, .GetString(3))
        LoadProperty(TaxFreeProperty, TaxFree)
      End With

    End Sub

#End Region

  End Class

End Namespace