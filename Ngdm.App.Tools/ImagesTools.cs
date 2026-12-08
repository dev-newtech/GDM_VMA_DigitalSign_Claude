using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ngdm.App.Tools
{
    public static class ImagesTools
    {

        public static bool Resize_Picture(string Org, string Des)
        {
            ImageCodecInfo myImageCodecInfo;
            System.Drawing.Imaging.Encoder myEncoder;
            EncoderParameter myEncoderParameter;
            EncoderParameters myEncoderParameters;

            System.Drawing.Bitmap NewBMP;
            System.Drawing.Graphics graphicTemp;
            System.Drawing.Bitmap bmp = new System.Drawing.Bitmap(Org);



            int pourcentage = decimal.ToInt32((200 * 100) / bmp.Size.Width);
            //double pourcentage = Math.Round((200 * 100) / (double)(bmp.Size.Width), 2, MidpointRounding.AwayFromZero);
            //pourcentage = Math.Round(pourcentage, 0);
            //int Ipencent = pourcentage.ToIntValue();
            int newWidth = decimal.ToInt32((bmp.Size.Width * pourcentage) / 100);
            int newHeight = decimal.ToInt32((bmp.Size.Height * pourcentage) / 100);

            // Create a Bitmap object based on a BMP file.
            NewBMP = new System.Drawing.Bitmap(bmp, newWidth, newHeight);

            // Get an ImageCodecInfo object that represents the JPEG codec.
            myImageCodecInfo = GetEncoderInfo("image/jpeg");

            // Create an Encoder object based on the GUID

            // for the Quality parameter category.
            myEncoder = System.Drawing.Imaging.Encoder.Quality;

            // Create an EncoderParameters object.

            // An EncoderParameters object has an array of EncoderParameter

            // objects. In this case, there is only one

            // EncoderParameter object in the array.
            myEncoderParameters = new EncoderParameters(1);



            // Save the bitmap as a JPEG file with quality level 75.
            myEncoderParameter = new EncoderParameter(myEncoder, 100L);
            myEncoderParameters.Param[0] = myEncoderParameter;
            NewBMP.Save(Des, myImageCodecInfo, myEncoderParameters);
            NewBMP.Dispose();
            bmp.Dispose();
            return true;
        }


        private static ImageCodecInfo GetEncoderInfo(string mimeType)
        {
            foreach (ImageCodecInfo codec in ImageCodecInfo.GetImageEncoders())
                if (codec.MimeType == mimeType)
                    return codec;

            return null;
        }

    }
}
