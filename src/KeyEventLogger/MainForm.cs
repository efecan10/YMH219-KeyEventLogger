namespace Homework;

public sealed class MainForm : StudioForm
{
    private readonly KeyLogService logger = new();
    private readonly RichTextBox log = Ui.Editor(true);
    private readonly TextBox input = Ui.Input("", 700);
    private readonly Label count = Ui.Label("0 olay", 210);
    private readonly Label indicator = Ui.Label("● Kayıt kapalı", 190);
    public MainForm() : base("Key Event Logger", "Klavye olaylarını kendi penceren içinde gözlemle ve yerel dosyaya aktar.", "02")
    {
        KeyPreview = true;
        input.PlaceholderText = "Deneme alanı: buraya yazabilirsin";
        log.Font = new Font("Consolas", 11);
        Body.Controls.Add(log);
        Body.Controls.Add(Ui.Bar(input));
        Body.Controls.Add(Ui.Bar(Ui.Button("Başlat", (_, _) => StartRecording(), true), Ui.Button("Durdur", (_, _) => StopRecording()), Ui.Button("Temizle", (_, _) => { logger.Clear(); log.Clear(); UpdateState(); }), Ui.Button("TXT kaydet", (_, _) => Save()), indicator, count));
        KeyDown += (_, e) => Add(e.KeyData.ToString(), "KeyDown");
        KeyUp += (_, e) => Add(e.KeyData.ToString(), "KeyUp");
        Activated += (_, _) => UpdateState();
        Deactivate += (_, _) => { if (logger.Recording) Report("Pencere odakta değil; hiçbir tuş kaydedilmiyor."); };
        UpdateState();
    }
    private void StartRecording() { logger.Start(); UpdateState(); input.Focus(); }
    private void StopRecording() { logger.Stop(); UpdateState(); }
    private void Add(string key, string kind)
    {
        var entry = logger.Record(key, kind, ContainsFocus && Form.ActiveForm == this);
        if (entry == null) return;
        if (log.Lines.Length >= 10000) log.Text = string.Join(Environment.NewLine, logger.Entries.Select(x => x.ToString())) + Environment.NewLine;
        else log.AppendText(entry + Environment.NewLine);
        log.SelectionStart = log.TextLength; log.ScrollToCaret(); UpdateState();
    }
    private void UpdateState()
    {
        indicator.Text = logger.Recording ? "● Kayıt açık" : "● Kayıt kapalı";
        indicator.ForeColor = logger.Recording ? Ui.Accent : Ui.Muted;
        int presses = logger.Entries.Count(x => x.Event == "KeyDown");
        count.Text = $"{logger.Entries.Count} olay · {presses} basış";
        Report(logger.Recording ? "Kayıt açık · Yalnızca bu pencere odaktayken tuş olayları alınır." : "Kayıt kapalı · Başlat düğmesiyle gözlemlemeye başlayabilirsin.");
    }
    private void Save()
    {
        using var dialog = new SaveFileDialog { Filter = "Metin dosyası|*.txt", FileName = "klavye-kayitlari.txt" };
        if (dialog.ShowDialog(this) == DialogResult.OK) Guard(() => { logger.Save(dialog.FileName); Report("Kayıtlar kaydedildi: " + dialog.FileName); });
    }
    public override Task PrepareCapture(int step)
    {
        if (step == 2)
        {
            logger.Start();
            foreach (var key in new[] { "Y", "M", "H", "Space", "D2", "D1", "D9" })
                foreach (var kind in new[] { "KeyDown", "KeyUp" }) logger.Record(key, kind, true);
            log.Text = string.Join(Environment.NewLine, logger.Entries);
            logger.Stop(); UpdateState();
            Report("Örnek olay gösterimi · Bu ekran görüntüsündeki olaylar demo verisidir.");
        }
        return Task.CompletedTask;
    }
}
