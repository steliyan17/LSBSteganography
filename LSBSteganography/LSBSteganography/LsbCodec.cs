using System;
using System.Drawing;
using System.Text;

namespace LSBSteganography;

public static class LsbCodec
{
    private const int HeaderBytes = 4;
    private const int HeaderBits = HeaderBytes * 8;

    public static int GetCapacityBytes(Bitmap image)
    {
        long totalBits = (long)image.Width * image.Height * 3;
        return (int)Math.Max(0, (totalBits - HeaderBits) / 8);
    }

    public static void EmbedMessage(Bitmap image, string message)
    {
        byte[] payload = Encoding.UTF8.GetBytes(message);

        int capacity = GetCapacityBytes(image);

        if (payload.Length > capacity)
        {
            throw new Exception(
                $"Съобщението е твърде дълго! Максимумът е {capacity} байта.");
        }

        byte[] header =
        {
            (byte)(payload.Length >> 24),
            (byte)(payload.Length >> 16),
            (byte)(payload.Length >> 8),
            (byte)payload.Length
        };

        int bitIndex = 0;

        foreach (byte b in header)
        {
            for (int bit = 7; bit >= 0; bit--)
            {
                WriteBit(image, bitIndex++, (b >> bit) & 1);
            }
        }

        foreach (byte b in payload)
        {
            for (int bit = 7; bit >= 0; bit--)
            {
                WriteBit(image, bitIndex++, (b >> bit) & 1);
            }
        }
    }

    public static string ExtractMessage(Bitmap image)
    {
        byte[] header = new byte[HeaderBytes];

        for (int i = 0; i < HeaderBits; i++)
        {
            int bit = ReadBit(image, i);
            header[i / 8] |= (byte)(bit << (7 - i % 8));
        }

        int length =
            (header[0] << 24) |
            (header[1] << 16) |
            (header[2] << 8) |
            header[3];

        int capacity = GetCapacityBytes(image);

        if (length < 0 || length > capacity)
        {
            throw new Exception(
                "Не е открито валидно съобщение или изображението е повредено.");
        }

        byte[] payload = new byte[length];

        for (int i = 0; i < length * 8; i++)
        {
            int bit = ReadBit(image, HeaderBits + i);

            payload[i / 8] |=
                (byte)(bit << (7 - i % 8));
        }

        return Encoding.UTF8.GetString(payload);
    }

    private static void WriteBit(Bitmap image, int bitIndex, int bit)
    {
        int pixelIndex = bitIndex / 3;
        int channel = bitIndex % 3;

        int x = pixelIndex % image.Width;
        int y = pixelIndex / image.Width;

        Color pixel = image.GetPixel(x, y);

        int r = pixel.R;
        int g = pixel.G;
        int b = pixel.B;

        if (channel == 0)
            r = (r & 254) | bit; 
        else if (channel == 1)
            g = (g & 254) | bit;
        else
            b = (b & 254) | bit;

        image.SetPixel(x, y,
            Color.FromArgb(pixel.A, r, g, b));
    }

    private static int ReadBit(Bitmap image, int bitIndex)
    {
        int pixelIndex = bitIndex / 3;
        int channel = bitIndex % 3;

        int x = pixelIndex % image.Width;
        int y = pixelIndex / image.Width;

        Color pixel = image.GetPixel(x, y);

        return channel switch
        {
            0 => pixel.R & 1,
            1 => pixel.G & 1,
            _ => pixel.B & 1
        };
    }
}
