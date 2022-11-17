namespace ET.Api.Models.Catalogue
{
    public class Country : APIModelBase
    {
        /// <summary>
        /// Unique Identifier used to identify a Country
        /// </summary>
        public int CountryID { get; set; }

        /// <summary>
        /// Name of the Country
        /// </summary>
        public string CountryName { get; set; }
    }
}
