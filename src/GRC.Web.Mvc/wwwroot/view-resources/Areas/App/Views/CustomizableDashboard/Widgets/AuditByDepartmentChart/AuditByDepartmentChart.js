$(function () {
    debugger;
    abp.event.trigger('app.auditbydepartmentchart');


    abp.event.on('app.auditbydepartmentchart', function () {
        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/InternalAuditSchedules/AuditByDepartmentChart',
            dataType: "html",
            async: false,
            success: function (data) {
                debugger;
                $(".AuditByDepartmentChart").html(data);


            },
            error: function (data) {

            },
        })
    })
});