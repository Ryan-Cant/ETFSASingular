' Generated 17 May 2016 12:26 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports MySql.Data.MySqlClient
#End If

Namespace Investors

  <Serializable()> _
  Public Class ROTransactionReportList
    Inherits SingularReadOnlyListBase(Of ROTransactionReportList, ROTransactionReport)

#Region " Business Methods "

    Private Property StartDate As Date
    Private Property EndDate As Date
    Private Property OpeningBalance As Decimal
    Private Property ClosingBalance As Decimal

    Public Function CalculateIRR(PolicyNo As String, EndDate As Date, ClosingBalance As Decimal) As Decimal

      Me.EndDate = EndDate
      Me.ClosingBalance = ClosingBalance
      Me.StartDate = Me.Min(Function(f) f.settlement_date).AddDays(-1)
      If Me.Count = 0 Then Return 0

      Dim MaxIterations As Integer = 10000

      Dim calc As New List(Of Tuple(Of Decimal, Decimal))
      Dim rate As Decimal = 0.5
      Dim delta As Decimal = -0.1
      Dim tolerance As Decimal = 0.00001
      Dim i As Integer = 0

      For i = 0 To MaxIterations - 1
        Dim f As Decimal = func(rate)
        If f = 0 Then Return rate
        calc.Add(New Tuple(Of Decimal, Decimal)(rate, f))
        If i = 0 Then
          rate += delta
          Continue For
        End If


        Dim f_dash As Decimal = (calc(i).Item2 - calc(i - 1).Item2) / (calc(i).Item1 - calc(i - 1).Item1)

        If Math.Abs(f_dash) <= tolerance Then Return rate

        rate = rate - f / f_dash

        'If i > 0 AndAlso (calc(i - 1) < 0 AndAlso calc(i) > 0 OrElse calc(i - 1) > 0 AndAlso calc(i) < 0) Then
        '  delta = -delta / 2
        'ElseIf i >= 2 AndAlso
        '  (calc(i) < 0 AndAlso calc(i - 1) < 0 AndAlso calc(i) < calc(i - 1) OrElse
        '  calc(i) > 0 AndAlso calc(i - 1) > 0 AndAlso calc(i) > calc(i - 1)) Then
        '  delta = -delta
        'ElseIf i > 0 AndAlso Math.Abs((calc(i - 1) - calc(i)) / calc(i)) < 0.1 Then
        '  'delta = delta * 2
        'End If
        'If delta + rate <= -1 Then delta = delta / 2
        'rate += delta
        'If Math.Abs(calc(i)) < tolerance OrElse rate = -1 Then Exit For
      Next
      Return rate

    End Function

    Private Function func(a As Decimal) As Decimal

      Dim OpeningBalance As Decimal = 0
      Dim amt As Decimal = -OpeningBalance / Math.Pow(1 + a, DateDiff(DateInterval.Day, StartDate, StartDate) / 365)
      For Each ROTransactionSummaryReport In Me
        amt += ROTransactionSummaryReport.amount / Math.Pow(1 + a, DateDiff(DateInterval.Day, StartDate, ROTransactionSummaryReport.settlement_date) / 365)
      Next
      amt += -ClosingBalance / Math.Pow(1 + a, DateDiff(DateInterval.Day, StartDate, EndDate) / 365)
      Return amt

    End Function

#End Region

#Region " Data Access "

    <Serializable()> _
    Public Class Criteria
      Inherits CriteriaBase(Of Criteria)

      Public Property IDNo As String = ""
      Public Property policy_no As String = ""

    End Class

    Public Shared Function NewROTransactionReportList() As ROTransactionReportList

      Return New ROTransactionReportList()

    End Function

    Public Sub New()

      ' must have parameter-less constructor

    End Sub

    Public Shared Function GetROTransactionReportList(IDNo As String, policy_no As String) As ROTransactionReportList

      Return DataPortal.Fetch(Of ROTransactionReportList)(New Criteria() With {.IDNo = IDNo, .policy_no = policy_no})

    End Function

    Private Sub Fetch(sdr As SafeDataReader)

      Me.RaiseListChangedEvents = False
      Me.IsReadOnly = False
      While sdr.Read
        Me.Add(ROTransactionReport.GetROTransactionReport(sdr))
      End While
      Me.IsReadOnly = True
      Me.RaiseListChangedEvents = True

    End Sub

    Protected Overrides Sub DataPortal_Fetch(criteria As Object)

      Dim crit As Criteria = criteria
      Using cn As New MySqlConnection(Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.GeneralSettings).MySQLReplicationDatabaseConnectionString)
        cn.Open()
        Try
          Using cm As MySqlCommand = cn.CreateCommand
						'cm.CommandType = CommandType.Text
						'cm.CommandText = MySqlEmbeddedResource.DefaultMySqlEmbeddedResource.GetString("ROTransactionReportList_Select.mysql")
						cm.CommandType = CommandType.StoredProcedure
						cm.CommandText = "GetROTransactionReportList"
						cm.Parameters.AddWithValue("pid_no", crit.IDNo)
						cm.Parameters.AddWithValue("ppolicy_no", crit.policy_no)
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