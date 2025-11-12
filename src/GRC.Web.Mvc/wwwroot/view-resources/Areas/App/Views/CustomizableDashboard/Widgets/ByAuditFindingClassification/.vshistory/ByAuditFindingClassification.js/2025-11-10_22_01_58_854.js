ï»¿

$(function () {
    debugger;


    function ByAuditFindingClassification() {
        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/InternalAuditSchedules/ByAuditFindingClassification',
            dataType: "html",
            async: false,
            success: function (data) {
                $(".ByAuditFindingClassification").html(data);


            },
            error: function (data) {

            },
        })
    }
    ByAuditFindingClassification();
});