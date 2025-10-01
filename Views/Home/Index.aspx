<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/Site1.Master" Inherits="System.Web.Mvc.ViewPage<dynamic>" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <br />
    <%
        String Lang = (String)ViewData["Lang"];
        Response.Write(Html.Hidden("lang", Lang));

        if (Lang == "ita")
        {
            Response.Write(Html.Label("lblInit", "Qualora l'apertura delle schede tecniche generi un errore vi preghiamo di aggiornare "));
            Response.Write("<b>Internet Explorer alla versione 8 e Acrobat Reader alla versione 9</b> o superiori.");
        }
        else if (Lang == "deu")
        {
            Response.Write(Html.Label("lblInit", "Im Falle von Fehlern, bitte aktualisieren Sie Ihren "));
            Response.Write("<b>Internet Explorer auf Version 8 und Acrobat Reader auf Version 9</b> o höher.");
        }
        else {
            Response.Write(Html.Label("lblInit", "In case of any errors, please upgrade your "));
            Response.Write("<b>Internet Explorer to version 8 and Acrobat Reader to version 9</b> o higher.");
        }
    %>
    <br />
    <br />
    <%
        if (Lang == "ita")
            Response.Write(Html.Label("lblRicerca", "Ricerca per CODICE o descrizione articolo"));
        else if(Lang =="deu" )
            Response.Write(Html.Label("lblRicerca", "Suche nach Code oder Artikelbeschreibung"));
        else
            Response.Write(Html.Label("lblRicerca", "Search for code or item description"));
    %>
    <br />
    <input id="txtRicerca" type="text" />
    <input type="text" style="visibility: hidden; width:1px;" />

     <%
        if (Lang == "ita")
            Response.Write("<input id='btnCerca' type='button' value='Cerca' />");
        else if(Lang == "deu")
            Response.Write("<input id='btnCerca' type='button' value='Suche' />");
        else
            Response.Write("<input id='btnCerca' type='button' value='Search' />");
    %>

    <br />
    <br />
    <%
        if (Lang == "ita")
            Response.Write(Html.Label("lblFamiglia", "Ricerca per famiglia"));
        else if (Lang == "deu")
            Response.Write(Html.Label("lblFamiglia", "Suche nach Familie"));
        else
            Response.Write(Html.Label("lblFamiglia", "Search for family"));
        
    %>
</asp:Content>

<asp:Content ID="Content4" ContentPlaceHolderID="Ddl" runat="server">
    <% Html.RenderAction("DdlFamily", "Home", new { Lang = ViewData["Lang"] });%>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="Grid" runat="server">
    <% Html.RenderAction("GridFamily", "Home", new { Lang = ViewData["Lang"] }); %>
</asp:Content>
