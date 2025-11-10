ï»¿(function () {
    $(function () {

        var _$fiveWhiesTable = $('#FiveWhiesTable');
        var _fiveWhiesService = abp.services.app.fiveWhies;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });
        debugger;
        var _permissions = {
            create: abp.auth.hasPermission('Pages.FiveWhies.Create'),
            edit: abp.auth.hasPermission('Pages.FiveWhies.Edit'),
            'delete': abp.auth.hasPermission('Pages.FiveWhies.Delete')
        };

         var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/FiveWhies/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/FiveWhies/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditFiveWhyModal'
        });       

		 var _viewFiveWhyModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/FiveWhies/ViewfiveWhyModal',
            modalClass: 'ViewFiveWhyModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$fiveWhiesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _fiveWhiesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#FiveWhiesTableFilter').val(),
					questionFilter: $('#QuestionFilterId').val(),
					minParentIdFilter: $('#MinParentIdFilterId').val(),
					maxParentIdFilter: $('#MaxParentIdFilterId').val(),
					codeFilter: $('#CodeFilterId').val(),
					colorFilter: $('#ColorFilterId').val()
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
                                    _viewFiveWhyModal.open({ id: data.record.fiveWhy.id });
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            _createOrEditModal.open({ id: data.record.fiveWhy.id });                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteFiveWhy(data.record.fiveWhy);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "fiveWhy.question",
						 name: "question"   
					},
					{
						targets: 2,
						 data: "fiveWhy.parentId",
						 name: "parentId"   
					},
					{
						targets: 3,
						 data: "fiveWhy.code",
						 name: "code"   
					},
					{
						targets: 4,
						 data: "fiveWhy.color",
						 name: "color"   
					}
            ]
        });

        function getFiveWhies() {
            dataTable.ajax.reload();
        }

        function deleteFiveWhy(fiveWhy) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _fiveWhiesService.delete({
                            id: fiveWhy.id
                        }).done(function () {
                            getFiveWhies(true);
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

        $('#CreateNewFiveWhyButton').click(function () {
            _createOrEditModal.open();
        });        

		$('#ExportToExcelButton').click(function () {
            _fiveWhiesService
                .getFiveWhiesToExcel({
				filter : $('#FiveWhiesTableFilter').val(),
					questionFilter: $('#QuestionFilterId').val(),
					minParentIdFilter: $('#MinParentIdFilterId').val(),
					maxParentIdFilter: $('#MaxParentIdFilterId').val(),
					codeFilter: $('#CodeFilterId').val(),
					colorFilter: $('#ColorFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditFiveWhyModalSaved', function () {
            getFiveWhies();
        });

		$('#GetFiveWhiesButton').click(function (e) {
            e.preventDefault();
            getFiveWhies();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getFiveWhies();
		  }
		});
    });
})();