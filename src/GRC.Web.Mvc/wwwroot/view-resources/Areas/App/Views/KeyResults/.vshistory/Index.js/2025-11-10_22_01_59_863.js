ï»¿(function () {
    $(function () {

        var _$keyResultsTable = $('#KeyResultsTable');
        var _keyResultsService = abp.services.app.keyResults;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.KeyResults.Create'),
            edit: abp.auth.hasPermission('Pages.KeyResults.Edit'),
            'delete': abp.auth.hasPermission('Pages.KeyResults.Delete')
        };

               

		 var _viewKeyResultModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/KeyResults/ViewkeyResultModal',
            modalClass: 'ViewKeyResultModal'
        });

		
		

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
					minResultTypeFilter: $('#MinResultTypeFilterId').val(),
					maxResultTypeFilter: $('#MaxResultTypeFilterId').val(),
					resultTypeNameFilter: $('#ResultTypeNameFilterId').val(),
					startValueFilter: $('#StartValueFilterId').val(),
					targetValueFilter: $('#TargetValueFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					objectiveDescriptionFilter: $('#ObjectiveDescriptionFilterId').val()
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
                                    window.location="/App/KeyResults/ViewKeyResult/" + data.record.keyResult.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/KeyResults/CreateOrEdit/" + data.record.keyResult.id;                                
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
						 data: "keyResult.resultType",
						 name: "resultType"   
					},
					{
						targets: 3,
						 data: "keyResult.resultTypeName",
						 name: "resultTypeName"   
					},
					{
						targets: 4,
						 data: "keyResult.startValue",
						 name: "startValue"   
					},
					{
						targets: 5,
						 data: "keyResult.targetValue",
						 name: "targetValue"   
					},
					{
						targets: 6,
						 data: "userName" ,
						 name: "assignedToFk.name" 
					},
					{
						targets: 7,
						 data: "objectiveDescription" ,
						 name: "objectiveFk.description" 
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

                

		$('#ExportToExcelButton').click(function () {
            _keyResultsService
                .getKeyResultsToExcel({
				filter : $('#KeyResultsTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					minResultTypeFilter: $('#MinResultTypeFilterId').val(),
					maxResultTypeFilter: $('#MaxResultTypeFilterId').val(),
					resultTypeNameFilter: $('#ResultTypeNameFilterId').val(),
					startValueFilter: $('#StartValueFilterId').val(),
					targetValueFilter: $('#TargetValueFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val(),
					objectiveDescriptionFilter: $('#ObjectiveDescriptionFilterId').val()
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