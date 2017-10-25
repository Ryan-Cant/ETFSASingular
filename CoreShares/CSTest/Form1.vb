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
      'Return "https://196.28.41.17/CoreSharesAPI_Dev/api/"
      'Return "https://192.168.16.4/CoreSharesAPI_Dev/api/"
      'Return "http://196.28.41.18/api/"
      Return "http://localhost/CSWeb.Api/api/" 'Plus Controller/ plus parameters
      'Return "http://13.93.154.193/api/api/"
      '!!!!!!!!!!!!!!!!! LIVE 'Return "https://invest.coreshares.co.za/api/api/" ' LIVE !!!!!!!!!!!!!!!!!!!!!

    End Get
  End Property

#Region " Security and Excpetions "

  Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

    'Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Security/Login?UserName=" + TextBox1.Text + "&Password=" + TextBox2.Text), HttpWebRequest)


    Dim LoginDetails As New CSWeb.Api.Models.LoginDetails With {
      .UserName = TextBox1.Text,
      .Password = TextBox2.Text
    }

    Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Security/Login"), HttpWebRequest)

    httpWebRequest.ContentType = "application/json"
    httpWebRequest.Method = "POST"

    Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

      streamWriter.Write(CSWeb.Api.Models.Helpers.Serialize(LoginDetails))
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

    'Dim GUID As Guid
    'GUID = GUID.NewGuid()

    Dim register As New CSWeb.Api.Models.Registration() With {
      .FirstName = tbFirstname.Text,
      .Surname = tbSurname.Text,
      .EmailAddress = tbEmail.Text,
      .Password = tbPassword.Text
      }
    '.Guid = GUID,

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
        'tbRegGuid.Text = GUID.ToString
        MessageBox.Show(result)
      End Using
    Catch ex As System.Net.WebException
      Using streamReader = New StreamReader(ex.Response.GetResponseStream())
        Dim result = streamReader.ReadToEnd()
        'tbRegGuid.Text = GUID.ToString
        MessageBox.Show(String.Format("{0}{1}{2}", ex.Message, vbCrLf, result))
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
    Path = tbDocPath.Text

    Dim FileBytes As Byte()
    FileBytes = File.ReadAllBytes(Path)

    If JsonToken <> "" Then

      Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Document/InsertIDDocument"), HttpWebRequest)
      httpWebRequest.ContentType = "application/octet-stream"

      Dim root As JToken = JObject.Parse(JsonToken)
      Dim Token As JToken = root("AuthToken")
      Dim ExpireDate As JToken = root("ExpiryDate")

      httpWebRequest.Headers.Set("Token", Token.ToString)
      httpWebRequest.Headers.Set("X_FILENAME", Path)

      httpWebRequest.Method = "POST"
      httpWebRequest.ContentLength = FileBytes.Length


      Dim str = httpWebRequest.GetRequestStream()
      str.Write(FileBytes, 0, FileBytes.Length)


      Try

        TestUtils.OverrideCertificateValidation()

        Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
        Using streamReader = New StreamReader(httpResponse.GetResponseStream())
          Dim result = streamReader.ReadToEnd()
          tbDocumentID.Text = result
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

  '    Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Document/GetDocument?DocumentID=21"), HttpWebRequest)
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

      Dim jsonResult = GetItem("Portfolio", "GetPortfolio", tbPortfolioTypeID.Text, "PortfolioTypeID")

      If jsonResult IsNot Nothing Then

        Dim Portfolio = JsonConvert.DeserializeObject(Of CSWeb.Api.Models.Portfolio)(jsonResult)
        ' Set Fields Here
        With Portfolio
          tbPortfolioTypeID.Text = .PortfolioTypeID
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
        .PortfolioTypeID = tbPortfolioTypeID.Text
      }
      '.Guid = GUID,
      '.InvestorID = tbInvestorID.Text,

      Post("Portfolio", "PostPortfolio", Portfolio)

    End If

  End Sub

  Private Sub btUpdatePortfolio_Click(sender As Object, e As EventArgs) Handles btUpdatePortfolio.Click

    If LoggedIn() Then

      Dim PortfolioSign As New CSWeb.Api.Models.PortfolioSign() With {
        .PortfolioTypeID = tbPortfolioTypeID.Text,
        .Password = tbPasswordSign.Text
      }

      Put("Portfolio", "PutPortfolioSign", PortfolioSign)

    End If

  End Sub


#End Region

#Region " Trade Requests "

  Private Sub btGetTradeRequest_Click(sender As Object, e As EventArgs) Handles btGetTradeRequest.Click

    'If LoggedIn() Then

    '  Dim jsonResult = GetItem("TradeRequest", "GetTradeRequest", tbTradeRequestGUID.Text)

    '  If jsonResult IsNot Nothing Then

    '    Dim TradeRequest = JsonConvert.DeserializeObject(Of CSWeb.Api.Models.TradeRequests.TradeRequest)(jsonResult)
    '    ' Set Fields Here
    '    With TradeRequest
    '      tbInstrumentID.Text = .InstrumentID
    '      tbPaymentMethodID.Text = .TradeTypeID
    '      tbPortfolioID.Text = .PortfolioID
    '      dtpRequestDateTime.Value = .RequestDateTime
    '      ' tbNoOfUnits.Text = .NoOfUnits
    '      tbAmount.Text = .Amount
    '      'dtpSubmittedDateTime.Value = .SubmittedDateTime

    '    End With

    '  End If

    'End If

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
      btRequestOTP.PerformClick()

      Dim TradeRequest As New CSWeb.Api.Models.TradeRequests.Purchase() With {
      .InstrumentID = IIf(tbInstrumentID.Text = "", Nothing, tbInstrumentID.Text),
      .PortfolioTypeID = tbPortfolioTypeID_Trade.Text,
      .PaymentMethodID = tbPaymentMethodID.Text,
      .Amount = tbAmount.Text,
      .OTP = tbTradeOTP.Text
      }
      '.Guid = GUID,

      Post("TradeRequest", "Purchase", TradeRequest)

    End If

  End Sub

  Private Sub btAddSale_Click(sender As Object, e As EventArgs) Handles btAddSale.Click

    If LoggedIn() Then
      'If JsonToken <> "" Then

      'Dim GUID As Guid
      'GUID = GUID.NewGuid()


      Dim TradeRequest As New CSWeb.Api.Models.TradeRequests.Sale() With {
      .InstrumentID = IIf(tbInstrumentID.Text = "", Nothing, tbInstrumentID.Text),
      .PortfolioTypeID = tbPortfolioTypeID_Trade.Text,
      .Amount = tbAmount.Text,
      .OTP = tbTradeOTP.Text
      }
      '.Guid = GUID,

      Post("TradeRequest", "Sale", TradeRequest)

    End If

  End Sub


  Private Sub dtDepositFunds_Click(sender As Object, e As EventArgs)
    'If LoggedIn() Then
    '  'If JsonToken <> "" Then

    '  'Dim GUID As Guid
    '  'GUID = GUID.NewGuid()


    '  Dim TradeRequest As New CSWeb.Api.Models.TradeRequests.Withdrawal() With {
    '  .PortfolioID = tbPortfolioID.Text,
    '  .Amount = tbAmount.Text
    '  }
    '  '.Guid = GUID,

    '  Post("TradeRequest", "DepositFunds", TradeRequest)

    'End If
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

      Dim investor As New CSWeb.Api.Models.InvestorSign() With {
        .FirstName = tbInvestorFirstname.Text,
        .Surname = tbInvestorSurname.Text,
        .EmailAddress = tbInvestorEmail.Text,
        .OTPMethod = tbOTPMethod.Text,
        .CellNo = tbInvestorCellNo.Text,
        .IDNo = tbInvestorIDNo.Text,
        .BirthDate = tbBirthDate.Value,
        .InvestorTypeID = tbInvestorTypeID.Text,
        .TaxNumber = tbTaxNumber.Text,
        .AddressLine1 = tbAddressLine1.Text,
        .AddressLine2 = tbAddressLine2.Text,
        .CountryID = tbCountryID.Text,
        .ProvinceID = tbProvinceID.Text,
        .PostalCode = tbPostalCode.Text,
        .BankID = tbBankID.Text,
        .AccountNo = tbAccountNo.Text,
        .BankAccountTypeID = tbBankAccountTypeID.Text,
      .BranchCode = tbBranchCode.Text,
        .HideTour = cbHideTour.Checked
      }

      If CInt(tbInvestorStatusID.Text) >= 8 Then
        Dim PwdVerify = New frmPasswordVerification()
        If PwdVerify.ShowDialog = Windows.Forms.DialogResult.OK Then
          investor.Password = PwdVerify.tbVerifyPassword.Text
        Else
          Exit Sub
        End If
      End If

      Put("Investor", "PutInvestor", investor) ', TextBox5.Text)

    End If

  End Sub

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
          tbProvinceID.Text = .ProvinceID
          tbPostalCode.Text = .PostalCode

          tbAddressFailedReason.Text = .AddressStatusReason
          tbIDFailedReason.Text = .IdentityStatusReason
          tbBankFailedReason.Text = .BankDetailStatusReason
          cbHideTour.Checked = .HideTour

          'ReadyToInvest. = .ReadyToInvest

          tbBankID.Text = .BankID
          tbAccountNo.Text = .AccountNo
          tbBankAccountTypeID.Text = .BankAccountTypeID
          tbBranchCode.Text = .BranchCode
          tbBankDetailAuthorisedDate.Text = Singular.Misc.IsNull(.BankDetailAuthorisedDate, "")

          tbInvestorStatusID.Text = .InvestorStatusID
          tbIDApproved.Text = .InvestorFICAStatusIdentity
          tbAddressApproved.Text = .InvestorFICAStatusAddress
          tbBankApproved.Text = .InvestorBankDetailStatus



        End With

      End If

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

  Private Sub btGetPaymentMethodList_Click(sender As Object, e As EventArgs) Handles btGetPaymentMethodList.Click
    If LoggedIn() Then

      GetList("PaymentMethod", "GetPaymentMethodList")

    End If
  End Sub


  Private Function GetItem(ControllerName As String, MethodName As String, Optional RequestValue As String = "", Optional ParameterName As String = "guidString") As String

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
        RequestURL = BaseURI + ControllerName + "/" + MethodName + "?" + ParameterName + "=" + RequestValue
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

        MessageBox.Show(jsonResult)

        Return jsonResult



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

  Private Sub Post(ControllerName As String, MethodName As String, Item As CSWeb.Api.Models.APIModelBase)

    Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + ControllerName + "/" + MethodName), HttpWebRequest)
    httpWebRequest.ContentType = "application/json"

    Dim root As JToken = JObject.Parse(JsonToken)
    Dim Token As JToken = root("AuthToken")
    Dim ExpireDate As JToken = root("ExpiryDate")

    httpWebRequest.Headers.Set("Token", Token.ToString)
    'httpWebRequest.Headers.Set("Token", "asdf23")
    httpWebRequest.Method = "POST"

    Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

      streamWriter.Write(CSWeb.Api.Models.Helpers.Serialize(Item))
      streamWriter.Flush()
      streamWriter.Close()

    End Using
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
    Try

      TestUtils.OverrideCertificateValidation()

      Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
      Using streamReader = New StreamReader(httpResponse.GetResponseStream())
        Dim result = streamReader.ReadToEnd()
        'tbRegGuid.Text = GUID.ToString
        MessageBox.Show(result)
      End Using
    Catch ex As System.Net.WebException
      Using streamReader = New StreamReader(ex.Response.GetResponseStream())
        Dim result = streamReader.ReadToEnd()
        'tbRegGuid.Text = GUID.ToString
        MessageBox.Show(String.Format("{0}{1}{2}", ex.Message, vbCrLf, result))
      End Using
    Catch ex As Exception
      MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error")
    End Try

  End Sub

  Private Sub Put(ControllerName As String, MethodName As String, Item As CSWeb.Api.Models.APIModelBase, Optional guidString As String = "")

    Dim RequestURL As String
    If guidString = "" Then
      RequestURL = BaseURI + ControllerName + "/" + MethodName
    Else
      RequestURL = BaseURI + ControllerName + "/" + MethodName + "?guidString=" + guidString
    End If

    'Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + ControllerName + "/" + MethodName + "?guidString=" + guidString), HttpWebRequest)
    Dim httpWebRequest = DirectCast(WebRequest.Create(RequestURL), HttpWebRequest)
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
    Try

      TestUtils.OverrideCertificateValidation()

      Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
      Using streamReader = New StreamReader(httpResponse.GetResponseStream())
        Dim result = streamReader.ReadToEnd()
        'tbRegGuid.Text = GUID.ToString
        MessageBox.Show(result)
      End Using
    Catch ex As System.Net.WebException
      Using streamReader = New StreamReader(ex.Response.GetResponseStream())
        Dim result = streamReader.ReadToEnd()
        'tbRegGuid.Text = GUID.ToString
        MessageBox.Show(String.Format("{0}{1}{2}", ex.Message, vbCrLf, result))
      End Using
    Catch ex As Exception
      MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error")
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

  Private Sub GetList(ControllerName As String, MethodName As String, Optional RequestValue As String = "", Optional ParameterName As String = "guidString")

    Try

      TestUtils.OverrideCertificateValidation()

      Dim RequestURL As String
      If RequestValue = "" Then
        RequestURL = BaseURI + ControllerName + "/" + MethodName
      Else
        RequestURL = BaseURI + ControllerName + "/" + MethodName + "?" + ParameterName + "=" + RequestValue
      End If

      Dim request = DirectCast(WebRequest.Create(RequestURL), HttpWebRequest)
      request.ContentType = "application/json" 'replace xml with Json to use json

      If JsonToken <> "" Then
        Dim root As JToken = JObject.Parse(JsonToken)
        Dim Token As JToken = root("AuthToken")
        Dim ExpireDate As JToken = root("ExpiryDate")
        request.Headers.Set("Token", Token.ToString)
      End If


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



  Private Sub btFica_Click(sender As Object, e As EventArgs)

    If LoggedIn() Then
      'Dim a = CSLib.Integration.InvestorIntegration.SubmitFICAVerification()
      GetList("Investor", "GetFICAVerified")
    End If

  End Sub

  Private Sub btGetPortfolioTypeList_Click(sender As Object, e As EventArgs) Handles btGetPortfolioTypeList.Click
    If LoggedIn() Then

      GetList("PortfolioType", "GetPortfolioTypeList")

    End If
  End Sub

  Private Sub btGetInstrumentList_Click(sender As Object, e As EventArgs) Handles btGetInstrumentList.Click
    If LoggedIn() Then

      GetList("Instrument", "GetTradeableInstrumentList")

    End If
  End Sub



  Private Sub btGetInvestorTypeList_Click(sender As Object, e As EventArgs) Handles btGetInvestorTypeList.Click

    If LoggedIn() Then

      GetList("InvestorType", "GetInvestorTypeList")

    End If

  End Sub

  Private Sub btChangePassword_Click(sender As Object, e As EventArgs) Handles btChangePassword.Click
    ' If LoggedIn() Then

    'Dim GUID As Guid
    'GUID = GUID.NewGuid()

    Dim ChangePassword As New CSWeb.Api.Models.ChangePassword() With {
      .OldPassword = tbOldPassword.Text,
      .NewPassword = tbNewPassword.Text
    }
    '.Guid = GUID,
    '.InvestorID = tbInvestorID.Text,

    Post("Investor", "ChangePassword", ChangePassword)


    ' End If


  End Sub

  Private Sub btGetPortfolioBalanceList_Click(sender As Object, e As EventArgs) Handles btGetPortfolioBalanceList.Click

    If LoggedIn() Then

      GetItem("Portfolio", "GetPortfolioBalance", tbPortfolioTypeID.Text, "PortfolioTypeID")

    End If
  End Sub

  Private Sub btForgotPassword_Click(sender As Object, e As EventArgs) Handles btForgotPassword.Click


    Dim ForgotPassword As New CSWeb.Api.Models.ForgotPassword() With {
      .EmailAddress = TextBox1.Text
    }

    'Post("Security", "ForgotPassword", ForgotPassword)


    Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Security/ForgotPassword"), HttpWebRequest)
    httpWebRequest.ContentType = "application/json"
    httpWebRequest.Method = "POST"

    Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

      streamWriter.Write(CSWeb.Api.Models.Helpers.Serialize(ForgotPassword))
      streamWriter.Flush()
      streamWriter.Close()

    End Using
    Try

      TestUtils.OverrideCertificateValidation()

      Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
      Using streamReader = New StreamReader(httpResponse.GetResponseStream())
        Dim result = streamReader.ReadToEnd()
        'tbRegGuid.Text = GUID.ToString
        MessageBox.Show(result)
      End Using
    Catch ex As Exception
      MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error")
    End Try



  End Sub

  Private Sub btUpdatePassword_Click(sender As Object, e As EventArgs) Handles btUpdatePassword.Click


    Dim UpdatePassword As New CSWeb.Api.Models.UpdatePassword() With {
      .QueryString = tbQueryString.Text,
      .NewPassword = tbNewPassword.Text
  }

    'Post("Security", "ForgotPassword", ForgotPassword)


    Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Security/UpdatePassword"), HttpWebRequest)
    httpWebRequest.ContentType = "application/json"
    httpWebRequest.Method = "POST"

    Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

      streamWriter.Write(CSWeb.Api.Models.Helpers.Serialize(UpdatePassword))
      streamWriter.Flush()
      streamWriter.Close()

    End Using
    'Try

    '  TestUtils.OverrideCertificateValidation()

    '  Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
    '  Using streamReader = New StreamReader(httpResponse.GetResponseStream())
    '    Dim result = streamReader.ReadToEnd()
    '    'tbRegGuid.Text = GUID.ToString
    '    MessageBox.Show(result)
    '  End Using
    'Catch ex As Exception
    '  MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error")
    'End Try
    Try

      TestUtils.OverrideCertificateValidation()

      Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
      Using streamReader = New StreamReader(httpResponse.GetResponseStream())
        Dim result = streamReader.ReadToEnd()
        'tbRegGuid.Text = GUID.ToString
        MessageBox.Show(result)
      End Using
    Catch ex As System.Net.WebException
      Using streamReader = New StreamReader(ex.Response.GetResponseStream())
        Dim result = streamReader.ReadToEnd()
        'tbRegGuid.Text = GUID.ToString
        MessageBox.Show(String.Format("{0}{1}{2}", ex.Message, vbCrLf, result))
      End Using
    Catch ex As Exception
      MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error")
    End Try


  End Sub

  Private Sub btActivateEmail_Click(sender As Object, e As EventArgs) Handles btActivateEmail.Click
    'Dim RegGUID As Guid

    'RegGUID = Guid.Parse(tbRegGuid.Text)


    'Dim register As New CSWeb.Api.Models.Registration() With {
    '  .Guid = RegGUID
    '  }


    Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Security/ActivateRegistationEmail?QueryString=" + tbQueryString.Text), HttpWebRequest)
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

  Private Sub btRequestOTP_Click(sender As Object, e As EventArgs) Handles btRequestOTP.Click

    If LoggedIn() Then
      Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Investor/RequestOTP"), HttpWebRequest)
      httpWebRequest.ContentType = "application/json"

      Dim root As JToken = JObject.Parse(JsonToken)
      Dim Token As JToken = root("AuthToken")
      Dim ExpireDate As JToken = root("ExpiryDate")

      httpWebRequest.Headers.Set("Token", Token.ToString)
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
    End If
  End Sub


  Private Sub btVerifyOTP_Click(sender As Object, e As EventArgs) Handles btVerifyOTP.Click
    If LoggedIn() Then
      Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Investor/VerifyOTP?OTP=" + tbOTP.Text), HttpWebRequest)
      httpWebRequest.ContentType = "application/json"

      Dim root As JToken = JObject.Parse(JsonToken)
      Dim Token As JToken = root("AuthToken")
      Dim ExpireDate As JToken = root("ExpiryDate")

      httpWebRequest.Headers.Set("Token", Token.ToString)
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
    End If
  End Sub




  Private Sub btSwitch_Click(sender As Object, e As EventArgs) Handles btSwitch.Click
    If LoggedIn() Then

      Dim TradeRequest As New CSWeb.Api.Models.TradeRequests.Switch() With {
      .PortfolioTypeID = tbPortfolioTypeID_Trade.Text,
      .InstrumentID_From = IIf(tbInstrumentID_From.Text = "", Nothing, tbInstrumentID_From.Text),
      .InstrumentID_To = IIf(tbInstrumentID.Text = "", Nothing, tbInstrumentID.Text),
      .Amount = tbAmount.Text,
      .OTP = tbTradeOTP.Text
      }
      '.Guid = GUID,

      Post("TradeRequest", "Switch", TradeRequest)

    End If

  End Sub

  Private Sub btCreateRecurringTrade_Click(sender As Object, e As EventArgs) Handles btCreateRecurringTrade.Click

    If LoggedIn() Then
      'If JsonToken <> "" Then

      'Dim GUID As Guid
      'GUID = GUID.NewGuid()


      Dim RecurringTradeRequestPost As New CSWeb.Api.Models.RecurringTradeRequestPost() With {
      .InstrumentID = IIf(tbInstrumentID.Text = "", Nothing, tbInstrumentID.Text),
      .PortfolioTypeID = tbPortfolioTypeID_Trade.Text,
      .DebitOrderDay = tbDoD.Text,
      .Amount = tbAmount.Text,
      .OTP = tbTradeOTP.Text
      }
      '.Guid = GUID,

      Post("RecurringTradeRequest", "PostRecurringTradeRequest", RecurringTradeRequestPost)

    End If

  End Sub

  Private Sub btCancelRecurring_Click(sender As Object, e As EventArgs) Handles btCancelRecurring.Click
    If LoggedIn() Then


      Dim RecurringTradeRequestCancel As New CSWeb.Api.Models.RecurringTradeRequestCancel() With {
      .InstrumentID = IIf(tbInstrumentID.Text = "", Nothing, tbInstrumentID.Text),
      .PortfolioTypeID = tbPortfolioTypeID_Trade.Text
      }

      Post("RecurringTradeRequest", "CancelRecurringTradeRequest", RecurringTradeRequestCancel)

    End If
  End Sub

  Private Sub btGetRecurringTradeRequests_Click(sender As Object, e As EventArgs) Handles btGetRecurringTradeRequests.Click
    If LoggedIn() Then

      'GetList("RecurringTradeRequest", "GetRecurringTradeRequestList", tbQueryGUID.Text)
      GetList("RecurringTradeRequest", "GetRecurringTradeRequestList", tbPortfolioTypeID_Trade.Text, "PortfolioTypeID")

    End If

  End Sub




  Private Sub btGetStatement_Click(sender As Object, e As EventArgs) Handles btGetStatement.Click
    '.StartDate = tbStartDate.Text,
    '.EndDate = tbEndDate.Text

    'Dim GetStatement As New CSWeb.Api.Models.GetStatement() With {
    ' .PortfolioTypeID = tbPortfolioTypeID.Text,
    ' .StartDate = DateAdd(DateInterval.Year, -1, Now()),
    ' .EndDate = Now()
    '}

    If LoggedIn() Then


      Dim RequestURL = BaseURI + "Statement/GetStatementDocument" + "?StartDate=" + DateAdd(DateInterval.Year, -1, Now()).Date.ToString("dd-MM-yyyy") + "&PortfolioTypeID=" + tbPortfolioTypeID.Text + "&EndDate=" + Now().Date.ToString("dd-MM-yyyy")
      'Dim RequestURL = BaseURI + "Statement/GetStatementDocument" + "?PortfolioTypeID=" + tbPortfolioTypeID.Text

      Dim httpWebRequest = DirectCast(WebRequest.Create(RequestURL), HttpWebRequest)

      httpWebRequest.ContentType = "application/octet-stream"
      httpWebRequest.ContentType = "application/json"
      'httpWebRequest.Method = "POST"
      httpWebRequest.Headers.Set("X_FILENAME", "")

      Dim root As JToken = JObject.Parse(JsonToken)
      Dim Token As JToken = root("AuthToken")
      Dim ExpireDate As JToken = root("ExpiryDate")

      httpWebRequest.Headers.Set("Token", Token.ToString)


      Try

        TestUtils.OverrideCertificateValidation()

        Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
        Dim ms As New IO.MemoryStream
        Using resp = httpResponse.GetResponseStream()

          Dim x As New IO.FileStream("C:\CS\DL\" + "Statement.pdf", IO.FileMode.Create)
          resp.CopyTo(x)
          x.Close()
          resp.CopyTo(ms)
        End Using

        MessageBox.Show("C:\CS\DL\" + "Statement.pdf")

      Catch ex As Exception
        Using sr As New StreamReader(CType(ex, WebException).Response.GetResponseStream())
          Dim err = sr.ReadToEnd()
          MessageBox.Show(err)
        End Using
      End Try

    End If

  End Sub


  Private Sub btGetFAQs_Click(sender As Object, e As EventArgs) Handles btGetFAQs.Click
    If LoggedIn() Then

      GetList("FAQ", "GetFAQList")

    End If
  End Sub



  Private Sub btAddAndSignPortfolio_Click(sender As Object, e As EventArgs) Handles btAddAndSignPortfolio.Click
    If LoggedIn() Then


      Dim Portfolio As New CSWeb.Api.Models.PortfolioSign() With {
        .PortfolioTypeID = tbPortfolioTypeID.Text,
        .Password = tbPasswordSign.Text
      }
      '.Guid = GUID,
      '.InvestorID = tbInvestorID.Text,

      Post("Portfolio", "PortfolioOpenAndSign", Portfolio)

    End If
  End Sub

  'Private Sub btCloseAccount_Click(sender As Object, e As EventArgs) Handles btCloseAccount.Click
  '  If LoggedIn() Then


  '    Dim PortfolioClose As New CSWeb.Api.Models.PortfolioClose() With {
  '      .Guid = Guid.Parse(tbPortfolioGUID.Text),
  '      .PortfolioTypeID = tbPortfolioTypeID.Text,
  '      .Password = tbPasswordSign.Text,
  '      .OTP = tbOTPClose.Text
  '    }
  '    '.Guid = GUID,
  '    '.InvestorID = tbInvestorID.Text,

  '    Post("Portfolio", "CloseAccount", PortfolioClose)

  '  End If
  'End Sub

  Private Sub btGetDoD_Click(sender As Object, e As EventArgs) Handles btGetDoD.Click

    If LoggedIn() Then
      GetList("RecurringTradeRequest", "GetDebitOrderDaysList")
    End If

  End Sub

  Private Sub btSubmitPoR_Click(sender As Object, e As EventArgs) Handles btSubmitPoR.Click

    Dim Path As String
    Path = tbDocPath.Text

    Dim FileBytes As Byte()
    FileBytes = File.ReadAllBytes(Path)

    If JsonToken <> "" Then

      Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Document/InsertPoRDocument"), HttpWebRequest)
      httpWebRequest.ContentType = "application/octet-stream"

      Dim root As JToken = JObject.Parse(JsonToken)
      Dim Token As JToken = root("AuthToken")
      Dim ExpireDate As JToken = root("ExpiryDate")

      httpWebRequest.Headers.Set("Token", Token.ToString)
      httpWebRequest.Headers.Set("X_FILENAME", Path)

      httpWebRequest.Method = "POST"
      httpWebRequest.ContentLength = FileBytes.Length


      Dim str = httpWebRequest.GetRequestStream()
      str.Write(FileBytes, 0, FileBytes.Length)


      Try

        TestUtils.OverrideCertificateValidation()

        Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
        Using streamReader = New StreamReader(httpResponse.GetResponseStream())
          Dim result = streamReader.ReadToEnd()
          tbDocumentID.Text = result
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

  Private Sub btTaxCert_Click(sender As Object, e As EventArgs) Handles btTaxCert.Click
    '.StartDate = tbStartDate.Text,
    '.EndDate = tbEndDate.Text

    Dim GetStatement As New CSWeb.Api.Models.GetStatement() With {
      .PortfolioTypeID = tbPortfolioTypeID.Text
    }




    If JsonToken <> "" Then
      'Dim RequestValue As String
      'RequestValue = tbPortfolioGUID.Text

      'Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Statement/GetStatement?PortfolioGuidString=" + RequestValue), HttpWebRequest)

      Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Statement/RequestTaxCertificate"), HttpWebRequest)

      httpWebRequest.ContentType = "application/octet-stream"
      httpWebRequest.ContentType = "application/json"
      httpWebRequest.Method = "POST"
      httpWebRequest.Headers.Set("X_FILENAME", "")

      Dim root As JToken = JObject.Parse(JsonToken)
      Dim Token As JToken = root("AuthToken")
      Dim ExpireDate As JToken = root("ExpiryDate")

      httpWebRequest.Headers.Set("Token", Token.ToString)


      Try

        TestUtils.OverrideCertificateValidation()

        Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

          streamWriter.Write(CSWeb.Api.Models.Helpers.Serialize(GetStatement))
          streamWriter.Flush()
          streamWriter.Close()

        End Using

        Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
        Dim ms As New IO.MemoryStream
        Using resp = httpResponse.GetResponseStream()

          Dim x As New IO.FileStream("C:\CS\DL\" + "File1.pdf", IO.FileMode.Create)
          resp.CopyTo(x)
          x.Close()
          resp.CopyTo(ms)
        End Using

        MessageBox.Show("C:\CS\DL\" + "File1.pdf")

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

  Private Sub btReadyToInvest_Click(sender As Object, e As EventArgs) Handles btReadyToInvest.Click
    If LoggedIn() Then
      Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Investor/PutReadyToInvest"), HttpWebRequest)
      httpWebRequest.ContentType = "application/json"

      Dim root As JToken = JObject.Parse(JsonToken)
      Dim Token As JToken = root("AuthToken")
      Dim ExpireDate As JToken = root("ExpiryDate")

      httpWebRequest.Headers.Set("Token", Token.ToString)
      httpWebRequest.Method = "PUT"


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
    End If
  End Sub

  Private Sub btCleanInvestor_Click(sender As Object, e As EventArgs) Handles btCleanInvestor.Click

    Dim EmailEscaped As String
    EmailEscaped = Uri.EscapeDataString(tbEmailDelete.Text)

    Dim httpWebRequest = DirectCast(WebRequest.Create(BaseURI + "Security/ClearInvestorData?EmailAddress=" + EmailEscaped), HttpWebRequest)
    httpWebRequest.ContentType = "application/json"
    httpWebRequest.Method = "POST"


    Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

      streamWriter.Write(False)
      streamWriter.Flush()
      streamWriter.Close()

    End Using
    'Try

    '  TestUtils.OverrideCertificateValidation()

    '  Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
    '  Using streamReader = New StreamReader(httpResponse.GetResponseStream())
    '    Dim result = streamReader.ReadToEnd()
    '    MessageBox.Show(result)
    '  End Using
    'Catch ex As Exception
    '  MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error")
    'End Try

    Try

      TestUtils.OverrideCertificateValidation()

      Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
      Using streamReader = New StreamReader(httpResponse.GetResponseStream())
        Dim result = streamReader.ReadToEnd()
        'tbRegGuid.Text = GUID.ToString
        MessageBox.Show(result)
        streamReader.Close()
      End Using
    Catch ex As System.Net.WebException
      Using streamReader = New StreamReader(ex.Response.GetResponseStream())
        Dim result = streamReader.ReadToEnd()
        'tbRegGuid.Text = GUID.ToString
        MessageBox.Show(String.Format("{0}{1}{2}", ex.Message, vbCrLf, result))
        streamReader.Close()
      End Using
    Catch ex As Exception
      MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error")
    End Try


  End Sub

  Private Sub btGetMaintenanceDocumentList_Click(sender As Object, e As EventArgs) Handles btGetMaintenanceDocumentList.Click

    'If LoggedIn() Then

    If tbMaintenanceDoc.Text = "" Then

      GetList("MaintenanceDocument", "GetMaintenanceDocumentList")

    Else

      Dim RequestURL = BaseURI + "Document/GetMaintenanceDocument" + "?MaintanaceDocumentTypeID=" + tbMaintenanceDoc.Text
      'Dim RequestURL = BaseURI + "Security/GetMaintenanceDocument" + "?MaintanaceDocumentTypeID=" + tbMaintenanceDoc.Text

      Dim httpWebRequest = DirectCast(WebRequest.Create(RequestURL), HttpWebRequest)

      httpWebRequest.ContentType = "application/octet-stream"
      httpWebRequest.ContentType = "application/json"
      'httpWebRequest.Method = "POST"
      httpWebRequest.Headers.Set("X_FILENAME", "")
      If JsonToken <> "" Then
        Dim root As JToken = JObject.Parse(JsonToken)
        Dim Token As JToken = root("AuthToken")
        Dim ExpireDate As JToken = root("ExpiryDate")

        httpWebRequest.Headers.Set("Token", Token.ToString)
      End If



      Try

        'Dim response As HttpWebResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)

        '' Get the response stream into a reader  
        'Dim reader = New StreamReader(response.GetResponseStream())
        'Dim result = reader.ReadToEnd().ToString()
        'MessageBox.Show(result)

        TestUtils.OverrideCertificateValidation()

        'Using streamWriter = New StreamWriter(httpWebRequest.GetRequestStream())

        '  streamWriter.Write(CSWeb.Api.Models.Helpers.Serialize(Nothing))
        '  streamWriter.Flush()
        '  streamWriter.Close()

        'End Using

        Dim httpResponse = DirectCast(httpWebRequest.GetResponse(), HttpWebResponse)
        Dim ms As New IO.MemoryStream
        Using resp = httpResponse.GetResponseStream()

          Dim x As New IO.FileStream("C:\CS\DL\" + "File1.pdf", IO.FileMode.Create)
          resp.CopyTo(x)
          x.Close()
          resp.CopyTo(ms)
        End Using

        MessageBox.Show("C:\CS\DL\" + "File1.pdf")

      Catch ex As Exception
        Using sr As New StreamReader(CType(ex, WebException).Response.GetResponseStream())
          Dim err = sr.ReadToEnd()
          MessageBox.Show(err)
        End Using
      End Try



    End If
    'End If



  End Sub



  Private Sub btGetMaintenanceDocumentTypeList_Click(sender As Object, e As EventArgs) Handles btGetMaintenanceDocumentTypeList.Click

    GetList("MaintenanceDocType", "GetMaintenanceDocumentTypeList")

  End Sub

  Private Sub btGetPortfolioTypeList_Trade_Click(sender As Object, e As EventArgs) Handles btGetPortfolioTypeList_Trade.Click
    If LoggedIn() Then

      GetList("PortfolioType", "GetPortfolioTypeList")

    End If
  End Sub

  Private Sub btGetTradeCosts_Click(sender As Object, e As EventArgs) Handles btGetTradeCosts.Click

    GetList("TradeCosts", "GetTradeCostsList")

  End Sub

  Private Sub btGetFICAStatus_Click(sender As Object, e As EventArgs) Handles btGetFICAStatus.Click

    If LoggedIn() Then

      GetList("InvestorFICAStatus", "GetInvestorFICAStatusList")

    End If
  End Sub

  Private Sub btUpdateOTPMethod_Click(sender As Object, e As EventArgs) Handles btUpdateOTPMethod.Click

    If LoggedIn() Then

      Dim RequestURL = BaseURI + "Investor/ChangeOTPMethod" + "?CommunicationPreferenceTypeID=" + tbOTPMethod.Text

      Dim httpWebRequest = DirectCast(WebRequest.Create(RequestURL), HttpWebRequest)
      httpWebRequest.ContentType = "application/json"

      Dim root As JToken = JObject.Parse(JsonToken)
      Dim Token As JToken = root("AuthToken")
      Dim ExpireDate As JToken = root("ExpiryDate")

      httpWebRequest.Headers.Set("Token", Token.ToString)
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
          'tbRegGuid.Text = GUID.ToString
          MessageBox.Show(result)
        End Using
      Catch ex As System.Net.WebException
        Using streamReader = New StreamReader(ex.Response.GetResponseStream())
          Dim result = streamReader.ReadToEnd()
          'tbRegGuid.Text = GUID.ToString
          MessageBox.Show(String.Format("{0}{1}{2}", ex.Message, vbCrLf, result))
        End Using
      Catch ex As Exception
        MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error")
      End Try
    End If
  End Sub

  Private Sub btChangeCellNo_Click(sender As Object, e As EventArgs) Handles btChangeCellNo.Click
    If LoggedIn() Then

      Dim RequestURL = BaseURI + "Investor/ChangeCellNo" + "?Cellno=" + tbInvestorCellNo.Text

      Dim httpWebRequest = DirectCast(WebRequest.Create(RequestURL), HttpWebRequest)
      httpWebRequest.ContentType = "application/json"

      Dim root As JToken = JObject.Parse(JsonToken)
      Dim Token As JToken = root("AuthToken")
      Dim ExpireDate As JToken = root("ExpiryDate")

      httpWebRequest.Headers.Set("Token", Token.ToString)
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
          'tbRegGuid.Text = GUID.ToString
          MessageBox.Show(result)
        End Using
      Catch ex As System.Net.WebException
        Using streamReader = New StreamReader(ex.Response.GetResponseStream())
          Dim result = streamReader.ReadToEnd()
          'tbRegGuid.Text = GUID.ToString
          MessageBox.Show(String.Format("{0}{1}{2}", ex.Message, vbCrLf, result))
        End Using
      Catch ex As Exception
        MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error")
      End Try
    End If
  End Sub

  Private Sub btVerifyCellNo_Click(sender As Object, e As EventArgs) Handles btVerifyCellNo.Click
    If LoggedIn() Then

      Dim RequestURL = BaseURI + "Investor/VerifyCellNo" + "?OTP=" + tbInvestorCellNo.Text


      Dim httpWebRequest = DirectCast(WebRequest.Create(RequestURL), HttpWebRequest)
      httpWebRequest.ContentType = "application/json"

      Dim root As JToken = JObject.Parse(JsonToken)
      Dim Token As JToken = root("AuthToken")
      Dim ExpireDate As JToken = root("ExpiryDate")

      httpWebRequest.Headers.Set("Token", Token.ToString)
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
          'tbRegGuid.Text = GUID.ToString
          MessageBox.Show(result)
        End Using
      Catch ex As System.Net.WebException
        Using streamReader = New StreamReader(ex.Response.GetResponseStream())
          Dim result = streamReader.ReadToEnd()
          'tbRegGuid.Text = GUID.ToString
          MessageBox.Show(String.Format("{0}{1}{2}", ex.Message, vbCrLf, result))
        End Using
      Catch ex As Exception
        MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error")
      End Try
    End If
  End Sub

  Private Sub btVerifyOTPMethod_Click(sender As Object, e As EventArgs) Handles btVerifyOTPMethod.Click
    If LoggedIn() Then

      Dim RequestURL = BaseURI + "Investor/VerifyOTPMethod" + "?OTP=" + tbOTPMethod.Text


      Dim httpWebRequest = DirectCast(WebRequest.Create(RequestURL), HttpWebRequest)
      httpWebRequest.ContentType = "application/json"

      Dim root As JToken = JObject.Parse(JsonToken)
      Dim Token As JToken = root("AuthToken")
      Dim ExpireDate As JToken = root("ExpiryDate")

      httpWebRequest.Headers.Set("Token", Token.ToString)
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
          'tbRegGuid.Text = GUID.ToString
          MessageBox.Show(result)
        End Using
      Catch ex As System.Net.WebException
        Using streamReader = New StreamReader(ex.Response.GetResponseStream())
          Dim result = streamReader.ReadToEnd()
          'tbRegGuid.Text = GUID.ToString
          MessageBox.Show(String.Format("{0}{1}{2}", ex.Message, vbCrLf, result))
        End Using
      Catch ex As Exception
        MsgBox(ex.Message, MsgBoxStyle.Exclamation, "Error")
      End Try
    End If
  End Sub



  Private Sub btRequestOTPTrade_Click(sender As Object, e As EventArgs) Handles btRequestOTPTrade.Click

    btRequestOTP_Click(sender, e)
  End Sub
End Class


Public Class TestUtils

  Public Shared Sub OverrideCertificateValidation()
    ServicePointManager.ServerCertificateValidationCallback = New RemoteCertificateValidationCallback(AddressOf RemoteCertValidate)
  End Sub

  Private Shared Function RemoteCertValidate(ByVal sender As Object, ByVal cert As X509Certificate, ByVal chain As X509Chain, ByVal [error] As System.Net.Security.SslPolicyErrors) As Boolean
    Return True
  End Function
End Class



