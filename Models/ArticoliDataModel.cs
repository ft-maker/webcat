using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Web.Mvc;
using System.Web.Security;
using System.Linq;
using System.Linq.Dynamic;
using System.Linq.Expressions;
using System.Data;


namespace WebCatV2.Models
{
    public partial class ArticoliDataContext
    {
        //prende le informazione dal db per riempire la dropdownlist ddlfamiglia
        public Dictionary<int, string> PopulateFamiglia(string idLang)
        {
            ArticoliDataContext date = new ArticoliDataContext();
            Dictionary<int, string> codName = new Dictionary<int, string>();

            String lang = "";

            switch (idLang)
            {
                case "ita":
                    lang = "";
                    break;
                case "eng":
                    lang = "_en";
                    break;
                case "deu":
                    lang = "_de";
                    break;
            }

            //Linq Dynamic selezione il campo nel db in base alla lingua
            IEnumerable<dynamic> datiFamiglia = (IEnumerable<dynamic>)(date.wfamiglies
                .Select("new(id, nome" + lang + ")"));


            var listDatiFamiglia = datiFamiglia.ToList();

            foreach (var qdato in listDatiFamiglia)
            {
                var numFam = (date.wcatalogues
                    .Where("famiglia = @0 && db_cat", (int)qdato.id)
                    .Select("famiglia")).Count();

                //if (numFam > 0)
                //    codName.Add((int)qdato.id, (string)qdato.nome);

                if (numFam > 0)
                    switch (idLang)
                    {
                        case "ita":
                            codName.Add((int)qdato.id, (string)qdato.nome);
                            break;
                        case "eng":
                            codName.Add((int)qdato.id, (string)qdato.nome_en);
                            break;
                        case "deu":
                            codName.Add((int)qdato.id, (string)qdato.nome_de);
                            break;
                    }
            }
            return codName;
        }
    }
}
