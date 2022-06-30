var MyTable;

(function () {
    $(function () {
        var _analyticsTwelvesService = abp.services.app.analyticsTwelves;

        var _$analyticsTwelveInformationForm = $('form[name=AnalyticsTwelveInformationsForm]');
        _$analyticsTwelveInformationForm.validate();

        var _AnalyticsTwelveuserLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticsTwelves/UserLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnalyticsTwelves/_AnalyticsTwelveUserLookupTableModal.js',
            modalClass: 'UserLookupTableModal'
        }); var _AnalyticsTwelveorganizationUnitLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticsTwelves/OrganizationUnitLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnalyticsTwelves/_AnalyticsTwelveOrganizationUnitLookupTableModal.js',
            modalClass: 'OrganizationUnitLookupTableModal'
        }); var _AnalyticsTwelvehseSiteLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticsTwelves/HSESiteLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnalyticsTwelves/_AnalyticsTwelveHSESiteLookupTableModal.js',
            modalClass: 'HSESiteLookupTableModal'
        }); var _AnalyticsTwelveanalyticReportLookupTableModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticsTwelves/AnalyticReportLookupTableModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnalyticsTwelves/_AnalyticsTwelveAnalyticReportLookupTableModal.js',
            modalClass: 'AnalyticReportLookupTableModal'
        });

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            viewMode: 'months',
            format: 'MM/YYYY',
            //    viewMode: 'months',
            minDate: new Date(),
        });

        $('#OpenUserLookupTableButton').click(function () {

            var analyticsTwelve = _$analyticsTwelveInformationForm.serializeFormToObject();

            _AnalyticsTwelveuserLookupTableModal.open({ id: analyticsTwelve.userId, displayName: analyticsTwelve.userName }, function (data) {
                _$analyticsTwelveInformationForm.find('input[name=userName]').val(data.displayName);
                _$analyticsTwelveInformationForm.find('input[name=userId]').val(data.id);
            });
        });

        $('#ClearUserNameButton').click(function () {
            _$analyticsTwelveInformationForm.find('input[name=userName]').val('');
            _$analyticsTwelveInformationForm.find('input[name=userId]').val('');
        });

        $('#OpenOrganizationUnitLookupTableButton').click(function () {

            var analyticsTwelve = _$analyticsTwelveInformationForm.serializeFormToObject();

            _AnalyticsTwelveorganizationUnitLookupTableModal.open({ id: analyticsTwelve.organizationUnitId, displayName: analyticsTwelve.organizationUnitDisplayName }, function (data) {
                _$analyticsTwelveInformationForm.find('input[name=organizationUnitDisplayName]').val(data.displayName);
                _$analyticsTwelveInformationForm.find('input[name=organizationUnitId]').val(data.id);
            });
        });

        $('#ClearOrganizationUnitDisplayNameButton').click(function () {
            _$analyticsTwelveInformationForm.find('input[name=organizationUnitDisplayName]').val('');
            _$analyticsTwelveInformationForm.find('input[name=organizationUnitId]').val('');
        });

        $('#OpenHSESiteLookupTableButton').click(function () {

            var analyticsTwelve = _$analyticsTwelveInformationForm.serializeFormToObject();

            _AnalyticsTwelvehseSiteLookupTableModal.open({ id: analyticsTwelve.hseSiteId, displayName: analyticsTwelve.hseSiteSiteName }, function (data) {
                _$analyticsTwelveInformationForm.find('input[name=hseSiteSiteName]').val(data.displayName);
                _$analyticsTwelveInformationForm.find('input[name=hseSiteId]').val(data.id);
            });
        });

        $('#ClearHSESiteSiteNameButton').click(function () {
            _$analyticsTwelveInformationForm.find('input[name=hseSiteSiteName]').val('');
            _$analyticsTwelveInformationForm.find('input[name=hseSiteId]').val('');
        });

        $('#OpenAnalyticReportLookupTableButton').click(function () {

            var analyticsTwelve = _$analyticsTwelveInformationForm.serializeFormToObject();

            _AnalyticsTwelveanalyticReportLookupTableModal.open({ id: analyticsTwelve.analyticReportId, displayName: analyticsTwelve.analyticReportReportName }, function (data) {
                _$analyticsTwelveInformationForm.find('input[name=analyticReportReportName]').val(data.displayName);
                _$analyticsTwelveInformationForm.find('input[name=analyticReportId]').val(data.id);
            });
        });

        $('#ClearAnalyticReportReportNameButton').click(function () {
            _$analyticsTwelveInformationForm.find('input[name=analyticReportReportName]').val('');
            _$analyticsTwelveInformationForm.find('input[name=analyticReportId]').val('');
        });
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

        $(".select2-employee").select2({
            templateResult: formatState,
            templateSelection: formatState,

        });
        //jexcel.setLicense('YWYwOWM1NjYzNzRiNWYzOWU5N2RmOTkzMzdhOGI4MWM4ZGZlZDk4ZmQwNWM4ZmE1ZmZjZWE0MTk1YWY4ZTQxNzhlZGYwNTdjNTg1OTRmZTY1YTMzY2M0M2IwNWM2MGRmMmMzNTkwMWZmMjFiZTBkMjA5MDVlY2RhNDVhYWY0ZmIsZXlKdVlXMWxJam9pU25Od2NtVmhaSE5vWldWMElpd2laR0YwWlNJNk1UWTRNelF4TkRBd01Dd2laRzl0WVdsdUlqcGJJbXB6YUdWc2JDNXVaWFFpTENKcWMzQnlaV0ZrYzJobFpYUXVZMjl0SWl3aVkzTmlMbUZ3Y0NJc0luVmxMbU52YlM1aWNpSXNJblZ1YVhSbFpDNWxaSFZqWVhScGIyNGlMQ0p6WVc5eWIyTnJMbU52YlNJc0luVmxMbU52YlM1aWNpSXNJblZ1YVhSbFpDNWxaSFZqWVhScGIyNGlMQ0pzYjJOaGJHaHZjM1FpWFN3aWNHeGhiaUk2SWpNaUxDSnpZMjl3WlNJNld5SjJOeUlzSW5ZNElpd2lkamtpTENKd1lYSnpaWElpTENKemFHVmxkSE1pTENKbWIzSnRjeUlzSW5KbGJtUmxjaUlzSW1admNtMTFiR0VpTENKamFHRnlkSE1pTENKcGJYQnZjblJsY2lJc0luWmhiR2xrWVhScGIyNXpJaXdpWm05eWJYTWlMQ0ptYjNKdGRXeGhJaXdpY21WdVpHVnlJaXdpY0dGeWMyVnlJaXdpYVcxd2IzSjBaWElpWFgwPQ==');
        //jexcel.setExtensions({ parser, render });
        var id = $("#id").val();
        var Period = $("#Period").val();

        debugger;
        if (id == "") {
            MyTable = jexcel(document.getElementById('ReportTemplate'), {
                // tabs: true,
                minDimensions: [10, 10],
                colWidths: [150, 150, 150, 150, 150, 150, 150, 150, 150, 150],
                //     worksheetName: 'Employees',
                columnDrag: true,
                tableOverflow: true,
                tableWidth: '1000px',
                //    freezeColumns: 1,
                //  allowComments: true,
                columnSorting: false,
                //  toolbar: true,
                filters: false,
                //contextMenu: function (obj, x, y, e, items, section) {
                //    var items = [];
                //    var o = obj.parent.config;

                //    // Click in the tabs
                //    if (section == 'tabs') {
                //        if (o.allowRenameWorksheet == true) {
                //            items.push({
                //                title: T('Rename this worksheet'),
                //                onclick: function () {
                //                    var newName = prompt(T('Rename this worksheet'), e.target.innerText);
                //                    if (newName) {
                //                        obj.parent.renameWorksheet(a1, newName);
                //                    }
                //                }
                //            });
                //        }

                //        if (o.allowDeleteWorksheet == true) {
                //            items.push({
                //                title: T('Delete this worksheet'),
                //                onclick: function () {
                //                    if (confirm(T('Are you sure?'), e.target.innerText)) {
                //                        obj.parent.deleteWorksheet(a1);
                //                    }
                //                }
                //            });
                //        }

                //        items.push({ type: 'line' });
                //    }

                //    // Nested header only
                //    if (section == 'nested') {
                //        // Rename nested headers
                //        items.push({
                //            title: T('Rename this cell'),
                //            onclick: function () {
                //                // Get the new title
                //                var text = prompt(T('Rename this cell'), e.target.innerText);
                //                // Update the nested cell title
                //                obj.setNestedCell(a1, a2, { title: text });
                //            }
                //        });

                //        items.push({ type: 'line' });
                //    }

                //    // Sections that affect the selection
                //    if (section == 'header' || section == 'row' || section == 'cell' || section == 'nested') {
                //        // Cut
                //        items.push({
                //            title: T('Cut'),
                //            icon: 'content_cut',
                //            shortcut: 'Ctrl + X',
                //            onclick: function () {
                //                obj.cut();
                //            }
                //        });

                //        // Copy
                //        items.push({
                //            title: T('Copy'),
                //            icon: 'content_copy',
                //            shortcut: 'Ctrl + C',
                //            onclick: function () {
                //                obj.copy();
                //            }
                //        });

                //        // Paste
                //        if (navigator && navigator.clipboard && navigator.clipboard.readText) {
                //            items.push({
                //                title: T('Paste'),
                //                icon: 'content_paste',
                //                shortcut: 'Ctrl + V',
                //                onclick: function () {
                //                    if (obj.selectedCell) {
                //                        navigator.clipboard.readText().then(function (text) {
                //                            if (text) {
                //                                obj.paste(obj.selectedCell[0], obj.selectedCell[1], text);
                //                            }
                //                        });
                //                    }
                //                }
                //            });
                //        }

                //        items.push({ type: 'line' });
                //    }

                //    // Clicking in the headers
                //    if (section == 'header') {
                //        // Insert a new column
                //        if (obj.options.allowInsertColumn == true) {
                //            items.push({
                //                title: T('Insert a new column before'),
                //                onclick: function () {
                //                    obj.insertColumn(1, parseInt(x), 1);
                //                }
                //            });
                //        }

                //        if (obj.options.allowInsertColumn == true) {
                //            items.push({
                //                title: T('Insert a new column after'),
                //                onclick: function () {
                //                    obj.insertColumn(1, parseInt(x), 0);
                //                }
                //            });
                //        }

                //        // Delete a column
                //        if (obj.options.allowDeleteColumn == true) {
                //            items.push({
                //                title: T('Delete selected columns'),
                //                onclick: function () {
                //                    obj.deleteColumn(obj.getSelectedColumns().length ? undefined : parseInt(x));
                //                }
                //            });
                //        }

                //        // Rename column
                //        //if (obj.options.allowRenameColumn == true) {
                //        //    items.push({
                //        //        title: T('Rename this column'),
                //        //        onclick: function () {
                //        //            obj.setHeader(x);
                //        //        }
                //        //    });
                //        //}

                //        // Sorting
                //        if (obj.options.columnSorting == true) {
                //            // Line
                //            items.push({ type: 'line' });

                //            items.push({
                //                title: T('Order ascending'),
                //                onclick: function () {
                //                    obj.orderBy(x, 0);
                //                }
                //            });
                //            items.push({
                //                title: T('Order descending'),
                //                onclick: function () {
                //                    obj.orderBy(x, 1);
                //                }
                //            });

                //            items.push({ type: 'line' });
                //        }
                //    }

                //    // Row only
                //    if (section == 'cell' || section == 'row') {
                //        // Insert new row
                //        if (obj.options.allowInsertRow == true) {
                //            items.push({
                //                title: T('Insert a new row before'),
                //                onclick: function () {
                //                    obj.insertRow(1, parseInt(y), 1);
                //                }
                //            });

                //            items.push({
                //                title: T('Insert a new row after'),
                //                onclick: function () {
                //                    obj.insertRow(1, parseInt(y));
                //                }
                //            });
                //        }

                //        if (obj.options.allowDeleteRow == true) {
                //            items.push({
                //                title: T('Delete selected rows'),
                //                onclick: function () {
                //                    obj.deleteRow(obj.getSelectedRows().length ? undefined : parseInt(y));
                //                }
                //            });
                //        }

                //        items.push({ type: 'line' });
                //    }

                //    // Click in the cell
                //    if (section == 'cell') {
                //        if (obj.options.allowComments == true) {
                //            var title = obj.records[a2][a1].element.getAttribute('title') || '';

                //            items.push({
                //                title: title ? T('Edit comments') : T('Add comments'),
                //                icon: 'notes',
                //                onclick: function () {
                //                    var cell = Helpers.getColumnNameFromCoords(a1, a2);
                //                    var comment = prompt(T('Comments'), title);
                //                    if (comment) {
                //                        obj.setComments(cell, comment);
                //                    }
                //                }
                //            });

                //            if (title) {
                //                items.push({
                //                    title: T('Clear comments'),
                //                    onclick: function () {
                //                        var cell = Helpers.getColumnNameFromCoords(a1, a2);
                //                        obj.setComments(cell, '');
                //                    }
                //                });
                //            }
                //        }

                //        // Line
                //        items.push({ type: 'line' });
                //    }

                //    // Save
                //    //if (o.allowExport) {
                //    //    items.push({
                //    //        title: T('Save as'),
                //    //        icon: 'save',
                //    //        shortcut: 'Ctrl + S',
                //    //        onclick: function () {
                //    //            obj.download();
                //    //        }
                //    //    });
                //    //}

                //    // About
                //    //if (o.about) {
                //    //    items.push({
                //    //        title: T('About'),
                //    //        icon: 'info',
                //    //        onclick: function () {
                //    //            if (o.about === true) {
                //    //                alert(Version().print());
                //    //            } else {
                //    //                alert(o.about);
                //    //            }
                //    //        }
                //    //    });
                //    //}

                //    return items;
                //}

            });
        }
        else if (Period != "") {
            MyTable = jexcel(document.getElementById('ReportTemplate'), {
                // tabs: true,
                minDimensions: [10, 10],
                colWidths: [150, 150, 150, 150, 150, 150, 150, 150, 150, 150],

                data: JSON.parse(Period),
                //     worksheetName: 'Employees',
                columnDrag: true,
                columnSorting: false,

                tableOverflow: true,
                tableWidth: '1570px',
                // freezeColumns: 1,
                //  allowComments: true,

                //  toolbar: true,
                filters: false,
                //contextMenu: function (obj, x, y, e, items, section) {
                //    var items = [];
                //    var o = obj.parent.config;

                //    // Click in the tabs
                //    if (section == 'tabs') {
                //        if (o.allowRenameWorksheet == true) {
                //            items.push({
                //                title: T('Rename this worksheet'),
                //                onclick: function () {
                //                    var newName = prompt(T('Rename this worksheet'), e.target.innerText);
                //                    if (newName) {
                //                        obj.parent.renameWorksheet(a1, newName);
                //                    }
                //                }
                //            });
                //        }

                //        if (o.allowDeleteWorksheet == true) {
                //            items.push({
                //                title: T('Delete this worksheet'),
                //                onclick: function () {
                //                    if (confirm(T('Are you sure?'), e.target.innerText)) {
                //                        obj.parent.deleteWorksheet(a1);
                //                    }
                //                }
                //            });
                //        }

                //        items.push({ type: 'line' });
                //    }

                //    // Nested header only
                //    if (section == 'nested') {
                //        // Rename nested headers
                //        items.push({
                //            title: T('Rename this cell'),
                //            onclick: function () {
                //                // Get the new title
                //                var text = prompt(T('Rename this cell'), e.target.innerText);
                //                // Update the nested cell title
                //                obj.setNestedCell(a1, a2, { title: text });
                //            }
                //        });

                //        items.push({ type: 'line' });
                //    }

                //    // Sections that affect the selection
                //    if (section == 'header' || section == 'row' || section == 'cell' || section == 'nested') {
                //        // Cut
                //        items.push({
                //            title: T('Cut'),
                //            icon: 'content_cut',
                //            shortcut: 'Ctrl + X',
                //            onclick: function () {
                //                obj.cut();
                //            }
                //        });

                //        // Copy
                //        items.push({
                //            title: T('Copy'),
                //            icon: 'content_copy',
                //            shortcut: 'Ctrl + C',
                //            onclick: function () {
                //                obj.copy();
                //            }
                //        });

                //        // Paste
                //        if (navigator && navigator.clipboard && navigator.clipboard.readText) {
                //            items.push({
                //                title: T('Paste'),
                //                icon: 'content_paste',
                //                shortcut: 'Ctrl + V',
                //                onclick: function () {
                //                    if (obj.selectedCell) {
                //                        navigator.clipboard.readText().then(function (text) {
                //                            if (text) {
                //                                obj.paste(obj.selectedCell[0], obj.selectedCell[1], text);
                //                            }
                //                        });
                //                    }
                //                }
                //            });
                //        }

                //        items.push({ type: 'line' });
                //    }

                //    // Clicking in the headers
                //    if (section == 'header') {
                //        // Insert a new column
                //        if (obj.options.allowInsertColumn == true) {
                //            items.push({
                //                title: T('Insert a new column before'),
                //                onclick: function () {
                //                    obj.insertColumn(1, parseInt(x), 1);
                //                }
                //            });
                //        }

                //        if (obj.options.allowInsertColumn == true) {
                //            items.push({
                //                title: T('Insert a new column after'),
                //                onclick: function () {
                //                    obj.insertColumn(1, parseInt(x), 0);
                //                }
                //            });
                //        }

                //        // Delete a column
                //        if (obj.options.allowDeleteColumn == true) {
                //            items.push({
                //                title: T('Delete selected columns'),
                //                onclick: function () {
                //                    obj.deleteColumn(obj.getSelectedColumns().length ? undefined : parseInt(x));
                //                }
                //            });
                //        }

                //        // Rename column
                //        //if (obj.options.allowRenameColumn == true) {
                //        //    items.push({
                //        //        title: T('Rename this column'),
                //        //        onclick: function () {
                //        //            obj.setHeader(x);
                //        //        }
                //        //    });
                //        //}

                //        // Sorting
                //        if (obj.options.columnSorting == true) {
                //            // Line
                //            items.push({ type: 'line' });

                //            items.push({
                //                title: T('Order ascending'),
                //                onclick: function () {
                //                    obj.orderBy(x, 0);
                //                }
                //            });
                //            items.push({
                //                title: T('Order descending'),
                //                onclick: function () {
                //                    obj.orderBy(x, 1);
                //                }
                //            });

                //            items.push({ type: 'line' });
                //        }
                //    }

                //    // Row only
                //    if (section == 'cell' || section == 'row') {
                //        // Insert new row
                //        if (obj.options.allowInsertRow == true) {
                //            items.push({
                //                title: T('Insert a new row before'),
                //                onclick: function () {
                //                    obj.insertRow(1, parseInt(y), 1);
                //                }
                //            });

                //            items.push({
                //                title: T('Insert a new row after'),
                //                onclick: function () {
                //                    obj.insertRow(1, parseInt(y));
                //                }
                //            });
                //        }

                //        if (obj.options.allowDeleteRow == true) {
                //            items.push({
                //                title: T('Delete selected rows'),
                //                onclick: function () {
                //                    obj.deleteRow(obj.getSelectedRows().length ? undefined : parseInt(y));
                //                }
                //            });
                //        }

                //        items.push({ type: 'line' });
                //    }

                //    // Click in the cell
                //    if (section == 'cell') {
                //        if (obj.options.allowComments == true) {
                //            var title = obj.records[a2][a1].element.getAttribute('title') || '';

                //            items.push({
                //                title: title ? T('Edit comments') : T('Add comments'),
                //                icon: 'notes',
                //                onclick: function () {
                //                    var cell = Helpers.getColumnNameFromCoords(a1, a2);
                //                    var comment = prompt(T('Comments'), title);
                //                    if (comment) {
                //                        obj.setComments(cell, comment);
                //                    }
                //                }
                //            });

                //            if (title) {
                //                items.push({
                //                    title: T('Clear comments'),
                //                    onclick: function () {
                //                        var cell = Helpers.getColumnNameFromCoords(a1, a2);
                //                        obj.setComments(cell, '');
                //                    }
                //                });
                //            }
                //        }

                //        // Line
                //        items.push({ type: 'line' });
                //    }

                //    // Save
                //    //if (o.allowExport) {
                //    //    items.push({
                //    //        title: T('Save as'),
                //    //        icon: 'save',
                //    //        shortcut: 'Ctrl + S',
                //    //        onclick: function () {
                //    //            obj.download();
                //    //        }
                //    //    });
                //    //}

                //    // About
                //    //if (o.about) {
                //    //    items.push({
                //    //        title: T('About'),
                //    //        icon: 'info',
                //    //        onclick: function () {
                //    //            if (o.about === true) {
                //    //                alert(Version().print());
                //    //            } else {
                //    //                alert(o.about);
                //    //            }
                //    //        }
                //    //    });
                //    //}

                //    return items;
                //}

            });
            //   MyTable.loadData(Period)
            //google.load("visualization", "1", { packages: ["corechart", "charteditor"] });

            //var derivers = $.pivotUtilities.derivers;

            //var renderers = $.extend(
            //    $.pivotUtilities.renderers,
            // //   $.pivotUtilities.plotly_renderers,
            //    $.pivotUtilities.gchart_renderers,
            //    $.pivotUtilities.d3_renderers,
            //    $.pivotUtilities.export_renderers
            //);

            //$("#PivotTable").pivotUI(JSON.parse(Period),{
            //    renderers: renderers,

            //});
            var pivot = new WebDataRocks({
                container: "#PivotTable",
                toolbar: true,
                report: {
                    dataSource: {
                        data: JSON.parse(Period)
                    }
                },
                reportcomplete: function () {
                    pivot.off("reportcomplete");
                    pivotTableReportComplete = true;
                    createGoogleChart();
                }
            });
            var pivotTableReportComplete = false;
            var googleChartsLoaded = false;

            google.charts.load('current', {
                'packages': ['corechart']
            });
            google.charts.setOnLoadCallback(onGoogleChartsLoaded);
            var type = "bar";
            function onGoogleChartsLoaded() {
                googleChartsLoaded = true;
                if (pivotTableReportComplete) {
                    createGoogleChart(type);
                }
            }

            function createGoogleChart(type) {
                if (googleChartsLoaded) {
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

                var chart = new google.visualization.BarChart(document.getElementById('PivotChart'));
                chart.draw(data, options);
            }
        }
        else {
            MyTable = jexcel(document.getElementById('ReportTemplate'), {
                // tabs: true,
                minDimensions: [10, 20],
                colWidths: [150, 150, 150, 150, 150, 150, 150, 150, 150, 150],

                //   data: Period,
                //     worksheetName: 'Employees',
                columnDrag: true,
                columnSorting: false,

                tableOverflow: true,
                tableWidth: '1000px',
                // freezeColumns: 1,
                //  allowComments: true,

                //  toolbar: true,
                filters: false,
                //contextMenu: function (obj, x, y, e, items, section) {
                //    var items = [];
                //    var o = obj.parent.config;

                //    // Click in the tabs
                //    if (section == 'tabs') {
                //        if (o.allowRenameWorksheet == true) {
                //            items.push({
                //                title: T('Rename this worksheet'),
                //                onclick: function () {
                //                    var newName = prompt(T('Rename this worksheet'), e.target.innerText);
                //                    if (newName) {
                //                        obj.parent.renameWorksheet(a1, newName);
                //                    }
                //                }
                //            });
                //        }

                //        if (o.allowDeleteWorksheet == true) {
                //            items.push({
                //                title: T('Delete this worksheet'),
                //                onclick: function () {
                //                    if (confirm(T('Are you sure?'), e.target.innerText)) {
                //                        obj.parent.deleteWorksheet(a1);
                //                    }
                //                }
                //            });
                //        }

                //        items.push({ type: 'line' });
                //    }

                //    // Nested header only
                //    if (section == 'nested') {
                //        // Rename nested headers
                //        items.push({
                //            title: T('Rename this cell'),
                //            onclick: function () {
                //                // Get the new title
                //                var text = prompt(T('Rename this cell'), e.target.innerText);
                //                // Update the nested cell title
                //                obj.setNestedCell(a1, a2, { title: text });
                //            }
                //        });

                //        items.push({ type: 'line' });
                //    }

                //    // Sections that affect the selection
                //    if (section == 'header' || section == 'row' || section == 'cell' || section == 'nested') {
                //        // Cut
                //        items.push({
                //            title: T('Cut'),
                //            icon: 'content_cut',
                //            shortcut: 'Ctrl + X',
                //            onclick: function () {
                //                obj.cut();
                //            }
                //        });

                //        // Copy
                //        items.push({
                //            title: T('Copy'),
                //            icon: 'content_copy',
                //            shortcut: 'Ctrl + C',
                //            onclick: function () {
                //                obj.copy();
                //            }
                //        });

                //        // Paste
                //        if (navigator && navigator.clipboard && navigator.clipboard.readText) {
                //            items.push({
                //                title: T('Paste'),
                //                icon: 'content_paste',
                //                shortcut: 'Ctrl + V',
                //                onclick: function () {
                //                    if (obj.selectedCell) {
                //                        navigator.clipboard.readText().then(function (text) {
                //                            if (text) {
                //                                obj.paste(obj.selectedCell[0], obj.selectedCell[1], text);
                //                            }
                //                        });
                //                    }
                //                }
                //            });
                //        }

                //        items.push({ type: 'line' });
                //    }

                //    // Clicking in the headers
                //    if (section == 'header') {
                //        // Insert a new column
                //        if (obj.options.allowInsertColumn == true) {
                //            items.push({
                //                title: T('Insert a new column before'),
                //                onclick: function () {
                //                    obj.insertColumn(1, parseInt(x), 1);
                //                }
                //            });
                //        }

                //        if (obj.options.allowInsertColumn == true) {
                //            items.push({
                //                title: T('Insert a new column after'),
                //                onclick: function () {
                //                    obj.insertColumn(1, parseInt(x), 0);
                //                }
                //            });
                //        }

                //        // Delete a column
                //        if (obj.options.allowDeleteColumn == true) {
                //            items.push({
                //                title: T('Delete selected columns'),
                //                onclick: function () {
                //                    obj.deleteColumn(obj.getSelectedColumns().length ? undefined : parseInt(x));
                //                }
                //            });
                //        }

                //        // Rename column
                //        //if (obj.options.allowRenameColumn == true) {
                //        //    items.push({
                //        //        title: T('Rename this column'),
                //        //        onclick: function () {
                //        //            obj.setHeader(x);
                //        //        }
                //        //    });
                //        //}

                //        // Sorting
                //        if (obj.options.columnSorting == true) {
                //            // Line
                //            items.push({ type: 'line' });

                //            items.push({
                //                title: T('Order ascending'),
                //                onclick: function () {
                //                    obj.orderBy(x, 0);
                //                }
                //            });
                //            items.push({
                //                title: T('Order descending'),
                //                onclick: function () {
                //                    obj.orderBy(x, 1);
                //                }
                //            });

                //            items.push({ type: 'line' });
                //        }
                //    }

                //    // Row only
                //    if (section == 'cell' || section == 'row') {
                //        // Insert new row
                //        if (obj.options.allowInsertRow == true) {
                //            items.push({
                //                title: T('Insert a new row before'),
                //                onclick: function () {
                //                    obj.insertRow(1, parseInt(y), 1);
                //                }
                //            });

                //            items.push({
                //                title: T('Insert a new row after'),
                //                onclick: function () {
                //                    obj.insertRow(1, parseInt(y));
                //                }
                //            });
                //        }

                //        if (obj.options.allowDeleteRow == true) {
                //            items.push({
                //                title: T('Delete selected rows'),
                //                onclick: function () {
                //                    obj.deleteRow(obj.getSelectedRows().length ? undefined : parseInt(y));
                //                }
                //            });
                //        }

                //        items.push({ type: 'line' });
                //    }

                //    // Click in the cell
                //    if (section == 'cell') {
                //        if (obj.options.allowComments == true) {
                //            var title = obj.records[a2][a1].element.getAttribute('title') || '';

                //            items.push({
                //                title: title ? T('Edit comments') : T('Add comments'),
                //                icon: 'notes',
                //                onclick: function () {
                //                    var cell = Helpers.getColumnNameFromCoords(a1, a2);
                //                    var comment = prompt(T('Comments'), title);
                //                    if (comment) {
                //                        obj.setComments(cell, comment);
                //                    }
                //                }
                //            });

                //            if (title) {
                //                items.push({
                //                    title: T('Clear comments'),
                //                    onclick: function () {
                //                        var cell = Helpers.getColumnNameFromCoords(a1, a2);
                //                        obj.setComments(cell, '');
                //                    }
                //                });
                //            }
                //        }

                //        // Line
                //        items.push({ type: 'line' });
                //    }

                //    // Save
                //    //if (o.allowExport) {
                //    //    items.push({
                //    //        title: T('Save as'),
                //    //        icon: 'save',
                //    //        shortcut: 'Ctrl + S',
                //    //        onclick: function () {
                //    //            obj.download();
                //    //        }
                //    //    });
                //    //}

                //    // About
                //    //if (o.about) {
                //    //    items.push({
                //    //        title: T('About'),
                //    //        icon: 'info',
                //    //        onclick: function () {
                //    //            if (o.about === true) {
                //    //                alert(Version().print());
                //    //            } else {
                //    //                alert(o.about);
                //    //            }
                //    //        }
                //    //    });
                //    //}

                //    return items;
                //}

            });

        }
        //document.getElementById('download').onclick = function () {
        //    jexcel.render(document.getElementById('ReportTemplate'), {
        //        filename: $("#AnalyticsTwelve_Title").val()+'.xlsx',
        //    });
        //}
        var download = function () {
            // Render to XLSX

        }
        //$('#analyticReportId').on('change', function (e) {
        //    debugger;
        //abp.ui.setBusy();

        //$.ajax({
        //    type: "POST",
        //    url: abp.appPath + 'App/AnalyticsTwelves/GetReportTemplate',
        //    dataType: "html",
        //    data: { id: this.value },
        //    async: true,
        //    success: function (data) {
        //        debugger
        //        abp.ui.clearBusy();

        //        $("#ReportTemplate").html("");
        //        $("#ReportTemplate").html(data);
        //        jexcel(document.getElementById('myTable'));


        //        debugger;
        //        var table = $('#myTable').DataTable(
        //            {
        //                "order": [[0, 'desc']],
        //                "orderCellsTop": true,
        //                "responsive": true,
        //                "bPaginate": false,
        //                "bLengthChange": false,
        //                "bFilter": false,
        //                "bInfo": false,

        //                "columnDefs": [
        //                    {
        //                        targets: [13], data: function (row, type, val, meta) {
        //                              debugger;
        //                            return parseInt(row[1], 10) + parseInt(row[2], 10) + parseInt(row[3], 10) + parseInt(row[4], 10) + parseInt(row[5], 10) + parseInt(row[6], 10) + parseInt(row[7], 10) + parseInt(row[8], 10) + parseInt(row[9], 10) + parseInt(row[10], 10) + parseInt(row[11], 10) + parseInt(row[12], 10);
        //                        }
        //                    }
        //                ],
        //                "drawCallback": function (settings) {
        //                    var api = this.api();
        //                    debugger
        //                    //Sum columns
        //                    j = 1;//Not sum for first,second ...
        //                    nb_cols = api.columns().nodes().length;
        //                    while (j < nb_cols) {
        //                        colTotal = api.column(j, { page: 'current' }).data().sum();
        //                        $(api.column(j).footer()).text(Math.round(colTotal * 100) / 100);
        //                     //   $('#myTable thead tr:eq(1) th:eq(' + j + ')').text(Math.round(colTotal * 100) / 100);
        //                        j++;
        //                    }

        //                }
        //            });
        //        $("td").keypress(function (e) {
        //            // alert('CLK')

        //            if (isNaN(String.fromCharCode(e.which))) e.preventDefault();
        //        });
        //        $('td').change(function () {
        //            //  table.draw(true);
        //            table.rows().invalidate().draw(false);
        //            //  table.ajax.reload();
        //            //if (contents != $(this).html()) {
        //            //    alert('Handler for .change() called.');
        //            //    contents = $(this).html();
        //            //}
        //        });
        //        $('td').blur(function () {
        //            debugger;
        //          //  table.draw(true);
        //            table.rows().invalidate().draw(false);
        //          //  table.ajax.reload();
        //            //if (contents != $(this).html()) {
        //            //    alert('Handler for .change() called.');
        //            //    contents = $(this).html();
        //            //}
        //        });

        //    },
        //    error: function (data) {
        //        console.log(data)
        //    },
        //});

        //});


        $(document).on('click', "#showBtn", function (e) {
            debugger;
            abp.ui.setBusy();

            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/AnalyticsTwelves/GetReportTemplate',
                dataType: "html",
                data: { Id: $("#id").val() },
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

        });


        function save(successCallback) {
            if (!_$analyticsTwelveInformationForm.valid()) {
                return;
            }
            if ($('#AnalyticsTwelve_UserId').prop('required') && $('#AnalyticsTwelve_UserId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('User')));
                return;
            }
            if ($('#AnalyticsTwelve_OrganizationUnitId').prop('required') && $('#AnalyticsTwelve_OrganizationUnitId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('OrganizationUnit')));
                return;
            }
            if ($('#AnalyticsTwelve_HSESiteId').prop('required') && $('#AnalyticsTwelve_HSESiteId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('HSESite')));
                return;
            }
            if ($('#AnalyticsTwelve_AnalyticReportId').prop('required') && $('#AnalyticsTwelve_AnalyticReportId').val() == '') {
                abp.message.error(app.localize('{0}IsRequired', app.localize('AnalyticReport')));
                return;
            }
            debugger;
            var fileUpload = JSON.stringify(MyTable.getData(false));
            //  var fileUpload = jexcel.render(document.getElementById('ReportTemplate'));
            //var files = fileUpload.files;
            //fdata.append(files[0].name, files[0]);

            $("#Period").val(fileUpload);
            var analyticsTwelve = _$analyticsTwelveInformationForm.serializeFormToObject();

            abp.ui.setBusy();
            _analyticsTwelvesService.createOrEdit(
                analyticsTwelve
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                abp.event.trigger('app.createOrEditAnalyticsTwelveModalSaved');

                if (typeof (successCallback) === 'function') {
                    successCallback();
                }
            }).always(function () {
                abp.ui.clearBusy();
            });
        };


        //$("#AnalyticsTwelveInformationsForm").submit(function (e) {
        //    e.preventDefault();
        //    e.stopImmediatePropagation();
        //    debugger;
        //    if (!_$analyticsTwelveInformationForm.valid()) {
        //        return;
        //    }
        //    let Form = new FormData($('form[name=AnalyticsTwelveInformationsForm]')[0]);
        //    var fileUpload = JSON.stringify(MyTable.getData(false));
        //  //  var fileUpload = jexcel.render(document.getElementById('ReportTemplate'));
        //    //var files = fileUpload.files;
        //    //fdata.append(files[0].name, files[0]);

        //    Form.append("Period", fileUpload);




        //    $.ajax({
        //        method: 'POST',
        //        url: abp.appPath + "App/AnalyticsTwelves/AddFile",
        //        datatype: 'Json',
        //        data: Form,
        //        processData: false,
        //        contentType: false,
        //        success: function (response) {
        //            abp.notify.info(app.localize('SavedSuccessfully'));
        //            window.location = "/App/AnalyticsTwelves";
        //        }
        //    });


        //    return false;
        //});
        $(document).on('click', "#combochart", function (e) {
            google.charts.load('current', { packages: ['corechart', 'bar'] });
            google.charts.setOnLoadCallback(drawChart);
        });
        $(document).on('click', "#combochart", function (e) {
            google.charts.load('current', { packages: ['corechart', 'bar'] });
            google.charts.setOnLoadCallback(drawChart);
        });
        function clearForm() {
            _$analyticsTwelveInformationForm[0].reset();
        }

        $('#saveBtn').click(function () {
            save(function () {
                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/AnalyticsTwelves/GetReportTemplate',
                    dataType: "html",
                    data: { Id: $("#id").val() },
                    async: true,
                    success: function (data) {
                        debugger

                        $("#ChartTemplate").html("");
                        $("#ChartTemplate").html(data);


                    },
                    error: function (data) {
                        console.log(data)
                    },
                });
                //   window.location="/App/AnalyticsTwelves";
            });
        });

        $('#saveAndNewBtn').click(function () {
            save(function () {
                if (!$('input[name=id]').val()) {//if it is create page
                    clearForm();
                }
            });
        });
    });
})();

function drawChart() {
    var data = google.visualization.arrayToDataTable(MyTable.getData(false));

    var options = {
        //title: 'Category By Department',
        //vAxis: { title: 'No Of CAR by Category' },
        //hAxis: { title: 'Departments' },
        seriesType: 'bars',
        backgroundColor: {
            fill: '#f2f2f2'
        },
        //  title: 'YTD No Of Audit',
        //   vAxis: { title: 'No Of Audits' },
        //  hAxis: { title: 'Departments' },
        //   seriesType: 'bars',
        // chartArea: { left: 0, top: 0, width: "100%", height: "100%" }
        //'width': 650,
        //'height': 300,
        //chartArea: {
        //    left: 40,
        //    width: '60%'
        //},
        //legend: {
        //    position: 'top'
        //},
        //width: '100%'
        //  series: { 5: { type: 'line' } }
    };

    var chart = new google.visualization.ComboChart(document.getElementById('barChart'));

    chart.draw(data, options);




}

var SUMCOL = function (instance, columnId) {
    debugger;
    var total = 0;
    for (var j = 0; j < instance.options.data.length; j++) {
        if (Number(instance.records[j][columnId].innerHTML)) {
            total += Number(instance.records[j][columnId].innerHTML);
        }
    }
    return total;
}

var load = function (e) {
    // Parse XLSX file and create a new spreadsheet
    jexcel.destroy(document.getElementById('ReportTemplate'), true);
    jexcel.parser({
        file: e.target.files[0],
        onload: function (config) {
            jexcel(document.getElementById('ReportTemplate'), config);
        },
    });
}
var update = function () {
    table[0].setFooterValue(0, 0, 'Avarage');
    table[0].setFooterValue(1, 0, '=AVERAGE(B:B)');
    table[0].setFooterValue(2, 0, '=AVERAGE(C:C)');
}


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

function buttonHandler() {
    var current = document.getElementsByClassName("btn-active");
    current[0].className = current[0].className.replace(" btn-active", "");
    this.className += " btn-active";
}