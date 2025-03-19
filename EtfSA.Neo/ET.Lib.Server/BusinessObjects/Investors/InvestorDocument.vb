' Generated 07 Sep 2015 11:15 - Singular Systems Object Generator Version 2.2.677
Imports Csla.Data
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Investors

  <Serializable()>
  Public Class InvestorDocument
    Inherits ETBusinessBase(Of InvestorDocument)

#Region " Properties and Methods "

#Region " Properties "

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
    ''' Gets and sets the Investor value
    ''' </summary>
    <Display(Name:="Investor", Description:=""),
    Required(ErrorMessage:="Investor required")>
    Public Property InvestorID() As Integer?
      Get
        Return GetProperty(InvestorIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(InvestorIDProperty, Value)
      End Set
    End Property

    Public Shared DocumentIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.DocumentID, "Document", 0)
    ''' <summary>
    ''' Gets and sets the Document value
    ''' </summary>
    <Display(Name:="Document", Description:=""),
    Required(ErrorMessage:="Document required")>
    Public Property DocumentID() As Integer?
      Get
        Return GetProperty(DocumentIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(DocumentIDProperty, Value)
      End Set
    End Property

    Public Shared DocumentTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.DocumentTypeID, "Document Type", 0)
    ''' <summary>
    ''' Gets and sets the Document Type value
    ''' </summary>
    <Display(Name:="Document Type", Description:=""),
    Required(ErrorMessage:="Document Type required")>
    Public Property DocumentTypeID() As Integer?
      Get
        Return GetProperty(DocumentTypeIDProperty)
      End Get
      Set(ByVal Value As Integer?)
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

    Public Shared DocumentNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.DocumentName, "Document Name")
    ''' <summary>
    ''' Gets and sets the Document Name value
    ''' </summary>
    <Display(Name:="Document Name", Description:="")>
    Public Property DocumentName() As String
      Get
        Return GetProperty(DocumentNameProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(DocumentNameProperty, Value)
      End Set
    End Property

    Public Shared PortfolioTypeIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.PortfolioTypeID, "Portfolio Type", Nothing)
    ''' <summary>
    ''' Gets and sets the Portfolio Type ID
    ''' </summary>
    <Display(Name:="Portfolio Type", Description:="")>
    Public Property PortfolioTypeID() As Integer?
      Get
        Return GetProperty(PortfolioTypeIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(PortfolioTypeIDProperty, Value)
      End Set
    End Property

    Private mIsFromImport As Boolean = False
    Public Property IsFromImport() As Boolean
      Get
        Return mIsFromImport
      End Get
      Set(ByVal Value As Boolean)
        mIsFromImport = Value
      End Set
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

    Private mIsFromKYCDD As Boolean = False
    Public Property IsFromKYCDD() As Boolean
      Get
        Return mIsFromKYCDD
      End Get
      Set(ByVal Value As Boolean)
        mIsFromKYCDD = Value
      End Set
    End Property
#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(InvestorDocumentIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.InvestorDocumentID.ToString().Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Investor Document")
        Else
          Return String.Format("Blank {0}", "Investor Document")
        End If
      Else
        Return Me.InvestorDocumentID.ToString()
      End If

    End Function

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()
      MyBase.AddBusinessRules()

    End Sub

#End Region

#Region " Data Access & Factory Methods "

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewInvestorDocument() method.

    End Sub

    Public Shared Function NewInvestorDocument() As InvestorDocument

      Return DataPortal.CreateChild(Of InvestorDocument)()

    End Function

    Public Sub New()

    End Sub

    Friend Shared Function GetInvestorDocument(dr As SafeDataReader) As InvestorDocument

      Dim i As New InvestorDocument()
      i.Fetch(dr)
      Return i

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(InvestorDocumentIDProperty, .GetInt32(0))
          LoadProperty(GuidProperty, .GetGuid(1))
          LoadProperty(InvestorIDProperty, Misc.ZeroNothing(.GetInt32(2)))
          LoadProperty(DocumentIDProperty, Misc.ZeroNothing(.GetInt32(3)))
          LoadProperty(DocumentTypeIDProperty, Misc.ZeroNothing(.GetInt32(4)))
          LoadProperty(DocumentNameProperty, .GetString(5))
          LoadProperty(PortfolioTypeIDProperty, Misc.NothingDBNull(.GetInt32(6)))
        End With
      End Using

      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Protected Overrides Function SetupSaveCommand(cm As SqlCommand) As Action(Of SqlCommand)

      AddPrimaryKeyParam(cm, InvestorDocumentIDProperty)

      cm.Parameters.AddWithValue("@RecordUID", Guid)
      cm.Parameters.AddWithValue("@InvestorID", Misc.IsNull(Security.ETWebSecurity.CurrentIdentity?.InvestorID, GetProperty(InvestorIDProperty)))
      cm.Parameters.AddWithValue("@DocumentID", GetProperty(DocumentIDProperty))
      cm.Parameters.AddWithValue("@DocumentTypeID", GetProperty(DocumentTypeIDProperty))
      cm.Parameters.AddWithValue("@PortfolioTypeID", GetProperty(PortfolioTypeIDProperty))

      If IsFromImport Then
        cm.Parameters.AddWithValue("@ApprovedBy", 1)
        cm.Parameters.AddWithValue("@ApprovedDateTime", Now)
      End If

      If IsFromKYCDD Then
        cm.Parameters.AddWithValue("@LockUserID", 1)
        cm.Parameters.AddWithValue("@PreApprovedBy", 1) 'KYC DD does initial high-level verification on documents on upload
        cm.Parameters.AddWithValue("@PreApprovedDateTime", Date.Now)
      End If

      Return Sub()
               'Post Save
               If Me.IsNew Then
                 LoadProperty(InvestorDocumentIDProperty, cm.Parameters("@InvestorDocumentID").Value)
               End If
             End Sub

    End Function

    Protected Overrides Sub SaveChildren()
      'No Children
    End Sub

    Protected Overrides Sub SetupDeleteCommand(cm As SqlCommand)
      cm.Parameters.AddWithValue("@InvestorDocumentID", GetProperty(InvestorDocumentIDProperty))
    End Sub

#End Region

  End Class

End Namespace