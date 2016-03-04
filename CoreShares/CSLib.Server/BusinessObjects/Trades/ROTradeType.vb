' Generated 04 Mar 2016 12:22 - Singular Systems Object Generator Version 2.1.676
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Trades

  <Serializable()> _
  Public Class ROTradeType
    Inherits CSReadOnlyBase(Of ROTradeType)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared TradeTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.TradeTypeID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property TradeTypeID() As Integer
      Get
        Return GetProperty(TradeTypeIDProperty)
      End Get
    End Property

    Public Shared TradeTypeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.TradeType, "Trade Type", "")
    ''' <summary>
    ''' Gets the Trade Type value
    ''' </summary>
    <Display(Name:="Trade Type", Description:="Trade type (Instruction Type) for the related trade.")>
  Public ReadOnly Property TradeType() As String
      Get
        Return GetProperty(TradeTypeProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(TradeTypeIDProperty)

    End Function

    Public Overrides Function ToString() As String

      Return Me.TradeType

    End Function

#End Region

#End Region

#Region " Data Access & Factory Methods "

#Region " Silverlight "

#If SILVERLIGHT Then

#End Region

#Region " .NET Data Access "

#Else

#End Region

#Region " .Net Data Access "

    Friend Shared Function GetROTradeType(dr As SafeDataReader) As ROTradeType

      Dim r As New ROTradeType()
      r.Fetch(dr)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      With sdr
        LoadProperty(TradeTypeIDProperty, .GetInt32(0))
        LoadProperty(TradeTypeProperty, .GetString(1))
      End With

    End Sub

#End If

#End Region

#End Region

  End Class

End Namespace