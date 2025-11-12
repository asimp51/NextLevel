ï»¿(function () {
    $(function () {

        var _$riskTypesTable = $('#RiskTypesTable');
        var _riskTypesService = abp.services.app.riskTypes;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.RiskTypes.Create'),
            edit: abp.auth.hasPermission('Pages.RiskTypes.Edit'),
            'delete': abp.auth.hasPermission('Pages.RiskTypes.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskTypes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskTypes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditRiskTypeModal'
        });

        var _viewRiskTypeModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskTypes/ViewriskTypeModal',
            modalClass: 'ViewRiskTypeModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$riskTypesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _riskTypesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#RiskTypesTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    //  width: 120,
                    targets: 1,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            //{
                            //    text: app.localize('View'),
                            //    action: function (data) {
                            //        _viewRiskTypeModal.open({ id: data.record.riskType.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.riskType.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteRiskType(data.record.riskType);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "riskType.title",
                    name: "title"
                },
                //{
                //    targets: 2,
                //    data: "riskType.description",
                //    name: "description"
                //}
            ]
        });

        function getRiskTypes() {
            dataTable.ajax.reload();
        }

        function deleteRiskType(riskType) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _riskTypesService.delete({
                            id: riskType.id
                        }).done(function () {
                            getRiskTypes(true);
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

        $('#CreateNewRiskTypeButton').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _riskTypesService
                .getRiskTypesToExcel({
                    filter: $('#RiskTypesTableFilter').val(),
                    titleFilter: $('#TitleFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRiskTypeModalSaved', function () {
            getRiskTypes();
        });

        $('#GetRiskTypesButton').click(function (e) {
            e.preventDefault();
            getRiskTypes();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getRiskTypes();
            }
        });
        ///////////////////////////////////////////////////////// Document Type//////////////////////////////////////



        var _$riskImpactsTable = $('#RiskImpactsTable');
        var _riskImpactsService = abp.services.app.riskImpacts;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.RiskImpacts.Create'),
            edit: abp.auth.hasPermission('Pages.RiskImpacts.Edit'),
            'delete': abp.auth.hasPermission('Pages.RiskImpacts.Delete')
        };

        var _createOrEditModal1 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskImpacts/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskImpacts/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditRiskImpactModal'
        });

        var _viewRiskImpactModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskImpacts/ViewriskImpactModal',
            modalClass: 'ViewRiskImpactModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable1 = _$riskImpactsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _riskImpactsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#RiskImpactsTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    // width: 120,
                    targets: 1,

                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            //{
                            //    text: app.localize('View'),
                            //    action: function (data) {
                            //        _viewRiskImpactModal.open({ id: data.record.riskImpact.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal1.open({ id: data.record.riskImpact.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteRiskImpact(data.record.riskImpact);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "riskImpact.title",
                    name: "title"
                },
                //{
                //    targets: 2,
                //    data: "riskImpact.description",
                //    name: "description"
                //}
            ]
        });

        function getRiskImpacts() {
            dataTable1.ajax.reload();
        }

        function deleteRiskImpact(riskImpact) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _riskImpactsService.delete({
                            id: riskImpact.id
                        }).done(function () {
                            getRiskImpacts(true);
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

        $('#CreateNewRiskImpactButton').click(function () {
            _createOrEditModal1.open();
        });

        $('#ExportToExcelButton').click(function () {
            _riskImpactsService
                .getRiskImpactsToExcel({
                    filter: $('#RiskImpactsTableFilter').val(),
                    titleFilter: $('#TitleFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRiskImpactModalSaved', function () {
            getRiskImpacts();
        });

        $('#GetRiskImpactsButton').click(function (e) {
            e.preventDefault();
            getRiskImpacts();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getRiskImpacts();
            }
        });


        //////////////////////////////// Risk Matrix/////////////////////////
        var _$riskMatrixesTable = $('#RiskMatrixesTable');
        var _riskMatrixesService = abp.services.app.riskMatrixes;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.RiskMatrixes.Create'),
            edit: abp.auth.hasPermission('Pages.RiskMatrixes.Edit'),
            'delete': abp.auth.hasPermission('Pages.RiskMatrixes.Delete')
        };

        var _createOrEditModal2 = new app.FullScreenModalManager({
            viewUrl: abp.appPath + 'App/RiskMatrixes/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskMatrixes/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditRiskMatrixModal'
        });

        var _viewRiskMatrixModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskMatrixes/ViewriskMatrixModal',
            modalClass: 'ViewRiskMatrixModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable2 = _$riskMatrixesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _riskMatrixesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#RiskMatrixesTableFilter').val(),
                        nameFilter: $('#NameFilterId').val(),
                        isDefaultFilter: $('#IsDefaultFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    //  width: 120,
                    targets: 3,
                    data: null,
                    orderable: false,
                    autoWidth: false,
                    defaultContent: '',
                    rowAction: {
                        cssClass: '',
                        text: '<i class="fal fa-ellipsis-v btnfont"></i> <span class="caret"></span>',
                        items: [
                            //{
                            //    text: app.localize('View'),
                            //    action: function (data) {
                            //        _viewRiskMatrixModal.open({ id: data.record.riskMatrix.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    //  window.location = "/App/RiskMatrixes/CreateOrEdit/" + data.record.riskMatrix.id;

                                    _createOrEditModal2.open({ id: data.record.riskMatrix.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteRiskMatrix(data.record.riskMatrix);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "riskMatrix.name",
                    name: "name"
                },
                {
                    targets: 1,
                    sortable:false,
                    data: "userName",
                    render: function (userName3, type, row, meta) {
                        var $container = $("<span/>");
                        var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + row.riskMatrix.creatorUserId;

                        if (profilePicture) {
                            var $link = $("<a/>").attr("href", profilePicture).attr("target", "_blank");
                            var $img = $("<img/>")
                                .addClass("profile-image-sm rounded-circle")
                                .attr("src", profilePicture);

                            $link.append($img);
                            $container.append($link);
                        }

                        $container.append(userName3);
                        return $container[0].outerHTML;
                    }
                },
                {
                    targets: 2,
                    data: "riskMatrix.creationTime",
                    name: "creationTime",
                    render: function (creationTime) {
                        return moment(creationTime).format('L');
                    }
                },

                //        {
                //            targets: 2,
                //            data: "riskMatrix.isDefault",
                //            name: "isDefault",
                //            render: (data, type, row, meta) => {
                //                if (data) {
                //                    return `  <div class="custom-control custom-switch">
                //    <input id='s${row.riskMatrix.id}' class="custom-control-input" value="false" type="checkbox" name="IsDefault1" checked=\"checked\")>

                //    <label class="custom-control-label" for='s${row.riskMatrix.id}'></label>
                //</div>`
                //                }
                //                else {
                //                    return `  <div class="custom-control custom-switch">
                //    <input id='s${row.riskMatrix.id}' class="custom-control-input" value="false" type="checkbox" name="IsDefault1" )>

                //    <label class="custom-control-label" for='s${row.riskMatrix.id}'></label>
                //</div>`
                //                }


                //            }

                //        }
            ]
        });

        function getRiskMatrixes() {
            dataTable2.ajax.reload();
        }

        $(document).on('change', "input[name='IsDefault1']", function (event, state) {
            var id = this.id
            id = id.substring(1);
            if (event.target.checked) {

                abp.event.trigger('app.UpdateStatus', {
                    id: id,
                    IsDefault: true
                });

            }
            //else {

            //    abp.event.trigger('app.UpdateStatus', {
            //        id: id,
            //        isDeafult: false,
            //    });
            //}
        })


        abp.event.on('app.UpdateStatus', function (data) {
            UpdateStatus(data);
        });


        function UpdateStatus(data) {

            _riskMatrixesService.updateStatus({

                id: data.id,
                IsDefault: data.IsDefault
            }).done(function (data) {
                debugger;
                getRiskMatrixes(true);

            })

        }

        function deleteRiskMatrix(riskMatrix) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _riskMatrixesService.delete({
                            id: riskMatrix.id
                        }).done(function () {
                            getRiskMatrixes(true);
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

        $('#CreateNewRiskMatrixButton').click(function () {
            _createOrEditModal2.open();
        });

        $('#ExportToExcelButton').click(function () {
            _riskMatrixesService
                .getRiskMatrixesToExcel({
                    filter: $('#RiskMatrixesTableFilter').val(),
                    nameFilter: $('#NameFilterId').val(),
                    isDefaultFilter: $('#IsDefaultFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRiskMatrixModalSaved', function () {
            getRiskMatrixes();
        });

        $('#GetRiskMatrixesButton').click(function (e) {
            e.preventDefault();
            getRiskMatrixes();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getRiskMatrixes();
            }
        });




        //////////////////////////////////////////////// Risk Change Reason ////////////////////////////////////////////


        var _$riskChangeReasonsTable = $('#RiskChangeReasonsTable');
        var _riskChangeReasonsService = abp.services.app.riskChangeReasons;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.RiskChangeReasons.Create'),
            edit: abp.auth.hasPermission('Pages.RiskChangeReasons.Edit'),
            'delete': abp.auth.hasPermission('Pages.RiskChangeReasons.Delete')
        };

        var _createOrEditModal3 = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskChangeReasons/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskChangeReasons/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditRiskChangeReasonModal'
        });

        var _viewRiskChangeReasonModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskChangeReasons/ViewriskChangeReasonModal',
            modalClass: 'ViewRiskChangeReasonModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable3 = _$riskChangeReasonsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _riskChangeReasonsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#RiskChangeReasonsTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val()
                    };
                }
            },
            columnDefs: [
                {
                    width: 120,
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
                                text: app.localize('View'),
                                action: function (data) {
                                    _viewRiskChangeReasonModal.open({ id: data.record.riskChangeReason.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal3.open({ id: data.record.riskChangeReason.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteRiskChangeReason(data.record.riskChangeReason);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "riskChangeReason.title",
                    name: "title"
                },

            ]
        });

        function getRiskChangeReasons() {
            dataTable3.ajax.reload();
        }

        function deleteRiskChangeReason(riskChangeReason) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _riskChangeReasonsService.delete({
                            id: riskChangeReason.id
                        }).done(function () {
                            getRiskChangeReasons(true);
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

        $('#CreateNewRiskChangeReasonButton').click(function () {
            _createOrEditModal3.open();
        });

        $('#ExportToExcelButton').click(function () {
            _riskChangeReasonsService
                .getRiskChangeReasonsToExcel({
                    filter: $('#RiskChangeReasonsTableFilter').val(),
                    titleFilter: $('#TitleFilterId').val(),
                    descriptionFilter: $('#DescriptionFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditRiskChangeReasonModalSaved', function () {
            getRiskChangeReasons();
        });

        $('#GetRiskChangeReasonsButton').click(function (e) {
            e.preventDefault();
            getRiskChangeReasons();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getRiskChangeReasons();
            }
        });



        /////////////////////////////////////////// Estemated Loss Value /////////////////////////////



        var _$estimatedLossValuesTable = $('#EstimatedLossValuesTable');
        var _estimatedLossValuesService = abp.services.app.estimatedLossValues;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.EstimatedLossValues.Create'),
            edit: abp.auth.hasPermission('Pages.EstimatedLossValues.Edit'),
            'delete': abp.auth.hasPermission('Pages.EstimatedLossValues.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/EstimatedLossValues/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/EstimatedLossValues/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditEstimatedLossValueModal'
        });


        var _viewEstimatedLossValueModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/EstimatedLossValues/ViewestimatedLossValueModal',
            modalClass: 'ViewEstimatedLossValueModal'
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

        var dataTable4 = _$estimatedLossValuesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _estimatedLossValuesService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#EstimatedLossValuesTableFilter').val(),
                        titleFilter: $('#TitleFilterId').val(),
                        descriptionFilter: $('#DescriptionFilterId').val(),
                        minAmountFilter: $('#MinAmountFilterId').val(),
                        maxAmountFilter: $('#MaxAmountFilterId').val()
                    };
                }
            },
            columnDefs: [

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
                            //{
                            //    text: app.localize('View'),
                            //    iconStyle: 'far fa-eye mr-2',
                            //    action: function (data) {
                            //        _viewEstimatedLossValueModal.open({ id: data.record.estimatedLossValue.id });
                            //    }
                            //},
                            {
                                text: app.localize('Edit'),
                                iconStyle: 'far fa-edit mr-2',
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.estimatedLossValue.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                iconStyle: 'far fa-trash-alt mr-2',
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteEstimatedLossValue(data.record.estimatedLossValue);
                                }
                            }]
                    }
                },
                {
                    targets: 0,
                    data: "estimatedLossValue.title",
                    name: "title"
                },
                {
                    targets: 1,
                    data: "estimatedLossValue.description",
                    name: "description"
                },
                //{
                //    targets: 2,
                //    data: "estimatedLossValue.amount",
                //    name: "amount"
                //}
            ]
        });

        function getEstimatedLossValues() {
            dataTable4.ajax.reload();
        }

        function deleteEstimatedLossValue(estimatedLossValue) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _estimatedLossValuesService.delete({
                            id: estimatedLossValue.id
                        }).done(function () {
                            getEstimatedLossValues(true);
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

        $('#CreateNewEstimatedLossValueButton').click(function () {
            _createOrEditModal.open();
        });



        abp.event.on('app.createOrEditEstimatedLossValueModalSaved', function () {
            getEstimatedLossValues();
        });

        $('#GetEstimatedLossValuesButton').click(function (e) {
            e.preventDefault();
            getEstimatedLossValues();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getEstimatedLossValues();
            }
        });
    });
})();
