ï»¿


$(function () {
    debugger;


    function ByDocTypeCount() {
        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/DocumentManagements/ByDocTypeCount',
            dataType: "html",
            async: false,
            success: function (data) {
                $(".ByDocTypeCount").html(data);


            },
            error: function (data) {

            },
        })
    }
    ByDocTypeCount();
});