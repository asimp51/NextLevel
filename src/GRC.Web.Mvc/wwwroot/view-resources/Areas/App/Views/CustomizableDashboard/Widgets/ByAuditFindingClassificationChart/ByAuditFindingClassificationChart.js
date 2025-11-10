ï»¿

$(function () {
    debugger;


    function ByAuditFindingClassificationChart() {
        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/InternalAuditSchedules/ByAuditFindingClassificationChart',
            dataType: "html",
            async: false,
            success: function (data) {
                $(".ByAuditFindingClassificationChart").html(data);


            },
            error: function (data) {

            },
        })
    }
    ByAuditFindingClassificationChart();
});