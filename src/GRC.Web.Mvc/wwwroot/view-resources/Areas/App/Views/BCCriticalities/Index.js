(function () {
    $(function () {

        var _$bcCriticalitiesTable = $('#BCCriticalitiesTable');
        var _bcCriticalitiesService = abp.services.app.bCCriticalities;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BCCriticalities.Create'),
            edit: abp.auth.hasPermission('Pages.BCCriticalities.Edit'),
            'delete': abp.auth.hasPermission('Pages.BCCriticalities.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BCCriticalities/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCCriticalities/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBCCriticalityModal'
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

        var dataTable = _$bcCriticalitiesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            rowReorder: {
                selector: 'tr',
                dataSrc: 'bcCriticality.priority'
            },
            listAction: {
                ajaxFunction: _bcCriticalitiesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#BCCriticalitiesTableFilter').val(),
                        minPriorityFilter: $('#MinPriorityFilterId').val(),
                        maxPriorityFilter: $('#MaxPriorityFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [
                //{
                //    className: 'control responsive',
                //    orderable: false,
                //    render: function () {
                //        return '';
                //    },
                //    targets: 0
                //},
                {
                    width: 120,
                    targets: 2,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: 'btn btn-brand dropdown-toggle',
                        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
                        items: [
                            {
                                text: app.localize('Edit'),
                                iconStyle: 'far fa-edit mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.bcCriticality.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteBCCriticality(data.record.bcCriticality);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "bcCriticality.priority",
                    name: "priority"
                },
                {
                    targets: 1,
                    data: "bcCriticality.description",
                    name: "description"
                }
            ]
        });

        function getBCCriticalities() {
            dataTable.ajax.reload();
        }

        function deleteBCCriticality(bcCriticality) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _bcCriticalitiesService.delete({
                            id: bcCriticality.id
                        }).done(function () {
                            getBCCriticalities(true);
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

        $('#CreateNewBCCriticalityButton').click(function () {
            // Get next priority number before opening modal
            _bcCriticalitiesService.getAll({
                maxResultCount: 1
            }).done(function (result) {
                var nextPriority = (result.totalCount || 0) + 1;
                _createOrEditModal.open({ nextPriority: nextPriority });
            });
        });



        abp.event.on('app.createOrEditBCCriticalityModalSaved', function () {
            getBCCriticalities();
        });

        $('#GetBCCriticalitiesButton').click(function (e) {
            e.preventDefault();
            getBCCriticalities();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getBCCriticalities();
            }
        });



    });
})();
