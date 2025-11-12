ï»¿(function () {
    $(function () {

        var _$incidentUnsafePracticesTable = $('#IncidentUnsafePracticesTable');
        var _incidentUnsafePracticesService = abp.services.app.incidentUnsafePractices;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.IncidentUnsafePractices.Create'),
            edit: abp.auth.hasPermission('Pages.IncidentUnsafePractices.Edit'),
            'delete': abp.auth.hasPermission('Pages.IncidentUnsafePractices.Delete')
        };

               

		 var _viewIncidentUnsafePracticeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/IncidentUnsafePractices/ViewincidentUnsafePracticeModal',
            modalClass: 'ViewIncidentUnsafePracticeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$incidentUnsafePracticesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _incidentUnsafePracticesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#IncidentUnsafePracticesTableFilter').val(),
					incidentIncidentNameFilter: $('#IncidentIncidentNameFilterId').val(),
					incidentUnsafePeopleNameFilter: $('#IncidentUnsafePeopleNameFilterId').val()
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
                                    window.location="/App/IncidentUnsafePractices/ViewIncidentUnsafePractice/" + data.record.incidentUnsafePractice.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/IncidentUnsafePractices/CreateOrEdit/" + data.record.incidentUnsafePractice.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteIncidentUnsafePractice(data.record.incidentUnsafePractice);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "incidentIncidentName" ,
						 name: "incidentFk.incidentName" 
					},
					{
						targets: 2,
						 data: "incidentUnsafePeopleName" ,
						 name: "incidentUnsafePeopleFk.name" 
					}
            ]
        });

        function getIncidentUnsafePractices() {
            dataTable.ajax.reload();
        }

        function deleteIncidentUnsafePractice(incidentUnsafePractice) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _incidentUnsafePracticesService.delete({
                            id: incidentUnsafePractice.id
                        }).done(function () {
                            getIncidentUnsafePractices(true);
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
            _incidentUnsafePracticesService
                .getIncidentUnsafePracticesToExcel({
				filter : $('#IncidentUnsafePracticesTableFilter').val(),
					incidentIncidentNameFilter: $('#IncidentIncidentNameFilterId').val(),
					incidentUnsafePeopleNameFilter: $('#IncidentUnsafePeopleNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditIncidentUnsafePracticeModalSaved', function () {
            getIncidentUnsafePractices();
        });

		$('#GetIncidentUnsafePracticesButton').click(function (e) {
            e.preventDefault();
            getIncidentUnsafePractices();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getIncidentUnsafePractices();
		  }
		});
    });
})();