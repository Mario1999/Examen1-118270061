namespace Examen1_118270061.Helpers;

public static class ImageBase64Helper
{
    public static string ImageFileToBase64(byte[] bytes)
        => Convert.ToBase64String(bytes);

    public static ImageSource? Base64ToImageSource(string base64)
    {
        if (string.IsNullOrWhiteSpace(base64)) return null;
        var bytes = Convert.FromBase64String(base64);
        return ImageSource.FromStream(() => new MemoryStream(bytes));
    }
}
