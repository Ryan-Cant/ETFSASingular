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

  <Serializable()>
  Public Class RODocument
    Inherits ETBusinessBase(Of RODocument)

#Region "  Properties and Methods  "

#Region "  Properties  "

    Public Shared InvestorDocumentIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorDocumentID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
    Public ReadOnly Property InvestorDocumentID() As Integer
      Get
        Return GetProperty(InvestorDocumentIDProperty)
      End Get
    End Property

    Public Shared InvestorIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.InvestorID, "Investor", 0)
    ''' <summary>
    ''' Gets the Employee value
    ''' </summary>
    <Display(Name:="Investor ID")>
    Public ReadOnly Property InvestorID() As Integer
      Get
        Return GetParent.InvestorID
      End Get
    End Property

    <Singular.DataAnnotations.ObjectProperty(True)>
    Public Property Document As New Singular.Documents.TemporaryDocument()

    Public Shared DocumentTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.DocumentTypeID, "Document Type", 0)
    ''' <summary>
    ''' Gets the Document Type value
    ''' </summary>
    <Display(Name:="Document Type", Description:=""),
    Singular.DataAnnotations.DropDownWeb(GetType(Maintenance.RODocumentTypeList))>
    Public Property DocumentTypeID() As Integer
      Get
        Return GetProperty(DocumentTypeIDProperty)
      End Get
      Set(ByVal Value As Integer)
        SetProperty(DocumentTypeIDProperty, Value)
      End Set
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

    Public Shared CreatedByProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.CreatedBy, "Document Type", Nothing)
    ''' <summary>
    ''' Gets the Document Type value
    ''' </summary>
    <Display(Name:="Document Type", Description:="")>
    Public ReadOnly Property CreatedBy() As Integer?
      Get
        Return GetProperty(CreatedByProperty)
      End Get
    End Property

    Public Shared ThirdPartyIndProperty As PropertyInfo(Of Boolean) = RegisterProperty(Of Boolean)(Function(c) c.ThirdPartyInd, "Third Party", False)
    ''' <summary>
    ''' Gets the Document Type value
    ''' </summary>
    <Display(Name:="Third Party", Description:="")>
    Public ReadOnly Property ThirdPartyInd() As Boolean
      Get
        Return GetProperty(ThirdPartyIndProperty)
      End Get
    End Property

    <Singular.DataAnnotations.DropDownWeb(GetType(AuthTypes))>
    Public Property AuthType As Integer

    Public Property Done As Integer = 0 '0=No, 1=Busy, 2=Yes

    <Display(Name:="Document Rejection Reason"), Singular.DataAnnotations.DropDownWeb(GetType(Maintenance.RODocumentRejectionReasonList), AutoSetProperties:={"RejectReason"}, AutoSetFromProperties:={"DocumentRejectionReason"}),
     DisplayName("Choose rejection reason")>
    Public Property DocumentRejectionReasonID As Integer

    Public Property RejectReason As String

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

    Public Sub MarkAsNew()

      Me.MarkNew()

    End Sub

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()
      MyBase.AddBusinessRules()
      With AddWebRule(DocumentTypeIDProperty, Function(c) c.DocumentTypeID = 0, Function(c) "Please Select a Document Type")
      End With
    End Sub

#End Region

#End Region

#End Region

#Region "  Data Access & Factory Methods  "

#Region "  .Net Data Access  "

    Protected Overrides Sub OnCreate()

    End Sub

    Public Shared Function NewRODocument() As RODocument

      Return DataPortal.CreateChild(Of RODocument)()

    End Function

    Public Sub New()

      MarkAsChild()
      CanDelete()

    End Sub

    Friend Shared Function GetRODocument(dr As SafeDataReader) As RODocument

      Dim r As New RODocument()
      r.Fetch(dr)
      Return r

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      With sdr
        LoadProperty(InvestorDocumentIDProperty, .GetInt32(0))
        LoadProperty(InvestorIDProperty, Singular.Misc.ZeroNothing(.GetInt32(1)))
        Me.Document.SetDocument(sdr.GetInt32(2), sdr.GetString(5))
        LoadProperty(DocumentTypeIDProperty, Singular.Misc.ZeroNothing(.GetInt32(3)))
        LoadProperty(DocumentTypeProperty, .GetString(4))
        mIsBankStatement = .GetBoolean(6)
        AuthType = .GetInt32(7)
        Done = If(AuthType = 0, 0, 2)
        RejectReason = .GetString(8)
        'If AuthType = Documents.AuthTypes.Rejected Then
        '  For Each rejReason In CommonData.Lists.RODocumentRejectionReasonList
        '    If rejReason.DocumentRejectionReason = .GetString(8) Then
        '      DocumentRejectionReasonID = rejReason.DocumentRejectionReasonID
        '      Exit For
        '    End If
        '  Next
        'End If
        mIsIDDocument = .GetBoolean(9)
        LoadProperty(CreatedByProperty, Singular.Misc.ZeroNothing(.GetInt32(10)))
        LoadProperty(ThirdPartyIndProperty, .GetBoolean(11))
      End With

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function ProcNameSuffix() As String
      Return "InvestorDocument"
    End Function

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      AddPrimaryKeyParam(cm, InvestorDocumentIDProperty)
      cm.Parameters.AddWithValue("@InvestorID", Me.GetParent.InvestorID)
      If Me.IsNew Then
        cm.Parameters.AddWithValue("@RecordUID", Guid)
      End If
      cm.Parameters.AddWithValue("@DocumentID", Document.DocumentID)
      cm.Parameters.AddWithValue("@DocumentTypeID", GetProperty(DocumentTypeIDProperty))

      Return Sub()
               'Post Save
               If Me.IsNew Then
                 LoadProperty(InvestorDocumentIDProperty, cm.Parameters("@InvestorDocumentID").Value)
               End If
             End Sub

    End Function

    Protected Overrides Sub SaveChildren()
      ' No Children
    End Sub

#End Region

#End Region

  End Class

End Namespace