ï»¿

$(function () {
    debugger;


    function ByDocCategoryCount() {
        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/DocumentManagements/ByDocCategoryCount',
            dataType: "html",
            async: false,
            success: function (data) {
                $(".ByDocCategoryCount").html(data);


            },
            error: function (data) {

            },
        })
    }
    ByDocCategoryCount();
});