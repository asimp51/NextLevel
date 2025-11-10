ï»¿

$(function () {
    debugger;


    function DMCategoryByDepartmentChart() {
        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/DocumentManagements/DMCategoryByDepartmentChart',
            dataType: "html",
            async: false,
            success: function (data) {
                $(".DMCategoryByDepartmentChart").html(data);


            },
            error: function (data) {

            },
        })
    }
    DMCategoryByDepartmentChart();
});