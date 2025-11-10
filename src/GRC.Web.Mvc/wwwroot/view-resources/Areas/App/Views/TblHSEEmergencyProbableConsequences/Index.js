ï»¿(function () {
    $(function () {

        var _$tblHSEEmergencyProbableConsequencesTable = $('#TblHSEEmergencyProbableConsequencesTable');
        var _tblHSEEmergencyProbableConsequencesService = abp.services.app.tblHSEEmergencyProbableConsequences;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEEmergencyProbableConsequences.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEEmergencyProbableConsequences.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEEmergencyProbableConsequences.Delete')
        };

               

		 var _viewTblHSEEmergencyProbableConsequenceModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEEmergencyProbableConsequences/ViewtblHSEEmergencyProbableConsequenceModal',
            modalClass: 'ViewTblHSEEmergencyProbableConsequenceModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEEmergencyProbableConsequencesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEEmergencyProbableConsequencesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEEmergencyProbableConsequencesTableFilter').val(),
					emergencyProbableConsequenceNameFilter: $('#EmergencyProbableConsequenceNameFilterId').val(),
					isActiveFilter: $('#IsActiveFilterId').val()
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
                                    window.location="/App/TblHSEEmergencyProbableConsequences/ViewTblHSEEmergencyProbableConsequence/" + data.record.tblHSEEmergencyProbableConsequence.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEEmergencyProbableConsequences/CreateOrEdit/" + data.record.tblHSEEmergencyProbableConsequence.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEEmergencyProbableConsequence(data.record.tblHSEEmergencyProbableConsequence);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEEmergencyProbableConsequence.emergencyProbableConsequenceName",
						 name: "emergencyProbableConsequenceName"   
					},
					{
						targets: 2,
						 data: "tblHSEEmergencyProbableConsequence.isActive",
						 name: "isActive"  ,
						render: function (isActive) {
							if (isActive) {
								return '<div class="text-center"><i class="fa fa-check kt--font-success" title="True"></i></div>';
							}
							return '<div class="text-center"><i class="fa fa-times-circle" title="False"></i></div>';
					}
			 
					}
            ]
        });

        function getTblHSEEmergencyProbableConsequences() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEEmergencyProbableConsequence(tblHSEEmergencyProbableConsequence) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEEmergencyProbableConsequencesService.delete({
                            id: tblHSEEmergencyProbableConsequence.id
                        }).done(function () {
                            getTblHSEEmergencyProbableConsequences(true);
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
            _tblHSEEmergencyProbableConsequencesService
                .getTblHSEEmergencyProbableConsequencesToExcel({
				filter : $('#TblHSEEmergencyProbableConsequencesTableFilter').val(),
					emergencyProbableConsequenceNameFilter: $('#EmergencyProbableConsequenceNameFilterId').val(),
					isActiveFilter: $('#IsActiveFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEEmergencyProbableConsequenceModalSaved', function () {
            getTblHSEEmergencyProbableConsequences();
        });

		$('#GetTblHSEEmergencyProbableConsequencesButton').click(function (e) {
            e.preventDefault();
            getTblHSEEmergencyProbableConsequences();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEEmergencyProbableConsequences();
		  }
		});
    });
})();