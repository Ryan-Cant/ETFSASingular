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
  Public Class Language
    Inherits CSBusinessBase(Of Language)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared LanguageIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.LanguageID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property LanguageID() As Integer
      Get
        Return GetProperty(LanguageIDProperty)
      End Get
    End Property

    Public Shared LanguageProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Language, "Language", "")
    ''' <summary>
    ''' Gets and sets the Language value
    ''' </summary>
    <Display(Name:="Language", Description:="Language description"),
     Required(ErrorMessage:="Language required"),
    StringLength(30, ErrorMessage:="Language cannot be more than 30 characters")>
    Public Property Language() As String
      Get
        Return GetProperty(LanguageProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(LanguageProperty, Value)
      End Set
    End Property

    Public Shared CultureCodeProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.CultureCode, "Culture Code", "")
    ''' <summary>
    ''' Gets and sets the Culture Code value
    ''' </summary>
    <Display(Name:="Culture Code", Description:=""),
     Required(ErrorMessage:="Culture Code required"),
    StringLength(5, ErrorMessage:="Culture Code cannot be more than 5 characters")>
    Public Property CultureCode() As String
      Get
        Return GetProperty(CultureCodeProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(CultureCodeProperty, Value)
      End Set
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(LanguageIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.Language.Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "Language")
        Else
          Return String.Format("Blank {0}", "Language")
        End If
      Else
        Return Me.Language
      End If

    End Function

#End Region

#End Region

#Region " Validation Rules "

    Protected Overrides Sub AddBusinessRules()

      MyBase.AddBusinessRules()

      Me.BusinessRules.AddRule(New Singular.Rules.UniqueInCachedList(Of LanguageList, Language)({LanguageProperty})) 'server side rule
      Me.BusinessRules.AddRule(New Singular.Rules.UniqueInCachedList(Of LanguageList, Language)({CultureCodeProperty})) '
      With AddWebRule(LanguageProperty) 'checks Language Duplicates
        .JavascriptRuleCode = "var list = CtlError.Object.SInfo.ParentList();" & vbCrLf &
                              "for(var i = 0; i < list.length; i++) {" & vbCrLf &
                              "  if(list[i] != CtlError.Object && list[i].Language().toLowerCase().trim() == Value.toLowerCase().trim()) {" & vbCrLf &
                              "    CtlError.AddError('Language must be unique');" & vbCrLf &
                              "  }" & vbCrLf &
                              "}"
      End With

      With AddWebRule(CultureCodeProperty) 'checks Language Duplicates
        .JavascriptRuleCode = "var list = CtlError.Object.SInfo.ParentList();" & vbCrLf &
                              "for(var i = 0; i < list.length; i++) {" & vbCrLf &
                              "  if(list[i] != CtlError.Object && list[i].CultureCode().toLowerCase().trim() == Value.toLowerCase().trim()) {" & vbCrLf &
                              "    CtlError.AddError('Culture Code must be unique');" & vbCrLf &
                              "  }" & vbCrLf &
                              "}"
      End With

    End Sub

#End Region

#Region " Data Access & Factory Methods "

#Region " Common "

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewLanguage() method.

    End Sub

    Public Shared Function NewLanguage() As Language

      Return DataPortal.CreateChild(Of Language)()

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

    Friend Shared Function GetLanguage(dr As SafeDataReader) As Language

      Dim l As New Language()
      l.Fetch(dr)
      Return l

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(LanguageIDProperty, .GetInt32(0))
          LoadProperty(LanguageProperty, .GetString(1))
          LoadProperty(CultureCodeProperty, .GetString(2))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Friend Sub Insert()

      ' if we're not dirty then don't update the database
      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "InsProcs.insLanguage"

        DoInsertUpdateChild(cm)
      End Using

    End Sub

    Friend Sub Update()

      ' if we're not dirty then don't update the database
      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "UpdProcs.updLanguage"

        DoInsertUpdateChild(cm)
      End Using

    End Sub

    Protected Overrides Sub InsertUpdate(cm As SqlCommand)

      If Me.IsSelfDirty Then

        With cm
          .CommandType = CommandType.StoredProcedure

          Dim paramLanguageID As SqlParameter = .Parameters.Add("@LanguageID", SqlDbType.Int)
          paramLanguageID.Value = GetProperty(LanguageIDProperty)
          If Me.IsNew Then
            paramLanguageID.Direction = ParameterDirection.Output
          End If
          .Parameters.AddWithValue("@Language", GetProperty(LanguageProperty))
          .Parameters.AddWithValue("@CultureCode", GetProperty(CultureCodeProperty))

          .ExecuteNonQuery()

          If Me.IsNew Then
            LoadProperty(LanguageIDProperty, paramLanguageID.Value)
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
        cm.CommandText = "DelProcs.delLanguage"
        cm.CommandType = CommandType.StoredProcedure
        cm.Parameters.AddWithValue("@LanguageID", GetProperty(LanguageIDProperty))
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