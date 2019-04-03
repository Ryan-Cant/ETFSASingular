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
  Public Class PortfolioTypeList
    Inherits CSBusinessListBase(Of PortfolioTypeList, PortfolioType)

#Region " Business Methods "

    Public Function GetItem(PortfolioTypeID As Integer) As PortfolioType

      For Each child As PortfolioType In Me
        If child.PortfolioTypeID = PortfolioTypeID Then
          Return child
        End If
      Next
      Return Nothing

    End Function

    Public Overrides Function ToString() As String

      Return "Portfolio Types"

    End Function

#End Region

#Region " Data Access "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public Sub New()


      End Sub

    End Class

#Region " Common "

    Public Shared Function NewPortfolioTypeList() As PortfolioTypeList

      Return New PortfolioTypeList()

    End Function

    Public Shared Sub BeginGetPortfolioTypeList(CallBack As EventHandler(Of DataPortalResult(Of PortfolioTypeList)))

      Dim dp As New DataPortal(Of PortfolioTypeList)()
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

    Public Shared Function GetPortfolioTypeList() As PortfolioTypeList

      Return DataPortal.Fetch(Of PortfolioTypeList)(New Criteria())

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      While sdr.Read
        Me.Add(PortfolioType.GetPortfolioType(sdr))
      End While
      Me.RaiseListChangedEvents = True

      Dim parent As PortfolioType = Nothing
      If sdr.NextResult() Then
        While sdr.Read
          If parent Is Nothing OrElse parent.PortfolioTypeID <> sdr.GetInt32(1) Then
            parent = Me.GetItem(sdr.GetInt32(1))
          End If
          parent.InstrumentPortfolioTypeList.RaiseListChangedEvents = False
          parent.InstrumentPortfolioTypeList.Add(InstrumentPortfolioType.GetInstrumentPortfolioType(sdr))
          parent.InstrumentPortfolioTypeList.RaiseListChangedEvents = True
        End While
      End If

      For Each child As PortfolioType In Me
        child.CheckRules()
        For Each InstrumentPortfolioType As InstrumentPortfolioType In child.InstrumentPortfolioTypeList
          InstrumentPortfolioType.CheckRules()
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
            cm.CommandText = "GetProcs.getPortfolioTypeList"
            Using sdr As New SafeDataReader(cm.ExecuteReader)
              Fetch(sdr)
            End Using
          End Using
        Finally
          cn.Close()
        End Try
      End Using

    End Sub

#End If

#End Region

#End Region

  End Class

End Namespace