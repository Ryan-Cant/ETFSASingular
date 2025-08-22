' ROInvestorSearch.vb
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
Imports Csla.Data

Namespace Investors

  <Serializable()>
  Public Class ROInvestorSearch
    Inherits ETReadOnlyBase(Of ROInvestorSearch)

#Region " Properties "

    Public Shared InvestorIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorID, "ID")
    <Display(AutoGenerateField:=False), Key>
    Public ReadOnly Property InvestorID As Integer
      Get
        Return GetProperty(InvestorIDProperty)
      End Get
    End Property

    Public Shared FirstNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.FirstName, "First Name")
    <Display(Name:="First Name")>
    Public ReadOnly Property FirstName As String
      Get
        Return GetProperty(FirstNameProperty)
      End Get
    End Property

    Public Shared SurnameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Surname, "Surname")
    <Display(Name:="Surname")>
    Public ReadOnly Property Surname As String
      Get
        Return GetProperty(SurnameProperty)
      End Get
    End Property

    Public Shared EmailAddressProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.EmailAddress, "Email Address")
    <Display(Name:="Email Address")>
    Public ReadOnly Property EmailAddress As String
      Get
        Return GetProperty(EmailAddressProperty)
      End Get
    End Property

    Public Shared CellNoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.CellNo, "Cell No")
    <Display(Name:="Cell No")>
    Public ReadOnly Property CellNo As String
      Get
        Return GetProperty(CellNoProperty)
      End Get
    End Property

    Public Shared InvestorTypeIDProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.InvestorTypeID, "Investor Type")
    <Browsable(False), Display(Name:="Investor Type")>
    Public ReadOnly Property InvestorTypeID As String
      Get
        Return GetProperty(InvestorTypeIDProperty)
      End Get
    End Property

    Public Shared InvestorTypeNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.InvestorTypeName, "Investor Type")
    <Display(Name:="Investor Type")>
    Public ReadOnly Property InvestorTypeName As String
      Get
        Return GetProperty(InvestorTypeNameProperty)
      End Get
    End Property

    Public Shared IDNoProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.IDNo, "ID Number")
    <Display(Name:="ID Number")>
    Public ReadOnly Property IDNo As String
      Get
        Return GetProperty(IDNoProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object
      Return GetProperty(InvestorIDProperty)
    End Function

    Public Overrides Function ToString() As String
      Return $"{FirstName} {Surname}"
    End Function

#End Region

#Region " Data Access "

    Friend Shared Function GetROInvestorSearch(sdr As SafeDataReader) As ROInvestorSearch
      Dim r As New ROInvestorSearch()
      r.Fetch(sdr)
      Return r
    End Function

    Protected Sub Fetch(sdr As SafeDataReader)
      With sdr
        LoadProperty(InvestorIDProperty, .GetInt32(0))
        LoadProperty(FirstNameProperty, .GetString(1))
        LoadProperty(SurnameProperty, .GetString(2))
        LoadProperty(EmailAddressProperty, .GetString(3))
        LoadProperty(CellNoProperty, .GetString(4))
        LoadProperty(InvestorTypeIDProperty, .GetString(5))
        LoadProperty(InvestorTypeNameProperty, .GetString(6))
        LoadProperty(IDNoProperty, .GetString(7))
      End With
    End Sub

#End Region

  End Class

End Namespace
