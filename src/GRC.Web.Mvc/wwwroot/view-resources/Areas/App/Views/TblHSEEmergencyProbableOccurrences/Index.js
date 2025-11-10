ï»¿(function () {
    $(function () {

        var _$tblHSEEmergencyProbableOccurrencesTable = $('#TblHSEEmergencyProbableOccurrencesTable');
        var _tblHSEEmergencyProbableOccurrencesService = abp.services.app.tblHSEEmergencyProbableOccurrences;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEEmergencyProbableOccurrences.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEEmergencyProbableOccurrences.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEEmergencyProbableOccurrences.Delete')
        };

               

		 var _viewTblHSEEmergencyProbableOccurrenceModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEEmergencyProbableOccurrences/ViewtblHSEEmergencyProbableOccurrenceModal',
            modalClass: 'ViewTblHSEEmergencyProbableOccurrenceModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEEmergencyProbableOccurrencesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEEmergencyProbableOccurrencesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEEmergencyProbableOccurrencesTableFilter').val(),
					emergencyProbableOccurrenceNameFilter: $('#EmergencyProbableOccurrenceNameFilterId').val()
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
                                    window.location="/App/TblHSEEmergencyProbableOccurrences/ViewTblHSEEmergencyProbableOccurrence/" + data.record.tblHSEEmergencyProbableOccurrence.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEEmergencyProbableOccurrences/CreateOrEdit/" + data.record.tblHSEEmergencyProbableOccurrence.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEEmergencyProbableOccurrence(data.record.tblHSEEmergencyProbableOccurrence);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEEmergencyProbableOccurrence.emergencyProbableOccurrenceName",
						 name: "emergencyProbableOccurrenceName"   
					}
            ]
        });

        function getTblHSEEmergencyProbableOccurrences() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEEmergencyProbableOccurrence(tblHSEEmergencyProbableOccurrence) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEEmergencyProbableOccurrencesService.delete({
                            id: tblHSEEmergencyProbableOccurrence.id
                        }).done(function () {
                            getTblHSEEmergencyProbableOccurrences(true);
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
            _tblHSEEmergencyProbableOccurrencesService
                .getTblHSEEmergencyProbableOccurrencesToExcel({
				filter : $('#TblHSEEmergencyProbableOccurrencesTableFilter').val(),
					emergencyProbableOccurrenceNameFilter: $('#EmergencyProbableOccurrenceNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEEmergencyProbableOccurrenceModalSaved', function () {
            getTblHSEEmergencyProbableOccurrences();
        });

		$('#GetTblHSEEmergencyProbableOccurrencesButton').click(function (e) {
            e.preventDefault();
            getTblHSEEmergencyProbableOccurrences();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEEmergencyProbableOccurrences();
		  }
		});
    });
})();