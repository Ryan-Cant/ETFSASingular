namespace ET.Api.Models.Catalogue
{
    public class Strategy : APIModelBase
    {
        /// <summary>
        /// Unique Identifier used to identify a Strategy
        /// </summary>
        public int StrategyID { get; set; }

        /// <summary>
        /// Name of the Strategy
        /// </summary>
        public string StrategyName { get; set; }
    }
}