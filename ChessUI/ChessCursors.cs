using System.IO;
using System.Windows;
using System.Windows.Input;

namespace ChessUI
{
    public static class ChessCursors
    {

        public static readonly Cursor WhiteCursor = LoadCursor("Assets/white_cursor.cur");
        public static readonly Cursor BlackCursor = LoadCursor("Assets/black_cursor.cur");

        private static Cursor LoadCursor(string filePath)
        {
            Stream stream = Application.GetResourceStream(new Uri(filePath, UriKind.Relative)).Stream;
            return new Cursor(stream, true);
        }
    }
}