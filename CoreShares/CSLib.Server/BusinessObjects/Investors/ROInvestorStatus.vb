' Generated 14 Dec 2015 16:02 - Singular Systems Object Generator Version 2.2.677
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
  Public Class ROInvestorStatus
    Inherits CSReadOnlyBase(Of ROInvestorStatus)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared InvestorStatusIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorStatusID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
    Public ReadOnly Property InvestorStatusID() As Integer
      Get
        Return GetProperty(InvestorStatusIDProperty)
      End Get
    End Property

    Public Shared InvestorStatusProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.InvestorStatus, "Investor Status", "")
    ''' <summary>
    ''' Gets the Investor Status value
    ''' </summary>
    <Display(Name:="Investor Status", Description:="Description of the status of the investor's 8-step registration process")>
    Public ReadOnly Property InvestorStatus() As String
      Get
        Return GetProperty(InvestorStatusProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(InvestorStatusIDProperty)

    End Function

    Public Overrides Function ToString() As String

      Return Me.InvestorStatus

    End Function

#End Region

#End Region

#Region " Data Access & Factory Methods "

    Friend Shared Function GetROInvestorStatus(dr As SafeDataReader) As ROInvestorStatus

      Dim r As New ROInvestorStatus()
      r.Fetch(dr)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      With sdr
        LoadProperty(InvestorStatusIDProperty, .GetInt32(0))
        LoadProperty(InvestorStatusProperty, .GetString(1))
      End With

    End Sub

#End Region

  End Class

End Namespace