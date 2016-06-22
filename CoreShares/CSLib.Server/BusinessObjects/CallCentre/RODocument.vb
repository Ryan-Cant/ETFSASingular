' Generated 23 Jul 2014 13:06 - Singular Systems Object Generator Version 2.1.661
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace CallCentre.Documents

  <Serializable()> _
  Public Class RODocument
    Inherits Authorisable(Of RODocument)

#Region "  Properties and Methods  "

#Region "  Properties  "

    Public Shared InvestorDocumentIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorDocumentID, "ID")
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
    Public ReadOnly Property InvestorDocumentID() As Integer?
      Get
        Return GetProperty(InvestorDocumentIDProperty)
      End Get
    End Property

    Public Shared InvestorIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.InvestorID, "Investor", Nothing)
    ''' <summary>
    ''' Gets the Employee value
    ''' </summary>
    <Display(AutoGenerateField:=False)>
    Public ReadOnly Property InvestorID() As Integer?
      Get
        Return GetProperty(InvestorIDProperty)
      End Get
    End Property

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

    Public Shared DocumentTypeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.DocumentType, "Document Type")
    ''' <summary>
    ''' Gets the Document Type value
    ''' </summary>
    <Display(Name:="Document Type", Description:="")>
    Public ReadOnly Property DocumentType() As String
      Get
        Return GetProperty(DocumentTypeProperty)
      End Get
    End Property

    Public Shared DocumentNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.DocumentName, "Document Name")
    ''' <summary>
    ''' Gets the Document Name value
    ''' </summary>
    <Display(Name:="Document Name", Description:="")>
    Public ReadOnly Property DocumentName() As String
      Get
        Return GetProperty(DocumentNameProperty)
      End Get
    End Property

    Private mIsBankStatement As Boolean = False
    Public ReadOnly Property IsBankStatement As Boolean
      Get
        Return mIsBankStatement
      End Get
    End Property

    Private mIsIDDocument As Boolean = False
    Public ReadOnly Property IsIDDocument As Boolean
      Get
        Return mIsIDDocument
      End Get
    End Property

#End Region

#Region "  Methods  "

    Public Shared Function GetDocument(DocumentID As Integer) As Object()
      Dim cProc As New Singular.CommandProc("[GetProcs].[getDocument]", "@DocumentID", DocumentID)
      cProc.FetchType = CommandProc.FetchTypes.DataRow
      cProc = cProc.Execute
      If cProc.DataRow IsNot Nothing Then
        Return {cProc.DataRow("DocumentName"), cProc.DataRow("Document")}
      Else
        Return Nothing
      End If
    End Function

    Public Function GetParent() As ROInvestor
      Return CType(Parent, RODocumentList).Parent
    End Function

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(InvestorDocumentIDProperty)

    End Function

    Public Overrides Function ToString() As String

      Return Me.DocumentName

    End Function

#End Region

#End Region

#Region "  Data Access & Factory Methods  "

#Region "  Silverlight  "

#If SILVERLIGHT Then

#End Region

#Region " .NET Data Access "

#Else

#End Region

#Region "  .Net Data Access  "

    Friend Shared Function GetRODocument(dr As SafeDataReader) As RODocument

      Dim r As New RODocument()
      r.Fetch(dr)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      With sdr
        LoadProperty(InvestorDocumentIDProperty, .GetInt32(0))
        LoadProperty(InvestorIDProperty, Singular.Misc.ZeroNothing(.GetInt32(1)))
        LoadProperty(DocumentIDProperty, Singular.Misc.ZeroNothing(.GetInt32(2)))
        LoadProperty(DocumentTypeIDProperty, Singular.Misc.ZeroNothing(.GetInt32(3)))
        LoadProperty(DocumentTypeProperty, .GetString(4))
        LoadProperty(DocumentNameProperty, .GetString(5))
        mIsBankStatement = .GetBoolean(6)
        AuthType = .GetInt32(7)
        Done = If(AuthType = 0, 0, 2)
        RejectReason = .GetString(8)
        'If AuthType = Documents.AuthTypes.Rejected Then
        '  For Each rejReason In CSLib.CommonData.Lists.RODocumentRejectionReasonList
        '    If rejReason.DocumentRejectionReason = .GetString(8) Then
        '      DocumentRejectionReasonID = rejReason.DocumentRejectionReasonID
        '      Exit For
        '    End If
        '  Next
        'End If
        mIsIDDocument = .GetBoolean(9)
      End With

    End Sub

#End If

#End Region

#End Region

  End Class

End Namespace