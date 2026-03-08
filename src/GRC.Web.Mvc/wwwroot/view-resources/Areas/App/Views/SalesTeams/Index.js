(function () {
    $(function () {

        var _$salesTeamsTable = $('#SalesTeamsTable');
        var _salesTeamsService = abp.services.app.salesTeams;
		
        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.SalesTeams.Create'),
            edit: abp.auth.hasPermission('Pages.SalesTeams.Edit'),
            'delete': abp.auth.hasPermission('Pages.SalesTeams.Delete')
        };

         var _createOrEditModal = new app.XLModalManager({
                    viewUrl: abp.appPath + 'App/SalesTeams/CreateOrEditModal',
                    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/SalesTeams/_CreateOrEditModal.js',
                    modalClass: 'CreateOrEditSalesTeamModal'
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

        var dataTable = _$salesTeamsTable.DataTable({
            paging: true,
            bFilter: false,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _salesTeamsService.getAll,
                inputFilter: function () {
                    return {
					filter: $('#SalesTeamsTableFilter').val(),
					nameFilter: $('#NameFilterId').val(),
					descriptionFilter: $('#DescriptionFilterId').val(),
					isActiveFilter: $('#IsActiveFilterId').val(),
					userNameFilter: $('#UserNameFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    targets: 0,
                    data: "salesTeam.name",
                    name: "name"
                },
                {
                    targets: 1,
                    data: "areaNames",
                    name: "description",
                    render: function (areaNames) {
                        if (!areaNames) return '';
                        var areas = areaNames.split(',');
                        var count = areas.length;
                        return '<span class="badge1" style="display:inline-block;padding:0.3em 0.6em;font-size:75%;font-weight:700;color:#fff;background:#341F97;border-radius:0.25rem;margin-right:6px;">' + count + '</span>' +
                            '<span style="font-size:12px;">' + areaNames + '</span>';
                    }
                },
                {
                    targets: 2,
                    data: "salesTeam.isTeam",
                    name: "isTeam",
                    orderable: false,
                    render: function (isTeam) {
                        if (isTeam) {
                            return '<span class="badge1 badge-info"><i class="fa fa-users mr-1"></i>' + app.localize('Team') + '</span>';
                        } else {
                            return '<span class="badge1 badge-primary"><i class="fa fa-user mr-1"></i>' + app.localize('Individual') + '</span>';
                        }
                    }
                },
                {
                    targets: 3,
                    data: "salesTeam.creationTime",
                    name: "creationTime",
                    render: function (creationTime) {
                        if (creationTime) {
                            return moment.utc(creationTime).local().format('L');
                        }
                        return "";
                    }
                },
                {
                    targets: 4,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.salesTeam.id, isTeam: data.record.salesTeam.isTeam });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteSalesTeam(data.record.salesTeam);
                                }
                            }]
                    }
                }
            ]
        });

        function getSalesTeams() {
            dataTable.ajax.reload();
        }

        function deleteSalesTeam(salesTeam) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _salesTeamsService.delete({
                            id: salesTeam.id
                        }).done(function () {
                            getSalesTeams(true);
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

        $('#RegisterMemberButton').click(function () {
            _createOrEditModal.open({ isTeam: false });
        });

        $('#OrganizeTeamButton').click(function () {
            _createOrEditModal.open({ isTeam: true });
        });        

		

        abp.event.on('app.createOrEditSalesTeamModalSaved', function () {
            getSalesTeams();
        });

		$('#GetSalesTeamsButton').click(function (e) {
            e.preventDefault();
            getSalesTeams();
        });

		$(document).keypress(function(e) {
		  if(e.which === 13) {
			getSalesTeams();
		  }
		});
		
		
		
    });
})();
