ï»¿(function () {
    $(function () {

        var _$likelihoodsTable = $('#LikelihoodsTable');
        var _likelihoodsService = abp.services.app.likelihoods;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Likelihoods.Create'),
            edit: abp.auth.hasPermission('Pages.Likelihoods.Edit'),
            'delete': abp.auth.hasPermission('Pages.Likelihoods.Delete')
        };

               

		 var _viewLikelihoodModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Likelihoods/ViewlikelihoodModal',
            modalClass: 'ViewLikelihoodModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$likelihoodsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _likelihoodsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#LikelihoodsTableFilter').val(),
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
                                    window.location="/App/Likelihoods/ViewLikelihood/" + data.record.likelihood.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/Likelihoods/CreateOrEdit/" + data.record.likelihood.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteLikelihood(data.record.likelihood);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "likelihood.name",
						 name: "name"   
					},
					{
						targets: 2,
						 data: "likelihood.description",
						 name: "description"   
					}
            ]
        });

        function getLikelihoods() {
            dataTable.ajax.reload();
        }

        function deleteLikelihood(likelihood) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _likelihoodsService.delete({
                            id: likelihood.id
                        }).done(function () {
                            getLikelihoods(true);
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
            _likelihoodsService
                .getLikelihoodsToExcel({
				filter : $('#LikelihoodsTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditLikelihoodModalSaved', function () {
            getLikelihoods();
        });

		$('#GetLikelihoodsButton').click(function (e) {
            e.preventDefault();
            getLikelihoods();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getLikelihoods();
		  }
		});
    });
})();