using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Imaging;

namespace WebCatV2
{
    public partial class Resize : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            String urlImg = Request.QueryString["urlImg"];
            EncoderParameters ep = new EncoderParameters(1);
            ep.Param[0] = new EncoderParameter(Encoder.Quality, (long)100);

            string imagepath = Server.MapPath("Pictures");

            System.Drawing.Bitmap FullsizeImage = new System.Drawing.Bitmap(imagepath + "/" + urlImg);

            int NewHeight = FullsizeImage.Height * 100 / FullsizeImage.Width;
            if (NewHeight > 100)
            {
                // Resize with height instead
                int NewWidth = FullsizeImage.Width * 100 / FullsizeImage.Height;
                NewHeight = 100;
            }

            System.Drawing.Image NewImage = FullsizeImage.GetThumbnailImage(100, NewHeight, null, System.IntPtr.Zero);

            // Save resized picture
            NewImage.Save(Response.OutputStream, ImageCodecInfo.GetImageEncoders()[1], ep);

            // Clear handle to original file so that we can overwrite it if necessary
            FullsizeImage.Dispose();

        }
    }
}
