ï»¿

$(function () {
    debugger;


    function MRMByMeetingTypeChart() {
        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/ManagementReviews/MRMByMeetingTypeChart',
            dataType: "html",
            async: false,
            success: function (data) {
                $(".MRMByMeetingTypeChart").html(data);


            },
            error: function (data) {

            },
        })
    }
    MRMByMeetingTypeChart();
});