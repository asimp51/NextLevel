(function ($) {
    app.modals.CreateOrEditTrainingModal = function () {

        var _trainingsService = abp.services.app.trainings;

        var _modalManager;
                 var _$trainingsTable = $('#TrainingsTable');
                var _$skillSetTable = $('#SkillSetsTable');

        
        var _trainingsService = abp.services.app.trainings;
        var _skillSetsService = abp.services.app.skillSets;

		
		

        this.init = function (modalManager) {
            _modalManager = modalManager;

			var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });

            var _createOrEditModal1 = new app.ModalManager({
                viewUrl: abp.appPath + 'App/SkillSetResults/CreateOrEditModal',
                scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SkillSetResults/_CreateOrEditModal.js',
                modalClass: 'CreateOrEditSkillSetModal'
            });

            var _createOrEditModal = new app.ModalManager({
                viewUrl: abp.appPath + 'App/TrainingRegisters/CreateOrEditModal',
                scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/TrainingRegisters/_CreateOrEditModal.js',
                modalClass: 'CreateOrEditTrainingRegisterModal'
            });

            var collapsedGroups = {};

            var dataTable1 = _$skillSetTable.DataTable({
                paging: true,
                serverSide: true,
                processing: true,
                bFilter: false,

                listAction: {
                    ajaxFunction: _skillSetsService.getAllUserSkillSets,
                    inputFilter: function () {
                        return {
                            filter: $('#SkillSetsTableFilter').val(),
                            titleFilter: $('#TitleFilterId').val(),
                            minTargetFilter: $('#MinTargetFilterId').val(),
                            maxTargetFilter: $('#MaxTargetFilterId').val(),
                            minTrainToFilter: $('#MinTrainToFilterId').val(),
                            maxTrainToFilter: $('#MaxTrainToFilterId').val(),
                            userId: $('#userId').val()

                        };
                    },

                  
                },
                "fnCreatedRow": function (nRow, aData, iDataIndex) {
                    debugger
                    $(nRow).attr('id', "ss" + aData.skillSet.id);
                },
                rowGroup: {
                    // Uses the 'row group' plugin
                    dataSrc: "skillSet.categoryName",
                    startRender: function (rows, group) {
                        debugger;
                        var collapsed = !!collapsedGroups[group];
                        rows.nodes().each(function (r) {
                            r.style.display = collapsed ? 'none' : '';

                            //r.style.display = 'none';
                            //if (collapsed) {
                            //    r.style.display = '';
                            //}
                        });

                        // Add category name to the <tr>. NOTE: Hardcoded colspan
                        return $('<tr/>')
                            .append('<td colspan="5" style="font-weight:700;color:#000">' + (group == "" ? "No Category" : group) + ' (' + rows.count() + ')</td>')
                            .attr('data-name', group)
                            .toggleClass('collapsed', collapsed);
                    }
                },
                columnDefs: [

                    {
                        //width: 120,
                        targets: 4,
                        data: null,
                        orderable: false,
                        autoWidth: false,
                        defaultContent: '',
                //        render: function (data, type, full, meta) {
                //            return '\
                //	<div class="input-group-append">\
                //                           <ul class="dropdown-menu">\
                //                       <li display="'+ _permissions.edit + '"><a id="' + full.kpi.id + '" class="EditKPIButton"><i class="fas fa-edit pr-2"></i>' + app.localize('Edit') + '</a></li>\
                //                         <li display="'+ _permissions.delete + '"><a  class="deleteKPI" id=' + full.kpi.id + '><i class="fas fa-trash-alt pr-2"></i>' + app.localize('Delete') + '</a></li>\
                //                        </ul >\
                //                    <button class="btn1 btn-xs dropdown-toggle dropdown-toggle-split waves-effect waves-themed" data-toggle="dropdown" aria-haspopup="false" aria-expanded="false">\
                //                    <i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>\
                //                       </button></div >\
                //';
                //        },

                        rowAction: {
                            cssClass: '',
                            text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                            items: [
                                //{
                                //                          text: app.localize('View'),
                                //                          iconStyle: 'far fa-eye mr-2',
                                //                          action: function (data) {
                                //                              _viewSkillSetModal.open({ id: data.record.skillSet.id });
                                //                          }
                                //                  },
                                {
                                    text: app.localize('AddAssessment'),
                                    iconStyle: 'far fa-edit mr-2',
                                    //visible: function () {
                                    //    return _permissions.edit;
                                    //},
                                    action: function (data) {
                                        debugger
                                        if (data.record.skillSet.userSkillSetCount == 0)
                                            _createOrEditModal1.open({ id: data.record.skillSet.resultId, skillSetId: data.record.skillSet.id, userId: data.record.skillSet.userId, parentId: null });
                                        else {
                                            _createOrEditModal1.open({ id: data.record.skillSet.resultId, skillSetId: data.record.skillSet.id, userId: data.record.skillSet.userId, parentId: data.record.skillSet.resultId });
                                        }
                                    }
                                },
                                {
                                    text: app.localize('EditAssessment'),
                                    iconStyle: 'far fa-edit mr-2',
                                    visible: function (data) {
                                        debugger;
                                        if (data.record.skillSet.userSkillSetCount > 0) {
                                            return true;

                                        }
                                        else {
                                            return false;

                                        }
                                    },
                                    action: function (data) {
                                        _createOrEditModal1.open({ id: data.record.skillSet.id });
                                    }
                                },
                               ]
                        }
                    },
                    {
                        targets: 0,
                        data: "skillSet.title",
                        name: "title"
                    },
                    {
                        targets: 1,
                        data: "skillSet.categoryName",
                        name: "categoryName",
                        visible: false

                    },
                    {
                        targets: 2,
                        data: "skillSet.target",
                        name: "target",
                        render: (data, type, row, meta) => {
                            var Type = {
                                0:
                                {
                                    'title': '0',
                                    'class': 'label kt-badge kt-badge--1 kt-badge--inline'
                                },
                                1:
                                {
                                    'title': '1',
                                    'class': 'label kt-badge kt-badge--2 kt-badge--inline'
                                },
                                2:
                                {
                                    'title': '2',
                                    'class': 'label kt-badge kt-badge--3 kt-badge--inline'
                                },
                                3:
                                {
                                    'title': '3',
                                    'class': 'label kt-badge kt-badge--4 kt-badge--inline'
                                },
                                4:
                                {
                                    'title': '4',
                                    'class': 'label kt-badge kt-badge--5 kt-badge--inline'
                                },



                            };
                            if (typeof Type[data] === 'undefined') {
                                return '';
                            }
                            return '<span class="' + Type[data].class + '">' + Type[data].title + '</span>';


                        }

                    },
                    {
                        targets: 3,
                        data: "skillSet.managerAssessmentId",
                        name: "managerAssessmentId"
                    },
                    //{
                    //    targets: 2,
                    //    data: "skillSet.trainTo",
                    //    name: "trainTo",
                    //    render: (data, type, row, meta) => {
                    //        var Category = {
                    //            1:
                    //            {
                    //                'title': 'Company wide',
                    //                'class': 'badge-warning'
                    //            },
                    //            2:
                    //            {
                    //                'title': 'By Role',
                    //                'class': 'badge-success'
                    //            },
                    //            3:
                    //            {
                    //                'title': 'By Individual',
                    //                'class': 'badge-warning'
                    //            },
                    //            4:
                    //            {
                    //                'title': 'By Department',
                    //                'class': 'badge-warning'
                    //            }


                    //        };
                    //        if (typeof Category[data] === 'undefined') {
                    //            return data;
                    //        }
                    //        return '<span>' + Category[data].title + '</span>';
                    //    }
                    //},
                   
              

                ]
            });

            $('#SkillSetsTable tbody').on('click', 'tr.dtrg-start', function () {
                var name = $(this).data('name');
                collapsedGroups[name] = !collapsedGroups[name];
                dataTable1.draw(false);
            });

            $('#SkillSetsTable tbody').on('click', 'tr.group-start', function () {
                var name = $(this).data('name');
                collapsedGroups[name] = !collapsedGroups[name];
                dataTable1.draw(false);
            });

            $('#SkillSetsTable tbody').on('click', 'td.details-control', function () {
                var tr = $(this).closest('tr');
                var row = dataTable1.row(tr);

                if (row.child.isShown()) {
                    row.child.hide();
                    tr.removeClass('shown');
                }
                else {
                    if (dataTable.row('.shown').length) {
                        $('.details-control', dataTable1.row('.shown').node()).click();
                    }

                    row.child(format(row.data())).show();
                    tr.addClass('shown');

                }
            });

            var dataTable = _$trainingsTable.DataTable({
                paging: true,
                serverSide: true,
                processing: true,
                bFilter: false,

                listAction: {
                    ajaxFunction: _trainingsService.getAllUserTraining,
                    inputFilter: function () {
                        return {
                            filter: $('#SkillSetsTableFilter').val(),
                            titleFilter: $('#TitleFilterId').val(),
                            minTargetFilter: $('#MinTargetFilterId').val(),
                            maxTargetFilter: $('#MaxTargetFilterId').val(),
                            minTrainToFilter: $('#MinTrainToFilterId').val(),
                            maxTrainToFilter: $('#MaxTrainToFilterId').val(),
                            userId: $('#userId').val()

                        };
                    }
                },
                columnDefs: [

                    {
                        //width: 120,
                        targets: 4,
                        data: null,
                        orderable: false,
                        autoWidth: false,
                        defaultContent: '',
                        rowAction: {
                            cssClass: '',
                            text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                            items: [
                            
                                {
                                    text: app.localize('RecordNewTraining'),
                                    iconStyle: 'far fa-edit mr-2',
                                    //visible: function () {
                                    //    return _permissions.edit;
                                    //},
                                    action: function (data) {
                                        if (data.record.training.userTrainingCount == 0)
                                            _createOrEditModal.open({ id: data.record.training.registerId, trainingId: data.record.training.id , userId: data.record.training.userId, parentId:null });
                                        else {
                                            _createOrEditModal.open({ id: data.record.training.registerId, trainingId: data.record.training.id , userId: data.record.training.userId, parentId: data.record.training.registerId });
                                        }
                                    }
                                },
                                {
                                    text: app.localize('EditExistingTraining'),
                                    iconStyle: 'far fa-edit mr-2',
                                    visible: function (data) {
                                        if (data.record.training.userTrainingCount > 0) {
                                            return true;

                                        }
                                        else {
                                            return false;

                                        }
                                    },
                                    action: function (data) {
                                        _createOrEditModal.open({ id: data.record.training.id });
                                    }
                                },
                                {
                                    text: app.localize('AddBooking'),
                                    iconStyle: 'far fa-trash-alt mr-2',
                                    //visible: function () {
                                    //    return _permissions.delete;
                                    //},
                                    action: function (data) {
                                       // deleteSkillSet(data.record.skillSet);
                                    }
                                }]
                        }
                    },
                    {
                        targets: 0,
                        data: "training.title",
                        name: "title"
                    },
                    {
                        targets: 1,
                        data: "training.expiry",
                        name: "Expiry"
                    },
                    {
                        targets: 2,
                        data: "training.notes",
                        name: "notes"
                    },
                    {
                        targets: 3,
                        data: "training.booking",
                        name: "booking",
                       
                    },

                ]
            });


        };

		  

        this.save = function () {
            if (!_$trainingInformationForm.valid()) {
                return;
            }

            

            var training = _$trainingInformationForm.serializeFormToObject();
            
            
            
			
			 _modalManager.setBusy(true);
			 _trainingsService.createOrEdit(
				training
			 ).done(function () {
               abp.notify.info(app.localize('SavedSuccessfully'));
               _modalManager.close();
               abp.event.trigger('app.createOrEditTrainingModalSaved');
			 }).always(function () {
               _modalManager.setBusy(false);
			});
        };
        
        
    };
})(jQuery);