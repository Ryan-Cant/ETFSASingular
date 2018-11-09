' Generated 12 Oct 2018 16:49 - Singular Systems Object Generator Version 2.2.687
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
Imports Singular
Imports Singular.Misc
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Investors

  <Serializable()> _
  Public Class ROInvestorBankDetailDocument
    Inherits CSReadOnlyBase(Of ROInvestorBankDetailDocument)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared InvestorBankDetailDocumentIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorBankDetailDocumentID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property InvestorBankDetailDocumentID() As Integer
      Get
        Return GetProperty(InvestorBankDetailDocumentIDProperty)
      End Get
    End Property


    '  Public Shared InvestorBankDetailIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.InvestorBankDetailID, "Investor Bank Detail", Nothing)
    '  ''' <summary>
    '  ''' Gets the Investor Bank Detail value
    '  ''' </summary>
    '  <Display(Name:="Investor Bank Detail", Description:="")>
    'Public ReadOnly Property InvestorBankDetailID() As Integer?
    '    Get
    '      Return GetProperty(InvestorBankDetailIDProperty)
    '    End Get
    '  End Property

    Public Shared DocumentIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.DocumentID, "Document", Nothing)
    ''' <summary>
    ''' Gets the Document value
    ''' </summary>
    <Display(Name:="Document", Description:="")>
  Public ReadOnly Property DocumentID() As Integer?
      Get
        Return GetProperty(DocumentIDProperty)
      End Get
    End Property

    Public Shared InvestorIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorID, "Investor", 0)
    ''' <summary>
    ''' Gets the Investor value
    ''' </summary>
    <Display(Name:="Investor", Description:="")>
  Public ReadOnly Property InvestorID() As Integer
      Get
        Return GetProperty(InvestorIDProperty)
      End Get
    End Property

    Public Shared DocumentTypeIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.DocumentTypeID, "Document Type", Nothing)
    ''' <summary>
    ''' Gets the Document Type value
    ''' </summary>
    <Display(Name:="Document Type", Description:="")>
  Public ReadOnly Property DocumentTypeID() As Integer?
      Get
        Return GetProperty(DocumentTypeIDProperty)
      End Get
    End Property

    Public Shared CreatedDateProperty As PropertyInfo(Of SmartDate) = RegisterProperty(Of SmartDate)(Function(c) c.CreatedDate, "Created Date", New SmartDate(DateTime.Now()))
    ''' <summary>
    ''' Gets the Created Date value
    ''' </summary>
    <Display(AutoGenerateField:=False)>
  Public ReadOnly Property CreatedDate() As SmartDate
      Get
        Return GetProperty(CreatedDateProperty)
      End Get
    End Property

    Public Shared ApprovedByProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.ApprovedBy, "Approved By", Nothing)
    ''' <summary>
    ''' Gets the Approved By value
    ''' </summary>
    <Display(Name:="Approved By", Description:="")>
  Public ReadOnly Property ApprovedBy() As Integer?
      Get
        Return GetProperty(ApprovedByProperty)
      End Get
    End Property

    Public Shared ApprovedDateTimeProperty As PropertyInfo(Of DateTime?) = RegisterProperty(Of DateTime?)(Function(c) c.ApprovedDateTime, "Approved Date Time")
    ''' <summary>
    ''' Gets the Approved Date Time value
    ''' </summary>
    <Display(Name:="Approved Date Time", Description:="")>
  Public ReadOnly Property ApprovedDateTime As DateTime?
      Get
        Return GetProperty(ApprovedDateTimeProperty)
      End Get
    End Property

    Public Shared RejectedByProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.RejectedBy, "Rejected By", Nothing)
    ''' <summary>
    ''' Gets the Rejected By value
    ''' </summary>
    <Display(Name:="Rejected By", Description:="")>
  Public ReadOnly Property RejectedBy() As Integer?
      Get
        Return GetProperty(RejectedByProperty)
      End Get
    End Property

    Public Shared RejectedDateTimeProperty As PropertyInfo(Of DateTime?) = RegisterProperty(Of DateTime?)(Function(c) c.RejectedDateTime, "Rejected Date Time")
    ''' <summary>
    ''' Gets the Rejected Date Time value
    ''' </summary>
    <Display(Name:="Rejected Date Time", Description:="")>
  Public ReadOnly Property RejectedDateTime As DateTime?
      Get
        Return GetProperty(RejectedDateTimeProperty)
      End Get
    End Property

    Public Shared RejectedReasonProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.RejectedReason, "Rejected Reason", "")
    ''' <summary>
    ''' Gets the Rejected Reason value
    ''' </summary>
    <Display(Name:="Rejected Reason", Description:="")>
  Public ReadOnly Property RejectedReason() As String
      Get
        Return GetProperty(RejectedReasonProperty)
      End Get
    End Property

    Public Shared DocumentNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.DocumentName, "DocumentName", "")
    ''' <summary>
    ''' Gets the Rejected Reason value
    ''' </summary>
    <Display(Name:="Document Name", Description:="")>
    Public ReadOnly Property DocumentName() As String
      Get
        Return GetProperty(DocumentNameProperty)
      End Get
    End Property

    Public Shared DocumentTypeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.DocumentType, "DocumentType", "")
    ''' <summary>
    ''' Gets the Rejected Reason value
    ''' </summary>
    <Display(Name:="Document Type", Description:="")>
    Public ReadOnly Property DocumentType() As String
      Get
        Return GetProperty(DocumentTypeProperty)
      End Get
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(InvestorBankDetailDocumentIDProperty)

    End Function

    Public Overrides Function ToString() As String

      Return Me.RejectedReason

    End Function

#End Region

#End Region

#Region " Data Access & Factory Methods "

    Friend Shared Function GetROInvestorBankDetailDocument(dr As SafeDataReader) As ROInvestorBankDetailDocument

      Dim r As New ROInvestorBankDetailDocument()
      r.Fetch(dr)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      With sdr
        LoadProperty(InvestorBankDetailDocumentIDProperty, .GetInt32(0))

        LoadProperty(InvestorIDProperty, .GetInt32(1))
        LoadProperty(DocumentIDProperty, Singular.Misc.ZeroNothing(.GetInt32(2)))
        LoadProperty(DocumentTypeIDProperty, Singular.Misc.ZeroNothing(.GetInt32(3)))
        LoadProperty(CreatedDateProperty, .GetSmartDate(4))
        LoadProperty(ApprovedByProperty, Singular.Misc.ZeroNothing(.GetInt32(5)))
        LoadProperty(ApprovedDateTimeProperty, .GetValue(6))
        LoadProperty(RejectedByProperty, Singular.Misc.ZeroNothing(.GetInt32(7)))
        LoadProperty(RejectedDateTimeProperty, .GetValue(8))
        LoadProperty(RejectedReasonProperty, .GetString(9))
        LoadProperty(DocumentNameProperty, .GetString(10))
        LoadProperty(DocumentTypeProperty, .GetString(11))
      End With

    End Sub

#End Region

  End Class

End Namespace