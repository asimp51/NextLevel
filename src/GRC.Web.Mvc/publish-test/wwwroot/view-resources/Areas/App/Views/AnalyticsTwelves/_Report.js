(function ($) {
    app.modals.ViewAnalyticsTwelveModal = function () {
        debugger;
        this.init = function (modalManager) {
            _modalManager = modalManager;

			
            var modal = _modalManager.getModal();
            modal.find('.datepicker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                viewMode: 'months',
                format: 'MM/YYYY',
                //    viewMode: 'months',
                //minDate: new Date(),
            });

            var Period = $("#Period1").val();
          
            var pivotObj = new ej.pivotview.PivotView({
                dataSourceSettings: {
                    expandAll: false,
                    dataSource: JSON.parse(Period),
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
           


            function formatState(state) {
                if (!state.id) {
                    return state.text;
                }
                var profileId = (state.element.title == "" ? null : state.element.title)
                var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + state.id + "&profilePictureId=" + profileId;

                var $state = $(
                    '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + state.text + '</span>'
                );
                return $state;

            }
            modalId = _modalManager.getModalId();

            modal.find(".select2-employee").select2({
                templateResult: formatState,
                templateSelection: formatState,
                dropdownParent: $('#' + modalId)

            });
            modal.find("#organizationUnitId").select2();



        };


    };
})(jQuery);
function onChartLoad(args) {
    var selectedTheme = location.hash.split("/")[1];
    selectedTheme = selectedTheme ? selectedTheme : "Material";
    args.chart.theme = (selectedTheme.charAt(0).toUpperCase() +
        selectedTheme.slice(1)).replace(/-dark/i, 'Dark').replace(/contrast/i, 'Contrast');
}
function saveReport(args) {
    var reports = [];
    var isSaved = false;
    if (localStorage.pivotviewReports && localStorage.pivotviewReports !== "") {
        reports = JSON.parse(localStorage.pivotviewReports);
    }
    if (args.report && args.reportName && args.reportName !== '') {
        reports.map(function (item) {
            if (args.reportName === item.reportName) {
                item.report = args.report;
                isSaved = true;
            }
        });
        if (!isSaved) {
            reports.push(args);
        }
        localStorage.pivotviewReports = JSON.stringify(reports);
    }
}
function fetchReport(args) {
    var reportCollection = [];
    var reeportList = [];
    if (localStorage.pivotviewReports && localStorage.pivotviewReports !== "") {
        reportCollection = JSON.parse(localStorage.pivotviewReports);
    }
    reportCollection.map(function (item) {
        reeportList.push(item.reportName);
    });
    args.reportName = reeportList;
}
function loadReport(args) {
    var pivotObj = document.getElementById('pivotview').ej2_instances[0];
    var reportCollection = [];
    if (localStorage.pivotviewReports && localStorage.pivotviewReports !== "") {
        reportCollection = JSON.parse(localStorage.pivotviewReports);
    }
    reportCollection.map(function (item) {
        if (args.reportName === item.reportName) {
            args.report = item.report;
        }
    });
    if (args.report) {
        pivotObj.dataSourceSettings = JSON.parse(args.report).dataSourceSettings;
    }
}
function removeReport(args) {
    var reportCollection = [];
    if (localStorage.pivotviewReports && localStorage.pivotviewReports !== "") {
        reportCollection = JSON.parse(localStorage.pivotviewReports);
    }
    for (var i = 0; i < reportCollection.length; i++) {
        if (reportCollection[i].reportName === args.reportName) {
            reportCollection.splice(i, 1);
        }
    }
    if (localStorage.pivotviewReports && localStorage.pivotviewReports !== "") {
        localStorage.pivotviewReports = JSON.stringify(reportCollection);
    }
}
function renameReport(args) {
    var reportCollection = [];
    if (localStorage.pivotviewReports && localStorage.pivotviewReports !== "") {
        reportCollection = JSON.parse(localStorage.pivotviewReports);
    }
    if (args.isReportExists) {
        for (var i = 0; i < reportCollection.length; i++) {
            if (reportCollection[i].reportName === args.rename) {
                reportCollection.splice(i, 1);
            }
        }
    }
    reportCollection.map(function (item) {
        if (args.reportName === item.reportName) {
            item.reportName = args.rename;
        }
    });
    if (localStorage.pivotviewReports && localStorage.pivotviewReports !== "") {
        localStorage.pivotviewReports = JSON.stringify(reportCollection);
    }
}
function newReport() {
    var pivotObj = document.getElementById('pivotview').ej2_instances[0];
    pivotObj.setProperties({
        dataSourceSettings: {
            columns: [],
            rows: [],
            values: [],
            filters: []
        }
    }, false);
}
function beforeToolbarRender(args) {
    args.customToolbar.splice(6, 0, {
        type: 'Separator'
    });
    args.customToolbar.splice(9, 0, {
        type: 'Separator'
    });
}