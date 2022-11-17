namespace ET.Api.Models.Instruments
{
    public class InstrumentProvider : APIModelBase
    {
        /// <summary>
        /// Unique Identifier used to identify an Instrument Provider
        /// </summary>
        public int InstrumentProviderID { get; set; }

        /// <summary>
        /// Name of the Instrument Provider
        /// </summary>
        public string InstrumentProviderName { get; set; }

        /// <summary>
        /// Unique Identifier used to identity an Image
        /// </summary>
        public int ImageID { get; set; }
    }
}