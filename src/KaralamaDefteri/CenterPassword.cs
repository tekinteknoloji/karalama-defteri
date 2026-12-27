using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace KaralamaDefteri;

public sealed partial class Center
{
    private void OpenPasswordGenerator()
    {
        var window = Owned("Şifre üretici", 500, 420);
        window.SizeToContent = SizeToContent.Height;
        var panel = new StackPanel { Margin = new Thickness(22) };
        window.Content = panel;
        var output = new TextBlock { FontFamily = new FontFamily("Consolas"), FontSize = 20,
            TextWrapping = TextWrapping.Wrap, MinHeight = 76, Padding = new Thickness(12) };
        output.SetResourceReference(TextBlock.BackgroundProperty, "SurfaceBrush");
        panel.Children.Add(output);
        var length = new Slider { Minimum = 8, Maximum = 64, Value = 20, IsSnapToTickEnabled = true,
            TickFrequency = 1, Margin = new Thickness(0, 6, 0, 14) };
        System.Windows.Automation.AutomationProperties.SetName(length, "Şifre uzunluğu");
        var label = new TextBlock { Margin = new Thickness(0, 14, 0, 0), FontWeight = FontWeights.SemiBold };
        panel.Children.Add(label);
        panel.Children.Add(length);
        var options = new System.Windows.Controls.Primitives.UniformGrid { Columns = 2 };
        panel.Children.Add(options);
        CheckBox Option(Panel parent, string caption, bool enabled = true)
        {
            var box = new CheckBox { Content = caption, IsChecked = enabled, Margin = new Thickness(0, 5, 0, 5) };
            parent.Children.Add(box);
            return box;
        }
        var upper = Option(options, "Büyük harf (A–Z)");
        var lower = Option(options, "Küçük harf (a–z)");
        var digits = Option(options, "Rakam (0–9)");
        var symbols = Option(options, "Sembol (!@#…)");
        var similar = Option(panel, "Benzer karakterleri çıkar (0 O 1 I l)", false);
        var status = new TextBlock { Margin = new Thickness(0, 16, 0, 12), TextWrapping = TextWrapping.Wrap };
        panel.Children.Add(status);
        var actions = new System.Windows.Controls.Primitives.UniformGrid { Rows = 1 };
        panel.Children.Add(actions);
        var copy = Button("Kopyala", () =>
        {
            try
            {
                Clipboard.SetText(output.Text);
                _ = ClearCode(output.Text, ClipboardSequence());
                status.Text = "Kopyalandı. Pano değişmezse 30 saniye sonra temizlenir.";
            }
            catch (System.Runtime.InteropServices.ExternalException) { status.Text = "Pano meşgul. Tekrar deneyin."; }
        });
        copy.SetResourceReference(StyleProperty, "PrimaryButton");
        actions.Children.Add(Button("Yeniden üret", Generate));
        actions.Children.Add(copy);
        void Generate()
        {
            label.Text = $"Uzunluk · {(int)length.Value} karakter";
            copy.IsEnabled = new[] { upper, lower, digits, symbols }.Any(b => b.IsChecked == true);
            output.Text = copy.IsEnabled ? PasswordGenerator.Generate((int)length.Value, upper.IsChecked == true,
                lower.IsChecked == true, digits.IsChecked == true, symbols.IsChecked == true, similar.IsChecked == true) : "";
            status.Text = copy.IsEnabled ? "Şifre kaydedilmez. Kopyalarsanız pano geçmişinde kalabilir." : "En az bir karakter türü seçin.";
        }
        foreach (var box in new[] { upper, lower, digits, symbols, similar }) box.Click += (_, _) => Generate();
        length.ValueChanged += (_, _) => Generate();
        window.PreviewKeyDown += (_, e) => { if (e.Key == Key.Escape) window.Close(); };
        Generate();
        window.ShowDialog();
    }
}
