' Generated 03 Feb 2016 19:57 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Trades

  <Serializable()> _
  Public Class ROTradeRequestList
    Inherits CSReadOnlyListBase(Of ROTradeRequestList, ROTradeRequest)

#Region " Business Methods "

    Public Function GetItem(TradeRequestID As Integer) As ROTradeRequest

      For Each child As ROTradeRequest In Me
        If child.TradeRequestID = TradeRequestID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "RO Trade Requests"

    End Function

#End Region

#Region " Data Access "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public UserID As Integer
      Public Submitted As Boolean? = Nothing

      Public Sub New()


      End Sub

    End Class

    Public Shared Function NewROTradeRequestList() As ROTradeRequestList

      Return New ROTradeRequestList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

    Public Shared Function GetROTradeRequestList() As ROTradeRequestList

      Return DataPortal.Fetch(Of ROTradeRequestList)(New Criteria())

    End Function


    Public Shared Function GetROTradeRequestList(UserID As Integer, Optional Submitted As Boolean? = Nothing) As ROTradeRequestList

      Return DataPortal.Fetch(Of ROTradeRequestList)(New Criteria() With {.UserID = UserID, .Submitted = Submitted})

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      Me.IsReadOnly = False
      While sdr.Read
        Me.Add(ROTradeRequest.GetROTradeRequest(sdr))
      End While
      Me.IsReadOnly = True
      Me.RaiseListChangedEvents = True

    End Sub

    Protected Overrides Sub DataPortal_Fetch(criteria As Object)

      Dim crit As Criteria = criteria
      Using cn As New SqlConnection(Singular.Settings.ConnectionString)
        cn.Open()
        Try
          Using cm As SqlCommand = cn.CreateCommand
            cm.CommandType = CommandType.StoredProcedure
            cm.CommandText = "GetProcs.getROTradeRequestList"
            If crit.UserID = 0 Then
              cm.Parameters.AddWithValue("@UserID", Singular.Security.CurrentIdentity.UserID)
            Else
              cm.Parameters.AddWithValue("@UserID", crit.UserID)
            End If
            cm.Parameters.AddWithValue("@Submitted", Singular.Misc.NothingDBNull(crit.Submitted))


            Using sdr As New SafeDataReader(cm.ExecuteReader)
              Fetch(sdr)
            End Using
          End Using
        Finally
          cn.Close()
        End Try
      End Using

    End Sub

#End Region

  End Class

End Namespace