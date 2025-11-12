ï»¿

$(function () {
    debugger;


    function CARStatusByDepartmentChart() {
        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/CorrectiveActions/CARStatusByDepartmentChart',
            dataType: "html",
            async: false,
            success: function (data) {
                $(".CARStatusByDepartmentChart").html(data);


            },
            error: function (data) {

            },
        })
    }
    CARStatusByDepartmentChart();
});