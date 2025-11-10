ï»¿(function () {
    $(function () {

        var _$internalAuditActivityAuditorsTable = $('#InternalAuditActivityAuditorsTable');
        var _internalAuditActivityAuditorsService = abp.services.app.internalAuditActivityAuditors;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.InternalAuditActivityAuditors.Create'),
            edit: abp.auth.hasPermission('Pages.InternalAuditActivityAuditors.Edit'),
            'delete': abp.auth.hasPermission('Pages.InternalAuditActivityAuditors.Delete')
        };

               

		 var _viewInternalAuditActivityAuditorModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InternalAuditActivityAuditors/ViewinternalAuditActivityAuditorModal',
            modalClass: 'ViewInternalAuditActivityAuditorModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$internalAuditActivityAuditorsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _internalAuditActivityAuditorsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#InternalAuditActivityAuditorsTableFilter').val(),
					minInternalAuditActivityIdFilter: $('#MinInternalAuditActivityIdFilterId').val(),
					maxInternalAuditActivityIdFilter: $('#MaxInternalAuditActivityIdFilterId').val(),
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
                                    window.location="/App/InternalAuditActivityAuditors/ViewInternalAuditActivityAuditor/" + data.record.internalAuditActivityAuditor.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/InternalAuditActivityAuditors/CreateOrEdit/" + data.record.internalAuditActivityAuditor.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteInternalAuditActivityAuditor(data.record.internalAuditActivityAuditor);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "internalAuditActivityAuditor.internalAuditActivityId",
						 name: "internalAuditActivityId"   
					},
					{
						targets: 2,
						 data: "internalAuditActivityAuditor.auditorId",
						 name: "auditorId"   
					}
            ]
        });

        function getInternalAuditActivityAuditors() {
            dataTable.ajax.reload();
        }

        function deleteInternalAuditActivityAuditor(internalAuditActivityAuditor) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _internalAuditActivityAuditorsService.delete({
                            id: internalAuditActivityAuditor.id
                        }).done(function () {
                            getInternalAuditActivityAuditors(true);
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
            _internalAuditActivityAuditorsService
                .getInternalAuditActivityAuditorsToExcel({
				filter : $('#InternalAuditActivityAuditorsTableFilter').val(),
					minInternalAuditActivityIdFilter: $('#MinInternalAuditActivityIdFilterId').val(),
					maxInternalAuditActivityIdFilter: $('#MaxInternalAuditActivityIdFilterId').val(),
					minAuditorIdFilter: $('#MinAuditorIdFilterId').val(),
					maxAuditorIdFilter: $('#MaxAuditorIdFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditInternalAuditActivityAuditorModalSaved', function () {
            getInternalAuditActivityAuditors();
        });

		$('#GetInternalAuditActivityAuditorsButton').click(function (e) {
            e.preventDefault();
            getInternalAuditActivityAuditors();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getInternalAuditActivityAuditors();
		  }
		});
    });
})();