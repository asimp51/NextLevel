ï»¿(function () {
    $(function () {

        var _$internalAuditPlanAuditorsTable = $('#InternalAuditPlanAuditorsTable');
        var _internalAuditPlanAuditorsService = abp.services.app.internalAuditPlanAuditors;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.InternalAuditPlanAuditors.Create'),
            edit: abp.auth.hasPermission('Pages.InternalAuditPlanAuditors.Edit'),
            'delete': abp.auth.hasPermission('Pages.InternalAuditPlanAuditors.Delete')
        };

               

		 var _viewInternalAuditPlanAuditorModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditPlanAuditors/ViewinternalAuditPlanAuditorModal',
            modalClass: 'ViewInternalAuditPlanAuditorModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$internalAuditPlanAuditorsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _internalAuditPlanAuditorsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#InternalAuditPlanAuditorsTableFilter').val(),
					minInternalAuditPlanIdFilter: $('#MinInternalAuditPlanIdFilterId').val(),
					maxInternalAuditPlanIdFilter: $('#MaxInternalAuditPlanIdFilterId').val(),
					minAuditorIdFilter: $('#MinAuditorIdFilterId').val(),
					maxAuditorIdFilter: $('#MaxAuditorIdFilterId').val()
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
                                    window.location="/App/InternalAuditPlanAuditors/ViewInternalAuditPlanAuditor/" + data.record.internalAuditPlanAuditor.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/InternalAuditPlanAuditors/CreateOrEdit/" + data.record.internalAuditPlanAuditor.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteInternalAuditPlanAuditor(data.record.internalAuditPlanAuditor);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "internalAuditPlanAuditor.internalAuditPlanId",
						 name: "internalAuditPlanId"   
					},
					{
						targets: 2,
						 data: "internalAuditPlanAuditor.auditorId",
						 name: "auditorId"   
					}
            ]
        });

        function getInternalAuditPlanAuditors() {
            dataTable.ajax.reload();
        }

        function deleteInternalAuditPlanAuditor(internalAuditPlanAuditor) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _internalAuditPlanAuditorsService.delete({
                            id: internalAuditPlanAuditor.id
                        }).done(function () {
                            getInternalAuditPlanAuditors(true);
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
            _internalAuditPlanAuditorsService
                .getInternalAuditPlanAuditorsToExcel({
				filter : $('#InternalAuditPlanAuditorsTableFilter').val(),
					minInternalAuditPlanIdFilter: $('#MinInternalAuditPlanIdFilterId').val(),
					maxInternalAuditPlanIdFilter: $('#MaxInternalAuditPlanIdFilterId').val(),
					minAuditorIdFilter: $('#MinAuditorIdFilterId').val(),
					maxAuditorIdFilter: $('#MaxAuditorIdFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditInternalAuditPlanAuditorModalSaved', function () {
            getInternalAuditPlanAuditors();
        });

		$('#GetInternalAuditPlanAuditorsButton').click(function (e) {
            e.preventDefault();
            getInternalAuditPlanAuditors();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getInternalAuditPlanAuditors();
		  }
		});
    });
})();