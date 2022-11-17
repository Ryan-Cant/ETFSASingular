namespace ET.Api.Models.Catalogue
{
    public class DocumentType : APIModelBase
    {
        /// <summary>
        /// Unique Identifier used to identify a document Type
        /// </summary>
        public int DocumentTypeID { get; set; }

        /// <summary>
        /// A type of a document
        /// </summary>
        public string DocumentTypeName { get; set; }
    }
}