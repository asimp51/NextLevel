ï»¿(function () {
    $(function () {

        var _$consequencesTable = $('#ConsequencesTable');
        var _consequencesService = abp.services.app.consequences;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Consequences.Create'),
            edit: abp.auth.hasPermission('Pages.Consequences.Edit'),
            'delete': abp.auth.hasPermission('Pages.Consequences.Delete')
        };

               

		 var _viewConsequenceModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Consequences/ViewconsequenceModal',
            modalClass: 'ViewConsequenceModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$consequencesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _consequencesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#ConsequencesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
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
                                    window.location="/App/Consequences/ViewConsequence/" + data.record.consequence.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/Consequences/CreateOrEdit/" + data.record.consequence.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteConsequence(data.record.consequence);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "consequence.name",
						 name: "name"   
					},
					{
						targets: 2,
						 data: "consequence.description",
						 name: "description"   
					}
            ]
        });

        function getConsequences() {
            dataTable.ajax.reload();
        }

        function deleteConsequence(consequence) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _consequencesService.delete({
                            id: consequence.id
                        }).done(function () {
                            getConsequences(true);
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
            _consequencesService
                .getConsequencesToExcel({
				filter : $('#ConsequencesTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditConsequenceModalSaved', function () {
            getConsequences();
        });

		$('#GetConsequencesButton').click(function (e) {
            e.preventDefault();
            getConsequences();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getConsequences();
		  }
		});
    });
})();