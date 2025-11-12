ï»¿




$(function () {
    debugger;


    function MRMByDepartmentChart() {
        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/ManagementReviews/MRMByDepartmentChart',
            dataType: "html",
            async: false,
            success: function (data) {
                $(".MRMByDepartmentChart").html(data);


            },
            error: function (data) {

            },
        })
    }
    MRMByDepartmentChart();
});