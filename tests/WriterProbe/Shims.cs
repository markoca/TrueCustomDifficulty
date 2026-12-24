// Minimal WPF stand-ins so the writer, catalog and view models build headless (net10.0, no WindowsDesktop pack).
namespace System.Windows
{
    public enum MessageBoxButton { OK, OKCancel, YesNo, YesNoCancel }
    public enum MessageBoxImage { None, Error, Warning, Information, Question }
    public enum MessageBoxResult { None, OK, Cancel, Yes, No }
    public static class MessageBox
    {
        public static MessageBoxResult Show(string a, string? b = null, MessageBoxButton c = MessageBoxButton.OK, MessageBoxImage d = MessageBoxImage.None)
        { Console.Error.WriteLine("MSGBOX: " + b + ": " + a); return MessageBoxResult.OK; }
    }
}
namespace System.Windows.Data
{
    public interface ICollectionView
    {
        Predicate<object>? Filter { get; set; }
        System.Collections.ObjectModel.Collection<object> GroupDescriptions { get; }
        void Refresh();
    }
    public sealed class PropertyGroupDescription { public PropertyGroupDescription(string name) { } }
    public static class CollectionViewSource
    {
        private sealed class View : ICollectionView
        {
            public Predicate<object>? Filter { get; set; }
            public System.Collections.ObjectModel.Collection<object> GroupDescriptions { get; } = new();
            public void Refresh() { }
        }
        public static ICollectionView GetDefaultView(object source) => new View();
    }
}

namespace Microsoft.Win32
{
    public class FileDialog
    {
        public string Title { get; set; } = ""; public string Filter { get; set; } = "";
        public string DefaultExt { get; set; } = ""; public bool AddExtension { get; set; }
        public string FileName { get; set; } = ""; public string InitialDirectory { get; set; } = "";
        public bool CheckFileExists { get; set; } public bool Multiselect { get; set; } public bool OverwritePrompt { get; set; }
        public bool? ShowDialog() => false;
    }
    public sealed class SaveFileDialog : FileDialog { }
    public sealed class OpenFileDialog : FileDialog { }
}
