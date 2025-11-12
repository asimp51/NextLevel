ï»¿$(function () {
    debugger;


    function Auditbydepartmentchart() {
        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/InternalAuditSchedules/AuditByDepartmentChart',
            dataType: "html",
            async: false,
            success: function (data) {
                $(".AuditByDepartmentChart").html(data);


            },
            error: function (data) {

            },
        })
    }
    Auditbydepartmentchart();
});