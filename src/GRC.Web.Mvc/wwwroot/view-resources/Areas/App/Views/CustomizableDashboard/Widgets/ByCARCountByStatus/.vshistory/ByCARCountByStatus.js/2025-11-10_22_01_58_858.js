ï»¿

$(function () {
    debugger;


    function ByCARCountByStatus() {
        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/CorrectiveActions/ByCARCountByStatus',
            dataType: "html",
            async: false,
            success: function (data) {
                $(".ByCARCountByStatus").html(data);


            },
            error: function (data) {

            },
        })
    }
    ByCARCountByStatus();
});