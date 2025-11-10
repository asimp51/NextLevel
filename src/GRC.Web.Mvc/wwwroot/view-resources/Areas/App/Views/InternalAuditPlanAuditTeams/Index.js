ï»¿(function () {
    $(function () {

        var _$internalAuditPlanAuditTeamsTable = $('#InternalAuditPlanAuditTeamsTable');
        var _internalAuditPlanAuditTeamsService = abp.services.app.internalAuditPlanAuditTeams;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.InternalAuditPlanAuditTeams.Create'),
            edit: abp.auth.hasPermission('Pages.InternalAuditPlanAuditTeams.Edit'),
            'delete': abp.auth.hasPermission('Pages.InternalAuditPlanAuditTeams.Delete')
        };

               

		 var _viewInternalAuditPlanAuditTeamModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditPlanAuditTeams/ViewinternalAuditPlanAuditTeamModal',
            modalClass: 'ViewInternalAuditPlanAuditTeamModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$internalAuditPlanAuditTeamsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _internalAuditPlanAuditTeamsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#InternalAuditPlanAuditTeamsTableFilter').val(),
					minInternalAuditPlanIdFilter: $('#MinInternalAuditPlanIdFilterId').val(),
					maxInternalAuditPlanIdFilter: $('#MaxInternalAuditPlanIdFilterId').val(),
					minAuditTeamIdFilter: $('#MinAuditTeamIdFilterId').val(),
					maxAuditTeamIdFilter: $('#MaxAuditTeamIdFilterId').val()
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
                                    window.location="/App/InternalAuditPlanAuditTeams/ViewInternalAuditPlanAuditTeam/" + data.record.internalAuditPlanAuditTeam.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/InternalAuditPlanAuditTeams/CreateOrEdit/" + data.record.internalAuditPlanAuditTeam.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteInternalAuditPlanAuditTeam(data.record.internalAuditPlanAuditTeam);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "internalAuditPlanAuditTeam.internalAuditPlanId",
						 name: "internalAuditPlanId"   
					},
					{
						targets: 2,
						 data: "internalAuditPlanAuditTeam.auditTeamId",
						 name: "auditTeamId"   
					}
            ]
        });

        function getInternalAuditPlanAuditTeams() {
            dataTable.ajax.reload();
        }

        function deleteInternalAuditPlanAuditTeam(internalAuditPlanAuditTeam) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _internalAuditPlanAuditTeamsService.delete({
                            id: internalAuditPlanAuditTeam.id
                        }).done(function () {
                            getInternalAuditPlanAuditTeams(true);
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
            _internalAuditPlanAuditTeamsService
                .getInternalAuditPlanAuditTeamsToExcel({
				filter : $('#InternalAuditPlanAuditTeamsTableFilter').val(),
					minInternalAuditPlanIdFilter: $('#MinInternalAuditPlanIdFilterId').val(),
					maxInternalAuditPlanIdFilter: $('#MaxInternalAuditPlanIdFilterId').val(),
					minAuditTeamIdFilter: $('#MinAuditTeamIdFilterId').val(),
					maxAuditTeamIdFilter: $('#MaxAuditTeamIdFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditInternalAuditPlanAuditTeamModalSaved', function () {
            getInternalAuditPlanAuditTeams();
        });

		$('#GetInternalAuditPlanAuditTeamsButton').click(function (e) {
            e.preventDefault();
            getInternalAuditPlanAuditTeams();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getInternalAuditPlanAuditTeams();
		  }
		});
    });
})();