using SkiaSharp;
using ZXing.Net.Maui;

namespace cashback_infrastructure
{
    public class BarcodeGenerators
    {
        //размер, формат, цвета кодов можно выбрать общие для нашего приложения и задать здесь
        //если нам нужны разные форматы (например, qr) - сделать разные методы или добавить параматр?
        //static BarcodeGeneratorOptions ean13GeneratorOptions = new BarcodeGeneratorOptions
        //{
        //    Format = BarcodeFormat.Ean13,
        //    Width = 512,
        //    Height = 256,
        //    Margin = 2,
        //    ForegroundColor = Colors.Black,
        //    BackgroundColor = Colors.White

        //};

        ////создает баркод для заданного значения и сохраняет его по заданному имени файла
        //public static async void GenerateEan13BarcodeToFile(string value, string filename)
        //{
        //    var filePath = Path.Combine(FileSystem.AppDataDirectory, filename);
        //    await BarcodeGenerator.WriteToFileAsync(
        //      value,
        //      filePath,
        //      ean13GeneratorOptions
        //     );
        //}

        ////создает баркод для значения и пишет его в заданный поток
        //public static async void GenerateEan13BarcodeToSream(string value, Stream stream)
        //{
        //    await BarcodeGenerator.WriteToStreamAsync(
        //      value,
        //      stream,
        //      ean13GeneratorOptions);
        //}

        //генерирует код заданного формата и размера в поток
        public static async Task GenerateFormatToStream(BarcodeResult barcodeData, Stream stream, int width, int height)
        {
            await BarcodeGenerator.WriteToStreamAsync(
              barcodeData.Value,
              stream,
              new BarcodeGeneratorOptions
              {
                  Format = barcodeData.Format,
                  Width = width,
                  Height = height,
                  Margin = 2,
                  ForegroundColor = Colors.Black,
                  BackgroundColor = Colors.White
              }
              );
        }

        //генерирует код заданного формата и размера в файл
        public static async Task GenerateFormatToFile(BarcodeResult barcodeData, string filePath, int width, int height)
        {
            await BarcodeGenerator.WriteToFileAsync(
                barcodeData.Value,
                filePath,
                new BarcodeGeneratorOptions
                {
                    Format = barcodeData.Format,
                    Width = width,
                    Height = height,
                    Margin = 2,
                    ForegroundColor = Colors.Black,
                    BackgroundColor = Colors.White
                }
                );
        }

        public static async Task GenerateVerticalFullscreenAsync(
            BarcodeResult barcodeData,
            Stream outputStream,
            int screenWidth,
            int screenHeight)
        {
            // Генерируем горизонтальный во «временный» поток с перевёрнутыми пропорциями:
            // после поворота на 90° его ширина станет screenHeight, а высота — screenWidth.
            using var temp = new MemoryStream();

            await BarcodeGenerator.WriteToStreamAsync(
                barcodeData.Value,
                temp,
                new BarcodeGeneratorOptions
                {
                    Format = barcodeData.Format,
                    Width = screenHeight,
                    Height = screenWidth,
                    Margin = 20,
                    ForegroundColor = Colors.Black,
                    BackgroundColor = Colors.White
                });

            temp.Position = 0;

            // Поворачиваем картинку на 90° по часовой стрелке
            using var original = SKBitmap.Decode(temp);
            using var rotated = new SKBitmap(original.Height, original.Width);
            using (var canvas = new SKCanvas(rotated))
            {
                canvas.Translate(rotated.Width, 0);
                canvas.RotateDegrees(90);
                canvas.DrawBitmap(original, new SKPoint(0, 0), new SKSamplingOptions());
            }

            using var image = SKImage.FromBitmap(rotated);
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);
            data.SaveTo(outputStream);
        }
    }
}
