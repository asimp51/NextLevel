ï»¿(function ($) {
    app.modals.CreateOrEditTrainingModal = function () {

        var _trainingsService = abp.services.app.trainings;

        var _modalManager;
                 var _$trainingsTable = $('#TrainingsTable');
                var _$userTable = $('#UserTable');


        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
            var _createOrEditModal2 = new app.ModalManager({
                viewUrl: abp.appPath + 'App/TrainingRequireds/CreateOrEditModal',
                scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TrainingRequireds/_CreateOrEditModal.js',
                modalClass: 'CreateOrEditTrainingRequiredModal'
            });

            var _createOrEditModal1 = new app.ModalManager({
                viewUrl: abp.appPath + 'App/SkillSetResults/CreateOrEditModal',
                scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SkillSetResults/_CreateOrEditModal.js',
                modalClass: 'CreateOrEditSkillSetResultModal'
            });

            var _createOrEditModal = new app.ModalManager({
                viewUrl: abp.appPath + 'App/TrainingRegisters/CreateOrEditModal',
                scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TrainingRegisters/_CreateOrEditModal.js',
                modalClass: 'CreateOrEditTrainingRegisterModal'
            });

         
            var dataTable = _$trainingsTable.DataTable({
                paging: true,
                serverSide: true,
                processing: true,
                bFilter: false,

                listAction: {
                    ajaxFunction: _trainingsService.getAllDepartmentTraining,
                    inputFilter: function () {
                        return {
                            filter: $('#SkillSetsTableFilter').val(),
                            titleFilter: $('#TitleFilterId').val(),
                            minTargetFilter: $('#MinTargetFilterId').val(),
                            maxTargetFilter: $('#MaxTargetFilterId').val(),
                            minTrainToFilter: $('#MinTrainToFilterId').val(),
                            maxTrainToFilter: $('#MaxTrainToFilterId').val(),
                            userId: $('#departmentId').val()

                        };
                    }
                },
                columnDefs: [

                    {
                        //width: 120,
                        targets: 5,
                        data: null,
                        orderable: false,
                        autoWidth: false,
                        defaultContent: '',
                        rowAction: {
                            cssClass: '',
                            text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                            items: [
                            
                                {
                                    text: app.localize('LogNewTraining'),
                                    iconStyle: 'far fa-edit mr-2',
                                    //visible: function () {
                                    //    return _permissions.edit;
                                    //},
                                    action: function (data) {
                                        if (data.record.userTrainingCount == 0)
                                            _createOrEditModal.open({ id: data.record.training.registerId, trainingId: data.record.training.id, userId: data.record.training.userId, parentId: null, title: data.record.training.title ,IsParticipants :false});
                                        else {
                                            _createOrEditModal.open({ id: 0, trainingId: data.record.training.id, userId: data.record.training.userId, parentId: data.record.training.registerId, title: data.record.training.title, IsParticipants: false });
                                        }
                                    }
                                },
                                {
                                    text: app.localize('EditExistingTraining'),
                                    iconStyle: 'far fa-edit mr-2',
                                    visible: function (data) {
                                        if (data.record.userTrainingCount > 0) {
                                            return true;

                                        }
                                        else {
                                            return false;

                                        }
                                    },
                                    action: function (data) {
                                        _createOrEditModal.open({ id: data.record.training.registerId, trainingId: data.record.training.id, userId: data.record.training.userId });

                                    }
                                },
                                {
                                    text: app.localize('AddBooking'),
                                    iconStyle: 'far fa-trash-alt mr-2',
                                    visible: function () {
                                        return false;
                                    },
                                    action: function (data) {
                                       // deleteSkillSet(data.record.skillSet);
                                    }
                                }]
                        }
                    },
                    {
                        'targets': 0,
                        "class": 'details-control',
                        "orderable": false,
                        "data": null,
                        "defaultContent": ''

                    },
                    {
                        targets: 1,
                        data: "training.title",
                        name: "title",
                        render: function (userName, type, row, meta) {
                            if (row.training.isRequired == 1 && (row.training.registerId == 0 || row.training.registerId == null))
                            return row.training.title + '<span style="font-size: 1em; color: rgb(241, 9, 9);"><i class="fas fa-flag"></i> </span>';
                            else if (row.training.registerId != 0)
                                return row.training.title + '<span style="font-size: 1em; color: rgb(67,193,45);"><i class="fas fa-flag"></i> </span>';
                            else
                                return row.training.title
                            //return moment(creationTime).format('L LT');
                        }
                    },
                    {
                        targets: 2,
                        data: "training.expiry",
                        render: function (expiry) {
                            if (expiry)
                                return moment.utc(expiry).local().format('L LT');
                            else
                                return "";
                        }
                    },
                    {
                        targets: 3,
                        data: "training.notes",
                        name: "notes"
                    },
                    {
                        targets: 4,
                        data: "training.booking",
                        name: "booking",
                       
                    },

                ]
            });


        };
      

       
    };
})(jQuery);