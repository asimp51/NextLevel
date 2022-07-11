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
            var type = $("#Type1").val();
            var pivot;
            pivot = new WebDataRocks({
                container: "#PivotTable",
                toolbar: true,
                report: {
                    dataSource: {
                        data: JSON.parse(Period),
                    }
                },
                reportcomplete: function () {
                    pivot.off("reportcomplete");
                    pivotTableReportComplete = true;
                    createGoogleChart();
                },

            });

            var pivotTableReportComplete = false;
            var googleChartsLoaded = false;

            google.charts.load('current', {
                'packages': ['corechart']
            });
            google.charts.setOnLoadCallback(onGoogleChartsLoaded);
            function onGoogleChartsLoaded() {
                googleChartsLoaded = true;
                if (pivotTableReportComplete) {
                    createGoogleChart(type);
                }
            }

            function createGoogleChart(type) {
                if (googleChartsLoaded) {
                    debugger;
                    pivot.googlecharts.getData({
                        type: type
                    },
                        drawChart,
                        drawChart
                    );
                }
            }

            function drawChart(_data) {
                var data = google.visualization.arrayToDataTable(_data.data);

                var options = {
                    title: $("#AnalyticsTwelve_Title").val(),
                    legend: {
                        position: 'top'
                    },
                    is3D: true,
                };

                var chart = new google.visualization.ColumnChart(document.getElementById('PivotChart'));
                chart.draw(data, options);
            }

           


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


            $(document).on('click', "li", function (e) {
                e.stopImmediatePropagation()
                debugger;
                if ($(this).parent().parent().parent().attr('id') === "wdr-tab-charts");
                {
                    var Period = $("#Period1").val();
                    var type = $("#Type1").val();
                    //    var pivot = $("#PivotTable").data("webdatarocks");

                    //var pivot = new WebDataRocks({
                    //    container: "#PivotTable",
                    //    toolbar: true,
                    //    report: {
                    //        dataSource: {
                    //            data: JSON.parse(Period),
                    //        }
                    //    },
                    //    reportcomplete: function () {
                    //        pivot.off("reportcomplete");
                    //        pivotTableReportComplete = true;
                    //        createGoogleChart(type);
                    //    },

                    //});

                    //var pivotTableReportComplete = false;
                    //var googleChartsLoaded = false;

                    google.charts.load('current', {
                        'packages': ['corechart']
                    });
                    google.charts.setOnLoadCallback(onGoogleChartsLoaded);
                    function onGoogleChartsLoaded() {
                        googleChartsLoaded = true;
                        if (pivotTableReportComplete) {
                            createGoogleChart(type);
                        }
                    }

                    function createGoogleChart(type) {
                        debugger;
                        if (googleChartsLoaded) {
                            debugger;
                            pivot.googlecharts.getData({
                                type: type
                            },
                                drawChart,
                                drawChart
                            );
                        }
                    }

                    function drawChart(_data) {
                        var data = google.visualization.arrayToDataTable(_data.data);

                        var options;
                        var chart;
                        debugger;
                        if (type == "column") {
                            options = {
                                title: $("#AnalyticsTwelve_Title").val(),
                                legend: {
                                    position: 'top'
                                },
                                is3D: true,
                            };
                            chart = new google.visualization.ColumnChart(document.getElementById('PivotChart'));

                        }
                        else if (type == "bar") {
                            options = {
                                title: $("#AnalyticsTwelve_Title").val(),
                                legend: {
                                    position: 'top'
                                },
                                is3D: true,
                            };
                            chart = new google.visualization.BarChart(document.getElementById('PivotChart'));

                        }
                        else if (type == "line") {
                            options = {
                                title: $("#AnalyticsTwelve_Title").val(),
                                legend: {
                                    position: 'top'
                                },
                                is3D: true,
                            };
                            chart = new google.visualization.LineChart(document.getElementById('PivotChart'));

                        }
                        else if (type == "pie") {
                            options = {
                                title: $("#AnalyticsTwelve_Title").val(),
                                legend: {
                                    position: 'top'
                                },
                                is3D: true,
                            };
                            chart = new google.visualization.PieChart(document.getElementById('PivotChart'));

                        }
                        else if (type == "stacked_column") {
                            options = {
                                title: $("#AnalyticsTwelve_Title").val(),
                                legend: {
                                    position: 'top'
                                },
                                is3D: true,
                                isStacked: true,
                            };
                            chart = new google.visualization.ColumnChart(document.getElementById('PivotChart'));

                        }
                        chart.draw(data, options);
                    }
                }
            });

        };


    };
})(jQuery);

function setTheme(cssUrl) {
    var prevThemeTags = getPrevTheme();
    var link = document.createElement('link');
    link.href = cssUrl;
    link.rel = "stylesheet";
    link.type = "text/css";
    link["onload"] = function () {
        if (prevThemeTags != null) {
            for (var i = 0; i < prevThemeTags.length; i++) {
                if (window.ActiveXObject || "ActiveXObject" in window) {
                    prevThemeTags[i].removeNode(true);
                } else {
                    prevThemeTags[i].remove();
                }
            }
        }
    };
    document.body.appendChild(link);
}

function getPrevTheme() {
    var linkTags = document.head.getElementsByTagName("link");
    var prevThemeTags = [];
    for (var i = 0; i < linkTags.length; i++) {
        if (linkTags[i].href.indexOf("webdatarocks.min.css") > -1 || linkTags[i].href.indexOf("webdatarocks.css") > -1) {
            prevThemeTags.push(linkTags[i]);
        }
    }
    linkTags = document.body.getElementsByTagName("link");
    for (var i = 0; i < linkTags.length; i++) {
        if (linkTags[i].href.indexOf("webdatarocks.min.css") > -1 || linkTags[i].href.indexOf("webdatarocks.css") > -1) {
            prevThemeTags.push(linkTags[i]);
        }
    }
    return prevThemeTags;
}
var header = document.getElementById("buttons-toolbar");
var btns = header.getElementsByClassName("btn-theme");
for (var i = 0; i < btns.length; i++) {
    btns[i].addEventListener("click", buttonHandler);
}

//function buttonHandler() {
//    var current = document.getElementsByClassName("btn-active");
//    current[0].className = current[0].className.replace(" btn-active", "");
//    this.className += " btn-active";
//}