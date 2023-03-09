var MyTable;
var id = $("#Did").val();
var type = $("#Type1").val();
var Period = $("#Period1").val();
var pivot;
(function ($) {
    app.modals.CreateOrEditAnalyticsModal = function () {

      var _analyticsTwelvesService = abp.services.app.analyticsTwelves;

        var _$analyticsTwelveInformationForm = null;

        this.init = function (modalManager) {
            _modalManager = modalManager;

          

            var modal = _modalManager.getModal();
            var modalId = _modalManager.getModalId();
             _$analyticsTwelveInformationForm = _modalManager.getModal().find('form[name=AnalyticsTwelveInformationsForm]');
            _$analyticsTwelveInformationForm.validate();

            
            _args = _modalManager.getArgs();
 $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            viewMode: 'months',
            format: 'MM/YYYY',
            //    viewMode: 'months',
            minDate: new Date(),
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
            dropdownParent: $('#'+modalId)

        });
           
        };
if (id == "") {
            MyTable = jexcel(document.getElementById('ReportTemplate'), {
                // tabs: true,
                minDimensions: [10, 10],
                colWidths: [150, 150, 150, 150, 150, 150, 150, 150, 150, 150],
                //     worksheetName: 'Employees',
                columnDrag: true,
                tableOverflow: true,
                tableWidth: '1570px',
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


                columnDrag: true,
                columnSorting: false,

                tableOverflow: true,
                tableWidth: '1570px',

                filters: false,

            });


            //$.ajax({
            //    type: "POST",
            //    url: abp.appPath + 'App/AnalyticsTwelves/GetReportTemplate',
            //    dataType: "html",
            //    data: { Id: $("#id").val() },
            //    async: false,
            //    success: function (data) {
            //        debugger;
            //        abp.ui.clearBusy();

            //        $("#ChartTemplate").html("");
            //        $("#ChartTemplate").html(data);


            //    },
            //    error: function (data) {
            //        console.log(data)
            //    },
            //});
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
            var fileUpload = MyTable.getJson(false);
            //  var fileUpload = jexcel.render(document.getElementById('ReportTemplate'));
            //var files = fileUpload.files;
            //fdata.append(files[0].name, files[0]);

            $("#Period1").val(fileUpload);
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
        this.save = function () {
           save(function (result) {
                debugger;
                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/AnalyticsTwelves/GetReportTemplate',
                    dataType: "html",
                    data: { Id: result },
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
    };
};
})(jQuery);