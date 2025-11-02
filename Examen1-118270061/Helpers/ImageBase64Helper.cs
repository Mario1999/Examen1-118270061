using System;
using System.IO;
using Microsoft.Maui.Controls;

namespace Examen1_118270061.Helpers
{
    public static class ImageBase64Helper
    {
        public static string ImageFileToBase64(byte[] imageBytes) => Convert.ToBase64String(imageBytes);

        public static ImageSource? Base64ToImageSource(string? base64)
        {
            if (string.IsNullOrWhiteSpace(base64)) return null;
            try
            {
                var bytes = Convert.FromBase64String(base64);
                return ImageSource.FromStream(() => new MemoryStream(bytes));
            }
            catch
            {
                return null;
            }
        }
    }
}
