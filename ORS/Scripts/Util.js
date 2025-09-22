var Vacjs = {


    Index_gvVacListPartial_OnSelectionChanged: function (s, e) {
        var m = "";
        var customer = s.GetSelectedKeysOnPage();
        m = customer[0];
        if (customer.length === 1) {
            //alert(m);
            document.getElementById("selectedRow").innerHTML = m;
        }
    },
    Index_gvVacListPartial_SelectPageRow: function (s, e) {

        var nPageRows = s.GetVisibleRowsOnPage();
        var nPages = s.GetPageCount();
        var nIndex = s.GetPageIndex();
        var topIndex = 0;
        if (nPages > 1 && nIndex === 0) {
            document.getElementById("RowsInPage").innerHTML = nPageRows;
        }
        if (nIndex > 0) {
            var nRows = document.getElementById("RowsInPage").innerHTML;
            topIndex = nIndex * nRows;
        }
        s.SelectRowOnPage(topIndex);
    }
}