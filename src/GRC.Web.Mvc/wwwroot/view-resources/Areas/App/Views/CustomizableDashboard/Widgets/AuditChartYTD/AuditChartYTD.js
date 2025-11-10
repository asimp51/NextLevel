ï»¿
$(function () {
    debugger;


    function AuditChartYTD() {
        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/InternalAuditSchedules/AuditChartYTD',
            dataType: "html",
            async: false,
            success: function (data) {
                $(".AuditChartYTD").html(data);


            },
            error: function (data) {

            },
        })
    }
    AuditChartYTD();
});