' Generated 07 Sep 2015 11:15 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Investors

  <Serializable()> _
  Public Class InvestorBankDetailList
    Inherits CSBusinessListBase(Of InvestorBankDetailList, InvestorBankDetail)

#Region " Business Methods "
    
        Public Function GetItem(InvestorBankDetailID As Integer) As InvestorBankDetail

            For Each child As InvestorBankDetail In Me
                If child.InvestorBankDetailID = InvestorBankDetailID Then
                    Return child
                End If
            Next
            Return Nothing



        End Function


        Public Overrides Function ToString() As String

      Return "Investor Bank Details"

    End Function

#End Region

#Region " Data Access "

        <Serializable()>
        Public Class Criteria
            Inherits CriteriaBase(Of Criteria)

            Public InvestorID As Integer

            Public Sub New()

            End Sub
            Public Sub New(InvestorID)
                Me.InvestorID = InvestorID

            End Sub

        End Class

        Public Shared Function NewInvestorBankDetailList() As InvestorBankDetailList

            Return New InvestorBankDetailList()

        End Function

        Public Sub New()

      ' must have parameter-less constructor

    End Sub

        Public Shared Function GetInvestorBankDetailList() As InvestorBankDetailList

            Return DataPortal.Fetch(Of InvestorBankDetailList)(New Criteria())

        End Function

        Public Shared Function GetInvestorBankDetailList(InvestorID) As InvestorBankDetailList

            Return DataPortal.Fetch(Of InvestorBankDetailList)(New Criteria(InvestorID))

        End Function

        Private Sub Fetch(sdr As SafeDataReader)

            Me.RaiseListChangedEvents = False
            While sdr.Read
                Me.Add(InvestorBankDetail.GetInvestorBankDetail(sdr))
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
                        cm.CommandText = "GetProcs.getInvestorBankDetailList"
                        'cm.Parameters.AddWithValue("@InvestorID", Singular.Misc.ZeroNothingDBNull(crit.InvestorID))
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