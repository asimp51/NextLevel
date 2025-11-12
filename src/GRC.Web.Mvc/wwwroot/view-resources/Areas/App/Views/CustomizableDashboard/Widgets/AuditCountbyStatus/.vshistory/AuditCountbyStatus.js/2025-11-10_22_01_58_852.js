ï»¿


$(function () {
    debugger;


    function AuditCountbyStatus() {
        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/InternalAuditSchedules/AuditCountbyStatus',
            dataType: "html",
            async: false,
            success: function (data) {
                $(".AuditCountbyStatus").html(data);


            },
            error: function (data) {

            },
        })
    }
    AuditCountbyStatus();
});