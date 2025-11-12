ï»¿(function () {
    $(function () {

        var _$skillSetTrainingsTable = $('#SkillSetTrainingsTable');
        var _skillSetTrainingsService = abp.services.app.skillSetTrainings;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SkillSetTrainings.Create'),
            edit: abp.auth.hasPermission('Pages.SkillSetTrainings.Edit'),
            'delete': abp.auth.hasPermission('Pages.SkillSetTrainings.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/SkillSetTrainings/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SkillSetTrainings/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditSkillSetTrainingModal'
                });
                   

		 var _viewSkillSetTrainingModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SkillSetTrainings/ViewskillSetTrainingModal',
            modalClass: 'ViewSkillSetTrainingModal'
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

        var dataTable = _$skillSetTrainingsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _skillSetTrainingsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#SkillSetTrainingsTableFilter').val(),
					isRequiredFilter: $('#IsRequiredFilterId').val(),
					minExpiryDateFilter:  getDateFilter($('#MinExpiryDateFilterId')),
					maxExpiryDateFilter:  getMaxDateFilter($('#MaxExpiryDateFilterId')),
					skillSetTitleFilter: $('#SkillSetTitleFilterId').val(),
					trainingTitleFilter: $('#TrainingTitleFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    className: 'control responsive',
                    orderable: false,
                    render: function () {
                        return '';
                    },
                    targets: 0
                },
                {
                    width: 120,
                    targets: 1,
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
                                iconStyle: 'far fa-eye mr-2',
                                action: function (data) {
                                    _viewSkillSetTrainingModal.open({ id: data.record.skillSetTraining.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.skillSetTraining.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteSkillSetTraining(data.record.skillSetTraining);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "skillSetTraining.isRequired",
						 name: "isRequired"  ,
						render: function (isRequired) {
							if (isRequired) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					},
					{
						targets: 3,
						 data: "skillSetTraining.expiryDate",
						 name: "expiryDate" ,
					render: function (expiryDate) {
						if (expiryDate) {
							return moment(expiryDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 4,
						 data: "skillSetTitle" ,
						 name: "skillSetFk.title" 
					},
					{
						targets: 5,
						 data: "trainingTitle" ,
						 name: "trainingFk.title" 
					}
            ]
        });

        function getSkillSetTrainings() {
            dataTable.ajax.reload();
        }

        function deleteSkillSetTraining(skillSetTraining) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _skillSetTrainingsService.delete({
                            id: skillSetTraining.id
                        }).done(function () {
                            getSkillSetTrainings(true);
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

        $('#CreateNewSkillSetTrainingButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _skillSetTrainingsService
                .getSkillSetTrainingsToExcel({
				filter : $('#SkillSetTrainingsTableFilter').val(),
					isRequiredFilter: $('#IsRequiredFilterId').val(),
					minExpiryDateFilter:  getDateFilter($('#MinExpiryDateFilterId')),
					maxExpiryDateFilter:  getMaxDateFilter($('#MaxExpiryDateFilterId')),
					skillSetTitleFilter: $('#SkillSetTitleFilterId').val(),
					trainingTitleFilter: $('#TrainingTitleFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditSkillSetTrainingModalSaved', function () {
            getSkillSetTrainings();
        });

		$('#GetSkillSetTrainingsButton').click(function (e) {
            e.preventDefault();
            getSkillSetTrainings();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getSkillSetTrainings();
		  }
		});
		
		
		
    });
})();
