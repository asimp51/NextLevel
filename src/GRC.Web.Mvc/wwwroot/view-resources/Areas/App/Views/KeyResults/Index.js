(function () {
    $(function () {

        var _$keyResultsTable = $('#KeyResultsTable');
        var _keyResultsService = abp.services.app.keyResults;
		var _entityTypeFullName = 'GRC.ObjectiveManagement.KeyResult';
        
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.KeyResults.Create'),
            edit: abp.auth.hasPermission('Pages.KeyResults.Edit'),
            'delete': abp.auth.hasPermission('Pages.KeyResults.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KeyResults/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/KeyResults/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditKeyResultModal'
        });       

		 var _viewKeyResultModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KeyResults/ViewkeyResultModal',
            modalClass: 'ViewKeyResultModal'
        });

		        var _entityTypeHistoryModal = app.modals.EntityTypeHistoryModal.create();
		        function entityHistoryIsEnabled() {
            return abp.auth.hasPermission('Pages.Administration.AuditLogs') &&
                abp.custom.EntityHistory &&
                abp.custom.EntityHistory.IsEnabled &&
                _.filter(abp.custom.EntityHistory.EnabledEntities, entityType => entityType === _entityTypeFullName).length === 1;
        }

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$keyResultsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _keyResultsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#KeyResultsTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					minStatusFilter: $('#MinStatusFilterId').val(),
					maxStatusFilter: $('#MaxStatusFilterId').val(),
					scoreFilter: $('#ScoreFilterId').val(),
					minDueDateFilter:  getDateFilter($('#MinDueDateFilterId')),
					maxDueDateFilter:  getDateFilter($('#MaxDueDateFilterId')),
					minResultTypeFilter: $('#MinResultTypeFilterId').val(),
					maxResultTypeFilter: $('#MaxResultTypeFilterId').val(),
					resultTypeNameFilter: $('#ResultTypeNameFilterId').val(),
					startValueFilter: $('#StartValueFilterId').val(),
					targetValueFilter: $('#TargetValueFilterId').val(),
					minProgressFilter: $('#MinProgressFilterId').val(),
					maxProgressFilter: $('#MaxProgressFilterId').val(),
					objectiveDescriptionFilter: $('#ObjectiveDescriptionFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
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
                                    _viewKeyResultModal.open({ id: data.record.keyResult.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.keyResult.id });                                
                            }
                        },
                        {
                            text: app.localize('History'),
                            visible: function () {
                                return entityHistoryIsEnabled();
                            },
                            action: function (data) {
                                _entityTypeHistoryModal.open({
                                    entityTypeFullName: _entityTypeFullName,
                                    entityId: data.record.keyResult.id
                                });
                            }
						}, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteKeyResult(data.record.keyResult);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "keyResult.title",
						 name: "title"   
					},
					{
						targets: 2,
						 data: "keyResult.status",
						 name: "status"   
					},
					{
						targets: 3,
						 data: "keyResult.score",
						 name: "score"   
					},
					{
						targets: 4,
						 data: "keyResult.dueDate",
						 name: "dueDate" ,
					render: function (dueDate) {
						if (dueDate) {
							return moment(dueDate).format('L');
						}
						return "";
					}
			  
					},
					{
						targets: 5,
						 data: "keyResult.resultType",
						 name: "resultType"   
					},
					{
						targets: 6,
						 data: "keyResult.resultTypeName",
						 name: "resultTypeName"   
					},
					{
						targets: 7,
						 data: "keyResult.startValue",
						 name: "startValue"   
					},
					{
						targets: 8,
						 data: "keyResult.targetValue",
						 name: "targetValue"   
					},
					{
						targets: 9,
						 data: "keyResult.progress",
						 name: "progress"   
					},
					{
						targets: 10,
						 data: "objectiveDescription" ,
						 name: "objectiveFk.description" 
					},
					{
						targets: 11,
						 data: "userName" ,
						 name: "userFk.name" 
					}
            ]
        });

        function getKeyResults() {
            dataTable.ajax.reload();
        }

        function deleteKeyResult(keyResult) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _keyResultsService.delete({
                            id: keyResult.id
                        }).done(function () {
                            getKeyResults(true);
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

        $('#CreateNewKeyResultButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _keyResultsService
                .getKeyResultsToExcel({
				filter : $('#KeyResultsTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					minStatusFilter: $('#MinStatusFilterId').val(),
					maxStatusFilter: $('#MaxStatusFilterId').val(),
					scoreFilter: $('#ScoreFilterId').val(),
					minDueDateFilter:  getDateFilter($('#MinDueDateFilterId')),
					maxDueDateFilter:  getDateFilter($('#MaxDueDateFilterId')),
					minResultTypeFilter: $('#MinResultTypeFilterId').val(),
					maxResultTypeFilter: $('#MaxResultTypeFilterId').val(),
					resultTypeNameFilter: $('#ResultTypeNameFilterId').val(),
					startValueFilter: $('#StartValueFilterId').val(),
					targetValueFilter: $('#TargetValueFilterId').val(),
					minProgressFilter: $('#MinProgressFilterId').val(),
					maxProgressFilter: $('#MaxProgressFilterId').val(),
					objectiveDescriptionFilter: $('#ObjectiveDescriptionFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditKeyResultModalSaved', function () {
            getKeyResults();
        });

		$('#GetKeyResultsButton').click(function (e) {
            e.preventDefault();
            getKeyResults();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getKeyResults();
		  }
		});
    });
})();