using Avalonia.Controls;

namespace GraphAlgorithmFramework.UI;

// Hộp thoại có/không dùng chung. Cách dùng: bool ok = await new ConfirmDialog("...").ShowDialog<bool>(this);
public partial class ConfirmDialog : Window
{
    public ConfirmDialog() : this(string.Empty)
    {
    }

    public ConfirmDialog(string message)
    {
        InitializeComponent();
        MessageText.Text = message;
        ConfirmButton.Click += (_, _) => Close(true);
        CancelButton.Click += (_, _) => Close(false);
    }
}
