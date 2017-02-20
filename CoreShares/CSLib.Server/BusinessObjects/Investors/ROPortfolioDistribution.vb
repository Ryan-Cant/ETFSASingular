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
  Public Class ROPortfolioDistribution
    Inherits SingularReadOnlyBase(Of ROPortfolioDistribution)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared policy_numberProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.policy_number, "policy_number", "")
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
    Public ReadOnly Property policy_number() As String
      Get
        Return GetProperty(policy_numberProperty)
      End Get
    End Property

    Public Shared product_nameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.product_name, "product_name", "")
    ''' <summary>
    ''' Gets the product value
    ''' </summary>
    <Display(Name:="product_name", Description:="")>
    Public ReadOnly Property product_name() As String
      Get
        Return GetProperty(product_nameProperty)
      End Get
    End Property

    Public Shared instrument_nameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.instrument_name, "instrument_name", "")
    ''' <summary>
    ''' Gets the product value
    ''' </summary>
    <Display(Name:="instrument_name", Description:="")>
    Public ReadOnly Property instrument_name() As String
      Get
        Return GetProperty(instrument_nameProperty)
      End Get
    End Property

    Public Shared instrument_codeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.instrument_code, "instrument_code", "")
    ''' <summary>
    ''' Gets the transaction_type value
    ''' </summary>
    <Display(Name:="instrument_code", Description:="")>
    Public ReadOnly Property instrument_code() As String
      Get
        Return GetProperty(instrument_codeProperty)
      End Get
    End Property

    Public Shared reinvestment_dateProperty As PropertyInfo(Of Date) = RegisterProperty(Of Date)(Function(c) c.reinvestment_date, "reinvestment_date")
    ''' <summary>
    ''' Gets the settlement_date value
    ''' </summary>
    <Display(Name:="reinvestment_date", Description:="")>
    Public ReadOnly Property reinvestment_date() As Date
      Get
        Return GetProperty(reinvestment_dateProperty)
      End Get
    End Property

    Public Shared reinvestment_amountProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.reinvestment_amount, "reinvestment_amount", 0)
    ''' <summary>
    ''' Gets the amount value
    ''' </summary>
    <Display(Name:="reinvestment_amount", Description:="")>
    Public ReadOnly Property reinvestment_amount() As Decimal
      Get
        Return GetProperty(reinvestment_amountProperty)
      End Get
    End Property

    Public Shared reinvestment_priceProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.reinvestment_price, "reinvestment_price", 0)
    ''' <summary>
    ''' Gets the amount value
    ''' </summary>
    <Display(Name:="reinvestment_price", Description:="")>
    Public ReadOnly Property reinvestment_price() As Decimal
      Get
        Return GetProperty(reinvestment_priceProperty)
      End Get
    End Property

    Public Shared reinvested_valueProperty As PropertyInfo(Of Decimal) = RegisterProperty(Of Decimal)(Function(c) c.reinvested_value, "reinvested_value", 0)
    ''' <summary>
    ''' Gets the amount value
    ''' </summary>
    <Display(Name:="reinvested_value", Description:="")>
    Public ReadOnly Property reinvested_value() As Decimal
      Get
        Return GetProperty(reinvested_valueProperty)
      End Get
    End Property

    Public Shared investorProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.investor, "investor", 0)
    ''' <summary>
    ''' Gets the amount value
    ''' </summary>
    <Display(Name:="investor", Description:="")>
    Public ReadOnly Property investor() As Decimal
      Get
        Return GetProperty(investorProperty)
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

    Friend Shared Function GetROPortfolioDistribution(dr As SafeDataReader, TaxFree As Boolean) As ROPortfolioDistribution

      Dim r As New ROPortfolioDistribution()
      r.Fetch(dr, TaxFree)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader, TaxFree As Boolean)

      With sdr
        LoadProperty(policy_numberProperty, .GetString(0))
        LoadProperty(product_nameProperty, .GetString(1))
        LoadProperty(instrument_nameProperty, .GetString(2))
        LoadProperty(instrument_codeProperty, .GetString(3))
        LoadProperty(reinvestment_dateProperty, .GetDateTime(4))

        Dim tmp As Decimal = 0
        Decimal.TryParse(.GetString(5), tmp)
        LoadProperty(reinvestment_amountProperty, tmp)
        'LoadProperty(reinvestment_amountProperty, .GetDecimal(5))

        tmp = 0
        Decimal.TryParse(.GetString(6), tmp)
        LoadProperty(reinvestment_priceProperty, tmp)
        'LoadProperty(reinvestment_priceProperty, .GetDecimal(6))

        tmp = 0
        Decimal.TryParse(.GetString(7), tmp)
        LoadProperty(reinvested_valueProperty, tmp)
        'LoadProperty(reinvested_valueProperty, .GetDecimal(7))

        LoadProperty(investorProperty, .GetString(8))
        LoadProperty(TaxFreeProperty, TaxFree)
      End With

    End Sub

#End Region

  End Class

End Namespace