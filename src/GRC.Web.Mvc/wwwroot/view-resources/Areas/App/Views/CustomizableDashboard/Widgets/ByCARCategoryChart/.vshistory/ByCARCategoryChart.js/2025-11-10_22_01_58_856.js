ï»¿

$(function () {
    debugger;


    function ByCARCategoryChart() {
        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/CorrectiveActions/ByCARCategoryChart',
            dataType: "html",
            async: false,
            success: function (data) {
                $(".ByCARCategoryChart").html(data);


            },
            error: function (data) {

            },
        })
    }
    ByCARCategoryChart();
});