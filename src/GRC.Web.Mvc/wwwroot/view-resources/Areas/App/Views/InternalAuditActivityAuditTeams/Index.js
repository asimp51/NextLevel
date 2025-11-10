ï»¿(function () {
    $(function () {

        var _$internalAuditActivityAuditTeamsTable = $('#InternalAuditActivityAuditTeamsTable');
        var _internalAuditActivityAuditTeamsService = abp.services.app.internalAuditActivityAuditTeams;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.InternalAuditActivityAuditTeams.Create'),
            edit: abp.auth.hasPermission('Pages.InternalAuditActivityAuditTeams.Edit'),
            'delete': abp.auth.hasPermission('Pages.InternalAuditActivityAuditTeams.Delete')
        };

               

		 var _viewInternalAuditActivityAuditTeamModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditActivityAuditTeams/ViewinternalAuditActivityAuditTeamModal',
            modalClass: 'ViewInternalAuditActivityAuditTeamModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$internalAuditActivityAuditTeamsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _internalAuditActivityAuditTeamsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#InternalAuditActivityAuditTeamsTableFilter').val(),
					minInternalAuditActivityIdFilter: $('#MinInternalAuditActivityIdFilterId').val(),
					maxInternalAuditActivityIdFilter: $('#MaxInternalAuditActivityIdFilterId').val(),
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
                                    window.location="/App/InternalAuditActivityAuditTeams/ViewInternalAuditActivityAuditTeam/" + data.record.internalAuditActivityAuditTeam.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/InternalAuditActivityAuditTeams/CreateOrEdit/" + data.record.internalAuditActivityAuditTeam.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteInternalAuditActivityAuditTeam(data.record.internalAuditActivityAuditTeam);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "internalAuditActivityAuditTeam.internalAuditActivityId",
						 name: "internalAuditActivityId"   
					},
					{
						targets: 2,
						 data: "internalAuditActivityAuditTeam.auditTeamId",
						 name: "auditTeamId"   
					}
            ]
        });

        function getInternalAuditActivityAuditTeams() {
            dataTable.ajax.reload();
        }

        function deleteInternalAuditActivityAuditTeam(internalAuditActivityAuditTeam) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _internalAuditActivityAuditTeamsService.delete({
                            id: internalAuditActivityAuditTeam.id
                        }).done(function () {
                            getInternalAuditActivityAuditTeams(true);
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
            _internalAuditActivityAuditTeamsService
                .getInternalAuditActivityAuditTeamsToExcel({
				filter : $('#InternalAuditActivityAuditTeamsTableFilter').val(),
					minInternalAuditActivityIdFilter: $('#MinInternalAuditActivityIdFilterId').val(),
					maxInternalAuditActivityIdFilter: $('#MaxInternalAuditActivityIdFilterId').val(),
					minAuditTeamIdFilter: $('#MinAuditTeamIdFilterId').val(),
					maxAuditTeamIdFilter: $('#MaxAuditTeamIdFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditInternalAuditActivityAuditTeamModalSaved', function () {
            getInternalAuditActivityAuditTeams();
        });

		$('#GetInternalAuditActivityAuditTeamsButton').click(function (e) {
            e.preventDefault();
            getInternalAuditActivityAuditTeams();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getInternalAuditActivityAuditTeams();
		  }
		});
    });
})();