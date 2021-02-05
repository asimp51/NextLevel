(function () {
    $(function () {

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

        var dataTable = _$checklistDetailsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _checklistDetailsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#ChecklistDetailsTableFilter').val(),
                        checklistNameFilter: $('#ChecklistNameFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    width: 120,
                    targets: 0,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: 'btn btn-brand dropdown-toggle',
                        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('View'),
                                action: function (data) {
                                    window.location = "/App/ChecklistDetails/ViewChecklistDetail/" + data.record.checklistDetail.id;
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    window.location = "/App/ChecklistDetails/CreateOrEdit/" + data.record.checklistDetail.id;
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteChecklistDetail(data.record.checklistDetail);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "checklistDetail.checklistName",
                    name: "checklistName"
                },
                {
                    targets: 2,
                    data: "checklistDetail.description",
                    name: "description"
                }
            ]
        });

        function getChecklistDetails() {
            dataTable.ajax.reload();
        }

        $('#btnupload').on('click', function () {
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
                    if (response)
                        window.location = "/App/ChecklistDetails/CreateOrEdit/";
                    else {
                        alert('Some error occured while uploading');

                    }
                },
                error: function (e) {
                    $('#divPrint').html(e.responseText);
                }
            });
        })


        function deleteChecklistDetail(checklistDetail) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _checklistDetailsService.delete({
                            id: checklistDetail.id
                        }).done(function () {
                            getChecklistDetails(true);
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