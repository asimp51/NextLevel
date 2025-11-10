ï»¿(function () {
    $(function () {

        var _$skillSetResultsTable = $('#SkillSetResultsTable');
        var _skillSetResultsService = abp.services.app.skillSetResults;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SkillSetResults.Create'),
            edit: abp.auth.hasPermission('Pages.SkillSetResults.Edit'),
            'delete': abp.auth.hasPermission('Pages.SkillSetResults.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/SkillSetResults/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SkillSetResults/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditSkillSetResultModal'
                });
                   

		 var _viewSkillSetResultModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/SkillSetResults/ViewskillSetResultModal',
            modalClass: 'ViewSkillSetResultModal'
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

        var dataTable = _$skillSetResultsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _skillSetResultsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#SkillSetResultsTableFilter').val(),
					selfNotesFilter: $('#SelfNotesFilterId').val(),
					managerNotesFilter: $('#ManagerNotesFilterId').val(),
					minSelfAssessmentIdFilter: $('#MinSelfAssessmentIdFilterId').val(),
					maxSelfAssessmentIdFilter: $('#MaxSelfAssessmentIdFilterId').val(),
					minManagerAssessmentIdFilter: $('#MinManagerAssessmentIdFilterId').val(),
					maxManagerAssessmentIdFilter: $('#MaxManagerAssessmentIdFilterId').val()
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
                                    _viewSkillSetResultModal.open({ id: data.record.skillSetResult.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.skillSetResult.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteSkillSetResult(data.record.skillSetResult);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "skillSetResult.selfNotes",
						 name: "selfNotes"   
					},
					{
						targets: 3,
						 data: "skillSetResult.managerNotes",
						 name: "managerNotes"   
					},
					{
						targets: 4,
						 data: "skillSetResult.selfAssessmentId",
						 name: "selfAssessmentId"   
					},
					{
						targets: 5,
						 data: "skillSetResult.managerAssessmentId",
						 name: "managerAssessmentId"   
					}
            ]
        });

        function getSkillSetResults() {
            dataTable.ajax.reload();
        }

        function deleteSkillSetResult(skillSetResult) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _skillSetResultsService.delete({
                            id: skillSetResult.id
                        }).done(function () {
                            getSkillSetResults(true);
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

        $('#CreateNewSkillSetResultButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _skillSetResultsService
                .getSkillSetResultsToExcel({
				filter : $('#SkillSetResultsTableFilter').val(),
					selfNotesFilter: $('#SelfNotesFilterId').val(),
					managerNotesFilter: $('#ManagerNotesFilterId').val(),
					minSelfAssessmentIdFilter: $('#MinSelfAssessmentIdFilterId').val(),
					maxSelfAssessmentIdFilter: $('#MaxSelfAssessmentIdFilterId').val(),
					minManagerAssessmentIdFilter: $('#MinManagerAssessmentIdFilterId').val(),
					maxManagerAssessmentIdFilter: $('#MaxManagerAssessmentIdFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditSkillSetResultModalSaved', function () {
            getSkillSetResults();
        });

		$('#GetSkillSetResultsButton').click(function (e) {
            e.preventDefault();
            getSkillSetResults();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getSkillSetResults();
		  }
		});
		
		
		
    });
})();
