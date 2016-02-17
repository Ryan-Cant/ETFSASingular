' Generated 12 Feb 2016 12:29 - Singular Systems Object Generator Version 2.1.676
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace CallCentre

  <Serializable()> _
  Public Class UserComment
    Inherits CSBusinessBase(Of UserComment)

#Region " Properties and Methods "

#Region " Properties "

    Public Shared UserCommertIDProperty As PropertyInfo(Of Integer) = RegisterProperty(Of Integer)(Function(c) c.UserCommertID, "ID", 0)
    ''' <summary>
    ''' Gets the ID value
    ''' </summary>
    <Display(AutoGenerateField:=False), Key>
  Public ReadOnly Property UserCommertID() As Integer
      Get
        Return GetProperty(UserCommertIDProperty)
      End Get
    End Property

    Public Shared UserIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.UserID, "User", CSLib.Security.CSWebSecurity.CurrentIdentity.UserID)
    ''' <summary>
    ''' Gets and sets the User value
    ''' </summary>
    <Display(Name:="User", Description:="User who captured the comment.")>
    Public Property UserID() As Integer?
      Get
        Return GetProperty(UserIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(UserIDProperty, Value)
      End Set
    End Property

    Public Shared CallTypeIDProperty As PropertyInfo(Of Integer?) = RegisterProperty(Of Integer?)(Function(c) c.CallTypeID, "Call Type", Nothing)
    ''' <summary>
    ''' Gets and sets the Call Type value
    ''' </summary>
    <Display(Name:="Call Type", Description:="The type of the that a user has recorded in the DB"),
     Required(ErrorMessage:="Call Type required"), Singular.DataAnnotations.DropDownWeb(GetType(CallCentre.ROCallTypeList), valuemember:="CallTypeID")>
    Public Property CallTypeID() As Integer?
      Get
        Return GetProperty(CallTypeIDProperty)
      End Get
      Set(ByVal Value As Integer?)
        SetProperty(CallTypeIDProperty, Value)
      End Set
    End Property

    Public Shared CommentProperty As PropertyInfo(Of String) = RegisterProperty(Of String)(Function(c) c.Comment, "Comment", "")
    ''' <summary>
    ''' Gets and sets the Comment value
    ''' </summary>
    <Display(Name:="Comment", Description:="Comments that the User has Captured"),
    Required(ErrorMessage:="Comment required"), Singular.DataAnnotations.TextField(True),
    StringLength(1500, ErrorMessage:="Comment cannot be more than 1500 characters")>
    Public Property Comment() As String
      Get
        Return GetProperty(CommentProperty)
      End Get
      Set(ByVal Value As String)
        SetProperty(CommentProperty, Value)
      End Set
    End Property

    Public Shared CommentDateProperty As PropertyInfo(Of DateTime?) = RegisterProperty(Of DateTime?)(Function(c) c.CommentDate, "Comment Date", Date.Now)
    ''' <summary>
    ''' Gets and sets the Comment Date value
    ''' </summary>
    <Display(Name:="Comment Date", Description:="Date on which the comment was captured"),
    Required(ErrorMessage:="Comment Date required")>
  Public Property CommentDate As DateTime?
      Get
        Return GetProperty(CommentDateProperty)
      End Get
      Set(ByVal Value As DateTime?)
        SetProperty(CommentDateProperty, Value)
      End Set
    End Property

#End Region

#Region " Methods "

    Protected Overrides Function GetIdValue() As Object

      Return GetProperty(UserCommertIDProperty)

    End Function

    Public Overrides Function ToString() As String

      If Me.Comment.Length = 0 Then
        If Me.IsNew Then
          Return String.Format("New {0}", "User Comment")
        Else
          Return String.Format("Blank {0}", "User Comment")
        End If
      Else
        Return Me.Comment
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

#Region " Common "

    Protected Overrides Sub OnCreate()

      'This is called when a new object is created
      'Set any variables here, not in the constructor or NewUserComment() method.

    End Sub

    Public Shared Function NewUserComment() As UserComment

      Return DataPortal.CreateChild(Of UserComment)()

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

    Friend Shared Function GetUserComment(dr As SafeDataReader) As UserComment

      Dim u As New UserComment()
      u.Fetch(dr)
      Return u

    End Function

    Protected Sub Fetch(sdr As SafeDataReader)

      Using BypassPropertyChecks
        With sdr
          LoadProperty(UserCommertIDProperty, .GetInt32(0))
          LoadProperty(UserIDProperty, Singular.Misc.ZeroNothing(.GetInt32(1)))
          LoadProperty(CallTypeIDProperty, Singular.Misc.ZeroNothing(.GetInt32(2)))
          LoadProperty(CommentProperty, .GetString(3))
          LoadProperty(CommentDateProperty, .GetValue(4))
        End With
      End Using

      MarkAsChild()
      MarkOld()
      BusinessRules.CheckRules()

    End Sub

    Friend Sub Insert()

      ' if we're not dirty then don't update the database
      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "InsProcs.insUserComment"

        DoInsertUpdateChild(cm)
      End Using

    End Sub

    Friend Sub Update()

      ' if we're not dirty then don't update the database
      Using cm As SqlCommand = New SqlCommand
        cm.CommandText = "UpdProcs.updUserComment"

        DoInsertUpdateChild(cm)
      End Using

    End Sub

    Protected Overrides Sub InsertUpdate(cm As SqlCommand)

      If Me.IsSelfDirty Then

        With cm
          .CommandType = CommandType.StoredProcedure

          Dim paramUserCommertID As SqlParameter = .Parameters.Add("@UserCommertID", SqlDbType.Int)
          paramUserCommertID.Value = GetProperty(UserCommertIDProperty)
          If Me.IsNew Then
            paramUserCommertID.Direction = ParameterDirection.Output
          End If
          .Parameters.AddWithValue("@UserID", CSLib.Security.CSWebSecurity.CurrentIdentity.UserID)
          .Parameters.AddWithValue("@CallTypeID", GetProperty(CallTypeIDProperty))
          .Parameters.AddWithValue("@Comment", GetProperty(CommentProperty))
          '.Parameters.AddWithValue("@CommentDate", (New SmartDate(GetProperty(CommentDateProperty))).DBValue)

          .ExecuteNonQuery()

          If Me.IsNew Then
            LoadProperty(UserCommertIDProperty, paramUserCommertID.Value)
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
        cm.CommandText = "DelProcs.delUserComment"
        cm.CommandType = CommandType.StoredProcedure
        cm.Parameters.AddWithValue("@UserCommertID", GetProperty(UserCommertIDProperty))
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