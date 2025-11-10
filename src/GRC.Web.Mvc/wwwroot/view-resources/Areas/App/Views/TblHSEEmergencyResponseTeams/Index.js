ï»¿(function () {
    $(function () {

        var _$tblHSEEmergencyResponseTeamsTable = $('#TblHSEEmergencyResponseTeamsTable');
        var _tblHSEEmergencyResponseTeamsService = abp.services.app.tblHSEEmergencyResponseTeams;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.TblHSEEmergencyResponseTeams.Create'),
            edit: abp.auth.hasPermission('Pages.TblHSEEmergencyResponseTeams.Edit'),
            'delete': abp.auth.hasPermission('Pages.TblHSEEmergencyResponseTeams.Delete')
        };

               

		 var _viewTblHSEEmergencyResponseTeamModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/TblHSEEmergencyResponseTeams/ViewtblHSEEmergencyResponseTeamModal',
            modalClass: 'ViewTblHSEEmergencyResponseTeamModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$tblHSEEmergencyResponseTeamsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _tblHSEEmergencyResponseTeamsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#TblHSEEmergencyResponseTeamsTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					contactNumberFilter: $('#ContactNumberFilterId').val(),
					assignedResponsibilitiesFilter: $('#AssignedResponsibilitiesFilterId').val(),
					tblHSEEmergencyTypeEmergencyTypeNameFilter: $('#TblHSEEmergencyTypeEmergencyTypeNameFilterId').val()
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
                                    window.location="/App/TblHSEEmergencyResponseTeams/ViewTblHSEEmergencyResponseTeam/" + data.record.tblHSEEmergencyResponseTeam.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/TblHSEEmergencyResponseTeams/CreateOrEdit/" + data.record.tblHSEEmergencyResponseTeam.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteTblHSEEmergencyResponseTeam(data.record.tblHSEEmergencyResponseTeam);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "tblHSEEmergencyResponseTeam.name",
						 name: "name"   
					},
					{
						targets: 2,
						 data: "tblHSEEmergencyResponseTeam.contactNumber",
						 name: "contactNumber"   
					},
					{
						targets: 3,
						 data: "tblHSEEmergencyResponseTeam.assignedResponsibilities",
						 name: "assignedResponsibilities"   
					},
					{
						targets: 4,
						 data: "tblHSEEmergencyTypeEmergencyTypeName" ,
						 name: "emergencyTypeFk.emergencyTypeName" 
					}
            ]
        });

        function getTblHSEEmergencyResponseTeams() {
            dataTable.ajax.reload();
        }

        function deleteTblHSEEmergencyResponseTeam(tblHSEEmergencyResponseTeam) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _tblHSEEmergencyResponseTeamsService.delete({
                            id: tblHSEEmergencyResponseTeam.id
                        }).done(function () {
                            getTblHSEEmergencyResponseTeams(true);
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
            _tblHSEEmergencyResponseTeamsService
                .getTblHSEEmergencyResponseTeamsToExcel({
				filter : $('#TblHSEEmergencyResponseTeamsTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					contactNumberFilter: $('#ContactNumberFilterId').val(),
					assignedResponsibilitiesFilter: $('#AssignedResponsibilitiesFilterId').val(),
					tblHSEEmergencyTypeEmergencyTypeNameFilter: $('#TblHSEEmergencyTypeEmergencyTypeNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditTblHSEEmergencyResponseTeamModalSaved', function () {
            getTblHSEEmergencyResponseTeams();
        });

		$('#GetTblHSEEmergencyResponseTeamsButton').click(function (e) {
            e.preventDefault();
            getTblHSEEmergencyResponseTeams();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getTblHSEEmergencyResponseTeams();
		  }
		});
    });
})();