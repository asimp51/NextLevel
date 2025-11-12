ï»¿(function () {
    $(function () {

        var _$environmentConditionsTable = $('#EnvironmentConditionsTable');
        var _environmentConditionsService = abp.services.app.environmentConditions;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.EnvironmentConditions.Create'),
            edit: abp.auth.hasPermission('Pages.EnvironmentConditions.Edit'),
            'delete': abp.auth.hasPermission('Pages.EnvironmentConditions.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/EnvironmentConditions/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/EnvironmentConditions/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditEnvironmentConditionModal'
        });       

		 var _viewEnvironmentConditionModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/EnvironmentConditions/ViewenvironmentConditionModal',
            modalClass: 'ViewEnvironmentConditionModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$environmentConditionsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _environmentConditionsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#EnvironmentConditionsTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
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
                                    _viewEnvironmentConditionModal.open({ id: data.record.environmentCondition.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.environmentCondition.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteEnvironmentCondition(data.record.environmentCondition);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "environmentCondition.name",
						 name: "name"   
					},
					{
						targets: 2,
						 data: "environmentCondition.description",
						 name: "description"   
					}
            ]
        });

        function getEnvironmentConditions() {
            dataTable.ajax.reload();
        }

        function deleteEnvironmentCondition(environmentCondition) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _environmentConditionsService.delete({
                            id: environmentCondition.id
                        }).done(function () {
                            getEnvironmentConditions(true);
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

        $('#CreateNewEnvironmentConditionButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _environmentConditionsService
                .getEnvironmentConditionsToExcel({
				filter : $('#EnvironmentConditionsTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditEnvironmentConditionModalSaved', function () {
            getEnvironmentConditions();
        });

		$('#GetEnvironmentConditionsButton').click(function (e) {
            e.preventDefault();
            getEnvironmentConditions();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getEnvironmentConditions();
		  }
		});
    });
})();