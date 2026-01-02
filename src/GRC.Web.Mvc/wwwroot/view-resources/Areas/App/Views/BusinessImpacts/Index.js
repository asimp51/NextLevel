(function () {
    $(function () {

        var _$businessImpactsTable = $('#BusinessImpactsTable');
        var _businessImpactsService = abp.services.app.businessImpacts;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BusinessImpacts.Create'),
            edit: abp.auth.hasPermission('Pages.BusinessImpacts.Edit'),
            'delete': abp.auth.hasPermission('Pages.BusinessImpacts.Delete')
        };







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

        var dataTable = _$businessImpactsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _businessImpactsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#BusinessImpactsTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        minNextReviewDateFilter: getDateFilter($('#MinNextReviewDateFilterId')),
                        maxNextReviewDateFilter: getMaxDateFilter($('#MaxNextReviewDateFilterId')),
                        methodologyFilter: $('#MethodologyFilterId').val(),
                        purposeFilter: $('#PurposeFilterId').val(),
                        stepsFilter: $('#StepsFilterId').val(),
                        organizationUnitsFilter: $('#OrganizationUnitsFilterId').val()
                    };
                }
            },
            columnDefs: [

                {
                    width: 120,
                    targets: 3,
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
                                iconStyle: 'far fa-edit mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    window.location = "/App/BusinessImpacts/CreateOrEdit/" + data.record.businessImpact.id;
                                }
                            },
                            {
                                text: app.localize('Report'),
                                iconStyle: 'fas fa-print mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    //      window.location = "/App/BusinessImpacts/BusinessImpactReport/" + data.record.businessImpact.id;
                                    window.open(
                                        "/App/BusinessImpacts/BusinessImpactReport/" + data.record.businessImpact.id,
                                        "_blank"
                                    );
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteBusinessImpact(data.record.businessImpact);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "businessImpact.title",
                    name: "title"
                },
                {
                    targets: 1,
                    data: "businessImpact.nextReviewDate",
                    name: "nextReviewDate",
                    render: function (nextReviewDate) {
                        if (nextReviewDate) {
                            return moment(nextReviewDate).format('L');
                        }
                        return "";
                    }

                },
                //{
                //    targets: 2,
                //    data: "businessImpact.methodology",
                //    name: "methodology"
                //},
                //{
                //    targets: 3,
                //    data: "businessImpact.purpose",
                //    name: "purpose"
                //},
                //{
                //    targets: 4,
                //    data: "businessImpact.steps",
                //    name: "steps"
                //},
                {
                    targets: 2,
                    data: "businessImpact.organizationUnits",
                    name: "organizationUnits",
                    render: function (organizationUnits) {
                        if (organizationUnits) {
                            // Split by comma and create badges for each organization unit
                            var units = organizationUnits.split(',').map(function (unit) {
                                return '<span class="badge1 badge-secondary mr-1">' + unit.trim() + '</span>';
                            });
                            return units.join('');
                            2
                        }
                        return "";
                    }
                }
            ]
        });

        function getBusinessImpacts() {
            dataTable.ajax.reload();
        }

        function deleteBusinessImpact(businessImpact) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _businessImpactsService.delete({
                            id: businessImpact.id
                        }).done(function () {
                            getBusinessImpacts(true);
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





        abp.event.on('app.createOrEditBusinessImpactModalSaved', function () {
            getBusinessImpacts();
        });

        $('#GetBusinessImpactsButton').click(function (e) {
            e.preventDefault();
            getBusinessImpacts();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getBusinessImpacts();
            }
        });



    });
})();


