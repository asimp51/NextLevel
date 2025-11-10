ï»¿(function () {
    $(function () {

        var _$interestedPartyIssuesTable = $('#InterestedPartyIssuesTable');
        var _interestedPartyIssuesService = abp.services.app.interestedPartyIssues;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.InterestedPartyIssues.Create'),
            edit: abp.auth.hasPermission('Pages.InterestedPartyIssues.Edit'),
            'delete': abp.auth.hasPermission('Pages.InterestedPartyIssues.Delete')
        };

               

		 var _viewInterestedPartyIssueModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/InterestedPartyIssues/ViewinterestedPartyIssueModal',
            modalClass: 'ViewInterestedPartyIssueModal'
        });

		
		

        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z"); 
        }

        var dataTable = _$interestedPartyIssuesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _interestedPartyIssuesService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#InterestedPartyIssuesTableFilter').val(),
					needsFilter: $('#NeedsFilterId').val(),
					riskFilter: $('#RiskFilterId').val(),
					opportunityFilter: $('#OpportunityFilterId').val(),
					interestedPartyInterestedPartyNameFilter: $('#InterestedPartyInterestedPartyNameFilterId').val()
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
                                    window.location="/App/InterestedPartyIssues/ViewInterestedPartyIssue/" + data.record.interestedPartyIssue.id;
                                }
                        },
						{
                            text: app.localize('Edit'),
                            visible: function () {
                                return _permissions.edit;
                            },
                            action: function (data) {
                            window.location="/App/InterestedPartyIssues/CreateOrEdit/" + data.record.interestedPartyIssue.id;                                
                            }
                        }, 
						{
                            text: app.localize('Delete'),
                            visible: function () {
                                return _permissions.delete;
                            },
                            action: function (data) {
                                deleteInterestedPartyIssue(data.record.interestedPartyIssue);
                            }
                        }]
                    }
                },
					{
						targets: 1,
						 data: "interestedPartyIssue.needs",
						 name: "needs"   
					},
					{
						targets: 2,
						 data: "interestedPartyIssue.risk",
						 name: "risk"   
					},
					{
						targets: 3,
						 data: "interestedPartyIssue.opportunity",
						 name: "opportunity"   
					},
					{
						targets: 4,
						 data: "interestedPartyInterestedPartyName" ,
						 name: "interestedPartyFk.interestedPartyName" 
					}
            ]
        });

        function getInterestedPartyIssues() {
            dataTable.ajax.reload();
        }

        function deleteInterestedPartyIssue(interestedPartyIssue) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _interestedPartyIssuesService.delete({
                            id: interestedPartyIssue.id
                        }).done(function () {
                            getInterestedPartyIssues(true);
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
            _interestedPartyIssuesService
                .getInterestedPartyIssuesToExcel({
				filter : $('#InterestedPartyIssuesTableFilter').val(),
					needsFilter: $('#NeedsFilterId').val(),
					riskFilter: $('#RiskFilterId').val(),
					opportunityFilter: $('#OpportunityFilterId').val(),
					interestedPartyInterestedPartyNameFilter: $('#InterestedPartyInterestedPartyNameFilterId').val()
				})
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditInterestedPartyIssueModalSaved', function () {
            getInterestedPartyIssues();
        });

		$('#GetInterestedPartyIssuesButton').click(function (e) {
            e.preventDefault();
            getInterestedPartyIssues();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getInterestedPartyIssues();
		  }
		});
    });
})();