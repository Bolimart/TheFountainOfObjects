namespace ConsoleImage;

using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;

public class ConsoleImage
{
    //  --  PROPRETIES & FIELDS  --
    
    private Image<Rgba32> image;
    
    //  --  CONSTRUCTORS  --
    
    public ConsoleImage(string path)
    {
        image = Image.Load<Rgba32>(path);
    }

    public ConsoleImage(Image<Rgba32> image)
    {
        this.image = image;
    }
    
    //  --  METHODS  --

    public void Print(Point spriteSheetPosition, (int, int) size)
    {
        for (int i = spriteSheetPosition.X; i < spriteSheetPosition.X + size.Item1; i++)
        {
            for (int j = spriteSheetPosition.Y; j < spriteSheetPosition.Y + size.Item2; j++)
            {
                
                Rgba32 pixel = image[j, i];
                Console.Write(pixel.A == 0 ? "  " : $"\e[48;2;{pixel.R};{pixel.G};{pixel.B}m  \e[0m");
            }
            Console.WriteLine();
        }
    
    }
    
    public void Print() => Print(new Point(0, 0), (image.Height, image.Width));
    
    public void Print(Point position)
    {
        for (int i = 0; i < image.Height; i++)
        {
            for (int j = 0; j < image.Width; j++)
            {
                Rgba32 pixel = image[j, i];
                Console.SetCursorPosition(position.X + j * 2, position.Y + i);
                Console.Write(pixel.A == 0 ? "" : $"\e[48;2;{pixel.R};{pixel.G};{pixel.B}m  \e[0m");
            }

            Console.WriteLine();
        }

        Console.SetCursorPosition(0, Console.BufferHeight - 1);
    }

    public void Print(Point position, Point spriteSheetPosition, (int, int) size)
    {
        for (int i = 0; i < size.Item1; i++)
        {
            for (int j = 0; j < size.Item2; j++)
            {
                Rgba32 pixel = image[i + spriteSheetPosition.X, j + spriteSheetPosition.Y];
                Console.SetCursorPosition(position.X + i * 2, position.Y + j);
                Console.Write(pixel.A == 0 ? "" : $"\e[48;2;{pixel.R};{pixel.G};{pixel.B}m  \e[0m");
            }
        }
    }

    public void Dispose() => image.Dispose();
}

public record Point(int X, int Y);