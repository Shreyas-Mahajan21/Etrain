using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;

namespace EmailService.Services
{
    public class QrCodeService
    {
        public byte[] GenerateQr(string content)
        {
            QRCodeGenerator qrGen = new QRCodeGenerator();
            QRCodeData data = qrGen.CreateQrCode(content, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(data);
            Bitmap bmp = qrCode.GetGraphic(20);

            using var ms = new MemoryStream();
            bmp.Save(ms, ImageFormat.Png);
            return ms.ToArray();
        }
    }
}