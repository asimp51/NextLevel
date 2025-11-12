ï»¿


$(function () {
    debugger;


    function ByCARSourceChart() {
        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/CorrectiveActions/ByCARSourceChart',
            dataType: "html",
            async: false,
            success: function (data) {
                $(".ByCARSourceChart").html(data);


            },
            error: function (data) {

            },
        })
    }
    ByCARSourceChart();
});