<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<dynamic>" %>
<div id="ddlfamily">
    <%
        var famiglie = (Dictionary<int, string>)(this.Model);

        Response.Write(Html.DropDownList("ddlfamiglie", new SelectList((IEnumerable)famiglie.OrderBy(x => x.Value), "key", "value", famiglie.Keys), "-- select to filter --"));
    %>
        <div id="loading">
        <img id="ajax_loader" src="Content/Themes/Base/gif_anim/ajax-loader.gif" alt="wait" />
    </div>
</div>
