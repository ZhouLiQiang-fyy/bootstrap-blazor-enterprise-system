using System.Drawing;
using System.Drawing.Imaging;

namespace PaasEnergy.Extensions
{
    /// <summary>
    /// 图片转换帮助类
    /// </summary>
    public static class ImageConverterExtension
    {
        /// <summary>
        /// 图片流转JPG格式流
        /// </summary>
        /// <param name="stream">图片流</param>
        /// <param name="quality">质量：0-100</param>
        /// <returns></returns>
        public static void ImageToJpgStream(Stream stream, Stream jpgStream, long quality = (long)50)
        {
            using (Image image = Image.FromStream(stream))
            {
                using (Bitmap bmp = new Bitmap(image.Width, image.Height))
                {
                    //设置分辨率
                    bmp.SetResolution(image.HorizontalResolution, image.VerticalResolution);

                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        // 设置背景为白色，默认会变黑色
                        g.Clear(System.Drawing.Color.White);
                        g.DrawImageUnscaled(image, Point.Empty);
                    }

                    // 设置JPG编码参数
                    EncoderParameters encoderParameters = new EncoderParameters(1);
                    EncoderParameter encoderParameter = new EncoderParameter(Encoder.Quality, quality);
                    encoderParameters.Param[0] = encoderParameter;

                    // 获取JPG编码器
                    ImageCodecInfo jpgEncoder = ImageCodecInfo.GetImageDecoders().FirstOrDefault(d => d.FormatID == ImageFormat.Jpeg.Guid);

                    // 保存图片为JPG格式流
                    bmp.Save(jpgStream, jpgEncoder, encoderParameters);

                    jpgStream.Position = 0;
                }
            }
        }
    }
}
