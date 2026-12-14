using ZXing.Net.Maui;
using cashback_domain.Entities.Cards.Discount_Card;
using cashback_infrastructure.DB;

namespace cashback_infrastructure
{
    public static class BarcodeExtensions
    {
        private static Dictionary<string, BarcodeFormat> stringToBarcodeType;
        public static IReadOnlyDictionary<string, BarcodeFormat> StringToBarcodeType => 
            stringToBarcodeType ??= 
            typeof(BarcodeFormat)
                .GetFields()
                .Where(_field => _field.IsLiteral)
                .ToDictionary(
                    _field => _field.Name.ToLower(),
                    _field => (BarcodeFormat)_field.GetRawConstantValue(),
                    StringComparer.OrdinalIgnoreCase);

        public static BarcodeFormat ToBarcodeFormat(this string stringFormat)
        {
            return StringToBarcodeType.TryGetValue(stringFormat.ToLower(), out var fmt)
                    ? fmt
                    : throw new KeyNotFoundException($"Тип штрихкода {stringFormat} не существует!");
        }

        public static IBarcode ToIBarcode(this BarcodeResult barcode)
        {
            return new BarcodeFromDB(barcode.Format.ToString(), barcode.Value);
        }

        public static BarcodeResult ToBarcodeResult(this IBarcode barcode)
        {
            return new BarcodeResult()
            {
                Format = barcode.Format.ToBarcodeFormat(),
                Value = barcode.Value
            };
        }
    }
}
