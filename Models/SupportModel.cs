using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic;
using System.Web;
using System.Linq.Expressions;
using System.Text.RegularExpressions;
using System.Data.Objects.DataClasses;

namespace WebCatV2.Models
{
    public class LinqDataFamily
    {
        public int id { get; set; }
        public int familyId { get; set; }
        public string db_code { get; set; }
        public string db_description { get; set; }
        public string db_image { get; set; }
        public string[] appl { get; set; }
        public string applLang { get; set; }
        public string[] nome { get; set; }
        public string nomeLang { get; set; }
        public string db_sheath2_diam { get; set; }
        public bool db_cat { get; set; }
    }

    //quando trova un # traduce il tag nella ligua passata a parametro
    public class SupportModel
    {
        public static string TraductionDescription(string description, string lang)
        {
            using (var date = new ArticoliDataContext())
            {
                string patTag = @"\#[^\#]+\#";

                MatchCollection tag = Regex.Matches(description, patTag);

                foreach (var dato_min in tag)
                {
                    string dato = dato_min.ToString().ToUpper();

                    try
                    {

                        var word2 = (date.wtranslations
                            .Where(p => p.word.ToUpper() == @dato)
                            .Select(lang));

                        //come metodo linq single()
                        var prova = (FirstOrDefault.FirstOrDefault2(word2).ToString());

                        description = Regex.Replace(description, dato, prova, RegexOptions.IgnoreCase);
                    }
                    catch { }

                }
                return description;
            }
        }
    }


    public static class FirstOrDefault
    {

        public static object FirstOrDefault2(this IQueryable source)
        {
            if (source == null) throw new ArgumentNullException("source");
            return source.Provider.Execute(
                Expression.Call(
                    typeof(Queryable), "FirstOrDefault ",
                    new Type[] { source.ElementType },
                    source.Expression));
        }
    }

}