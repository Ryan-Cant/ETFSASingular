' Generated 09 Mar 2016 14:01 - Singular Systems Object Generator Version 2.2.677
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
  Public Class TradeBatchList
    Inherits CSBusinessListBase(Of TradeBatchList, TradeBatch)

#Region " Business Methods "

    Public Function GetItem(TradeBatchID As Integer) As TradeBatch

      For Each child As TradeBatch In Me
        If child.TradeBatchID = TradeBatchID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Function GetItem(guid As Guid) As TradeBatch

      For Each child As TradeBatch In Me
        If child.Guid = guid Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "Trade Batches"

    End Function

    Public Function GetTradeRequest(TradeRequestID As Integer) As TradeRequest

      Dim obj As TradeRequest = Nothing
      For Each parent As TradeBatch In Me
        obj = parent.TradeRequestList.GetItem(TradeRequestID)
        If obj IsNot Nothing Then
          Return obj
        End If
      Next
      Return Nothing

    End Function

#End Region

#Region " Data Access "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public GUID As Guid
      Public InvestorID As Integer = 0
      Public PortfolioID As Integer = 0
      Public Submitted As Boolean? = Nothing
      Public SwitchInd As Boolean? = Nothing

      Public TradeTypeID As Integer? = Nothing

      Public Sub New()


      End Sub

      Public Sub New(GUID)

        Me.GUID = GUID

      End Sub


    End Class

    Public Shared Function NewTradeBatchList() As TradeBatchList

      Return New TradeBatchList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

    Public Shared Function GetUnsentTradeBatchList(TradeTypeID As Integer) As TradeBatchList

      Return DataPortal.Fetch(Of TradeBatchList)(New Criteria() With {.TradeTypeID = TradeTypeID, .Submitted = False})

    End Function

    Public Shared Function GetTradeBatchList() As TradeBatchList

      Return DataPortal.Fetch(Of TradeBatchList)(New Criteria())

    End Function

    Public Shared Function GetTradeBatchList(ByVal guid As Guid) As TradeBatchList

      Return DataPortal.Fetch(Of TradeBatchList)(New Criteria(guid))

    End Function

    Public Shared Function GetTradeBatchList(PortfolioID As Integer, Optional Submitted As Boolean? = Nothing, Optional SwitchInd As Boolean? = Nothing) As TradeBatchList

      Return DataPortal.Fetch(Of TradeBatchList)(New Criteria() With {.PortfolioID = PortfolioID, .Submitted = Submitted, .SwitchInd = SwitchInd})

    End Function




    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      While sdr.Read
        Me.Add(TradeBatch.GetTradeBatch(sdr))
      End While
      Me.RaiseListChangedEvents = True

      Dim parent As TradeBatch = Nothing
      If sdr.NextResult() Then
        While sdr.Read
          If parent Is Nothing OrElse parent.TradeBatchID <> sdr.GetInt32(2) Then
            parent = Me.GetItem(sdr.GetInt32(2))
          End If
          parent.TradeRequestList.RaiseListChangedEvents = False
          parent.TradeRequestList.Add(TradeRequest.GetTradeRequest(sdr))
          parent.TradeRequestList.RaiseListChangedEvents = True
        End While
      End If


      For Each child As TradeBatch In Me
        child.CheckRules()
        For Each TradeRequest As TradeRequest In child.TradeRequestList
          TradeRequest.CheckRules()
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
            cm.CommandText = "GetProcs.getTradeBatchList"

            If crit.TradeTypeID.HasValue Then
              cm.Parameters.AddWithValue("@TradeTypeID", crit.TradeTypeID.Value)
              cm.Parameters.AddWithValue("@Submitted", False)
              cm.Parameters.AddWithValue("@InvestorID", DBNull.Value)
            Else
              If Singular.Misc.IsNullNothing(crit.InvestorID, True) Then
                cm.Parameters.AddWithValue("@InvestorID", CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)
              Else
                cm.Parameters.AddWithValue("@InvestorID", crit.InvestorID)
              End If
              If Not crit.GUID = Guid.Empty Then cm.Parameters.AddWithValue("@RecordUID", Singular.Misc.NothingDBNull(crit.GUID))
              cm.Parameters.AddWithValue("@PortfolioID", Singular.Misc.ZeroNothingDBNull(crit.PortfolioID))
              cm.Parameters.AddWithValue("@Submitted", Singular.Misc.NothingDBNull(crit.Submitted))
              cm.Parameters.AddWithValue("@SwitchInd", Singular.Misc.NothingDBNull(crit.SwitchInd))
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