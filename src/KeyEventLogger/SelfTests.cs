namespace Homework;

public static class SelfTests
{
    public const string Summary = "Inactive and stopped capture blocked; key timestamps, start/stop, clear and UTF-8 export verified.";
    public static Task Run()
    {
        var log = new KeyLogService();
        Ui.Require(log.Record("A", "KeyDown", true) == null, "Stopped capture");
        log.Start(); Ui.Require(log.Record("A", "KeyDown", false) == null, "Outside form capture");
        log.Record("Ş", "KeyDown", true); log.Record("Ş", "KeyUp", true);
        Ui.Require(log.Entries.Count == 2 && log.Entries[0].Time <= DateTimeOffset.Now, "Events");
        string path = Path.GetTempFileName();
        try { log.Save(path); Ui.Require(File.ReadAllText(path).Contains("Ş"), "UTF8 export"); } finally { File.Delete(path); }
        log.Stop(); log.Record("B", "KeyDown", true); Ui.Require(log.Entries.Count == 2, "Stop");
        log.Clear(); Ui.Require(log.Entries.Count == 0, "Clear");
        return Task.CompletedTask;
    }
}
