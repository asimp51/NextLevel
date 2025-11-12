ï»¿


$(function () {
    debugger;


    function CARCategoryByDepartmentChart() {
        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/CorrectiveActions/CARCategoryByDepartmentChart',
            dataType: "html",
            async: false,
            success: function (data) {
                $(".CARCategoryByDepartmentChart").html(data);


            },
            error: function (data) {

            },
        })
    }
    CARCategoryByDepartmentChart();
});