'' Generated 17 Dec 2015 12:19 - Singular Systems Object Generator Version 2.2.677
'Imports Csla
'Imports Csla.Serialization
'Imports Csla.Data
'Imports System.ComponentModel
'Imports System.ComponentModel.DataAnnotations
'#If SILVERLIGHT = False Then
'Imports System.Data.SqlClient
'#End If

'Namespace Trades

'  <Serializable()> _
'  Public Class TradeRequestList
'    Inherits CSBusinessListBase(Of TradeRequestList, TradeRequest)

'#Region " Business Methods "

'    Public Function GetItem(TradeRequestID As Integer) As TradeRequest

'      For Each child As TradeRequest In Me
'        If child.TradeRequestID = TradeRequestID Then
'          Return child
'        End If
'      Next
'      Return Nothing

'    End Function


'    Public Function GetItem(guid As Guid) As TradeRequest

'      For Each child As TradeRequest In Me
'        If child.Guid = guid Then
'          Return child
'        End If
'      Next
'      Return Nothing

'    End Function

'    Public Overrides Function ToString() As String

'      Return "Trade Requests"

'    End Function

'#End Region

'#Region " Data Access "

'    <Serializable()> _
'    Public Class Criteria
'      Inherits CriteriaBase(Of Criteria)

'      Public GUID As Guid
'      Public InvestorID As Integer = 0
'      Public PortfolioID As Integer = 0
'      Public Submitted As Boolean? = Nothing
'      Public SwitchInd As Boolean? = Nothing

'      Public Sub New()


'      End Sub

'      Public Sub New(GUID)

'        Me.GUID = GUID

'      End Sub

'    End Class

'    Public Shared Function NewTradeRequestList() As TradeRequestList

'      Return New TradeRequestList()

'    End Function

'    Public Sub New()

'      ' must have parameter-less constructor

'    End Sub


'    Public Shared Function GetTradeRequestList() As TradeRequestList

'      Return DataPortal.Fetch(Of TradeRequestList)(New Criteria())

'    End Function

'    Public Shared Function GetTradeRequestList(PortfolioID As Integer, Optional Submitted As Boolean? = Nothing, Optional SwitchInd As Boolean? = Nothing) As TradeRequestList

'      Return DataPortal.Fetch(Of TradeRequestList)(New Criteria() With {.PortfolioID = PortfolioID, .Submitted = Submitted, .SwitchInd = SwitchInd})

'    End Function


'    Public Shared Function GetTradeRequestList(ByVal guid As Guid) As TradeRequestList

'      Return DataPortal.Fetch(Of TradeRequestList)(New Criteria(guid))

'    End Function

'    Private Sub Fetch(sdr As SafeDataReader)

'      Me.RaiseListChangedEvents = False
'      While sdr.Read
'        Me.Add(TradeRequest.GetTradeRequest(sdr))
'      End While
'      Me.RaiseListChangedEvents = True

'    End Sub

'    Protected Overrides Sub DataPortal_Fetch(criteria As Object)

'      Dim crit As Criteria = criteria
'      Using cn As New SqlConnection(Singular.Settings.ConnectionString)
'        cn.Open()
'        Try
'          Using cm As SqlCommand = cn.CreateCommand
'            cm.CommandType = CommandType.StoredProcedure
'            cm.CommandText = "GetProcs.getTradeRequestList"
'            If Singular.Misc.IsNullNothing(crit.InvestorID, True) Then
'              cm.Parameters.AddWithValue("@InvestorID", CSLib.Security.CSWebSecurity.CurrentIdentity.InvestorID)
'            Else
'              cm.Parameters.AddWithValue("@InvestorID", crit.InvestorID)
'            End If
'            If Not crit.GUID = Guid.Empty Then cm.Parameters.AddWithValue("@RecordUID", Singular.Misc.NothingDBNull(crit.GUID))
'            cm.Parameters.AddWithValue("@PortfolioID", Singular.Misc.ZeroNothingDBNull(crit.PortfolioID))
'            cm.Parameters.AddWithValue("@Submitted", Singular.Misc.NothingDBNull(crit.Submitted))
'            cm.Parameters.AddWithValue("@SwitchInd", Singular.Misc.NothingDBNull(crit.SwitchInd))


'            Using sdr As New SafeDataReader(cm.ExecuteReader)
'              Fetch(sdr)
'            End Using
'          End Using
'        Finally
'          cn.Close()
'        End Try
'      End Using

'    End Sub

'#End Region

'  End Class

'End Namespace