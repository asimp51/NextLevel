ï»¿


$(function () {
    debugger;


    function ByCARCountBySource() {
        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/CorrectiveActions/ByCARCountBySource',
            dataType: "html",
            async: false,
            success: function (data) {
                $(".ByCARCountBySource").html(data);


            },
            error: function (data) {

            },
        })
    }
    ByCARCountBySource();
});