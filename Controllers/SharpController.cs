using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;

using WebCatV2.Models;

using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic;
using System.Reflection;
using System.Text.RegularExpressions;

namespace WebCatV2.Controllers
{
    public class SharpController : Controller
    {
        //
        // GET: /Sharp/

        Font fontText = FontFactory.GetFont("ARIAL", 6);

        Font fontCode = FontFactory.GetFont("ARIAL", 20, Font.BOLD);
        Font fontDescrizione = FontFactory.GetFont("ARIAL", 8);
        Font fontDescrizioneN = FontFactory.GetFont("ARIAL", 8, Font.ITALIC);
        Font fontUdm = FontFactory.GetFont("ARIAL", 6, Font.ITALIC);
        Font fontTitoli = FontFactory.GetFont("ARIAL", 10, Font.ITALIC, BaseColor.WHITE);
        Font fontImmagine = FontFactory.GetFont("ARIAL", 6, Font.ITALIC);
        Font fontSpecElettriche = FontFactory.GetFont("ARIAL", 8, Font.BOLD);
        Font fontCarElettriche = FontFactory.GetFont("ARIAL", 8);

        Font fontHeader = FontFactory.GetFont("ARIAL", 25, Font.ITALIC, BaseColor.WHITE);


        //ottimizzato
        public ActionResult Sharp()
        {
            String Lang = Request.QueryString["lang"];

            if (Lang == null)
                Lang = "ita";

            // string newFile = Environment.GetFolderPath((Environment.SpecialFolder.MyDocuments));

            // Response.Clear();

            // Creiamo il documento PDF istanziando l'oggetto Document messo a disposzione
            // dalla libreria iTextSharp
            Document document = new Document();

            // Creiamo un oggetto MemoryStream che conterrà in memoria il file pdf che andremo
            // via via creando con i passi successivi
            var output = new MemoryStream();
            var writer = PdfWriter.GetInstance(document, output);

            //writer.CloseStream = false;

            // Aprimao il docmento
            document.Open();

            // the pdf content
            //PdfContentByte cb = writer.DirectContent;
            int id = 0;
            id = Convert.ToInt32(Request.QueryString["pageindex"]);

            using (var date = new ArticoliDataContext())
            {
                var datiCatalogo = (from f in date.wcatalogues
                                    join h in date.wfamiglies on f.famiglia equals h.id into jg
                                    from x in jg.DefaultIfEmpty()
                                    where f.id == id
                                    select new
                                    {
                                        f.id,
                                        f.db_code,
                                        f.famiglia,
                                        f.db_description,
                                        f.db_image,
                                        f.db_cond1,
                                        f.db_cond1_res,
                                        f.db_cond2,
                                        f.db_cond2_res,
                                        f.db_diel_insulation,
                                        f.db_colors,
                                        x.appl
                                    }).Single();

                document.NewPage();


                PdfPTable tableTopRight = new PdfPTable(1);
                tableTopRight.DefaultCell.Border = 0;
                tableTopRight.AddCell(new Phrase(GetColName("db_code", Lang), fontText));
                tableTopRight.AddCell(new Phrase(datiCatalogo.db_code.ToString(), fontCode));
                tableTopRight.AddCell(new Phrase(" ", fontText));
                tableTopRight.AddCell(new Phrase(GetColName("db_description", Lang), fontText));

                if (datiCatalogo.db_description != null)
                {
                    if (datiCatalogo.db_description.Contains("#"))
                    {
                        string datiSpecs = GetTransSpecifiche(datiCatalogo.db_description.ToString(), Lang);

                        tableTopRight.AddCell(new Phrase(datiSpecs.ToUpper(), fontDescrizione));
                    }
                    else
                        tableTopRight.AddCell(new Phrase(datiCatalogo.db_description.ToString().ToUpper(), fontDescrizione));
                }
                else
                    tableTopRight.AddCell(new Phrase("", fontDescrizione));

                tableTopRight.AddCell(new Phrase(" ", fontText));
                tableTopRight.AddCell(new Phrase(GetColName("db_family", Lang), fontText));

                if (datiCatalogo.famiglia != null)
                    tableTopRight.AddCell(new Phrase(GetNomeFamiglia((int)datiCatalogo.famiglia, Lang), fontDescrizione));
                else
                    tableTopRight.AddCell(new Phrase(""));

                PdfPTable tableHeader = new PdfPTable(2);
                int[] arrATableH = new int[] { 120, 420 };
                tableHeader.SetWidths(arrATableH);

                tableHeader.DefaultCell.Border = 0;
                tableHeader.TotalWidth = 560f;
                tableHeader.LockedWidth = true;

                string imagepath = Server.MapPath("../pictures");
                Image gif = Image.GetInstance(imagepath + "/logo.jpg");//+ pathImg);
                gif.ScaleAbsoluteWidth(84);
                gif.ScaleAbsoluteHeight(58);
                PdfPCell headerlogo = new PdfPCell(gif);
                headerlogo.HorizontalAlignment = Element.ALIGN_CENTER;
                headerlogo.Border = 0;
                headerlogo.BackgroundColor = new BaseColor(115, 18, 70);



                PdfPCell header = new PdfPCell(new Phrase(GetName("#ProductSheet#", Lang).ToUpper(), fontHeader));
                header.PaddingTop = 14;
                header.Border = 0;
                header.BackgroundColor = new BaseColor(115, 18, 70);
                header.Colspan = 3;
                header.HorizontalAlignment = Element.ALIGN_LEFT;
                header.VerticalAlignment = Element.ALIGN_CENTER;

                tableHeader.AddCell(headerlogo);
                tableHeader.AddCell(header);


                PdfPTable table = new PdfPTable(3);
                int[] arrATable = new int[] { 200, 90, 270 };
                table.SetWidths(arrATable);

                table.DefaultCell.Border = 0;
                table.TotalWidth = 560f;
                table.LockedWidth = true;

                table.AddCell(GetTableHeader(Lang));
                table.AddCell(" ");
                table.AddCell(tableTopRight);

                PdfPTable tableFooter = new PdfPTable(1);
                tableFooter.TotalWidth = 560f;
                tableFooter.LockedWidth = true;
                tableFooter.DefaultCell.Border = 0;
                string imagepath2 = Server.MapPath("../pictures");
                Image footerImg = Image.GetInstance(imagepath2 + "/belden_footer.jpg");//+ pathImg);
                footerImg.Alignment = Element.ALIGN_RIGHT;
                footerImg.ScaleAbsoluteWidth(500);
                footerImg.ScaleAbsoluteHeight(60);
                PdfPCell imgFooter = new PdfPCell(footerImg);
                imgFooter.PaddingTop = 25;
                imgFooter.Border = 0;
                imgFooter.HorizontalAlignment = Element.ALIGN_LEFT;
                imgFooter.VerticalAlignment = Element.ALIGN_BOTTOM;

                var datiCatalogoRev = (from f in date.wcatalogues
                                       join h in date.wfamiglies on f.famiglia equals h.id into jg
                                       from x in jg.DefaultIfEmpty()
                                       where f.id == id
                                       select new
                                       {
                                           f.data
                                       }).Single();

                PdfPCell rev = new PdfPCell(new Phrase("REV." + datiCatalogoRev.data.ToString(), fontImmagine));
                rev.Border = 0;
                tableFooter.AddCell(imgFooter);
                tableFooter.AddCell(rev);

                PdfPTable tableCentral = new PdfPTable(3);
                int[] arrATable2 = new int[] { 270, 20, 270 };
                tableCentral.SetWidths(arrATable2);
                tableCentral.DefaultCell.Border = 0;
                tableCentral.SpacingBefore = 10f;
                tableCentral.TotalWidth = 560f;
                tableCentral.LockedWidth = true;

                //Specifiche costruttive ed elettriche
                PdfPTable tableSpecElet = new PdfPTable(1);
                tableSpecElet.DefaultCell.Border = 0;
                PdfPCell cellSpecElet = new PdfPCell(new Phrase(GetName("#TechSpecifications#", Lang), fontTitoli));
                cellSpecElet.Border = 0;
                cellSpecElet.BackgroundColor = new BaseColor(115, 18, 70);
                tableSpecElet.AddCell(cellSpecElet);

                tableSpecElet.AddCell(GetSpecCostrElettriche());

                //PdfPCell nesthousing = new PdfPCell(nested);
                //nesthousing.Padding = 0f;
                tableCentral.AddCell(tableSpecElet);
                tableCentral.AddCell(" ");

                //Caratteristiche elettriche
                PdfPCell bottom = new PdfPCell(new Phrase("bottom"));
                PdfPTable tableCaratElet = new PdfPTable(1);

                tableCaratElet.DefaultCell.PaddingBottom = 20f;
                tableCaratElet.DefaultCell.Border = 0;
                PdfPCell cellCaratElet = new PdfPCell(new Phrase(GetName("#ElectricalFeat#", Lang), fontTitoli));
                cellCaratElet.Border = 0;
                cellCaratElet.BackgroundColor = new BaseColor(115, 18, 70);

                tableCaratElet.AddCell(cellCaratElet);

                var colCarEle = (from r in date.wcatalogues
                                 where r.id == id
                                 select new
                                 {
                                     r.db_freq,
                                     r.db_att,
                                     r.db_next,
                                     r.db_psnext,
                                     r.db_elf,
                                     r.db_pself,
                                     r.db_rl
                                 }).ToList();

                int count = 0;
                foreach (var col in colCarEle)
                {
                    if (col.db_freq != null)
                        count++;
                    if (col.db_att != null)
                        count++;
                    if (col.db_elf != null)
                        count++;
                    if (col.db_next != null)
                        count++;
                    if (col.db_pself != null)
                        count++;
                    if (col.db_psnext != null)
                        count++;
                    if (col.db_rl != null)
                        count++;
                }

                PdfPTable tableCaratEletDati;
                if (count != 0)
                {
                    tableCaratEletDati = new PdfPTable(count);
                    tableCaratEletDati.DefaultCell.Border = 0;
                    PdfPTable tableFreq = new PdfPTable(1);
                    tableFreq.DefaultCell.Border = 0;
                    tableFreq.DefaultCell.Border = Rectangle.RIGHT_BORDER;
                    tableFreq.DefaultCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tableFreq.DefaultCell.BorderColor = new BaseColor(115, 18, 70);
                    PdfPTable tableAtten = new PdfPTable(1);
                    tableAtten.DefaultCell.Border = 0;
                    tableAtten.DefaultCell.Border = Rectangle.RIGHT_BORDER;
                    tableAtten.DefaultCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tableAtten.DefaultCell.BorderColor = new BaseColor(115, 18, 70);
                    PdfPTable table3 = new PdfPTable(1);
                    table3.DefaultCell.Border = 0;
                    table3.DefaultCell.Border = Rectangle.RIGHT_BORDER;
                    table3.DefaultCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    table3.DefaultCell.BorderColor = new BaseColor(115, 18, 70);
                    PdfPTable table4 = new PdfPTable(1);
                    table4.DefaultCell.Border = 0;
                    table4.DefaultCell.Border = Rectangle.RIGHT_BORDER;
                    table4.DefaultCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    table4.DefaultCell.BorderColor = new BaseColor(115, 18, 70);
                    PdfPTable table5 = new PdfPTable(1);
                    table5.DefaultCell.Border = 0;
                    table5.DefaultCell.Border = Rectangle.RIGHT_BORDER;
                    table5.DefaultCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    table5.DefaultCell.BorderColor = new BaseColor(115, 18, 70);
                    PdfPTable table6 = new PdfPTable(1);
                    table6.DefaultCell.Border = 0;
                    table6.DefaultCell.Border = Rectangle.RIGHT_BORDER;
                    table6.DefaultCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    table6.DefaultCell.BorderColor = new BaseColor(115, 18, 70);
                    PdfPTable table7 = new PdfPTable(1);
                    table7.DefaultCell.Border = 0;
                    table7.DefaultCell.Border = Rectangle.RIGHT_BORDER;
                    table7.DefaultCell.HorizontalAlignment = Element.ALIGN_RIGHT;
                    table7.DefaultCell.BorderColor = new BaseColor(115, 18, 70);

                    //Riempimento tabella Caratteristiche elettriche
                    string udmCar = null;

                    foreach (var col in colCarEle)
                    {
                        if (col.db_freq != null)
                        {
                            udmCar = GetUDM("db_freq");
                            tableFreq.AddCell(new Phrase(GetColName("db_freq", Lang), fontCarElettriche));
                            tableFreq.AddCell(new Phrase(udmCar, fontUdm));
                            string[] temp = col.db_freq.Split('\n');
                            foreach (string tmp in temp)
                            {
                                tableFreq.AddCell(new Phrase(tmp, fontDescrizioneN));

                            }
                        }
                        if (col.db_att != null)
                        {
                            udmCar = GetUDM("db_att");
                            tableAtten.AddCell(new Phrase(GetColName("db_att", Lang), fontCarElettriche));
                            tableAtten.AddCell(new Phrase(udmCar, fontUdm));
                            string[] temp = col.db_att.Split('\n');
                            foreach (string tmp in temp)
                            {
                                tableAtten.AddCell(new Phrase(tmp, fontDescrizioneN));
                            }
                        }
                        if (col.db_next != null)
                        {
                            udmCar = GetUDM("db_next");
                            table3.AddCell(new Phrase(GetColName("db_next", Lang), fontCarElettriche));
                            table3.AddCell(new Phrase(udmCar, fontUdm));
                            string[] temp = col.db_next.Split('\n');
                            foreach (string tmp in temp)
                            {
                                table3.AddCell(new Phrase(tmp, fontDescrizioneN));
                            }
                        }
                        if (col.db_psnext != null)
                        {
                            udmCar = GetUDM("db_psnext");
                            table4.AddCell(new Phrase(GetColName("db_psnext", Lang), fontCarElettriche));
                            table4.AddCell(new Phrase(udmCar, fontUdm));
                            string[] temp = col.db_psnext.Split('\n');
                            foreach (string tmp in temp)
                            {
                                table4.AddCell(new Phrase(tmp, fontDescrizioneN));
                            }
                        }
                        if (col.db_elf != null)
                        {
                            udmCar = GetUDM("db_elf");
                            table5.AddCell(new Phrase(GetColName("db_elf", Lang), fontCarElettriche));
                            table5.AddCell(new Phrase(udmCar, fontUdm));
                            string[] temp = col.db_elf.Split('\n');
                            foreach (string tmp in temp)
                            {
                                table5.AddCell(new Phrase(tmp, fontDescrizioneN));
                            }
                        }
                        if (col.db_pself != null)
                        {
                            udmCar = GetUDM("db_pself");
                            table6.AddCell(new Phrase(GetColName("db_pself", Lang), fontCarElettriche));
                            table6.AddCell(new Phrase(udmCar, fontUdm));
                            string[] temp = col.db_pself.Split('\n');
                            foreach (string tmp in temp)
                            {
                                table6.AddCell(new Phrase(tmp, fontDescrizioneN));
                            }
                        }
                        if (col.db_rl != null)
                        {
                            udmCar = GetUDM("db_rl");
                            table7.AddCell(new Phrase(GetColName("db_rl", Lang), fontCarElettriche));
                            table7.AddCell(new Phrase(udmCar, fontUdm));
                            string[] temp = col.db_rl.Split('\n');
                            foreach (string tmp in temp)
                            {
                                table7.AddCell(new Phrase(tmp, fontDescrizioneN));
                            }
                        }
                    }
                    PdfPCell cell1 = new PdfPCell(table7);
                    // cell1.Colspan = 2;
                    cell1.Border = 0;
                    if (tableFreq.Rows.Count != 0)
                        tableCaratEletDati.AddCell(tableFreq);
                    if (tableAtten.Rows.Count != 0)
                        tableCaratEletDati.AddCell(tableAtten);
                    if (table3.Rows.Count != 0)
                        tableCaratEletDati.AddCell(table3);
                    if (table4.Rows.Count != 0)
                        tableCaratEletDati.AddCell(table4);
                    if (table5.Rows.Count != 0)
                        tableCaratEletDati.AddCell(table5);
                    if (table6.Rows.Count != 0)
                        tableCaratEletDati.AddCell(table6);

                    tableCaratEletDati.AddCell(cell1);


                    tableCaratElet.AddCell(tableCaratEletDati);
                }
                else
                {
                    tableCaratEletDati = new PdfPTable(3);
                    tableCaratEletDati.DefaultCell.Border = 0;
                    tableCaratEletDati.AddCell(new Phrase(" "));
                    tableCaratEletDati.AddCell(new Phrase(" "));
                    tableCaratEletDati.AddCell(new Phrase(" "));
                    tableCaratEletDati.AddCell(new Phrase(" "));
                    tableCaratEletDati.AddCell(new Phrase(" "));
                    tableCaratEletDati.AddCell(new Phrase(" "));
                    tableCaratEletDati.AddCell(new Phrase(" "));
                    tableCaratEletDati.AddCell(new Phrase(" "));
                    tableCaratEletDati.AddCell(new Phrase(" "));
                    tableCaratEletDati.AddCell(new Phrase(" "));

                    tableCaratElet.AddCell(tableCaratEletDati);
                }

                //Altre informazioni
                PdfPTable tableInfo = new PdfPTable(1);
                tableInfo.SpacingBefore = 20f;
                tableInfo.SpacingAfter = 20f;
                tableInfo.DefaultCell.PaddingBottom = 30f;
                tableInfo.DefaultCell.Border = 0;
                PdfPCell cellAltreInfo = new PdfPCell(new Phrase(GetName("#MoreInfo#", Lang), fontTitoli));

                cellAltreInfo.BackgroundColor = new BaseColor(115, 18, 70);
                cellAltreInfo.Border = 0;

                tableInfo.AddCell(cellAltreInfo);
                tableInfo.AddCell(GetAltreInfo());


                //Applicazioni
                PdfPTable tableApplicazioni = new PdfPTable(1);
                tableApplicazioni.DefaultCell.PaddingBottom = 15f;
                tableApplicazioni.DefaultCell.Border = 0;
                PdfPCell cellApp = new PdfPCell(new Phrase(GetName("db_application", Lang), fontTitoli));
                cellApp.Border = 0;
                cellApp.BackgroundColor = new BaseColor(115, 18, 70);

                tableApplicazioni.AddCell(cellApp);

                //da ottimizzare
                var altreAppli1 = (from r in date.wcatalogues
                                   join h in date.wfamiglies on r.famiglia equals h.id
                                   where r.id == id
                                   select
                                       h.appl).Count();
                if (altreAppli1 != 0 && Lang == "ita")
                {
                    var altreAppli = (from r in date.wcatalogues
                                      join h in date.wfamiglies on r.famiglia equals h.id
                                      where r.id == id
                                      select
                                          h.appl).Single();
                    if (altreAppli != "" && altreAppli != null)
                        tableApplicazioni.AddCell(new Phrase(altreAppli.ToString(), fontDescrizioneN));
                    else
                        tableApplicazioni.AddCell(new Phrase(" ", fontDescrizioneN));
                }

                else if (altreAppli1 != 0 && Lang == "deu")
                {
                    var altreAppli = (from r in date.wcatalogues
                                      join h in date.wfamiglies on r.famiglia equals h.id
                                      where r.id == id
                                      select
                                          h.appl_de).Single();
                    if (altreAppli != "" && altreAppli != null)
                        tableApplicazioni.AddCell(new Phrase(altreAppli.ToString(), fontDescrizioneN));
                    else
                        tableApplicazioni.AddCell(new Phrase(" ", fontDescrizioneN));
                }

                else if (altreAppli1 != 0 && Lang == "eng")
                {
                    var altreAppli = (from r in date.wcatalogues
                                      join h in date.wfamiglies on r.famiglia equals h.id
                                      where r.id == id
                                      select
                                          h.appl_en).Single();
                    if (altreAppli != "" && altreAppli != null)
                        tableApplicazioni.AddCell(new Phrase(altreAppli.ToString(), fontDescrizioneN));
                    else
                        tableApplicazioni.AddCell(new Phrase(" ", fontDescrizioneN));
                }

                else
                {
                    tableApplicazioni.AddCell(new Phrase(" ", fontDescrizioneN));
                    tableApplicazioni.AddCell(new Phrase(" ", fontDescrizioneN));
                    tableApplicazioni.AddCell(new Phrase(" ", fontDescrizioneN));
                    tableApplicazioni.AddCell(new Phrase(" ", fontDescrizioneN));
                    tableApplicazioni.AddCell(new Phrase(" ", fontDescrizioneN));
                    tableApplicazioni.AddCell(new Phrase(" ", fontDescrizioneN));
                    tableApplicazioni.AddCell(new Phrase(" ", fontDescrizioneN));
                }


                //Marcatura
                PdfPTable tableMarcatura = new PdfPTable(1);
                tableMarcatura.DefaultCell.Border = 0;

                PdfPCell cellMarc = new PdfPCell(new Phrase(GetName("db_markings", Lang), fontTitoli));
                cellMarc.Border = 0;
                cellMarc.BackgroundColor = new BaseColor(115, 18, 70);

                tableMarcatura.AddCell(cellMarc);

                var altreMarcatura = (from r in date.wcatalogues
                                      where r.id == id
                                      select
                                          r.db_markings).Single();
                if (altreMarcatura != "" && altreMarcatura != null)
                {
                    if (altreMarcatura.Contains("#"))
                    {
                        string datiTrad = GetTransSpecifiche(altreMarcatura.ToString(), Lang);
                        tableMarcatura.AddCell(new Phrase(datiTrad, fontDescrizioneN));
                    }
                    else
                        tableMarcatura.AddCell(new Phrase(altreMarcatura.ToString(), fontDescrizioneN));
                }
                else
                {
                    tableMarcatura.AddCell(new Phrase(" ", fontDescrizioneN));
                    tableMarcatura.AddCell(new Phrase(" ", fontDescrizioneN));
                    tableMarcatura.AddCell(new Phrase(" ", fontDescrizioneN));
                    tableMarcatura.AddCell(new Phrase(" ", fontDescrizioneN));
                    tableMarcatura.AddCell(new Phrase(" ", fontDescrizioneN));
                    tableMarcatura.AddCell(new Phrase(" ", fontDescrizioneN));
                    tableMarcatura.AddCell(new Phrase(" ", fontDescrizioneN));
                }


                tableCaratElet.AddCell(tableInfo);
                tableCaratElet.AddCell(tableApplicazioni);
                tableCaratElet.AddCell(tableMarcatura);
                tableCentral.AddCell(tableCaratElet);

                document.Add(tableHeader);
                document.Add(table);
                document.Add(tableCentral);
                document.Add(tableFooter);

                // Chiudiamo il documento PDF
                document.Close();
                // writer.Flush();

                Response.Clear();
                // Settiamo l'http header in modo che la risposta del server sia del tipo pdf
                Response.ContentType = "application/pdf";
                Response.ContentEncoding = System.Text.Encoding.Unicode;

                // Ed infine mandiamo in output il nostro stream che contiene appunto i dati del nostro pdf
                //Response.BinaryWrite(output.GetBuffer());

                Response.OutputStream.Write(output.GetBuffer(), 0, output.GetBuffer().Length);
                Response.OutputStream.Flush();
                Response.OutputStream.Close();
                Response.End();

                //m.Flush();
                //m.Close();
                //writer.Close();

            }


            return View();
        }

        //nome colonne nelle specifiche costruttive ottimizzato
        public string GetColName(string colName, string lang)
        {
            string dato = colName.ToUpper();
            var datiSingle = "";
            using (var date = new ArticoliDataContext())
            {
                try
                {
                    var datiCatalogo = (date.wtranslations
                                   .Where(p => p.word.ToUpper() == @dato)
                                   .Select(lang));

                    datiSingle = (FirstOrDefault.FirstOrDefault2(datiCatalogo).ToString());
                }
                catch { datiSingle = ""; }

                return datiSingle.ToString();
            }
        }

        //OTTIMIZZATO
        public string GetNomeFamiglia(int id_famiglia, string lang)
        {
            string datiCatalogo_single = "null!!!";
            string nome_campo = "";

            switch (lang)
            {
                case "ita":
                    nome_campo = "";
                    break;
                case "eng":
                    nome_campo = "_en";
                    break;
                case "deu":
                    nome_campo = "_de";
                    break;
            }

            using (var date = new ArticoliDataContext())
            {
                var datiCatalogo = date.wfamiglies
                    .Where(p => p.id == id_famiglia)
                    .Select("nome" + nome_campo);

                if (datiCatalogo.FirstOrDefault2() != null)
                    datiCatalogo_single = (FirstOrDefault.FirstOrDefault2(datiCatalogo).ToString());

                return datiCatalogo_single.ToUpper();
            }
        }

        //ottimizzato
        public string GetName(string val, string lang)
        {
            string vuota = "";
            using (var date = new ArticoliDataContext())
            {
                try
                {
                    var datiTrans = date.wtranslations
                   .Where(p => p.word.ToUpper() == val.ToUpper())
                   .Select(lang);

                    var datiTrans_single = (FirstOrDefault.FirstOrDefault2(datiTrans).ToString());

                    return datiTrans_single.ToString();
                }
                catch (Exception)
                {
                    return vuota.ToString(); ;
                    throw;
                }
            }
        }

        //OTTIMIZZATO!!
        public PdfPTable GetAltreInfo()
        {
            String Lang = Request.QueryString["lang"];

            if (Lang == null)
                Lang = "ita";

            int id = Convert.ToInt32(Request.QueryString["pageindex"]);
            using (var date = new ArticoliDataContext())
            {

                var altreInfos = (from r in date.wcatalogues
                                  where r.id == id
                                  select new
                                  {
                                      r.db_connector,
                                      r.db_packagings,
                                      r.db_normes
                                  }).ToList();

                int count = 0;
                foreach (var col in altreInfos)
                {
                    if (col.db_connector != null && col.db_connector != "")
                        count++;
                    if (col.db_packagings != null && col.db_packagings != "")
                        count++;
                    if (col.db_normes != null && col.db_normes != "")
                        count++;

                }

                PdfPCell cellCurr;
                PdfPTable AltreInfoTable;
                if (count != 0)
                {
                    AltreInfoTable = new PdfPTable(count);
                    AltreInfoTable.DefaultCell.Border = 0;
                    PdfPTable tableConnettori = new PdfPTable(1);
                    tableConnettori.DefaultCell.Border = 0;
                    PdfPTable tableConfezioni = new PdfPTable(1);
                    tableConfezioni.DefaultCell.Border = 0;
                    PdfPTable tableNorma = new PdfPTable(1);
                    tableNorma.DefaultCell.Border = 0;

                    AltreInfoTable.DefaultCell.Border = Rectangle.LEFT_BORDER;
                    AltreInfoTable.DefaultCell.BorderColor = new BaseColor(115, 18, 70);

                    PdfPTable table = new PdfPTable(1);

                    foreach (var altreInfo in altreInfos)
                    {
                        //uso Reflection per leggere i campi di col
                        foreach (var item in altreInfo.GetType().GetProperties())
                        {
                            //valore campo 
                            string value = (string)item.GetValue(altreInfo, null);
                            //nome campo
                            string nome_campo = item.Name;

                            switch (nome_campo)
                            {
                                case "db_connector":
                                    table = tableConnettori;
                                    break;
                                case "db_packagings":
                                    table = tableConfezioni;
                                    break;
                                case "db_normes":
                                    table = tableNorma;
                                    break;
                            }

                            if (value != "" && value != null)
                            {

                                cellCurr = new PdfPCell(new Phrase(GetColName(nome_campo, Lang), fontCarElettriche));
                                cellCurr.Border = 0;
                                table.AddCell(cellCurr);

                                if (value.Contains("#"))
                                {
                                    string datiSpecs = GetTransSpecifiche(value.ToString(), Lang);

                                    cellCurr = new PdfPCell(new Phrase(datiSpecs, fontDescrizioneN));
                                    cellCurr.VerticalAlignment = Element.ALIGN_CENTER;
                                    cellCurr.Border = 0;
                                    table.AddCell(cellCurr);
                                }
                                else
                                {

                                    cellCurr = new PdfPCell(new Phrase(value, fontDescrizioneN));
                                    cellCurr.Border = 0;
                                    table.AddCell(cellCurr);

                                }
                            }
                            if (table.Rows.Count != 0)
                                AltreInfoTable.AddCell(table);
                        }
                    }


                    return AltreInfoTable;
                }
                else
                {
                    AltreInfoTable = new PdfPTable(3);
                    AltreInfoTable.DefaultCell.Border = 0;
                    AltreInfoTable.AddCell(new Phrase(" "));
                    AltreInfoTable.AddCell(new Phrase(" "));
                    AltreInfoTable.AddCell(new Phrase(" "));
                    AltreInfoTable.AddCell(new Phrase(" "));
                    AltreInfoTable.AddCell(new Phrase(" "));
                    AltreInfoTable.AddCell(new Phrase(" "));
                    AltreInfoTable.AddCell(new Phrase(" "));
                    AltreInfoTable.AddCell(new Phrase(" "));
                    AltreInfoTable.AddCell(new Phrase(" "));

                    return AltreInfoTable;
                }
            }

        }

        //IMMAGINE HEADER
        public PdfPTable GetTableHeader(string lang)
        {
            using (var date = new ArticoliDataContext())
            {
                PdfPCell testo_img;
                PdfPTable tableImg;
                int id = Convert.ToInt32(Request.QueryString["pageindex"]);
                string imagepath = Server.MapPath("../pictures");

                var pathImg = (from w in date.wcatalogues
                               where w.id == id
                               select w.db_image).Single();

                if (pathImg == null || pathImg.Contains("$") || !System.IO.File.Exists(imagepath + "/" + pathImg))
                {
                    var testo_immagine = "";
                    if (lang == "ita")
                    {
                        testo_immagine = (from ig in date.wtranslations
                                          where ig.word == "#image_missing#"
                                          select ig.ita).Single();
                    }
                    else if (lang == "deu")
                    {
                        testo_immagine = (from ig in date.wtranslations
                                          where ig.word == "#image_missing#"
                                          select ig.deu).Single();
                    }
                    else
                    {
                        testo_immagine = (from ig in date.wtranslations
                                          where ig.word == "#image_missing#"
                                          select ig.eng).Single();
                    }

                    tableImg = new PdfPTable(1);
                    tableImg.DefaultCell.Border = 0;
                    testo_img = new PdfPCell(new Phrase(testo_immagine, fontImmagine));
                    testo_img.Border = 0;
                    tableImg.AddCell(testo_img);

                }
                else
                {
                    //posso prendere le imm online!!!
                    Image gif = null;
                    tableImg = new PdfPTable(1);
                    try
                    {
                        gif = Image.GetInstance(imagepath + "/" + pathImg);

                        gif.ScaleAbsoluteWidth(200f);
                        gif.ScaleAbsoluteHeight(54f);
                        tableImg.DefaultCell.Border = 0;
                        PdfPCell img = new PdfPCell(gif);
                        img.Border = 0;
                        img.PaddingTop = 20;
                        tableImg.AddCell(img);
                    }
                    catch (Exception)
                    {

                        gif = null;
                    }

                    //Image gif = Image.GetInstance("http://itc-belden.it/Pictures/" + pathImg);//+ pathImg);

                    var testo_immagine = "";
                    if (lang == "ita")
                    {
                        testo_immagine = (from ig in date.wtranslations
                                          where ig.word == "#image_note#"
                                          select ig.ita).Single();
                    }
                    else if (lang == "deu")
                    {
                        testo_immagine = (from ig in date.wtranslations
                                          where ig.word == "#image_note#"
                                          select ig.deu).Single();
                    }
                    else
                    {
                        testo_immagine = (from ig in date.wtranslations
                                          where ig.word == "#image_note#"
                                          select ig.eng).Single();
                    }


                    testo_img = new PdfPCell(new Phrase(testo_immagine, fontImmagine));
                    testo_img.Border = 0;
                    testo_img.PaddingTop = 50;
                    tableImg.AddCell(testo_img);
                }

                return tableImg;
            }
        }

        //OTTIMIZZATO!!
        public PdfPTable GetSpecCostrElettriche()
        {
            String Lang = Request.QueryString["lang"];

            if (Lang == null)
                Lang = "ita";

            Phrase pCurr;
            PdfPCell cellCurr;

            int id = Convert.ToInt32(Request.QueryString["pageindex"]);
            int[] arr1 = new int[] { 45, 40 };
            PdfPTable SpecEletTable = new PdfPTable(2);
            SpecEletTable.SetWidths(arr1);
            SpecEletTable.DefaultCell.Border = 0;

            using (var date = new ArticoliDataContext())
            {
                //Specifiche costruttive ed elettriche
                var colDate = (from r in date.wcatalogues
                               where r.id == id
                               select new
                               {
                                   r.db_cond1,
                                   r.db_cond1_res,
                                   r.db_cond2,
                                   r.db_cond2_res,
                                   r.db_cond3,
                                   r.db_cond3_res,
                                   r.db_cond4,
                                   r.db_cond4_res,
                                   r.db_diel_insulation,
                                   r.db_colors,
                                   r.db_diel,
                                   r.db_foil1,
                                   r.db_foil2,
                                   r.db_braid1,
                                   r.db_braid2,
                                   r.db_sheath1,
                                   r.db_sheath1_diam,
                                   r.db_sheath2,
                                   r.db_sheath2_diam,
                                   r.db_sheath3,
                                   r.db_sheath3_diam,
                                   r.db_armour,
                                   r.db_imped,
                                   r.db_capacity1,
                                   r.db_capacity2,
                                   r.db_velocity,
                                   r.db_screening,
                                   r.db_trasf_imp,
                                   r.db_separator,
                                   r.db_insulation,
                                   r.db_drainwire,
                                   r.db_clamping,
                                   r.db_traction,
                                   r.db_voltage,
                                   r.db_temperature,
                                   r.db_certificates,
                                   r.db_cond_coax,
                                   r.db_carry_tipo,
                                   r.db_carry_dim,
                                   r.db_total_screen,
                                   r.db_sheath_screen,
                                   r.db_test_voltage,
                                   r.db_raggio_curv_int,
                                   r.db_fiber_num,
                                   r.db_fiber_type,
                                   r.db_fiber_size,
                                   r.db_buffer_size,
                                   r.db_stiffener,
                                   r.db_press_test,
                                   r.db_rad_curv_fiber,
                                   r.db_weight,
                                   r.db_notes
                               });


                string udm = null;


                foreach (var col in colDate)
                {
                    //uso Reflection per leggere i campi di col
                    foreach (var item in col.GetType().GetProperties())
                    {
                        //valore campo 
                        string value = (string)item.GetValue(col, null);
                        //nome campo
                        string nome_campo = item.Name;

                        if (value != "" && value != null)
                        {
                            pCurr = new Phrase(GetColName(nome_campo, Lang), fontSpecElettriche);
                            cellCurr = new PdfPCell(pCurr);
                            cellCurr.Border = 0;
                            cellCurr.Border = Rectangle.BOTTOM_BORDER;
                            cellCurr.BorderColor = new BaseColor(115, 18, 70);
                            SpecEletTable.AddCell(cellCurr);

                            udm = GetUDM(nome_campo);

                            if (value.Contains("#"))
                            {
                                string datiSpecs = GetTransSpecifiche(value.ToString(), Lang);

                                pCurr = new Phrase(datiSpecs + " " + udm, fontDescrizione);
                                cellCurr = new PdfPCell(pCurr);
                                cellCurr.Border = 0;
                                cellCurr.Border = Rectangle.BOTTOM_BORDER;
                                cellCurr.BorderColor = new BaseColor(115, 18, 70);
                                cellCurr.HorizontalAlignment = Element.ALIGN_RIGHT;

                                SpecEletTable.AddCell(cellCurr);

                            }
                            else
                            {
                                Chunk chunk = new Chunk(value + " " + udm, fontDescrizione);

                                pCurr = new Phrase(chunk);
                                cellCurr = new PdfPCell(pCurr);
                                cellCurr.Border = 0;
                                cellCurr.Border = Rectangle.BOTTOM_BORDER;
                                cellCurr.BorderColor = new BaseColor(115, 18, 70);
                                cellCurr.HorizontalAlignment = Element.ALIGN_RIGHT;

                                SpecEletTable.AddCell(cellCurr);

                            }
                        }
                    }
                }
                //inserisce l'ultima riga finale della tabella
                pCurr = new Phrase(" ", fontSpecElettriche);
                cellCurr = new PdfPCell(pCurr);
                cellCurr.Border = 0;

                SpecEletTable.AddCell(cellCurr);
                SpecEletTable.AddCell(cellCurr);
            }

            return SpecEletTable;
        }

        //prende le note (ad esempio mm, mm^2...ecc)
        public string GetUDM(string val)
        {
            string dato = null;
            using (var date = new ArticoliDataContext())
            {
                try
                {
                    dato = (from w in date.wtranslations
                            where w.word == val
                            select w.notes).Single();

                    return dato;
                }
                catch (Exception)
                {
                    return null;
                    throw;
                }
            }
        }

        //uso la stessa funzione di traduzione per le specifiche e per la marcatura
        public string GetTransSpecifiche(string altreMarcatura, string lang)
        {
            using (var date = new ArticoliDataContext())
            {
                List<string> val = new List<string>();

                string patTag = @"\#[^\#]+\#";

                MatchCollection tag = Regex.Matches(altreMarcatura, patTag);


                foreach (var item in tag)
                {
                    string s = item.ToString().ToUpper();

                    try
                    {
                        var word2 = (date.wtranslations
                                               .Where(p => p.word.ToUpper() == s)
                                               .Select(lang));

                        //come metodo linq single()
                        var trad = (FirstOrDefault.FirstOrDefault2(word2).ToString());

                        //replace
                        altreMarcatura = altreMarcatura.Replace(item.ToString(), trad);
                    }
                    catch (Exception)
                    {
                        altreMarcatura = altreMarcatura.Replace(item.ToString(), s);
                    }

                }

            }
            return altreMarcatura;
        }

        //public List<string> GetTransSpecificheColors(string altreMarcatura)
        //{
        //    using (var date = new ArticoliDataContext())
        //    {
        //        List<string> valTradotti = new List<string>();
        //        List<string> valOrigins = new List<string>();
        //        List<string> valFinal = new List<string>();

        //        string originMarcatura = altreMarcatura;
        //        string[] temp = altreMarcatura.Split(' ', '-', '/', '\r', '\n', ',', '.');

        //        foreach (string dato in temp)
        //        {
        //            if (dato != "")
        //            {
        //                valOrigins.Add(dato);

        //                var word = (from w in date.wtranslations
        //                            where dato == w.word
        //                            select w.eng).Count();
        //                if (word > 0)
        //                {
        //                    var word2 = (from w in date.wtranslations
        //                                 where dato == w.word
        //                                 select w.eng).Single();

        //                    valTradotti.Add(word2);
        //                }
        //                else
        //                    valTradotti.Add(dato);

        //            }
        //            else
        //            { }
        //        }
        //        int i = 0;
        //        for (i = 0; i < valOrigins.Count(); i++)
        //            originMarcatura = originMarcatura.Replace(valOrigins[i], valTradotti[i]);

        //        string[] temp2 = originMarcatura.Split('\r', '\n');
        //        foreach (string tmp in temp2)
        //            valFinal.Add(tmp);

        //        return valFinal;
        //    }

        //}

    }

}

