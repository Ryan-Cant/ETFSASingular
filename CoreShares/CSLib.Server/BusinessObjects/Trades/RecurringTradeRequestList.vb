' Generated 01 Mar 2016 14:28 - Singular Systems Object Generator Version 2.2.677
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
  Public Class RecurringTradeRequestList
    Inherits SingularBusinessListBase(Of RecurringTradeRequestList, RecurringTradeRequest)

#Region " Business Methods "

    Public Function GetItem(RecurringTradeRequestID As Integer) As RecurringTradeRequest

      For Each child As RecurringTradeRequest In Me
        If child.RecurringTradeRequestID = RecurringTradeRequestID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "Recurring Trade Requests"

    End Function

    Public Function GetRecurringTradeRequestDetail(RecurringTradeRequestDetailID As Integer) As RecurringTradeRequestDetail

      Dim obj As RecurringTradeRequestDetail = Nothing
      For Each parent As RecurringTradeRequest In Me
        obj = parent.RecurringTradeRequestDetailList.GetItem(RecurringTradeRequestDetailID)
        If obj IsNot Nothing Then
          Return obj
        End If
      Next
      Return Nothing

    End Function

    Public Sub MarkAllNew()

      For Each parent As RecurringTradeRequest In Me
        parent.MarkAsNew()
        parent.RecurringTradeRequestDetailList.MarkAllNew()
      Next

    End Sub

#End Region

#Region " Data Access "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public Submitted As Boolean? = Nothing
      Public PortfolioID As Integer? = Nothing
      Public InvestorID As Integer? = Nothing
      Public IsActive As Boolean? = Nothing

      Public Sub New()

      End Sub


    End Class

    Public Shared Function NewRecurringTradeRequestList() As RecurringTradeRequestList

      Return New RecurringTradeRequestList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub


    Public Shared Function GetUnsentRecurringTradeRequestList(Optional PortfolioID As Integer? = Nothing, Optional InvestorID As Integer? = Nothing) As RecurringTradeRequestList

      Return DataPortal.Fetch(Of RecurringTradeRequestList)(New Criteria() With {.Submitted = False, .PortfolioID = PortfolioID, .InvestorID = InvestorID})

    End Function

    Public Shared Function GetRecurringTradeRequestList(PortfolioID As Integer?, IsActive As Boolean, Optional InvestorID As Integer? = Nothing) As RecurringTradeRequestList

      Return DataPortal.Fetch(Of RecurringTradeRequestList)(New Criteria() With {.PortfolioID = PortfolioID, .IsActive = IsActive, .InvestorID = InvestorID})

    End Function

    Public Shared Function GetRecurringTradeRequestList() As RecurringTradeRequestList

      Return DataPortal.Fetch(Of RecurringTradeRequestList)(New Criteria())

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      While sdr.Read
        Me.Add(RecurringTradeRequest.GetRecurringTradeRequest(sdr))
      End While
      Me.RaiseListChangedEvents = True

      Dim parent As RecurringTradeRequest = Nothing
      If sdr.NextResult() Then
        While sdr.Read
          If parent Is Nothing OrElse parent.RecurringTradeRequestID <> sdr.GetInt32(1) Then
            parent = Me.GetItem(sdr.GetInt32(1))
          End If
          parent.RecurringTradeRequestDetailList.RaiseListChangedEvents = False
          parent.RecurringTradeRequestDetailList.Add(RecurringTradeRequestDetail.GetRecurringTradeRequestDetail(sdr))
          parent.RecurringTradeRequestDetailList.RaiseListChangedEvents = True
        End While
      End If


      For Each child As RecurringTradeRequest In Me
        child.CheckRules()
        For Each RecurringTradeRequestDetail As RecurringTradeRequestDetail In child.RecurringTradeRequestDetailList
          RecurringTradeRequestDetail.CheckRules()
        Next
      Next

    End Sub

    Protected Overrides Sub DataPortal_Fetch(criteria As Object)

      Dim crit As Criteria = criteria
      Using cn As New SqlConnection(Singular.Settings.ConnectionString)
        cn.Open()
        Try
          Using cm As SqlCommand = cn.CreateCommand
            cm.CommandType = CommandType.StoredProcedure
            cm.CommandText = "GetProcs.getRecurringTradeRequestList"
            If crit.InvestorID.HasValue Then cm.Parameters.AddWithValue("@InvestorID", crit.InvestorID.Value)
            If crit.PortfolioID.HasValue Then cm.Parameters.AddWithValue("@PortfolioID", crit.PortfolioID.Value)
            If crit.Submitted.HasValue Then cm.Parameters.AddWithValue("@Submitted", crit.Submitted.Value)
            If crit.IsActive.HasValue Then
              cm.Parameters.AddWithValue("@IsActive", crit.IsActive.Value)
              If cm.Parameters.Contains("@Submitted") Then
                cm.Parameters("@Submitted").Value = True
              Else
                cm.Parameters.AddWithValue("@Submitted", True)
              End If
            End If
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