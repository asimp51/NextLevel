ï»¿(function () {
    $(function () {

        var _$bcMatrixesTable = $('#BCMatrixesTable');
        var _bcMatrixesService = abp.services.app.bCMatrixes;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BCMatrixes.Create'),
            edit: abp.auth.hasPermission('Pages.BCMatrixes.Edit'),
            'delete': abp.auth.hasPermission('Pages.BCMatrixes.Delete')
        };

        var _createOrEditModal = new app.FullScreenModalManager({
            viewUrl: abp.appPath + 'App/BCMatrixes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCMatrixes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBCMatrixModal'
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

        var dataTable = _$bcMatrixesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _bcMatrixesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#BCMatrixesTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        jsonDataFilter: $('#JsonDataFilterId').val()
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
                    //   width: 120,
                    targets: 1,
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
                                    _createOrEditModal.open({ id: data.record.bcMatrix.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteBCMatrix(data.record.bcMatrix);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "bcMatrix.title",
                    name: "title"
                },
                //{
                //	targets: 3,
                //	 data: "bcMatrix.jsonData",
                //	 name: "jsonData"   
                //}
            ]
        });

        function getBCMatrixes() {
            dataTable.ajax.reload();
        }

        function deleteBCMatrix(bcMatrix) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _bcMatrixesService.delete({
                            id: bcMatrix.id
                        }).done(function () {
                            getBCMatrixes(true);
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

        $('#CreateNewBCMatrixButton').click(function () {
            _createOrEditModal.open();
        });



        abp.event.on('app.createOrEditBCMatrixModalSaved', function () {
            getBCMatrixes();
        });

        $('#GetBCMatrixesButton').click(function (e) {
            e.preventDefault();
            getBCMatrixes();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getBCMatrixes();
            }
        });



        /////////////////////////////////////////////////////////////////////////////////////////////////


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

        var _createOrEditModal1 = new app.ModalManager({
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

        var dataTable1 = _$bcCriticalitiesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            rowReorder: {
                selector: 'td:first-child',
                dataSrc: 'bcCriticality.priority'
            },
            order: [[1, 'asc']], // Order by priority column by default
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
                {
                    className: 'reorder',
                    targets: 0,
                    orderable: false,
                    data: null,
                    defaultContent: '<i class="fa fa-grip-vertical"></i>',
                    width: 30
                },
                {
                    //   width: 120,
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
                                iconStyle: 'far fa-edit mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal1.open({ id: data.record.bcCriticality.id });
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
                    targets: 1,
                    data: "bcCriticality.priority",
                    name: "priority"
                },
                {
                    targets: 2,
                    data: "bcCriticality.description",
                    name: "description"
                },
                {
                    targets: 3,
                    data: null,
                    orderable: false,
                    render: function (data, type, row) {
                        var checked = row.bcCriticality.prioritize ? 'checked' : '';
                        return '<div class="custom-control custom-switch">' +
                            '<input id="prioritize' + row.bcCriticality.id + '" class="custom-control-input prioritize-toggle" data-id="' + row.bcCriticality.id + '" type="checkbox" ' + checked + '>' +
                            '<label class="custom-control-label" for="prioritize' + row.bcCriticality.id + '"></label>' +
                            '</div>';
                    }
                }
            ]
        });

        // Add row reorder event handler
        dataTable1.on('row-reorder', function (e, diff, edit) {
            if (diff.length === 0) return;

            var swapData = [];

            // Get the two rows that were swapped and their priorities
            diff.forEach(function (change) {
                var rowData = dataTable1.row(change.node).data();
                swapData.push({
                    id: rowData.bcCriticality.id,
                    currentPriority: rowData.bcCriticality.priority,
                    newPosition: change.newPosition + 1
                });
            });

            if (swapData.length === 2) {
                // Swap the priorities between the two records
                var swap = {
                    id1: swapData[0].id,
                    priority1: swapData[1].currentPriority,
                    id2: swapData[1].id,
                    priority2: swapData[0].currentPriority
                };

                _bcCriticalitiesService.swapPriorities(swap).done(function () {
                    abp.notify.success(app.localize('PrioritiesSwapped'));
                    getBCCriticalities();
                }).fail(function () {
                    abp.notify.error(app.localize('ErrorSwappingPriorities'));
                    getBCCriticalities(); // Refresh to revert changes
                });
            }
        });

        // Add prioritize toggle event handler
        $(document).on('change', '.prioritize-toggle', function () {
            var $toggle = $(this);
            var id = $toggle.data('id');
            var prioritize = $toggle.is(':checked');

            _bcCriticalitiesService.updatePrioritize({
                id: id,
                prioritize: prioritize
            }).done(function () {
                abp.notify.success(app.localize('SavedSuccessfully'));
            }).fail(function () {
                // Revert toggle on failure
                $toggle.prop('checked', !prioritize);
                abp.notify.error(app.localize('ErrorSavingData'));
            });
        });

        getAllBCCriticalities();
        function getBCCriticalities() {
            dataTable1.ajax.reload();
        }

        abp.event.on('app.UpdateROM', function () {
            getAllBCCriticalities();
        });

        function getAllBCCriticalities() {
            debugger;
            //      abp.ui.setBusy();

            $.ajax({
                url: abp.appPath + "App/BCCriticalities/UpdateROM",
                type: 'POST',
                datatype: 'html',
                //  data: { meetingtypeId: data.meetingtypeId, id: data.id, isEdit: true },
                success: function (data) {
                    debugger;
                    //     abp.ui.clearBusy();

                    $("#RTO").html("");
                    $("#MTPD").html("");

                    $("#RTO").html(data);

                    $("#MTPD").html(data);

                    $('#RTO .ROM tr').each(function () { $(this).find('td:eq(2), th:eq(2)').hide(); });
                    // Hide the Description column in the second div 
                    $('#MTPD .ROM tr').each(function () { $(this).find('td:eq(1), th:eq(1)').hide(); });

                }

            });
        }



        // Function to get selected dropdown values
        function getSelectedValues($div, id) {
            var data = [];
            $div.find('tr').each(function () {
                var row = {};
                row.divid = id;
                row.id = $(this).find('.id').val();
                row.number = $(this).find('select.number').val();
                row.sign = $(this).find('select.sign').val();
                row.range = $(this).find('select.range').val();
                if (row.number || row.sign || row.range) { // Check if there's at least one selected value
                    data.push(row);
                }
            });
            return data;
        }

        $(document).on('click', '.saveButton', function () {
            var $div = $(this).closest('div');
            var id = $(this).closest('div').attr("id");

            // Find the closest parent div of the save button
            debugger
            var selectedValues = getSelectedValues($div, id);

            // Get selected values from the div 
            _bcCriticalitiesService.updateCriticality(
                selectedValues
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
                _modalManager.close();
                abp.event.trigger('app.createOrEditBCRecoveryPointObjectiveModalSaved');
            }).always(function () {
                _modalManager.setBusy(false);
            });
        });
        // Save button for div1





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
                _createOrEditModal1.open({ nextPriority: nextPriority });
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


        /////////////////////////////////////////////////////////////////////////////////////////////////



        var _$bcRecoveryPointObjectivesTable = $('#BCRecoveryPointObjectivesTable');
        var _bcRecoveryPointObjectivesService = abp.services.app.bCRecoveryPointObjectives;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BCRecoveryPointObjectives.Create'),
            edit: abp.auth.hasPermission('Pages.BCRecoveryPointObjectives.Edit'),
            'delete': abp.auth.hasPermission('Pages.BCRecoveryPointObjectives.Delete')
        };

        var _createOrEditModal2 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BCRecoveryPointObjectives/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCRecoveryPointObjectives/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBCRecoveryPointObjectiveModal'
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

        var dataTable2 = _$bcRecoveryPointObjectivesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            order: [[3, 'asc']],
            listAction: {
                ajaxFunction: _bcRecoveryPointObjectivesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#BCRecoveryPointObjectivesTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        minRPONumberFilter: $('#MinRPONumberFilterId').val(),
                        maxRPONumberFilter: $('#MaxRPONumberFilterId').val(),
                        minRPOSignFilter: $('#MinRPOSignFilterId').val(),
                        maxRPOSignFilter: $('#MaxRPOSignFilterId').val(),
                        minRPORangeFilter: $('#MinRPORangeFilterId').val(),
                        maxRPORangeFilter: $('#MaxRPORangeFilterId').val()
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
                                    _createOrEditModal2.open({ id: data.record.bcRecoveryPointObjective.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteBCRecoveryPointObjective(data.record.bcRecoveryPointObjective);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "bcRecoveryPointObjective.title",
                    name: "title"
                },
                {
                    targets: 1,
                    data: "bcRecoveryPointObjective.description",
                    name: "description"
                },
                {
                    targets: 2,
                    data: "bcRecoveryPointObjective.rpoNumber",
                    name: "rpoNumber",
                    render: function (userName2, type, row, meta) {
                        var sign = "";
                        var range = "";
                        if (row.bcRecoveryPointObjective.rpoSign == 1) {
                            sign = '<span> > </span>';
                        }
                        if (row.bcRecoveryPointObjective.rpoSign == 2) {
                            sign = '<span> < </span>';
                        }
                        if (row.bcRecoveryPointObjective.rpoSign == 3) {
                            sign = '<span> = </span>';
                        }
                        if (row.bcRecoveryPointObjective.rpoRange == 1) {
                            range = '<span> Seconds </span>';
                        }
                        if (row.bcRecoveryPointObjective.rpoRange == 2) {
                            range = '<span> Minutes </span>';
                        }
                        if (row.bcRecoveryPointObjective.rpoRange == 3) {
                            range = '<span> Hours </span>';
                        }
                        if (row.bcRecoveryPointObjective.rpoRange == 4) {
                            range = '<span> Days  </span>';
                        }
                        if (row.bcRecoveryPointObjective.rpoRange == 5) {
                            range = '<span> Weeks </span>';
                        }
                        if (row.bcRecoveryPointObjective.rpoRange == 6) {
                            range = '<span> Months </span>';
                        }
                        if (row.bcRecoveryPointObjective.rpoRange == 7) {
                            range = '<span> Years </span>';
                        }
                        return sign + " " + row.bcRecoveryPointObjective.rpoNumber + " " + range;
                    }
                },

            ]
        });

        function getBCRecoveryPointObjectives() {
            dataTable2.ajax.reload();
        }

        function deleteBCRecoveryPointObjective(bcRecoveryPointObjective) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _bcRecoveryPointObjectivesService.delete({
                            id: bcRecoveryPointObjective.id
                        }).done(function () {
                            getBCRecoveryPointObjectives(true);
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

        $('#CreateNewBCRecoveryPointObjectiveButton').click(function () {
            _createOrEditModal2.open();
        });



        abp.event.on('app.createOrEditBCRecoveryPointObjectiveModalSaved', function () {
            getBCRecoveryPointObjectives();
        });

        $('#GetBCRecoveryPointObjectivesButton').click(function (e) {
            e.preventDefault();
            getBCRecoveryPointObjectives();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getBCRecoveryPointObjectives();
            }
        });


        ///////////////////////////////////////////////////////////////////////////////////////////////////



        var _$bcmsTermsTable = $('#BCMSTermsTable');
        var _bcmsTermsService = abp.services.app.bCMSTerms;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BCMSTerms.Create'),
            edit: abp.auth.hasPermission('Pages.BCMSTerms.Edit'),
            'delete': abp.auth.hasPermission('Pages.BCMSTerms.Delete')
        };

        var _createOrEditModal3 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BCMSTerms/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCMSTerms/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBCMSTermModal'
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

        var dataTable3 = _$bcmsTermsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _bcmsTermsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#BCMSTermsTableFilter').val(),
                        termFilter: $('#TermFilterId').val(),
                        abbreviationFilter: $('#AbbreviationFilterId').val(),
                        explanationFilter: $('#ExplanationFilterId').val()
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
                                    _createOrEditModal3.open({ id: data.record.bcmsTerm.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteBCMSTerm(data.record.bcmsTerm);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "bcmsTerm.term",
                    name: "term"
                },
                {
                    targets: 1,
                    data: "bcmsTerm.abbreviation",
                    name: "abbreviation"
                },
                {
                    targets: 2,
                    data: "bcmsTerm.explanation",
                    name: "explanation"
                }
            ]
        });

        function getBCMSTerms() {
            dataTable3.ajax.reload();
        }

        function deleteBCMSTerm(bcmsTerm) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _bcmsTermsService.delete({
                            id: bcmsTerm.id
                        }).done(function () {
                            getBCMSTerms(true);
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

        $('#CreateNewBCMSTermButton').click(function () {
            _createOrEditModal3.open();
        });



        abp.event.on('app.createOrEditBCMSTermModalSaved', function () {
            getBCMSTerms();
        });

        $('#GetBCMSTermsButton').click(function (e) {
            e.preventDefault();
            getBCMSTerms();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getBCMSTerms();
            }
        });


        ///////////////////////////////////////////////////////////////////////////////////////////


        var _$bcResourcesTable = $('#BCResourcesTable');
        var _bcResourcesService = abp.services.app.bCResources;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BCResources.Create'),
            edit: abp.auth.hasPermission('Pages.BCResources.Edit'),
            'delete': abp.auth.hasPermission('Pages.BCResources.Delete')
        };

        var _createOrEditModal4 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BCResources/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCResources/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBCResourceModal'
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

        $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
            var target = $(e.target).attr("href");// activated tab

            if (target == "#tab_direction-7") {
                abp.ui.setBusy();

                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/BCResources/GetResources',
                    dataType: "html",
                    data: { id: target },
                    success: function (data) {
                        abp.ui.clearBusy();

                        if (data && data.trim()) {
                            $("#Resources").html(data);
                            GetBcResourceForm($('div#myTab a.active').attr('id'));
                        } else {
                            $("#Resources").html('<p>No resources available.</p>');
                        }
                    },
                    error: function (xhr, status, error) {
                        abp.ui.clearBusy();
                        abp.notify.error('Failed to load resources');
                        console.error('Resource loading error:', error);
                    }
                });
            }
        });



        var _$bcResourceInformationForm = null;

        // Cache to prevent loading same form multiple times
        var loadedForms = {};

        function GetBcResourceForm(target) {
            const $targetContainer = $("#v-pills-home" + target);

            // Check if form is already loaded for this target
            if (loadedForms[target] && $targetContainer.children().length > 0) {
                console.log('Form already loaded for target:', target);
                return Promise.resolve();
            }

            return $.ajax({
                type: "POST",
                url: abp.appPath + 'App/BCResources/CreateOrEditModal',
                dataType: "html",
                data: { id: target },
                success: function (data) {
                    abp.ui.clearBusy();

                    if (data && data.trim()) {
                        $targetContainer.html(data);

                        // Mark this form as loaded
                        loadedForms[target] = true;

                        // Initialize form validation
                        _$bcResourceInformationForm = $('form[name=BCResourceInformationsForm]');
                        if (_$bcResourceInformationForm.length) {
                            _$bcResourceInformationForm.validate();
                        }

                        // Initialize repeater if element exists
                        const $repeater = $('#kt_repeater_2');
                        if ($repeater.length) {
                            // Remove any existing repeater instance
                            if ($repeater.hasClass('repeater-initialized')) {
                                $repeater.removeData('repeater');
                                $repeater.removeClass('repeater-initialized');
                            }

                            initializeBCResourceRepeater($repeater);
                            $repeater.addClass('repeater-initialized');
                        }
                    } else {
                        $targetContainer.html('<p>No resource form available.</p>');
                    }
                },
                error: function (xhr, status, error) {
                    abp.ui.clearBusy();
                    abp.notify.error('Failed to load resource form');
                    console.error('GetBcResourceForm error:', error);
                }
            });
        }

        // Separate function for repeater initialization
        function initializeBCResourceRepeater($repeater) {
            $repeater.repeater({
                initEmpty: false,
                defaultValues: {
                    'text-input': 'foo'
                },
                show: function () {
                    $(this).find("div[id='ion']").hide();

                    // Update increment numbers when adding new item
                    setTimeout(() => {
                        updateRepeaterIncrements();
                    }, 100);

                    $(this).slideDown();
                },
                hide: function (deleteElement) {
                    // Hide the element instead of removing it to prevent hidden values in form submission
                    $(this).slideUp(deleteElement);

                    // Update increment numbers after hiding
                    setTimeout(() => {
                        updateRepeaterIncrements();
                    }, 100);
                }
            });
        }

        // Helper function to update repeater increment numbers
        function updateRepeaterIncrements() {
            let visibleIndex = 1;
            $('#kt_repeater_2 [data-repeater-item]').each(function () {
                if ($(this).is(':visible')) {
                    $(this).find('span[id="incrementH"]').text(visibleIndex);
                    visibleIndex++;
                }
            });
        }

        var _$bcResourceInformationForm = null;


        $(document).on("click", ".save-button", function () {

            if (!_$bcResourceInformationForm.valid()) {
                return;
            }

            debugger;

            var bcResource = _$bcResourceInformationForm.serializeFormToObject();
            var values = [];
            for (i in bcResource.Repeated) {
                values.push(bcResource.Repeated[i].Title);
            }
            bcResource.Subcategory = values.join(',');
            _bcResourcesService.createOrEdit(
                bcResource
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
            }).always(function () {
            });
        })




        //        var dataTable4 = _$bcResourcesTable.DataTable({
        //            paging: true,
        //            serverSide: true,
        //            processing: true,
        //            bFilter: false,
        //            listAction: {
        //                ajaxFunction: _bcResourcesService.getAll,
        //                inputFilter: function () {
        //                    return {
        //                        filter: $('#BCResourcesTableFilter').val(),
        //                        resourceCategoryFilter: $('#ResourceCategoryFilterId').val(),
        //                        descriptionFilter: $('#DescriptionFilterId').val(),
        //                        subcategoryFilter: $('#SubcategoryFilterId').val(),
        //                        iconFilter: $('#IconFilterId').val(),
        //                        colorFilter: $('#ColorFilterId').val()
        //                    };
        //                }
        //            },
        //            columnDefs: [
        //                //{
        //                //    className: 'control responsive',
        //                //    orderable: false,
        //                //    render: function () {
        //                //        return '';
        //                //    },
        //                //    targets: 0
        //                //},
        //                {
        //                    width: 120,
        //                    targets: 3,
        //                    data: null,
        //                    orderable: false,
        //                    autoWidth: false,
        //                    defaultContent: '',
        //                    rowAction: {
        //                        cssClass: '',
        //                        text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
        //                        items: [
        //                            {
        //                                text: app.localize('Edit'),
        //                                iconStyle: 'far fa-edit mr-2',
        //                                visible: function () {
        //                                    return _permissions.edit;
        //                                },
        //                                action: function (data) {
        //                                    _createOrEditModal4.open({ id: data.record.bcResource.id });
        //                                }
        //                            },
        //                            {
        //                                text: app.localize('Delete'),
        //                                iconStyle: 'far fa-trash-alt mr-2',
        //                                visible: function () {
        //                                    return _permissions.delete;
        //                                },
        //                                action: function (data) {
        //                                    deleteBCResource(data.record.bcResource);
        //                                }
        //                            }]
        //                    }
        //                },
        //                {
        //                    targets: 0,
        //                    data: "bcResource.resourceCategory",
        //                    name: "resourceCategory",
        //                    render: (data, type, row, meta) => {
        //                        return `<a href="#" class="rounded  p-0 m-0 d-flex flex-column w-100 h-100 js-showcase-icon" >

        //<span class="ml-5"><i class="jstree-icon jstree-themeicon ${row.bcResource.icon}  jstree-themeicon-custom mr-2 mt-1" style="color:${row.bcResource.color}" role="presentation"></i>${data}</span>
        //                            </a> `
        //                    }
        //                },

        //                {
        //                    targets: 1,
        //                    data: "bcResource.description",
        //                    name: "description"
        //                },
        //                {
        //                    targets: 2,
        //                    data: "bcResource.subcategory",
        //                    name: "subcategory"
        //                },

        //            ]
        //        });

        function getBCResources() {
            dataTable4.ajax.reload();
        }

        function deleteBCResource(bcResource) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _bcResourcesService.delete({
                            id: bcResource.id
                        }).done(function () {
                            getBCResources(true);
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

        $('#CreateNewBCResourceButton').click(function () {
            _createOrEditModal4.open();
        });



        abp.event.on('app.createOrEditBCResourceModalSaved', function () {
            getBCResources();
        });

        $('#GetBCResourcesButton').click(function (e) {
            e.preventDefault();
            getBCResources();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getBCResources();
            }
        });


        ///////////////////////////////////////////////////////////////////////////////////////////////////////////////




        var _$bcDependenciesTable = $('#BCDependenciesTable');
        var _bcDependenciesService = abp.services.app.bCDependencies;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BCDependencies.Create'),
            edit: abp.auth.hasPermission('Pages.BCDependencies.Edit'),
            'delete': abp.auth.hasPermission('Pages.BCDependencies.Delete')
        };

        var _createOrEditModal5 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BCDependencies/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCDependencies/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBCDependencyModal'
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

        var dataTable5 = _$bcDependenciesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _bcDependenciesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#BCDependenciesTableFilter').val(),
                        dependencyTypeFilter: $('#DependencyTypeFilterId').val(),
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
                                    _createOrEditModal5.open({ id: data.record.bcDependency.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteBCDependency(data.record.bcDependency);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "bcDependency.dependencyType",
                    name: "dependencyType"
                },
                {
                    targets: 1,
                    data: "bcDependency.description",
                    name: "description"
                }
            ]
        });

        function getBCDependencies() {
            dataTable5.ajax.reload();
        }

        function deleteBCDependency(bcDependency) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _bcDependenciesService.delete({
                            id: bcDependency.id
                        }).done(function () {
                            getBCDependencies(true);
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

        $('#CreateNewBCDependencyButton').click(function () {
            _createOrEditModal5.open();
        });



        abp.event.on('app.createOrEditBCDependencyModalSaved', function () {
            getBCDependencies();
        });

        $('#GetBCDependenciesButton').click(function (e) {
            e.preventDefault();
            getBCDependencies();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getBCDependencies();
            }
        });


        //////////////////////////////////////////////////////////////////////////////////////////////



        var _$bcSoftwaresTable = $('#BCSoftwaresTable');
        var _bcSoftwaresService = abp.services.app.bCSoftwares;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.BCSoftwares.Create'),
            edit: abp.auth.hasPermission('Pages.BCSoftwares.Edit'),
            'delete': abp.auth.hasPermission('Pages.BCSoftwares.Delete')
        };

        var _createOrEditModal6 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BCSoftwares/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCSoftwares/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBCSoftwareModal'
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

        var dataTable6 = _$bcSoftwaresTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _bcSoftwaresService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#BCSoftwaresTableFilter').val(),
                        applicationNameFilter: $('#ApplicationNameFilterId').val(),
                        minIsCriticalFilter: $('#MinIsCriticalFilterId').val(),
                        maxIsCriticalFilter: $('#MaxIsCriticalFilterId').val(),
                        vendorSupplierNameFilter: $('#VendorSupplierNameFilterId').val()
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
                                    _createOrEditModal6.open({ id: data.record.bcSoftware.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteBCSoftware(data.record.bcSoftware);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "bcSoftware.applicationName",
                    name: "applicationName"
                },
                {
                    targets: 1,
                    data: "bcSoftware.isCritical",
                    name: "isCritical"
                },
                {
                    targets: 2,
                    data: "vendorSupplierName",
                    name: "vendorFk.supplierName"
                }
            ]
        });

        function getBCSoftwares() {
            dataTable6.ajax.reload();
        }

        function deleteBCSoftware(bcSoftware) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _bcSoftwaresService.delete({
                            id: bcSoftware.id
                        }).done(function () {
                            getBCSoftwares(true);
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

        $('#CreateNewBCSoftwareButton').click(function () {
            _createOrEditModal6.open();
        });



        abp.event.on('app.createOrEditBCSoftwareModalSaved', function () {
            getBCSoftwares();
        });

        $('#GetBCSoftwaresButton').click(function (e) {
            e.preventDefault();
            getBCSoftwares();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getBCSoftwares();
            }
        });


        ///////////////////////////////////////////////////////////////////////////////////////////////



        var _$vendorsTable = $('#VendorsTable');
        var _vendorsService = abp.services.app.vendors;
        var _bcRevoveryStrategiesService = abp.services.app.bCRevoveryStrategies;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.Vendors.Create'),
            edit: abp.auth.hasPermission('Pages.Vendors.Edit'),
            'delete': abp.auth.hasPermission('Pages.Vendors.Delete')
        };

        var _createOrEditModal7 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Vendors/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/Vendors/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditVendorModal'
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

        var dataTable7 = _$vendorsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _vendorsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#VendorsTableFilter').val(),
                        supplierNameFilter: $('#SupplierNameFilterId').val(),
                        servicesFilter: $('#ServicesFilterId').val(),
                        minLocationFilter: $('#MinLocationFilterId').val(),
                        maxLocationFilter: $('#MaxLocationFilterId').val(),
                        minIsCriticalFilter: $('#MinIsCriticalFilterId').val(),
                        maxIsCriticalFilter: $('#MaxIsCriticalFilterId').val(),
                        primaryAddressFilter: $('#PrimaryAddressFilterId').val(),
                        secondaryAddressFilter: $('#SecondaryAddressFilterId').val(),
                        primaryContactPersonFilter: $('#PrimaryContactPersonFilterId').val(),
                        secondaryContactPersonFilter: $('#SecondaryContactPersonFilterId').val(),
                        primaryPhoneFilter: $('#PrimaryPhoneFilterId').val(),
                        secondaryPhoneFilter: $('#SecondaryPhoneFilterId').val(),
                        primaryEmailFilter: $('#PrimaryEmailFilterId').val(),
                        secondaryEmailFilter: $('#SecondaryEmailFilterId').val(),
                        taxIdFilter: $('#TaxIdFilterId').val()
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
                    //  width: 120,
                    targets: 8,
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
                                    _createOrEditModal7.open({ id: data.record.vendor.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteVendor(data.record.vendor);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "vendor.supplierName",
                    name: "supplierName"
                },
                {
                    targets: 1,
                    data: "vendor.services",
                    name: "services"
                },
                {
                    targets: 2,
                    data: "vendor.location",
                    name: "location"
                },
                {
                    targets: 3,
                    data: "vendor.isCritical",
                    name: "isCritical"
                },
                {
                    targets: 4,
                    data: "vendor.primaryAddress",
                    name: "primaryAddress"
                },
                //{
                //	targets: 7,
                //	 data: "vendor.secondaryAddress",
                //	 name: "secondaryAddress"   
                //},
                {
                    targets: 5,
                    data: "vendor.primaryContactPerson",
                    name: "primaryContactPerson"
                },
                //{
                //	targets: 9,
                //	 data: "vendor.secondaryContactPerson",
                //	 name: "secondaryContactPerson"   
                //},
                {
                    targets: 6,
                    data: "vendor.primaryPhone",
                    name: "primaryPhone"
                },
                //{
                //	targets: 11,
                //	 data: "vendor.secondaryPhone",
                //	 name: "secondaryPhone"   
                //},
                {
                    targets: 7,
                    data: "vendor.primaryEmail",
                    name: "primaryEmail"
                },
                //{
                //	targets: 13,
                //	 data: "vendor.secondaryEmail",
                //	 name: "secondaryEmail"   
                //},
                //{
                //	targets: 14,
                //	 data: "vendor.taxId",
                //	 name: "taxId"   
                //}
            ]
        });

        function getVendors() {
            dataTable7.ajax.reload();
        }

        function deleteVendor(vendor) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _vendorsService.delete({
                            id: vendor.id
                        }).done(function () {
                            getVendors(true);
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

        $('#CreateNewVendorButton').click(function () {
            _createOrEditModal7.open();
        });



        abp.event.on('app.createOrEditVendorModalSaved', function () {
            getVendors();
        });

        $('#GetVendorsButton').click(function (e) {
            e.preventDefault();
            getVendors();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getVendors();
            }
        });

        $(document).on('shown.bs.tab', 'a[data-toggle="pill"]', function (e) {
            var target = $(e.target).attr("id");// activated tab

            // Clear all other pill tabs first
            loadedForms = {};
            $('[id^="v-pills-home"]:not(#v-pills-home' + target + ')').empty();

            // Now load content for the current tab using the improved function
            GetBcResourceForm(target);
        });





        // BCRevoveryStrategies Implementation
        var _$bcRevoveryStrategiesTable = $('#BCRevoveryStrategiesTable');

        var _recoveryStrategiesPermissions = {
            create: abp.auth.hasPermission('Pages.BCRevoveryStrategies.Create'),
            edit: abp.auth.hasPermission('Pages.BCRevoveryStrategies.Edit'),
            'delete': abp.auth.hasPermission('Pages.BCRevoveryStrategies.Delete')
        };

        var _recoveryStrategiesCreateOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/BCRevoveryStrategies/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/BCRevoveryStrategies/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditBCRevoveryStrategyModal'
        });

        var bcRevoveryStrategiesDataTable = _$bcRevoveryStrategiesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,
            listAction: {
                ajaxFunction: _bcRevoveryStrategiesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#BCRevoveryStrategiesTableFilter').val(),
                        titleFilter: $('#RecoveryStrategyTitleFilterId').val(),
                        categoryFilter: $('#RecoveryStrategyCategoryFilterId').val(),
                        descriptionFilter: $('#RecoveryStrategyDescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [

                {
                    //   width: 120,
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
                                visible: function () {
                                    return _recoveryStrategiesPermissions.edit;
                                },
                                action: function (data) {
                                    _recoveryStrategiesCreateOrEditModal.open({ id: data.record.bcRevoveryStrategy.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _recoveryStrategiesPermissions.delete;
                                },
                                action: function (data) {
                                    deleteBCRevoveryStrategy(data.record.bcRevoveryStrategy);
                                }
                            }
                        ]
                    }
                },
                {
                    targets: 0,
                    data: "bcRevoveryStrategy.category",
                    name: "category",
                    render: function (data, type, row, meta) {
                        if (data === null || data === undefined) {
                            return '';
                        }
                        switch (data) {
                            case 1: return 'Prevention';
                            case 2: return 'Response';
                            case 3: return 'Recovery';
                            case 4: return 'Other';
                            default: return '';
                        }
                    }
                },

                {
                    targets: 1,
                    data: "bcRevoveryStrategy.title",
                    name: "title"
                },
                {
                    targets: 2,
                    data: "bcRevoveryStrategy.description",
                    name: "description"
                }
            ]
        });

        function getBCRevoveryStrategies() {
            bcRevoveryStrategiesDataTable.ajax.reload();
        }

        function deleteBCRevoveryStrategy(bcRevoveryStrategy) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _bcRevoveryStrategiesService.delete({
                            id: bcRevoveryStrategy.id
                        }).done(function () {
                            getBCRevoveryStrategies(true);
                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                        });
                    }
                }
            );
        }
        abp.event.on('app.createOrEditBCRevoveryStrategyModalSaved', function () {
            getBCRevoveryStrategies();
        });

        $('#CreateNewBCRevoveryStrategyButton').click(function () {
            _recoveryStrategiesCreateOrEditModal.open();
        });

        $('#GetBCRevoveryStrategiesButton').click(function (e) {
            e.preventDefault();
            getBCRevoveryStrategies();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getBCRevoveryStrategies();
            }
        });

        //_recoveryStrategiesCreateOrEditModal.onResult(function () {
        //    getBCRevoveryStrategies();
        //});



        //  Difficulty Type

        var _$difficultyTypesTable = $('#DifficultyTypesTable');
        var _difficultyTypesService = abp.services.app.difficultyTypes;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.DifficultyTypes.Create'),
            edit: abp.auth.hasPermission('Pages.DifficultyTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.DifficultyTypes.Delete')
        };

        var _createOrEditModal8 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/DifficultyTypes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/DifficultyTypes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditDifficultyTypeModal'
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

        var dataTable8 = _$difficultyTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _difficultyTypesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#DifficultyTypesTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [

                {
                    //  width: 120,
                    targets: 2,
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
                                    _createOrEditModal8.open({ id: data.record.difficultyType.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteDifficultyType(data.record.difficultyType);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "difficultyType.title",
                    name: "title"
                },
                {
                    targets: 1,
                    data: "difficultyType.description",
                    name: "description"
                }
            ]
        });

        function getDifficultyTypes() {
            dataTable8.ajax.reload();
        }

        function deleteDifficultyType(difficultyType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _difficultyTypesService.delete({
                            id: difficultyType.id
                        }).done(function () {
                            getDifficultyTypes(true);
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

        $('#CreateNewDifficultyTypeButton').click(function () {
            _createOrEditModal8.open();
        });



        abp.event.on('app.createOrEditDifficultyTypeModalSaved', function () {
            getDifficultyTypes();
        });

        $('#GetDifficultyTypesButton').click(function (e) {
            e.preventDefault();
            getDifficultyTypes();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getDifficultyTypes();
            }
        });



        // ExerciseType




        var _$exerciseTypesTable = $('#ExerciseTypesTable');
        var _exerciseTypesService = abp.services.app.exerciseTypes;
        var _entityTypeFullName = 'GRC.BCM.ExerciseType';

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.ExerciseTypes.Create'),
            edit: abp.auth.hasPermission('Pages.ExerciseTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.ExerciseTypes.Delete')
        };

        var _createOrEditModal9 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/ExerciseTypes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ExerciseTypes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditExerciseTypeModal'
        });



        var _entityTypeHistoryModal = app.modals.EntityTypeHistoryModal.create();
        function entityHistoryIsEnabled() {
            return abp.auth.hasPermission('Pages.Administration.AuditLogs') &&
                abp.custom.EntityHistory &&
                abp.custom.EntityHistory.IsEnabled &&
                _.filter(abp.custom.EntityHistory.EnabledEntities, entityType => entityType === _entityTypeFullName).length === 1;
        }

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

        var dataTable9 = _$exerciseTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            listAction: {
                ajaxFunction: _exerciseTypesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#ExerciseTypesTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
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
                    // width: 120,
                    targets: 2,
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
                                    _createOrEditModal9.open({ id: data.record.exerciseType.id });
                                }
                            },
                            {
                                text: app.localize('History'),
                                iconStyle: 'fas fa-history mr-2',
                                visible: function () {
                                    return entityHistoryIsEnabled();
                                },
                                action: function (data) {
                                    _entityTypeHistoryModal.open({
                                        entityTypeFullName: _entityTypeFullName,
                                        entityId: data.record.exerciseType.id
                                    });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteExerciseType(data.record.exerciseType);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "exerciseType.title",
                    name: "title"
                },
                {
                    targets: 1,
                    data: "exerciseType.description",
                    name: "description"
                }
            ]
        });

        function getExerciseTypes() {
            dataTable.ajax.reload();
        }

        function deleteExerciseType(exerciseType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _exerciseTypesService.delete({
                            id: exerciseType.id
                        }).done(function () {
                            getExerciseTypes(true);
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

        $('#CreateNewExerciseTypeButton').click(function () {
            _createOrEditModal9.open();
        });



        abp.event.on('app.createOrEditExerciseTypeModalSaved', function () {
            getExerciseTypes();
        });

        $('#GetExerciseTypesButton').click(function (e) {
            e.preventDefault();
            getExerciseTypes();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getExerciseTypes();
            }
        });




    });
})();

