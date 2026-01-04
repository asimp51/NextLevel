(function () {
    $(function () {

        var _$autidTypeTranslatesTable = $('#AutidTypeTranslatesTable');
        var _autidTypeTranslatesService = abp.services.app.autidTypeTranslates;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Administration.AutidTypeTranslates.Create'),
            edit: abp.auth.hasPermission('Pages.Administration.AutidTypeTranslates.Edit'),
            'delete': abp.auth.hasPermission('Pages.Administration.AutidTypeTranslates.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
                    viewUrl: abp.appPath + 'App/AutidTypeTranslates/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AutidTypeTranslates/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditAutidTypeTranslateModal'
                });
                   

		 var _viewAutidTypeTranslateModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AutidTypeTranslates/ViewautidTypeTranslateModal',
            modalClass: 'ViewAutidTypeTranslateModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }
        
        var getMaxDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT23:59:59Z"); 
        }

        var dataTable = _$autidTypeTranslatesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _autidTypeTranslatesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#AutidTypeTranslatesTableFilter').val(),
					auditTypeNameFilter: $('#AuditTypeNameFilterId').val(),
					languageCodeFilter: $('#LanguageCodeFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					ltAuditTypeAuditTypeNameFilter: $('#LTAuditTypeAuditTypeNameFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    className: 'control responsive',
                    orderable: false,
                    render: function () {
                        return '';
                    },
                    targets: 0
                },
                {
                    width: 120,
                    targets: 1,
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
                                iconStyle: 'far fa-eye mr-2',
                                action: function (data) {
                                    _viewAutidTypeTranslateModal.open({ id: data.record.autidTypeTranslate.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            iconStyle: 'far fa-edit mr-2',
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.autidTypeTranslate.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            iconStyle: 'far fa-trash-alt mr-2',
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteAutidTypeTranslate(data.record.autidTypeTranslate);
                            }
                        }]
                    }
                },
					{
						targets: 2,
						 data: "autidTypeTranslate.auditTypeName",
						 name: "auditTypeName"   
					},
					{
						targets: 3,
						 data: "autidTypeTranslate.languageCode",
						 name: "languageCode"   
					},
					{
						targets: 4,
						 data: "autidTypeTranslate.description",
						 name: "description"   
					},
					{
						targets: 5,
						 data: "ltAuditTypeAuditTypeName" ,
						 name: "auditTypeFk.auditTypeName" 
					}
            ]
        });

        function getAutidTypeTranslates() {
            dataTable.ajax.reload();
        }

        function deleteAutidTypeTranslate(autidTypeTranslate) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _autidTypeTranslatesService.delete({
                            id: autidTypeTranslate.id
                        }).done(function () {
                            getAutidTypeTranslates(true);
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

        $('#CreateNewAutidTypeTranslateButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _autidTypeTranslatesService
                .getAutidTypeTranslatesToExcel({
				filter : $('#AutidTypeTranslatesTableFilter').val(),
					auditTypeNameFilter: $('#AuditTypeNameFilterId').val(),
					languageCodeFilter: $('#LanguageCodeFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					ltAuditTypeAuditTypeNameFilter: $('#LTAuditTypeAuditTypeNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditAutidTypeTranslateModalSaved', function () {
            getAutidTypeTranslates();
        });

		$('#GetAutidTypeTranslatesButton').click(function (e) {
            e.preventDefault();
            getAutidTypeTranslates();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getAutidTypeTranslates();
		  }
		});
		
		
		
    });
})();
