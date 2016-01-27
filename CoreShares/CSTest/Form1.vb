Imports System
Imports System.Linq
Imports System.Text
Imports System.Windows.Forms
Imports System.IO
Imports System.Net
Imports Newtonsoft.Json.Linq
Imports System.Net.Security
Imports System.Security.Cryptography.X509Certificates
Imports System.ServiceModel
Imports System.Web.Http
Imports System.Object
Imports Newtonsoft.Json

Public Class Form1

  Private JsonToken As String = "" 'Set to the result of the Login call

  Private ReadOnly Property BaseURI As String
    Get
      'Return "https://196.22.176.250/CoreSharesAPI/api/" ' OLD!!!!!
      'Return "http://196.28.41.18/api/"
      'Return "http://192.168.16.5/api/"
      Return "http://localhost:49534/api/" 'Plus Controller/ plus parameters
      'Return "http://localhost/api/" 'Plus Controller/ plus parameters
    End Get
  End Property

#Region " Security and Excpetions "

  Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

    Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Security/Login?UserName=" + TextBox1.Text + "&Password=" + TextBox2.Text), HttpWebRequest)
    httpWebRequest.ContentType = "application/json"
    httpWebRequest.Method = "POST"

    Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

      streamWriter.Write(False)
      streamWriter.Flush()
      streamWriter.Close()

    End Using

    Try

      TestUtils.OverrideCertificateValidation()

      Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
      Using streamReader = New StreamReader(httpResponse.GetResponseStream())
        Dim result = streamReader.ReadToEnd()
        JsonToken = result
        TextBox4.Text = result
      End Using
    Catch ex As Exception
      MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error")
    End Try




  End Sub

  Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

    Dim GUID As Guid
    GUID = GUID.NewGuid()

    Dim register As New CSWeb.Api.Models.Registration() With {
      .Guid = GUID,
      .FirstName = tbFirstname.Text,
      .Surname = tbSurname.Text,
      .EmailAddress = tbEmail.Text,
      .Password = tbPassword.Text
      }

    'Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Security?GUID=" + GUID.ToString + "&FirstName=" + tbFirstname.Text + "&Surname=" + tbSurname.Text + "&EmailAddress=" + tbEmail.Text + "&CellNo=" + tbCellNo.Text + "&ThrowError=" + ThorwExcpetion), HttpWebRequest)\Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Security?GUID=" + GUID.ToString + "&FirstName=" + tbFirstname.Text + "&Surname=" + tbSurname.Text + "&EmailAddress=" + tbEmail.Text + "&CellNo=" + tbCellNo.Text + "&ThrowError=" + ThorwExcpetion), HttpWebRequest)\
    Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Security/Register"), HttpWebRequest)
    httpWebRequest.ContentType = "application/json"
    httpWebRequest.Method = "POST"

    Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

      streamWriter.Write(CSWeb.Api.Models.Helpers.Serialize(register))
      streamWriter.Flush()
      streamWriter.Close()

    End Using
    Try

      TestUtils.OverrideCertificateValidation()

      Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
      Using streamReader = New StreamReader(httpResponse.GetResponseStream())
        Dim result = streamReader.ReadToEnd()
        tbRegGuid.Text = GUID.ToString
        MessageBox.Show(result)
      End Using
    Catch ex As Exception
      MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error")
    End Try

  End Sub

  Private Sub btThrowException_Click(sender As Object, e As EventArgs) Handles btThrowException.Click


    Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Security/ThrowException?ThrowEx=TRUE"), HttpWebRequest)
    httpWebRequest.ContentType = "application/json"
    httpWebRequest.Method = "POST"

    Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

      streamWriter.Write(False)
      streamWriter.Flush()
      streamWriter.Close()

    End Using
    Try

      TestUtils.OverrideCertificateValidation()

      Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
      Using streamReader = New StreamReader(httpResponse.GetResponseStream())
        Dim result = streamReader.ReadToEnd()
        MessageBox.Show(result)
      End Using
    Catch ex As Exception
      Using sr As New StreamReader(CType(ex, WebException).Response.GetResponseStream())
        Dim err = sr.ReadToEnd()
        MessageBox.Show(err)
      End Using
      'MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error")
    End Try

  End Sub

#End Region

#Region " FICA "

  Private Sub btSubmitDoc_Click(sender As Object, e As EventArgs) Handles btSubmitDoc.Click

    Dim Path As String
    Path = "C:\test.txt"

    Dim FileBytes As Byte()
    FileBytes = File.ReadAllBytes(Path)

    Dim FileName As String
    FileName = "Test"

    If JsonToken <> "" Then

      Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Document/InsertDocument"), HttpWebRequest)
      httpWebRequest.ContentType = "application/octet-stream"

      Dim root As JToken = JObject.Parse(JsonToken)
      Dim Token As JToken = root("AuthToken")
      Dim ExpireDate As JToken = root("ExpiryDate")

      httpWebRequest.Headers.Set("Token", Token.ToString)
      httpWebRequest.Headers.Set("X_FILENAME", "c:\test.txt")

      httpWebRequest.Method = "POST"
      httpWebRequest.ContentLength = FileBytes.Length


      Dim str = httpWebRequest.GetRequestStream()
      str.Write(FileBytes, 0, FileBytes.Length)


      Try

        TestUtils.OverrideCertificateValidation()

        Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
        Using streamReader = New StreamReader(httpResponse.GetResponseStream())
          Dim result = streamReader.ReadToEnd()
          MessageBox.Show(result)
        End Using
      Catch ex As Exception
        Using sr As New StreamReader(CType(ex, WebException).Response.GetResponseStream())
          Dim err = sr.ReadToEnd()
          MessageBox.Show(err)
        End Using
      End Try

    Else
      MessageBox.Show("Please Login first")
    End If

  End Sub

  'Private Sub btnGetDocument_Click(sender As Object, e As EventArgs) Handles btnGetDocumentList.Click

  '  If JsonToken <> "" Then

  '    Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Document/GetDocument?DocumentID=3"), HttpWebRequest)
  '    httpWebRequest.ContentType = "application/octet-stream"

  '    Dim root As JToken = JObject.Parse(JsonToken)
  '    Dim Token As JToken = root("AuthToken")
  '    httpWebRequest.Headers.Set("Token", Token.ToString)

  '    httpWebRequest.Method = "GET"

  '    Try

  '      TestUtils.OverrideCertificateValidation()

  '      Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
  '      Using streamReader = New StreamReader(httpResponse.GetResponseStream())
  '        Dim result = streamReader.ReadToEnd()
  '        MessageBox.Show(result)
  '      End Using
  '    Catch ex As Exception
  '      Using sr As New StreamReader(CType(ex, WebException).Response.GetResponseStream())
  '        Dim err = sr.ReadToEnd()
  '        MessageBox.Show(err)
  '      End Using
  '    End Try

  '  Else
  '    MessageBox.Show("Please Login first")
  '  End If

  'End Sub

  Private Sub btnGetDocumentList_Click(sender As Object, e As EventArgs) Handles btnGetDocumentList.Click

    If LoggedIn() Then

      GetList("InvestorDocument", "GetInvestorDocumentList")

      'Dim Portfolio = JsonConvert.DeserializeObject(Of CSWeb.Api.Models.Portfolio)(jsonResult)
      '' Set Fields Here
      'With Portfolio
      '  lbInvestorID.Text &= .InvestorID
      '  tbPortfolioTypeID.Text = .PortfolioTypeID
      '  dtpTermsAcceptedDate.Value = .TermsAcceptedDate
      '  cbPrimary.Checked = .PrimaryInd
      '  'tbInvestorSurname.Text = .Surname
      'End With

    End If

  End Sub

  Private Sub btSaveDoc_Click(sender As Object, e As EventArgs) Handles btSaveDoc.Click
    If JsonToken <> "" Then

      'Dim GUID As Guid

      'GUID = GUID.NewGuid()


      Dim InvestorDocument As New CSWeb.Api.Models.InvestorDocument() With {
      .DocumentID = tbDocumentID.Text,
      .DocumentTypeID = tbDocumentTypeID.Text
      }


      Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "InvestorDocument/PostInvestorDocument"), HttpWebRequest)
      httpWebRequest.ContentType = "application/json"

      Dim root As JToken = JObject.Parse(JsonToken)
      Dim Token As JToken = root("AuthToken")
      Dim ExpireDate As JToken = root("ExpiryDate")

      httpWebRequest.Headers.Set("Token", Token.ToString)
      httpWebRequest.Method = "POST"

      Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

        streamWriter.Write(CSWeb.Api.Models.Helpers.Serialize(InvestorDocument))
        streamWriter.Flush()
        streamWriter.Close()

      End Using
      Try

        TestUtils.OverrideCertificateValidation()

        Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
        Using streamReader = New StreamReader(httpResponse.GetResponseStream())
          Dim result = streamReader.ReadToEnd()
          MessageBox.Show(result)
        End Using
      Catch ex As Exception
        Using sr As New StreamReader(CType(ex, WebException).Response.GetResponseStream())
          Dim err = sr.ReadToEnd()
          MessageBox.Show(err)
        End Using
      End Try

    Else
      MessageBox.Show("Please Login first")
    End If

  End Sub




#End Region

#Region " Portfolios "


  Private Sub btGetPortfolio_Click(sender As Object, e As EventArgs) Handles btGetPortfolio.Click

    If LoggedIn() Then

      Dim jsonResult = GetItem("Portfolio", "GetPortfolio", tbPortfolioGUID.Text)

      If jsonResult IsNot Nothing Then

        Dim Portfolio = JsonConvert.DeserializeObject(Of CSWeb.Api.Models.Portfolio)(jsonResult)
        ' Set Fields Here
        With Portfolio
          lbInvestorID.Text = "InvestorID: " & .InvestorID
          tbInvestorBankDetailID.Text = .InvestorBankDetailID
          tbPortfolioTypeID.Text = .PortfolioTypeID
          dtpTermsAcceptedDate.Value = .TermsAcceptedDate
          cbPrimary.Checked = .PrimaryInd
          'tbInvestorSurname.Text = .Surname
        End With

      End If

    End If

  End Sub

  Private Sub btGetPortfolioList_Click(sender As Object, e As EventArgs) Handles btGetPortfolioList.Click

    If LoggedIn() Then

      GetList("Portfolio", "GetPortfolioList")

    End If

  End Sub

  Private Sub btAddPortfolio_Click(sender As Object, e As EventArgs) Handles btAddPortfolio.Click
    If LoggedIn() Then

      'Dim GUID As Guid
      'GUID = GUID.NewGuid()

      Dim Portfolio As New CSWeb.Api.Models.Portfolio() With {
        .InvestorBankDetailID = tbInvestorBankDetailID.Text,
        .PortfolioTypeID = tbPortfolioTypeID.Text,
        .TermsAcceptedDate = dtpTermsAcceptedDate.Value,
        .PrimaryInd = cbPrimary.Checked
      }
      '.Guid = GUID,
      '.InvestorID = tbInvestorID.Text,

      Post("Portfolio", "PostPortfolio", Portfolio)

      'Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Portfolio/PostPortfolio"), HttpWebRequest)
      'httpWebRequest.ContentType = "application/json"

      'Dim root As JToken = JObject.Parse(JsonToken)
      'Dim Token As JToken = root("AuthToken")
      'Dim ExpireDate As JToken = root("ExpiryDate")

      'httpWebRequest.Headers.Set("Token", Token.ToString)
      'httpWebRequest.Method = "POST"

      'Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

      '  streamWriter.Write(CSWeb.Api.Models.Helpers.Serialize(Portfolio))
      '  streamWriter.Flush()
      '  streamWriter.Close()

      'End Using
      'Try

      '  TestUtils.OverrideCertificateValidation()

      '  Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
      '  Using streamReader = New StreamReader(httpResponse.GetResponseStream())
      '    Dim result = streamReader.ReadToEnd()
      '    MessageBox.Show(result)
      '  End Using
      'Catch ex As Exception
      '  Using sr As New StreamReader(CType(ex, WebException).Response.GetResponseStream())
      '    Dim err = sr.ReadToEnd()
      '    MessageBox.Show(err)
      '  End Using
      'End Try

    End If

  End Sub

  Private Sub btUpdatePortfolio_Click(sender As Object, e As EventArgs) Handles btUpdatePortfolio.Click

    If LoggedIn() Then

      Dim Portfolio As New CSWeb.Api.Models.Portfolio() With {
        .TermsAcceptedDate = dtpTermsAcceptedDate.Value
      }

      Put("Portfolio", "PutPortfolio", Portfolio, tbPortfolioGUID.Text)

      'Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Portfolio/PutPortfolio?guidString=" + tbPortfolioGUID.Text), HttpWebRequest)
      'httpWebRequest.ContentType = "application/json"

      'Dim root As JToken = JObject.Parse(JsonToken)
      'Dim Token As JToken = root("AuthToken")
      'Dim ExpireDate As JToken = root("ExpiryDate")

      'httpWebRequest.Headers.Set("Token", Token.ToString)
      ''httpWebRequest.Headers.Set("FileName", Filename)
      'httpWebRequest.Method = "PUT"

      'Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

      '  streamWriter.Write(CSWeb.Api.Models.Helpers.Serialize(Portfolio))
      '  streamWriter.Flush()
      '  streamWriter.Close()

      'End Using
      'Try

      '  'TestUtils.OverrideCertificateValidation()

      '  Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
      '  Using streamReader = New StreamReader(httpResponse.GetResponseStream())
      '    Dim result = streamReader.ReadToEnd()
      '    MessageBox.Show(result)
      '  End Using
      'Catch ex As Exception
      '  Using sr As New StreamReader(CType(ex, WebException).Response.GetResponseStream())
      '    Dim err = sr.ReadToEnd()
      '    MessageBox.Show(err)
      '  End Using
      'End Try

    End If

  End Sub


#End Region

#Region " Trade Requests "

  Private Sub btGetTradeRequest_Click(sender As Object, e As EventArgs) Handles btGetTradeRequest.Click

    If LoggedIn() Then

      'getstuff("InvestorDetails", TextBox5.Text)
      Dim jsonResult = GetItem("TradeRequest", "GetTradeRequest", tbTradeRequestGUID.Text)

      If jsonResult IsNot Nothing Then

        Dim TradeRequest = JsonConvert.DeserializeObject(Of CSWeb.Api.Models.TradeRequest)(jsonResult)
        ' Set Fields Here
        With TradeRequest
          tbInstrumentID.Text = .InstrumentID
          tbTradeTypeID.Text = .TradeTypeID
          tbPortfolioID.Text = .PortfolioID
          dtpRequestDateTime.Value = .RequestDateTime
          tbNoOfUnits.Text = .NoOfUnits
          tbAmount.Text = .Amount
          dtpSubmittedDateTime.Value = .SubmittedDateTime

        End With

      End If

      '  MessageBox.Show(jsonResult)

      'Catch ex As Exception
      '  Dim response As System.Net.HttpWebResponse = CType(ex, WebException).Response
      '  Using sr As New StreamReader(CType(ex, WebException).Response.GetResponseStream())
      '    Dim err = sr.ReadToEnd()
      '    MessageBox.Show(err)
      '  End Using
      'End Try
    End If

  End Sub

  Private Sub btGetTradeRequestList_Click(sender As Object, e As EventArgs) Handles btGetTradeRequestList.Click

    If LoggedIn() Then

      GetList("TradeRequest", "GetTradeRequestList")

    End If

  End Sub

  Private Sub btAddTradeRequest_Click(sender As Object, e As EventArgs) Handles btAddTradeRequest.Click

    If LoggedIn() Then
      'If JsonToken <> "" Then

      'Dim GUID As Guid
      'GUID = GUID.NewGuid()


      '.InstrumentID = IIf(tbInstrumentID.Text = "", Nothing, tbInstrumentID.Text),
      Dim TradeRequest As New CSWeb.Api.Models.TradeRequest() With {
      .TradeTypeID = tbTradeTypeID.Text,
      .PortfolioID = tbPortfolioID.Text,
      .RequestDateTime = dtpRequestDateTime.Value,
      .NoOfUnits = tbNoOfUnits.Text,
      .Amount = tbAmount.Text,
      .SubmittedDateTime = dtpSubmittedDateTime.Value
      }
      '.Guid = GUID,

      Post("TradeRequest", "PostTradeRequest", TradeRequest)

      '  Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "TradeRequest/PostTradeRequest"), HttpWebRequest)
      '  httpWebRequest.ContentType = "application/json"

      '  Dim root As JToken = JObject.Parse(JsonToken)
      '  Dim Token As JToken = root("AuthToken")
      '  Dim ExpireDate As JToken = root("ExpiryDate")

      '  httpWebRequest.Headers.Set("Token", Token.ToString)
      '  httpWebRequest.Method = "POST"

      '  Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

      '    streamWriter.Write(CSWeb.Api.Models.Helpers.Serialize(TradeRequest))
      '    streamWriter.Flush()
      '    streamWriter.Close()

      '  End Using
      '  Try

      '    TestUtils.OverrideCertificateValidation()

      '    Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
      '    Using streamReader = New StreamReader(httpResponse.GetResponseStream())
      '      Dim result = streamReader.ReadToEnd()
      '      MessageBox.Show(result)
      '    End Using
      '  Catch ex As Exception
      '    Using sr As New StreamReader(CType(ex, WebException).Response.GetResponseStream())
      '      Dim err = sr.ReadToEnd()
      '      MessageBox.Show(err)
      '    End Using
      '  End Try

      'Else
      '  MessageBox.Show("Please Login first")
    End If

  End Sub


#End Region

#Region " Investors "


  'Private Sub btAddInvestor_Click(sender As Object, e As EventArgs)

  '  If LoggedIn() Then

  '    Dim GUID As Guid
  '    GUID = GUID.NewGuid()
  '    Dim UserID As Integer
  '    If tbInvestorUserID.Text.Length > 0 Then
  '      UserID = tbInvestorUserID.Text
  '    End If


  '    Dim investor As New CSWeb.Api.Models.Investor() With {
  '      .Guid = GUID,
  '      .UserID = UserID,
  '      .FirstName = tbInvestorFirstname.Text,
  '      .Surname = tbInvestorSurname.Text,
  '      .EmailAddress = tbInvestorEmail.Text,
  '      .CellNo = tbInvestorCellNo.Text,
  '      .IDNo = tbInvestorIDNo.Text,
  '      .TaxNumber = tbTaxNumber.Text,
  '      .AddressLine1 = tbAddressLine1.Text,
  '      .AddressLine2 = tbAddressLine2.Text,
  '      .PostalCode = tbPostalCode.Text
  '      }
  '    '.OTPMethod = tbOTPMethod.Text,
  '    '.CountryID = tbCountryID.Text,
  '    '.InvestorTypeID = tbInvestorTypeID.Text,
  '    '.BirthDate = tbBirthDate.Text,

  '    Post("Investor", "PostInvestor", investor)

  '    'Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Investor/PostInvestor"), HttpWebRequest)
  '    'httpWebRequest.ContentType = "application/json"

  '    'Dim root As JToken = JObject.Parse(JsonToken)
  '    'Dim Token As JToken = root("AuthToken")
  '    'Dim ExpireDate As JToken = root("ExpiryDate")

  '    'httpWebRequest.Headers.Set("Token", Token.ToString)
  '    'httpWebRequest.Method = "POST"

  '    'Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

  '    '  streamWriter.Write(CSWeb.Api.Models.Helpers.Serialize(investor))
  '    '  streamWriter.Flush()
  '    '  streamWriter.Close()

  '    'End Using
  '    'Try

  '    '  TestUtils.OverrideCertificateValidation()

  '    '  Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
  '    '  Using streamReader = New StreamReader(httpResponse.GetResponseStream())
  '    '    Dim result = streamReader.ReadToEnd()
  '    '    MessageBox.Show(result)
  '    '  End Using
  '    'Catch ex As Exception
  '    '  Using sr As New StreamReader(CType(ex, WebException).Response.GetResponseStream())
  '    '    Dim err = sr.ReadToEnd()
  '    '    MessageBox.Show(err)
  '    '  End Using
  '    'End Try

  '  End If


  'End Sub

  Private Sub btUpdateInvestor_Click(sender As Object, e As EventArgs) Handles btUpdateInvestor.Click

    If LoggedIn() Then
      'If JsonToken <> "" Then

      Dim investor As New CSWeb.Api.Models.Investor() With {
        .FirstName = tbInvestorFirstname.Text,
        .Surname = tbInvestorSurname.Text,
        .EmailAddress = tbInvestorEmail.Text,
        .OTPMethod = tbOTPMethod.Text,
        .CellNo = tbInvestorCellNo.Text,
        .IDNo = tbInvestorIDNo.Text,
        .BirthDate = DateTime.Parse(tbBirthDate.Text),
        .InvestorTypeID = tbInvestorTypeID.Text,
        .TaxNumber = tbTaxNumber.Text,
        .AddressLine1 = tbAddressLine1.Text,
        .AddressLine2 = tbAddressLine2.Text,
        .CountryID = tbCountryID.Text,
        .PostalCode = tbPostalCode.Text,
        .BankID = tbBankID.Text,
        .AccountNo = tbAccountNo.Text,
        .BankAccountTypeID = tbBankAccountTypeID.Text,
      .BranchCode = tbBranchCode.Text
      }

      Put("Investor", "PutInvestor", investor) ', TextBox5.Text)

      'Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Investor/PutInvestor?guidString=" + TextBox5.Text), HttpWebRequest)
      'httpWebRequest.ContentType = "application/json"

      'Dim root As JToken = JObject.Parse(JsonToken)
      'Dim Token As JToken = root("AuthToken")
      'Dim ExpireDate As JToken = root("ExpiryDate")

      'httpWebRequest.Headers.Set("Token", Token.ToString)
      'httpWebRequest.Method = "PUT"

      'Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

      '  streamWriter.Write(CSWeb.Api.Models.Helpers.Serialize(investor))
      '  streamWriter.Flush()
      '  streamWriter.Close()

      'End Using
      'Try

      '  'TestUtils.OverrideCertificateValidation()

      '  Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
      '  Using streamReader = New StreamReader(httpResponse.GetResponseStream())
      '    Dim result = streamReader.ReadToEnd()
      '    MessageBox.Show(result)
      '  End Using
      'Catch ex As Exception
      '  Using sr As New StreamReader(CType(ex, WebException).Response.GetResponseStream())
      '    Dim err = sr.ReadToEnd()
      '    MessageBox.Show(err)
      '  End Using
      'End Try

      'Else
      '  MessageBox.Show("Please Login first")
    End If

  End Sub

  'Private Sub btDeleteInvestor_Click(sender As Object, e As EventArgs) Handles btDeleteInvestor.Click

  '  If LoggedIn() Then
  '    'If JsonToken <> "" Then

  '    Delete("Investor", "DeleteInvestor", TextBox5.Text)

  '    'Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Investor/DeleteInvestor?guidString=" + TextBox5.Text), HttpWebRequest)
  '    'httpWebRequest.ContentType = "application/json"

  '    'Dim root As JToken = JObject.Parse(JsonToken)
  '    'Dim Token As JToken = root("AuthToken")
  '    'Dim ExpireDate As JToken = root("ExpiryDate")

  '    'httpWebRequest.Headers.Set("Token", Token.ToString)
  '    'httpWebRequest.Method = "DELETE"

  '    'Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

  '    '  streamWriter.Write(False)
  '    '  streamWriter.Flush()
  '    '  streamWriter.Close()

  '    'End Using
  '    'Try

  '    '  'TestUtils.OverrideCertificateValidation()

  '    '  Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
  '    '  Using streamReader = New StreamReader(httpResponse.GetResponseStream())
  '    '    Dim result = streamReader.ReadToEnd()
  '    '    MessageBox.Show(result)
  '    '  End Using
  '    'Catch ex As Exception
  '    '  Using sr As New StreamReader(CType(ex, WebException).Response.GetResponseStream())
  '    '    Dim err = sr.ReadToEnd()
  '    '    MessageBox.Show(err)
  '    '  End Using
  '    'End Try

  '    'Else
  '    '  MessageBox.Show("Please Login first")

  '  End If

  'End Sub

  Private Sub btGetInvestor_Click(sender As Object, e As EventArgs) Handles btGetInvestor.Click

    If LoggedIn() Then

      'Try

      Dim jsonResult = GetItem("Investor", "GetInvestor") ', TextBox5.Text)

      If jsonResult IsNot Nothing Then

        Dim Investor = JsonConvert.DeserializeObject(Of CSWeb.Api.Models.Investor)(jsonResult)
        ' Set Fields Here
        With Investor
          'tbInvestorUserID.Text = .UserID
          tbInvestorFirstname.Text = .FirstName
          tbInvestorSurname.Text = .Surname
          tbInvestorEmail.Text = .EmailAddress
          tbOTPMethod.Text = .OTPMethod
          tbInvestorCellNo.Text = .CellNo
          tbInvestorIDNo.Text = .IDNo
          tbBirthDate.Text = Singular.Misc.IsNull(.BirthDate, "")

          tbInvestorTypeID.Text = .InvestorTypeID
          tbTaxNumber.Text = .TaxNumber
          tbAddressLine1.Text = .AddressLine1
          tbAddressLine2.Text = .AddressLine2
          tbCountryID.Text = .CountryID
          tbPostalCode.Text = .PostalCode

          tbFicaFailedReason.Text = .FicaFailedReason
          'ReadyToInvest. = .ReadyToInvest

          tbBankID.Text = .BankID
          tbAccountNo.Text = .AccountNo
          tbBankAccountTypeID.Text = .BankAccountTypeID
          tbBranchCode.Text = .BranchCode
          tbBankDetailAuthorisedDate.Text = Singular.Misc.IsNull(.BankDetailAuthorisedDate, "")

          tbInvestorStatusID.Text = .InvestorStatusID

        End With

      End If

      '  MessageBox.Show(jsonResult)

      'Catch ex As Exception
      '  Dim response As System.Net.HttpWebResponse = CType(ex, WebException).Response
      '  Using sr As New StreamReader(CType(ex, WebException).Response.GetResponseStream())
      '    Dim err = sr.ReadToEnd()
      '    MessageBox.Show(err)
      '  End Using
      'End Try

    End If

  End Sub

  'Private Sub btGetInvestorList_Click(sender As Object, e As EventArgs) Handles btGetInvestorList.Click
  '  JsonToken = TextBox4.Text
  '  Try

  '    TestUtils.OverrideCertificateValidation()
  '    Dim root As JToken = JObject.Parse(JsonToken)
  '    Dim Token As JToken = root("AuthToken")
  '    Dim ExpireDate As JToken = root("ExpiryDate")

  '    'Dim request = DirectCast(WebRequest.Create(BaseURI + "InvestorDetails?"), HttpWebRequest) '  '"InvestorDetails/" + TextBox5.Text
  '    Dim request = DirectCast(WebRequest.Create(BaseURI + "Investor?"), HttpWebRequest)
  '    request.ContentType = "application/json" 'replace xml with Json to use json
  '    request.Headers.Set("Token", Token.ToString)

  '    ' Get response  
  '    Dim response As HttpWebResponse = DirectCast(request.GetResponse(), HttpWebResponse)

  '    ' Get the response stream into a reader  
  '    Dim reader = New StreamReader(response.GetResponseStream())
  '    Dim result = reader.ReadToEnd().ToString()
  '    MessageBox.Show(result)



  '  Catch ex As Exception
  '    Using sr As New StreamReader(CType(ex, WebException).Response.GetResponseStream())
  '      Dim err = sr.ReadToEnd()
  '      MessageBox.Show(err)
  '    End Using
  '  End Try

  'End Sub


#End Region

#Region " Banks "

  Private Sub btGetBankList_Click(sender As Object, e As EventArgs) Handles btGetBankList.Click

    If LoggedIn() Then

      GetList("Bank", "GetBankList")

    End If

  End Sub

#End Region

#Region " Bank Account Types "

  Private Sub btGetBankAccountTypeList_Click(sender As Object, e As EventArgs) Handles btGetBankAccountTypeList.Click

    If LoggedIn() Then

      GetList("BankAccountType", "GetBankAccountTypeList")

    End If

  End Sub

#End Region

#Region " Investor Status "

  Private Sub btGetInvestorStatusList_Click(sender As Object, e As EventArgs) Handles btGetInvestorStatusList.Click

    If LoggedIn() Then

      GetList("InvestorStatus", "GetInvestorStatusList")

    End If

  End Sub

#End Region

#Region " Provinces "

  Private Sub btGetProvinceList_Click(sender As Object, e As EventArgs) Handles btGetProvinceList.Click
    If LoggedIn() Then

      GetList("Province", "GetProvinceList")

    End If
  End Sub


#End Region


  Private Function GetItem(ControllerName As String, MethodName As String, Optional RequestValue As String = "") As String

    Try

      TestUtils.OverrideCertificateValidation()
      'If JsonToken <> "" Then
      'If JsonToken = "" Then
      '  JsonToken = "{""AuthToken"":""XHndHZ4w4/qRPWZiNAkIJeSpsReWvxDnKmw54ARtW9g="",""ExpiryDate"":""2015-11-15T11:11:57.386004+02:00""}"
      'End If
      Dim root As JToken = JObject.Parse(JsonToken)
      Dim Token As JToken = root("AuthToken")
      Dim ExpireDate As JToken = root("ExpiryDate")

      'Dim g As New Guid
      'RequestValue = g.ToString

      Dim RequestURL As String
      If RequestValue = "" Then
        RequestURL = BaseURI + ControllerName + "/" + MethodName
      Else
        RequestURL = BaseURI + ControllerName + "/" + MethodName + "?guidString=" + RequestValue
      End If

      Dim request = DirectCast(WebRequest.Create(RequestURL), HttpWebRequest) '  '"InvestorDetails/" + TextBox5.Text
      request.ContentType = "application/json" 'replace xml with Json to use json
      request.Headers.Set("Token", Token.ToString)
      Dim response As HttpWebResponse = Nothing

      Try
        ' Create the web request  
        'request = DirectCast(WebRequest.Create(URI, HttpWebRequest)
        request.ContentType = "application/json" 'replace xml with Json to use json
        request.Headers.Set("Token", Token.ToString)
        ' Get response  
        response = DirectCast(request.GetResponse(), HttpWebResponse)

        ' Get the response stream into a reader  
        Dim reader = New StreamReader(response.GetResponseStream())

        Dim jsonResult = reader.ReadToEnd().ToString()

        Return jsonResult

        MessageBox.Show(jsonResult)

        'Dim mydocpath As String = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        'mydocpath += "\RESPONSE.txt"

        '' Write the string array to a new file named "RESPONSE.txt".
        'Using outputFile As New StreamWriter(mydocpath)
        '  outputFile.WriteLine(reader.ReadToEnd().ToString())
        '  MessageBox.Show("Saved to:" + mydocpath)
        'End Using

      Finally
        If Not response Is Nothing Then response.Close()
      End Try
      'Else
      'MessageBox.Show("Please Login first")
      'End If

    Catch ex As Exception
      Dim response As System.Net.HttpWebResponse = CType(ex, WebException).Response
      Using sr As New StreamReader(CType(ex, WebException).Response.GetResponseStream())
        Dim err = sr.ReadToEnd()
        MessageBox.Show(err)
      End Using
    End Try

  End Function

  Private Sub Post(ControllerName As String, MethodName As String, Item As CSWeb.Api.Models.APIModelBaseBase)

    Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + ControllerName + "/" + MethodName), HttpWebRequest)
    httpWebRequest.ContentType = "application/json"

    Dim root As JToken = JObject.Parse(JsonToken)
    Dim Token As JToken = root("AuthToken")
    Dim ExpireDate As JToken = root("ExpiryDate")

    httpWebRequest.Headers.Set("Token", Token.ToString)
    httpWebRequest.Method = "POST"

    Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

      streamWriter.Write(CSWeb.Api.Models.Helpers.Serialize(Item))
      streamWriter.Flush()
      streamWriter.Close()

    End Using
    Try

      TestUtils.OverrideCertificateValidation()

      Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
      Using streamReader = New StreamReader(httpResponse.GetResponseStream())
        Dim result = streamReader.ReadToEnd()
        MessageBox.Show(result)
      End Using
    Catch ex As Exception
      Using sr As New StreamReader(CType(ex, WebException).Response.GetResponseStream())
        Dim err = sr.ReadToEnd()
        MessageBox.Show(err)
      End Using
    End Try

  End Sub

  Private Sub Put(ControllerName As String, MethodName As String, Item As CSWeb.Api.Models.APIModelBaseBase, Optional guidString As String = "")

    Dim RequestURL As String
    If guidString = "" Then
      RequestURL = BaseURI + ControllerName + "/" + MethodName
    Else
      RequestURL = BaseURI + ControllerName + "/" + MethodName + "?guidString=" + guidString
    End If

    Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + ControllerName + "/" + MethodName + "?guidString=" + guidString), HttpWebRequest)
    httpWebRequest.ContentType = "application/json"

    Dim root As JToken = JObject.Parse(JsonToken)
    Dim Token As JToken = root("AuthToken")
    Dim ExpireDate As JToken = root("ExpiryDate")

    httpWebRequest.Headers.Set("Token", Token.ToString)
    httpWebRequest.Method = "PUT"

    Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

      streamWriter.Write(CSWeb.Api.Models.Helpers.Serialize(Item))
      streamWriter.Flush()
      streamWriter.Close()

    End Using
    Try

      TestUtils.OverrideCertificateValidation()

      Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
      Using streamReader = New StreamReader(httpResponse.GetResponseStream())
        Dim result = streamReader.ReadToEnd()
        MessageBox.Show(result)
      End Using
    Catch ex As Exception
      Using sr As New StreamReader(CType(ex, WebException).Response.GetResponseStream())
        Dim err = sr.ReadToEnd()
        MessageBox.Show(err)
      End Using
    End Try

  End Sub

  Private Sub Delete(ControllerName As String, MethodName As String, guidString As String)

    Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + ControllerName + "/" + MethodName + "?guidString=" + guidString), HttpWebRequest)
    httpWebRequest.ContentType = "application/json"

    Dim root As JToken = JObject.Parse(JsonToken)
    Dim Token As JToken = root("AuthToken")
    Dim ExpireDate As JToken = root("ExpiryDate")

    httpWebRequest.Headers.Set("Token", Token.ToString)
    httpWebRequest.Method = "DELETE"

    Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

      streamWriter.Write(False)
      streamWriter.Flush()
      streamWriter.Close()

    End Using
    Try

      TestUtils.OverrideCertificateValidation()

      Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
      Using streamReader = New StreamReader(httpResponse.GetResponseStream())
        Dim result = streamReader.ReadToEnd()
        MessageBox.Show(result)
      End Using
    Catch ex As Exception
      Using sr As New StreamReader(CType(ex, WebException).Response.GetResponseStream())
        Dim err = sr.ReadToEnd()
        MessageBox.Show(err)
      End Using
    End Try

  End Sub

  Private Sub GetList(ControllerName As String, MethodName As String)

    Try

      TestUtils.OverrideCertificateValidation()

      Dim root As JToken = JObject.Parse(JsonToken)
      Dim Token As JToken = root("AuthToken")
      Dim ExpireDate As JToken = root("ExpiryDate")

      Dim request = DirectCast(WebRequest.Create(BaseURI + ControllerName + "/" + MethodName), HttpWebRequest)
      request.ContentType = "application/json" 'replace xml with Json to use json
      request.Headers.Set("Token", Token.ToString)

      ' Get response  
      Dim response As HttpWebResponse = DirectCast(request.GetResponse(), HttpWebResponse)

      ' Get the response stream into a reader  
      Dim reader = New StreamReader(response.GetResponseStream())
      Dim result = reader.ReadToEnd().ToString()
      MessageBox.Show(result)

    Catch ex As Exception
      Using sr As New StreamReader(CType(ex, WebException).Response.GetResponseStream())
        Dim err = sr.ReadToEnd()
        MessageBox.Show(err)
      End Using
    End Try

  End Sub

  Private Sub btnActivate_Click(sender As Object, e As EventArgs) Handles btnActivate.Click


    'Dim RegGUID As Guid

    'RegGUID = Guid.Parse(tbRegGuid.Text)


    'Dim register As New CSWeb.Api.Models.Registration() With {
    '  .Guid = RegGUID
    '  }


    Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Security/ActivateRegistation?EmailAddress=" + tbEmail.Text), HttpWebRequest)
    httpWebRequest.ContentType = "application/json"
    httpWebRequest.Method = "POST"


    Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

      streamWriter.Write(False)
      streamWriter.Flush()
      streamWriter.Close()

    End Using
    Try

      TestUtils.OverrideCertificateValidation()

      Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
      Using streamReader = New StreamReader(httpResponse.GetResponseStream())
        Dim result = streamReader.ReadToEnd()
        MessageBox.Show(result)
      End Using
    Catch ex As Exception
      MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error")
    End Try






  End Sub

  Private Function LoggedIn() As Boolean

    If JsonToken <> "" Then
      Return True
    Else
      MessageBox.Show("Please Login first")
      Return False
    End If

  End Function



End Class


Public Class TestUtils

  Public Shared Sub OverrideCertificateValidation()
    ServicePointManager.ServerCertificateValidationCallback = New RemoteCertificateValidationCallback(AddressOf RemoteCertValidate)
  End Sub

  Private Shared Function RemoteCertValidate(ByVal sender As Object, ByVal cert As X509Certificate, ByVal chain As X509Chain, ByVal [error] As System.Net.Security.SslPolicyErrors) As Boolean
    Return True
  End Function
End Class



