ï»¿(function () {
    $(function () {

        var _$incidentUnsafePeoplesTable = $('#IncidentUnsafePeoplesTable');
        var _incidentUnsafePeoplesService = abp.services.app.incidentUnsafePeoples;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentUnsafePeoples.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentUnsafePeoples.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentUnsafePeoples.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentUnsafePeoples/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/IncidentUnsafePeoples/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditIncidentUnsafePeopleModal'
        });       

		 var _viewIncidentUnsafePeopleModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentUnsafePeoples/ViewincidentUnsafePeopleModal',
            modalClass: 'ViewIncidentUnsafePeopleModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentUnsafePeoplesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentUnsafePeoplesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentUnsafePeoplesTableFilter').val(),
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
                                    _viewIncidentUnsafePeopleModal.open({ id: data.record.incidentUnsafePeople.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.incidentUnsafePeople.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidentUnsafePeople(data.record.incidentUnsafePeople);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "incidentUnsafePeople.name",
						 name: "name"   
					}
            ]
        });

        function getIncidentUnsafePeoples() {
            dataTable.ajax.reload();
        }

        function deleteIncidentUnsafePeople(incidentUnsafePeople) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentUnsafePeoplesService.delete({
                            id: incidentUnsafePeople.id
                        }).done(function () {
                            getIncidentUnsafePeoples(true);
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

        $('#CreateNewIncidentUnsafePeopleButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _incidentUnsafePeoplesService
                .getIncidentUnsafePeoplesToExcel({
				filter : $('#IncidentUnsafePeoplesTableFilter').val(),
					nameFilter: $('#NameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentUnsafePeopleModalSaved', function () {
            getIncidentUnsafePeoples();
        });

		$('#GetIncidentUnsafePeoplesButton').click(function (e) {
            e.preventDefault();
            getIncidentUnsafePeoples();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidentUnsafePeoples();
		  }
		});
    });
})();