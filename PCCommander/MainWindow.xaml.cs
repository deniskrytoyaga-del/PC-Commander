using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;

namespace PCCommander;

public partial class MainWindow : Window
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    private class MemoryStatus
    {
        public uint Length = (uint)Marshal.SizeOf<MemoryStatus>();
        public uint MemoryLoad;
        public ulong TotalPhysical;
        public ulong AvailablePhysical;
        public ulong TotalPageFile;
        public ulong AvailablePageFile;
        public ulong TotalVirtual;
        public ulong AvailableVirtual;
        public ulong AvailableExtendedVirtual;
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    private static extern bool GlobalMemoryStatusEx([In, Out] MemoryStatus buffer);

    public MainWindow()
    {
        InitializeComponent();
        LoadSystemSummary();
    }

    private void LoadSystemSummary()
    {
        try
        {
            OsValue.Text = Environment.OSVersion.VersionString;
            CpuValue.Text = Environment.GetEnvironmentVariable("PROCESSOR_IDENTIFIER") ?? "Недоступно";

            var memory = new MemoryStatus();
            if (GlobalMemoryStatusEx(memory))
                MemoryValue.Text = $"{memory.TotalPhysical / 1024d / 1024 / 1024:0.0} ГБ";
            else
                MemoryValue.Text = "Недоступно";

            StatusText.Text = $"Данные Windows получены · {DateTime.Now:T}";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Не удалось получить часть сведений: {ex.Message}";
        }
    }

    private void Refresh_Click(object sender, RoutedEventArgs e) => LoadSystemSummary();

    private void Navigation_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string section)
            return;

        PageTitle.Text = section;
        PageSubtitle.Text = section == "Главная"
            ? "Состояние компьютера и быстрый доступ к модулям"
            : "Раздел подготовлен; функциональность будет подключаться отдельными рабочими модулями.";

        if (section == "Главная")
        {
            LoadSystemSummary();
            return;
        }

        MessageBox.Show(
            $"Раздел «{section}» добавлен в навигацию, но его функциональность ещё не реализована. Здесь не будут показываться фиктивные данные.",
            "PC Commander — в разработке",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }
}
