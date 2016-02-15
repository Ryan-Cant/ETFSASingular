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
  Public Class UserCommentList
    Inherits CSBusinessListBase(Of UserCommentList, UserComment)

#Region " Business Methods "

    Public Function GetItem(UserCommertID As Integer) As UserComment

      For Each child As UserComment In Me
        If child.UserCommertID = UserCommertID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "User Comments"

    End Function

#End Region

#Region " Data Access "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public Property UserID As Object
      Public Property CommentDate As Date
      'Dim = Singular.Security.CurrentIdentity.UserID
      'Dim commentDate As Date = Date.Today
      Public Sub New(UserID As Integer, CommentDate As Date)
        Me.UserID = UserID
        Me.CommentDate = CommentDate

      End Sub



      Public Sub New()


      End Sub

    End Class

#Region " Common "

    Public Shared Function NewUserCommentList() As UserCommentList

      Return New UserCommentList()

    End Function

    Public Shared Sub BeginGetUserCommentList(CallBack As EventHandler(Of DataPortalResult(Of UserCommentList)))

      Dim dp As New DataPortal(Of UserCommentList)()
      AddHandler dp.FetchCompleted, CallBack
      dp.BeginFetch(New Criteria())

    End Sub

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

#End Region

#Region " Silverlight "

#If SILVERLIGHT Then

#End Region

#Region " .NET Data Access "

#Else

#End Region

#Region " .Net Data Access "

    Public Shared Function GetUserCommentList() As UserCommentList

      Return DataPortal.Fetch(Of UserCommentList)(New Criteria())

    End Function

    Public Shared Function GetUserCommentList(UserID As Integer, CommentDate As Date) As UserCommentList

      Return DataPortal.Fetch(Of UserCommentList)(New Criteria(UserID, CommentDate))

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      While sdr.Read
        Me.Add(UserComment.GetUserComment(sdr))
      End While
      Me.RaiseListChangedEvents = True

    End Sub

    Protected Overrides Sub DataPortal_Fetch(criteria As Object)

      Dim crit As Criteria = criteria
      Using cn As New SqlConnection(Singular.Settings.ConnectionString)
        cn.Open()
        Try
          Using cm As SqlCommand = cn.CreateCommand
            cm.CommandType = CommandType.StoredProcedure
            cm.CommandText = "GetProcs.getUserCommentList"
            cm.Parameters.AddWithValue("UserID", crit.UserID)
            cm.Parameters.AddWithValue("CommentDate", crit.CommentDate)
            Using sdr As New SafeDataReader(cm.ExecuteReader)
              Fetch(sdr)
            End Using
          End Using
        Finally
          cn.Close()
        End Try
      End Using

    End Sub

    Friend Sub Update()

      Me.RaiseListChangedEvents = False
      Try
        ' Loop through each deleted child object and call its Update() method
        For Each Child As UserComment In DeletedList
          Child.DeleteSelf()
        Next

        ' Then clear the list of deleted objects because they are truly gone now.
        DeletedList.Clear()

        ' Loop through each non-deleted child object and call its Update() method
        For Each Child As UserComment In Me
          If Child.IsNew Then
            Child.Insert()
          Else
            Child.Update()
          End If
        Next
      Finally
        Me.RaiseListChangedEvents = True
      End Try

    End Sub

    Protected Overrides Sub DataPortal_Update()

      UpdateTransactional(AddressOf Update)

    End Sub

#End If

#End Region

#End Region

  End Class

End Namespace