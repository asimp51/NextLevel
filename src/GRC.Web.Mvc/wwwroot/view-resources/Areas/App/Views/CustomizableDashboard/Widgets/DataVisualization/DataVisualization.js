$(function () {
    debugger;


    function DataVisualization() {
        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/AnalyticsTwelves/DataVisualizationReport',
            dataType: "html",
            async: false,
            success: function (data) {
                $(".DataVisualization").html(data);

                $("#SelectedReport").select2();
            },
            error: function (data) {

            },
        })
    }
    function GetVisualization() {
        var id = $("#SelectedReport").val();
        abp.ui.setBusy();

        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/AnalyticsTwelves/GetReportTemplate',
            dataType: "html",
            data: { Id: id },
            async: true,
            success: function (data) {
                debugger
                abp.ui.clearBusy();

                $("#ChartTemplate").html("");
                $("#ChartTemplate").html(data);


            },
            error: function (data) {
                console.log(data)
            },
        });
    }
    DataVisualization();
    GetVisualization();


    $("#SelectedReport").change(function () {
        var id = this.value;
        abp.ui.setBusy();

        $.ajax({
            type: "POST",
            url: abp.appPath + 'App/AnalyticsTwelves/GetReportTemplate',
            dataType: "html",
            data: { Id: id },
            async: true,
            success: function (data) {
                debugger
                abp.ui.clearBusy();

                $("#ChartTemplate").html("");
                $("#ChartTemplate").html(data);


            },
            error: function (data) {
                console.log(data)
            },
        });
    })


});