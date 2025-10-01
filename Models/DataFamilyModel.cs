using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic;
using System.Web;
using System.Data;
using System.Dynamic;
using System.Collections;

namespace WebCatV2.Models
{
    public class DataFamilyModel
    {
        //prende in valore della famiglia selezionata nella DDL e riempie la gridView
        public List<dynamic> GetDatafamily(string search, string idFamily, string lang)
        {

            int id_lang = 0;
            switch (lang)
            {
                case "ita":
                    id_lang = 0;
                    break;
                case "eng":
                    id_lang = 1;
                    break;
                case "deu":
                    id_lang = 2;
                    break;
            }

            ArticoliDataContext date = new ArticoliDataContext();
            DataTable dttDati = new DataTable();

            //rimuove i spazi iniziali e finali
            if (search != null)
                search = search.Trim();

            //creo un oggetto IQueryable
            IQueryable<LinqDataFamily> datiCatalogo = null;
            IQueryable<LinqDataFamily> res = null;

            if (!String.IsNullOrEmpty(search))
            {

                datiCatalogo = from f in date.wcatalogues
                               join h in date.wfamiglies on f.famiglia equals h.id
                               select new LinqDataFamily()
                               {
                                   id = f.id,
                                   familyId = h.id,
                                   db_code = f.db_code,
                                   db_description = f.db_description,
                                   db_image = f.db_image,
                                   appl = new string[] { h.appl, h.appl_en, h.appl_de },
                                   nome = new string[] { h.nome, h.nome_en, h.nome_de },
                                   db_sheath2_diam = f.db_sheath2_diam,
                                   db_cat = f.db_cat
                               };


                var datiCatalogo2 = from rows in datiCatalogo.AsEnumerable()
                                    select new LinqDataFamily()
                                    {
                                        id = rows.id,
                                        familyId = rows.familyId,
                                        db_code = rows.db_code,
                                        db_description = SupportModel.TraductionDescription("" + rows.db_description, lang),
                                        db_image = rows.db_image,
                                        applLang = rows.appl[id_lang],
                                        nomeLang = rows.nome[id_lang],
                                        db_sheath2_diam = rows.db_sheath2_diam,
                                        db_cat = rows.db_cat
                                    };


                res = (from rows2 in datiCatalogo2
                       where (rows2.db_code.ToUpper().Contains(search.ToUpper())) && rows2.db_cat ||
                             (rows2.db_description.ToUpper().Contains(search.ToUpper()) && rows2.db_cat)
                       select new LinqDataFamily()
                       {
                           id = rows2.id,
                           familyId = rows2.familyId,
                           db_code = rows2.db_code,
                           db_description = rows2.db_description,
                           db_image = rows2.db_image,
                           applLang = rows2.applLang,
                           nomeLang = rows2.nomeLang,
                           nome = rows2.nome,
                           db_sheath2_diam = rows2.db_sheath2_diam,
                           db_cat = rows2.db_cat
                       }).AsQueryable();

            }
            else
            {
                if (!String.IsNullOrEmpty(idFamily))
                {

                    res = ((from f in date.wcatalogues
                            join h in date.wfamiglies on f.famiglia equals h.id
                            where Convert.ToString(f.famiglia) == idFamily && f.db_cat && lang == "ita"
                            select new LinqDataFamily()
                            {
                                id = f.id,
                                familyId = h.id,
                                db_code = f.db_code,
                                db_description = f.db_description,
                                db_image = f.db_image,
                                applLang = h.appl,
                                nomeLang = h.nome,
                                db_sheath2_diam = f.db_sheath2_diam,
                            })
                                        .Union(
                                        from f in date.wcatalogues
                                        join h in date.wfamiglies on f.famiglia equals h.id
                                        where Convert.ToString(f.famiglia) == idFamily && f.db_cat && lang == "eng"
                                        select new LinqDataFamily()
                                        {
                                            id = f.id,
                                            familyId = h.id,
                                            db_code = f.db_code,
                                            db_description = f.db_description,
                                            db_image = f.db_image,
                                            applLang = h.appl_en,
                                            nomeLang = h.nome_en,
                                            db_sheath2_diam = f.db_sheath2_diam,
                                        })
                                        .Union(
                                        from f in date.wcatalogues
                                        join h in date.wfamiglies on f.famiglia equals h.id
                                        where Convert.ToString(f.famiglia) == idFamily && f.db_cat && lang == "deu"
                                        select new LinqDataFamily()
                                        {
                                            id = f.id,
                                            familyId = h.id,
                                            db_code = f.db_code,
                                            db_description = f.db_description,
                                            db_image = f.db_image,
                                            applLang = h.appl_de,
                                            nomeLang = h.nome_de,
                                            db_sheath2_diam = f.db_sheath2_diam,
                                        })
                                        );
                }
                else return null;

            }

            DataColumn dtcId = new DataColumn("Id");
            DataColumn dtcCodice = new DataColumn("Codice");
            DataColumn dtcImmagine = new DataColumn("Immagine");
            DataColumn dtcDescrizione = new DataColumn("Descrizione");
            DataColumn dtcFamiglia = new DataColumn("Famiglia");
            DataColumn dtcDiametro = new DataColumn("Diametro");
            DataColumn dtcApplicazione = new DataColumn("Applicazione");
            DataColumn dtcValoreId = new DataColumn("ValoreId");

            dttDati.Columns.Add(dtcId);
            dttDati.Columns.Add(dtcCodice);
            dttDati.Columns.Add(dtcImmagine);
            dttDati.Columns.Add(dtcDescrizione);
            dttDati.Columns.Add(dtcFamiglia);
            dttDati.Columns.Add(dtcDiametro);
            dttDati.Columns.Add(dtcApplicazione);
            dttDati.Columns.Add(dtcValoreId);


            foreach (var qdato in res)
            {
                DataRow dtrRiga = dttDati.NewRow();

                dtrRiga["Id"] = qdato.id;
                dtrRiga["Codice"] = qdato.db_code;

                if (qdato.db_image != null)
                    dtrRiga["Immagine"] = qdato.db_image;
                else
                    dtrRiga["Immagine"] = "";

                if (qdato.db_description != null)
                {
                    if (qdato.db_description.Contains("#"))
                    {
                        string valore = SupportModel.TraductionDescription(Convert.ToString(qdato.db_description), lang);
                        dtrRiga["Descrizione"] = valore;
                    }
                    else
                        dtrRiga["Descrizione"] = qdato.db_description;

                }
                else dtrRiga["Descrizione"] = "";

                dtrRiga["Famiglia"] = qdato.nomeLang;
                dtrRiga["Diametro"] = qdato.db_sheath2_diam;

                dtrRiga["Applicazione"] = qdato.applLang;
                dtrRiga["ValoreId"] = qdato.familyId;

                dttDati.Rows.Add(dtrRiga);
            }

            //ritorna una lista dinamica per la WebGrid
            var result = new List<dynamic>();

            foreach (DataRow row in dttDati.Rows)
            {
                var obj = (IDictionary<string, object>)new ExpandoObject();
                foreach (DataColumn col in dttDati.Columns)
                {
                    obj.Add(col.ColumnName, row[col.ColumnName]);
                }
                result.Add(obj);
            }

            return result;
        }
    }
}