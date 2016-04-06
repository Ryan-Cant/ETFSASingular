Imports CSLib.HyphenVerification

Public Class HyphenScheduleProgram
  Inherits Singular.Service.ScheduleProgramBase

  Public Sub New()
    MyBase.New(5, "Hyphen Program")
  End Sub

  Protected Overrides Function StartSchedule() As Boolean
    WriteProgress("Hyphen Service Started")
    Return True
  End Function

  Protected Overrides Function StopSchedule() As Boolean
    WriteProgress("Hyphen Service Stopped")
    Return True
  End Function

  Protected Overrides Sub TimeUp()

    Dim list As HyphenVerificationList = HyphenVerificationList.GetHyphenVerificationList(False, Nothing)
    Dim obj As Singular.SaveHelper
    If list.Count > 0 Then
      WriteProgress(String.Format("Found {0} bank details to submit", list.Count))
      Try
        list.Verify()
      Catch ex As Exception
        WriteProgress(String.Format("Error during bank details query: {0}", Singular.Debug.RecurseExceptionMessage(ex)))
      Finally
        obj = list.TrySave
      End Try
      list = obj.SavedObject
      If obj.Success Then
        WriteProgress(String.Format("{0} bank details to submitted for verification", list.Where(Function(f) f.RequestSentDateTime.HasValue).Count))
      Else
        WriteProgress(String.Format("Error submitting: {0}", obj.ErrorText))
      End If
    End If

    list = HyphenVerificationList.GetHyphenVerificationList(Nothing, False)
    If list.Count > 0 Then
      WriteProgress(String.Format("Found {0} bank details to query", list.Count))
      Try
        list.Query()
      Catch ex As Exception
        WriteProgress(String.Format("Error during bank details query: {0}", Singular.Debug.RecurseExceptionMessage(ex)))
      Finally
        obj = list.TrySave
      End Try
      list = obj.SavedObject
      If obj.Success Then
        WriteProgress(String.Format("{0} bank details' status queried", list.Where(Function(f) f.ResponseDateTime.HasValue).Count))
      Else
        WriteProgress(String.Format("Error querying: {0}", obj.ErrorText))
      End If
    End If

  End Sub

End Class
