ï»¿

$(function () {
    debugger;


    function CARByDepartmentChart() {
        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/CorrectiveActions/CARByDepartmentChart',
            dataType: "html",
            async: false,
            success: function (data) {
                $(".CARByDepartmentChart").html(data);


            },
            error: function (data) {

            },
        })
    }
    CARByDepartmentChart();
});