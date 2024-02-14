(function () {
    $(function () {

        var _$trainingsTable = $('#TrainingsTable');
        var _trainingsService = abp.services.app.trainings;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Trainings.Create'),
            edit: abp.auth.hasPermission('Pages.Trainings.Edit'),
            'delete': abp.auth.hasPermission('Pages.Trainings.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Trainings/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Trainings/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTrainingModal'
        });

        var _createOrEditModal1 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TrainingRegisters/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TrainingRegisters/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditTrainingRegisterModal'
        });

        var _viewTrainingModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Trainings/ViewtrainingModal',
            modalClass: 'ViewTrainingModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var getMaxDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT23:59:59Z");
        }

        var dataTable = _$trainingsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _trainingsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#TrainingsTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [

                {
                    //width: 120,
                    targets: 6,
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
                            //    iconStyle: 'far fa-eye mr-2',
                            //    action: function (data) {
                            //        _viewTrainingModal.open({ id: data.record.training.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                iconStyle: 'far fa-edit mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.training.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteTraining(data.record.training);
                                }
                            },
                            {
                                text: app.localize('LogGroupTraining'),
                                iconStyle: 'fas fa-users-medical mr-2',

                                action: function (data) {
                                    _createOrEditModal1.open({ trainingId: data.record.training.id, title: data.record.training.title, IsParticipants: true });

                                }
                            },

                        ]
                    }
                },
                {
                    targets: 0,
                    data: "training.title",
                    name: "title",
                    render: function (data, type, row, meta) {
                        if (row.skillSetCount == 0) {
                            return row.training.title + '    <span style="font-size: 1em; color: rgb(241, 9, 9);" id="RS18">' +
                                '<i class="fas fa-flag"></i>' +
                                ' </span>'
                        }
                        else {
                            return '<span>' + row.training.title + '</span>';

                        }
                    }

                },
                {
                    targets: 1,
                    data: "training.description",
                    name: "description"
                },
                {
                    targets: 2,
                    data: "training.trainingProvider",
                    name: "trainingProvider"
                },
                {
                    targets: 3,
                    data: "training.expiryFrequency",
                    name: "expiryFrequency",
                    render: function (data, type, row, meta) {
                        // var $container = $("<span/>");
                        // var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.risk.approvalId;
                        var Category = {
                            1:
                            {
                                'title': 'Day',
                                'class': 'badge-warning'
                            },
                            2:
                            {
                                'title': 'Week',
                                'class': 'badge-success'
                            },
                            3:
                            {
                                'title': 'Month',
                                'class': 'badge-warning'
                            },
                            4:
                            {
                                'title': 'Year',
                                'class': 'badge-warning'
                            },


                        };
                        if (typeof Category[data] === 'undefined') {
                            return '<span>Does not expire</span>';
                        }
                        return '<span>' + row.training.expiryNo + ' ' + Category[data].title + '</span>';
                    }
                },
                {
                    targets: 4,
                    data: "designationCount",
                    name: "designationCount"
                },

                {
                    targets: 5,
                    data: "personnelCount",
                    name: "personnelCount"
                },

            ]
        });

        function getTrainings() {
            dataTable.ajax.reload();
        }

        function deleteTraining(training) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _trainingsService.delete({
                            id: training.id
                        }).done(function () {
                            getTrainings(true);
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

        $('#CreateNewTrainingButton').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _trainingsService
                .getTrainingsToExcel({
                    filter: $('#TrainingsTableFilter').val(),
                    titleFilter: $('#TitleFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTrainingModalSaved', function () {
            getTrainings();
        });

        $('#GetTrainingsButton').click(function (e) {
            e.preventDefault();
            getTrainings();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getTrainings();
            }
        });



    });

})();
