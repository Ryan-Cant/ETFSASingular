namespace EtfSA.Notifications.App.Templates;

using Neo.NotificationServer.Models;

/// <summary>
/// Model for the monthly statement email notification.
/// </summary>
public class MonthlyStatementModel : NotificationModel
{
    /// <summary>
    /// Gets or sets the investor's display name.
    /// </summary>
    public string RecipientName { get; set; } = string.Empty;

    /// <summary>
    /// Returns example data for template preview.
    /// </summary>
    /// <returns>A <see cref="MonthlyStatementModel"/> populated with sample data.</returns>
    public static MonthlyStatementModel GetExampleData() => new MonthlyStatementModel
    {
        RecipientName = "John Smith",
        Recipient = new Recipient { EmailAddress = "john.smith@example.com" },
    };
}
