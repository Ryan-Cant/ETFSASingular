' Generated 05 Oct 2015 09:59 - Singular Systems Object Generator Version 2.1.676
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
  Public Class Bank
    Inherits CSBusinessBase(Of Bank)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared BankIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.BankID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property BankID() As Integer
      Get
        Return GetProperty(BankIDProperty)
      End Get
    End Property

    Public Shared BankNameProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.BankName, "Bank Name", "")
    ''' <summary>
    ''' Gets and sets the Bank Name value
    ''' </summary>
    <Display(Name:="Bank Name", Description:=""),
    Required(ErrorMessage:="Bank Name required"),
    StringLength(50, ErrorMessage:="Bank Name cannot be more than 50 characters")>
    Public Property BankName() As String
      Get
        Return GetProperty(BankNameProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(BankNameProperty, Value)
      End Set
    End Property

    Public Shared DefaultBranchCodeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.DefaultBranchCode, "Default Branch Code", "")
    ''' <summary>
    ''' Gets and sets the Default Branch Code value
    ''' </summary>
    <Display(Name:="Default Branch Code", Description:=""),
     Required(ErrorMessage:="Default Branch Code required"),
    StringLength(30, ErrorMessage:="Default Branch Code cannot be more than 30 characters")>
    Public Property DefaultBranchCode() As String
      Get
        Return GetProperty(DefaultBranchCodeProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(DefaultBranchCodeProperty, Value)
      End Set
    End Property

    Public Shared ImportDateProperty As PropertyInfo(Of DateTime?) = RegisterProperty(Of DateTime?)(Function(c) c.ImportDate, "Import Date")
    ''' <summary>
    ''' Gets and sets the Import Date value
    ''' </summary>
    <Display(Name:="Import Date", Description:=""),
    Required(ErrorMessage:="Import Date required")>
    Public Property ImportDate As DateTime?
      Get
        Return GetProperty(ImportDateProperty)
      End Get
      Set(ByVal Value As DateTime?)
        SetProperty(ImportDateProperty, Value)
      End Set
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(BankIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.BankName.Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Bank")
        Else
          Return String.Format("Blank {0}", "Bank")
        End If
      Else
        Return Me.BankName
      End If

    End Function

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()
      Me.BusinessRules.AddRule(New Singular.Rules.UniqueInCachedList(Of BankList, Bank)({BankNameProperty}))
      Me.BusinessRules.AddRule(New Singular.Rules.UniqueInCachedList(Of BankList, Bank)({DefaultBranchCodeProperty}))
      With AddWebRule(BankNameProperty) 'checks BankName Duplicates
        .JavascriptRuleCode = "var list = CtlError.Object.SInfo.ParentList();" & vbCrLf &
                              "for(var i = 0; i < list.length; i++) {" & vbCrLf &
                              "  if(list[i] != CtlError.Object && list[i].BankName().toLowerCase().trim()  == Value.toLowerCase().trim()) {" & vbCrLf &
                              "    CtlError.AddError('Bank Name must be unique');" & vbCrLf &
                              "  }" & vbCrLf &
                              "}"
      End With

      With AddWebRule(DefaultBranchCodeProperty) 'checks BankName Duplicates
        .JavascriptRuleCode = "var list = CtlError.Object.SInfo.ParentList();" & vbCrLf &
                              "for(var i = 0; i < list.length; i++) {" & vbCrLf &
                              "  if(list[i] != CtlError.Object && list[i].DefaultBranchCode().toLowerCase().trim()  == Value.toLowerCase().trim()) {" & vbCrLf &
                              "    CtlError.AddError('Default Branch Code must be unique');" & vbCrLf &
                              "  }" & vbCrLf &
                              "}"
      End With
    End Sub

#End Region

#Region " Data Access & Factory Methods "

#Region " Common "

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewBank() method.

    End Sub

    Public Shared Function NewBank() As Bank

      Return DataPortal.CreateChild(Of Bank)()

    End Function

    Public Sub New()

      MarkAsChild()

    End Sub

#End Region

#Region " Silverlight "

#If SILVERLIGHT Then

#End Region

#Region " .NET Data Access "

#Else

#End Region

#Region " .Net Data Access "

    Friend Shared Function GetBank(dr As SafeDataReader) As Bank

      Dim b As New Bank()
      b.Fetch(dr)
      Return b

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(BankIDProperty, .GetInt32(0))
          LoadProperty(BankNameProperty, .GetString(1))
          LoadProperty(DefaultBranchCodeProperty, .GetString(2))
          LoadProperty(ImportDateProperty, .GetValue(3))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Friend Sub Insert()

      ' if we're not dirty then don't update the database
      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "InsProcs.insBank"

        DoInsertUpdateChild(cm)
      End Using

    End Sub

    Friend Sub Update()

      ' if we're not dirty then don't update the database
      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "UpdProcs.updBank"

        DoInsertUpdateChild(cm)
      End Using

    End Sub

    Protected Overrides Sub InsertUpdate(cm As SqlCommand)

      If Me.IsSelfDirty Then

        With cm
          .CommandType = CommandType.StoredProcedure

          Dim paramBankID As SqlParameter = .Parameters.Add("@BankID", SqlDbType.Int)
          paramBankID.Value = GetProperty(BankIDProperty)
          If Me.IsNew Then
            paramBankID.Direction = ParameterDirection.Output
          End If
          .Parameters.AddWithValue("@BankName", GetProperty(BankNameProperty))
          .Parameters.AddWithValue("@DefaultBranchCode", GetProperty(DefaultBranchCodeProperty))
          .Parameters.AddWithValue("@ImportDate", (New SmartDate(GetProperty(ImportDateProperty))).DBValue)

          .ExecuteNonQuery()

          If Me.IsNew Then
            LoadProperty(BankIDProperty, paramBankID.Value)
          End If
          ' update child objects
          ' mChildList.Update()
          MarkOld()
        End With
      Else
      End If

    End Sub

    Friend Sub DeleteSelf()

      ' if we're not dirty then don't update the database
      If Me.IsNew Then Exit Sub

      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "DelProcs.delBank"
        cm.CommandType = CommandType.StoredProcedure
        cm.Parameters.AddWithValue("@BankID", GetProperty(BankIDProperty))
        DoDeleteChild(cm)
      End Using

    End Sub

    Protected Overrides Sub DeleteFromDB(cm As SqlCommand)

      If Me.IsNew Then Exit Sub

      cm.ExecuteNonQuery()
      MarkNew()

    End Sub

#End If

#End Region

#End Region

  End Class

End Namespace