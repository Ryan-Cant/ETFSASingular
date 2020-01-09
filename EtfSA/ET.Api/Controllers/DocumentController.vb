Imports System.IO
Imports System.Net
Imports System.Web.Http
Imports System.Net.Http
Imports System.Net.Http.Headers

Public Class DocumentController
  Inherits ApiController
  ''' <summary>
  ''' Inserts the supplied document and creates an Investor Document of Type ID Document
  ''' </summary>
  ''' <param name="Document"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  <HttpPost>
  Public Function InsertIDDocument(Document As Singular.Documents.Document) As APIResponse

    Dim Response As New APIResponse()
    Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)

    Try

      ''Check max file size is less than maximum allowed size (5BM)
      'If Document.Document.Length > 5242880 Then
      '  Throw New HttpException(HttpStatusCode.RequestEntityTooLarge, "File Too Large, file must be less than 5MB")
      'End If

      ''Verify file type against supported list, using binary file check for Mime type.
      'Dim MimeType = ETLib.MimeTypeHandler.getMimeFromFileBytes(Document.Document)
      'If Not ETLib.MimeTypeHandler.CheckAllowedFileType(MimeType) Then
      '  Throw New HttpException(HttpStatusCode.UnsupportedMediaType, "File type not supported, please upload a file from the supported file list.")
      'End If


      ' First Save Document
      Dim Doc = Document.Save
      If Not IsNothing(Doc) Then


        Dim InvestorDocument = ETLib.Investors.InvestorDocument.NewInvestorDocument
        InvestorDocument.DocumentID = Doc.DocumentID
        InvestorDocument.DocumentTypeID = 1 ' ID

        With InvestorDocument.TrySave(GetType(ETLib.Investors.InvestorDocumentList))
          Response.Success = .Success
          Response.GUID = InvestorDocument.Guid
          If Not .Success Then
            If .Error IsNot Nothing Then
              Throw .Error
            End If

            APIHelpers.BuildErrorLists(ApiErrorList, InvestorDocument)
            Response.APIValidationMessageList = ApiErrorList

          Else
            ' Verify Document using This Is Me Method
            Singular.SystemSettings.ResetSettings(Of ETLib.SystemSettings.CodeFuncAPISettings)()
            If Not Singular.SystemSettings.GetSystemSetting(Of ETLib.SystemSettings.CodeFuncAPISettings).BypassFicaSubmit Then
              Try
                ETLib.Integration.InvestorIntegration.VerifyFicaDocument(Doc, 1)
              Catch ex As Exception
                Throw New HttpException(HttpStatusCode.InternalServerError, "Automated FICA Verification Failed: Please Contact the call center for manual document verification.")
              End Try
            End If

          End If
        End With

      Else
        Throw New HttpException(HttpStatusCode.NotFound, "Document Not Found")
      End If


    Catch ex As Exception
      If TypeOf ex Is HttpException Then
        Throw ex
      Else
        Throw New HttpException(HttpStatusCode.InternalServerError, "Document Failed to save")
      End If
    End Try

    Return Response

  End Function

  <HttpGet>
  <AllowAnonymous>
  Public Function GetImage(DocumentID As Integer) As HttpResponseMessage

    Dim Image = Singular.Documents.Document.GetDocument(DocumentID)
    Dim ImageStream = New MemoryStream(Image.Document)

    Dim result As New HttpResponseMessage(HttpStatusCode.OK)
    result.Content = New StreamContent(ImageStream)
    result.Content.Headers.ContentType = New Headers.MediaTypeHeaderValue(Singular.Web.WebServices.FileDownloadHandler.GetMimeType(Image.DocumentName))
    result.Headers.CacheControl = New CacheControlHeaderValue()
    result.Headers.CacheControl.Public = True
    result.Headers.CacheControl.MaxAge = TimeSpan.FromDays(180)

    Return result

  End Function

  ''' <summary>
  ''' Inserts the supplied document and creates an Investor Document of Type Proof of Residence Document
  ''' </summary>
  ''' <param name="Document"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  <HttpPost>
  Public Function InsertPoRDocument(Document As Singular.Documents.Document) As APIResponse

    Dim Response As New APIResponse()
    Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)

    Try

      ''Check max file size is less than maximum allowed size (5BM)
      'If Document.Document.Length > 5242880 Then
      '  Throw New HttpException(HttpStatusCode.RequestEntityTooLarge, "File Too Large, file must be less than 5MB")
      'End If

      ''Verify file type against supported list, using binary file check for Mime type.
      'Dim MimeType = ETLib.MimeTypeHandler.getMimeFromFileBytes(Document.Document)
      'If Not ETLib.MimeTypeHandler.CheckAllowedFileType(MimeType) Then
      '  Throw New HttpException(HttpStatusCode.UnsupportedMediaType, "File type not supported, please upload a file from the supported file list.")
      'End If

      ' First Save Document
      Dim Doc = Document.Save
      If Not IsNothing(Doc) Then

        Dim InvestorDocument = ETLib.Investors.InvestorDocument.NewInvestorDocument
        InvestorDocument.DocumentID = Doc.DocumentID
        InvestorDocument.DocumentTypeID = 2 ' ID

        With InvestorDocument.TrySave(GetType(ETLib.Investors.InvestorDocumentList))
          Response.Success = .Success
          Response.GUID = InvestorDocument.Guid
          If Not .Success Then
            If .Error IsNot Nothing Then
              Throw .Error
            End If

            APIHelpers.BuildErrorLists(ApiErrorList, InvestorDocument)
            Response.APIValidationMessageList = ApiErrorList
          Else
            ' Verify Document using This Is Me Method
            Singular.SystemSettings.ResetSettings(Of ETLib.SystemSettings.CodeFuncAPISettings)()
            If Not Singular.SystemSettings.GetSystemSetting(Of ETLib.SystemSettings.CodeFuncAPISettings).BypassFicaSubmit Then
              Try
                ETLib.Integration.InvestorIntegration.VerifyFicaDocument(Doc, 2)
              Catch ex As Exception
                Throw New HttpException(HttpStatusCode.InternalServerError, "Automated FICA Verification Failed: Please Contact the call center for manual document verification.")
              End Try
            End If
          End If
        End With

      Else

      End If


    Catch ex As Exception
      If TypeOf ex Is HttpException Then
        Throw ex
      Else
        Throw New HttpException(HttpStatusCode.InternalServerError, "Document Failed to save")
      End If
    End Try

    Return Response

  End Function

  ''' <summary>
  ''' Inserts the supplied document and creates an Investor Document of Type Tax Document
  ''' </summary>
  ''' <param name="Document"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  <HttpPost>
  Public Function InsertTaxDocument(Document As Singular.Documents.Document) As APIResponse

    Dim Response As New APIResponse()
    Dim ApiErrorList As List(Of APIValidationMessage) = New List(Of APIValidationMessage)

    Try

      ' First Save Document
      Dim Doc = Document.Save
      If Not IsNothing(Doc) Then

        Dim InvestorDocument = ETLib.Investors.InvestorDocument.NewInvestorDocument
        InvestorDocument.DocumentID = Doc.DocumentID
        InvestorDocument.DocumentTypeID = 5 ' ID

        With InvestorDocument.TrySave(GetType(ETLib.Investors.InvestorDocumentList))
          Response.Success = .Success
          Response.GUID = InvestorDocument.Guid
          If Not .Success Then
            If .Error IsNot Nothing Then
              Throw .Error
            End If

            APIHelpers.BuildErrorLists(ApiErrorList, InvestorDocument)
            Response.APIValidationMessageList = ApiErrorList
          Else
            ' Verify Document using This Is Me Method
            Singular.SystemSettings.ResetSettings(Of ETLib.SystemSettings.CodeFuncAPISettings)()
            If Not Singular.SystemSettings.GetSystemSetting(Of ETLib.SystemSettings.CodeFuncAPISettings).BypassFicaSubmit Then
              Try
                ETLib.Integration.InvestorIntegration.VerifyFicaDocument(Doc, 2)
              Catch ex As Exception
                Throw New HttpException(HttpStatusCode.InternalServerError, "Tax document upload failed.")
              End Try
            End If
          End If
        End With

      Else

      End If


    Catch ex As Exception
      If TypeOf ex Is HttpException Then
        Throw ex
      Else
        Throw New HttpException(HttpStatusCode.InternalServerError, "Document Failed to save")
      End If
    End Try

    Return Response

  End Function

  ' ''' <summary>
  ' ''' Returns the Document of a Specified DocumentID
  ' ''' </summary>
  ' ''' <returns></returns>
  ' ''' <remarks></remarks>
  'Public Function GetDocument(DocumentID As Integer) As System.Net.Http.HttpResponseMessage 'Singular.Documents.Document

  '  Dim Document = Singular.Documents.Document.GetDocument(DocumentID)

  '  Return Request.CreateResponse(HttpStatusCode.OK, Document, New FileMediaFormatter())
  'End Function


  ''' <summary>
  ''' Returns Maintenance Document  of a specific Type ID
  ''' </summary>
  ''' <returns></returns>
  ''' <remarks></remarks>
  <AllowAnonymous>
  Public Function GetMaintenanceDocument(MaintanaceDocumentTypeID As Integer) As System.Net.Http.HttpResponseMessage

    Dim MaintenanceDocumentList = ETLib.Maintenance.MaintenanceDocumentList.GetMaintenanceDocumentList()
    Dim MaintDoc = MaintenanceDocumentList.GetItemByMaintenanceDocumentTypeID(MaintanaceDocumentTypeID)

    ' --------------For testing --------------------------
    Dim doc As Singular.Documents.Document
    doc = Singular.Documents.Document.GetDocument(MaintDoc.DocumentID)


    If doc Is Nothing Then
      Throw New HttpException(410, "Maintenance document not found for MaintenanceDocumentTypeID " & MaintanaceDocumentTypeID & ".")
    End If

    Return Request.CreateResponse(HttpStatusCode.OK, doc, New FileMediaFormatter())

  End Function

End Class
