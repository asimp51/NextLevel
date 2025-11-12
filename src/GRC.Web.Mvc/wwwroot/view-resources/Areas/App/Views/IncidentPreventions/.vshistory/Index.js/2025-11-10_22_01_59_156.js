ï»¿(function () {
    $(function () {

        var _$incidentPreventionsTable = $('#IncidentPreventionsTable');
        var _incidentPreventionsService = abp.services.app.incidentPreventions;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentPreventions.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentPreventions.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentPreventions.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentPreventions/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentPreventions/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditIncidentPreventionModal'
        });       

		 var _viewIncidentPreventionModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentPreventions/ViewincidentPreventionModal',
            modalClass: 'ViewIncidentPreventionModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentPreventionsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentPreventionsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentPreventionsTableFilter').val(),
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
                                    _viewIncidentPreventionModal.open({ id: data.record.incidentPrevention.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.incidentPrevention.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidentPrevention(data.record.incidentPrevention);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "incidentPrevention.name",
						 name: "name"   
					}
            ]
        });

        function getIncidentPreventions() {
            dataTable.ajax.reload();
        }

        function deleteIncidentPrevention(incidentPrevention) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentPreventionsService.delete({
                            id: incidentPrevention.id
                        }).done(function () {
                            getIncidentPreventions(true);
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

        $('#CreateNewIncidentPreventionButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _incidentPreventionsService
                .getIncidentPreventionsToExcel({
				filter : $('#IncidentPreventionsTableFilter').val(),
					nameFilter: $('#NameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentPreventionModalSaved', function () {
            getIncidentPreventions();
        });

		$('#GetIncidentPreventionsButton').click(function (e) {
            e.preventDefault();
            getIncidentPreventions();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidentPreventions();
		  }
		});
    });
})();