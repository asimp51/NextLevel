ï»¿(function () {
    $(function () {

        var _$incidentUnsafeConditionsTable = $('#IncidentUnsafeConditionsTable');
        var _incidentUnsafeConditionsService = abp.services.app.incidentUnsafeConditions;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentUnsafeConditions.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentUnsafeConditions.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentUnsafeConditions.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentUnsafeConditions/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentUnsafeConditions/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditIncidentUnsafeConditionModal'
        });       

		 var _viewIncidentUnsafeConditionModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentUnsafeConditions/ViewincidentUnsafeConditionModal',
            modalClass: 'ViewIncidentUnsafeConditionModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentUnsafeConditionsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentUnsafeConditionsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentUnsafeConditionsTableFilter').val(),
					nameFilter: $('#NameFilterId').val()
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
                                    _viewIncidentUnsafeConditionModal.open({ id: data.record.incidentUnsafeCondition.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.incidentUnsafeCondition.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidentUnsafeCondition(data.record.incidentUnsafeCondition);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "incidentUnsafeCondition.name",
						 name: "name"   
					}
            ]
        });

        function getIncidentUnsafeConditions() {
            dataTable.ajax.reload();
        }

        function deleteIncidentUnsafeCondition(incidentUnsafeCondition) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentUnsafeConditionsService.delete({
                            id: incidentUnsafeCondition.id
                        }).done(function () {
                            getIncidentUnsafeConditions(true);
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

        $('#CreateNewIncidentUnsafeConditionButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _incidentUnsafeConditionsService
                .getIncidentUnsafeConditionsToExcel({
				filter : $('#IncidentUnsafeConditionsTableFilter').val(),
					nameFilter: $('#NameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentUnsafeConditionModalSaved', function () {
            getIncidentUnsafeConditions();
        });

		$('#GetIncidentUnsafeConditionsButton').click(function (e) {
            e.preventDefault();
            getIncidentUnsafeConditions();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidentUnsafeConditions();
		  }
		});
    });
})();