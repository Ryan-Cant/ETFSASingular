Public Class CheckQueryScheduleProgram
  Inherits Singular.Service.ScheduleProgramBase

  Public Sub New()
    MyBase.New(9, "Check Query Program")
  End Sub

  Protected Overrides Function StartSchedule() As Boolean

    WriteProgress("Check Query Program Started")
    Return True

  End Function

  Protected Overrides Function StopSchedule() As Boolean
    WriteProgress("Check Query Program Stopped")
    Return True
  End Function

  Protected Overrides Sub TimeUp()


    'Dim sh As Singular.SaveHelper
    Dim FailedQueries As String = ""


    Try
      Dim CheckQueryList As Singular.CheckQueries.CheckQueryList = Singular.CheckQueries.CheckQueryList.GetCheckQueriesList()

      For Each cq As Singular.CheckQueries.CheckQuery In CheckQueryList
        If cq.Status = Singular.CheckQueries.CheckQueryStatus.Pending Then
          cq.Run()
          If cq.Status = Singular.CheckQueries.CheckQueryStatus.Failed Then
            FailedQueries += cq.Name & vbCrLf
          End If
        End If
      Next

      Dim EmailAddress As String = Singular.SystemSettings.GetSystemSetting(Of CSLib.SystemSettings.CorrespondenceSettings).EmailAddress

      If FailedQueries <> "" AndAlso EmailAddress <> "" Then
        Dim Email = Singular.Emails.Email.NewEmail
        With Email
          .ToEmailAddress = EmailAddress
          .Subject = "Failed Queries"
          .Body = "Good day," & vbCrLf & "Below please find failed Check Queries : " & vbCrLf & FailedQueries
          .TrySave(GetType(Singular.Emails.EmailList))

        End With

      End If

      'Dim Email = Singular.Emails.Email.NewEmail
      'With Email
      '  .ToEmailAddress = mEnrolment.Email
      '  .Subject = "Approved Successfully"
      '  .Body = PALib.Maintenance.CommunicationTypeList.GetCommunicationTypeList(CommonData.Enums.CommunicationTypes.ApprovalEmailTemplate).FirstOrDefault.EmailTemplate.Replace("<FirstName>", mEnrolment.FirstNames)
      '  .SendAndSave()

      'End With

    Catch ex As Exception
      WriteProgress(String.Format("Error trying to run Queries: {0}", Singular.Debug.RecurseExceptionMessage(ex)), ProgressType.Failure)
    End Try



  End Sub
End Class
