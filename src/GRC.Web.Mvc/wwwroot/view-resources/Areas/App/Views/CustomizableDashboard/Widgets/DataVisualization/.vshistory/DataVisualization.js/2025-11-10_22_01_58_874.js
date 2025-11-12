ï»¿$(function () {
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

                var pivotObj = new ej.pivotview.PivotView({
                    dataSourceSettings: {
                        expandAll: false,
                        dataSource: JSON.parse($("#Period1").val()),
                        enableSorting: true,
                        allowLabelFilter: true,
                        allowValueFilter: true,
                    },
                    allowExcelExport: true,
                    allowConditionalFormatting: true,
                    allowNumberFormatting: true,
                    allowPdfExport: true,
                    showToolbar: true,
                    allowCalculatedField: true,
                    enableVirtualization: true,
                    allowDeferLayoutUpdate: true,
                    allowDrillThrough: true,
                    showGroupingBar: true,
                    allowGrouping: true,
                    enableValueSorting: true,
                    displayOption: { view: 'Both' },
                    chartSettings: {
                        title: $("#Detail").val(),
                        load: function (args) {
                            var selectedTheme = location.hash.split("/")[1];
                            selectedTheme = selectedTheme ? selectedTheme : "Material";
                            args.chart.theme = (selectedTheme.charAt(0).toUpperCase() +
                                selectedTheme.slice(1)).replace(/-dark/i, 'Dark').replace(/contrast/i, 'Contrast');
                        }
                    },
                    allowCalculatedField: true,
                    showFieldList: true,
                    width: '100%',
                    toolbar: ['Grid', 'Chart', 'Export', 'SubTotal', 'GrandTotal', 'Formatting', 'FieldList'],

                    toolbarRender: function (args) {
                        args.customToolbar.splice(6, 0, {
                            type: 'Separator'
                        });
                        args.customToolbar.splice(9, 0, {
                            type: 'Separator'
                        });
                    },
                    height: 650,
                    gridSettings: {
                        columnWidth: 140
                    }
                });
                pivotObj.appendTo('#PivotTable');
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
                var pivotObj = new ej.pivotview.PivotView({
                    dataSourceSettings: {
                        expandAll: false,
                        dataSource: JSON.parse($("#Period1").val()),
                        enableSorting: true,
                        allowLabelFilter: true,
                        allowValueFilter: true,
                    },
                    allowExcelExport: true,
                    allowConditionalFormatting: true,
                    allowNumberFormatting: true,
                    allowPdfExport: true,
                    showToolbar: true,
                    allowCalculatedField: true,
                    enableVirtualization: true,
                    allowDeferLayoutUpdate: true,
                    allowDrillThrough: true,
                    showGroupingBar: true,
                    allowGrouping: true,
                    enableValueSorting: true,
                    displayOption: { view: 'Both' },
                    chartSettings: {
                        title: $("#Detail").val(),
                        load: function (args) {
                            var selectedTheme = location.hash.split("/")[1];
                            selectedTheme = selectedTheme ? selectedTheme : "Material";
                            args.chart.theme = (selectedTheme.charAt(0).toUpperCase() +
                                selectedTheme.slice(1)).replace(/-dark/i, 'Dark').replace(/contrast/i, 'Contrast');
                        }
                    },
                    allowCalculatedField: true,
                    showFieldList: true,
                    width: '100%',
                    toolbar: ['Grid', 'Chart', 'Export', 'SubTotal', 'GrandTotal', 'Formatting', 'FieldList'],

                    toolbarRender: function (args) {
                        args.customToolbar.splice(6, 0, {
                            type: 'Separator'
                        });
                        args.customToolbar.splice(9, 0, {
                            type: 'Separator'
                        });
                    },
                    height: 650,
                    gridSettings: {
                        columnWidth: 140
                    }
                });
                pivotObj.appendTo('#PivotTable');

            },
            error: function (data) {
                console.log(data)
            },
        });
    })


});