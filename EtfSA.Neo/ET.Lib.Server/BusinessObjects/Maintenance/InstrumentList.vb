' Generated 17 Dec 2015 10:04 - Singular Systems Object Generator Version 2.2.677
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
  Public Class InstrumentList
    Inherits ETBusinessListBase(Of InstrumentList, Instrument)

#Region " Business Methods "

    Public IndexByInstrumentCode As Dictionary(Of String, Instrument)

    Public Function GetItem(InstrumentID As Integer) As Instrument

      For Each child As Instrument In Me
        If child.InstrumentID = InstrumentID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Function GetItemByInstrumentCode(InstrumentCode As String) As Instrument

      For Each child As Instrument In Me
        If child.InstrumentCode = InstrumentCode Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Function GetItemByInstrumentName(InstrumentName As String) As Instrument

      For Each child As Instrument In Me
        If child.InstrumentName = InstrumentName Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "Instruments"

    End Function

#End Region

#Region " Data Access "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public InstrumentID As Integer = Nothing
      Public MoneyMarketInd As Boolean? = Nothing
      Public CashInd As Boolean? = Nothing
      Public OldInd As Boolean? = Nothing
      Public PortfolioTypeID As Integer = Nothing
      Public IsTradeable As Boolean? = Nothing
      Public InvestableTypeID As Integer? = Nothing

      Public Sub New()


      End Sub

    End Class

    Public Shared Function NewInstrumentList() As InstrumentList

      Return New InstrumentList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

    Public Shared Function GetInstrumentList() As InstrumentList

      Return DataPortal.Fetch(Of InstrumentList)(New Criteria())

    End Function

    Public Shared Function GetInstrumentList(InvestableType As Integer, IsTradeable As Boolean) As InstrumentList

      Return DataPortal.Fetch(Of InstrumentList)(New Criteria() With {.InvestableTypeID = InvestableType, .IsTradeable = IsTradeable})

    End Function

    Public Shared Function GetInstrumentList(Optional InstrumentID As Integer = Nothing, Optional MoneyMarketInd As Boolean? = Nothing,
                                             Optional CashInd As Boolean? = Nothing, Optional OldInd As Boolean? = Nothing, Optional PortfolioTypeID As Integer = Nothing,
                                             Optional IsTradeable As Boolean? = Nothing, Optional InvestableTypeID As Integer? = Nothing) As InstrumentList

      Return DataPortal.Fetch(Of InstrumentList)(New Criteria() With {.InstrumentID = InstrumentID, .MoneyMarketInd = MoneyMarketInd, .CashInd = CashInd, .OldInd = OldInd, .PortfolioTypeID = PortfolioTypeID, .IsTradeable = IsTradeable, .InvestableTypeID = InvestableTypeID})
    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      While sdr.Read
        Me.Add(Instrument.GetInstrument(sdr))
      End While
      Me.RaiseListChangedEvents = True

      IndexByInstrumentCode = Me.ToDictionary(Function(c) c.InstrumentCode)

    End Sub

    Protected Overrides Sub DataPortal_Fetch(criteria As Object)

      Dim crit As Criteria = criteria
      Using cn As New SqlConnection(Singular.Settings.ConnectionString)
        cn.Open()
        Try
          Using cm As SqlCommand = cn.CreateCommand
            cm.CommandType = CommandType.StoredProcedure
            cm.CommandText = "GetProcs.getInstrumentList"

            cm.Parameters.AddWithValue("@InstrumentID", Singular.Misc.ZeroNothingDBNull(crit.InstrumentID))
            cm.Parameters.AddWithValue("@MoneyMarketInd", Singular.Misc.NothingDBNull(crit.MoneyMarketInd))
            cm.Parameters.AddWithValue("@CashInd", Singular.Misc.NothingDBNull(crit.CashInd))
            cm.Parameters.AddWithValue("@OldInd", Singular.Misc.NothingDBNull(crit.OldInd))
            cm.Parameters.AddWithValue("@PortfolioTypeID", Singular.Misc.ZeroNothingDBNull(crit.PortfolioTypeID))
            cm.Parameters.AddWithValue("@IsTradeable", Singular.Misc.NothingDBNull(crit.IsTradeable))
            cm.Parameters.AddWithValue("@InvestableTypeID", Singular.Misc.NothingDBNull(crit.InvestableTypeID))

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