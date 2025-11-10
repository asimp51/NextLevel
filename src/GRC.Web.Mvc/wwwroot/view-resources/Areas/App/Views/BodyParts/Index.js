(function () {
    $(function () {

        var _$bodyPartsTable = $('#BodyPartsTable');
        var _bodyPartsService = abp.services.app.bodyParts;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BodyParts.Create'),
            edit: abp.auth.hasPermission('Pages.BodyParts.Edit'),
            'delete': abp.auth.hasPermission('Pages.BodyParts.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BodyParts/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BodyParts/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBodyPartModal'
        });       

		 var _viewBodyPartModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BodyParts/ViewbodyPartModal',
            modalClass: 'ViewBodyPartModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$bodyPartsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _bodyPartsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#BodyPartsTableFilter').val(),
					bodyNameFilter: $('#BodyNameFilterId').val()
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
                                    _viewBodyPartModal.open({ id: data.record.bodyPart.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.bodyPart.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteBodyPart(data.record.bodyPart);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "bodyPart.bodyName",
						 name: "bodyName"   
					}
            ]
        });

        function getBodyParts() {
            dataTable.ajax.reload();
        }

        function deleteBodyPart(bodyPart) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _bodyPartsService.delete({
                            id: bodyPart.id
                        }).done(function () {
                            getBodyParts(true);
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

        $('#CreateNewBodyPartButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _bodyPartsService
                .getBodyPartsToExcel({
				filter : $('#BodyPartsTableFilter').val(),
					bodyNameFilter: $('#BodyNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditBodyPartModalSaved', function () {
            getBodyParts();
        });

		$('#GetBodyPartsButton').click(function (e) {
            e.preventDefault();
            getBodyParts();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getBodyParts();
		  }
		});
    });
})();