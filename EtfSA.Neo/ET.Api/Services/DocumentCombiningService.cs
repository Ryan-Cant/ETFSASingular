namespace ET.Api.Services
{
  using System;
  using System.Collections.Generic;
  using System.Drawing;
  using System.Drawing.Imaging;
  using System.IO;
  using System.Linq;
  using ET.Lib.Documents;
  using iText.Kernel.Pdf;
  using Singular.Documents;

  public class DocumentCombiningService
  {
    /// <summary>
    /// Combines 2 documents into 1. Deletes the original documents and inserts the combined document.
    /// </summary>
    /// <param name="documentName">Document name (excluding extension) to give to the combined document.</param>
    /// <returns>Saved document.</returns>
    public Document CombineAndSaveInvestorDocuments(int investorId, int documentId1, int documentId2, string documentName)
    {
      var document1 = DocumentHelper.GetInvestorDocument(documentId1, investorId);
      var document2 = DocumentHelper.GetInvestorDocument(documentId2, investorId);

      var newDocument = this.CombineDocuments<InvestorDocumentFile>(document1, document2, documentName);
      newDocument.InvestorId = investorId;

      var documentId = newDocument.Save().DocumentID;
      newDocument.SetDocumentID(documentId);

      document1.DeleteSelfGeneric();
      document2.DeleteSelfGeneric();

      return newDocument;
    }

    /// <summary>
    /// Combines 2 documents into 1.
    /// </summary>
    /// <param name="documentName">Document name (excluding extension) to give to the combined document.</param>
    /// <returns>Unsaved document.</returns>
    public TDocument CombineDocuments<TDocument>(Document document1, Document document2, string documentName)
      where TDocument : Document, new()
    {
      var newDocument = new TDocument();

      if (MimeTypes.MimeTypeMap.GetMimeType(document1.DocumentName) != MimeTypes.MimeTypeMap.GetMimeType(document2.DocumentName))
      {
        throw new Exception("Unable to combine files. Please ensure both files are of the same file type.");
      }

      if (document1.DocumentName.Contains(".pdf"))
      {
        newDocument.Document = this.CombinePDFs(document1, document2);
        newDocument.DocumentName = $"{documentName}.pdf";
      } 
      else 
      { 
        List<byte[]> Documents = new List<byte[]> { document1.Document, document2.Document };
        newDocument.Document = this.CombineImages(Documents);
        newDocument.DocumentName = $"{documentName}{Path.GetExtension(document1.DocumentName)}";
      }

      return newDocument;
    }

    // combines two pdfs into one
    public byte[] CombinePDFs(Document FrontDocument, Document BackDocument)
    {
      try
      {

        using (MemoryStream ms = new MemoryStream())
        using (PdfDocument pdf = new PdfDocument(new PdfWriter(ms).SetSmartMode(true)))
        {
          // Create reader from bytes
          using (MemoryStream memoryStream = new MemoryStream(FrontDocument.Document))
          {
            // Create reader from bytes
            using (PdfReader Reader = new PdfReader(memoryStream))
            {
              PdfDocument frontCardDoc = new PdfDocument(Reader);
              frontCardDoc.CopyPagesTo(1, frontCardDoc.GetNumberOfPages(), pdf);
            }
          }

          // Create reader from bytes
          using (MemoryStream memoryStream = new MemoryStream(BackDocument.Document))
          {
            // Create reader from bytes
            using (PdfReader reader = new PdfReader(memoryStream))
            {
              PdfDocument backCardDocument = new PdfDocument(reader);
              backCardDocument.CopyPagesTo(1, backCardDocument.GetNumberOfPages(), pdf);
            }
          }

          // Close pdf
          pdf.Close();

          // Return array
          return ms.ToArray();
        }

      }
      catch (Exception ex)
      {

        throw new Exception(ex.InnerException.ToString());
      }
    }

    // Combines a list of images into a single image
    private byte[] CombineImages(List<byte[]> Documents)
    {

      List<Bitmap> images = new List<Bitmap>();
      Bitmap finalImage = null;

      try
      {
        int width = 0;
        int height = 0;

        foreach (byte[] image in Documents)
        {

          var msInfo = new MemoryStream(image);
          //create a Bitmap from the file and add it to the list
          Bitmap bitmap = new Bitmap(msInfo);

          //update the size of the final bitmap
          width += bitmap.Width;
          height = bitmap.Height > height ? bitmap.Height : height;

          images.Add(bitmap);
        }

        //create a bitmap to hold the combined image
        finalImage = new Bitmap(width, height);

        //get a graphics object from the image so we can draw on it
        using (Graphics g = Graphics.FromImage(finalImage))
        {
          //set background color
          g.Clear(Color.White);

          //go through each image and draw it on the final image
          int offset = 0;
          foreach (Bitmap image in images)
          {
            g.DrawImage(image,
              new Rectangle(offset, 0, image.Width, image.Height));
            offset += image.Width;
          }
        }
        return ImageToByteArray(finalImage);
      }
      catch (Exception ex)
      {
        if (finalImage != null)
          finalImage.Dispose();

        throw ex;
      }
      finally
      {
        //clean up memory
        foreach (Bitmap image in images)
        {
          image.Dispose();
        }
      }

    }

    public static byte[] ImageToByteArray(Image img)
    {
      using (var stream = new MemoryStream())
      {
        var jpgEncoder = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
        EncoderParameters encoderParameters = new EncoderParameters(1);
        encoderParameters.Param[0] = new EncoderParameter(Encoder.Quality, 95L);

        img.Save(stream, jpgEncoder, encoderParameters);
        return stream.ToArray();
      }
    }
  }
}