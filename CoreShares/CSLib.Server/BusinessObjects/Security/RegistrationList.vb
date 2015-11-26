' Generated 03 Nov 2015 11:10 - Singular Systems Object Generator Version 2.2.677
Imports Csla
Imports Csla.Serialization
Imports Csla.Data
Imports System.ComponentModel
Imports System.ComponentModel.DataAnnotations
#If SILVERLIGHT = False Then
Imports System.Data.SqlClient
#End If

Namespace Security

    <Serializable()> _
    Public Class RegistrationList
        Inherits CSBusinessListBase(Of RegistrationList, Registration)

#Region " Business Methods "

        Public Function GetItem(RegistrationID As Integer) As Registration

            For Each child As Registration In Me
                If child.RegistrationID = RegistrationID Then
                    Return child
                End If
            Next
            Return Nothing

        End Function

        Public Overrides Function ToString() As String

            Return "Registrations"

        End Function

#End Region

#Region " Data Access "

        <Serializable()> _
        Public Class Criteria
            Inherits CriteriaBase(Of Criteria)

      Public GUID As Guid

      Public Sub New()


      End Sub

      Public Sub New(ByVal GUID As Guid)

        Me.GUID = GUID

      End Sub

        End Class

        Public Shared Function NewRegistrationList() As RegistrationList

            Return New RegistrationList()

        End Function

        Public Sub New()

            ' must have parameter-less constructor

        End Sub

        Public Shared Function GetRegistrationList() As RegistrationList

            Return DataPortal.Fetch(Of RegistrationList)(New Criteria())

    End Function

    Public Shared Function GetRegistrationList(ByVal guid As Guid) As RegistrationList

      Return DataPortal.Fetch(Of RegistrationList)(New Criteria(guid))

    End Function

        Private Sub Fetch(sdr As SafeDataReader)

            Me.RaiseListChangedEvents = False
            While sdr.Read
                Me.Add(Registration.GetRegistration(sdr))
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
                        cm.CommandText = "GetProcs.getRegistrationList"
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