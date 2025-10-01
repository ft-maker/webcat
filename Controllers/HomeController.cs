using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebCatV2.Models;
using System.Data;
using System.Dynamic;
using System.Web.Helpers;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace WebCatV2.Controllers
{
    public class HomeController : Controller
    {
        //
        // GET: /Home/
        public ActionResult Index()
        {
            String Lang = Request.QueryString["lang"];

            if (Lang == null)
                Lang = "ita";

            ViewData["Lang"] = Lang;

            return View();
        }

        public ActionResult DdlFamily(string Lang)
        {
            ArticoliDataContext contex = new ArticoliDataContext();


            if (Lang == null)
                Lang = "ita";

            Dictionary<int, string> famiglie = contex.PopulateFamiglia(Lang);

            return View(famiglie);
        }

        //devo leggere i dati dell post fatto in jquery
        //dopo passo il valore al model che mi ritorna i dati

        public ActionResult GridFamily(string search, string idFamily, string Lang)
        {
            DataFamilyModel contex = new DataFamilyModel();
            ViewData["Lang"] = Lang;

            //ritorno una lista con tutti i campi che mi servono per popoolare la gridview
            List<dynamic> DataFamily = contex.GetDatafamily(search, idFamily, Lang);

            return View(DataFamily);

        }


        public ActionResult Resizeimage(string urlImg)
        {

            EncoderParameters ep = new EncoderParameters(1);
            ep.Param[0] = new EncoderParameter(Encoder.Quality, (long)100);

            string imagepath = Server.MapPath("pictures");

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

            return View();
        }

    }
}
