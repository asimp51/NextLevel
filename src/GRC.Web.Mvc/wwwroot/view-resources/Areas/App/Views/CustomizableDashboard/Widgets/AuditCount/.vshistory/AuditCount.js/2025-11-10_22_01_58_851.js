ï»¿

$(function () {
    debugger;


    function AuditCount() {
        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/InternalAuditSchedules/AuditCount',
            dataType: "html",
            async: false,
            success: function (data) {
                $(".AuditCount").html(data);


            },
            error: function (data) {

            },
        })
    }
    AuditCount();
});