ï»¿(function () {
    $(function () {

        var _$mediaTypesTable = $('#MediaTypesTable');
        var _mediaTypesService = abp.services.app.mediaTypes;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.MediaTypes.Create'),
            edit: abp.auth.hasPermission('Pages.MediaTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.MediaTypes.Delete')
        };

               

		 var _viewMediaTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/MediaTypes/ViewmediaTypeModal',
            modalClass: 'ViewMediaTypeModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$mediaTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _mediaTypesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#MediaTypesTableFilter').val(),
					mediaTypeNameFilter: $('#MediaTypeNameFilterId').val()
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
                                    window.location="/App/MediaTypes/ViewMediaType/" + data.record.mediaType.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/MediaTypes/CreateOrEdit/" + data.record.mediaType.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteMediaType(data.record.mediaType);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "mediaType.mediaTypeName",
						 name: "mediaTypeName"   
					}
            ]
        });

        function getMediaTypes() {
            dataTable.ajax.reload();
        }

        function deleteMediaType(mediaType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _mediaTypesService.delete({
                            id: mediaType.id
                        }).done(function () {
                            getMediaTypes(true);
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
            _mediaTypesService
                .getMediaTypesToExcel({
				filter : $('#MediaTypesTableFilter').val(),
					mediaTypeNameFilter: $('#MediaTypeNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditMediaTypeModalSaved', function () {
            getMediaTypes();
        });

		$('#GetMediaTypesButton').click(function (e) {
            e.preventDefault();
            getMediaTypes();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getMediaTypes();
		  }
		});
    });
})();