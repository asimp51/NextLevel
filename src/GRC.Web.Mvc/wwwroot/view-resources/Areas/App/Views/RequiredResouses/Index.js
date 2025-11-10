ï»¿(function () {
    $(function () {

        var _$requiredResousesTable = $('#RequiredResousesTable');
        var _requiredResousesService = abp.services.app.requiredResouses;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.RequiredResouses.Create'),
            edit: abp.auth.hasPermission('Pages.RequiredResouses.Edit'),
            'delete': abp.auth.hasPermission('Pages.RequiredResouses.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RequiredResouses/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RequiredResouses/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditRequiredResouseModal'
        });       

		 var _viewRequiredResouseModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RequiredResouses/ViewrequiredResouseModal',
            modalClass: 'ViewRequiredResouseModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$requiredResousesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _requiredResousesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#RequiredResousesTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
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
                                    _viewRequiredResouseModal.open({ id: data.record.requiredResouse.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.requiredResouse.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteRequiredResouse(data.record.requiredResouse);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "requiredResouse.title",
						 name: "title"   
					},
					{
						targets: 2,
						 data: "requiredResouse.description",
						 name: "description"   
					}
            ]
        });

        function getRequiredResouses() {
            dataTable.ajax.reload();
        }

        function deleteRequiredResouse(requiredResouse) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _requiredResousesService.delete({
                            id: requiredResouse.id
                        }).done(function () {
                            getRequiredResouses(true);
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

        $('#CreateNewRequiredResouseButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _requiredResousesService
                .getRequiredResousesToExcel({
				filter : $('#RequiredResousesTableFilter').val(),
					titleFilter: $('#TitleFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRequiredResouseModalSaved', function () {
            getRequiredResouses();
        });

		$('#GetRequiredResousesButton').click(function (e) {
            e.preventDefault();
            getRequiredResouses();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getRequiredResouses();
		  }
		});
    });
})();