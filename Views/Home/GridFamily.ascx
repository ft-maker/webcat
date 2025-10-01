<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<dynamic>" %>
<div id="grid">
    <% 
        String page = Request.QueryString["page"];

        var Datafamily = (this.Model);
        String Lang = (String)ViewData["Lang"];
        string imagepath = Server.MapPath("pictures");

        if (Datafamily == null)
        {
            if (Lang == "ita")
                Response.Write("<span class='lblRicerca'>Effettuate la vostra ricerca!</span>");
            else if (Lang == "deu")
                Response.Write("<span class='lblRicerca'>Reichen Sie Ihre Suche!</span>");
            else
                Response.Write("<span class='lblRicerca'>Submit your search!</span>");
        }

        else if (Datafamily.Count == 0)
        {
            if (Lang == "ita")
                Response.Write("<span class='lblRicerca'>Nessun dato trovato</span>");
            else if (Lang == "deu")
                Response.Write("<span class='lblRicerca'>Daten, die nicht</span>");
            else
                Response.Write("<span class='lblRicerca'>Data not present</span>");
        }
        else
        {
            var grid = new WebGrid(null,
                                defaultSort: "Codice",
                                rowsPerPage: 10,
                                canPage: true,
                                canSort: true,
                                ajaxUpdateContainerId: "grid", //aggiornamento asincrono del contenuto di griglia utilizzando AJAX
                                                               // passa alla grid il risultato della chiamata a gridFamily con i parametri della pagina
                                ajaxUpdateCallback: "backGrid" //Callback cambio pagina webgrid e ordinamento(chiama una funzione javascript)
                                                               // senza aggiorna tutta la pagina

                        );
            
            grid.Bind(Datafamily);

            Response.Write(grid.GetHtml(htmlAttributes: new { id = "WebGrid" },
                           tableStyle: "webgrid",
                           headerStyle: "webgrid-header",
                           footerStyle: "webgrid-footer",
                           alternatingRowStyle: "webgrid-alternating-row",
                           selectedRowStyle: "webgrid-selected-row",
                           rowStyle: "webgrid-row-style",

                           columns: grid.Columns(

                                    grid.Column(
                                         columnName: "Codice",
                                         style: "styleCodice",
                                         //rendo cliccabile l'elemento e chiamo la vista sharp con i parametri id e lang
                                         format: (item) =>

                                             item.Immagine != "" && System.IO.File.Exists(imagepath + "/" + item.Immagine) ?

                                                 new HtmlString(Html.ActionLink((String)item.Codice, "../getTS.aspx", new { id = item.db_code, lang = ViewData["Lang"] }, new { target = "_blank" }) + "<br/>" +
                                                 Html.Raw(string.Format("<img src=\"{0}\" alt=''/>", Url.Action("../Resize.aspx", new { urlImg = item.Immagine }))))

                                                : Html.ActionLink((String)item.Codice, "../iTextSharp.aspx", new { pageindex = item.Id, lang = ViewData["Lang"] }, new { target = "_blank" })
                                         ),

                                    grid.Column(
                                         columnName: "Descrizione",
                                         style: "styleDes",
                                        format: (item) =>

                                            item.Descrizione != "" ?
                                            new HtmlString(Html.ActionLink((String)item.Descrizione, "../getTS.aspx", new { id = item.db_code, lang = ViewData["Lang"] }, new { target = "_blank" }) + "<br/>" +
                                                                           Html.Raw(string.Format("<a href='#' onclick='searchFamily(\"{0}\",\"{1}\")'>" + item.Famiglia + "</a>", item.ValoreId, ViewData["Lang"])))

                                            : Html.Raw(string.Format("<a href='#' onclick='searchFamily(\"{0}\",\"{1}\")'>" + item.Famiglia + "</a>", item.ValoreId, ViewData["Lang"]))
                                        ),
                                        
                                    grid.Column(
                                         columnName: "Diametro",
                                         style: "styleDia"
                                         ),
                                         
                                    grid.Column(
                                         columnName: "Applicazione",
                                         style: "styleApp")
                  )));

            Response.Write("<br/>");

            if (Lang == "ita")
                Response.Write("<span id=elem> Pagine: " + grid.PageCount + "&nbsp&nbsp&nbsp&nbspArticoli: " + Datafamily.Count + "</span>");
            else if (Lang == "deu")
                Response.Write("<span id=elem> Seiten: " + grid.PageCount + "&nbsp&nbsp&nbsp&nbspProdukte: " + Datafamily.Count + "</span>");
            else
                Response.Write("<span id=elem> Pages: " + grid.PageCount + "&nbsp&nbsp&nbsp&nbspProducts: " + Datafamily.Count + "</span>");
        } 
    %>
</div>
