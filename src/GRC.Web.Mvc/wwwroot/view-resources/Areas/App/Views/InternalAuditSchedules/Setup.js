(function () {
    $(function () {

        var _$ltAuditCriteriasTable = $('#LTAuditCriteriasTable');
        var _ltAuditCriteriasService = abp.services.app.lTAuditCriterias;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Administration.LTAuditCriterias.Create'),
            edit: abp.auth.hasPermission('Pages.Administration.LTAuditCriterias.Edit'),
            'delete': abp.auth.hasPermission('Pages.Administration.LTAuditCriterias.Delete')
        };



        var _viewLTAuditCriteriaModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/LTAuditCriterias/ViewltAuditCriteriaModal',
            modalClass: 'ViewLTAuditCriteriaModal'
        });

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/LTAuditCriterias/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/LTAuditCriterias/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditLTAuditCriteriaModal'
        });

        $('#CreateNewLTAuditCriteriaButton').click(function () {
            _createOrEditModal.open();
        });

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$ltAuditCriteriasTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            responsive: true,
            fixedHeader: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _ltAuditCriteriasService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#LTAuditCriteriasTableFilter').val(),
                        auditCriteriaNameFilter: $('#AuditCriteriaNameFilterId').val(),
                        minLTAuditTypeIdFilter: $('#MinLTAuditTypeIdFilterId').val(),
                        maxLTAuditTypeIdFilter: $('#MaxLTAuditTypeIdFilterId').val(),
                        ltAuditTypeAuditTypeNameFilter: $('#LTAuditTypeAuditTypeNameFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    //  width: 120,
                    targets: 2,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            //{
                            //    text: app.localize('View'),
                            //    action: function (data) {
                            //        window.location = "/App/LTAuditCriterias/ViewLTAuditCriteria/" + data.record.ltAuditCriteria.id;
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.ltAuditCriteria.id });

                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteLTAuditCriteria(data.record.ltAuditCriteria);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "ltAuditCriteria.auditCriteriaName",
                    name: "auditCriteriaName"
                },


                {
                    targets: 1,
                    data: "ltAuditCriteria.ltAuditTypeId",
                    name: "ltAuditTypeId",
                    render: (data, type, row, meta) => {
                        var auditType = {
                            1:
                            {
                                'title': 'Internal Audit',
                                'class': 'badge-warning'
                            },
                            2:
                            {
                                'title': 'Operational Audit',
                                'class': 'badge-success'
                            },
                            3:
                            {
                                'title': 'Financial Audit',
                                'class': 'badge-secondary'
                            },
                            4:
                            {
                                'title': 'Supplier Audit',
                                'class': 'bg-danger-100'
                            },
                            5:
                            {
                                'title': 'Customer Audit',
                                'class': 'bg-danger-300'
                            },
                            6:
                            {
                                'title': 'External Audit',
                                'class': 'bg-danger-300 '
                            },

                        };
                        if (typeof auditType[data] === 'undefined') {
                            return data;
                        }
                        return '<span>' + auditType[data].title + '</span>';


                    }

                },

            ]
        });

        function getLTAuditCriterias() {
            dataTable.ajax.reload();
        }

        function deleteLTAuditCriteria(ltAuditCriteria) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _ltAuditCriteriasService.delete({
                            id: ltAuditCriteria.id
                        }).done(function () {
                            getLTAuditCriterias(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

        $('#ShowAdvancedFiltersSpan').click(function () {
            $('#ShowAdvancedFiltersSpan').hide();
            $('#HideAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideDown();
        });

        $('#HideAdvancedFiltersSpan').click(function () {
            $('#HideAdvancedFiltersSpan').hide();
            $('#ShowAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideUp();
        });



        $('#ExportToExcelButton').click(function () {
            _ltAuditCriteriasService
                .getLTAuditCriteriasToExcel({
                    filter: $('#LTAuditCriteriasTableFilter').val(),
                    auditCriteriaNameFilter: $('#AuditCriteriaNameFilterId').val(),
                    minLTAuditTypeIdFilter: $('#MinLTAuditTypeIdFilterId').val(),
                    maxLTAuditTypeIdFilter: $('#MaxLTAuditTypeIdFilterId').val(),
                    ltAuditTypeAuditTypeNameFilter: $('#LTAuditTypeAuditTypeNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditLTAuditCriteriaModalSaved', function () {
            getLTAuditCriterias();
        });

        $('#GetLTAuditCriteriasButton').click(function (e) {
            e.preventDefault();
            getLTAuditCriterias();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getLTAuditCriterias();
            }
        });



        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////





        var _$checklistDetailsTable = $('#ChecklistDetailsTable');
        var _checklistDetailsService = abp.services.app.checklistDetails;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ChecklistDetails.Create'),
            edit: abp.auth.hasPermission('Pages.ChecklistDetails.Edit'),
            'delete': abp.auth.hasPermission('Pages.ChecklistDetails.Delete')
        };



        var _viewChecklistDetailModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ChecklistDetails/ViewchecklistDetailModal',
            modalClass: 'ViewChecklistDetailModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable1 = _$checklistDetailsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            ajax: function (data, callback, settings) {

                var filter = $('#TblBranchContactsSearchForm').serializeFormToObject(true);
                filter.maxResultCount = data.length;
                filter.skipCount = data.start;
                abp.ui.setBusy(_$checklistDetailsTable);
                _checklistDetailsService.getAll(filter).done(function (result) {
                    callback({
                        recordsTotal: result.totalCount,
                        recordsFiltered: result.totalCount,
                        data: result.items
                    });
                }).always(function () {
                    abp.ui.clearBusy(_$checklistDetailsTable);
                });

            },

            //listAction: {
            //    ajaxFunction: _checklistDetailsService.getAll,
            //    inputFilter: function () {
            //        return {
            //            filter: $('#ChecklistDetailsTableFilter').val(),
            //            checklistNameFilter: $('#ChecklistNameFilterId').val(),
            //            descriptionFilter: $('#DescriptionFilterId').val()
            //        };
            //    }
            //},
            responsive: true,
            fixedHeader: true,
            dom:
                /*	--- Layout Structure 
                    --- Options
                    l	-	length changing input control
                    f	-	filtering input
                    t	-	The table!
                    i	-	Table information summary
                    p	-	pagination control
                    r	-	processing display element
                    B	-	buttons
                    R	-	ColReorder
                    S	-	Select

                    --- Markup
                    < and >				- div element
                    <"class" and >		- div with a class
                    <"#id" and >		- div with an ID
                    <"#id.class" and >	- div with an ID and a class

                    --- Further reading
                    https://datatables.net/reference/option/dom
                    --------------------------------------
                 */
                "<'row mb-3'<'col-sm-12 col-md-6 d-flex align-items-center justify-content-start'f><'col-sm-12 col-md-6 d-flex align-items-center justify-content-end'B>>" +
                "<'row'<'col-sm-12'tr>>" +
                "<'row'<'col-sm-12 col-md-5'i><'col-sm-12 col-md-7'p>>",
            buttons: [
                //{
                //    text: 'Create New Checklist',
                //    titleAttr: 'Create New Checklist',
                //    className: 'btn btn-success btn-sm mr-1 create'
                //},
                {
                    extend: 'colvis',
                    /*text: 'Column Visibility',*/
                    text: abp.localization.localize('ColumnVisibility', 'GRC'),
                    titleAttr: 'Col visibility',
                    className: 'btn-outline-default'
                },
                {
                    extend: 'pdfHtml5',
                    /*  text: 'PDF',*/
                    text: abp.localization.localize('PDF', 'GRC'),
                    titleAttr: 'Generate PDF',
                    className: 'btn-outline-danger btn-sm mr-1'
                },
                {
                    extend: 'excelHtml5',
                    /* text: 'Excel',*/
                    text: abp.localization.localize('Excel', 'GRC'),
                    titleAttr: 'Generate Excel',
                    className: 'btn-outline-success btn-sm mr-1'
                },
                //{
                //    extend: 'csvHtml5',
                //    text: 'CSV',
                //    titleAttr: 'Generate CSV',
                //    className: 'btn-outline-primary btn-sm mr-1'
                //},
                //{
                //    extend: 'copyHtml5',
                //    text: 'Copy',
                //    titleAttr: 'Copy to clipboard',
                //    className: 'btn-outline-primary btn-sm mr-1'
                //},
                {
                    extend: 'print',
                    /* text: 'Print',*/
                    text: abp.localization.localize('Print', 'GRC'),
                    titleAttr: 'Print Table',
                    className: 'btn-outline-primary btn-sm'
                }

            ],
            columnDefs: [
                //{
                //    targets: 0,
                //    title: 'Actions',
                //    orderable: false,
                //    render: function (data, type, full, meta) {

                //        return `
                //            <a href='javascript:void(0);' class='btn btn-sm  btn-icon btn-inline-block mr-1 deletedata' title='Delete Record' data-id="${full.checklistDetail.id}">
                //                 <i class=\"fal fa-trash\"></i>
                //             </a>
                //            <a  class='btn btn-sm  btn-icon btn-inline-block mr-1 editdata' href='/App/ChecklistDetails/CreateOrEdit/${full.checklistDetail.id}' title='Edit'>
                //                 <i class=\"fal fa-edit\"></i>
                //            </a>

                //        <a class='btn btn-sm  btn-icon btn-inline-block mr-1  viewMinutes' href='javascript:void(0);' data-id="${full.checklistDetail.id}" title='View Checklist '><i class=\"fal fa-eye\"></i></a>

                //        `;

                //    }
                //},

                {
                    //  width: 120,
                    targets: 2,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('CreateChecklist'),
                                visible: function (data) {
                                    return !data.record.checklistDetail.hasChecklistMasters && data.record.checklistDetail.jsonData == null && _permissions.create;
                                },
                                action: function (data) {
                                    window.location = "/App/ChecklistDetails/CreateOrEdit/" + data.record.checklistDetail.id;
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function (data) {
                                    var hasJsonData = data.record.checklistDetail.jsonData != null && data.record.checklistDetail.jsonData !== '';
                                    return (hasJsonData || (data.record.checklistDetail.hasChecklistMasters &&
                                        !data.record.checklistDetail.isAttachedToAuditPlan)) &&
                                        _permissions.edit;
                                },
                                action: function (data) {
                                    window.location = "/App/ChecklistDetails/CreateOrEdit/" + data.record.checklistDetail.id;
                                }
                            },
                            {
                                text: app.localize('Clone'),
                                visible: function (data) {
                                    // Clone is available for all checklists that have content (masters or JSON)
                                    var hasContent = data.record.checklistDetail.hasChecklistMasters ||
                                                     (data.record.checklistDetail.jsonData != null && data.record.checklistDetail.jsonData !== '');
                                    return hasContent && _permissions.create;
                                },
                                action: function (data) {
                                    cloneChecklistDetail(data.record.checklistDetail.id);
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteChecklistDetail(data.record.checklistDetail.id);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "checklistDetail.checklistName",
                    name: "checklistName"
                },
                {
                    targets: 1,
                    data: "checklistDetail.description",
                    name: "description"
                }
            ]
        });

        function getChecklistDetails() {
            dataTable1.ajax.reload();
        }

        //$('#ImportUsersFromExcelButton').fileupload({
        //    url: abp.appPath + 'App/ChecklistDetails/UploadExcelFile',
        //    dataType: 'json',
        //    maxFileSize: 1048576 * 100,
        //    dropZone: $('#ChecklistDetailsTable'),
        //    done: function (e, response) {
        //        var jsonResult = response.result;
        //        if (jsonResult.success) {
        //            abp.notify.info(app.localize('ImportUsersProcessStart'));
        //        } else {
        //            abp.notify.warn(app.localize('ImportUsersUploadFailed'));
        //        }
        //    }
        //}).prop('disabled', !$.support.fileInput)
        //    .parent().addClass($.support.fileInput ? undefined : 'disabled');


        $('#btnupload').on('click', function () {
            abp.ui.setBusy();

            var fileExtension = ['xls', 'xlsx'];
            var filename = $('#fileupload').val();
            if (filename.length == 0) {
                alert("Please select a file.");
                return false;
            }
            else {
                var extension = filename.replace(/^.*\./, '');
                if ($.inArray(extension, fileExtension) == -1) {
                    alert("Please select only excel files.");
                    return false;
                }
            }
            var fdata = new FormData();
            var fileUpload = $("#fileupload").get(0);
            var files = fileUpload.files;
            fdata.append(files[0].name, files[0]);
            $.ajax({
                type: "POST",
                dataType: 'json',
                url: abp.appPath + 'App/ChecklistDetails/UploadExcelFile',
                //beforeSend: function (xhr) {
                //    xhr.setRequestHeader("XSRF-TOKEN",
                //        $('input:hidden[name="__RequestVerificationToken"]').val());
                //},
                data: fdata,
                contentType: false,
                processData: false,
                success: function (response) {
                    abp.ui.clearBusy();

                    if (response)
                        window.location = "/App/ChecklistDetails/CreateOrEdit/";
                    else {
                        alert('Some error occured while uploading');

                    }
                },
                error: function (e) {
                    abp.ui.clearBusy();

                    $('#divPrint').html(e.responseText);
                }
            });
        })



        $(document).on('click', '.create', function (e) {
            e.preventDefault()

            window.location = "/App/ChecklistDetails/CreateOrEdit/"
        });
        $(document).on('click', '.deletedata', function (e) {
            debugger;
            e.preventDefault();
            e.stopImmediatePropagation();
            var button = $(this);
            var id = button.attr("data-id");
            deleteChecklistDetail(id)
        });

        function deleteChecklistDetail(checklistDetail) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _checklistDetailsService.delete({
                            id: checklistDetail
                        }).done(function () {
                            getChecklistDetails(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }

        function cloneChecklistDetail(checklistDetailId) {
            abp.message.confirm(
                app.localize('CloneChecklistConfirmMessage') || 'This will create a copy of the checklist with all its clauses and questions. Do you want to proceed?',
                app.localize('CloneChecklist') || 'Clone Checklist',
                function (isConfirmed) {
                    if (isConfirmed) {
                        abp.ui.setBusy();
                        _checklistDetailsService.cloneChecklistDetail({
                            id: checklistDetailId
                        }).done(function (newId) {
                            abp.notify.success(app.localize('ChecklistClonedSuccessfully') || 'Checklist cloned successfully.');
                            // Navigate to the cloned checklist for editing
                            window.location = "/App/ChecklistDetails/CreateOrEdit/" + newId;
                        }).always(function () {
                            abp.ui.clearBusy();
                        });
                    }
                }
            );
        }

        $('#CreateNewChecklistButton').click(function () {
            // Navigate to checklist creation page instead of modal
            window.location = "/App/ChecklistDetails/CreateOrEdit/";
        });

        $('#ShowAdvancedFiltersSpan').click(function () {
            $('#ShowAdvancedFiltersSpan').hide();
            $('#HideAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideDown();
        });

        $('#HideAdvancedFiltersSpan').click(function () {
            $('#HideAdvancedFiltersSpan').hide();
            $('#ShowAdvancedFiltersSpan').show();
            $('#AdvacedAuditFiltersArea').slideUp();
        });



        $('#ExportToExcelButton').click(function () {
            _checklistDetailsService
                .getChecklistDetailsToExcel({
                    filter: $('#ChecklistDetailsTableFilter').val(),
                    checklistNameFilter: $('#ChecklistNameFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditChecklistDetailModalSaved', function () {
            getChecklistDetails();
        });

        $('#GetChecklistDetailsButton').click(function (e) {
            e.preventDefault();
            getChecklistDetails();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getChecklistDetails();
            }
        });


    });
})();