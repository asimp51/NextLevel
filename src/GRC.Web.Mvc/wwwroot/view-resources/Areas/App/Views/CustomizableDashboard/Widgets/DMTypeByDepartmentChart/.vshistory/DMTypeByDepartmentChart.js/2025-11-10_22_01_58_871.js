ï»¿



$(function () {
    debugger;


    function DMTypeByDepartmentChart() {
        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/DocumentManagements/DMTypeByDepartmentChart',
            dataType: "html",
            async: false,
            success: function (data) {
                $(".DMTypeByDepartmentChart").html(data);


            },
            error: function (data) {

            },
        })
    }
    DMTypeByDepartmentChart();
});