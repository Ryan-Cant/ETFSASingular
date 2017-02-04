Imports System.IO
Imports System.Runtime.InteropServices

Public Class MimeTypeHandler

  ' TODO: Old Method for 32bit i think??
  '<DllImport("urlmon.dll", CharSet:=CharSet.Auto)> _
  'Private Shared Function FindMimeFromData(pBC As System.UInt32, <MarshalAs(UnmanagedType.LPStr)> pwzUrl As System.String, <MarshalAs(UnmanagedType.LPArray)> pBuffer As Byte(), cbSize As System.UInt32, <MarshalAs(UnmanagedType.LPStr)> pwzMimeProposed As System.String, dwMimeFlags As System.UInt32, _
  'ByRef ppwzMimeOut As System.UInt32, dwReserverd As System.UInt32) As System.UInt32
  'End Function

  ' TODO: Impliment this in library if it is safe.
  <DllImport("urlmon.dll", CharSet:=CharSet.Unicode, ExactSpelling:=True, SetLastError:=False)> _
  Private Shared Function FindMimeFromData(pBC As IntPtr,
                                           <MarshalAs(UnmanagedType.LPWStr)> pwzUrl As String,
                                           <MarshalAs(UnmanagedType.LPArray, ArraySubType:=UnmanagedType.I1, SizeParamIndex:=3)> pBuffer As Byte(),
                                            cbSize As Integer,
                                           <MarshalAs(UnmanagedType.LPWStr)> pwzMimeProposed As String,
                                           dwMimeFlags As Integer,
                                           ByRef ppwzMimeOut As IntPtr,
                                           dwReserved As Integer) As Integer
  End Function


  ''' <summary>
  ''' Returns MIME type of a file based on the file binary data rather than the file extension.
  ''' </summary>
  ''' <param name="filename"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Shared Function getMimeFromFile(filename As String) As String

    If Not File.Exists(filename) Then
      Throw New FileNotFoundException(filename & Convert.ToString(" not found"))
    End If

    Dim fs As New FileStream(filename, FileMode.Open)
    Return getMimeFromFileStream(fs)

  End Function

  ''' <summary>
  ''' Returns MIME type of a file based on the file binary data rather than the file extension.
  ''' </summary>
  ''' <param name="fileStream"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Shared Function getMimeFromFileStream(fileStream As FileStream) As String

    If Singular.Misc.IsNullNothingOrEmpty(fileStream) AndAlso fileStream.Length > 0 Then

      Dim MaxContent As Integer = fileStream.Length
      Dim buffer As Byte() = New Byte(MaxContent - 1) {}
      Using fileStream
        fileStream.Read(buffer, 0, CInt(fileStream.Length))
      End Using

      Return getMimeFromFileBytes(buffer)
    Else

      Return "unknown/unknown"

    End If

  End Function


  ''' <summary>
  ''' Returns MIME type of a file based on the file binary data rather than the file extension.
  ''' </summary>
  ''' <param name="FileBytes"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Shared Function getMimeFromFileBytes(ByVal FileBytes As Byte()) As String

    If Singular.Misc.IsNullNothingOrEmpty(FileBytes) Then
      Throw New Exception("FileBytes not supplied.")
    End If

    If Not FileBytes.Length > 0 Then
      Return "unknown/unknown"
    End If

    Dim MaxContent As Integer = FileBytes.Length
    If (MaxContent > 4096) Then MaxContent = 4096

    Dim buffer As Byte() = New Byte(MaxContent - 1) {}
    Array.Copy(FileBytes, 0, buffer, 0, MaxContent)


    Try
      Dim mimetype As IntPtr
      FindMimeFromData(0, Nothing, buffer, MaxContent, Nothing, 0, mimetype, 0)
      'Dim mimeTypePtr As System.IntPtr = New IntPtr(mimetype)
      Dim mime As String = Marshal.PtrToStringUni(mimetype)
      Marshal.FreeCoTaskMem(mimetype)
      Return mime
    Catch e As Exception
      Return "unknown/unknown"
    End Try

  End Function


  '' TODO: This can be made more dynamic.
  ''' <summary>
  ''' Checks that the mime type for a file is one of the allowed import types
  ''' </summary>
  ''' <param name="MimeType"></param>
  ''' <returns></returns>
  ''' <remarks></remarks>
  Public Shared Function CheckAllowedFileType(MimeType As String) As Boolean


    Select Case MimeType
      Case ".gif", "image/gif"
        Return True
      Case ".jpg", "jpeg", "image/jpeg", "image/pjpeg"
        Return True
      Case ".png", "image/png", "image/x-png"
        Return True
      Case ".pdf", "application/pdf"
        Return True
      Case "tif", "tiff", "image/tiff", "image/x-tiff"
        Return True
    End Select


    Return False

  End Function

End Class
