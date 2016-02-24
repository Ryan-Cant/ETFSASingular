Imports System.Security.Cryptography

Namespace Security

  <Serializable()>
  Public Class Crypto

    Public Shared Function TextToBytes(Text As String) As Byte()

      Dim utf8 As New System.Text.UTF8Encoding
      Return utf8.GetBytes(Text)

    End Function

    Public Shared Function BytesToText(bytes As Byte()) As String

      Dim utf8 As New System.Text.UTF8Encoding
      Return utf8.GetString(bytes)

    End Function


    Private Shared rngCsp As New RNGCryptoServiceProvider()
    Private Shared nGen As New Random

    Const SaltLength = 32

    Public Shared Function CreateSalt() As Byte()

      Dim saltData(SaltLength - 1) As Byte
      rngCsp.GetNonZeroBytes(saltData)
      Return saltData

    End Function

    Public Shared Function GenerateOTP() As String

      Return nGen.Next(1000, 9999)

    End Function


  End Class
End Namespace


