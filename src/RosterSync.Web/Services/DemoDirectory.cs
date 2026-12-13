using RosterSync.Core;

namespace RosterSync.Web.Services;

/// <summary>
/// A made-up source and target, held in memory, so the app runs with nothing
/// else installed. Every name and address here is invented.
/// </summary>
public class DemoDirectory
{
    public List<Person> Source { get; } =
    [
        new("1001", "Ada Birch", "ada.birch@example.com", IsActive: true),
        new("1002", "Ben Maple", "ben.maple@example.com", IsActive: true),
        new("1003", "Cara Aspen-Reed", "cara.aspen-reed@example.com", IsActive: true),
        new("1004", "Dev Cedar", "dev.cedar@example.com", IsActive: false),
        new("1005", "Eli Rowan", "eli.rowan@example.com", IsActive: true),
        new("1006", "Fay Linden", "fay.linden@example.com", IsActive: false),
    ];

    public List<Account> Target { get; } =
    [
        new("1001", "Ada Birch", "ada.birch@example.com", IsEnabled: true),
        new("1003", "Cara Aspen", "cara.aspen@example.com", IsEnabled: true),
        new("1004", "Dev Cedar", "dev.cedar@example.com", IsEnabled: true),
        new("1005", "Eli Rowan", "eli.rowan@example.com", IsEnabled: false),
        new("1006", "Fay Linden", "fay.linden@example.com", IsEnabled: false),
        new("1007", "Gus Alder", "gus.alder@example.com", IsEnabled: true),
        new(null, "Front desk kiosk", "kiosk@example.com", IsEnabled: true),
    ];
}