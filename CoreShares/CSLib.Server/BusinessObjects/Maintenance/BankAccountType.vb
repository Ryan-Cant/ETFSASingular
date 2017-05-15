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
  Public Class BankAccountType
    Inherits CSBusinessBase(Of BankAccountType)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared BankAccountTypeIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.BankAccountTypeID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property BankAccountTypeID() As Integer
      Get
        Return GetProperty(BankAccountTypeIDProperty)
      End Get
    End Property

    Public Shared BankAccountTypeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.BankAccountType, "Bank Account Type", "")
    ''' <summary>
    ''' Gets and sets the Bank Account Type value
    ''' </summary>
    <Display(Name:="Bank Account Type", Description:=""),
    Required(ErrorMessage:="Bank Account Type required"),
    StringLength(30, ErrorMessage:="Bank Account Type cannot be more than 30 characters")>
  Public Property BankAccountType() As String
      Get
        Return GetProperty(BankAccountTypeProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(BankAccountTypeProperty, Value)
      End Set
    End Property

    Public Shared GlobalBankAccountTypeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.GlobalBankAccountType, "Global Bank Account Type", "")
    ''' <summary>
    ''' Gets and sets the Global Bank Account Type value
    ''' </summary>
    <Display(Name:="Global Bank Account Type", Description:=""),
    Required(ErrorMessage:="Global Bank Account Type required"),
    StringLength(30, ErrorMessage:="Global Bank Account Type cannot be more than 30 characters")>
    Public Property GlobalBankAccountType() As String
      Get
        Return GetProperty(GlobalBankAccountTypeProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(GlobalBankAccountTypeProperty, Value)
      End Set
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(BankAccountTypeIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.BankAccountType.Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Bank Account Type")
        Else
          Return String.Format("Blank {0}", "Bank Account Type")
        End If
      Else
        Return Me.BankAccountType
      End If

    End Function

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()

      Me.BusinessRules.AddRule(New Singular.Rules.UniqueInCachedList(Of BankAccountTypeList, BankAccountType)({BankAccountTypeProperty})) 'server side rule

      With AddWebRule(BankAccountTypeProperty) 'checks Bank Account Type Type Duplicates
        .JavascriptRuleCode = "var list = CtlError.Object.SInfo.ParentList();" & vbCrLf &
                              "for(var i = 0; i < list.length; i++) {" & vbCrLf &
                              "  if(list[i] != CtlError.Object && list[i].BankAccountType().toLowerCase().trim() == Value.toLowerCase().trim()) {" & vbCrLf &
                              "    CtlError.AddError('Bank Account Type must be unique');" & vbCrLf &
                              "  }" & vbCrLf &
                              "}"
      End With

    End Sub

#End Region

#Region " Data Access & Factory Methods "

#Region " Common "

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewBankAccountType() method.

    End Sub

    Public Shared Function NewBankAccountType() As BankAccountType

      Return DataPortal.CreateChild(Of BankAccountType)()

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

    Friend Shared Function GetBankAccountType(dr As SafeDataReader) As BankAccountType

      Dim b As New BankAccountType()
      b.Fetch(dr)
      Return b

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(BankAccountTypeIDProperty, .GetInt32(0))
          LoadProperty(BankAccountTypeProperty, .GetString(1))
          LoadProperty(GlobalBankAccountTypeProperty, .GetString(2))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Friend Sub Insert()

      ' if we're not dirty then don't update the database
      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "InsProcs.insBankAccountType"

        DoInsertUpdateChild(cm)
      End Using

    End Sub

    Friend Sub Update()

      ' if we're not dirty then don't update the database
      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "UpdProcs.updBankAccountType"

        DoInsertUpdateChild(cm)
      End Using

    End Sub

    Protected Overrides Sub InsertUpdate(cm As SqlCommand)

      If Me.IsSelfDirty Then

        With cm
          .CommandType = CommandType.StoredProcedure

          Dim paramBankAccountTypeID As SqlParameter = .Parameters.Add("@BankAccountTypeID", SqlDbType.Int)
          paramBankAccountTypeID.Value = GetProperty(BankAccountTypeIDProperty)
          If Me.IsNew Then
            paramBankAccountTypeID.Direction = ParameterDirection.Output
          End If
          .Parameters.AddWithValue("@BankAccountType", GetProperty(BankAccountTypeProperty))
          .Parameters.AddWithValue("@GlobalBankAccountType", GetProperty(GlobalBankAccountTypeProperty))

          .ExecuteNonQuery()

          If Me.IsNew Then
            LoadProperty(BankAccountTypeIDProperty, paramBankAccountTypeID.Value)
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
        cm.CommandText = "DelProcs.delBankAccountType"
        cm.CommandType = CommandType.StoredProcedure
        cm.Parameters.AddWithValue("@BankAccountTypeID", GetProperty(BankAccountTypeIDProperty))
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