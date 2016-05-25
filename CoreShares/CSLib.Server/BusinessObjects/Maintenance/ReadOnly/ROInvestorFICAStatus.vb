' Generated 25 May 2016 14:41 - Singular Systems Object Generator Version 2.2.677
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
  Public Class ROInvestorFICAStatus
    Inherits CSReadOnlyBase(Of ROInvestorFICAStatus)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared InvestorFICAStatusIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorFICAStatusID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property InvestorFICAStatusID() As Integer
      Get
        Return GetProperty(InvestorFICAStatusIDProperty)
      End Get
    End Property

    Public Shared InvestorFICAStatusProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.InvestorFICAStatus, "Investor FICA Status", "")
    ''' <summary>
    ''' Gets the Investor FICA Status value
    ''' </summary>
    <Display(Name:="Investor FICA Status", Description:="Status of the related FICA item. (Identity, Address or Bank Details.)")>
  Public ReadOnly Property InvestorFICAStatus() As String
      Get
        Return GetProperty(InvestorFICAStatusProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(InvestorFICAStatusIDProperty)

    End Function

    Public Overrides Function ToString() As String

      Return Me.InvestorFICAStatus

    End Function

#End Region

#End Region

#Region " Data Access & Factory Methods "

    Friend Shared Function GetROInvestorFICAStatus(dr As SafeDataReader) As ROInvestorFICAStatus

      Dim r As New ROInvestorFICAStatus()
      r.Fetch(dr)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      With sdr
        LoadProperty(InvestorFICAStatusIDProperty, .GetInt32(0))
        LoadProperty(InvestorFICAStatusProperty, .GetString(1))
      End With

    End Sub

#End Region

  End Class

End Namespace