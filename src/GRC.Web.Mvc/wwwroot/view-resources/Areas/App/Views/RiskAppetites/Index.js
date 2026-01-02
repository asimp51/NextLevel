(function () {
    $(function () {
        debugger;
        GetRiskType($('#organizationUnitId').val())

        var _$riskAppetitesTable = $('#RiskAppetitesTable');
        var _riskAppetitesService = abp.services.app.riskAppetites;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.RiskAppetites.Create'),
            edit: abp.auth.hasPermission('Pages.RiskAppetites.Edit'),
            'delete': abp.auth.hasPermission('Pages.RiskAppetites.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskAppetites/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskAppetites/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditRiskAppetiteModal'
        });


        var _viewRiskAppetiteModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/RiskAppetites/ViewriskAppetiteModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskAppetites/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditRiskAppetiteModal'
        });
        $(document).on('dblclick', '.radio1', function () {
            debugger;
            if (this.checked) {
                $(this).prop('checked', false);
            }
        });

        $(document).on('click', '.radio1', function () {
            debugger;
            _viewRiskAppetiteModal.open({ Typeid: $('div#myTab  a.active').attr('id'), AppetiteId: this.value });

            // OpenAppetite($('div#myTab  a.active').attr('id'),this.id)

        });


        $(document).on('shown.bs.tab', 'a[data-toggle="pill"]', function (e) {
            var target = $(e.target).attr("id") // activated tab
            $("#riskTypeId").val(target)
            GetAppetite(target)

        });

        $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
            var target = $(e.target).attr("href") // activated tab
            debugger;
            if (target == "#tab_direction-5") {
                abp.ui.setBusy();
                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/RiskAppetites/RiskSummery',
                    dataType: "html",
                    data: { IsContainer: true },
                    //  async: false,
                    success: function (data) {
                        debugger
                        abp.ui.clearBusy();
                        $("#Statement").html("");
                        $("#Hub").html("");
                        $("#Statement").html(data);


                    },
                    error: function (data) {

                    },
                });

            }
            else if (target == "#tab_direction-3") {
                abp.ui.setBusy();
                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/RiskAppetites/GetStrategyHub',
                    dataType: "html",
                    data: { Id: $('#organizationUnitId').val() },
                    // async: false,
                    success: function (data) {
                        debugger
                        abp.ui.clearBusy();
                        $("#Hub").html("");
                        $("#Statement").html("");
                        $("#Hub").html(data);


                    },
                    error: function (data) {

                    },
                });

            }

            else if (target == "#tab_direction-3") {
                abp.ui.setBusy();
                $.ajax({
                    type: "POST",
                    url: abp.appPath + 'App/RiskAppetites/GetStrategyHub',
                    dataType: "html",
                    data: { Id: $('#organizationUnitId').val() },
                    // async: false,
                    success: function (data) {
                        debugger
                        abp.ui.clearBusy();
                        $("#Hub").html("");
                        $("#Statement").html("");
                        $("#Hub").html(data);


                    },
                    error: function (data) {

                    },
                });

            }
            else if (target == "#tab_direction-7") {
                // ER Escalation Protocol tab - data is loaded via partial view JavaScript
                // Trigger reload if needed
                if (typeof EREscalationProtocol !== 'undefined') {
                    EREscalationProtocol.loadData();
                }
            }


        });

        $('#organizationUnitId').on('change', function (e) {
            var id = this.value;

            GetRiskType(id);

        });
        function GetRiskType(id) {
            debugger;
            abp.ui.setBusy();
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/RiskAppetites/RiskType',
                dataType: "html",
                data: { Id: id },
                async: false,
                success: function (data) {
                    debugger
                    abp.ui.clearBusy();
                    $("#Appetite").html("");
                    $("#Appetite").html(data);

                    GetAppetite($('div#myTab  a.active').attr('id'))


                },
                error: function (data) {

                },
            });
        }

        function OpenAppetite(tid, aid) {
            debugger;
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/RiskAppetites/ViewRiskAppetiteModal',
                dataType: "html",
                data: { Typeid: tid, AppetiteId: aid },
                async: false,
                success: function (data) {
                    debugger

                    $("#Q" + tid).html("");
                    $("#Q" + tid).html(data);


                },
                error: function (data) {

                },
            });
        }

        function GetAppetite(id) {
            debugger;
            $.ajax({
                type: "POST",
                url: abp.appPath + 'App/RiskAppetites/GetRiskAppetite',
                dataType: "html",
                data: { AppetiteId: id },
                async: false,
                success: function (data) {
                    debugger

                    $("#Q" + id).html("");
                    $("#Q" + id).html(data);


                },
                error: function (data) {

                },
            });
        }
        function save() {
            if (!_$riskAppetiteInformationForm.valid()) {
                return;
            }


            var riskAppetite = _$riskAppetiteInformationForm.serializeFormToObject();

            abp.ui.setBusy();
            _riskAppetitesService.createOrEdit(
                riskAppetite
            ).done(function () {
                abp.notify.info(app.localize('SavedSuccessfully'));
            }).always(function () {
                abp.ui.clearBusy();
            });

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




        //var dataTable = _$riskAppetitesTable.DataTable({
        //    paging: true,
        //    serverSide: true,
        //    processing: true,
        //    listAction: {
        //        ajaxFunction: _riskAppetitesService.getAll,
        //        inputFilter: function () {
        //            return {
        //                filter: $('#RiskAppetitesTableFilter').val(),
        //                minAppetiteIdFilter: $('#MinAppetiteIdFilterId').val(),
        //                maxAppetiteIdFilter: $('#MaxAppetiteIdFilterId').val(),
        //                qualitativeFilter: $('#QualitativeFilterId').val(),
        //                quantitativeFilter: $('#QuantitativeFilterId').val(),
        //                customFilter: $('#CustomFilterId').val(),
        //                minSelectedIdFilter: $('#MinSelectedIdFilterId').val(),
        //                maxSelectedIdFilter: $('#MaxSelectedIdFilterId').val(),
        //                minSliderValueFilter: $('#MinSliderValueFilterId').val(),
        //                maxSliderValueFilter: $('#MaxSliderValueFilterId').val(),
        //                riskTypeTitleFilter: $('#RiskTypeTitleFilterId').val()
        //            };
        //        }
        //    },
        //    columnDefs: [
        //        {
        //            className: 'control responsive',
        //            orderable: false,
        //            render: function () {
        //                return '';
        //            },
        //            targets: 0
        //        },
        //        {
        //            width: 120,
        //            targets: 1,
        //            data: null,
        //            orderable: false,
        //            autoWidth: false,
        //            defaultContent: '',
        //            rowAction: {
        //                cssClass: 'btn btn-brand dropdown-toggle',
        //                text: '<i class="fa fa-cog"></i> ' + app.localize('Actions') + ' <span class="caret"></span>',
        //                items: [
        //                    {
        //                        text: app.localize('View'),
        //                        iconStyle: 'far fa-eye mr-2',
        //                        action: function (data) {
        //                            _viewRiskAppetiteModal.open({ id: data.record.riskAppetite.id });
        //                        }
        //                    },
        //                    {
        //                        text: app.localize('Edit'),
        //                        iconStyle: 'far fa-edit mr-2',
        //                        visible: function () {
        //                            return _permissions.edit;
        //                        },
        //                        action: function (data) {
        //                            _createOrEditModal.open({ id: data.record.riskAppetite.id });
        //                        }
        //                    },
        //                    {
        //                        text: app.localize('Delete'),
        //                        iconStyle: 'far fa-trash-alt mr-2',
        //                        visible: function () {
        //                            return _permissions.delete;
        //                        },
        //                        action: function (data) {
        //                            deleteRiskAppetite(data.record.riskAppetite);
        //                        }
        //                    }]
        //            }
        //        },
        //        {
        //            targets: 2,
        //            data: "riskAppetite.appetiteId",
        //            name: "appetiteId"
        //        },
        //        {
        //            targets: 3,
        //            data: "riskAppetite.qualitative",
        //            name: "qualitative"
        //        },
        //        {
        //            targets: 4,
        //            data: "riskAppetite.quantitative",
        //            name: "quantitative"
        //        },
        //        {
        //            targets: 5,
        //            data: "riskAppetite.custom",
        //            name: "custom"
        //        },
        //        {
        //            targets: 6,
        //            data: "riskAppetite.selectedId",
        //            name: "selectedId"
        //        },
        //        {
        //            targets: 7,
        //            data: "riskAppetite.sliderValue",
        //            name: "sliderValue"
        //        },
        //        {
        //            targets: 8,
        //            data: "riskTypeTitle",
        //            name: "riskTypeFk.title"
        //        }
        //    ]
        //});

        //function getRiskAppetites() {
        //    dataTable.ajax.reload();
        //}

        //function deleteRiskAppetite(riskAppetite) {
        //    abp.message.confirm(
        //        '',
        //        app.localize('AreYouSure'),
        //        function (isConfirmed) {
        //            if (isConfirmed) {
        //                _riskAppetitesService.delete({
        //                    id: riskAppetite.id
        //                }).done(function () {
        //                    getRiskAppetites(true);
        //                    abp.notify.success(app.localize('SuccessfullyDeleted'));
        //                });
        //            }
        //        }
        //    );
        //}

        //$('#ShowAdvancedFiltersSpan').click(function () {
        //    $('#ShowAdvancedFiltersSpan').hide();
        //    $('#HideAdvancedFiltersSpan').show();
        //    $('#AdvacedAuditFiltersArea').slideDown();
        //});

        //$('#HideAdvancedFiltersSpan').click(function () {
        //    $('#HideAdvancedFiltersSpan').hide();
        //    $('#ShowAdvancedFiltersSpan').show();
        //    $('#AdvacedAuditFiltersArea').slideUp();
        //});

        //$('#CreateNewRiskAppetiteButton').click(function () {
        //    _createOrEditModal.open();
        //});

        //$('#ExportToExcelButton').click(function () {
        //    _riskAppetitesService
        //        .getRiskAppetitesToExcel({
        //            filter: $('#RiskAppetitesTableFilter').val(),
        //            minAppetiteIdFilter: $('#MinAppetiteIdFilterId').val(),
        //            maxAppetiteIdFilter: $('#MaxAppetiteIdFilterId').val(),
        //            qualitativeFilter: $('#QualitativeFilterId').val(),
        //            quantitativeFilter: $('#QuantitativeFilterId').val(),
        //            customFilter: $('#CustomFilterId').val(),
        //            minSelectedIdFilter: $('#MinSelectedIdFilterId').val(),
        //            maxSelectedIdFilter: $('#MaxSelectedIdFilterId').val(),
        //            minSliderValueFilter: $('#MinSliderValueFilterId').val(),
        //            maxSliderValueFilter: $('#MaxSliderValueFilterId').val(),
        //            riskTypeTitleFilter: $('#RiskTypeTitleFilterId').val()
        //        })
        //        .done(function (result) {
        //            app.downloadTempFile(result);
        //        });
        //});

        //abp.event.on('app.createOrEditRiskAppetiteModalSaved', function (data) {
        //    GetAppetite(data.id)
        //});

        //$('#GetRiskAppetitesButton').click(function (e) {
        //    e.preventDefault();
        //    getRiskAppetites();
        //});

        //$(document).keypress(function (e) {
        //    if (e.which === 13) {
        //        getRiskAppetites();
        //    }
        //});


        //////////////////////////////// Risk Appetite/////////////////////////
        var _riskMatrixesService = abp.services.app.riskMatrixes;

        var _$riskAppetitesTable = $('#RiskAppetiteTable');

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.RiskMatrixes.Create'),
            edit: abp.auth.hasPermission('Pages.RiskMatrixes.Edit'),
            'delete': abp.auth.hasPermission('Pages.RiskMatrixes.Delete')
        };

        var _createOrEditModal12 = new app.FullScreenModalManager({
            viewUrl: abp.appPath + 'App/RiskMatrixes/CreateOrEditModal1',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/RiskMatrixes/_CreateOrEditModal1.js',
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

        var dataTable12 = _$riskAppetitesTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _riskMatrixesService.getAllAppetite,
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

                                    _createOrEditModal12.open({ id: data.record.riskMatrix.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteRiskAppetite(data.record.riskMatrix);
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
                    data: "userName",
                    sortable: false,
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

        function getRiskAppetite() {
            dataTable12.ajax.reload();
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
                getRiskAppetite(true);

            })

        }

        function deleteRiskAppetite(riskMatrix) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _riskMatrixesService.delete({
                            id: riskMatrix.id
                        }).done(function () {
                            getRiskAppetite(true);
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

        $('#CreateNewRiskAppetiteButton').click(function () {
            _createOrEditModal12.open();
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

        abp.event.on('app.createOrEditRiskAppetiteModalSaved', function () {
            getRiskAppetite();
        });

        $('#GetRiskMatrixesButton').click(function (e) {
            e.preventDefault();
            getRiskAppetite();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getRiskAppetite();
            }
        });








        // ===== ER Escalation Protocol Section =====
        var _erGatewayService = abp.services.app.eRGatewaies;
        var _riskTypeService = abp.services.app.riskTypes;
        var categoryIndex = 0;

        window.EREscalationProtocol = {
            init: function () {
                this.bindEvents();
                this.loadData();
            },

            bindEvents: function () {
                var self = this;

                // Add General Category
                $('#addGeneralCategory').on('click', function () {
                    self.addGeneralCategory('', []);
                });

                // Save General Categories
                $('#saveGeneralCategories').on('click', function () {
                    self.saveGeneralCategories();
                });

                // Save Category-Specific Triggers
                $('#saveCategorySpecific').on('click', function () {
                    self.saveCategorySpecific();
                });

                // Delegated events for dynamic elements
                $(document).on('click', '.remove-category', function () {
                    $(this).closest('.general-category-item').fadeOut(300, function () {
                        $(this).remove();
                    });
                });

                $(document).on('click', '.add-trigger', function () {
                    var container = $(this).closest('.general-category-item').find('.triggers-container');
                    self.addTrigger(container, '');
                });

                $(document).on('click', '.remove-trigger', function () {
                    $(this).closest('.trigger-item').fadeOut(300, function () {
                        $(this).remove();
                    });
                });

                $(document).on('click', '.add-escalation-trigger', function () {
                    var container = $(this).closest('.risk-type-item').find('.escalation-triggers-container');
                    self.addEscalationTrigger(container, '');
                });

                $(document).on('click', '.remove-escalation-trigger', function () {
                    $(this).closest('.escalation-trigger-item').fadeOut(300, function () {
                        $(this).remove();
                    });
                });
            },

            loadData: function () {
                var self = this;
                var orgUnitId = $('#organizationUnitId').val();

                if (!orgUnitId) {
                    abp.message.warn('Please select an organization first.');
                    return;
                }

                abp.ui.setBusy();

                // Initialize templates first, then load data
                $.when(
                    _erGatewayService.initializeTemplateIfNeeded(parseInt(orgUnitId)),
                    _riskTypeService.initializeRiskTypeEscalationTemplates(parseInt(orgUnitId))
                ).done(function () {
                    // Now load the data
                    $.when(
                        _erGatewayService.getByOrganizationUnitId(parseInt(orgUnitId)),
                        _riskTypeService.getRiskTypesWithEscalationTriggers(parseInt(orgUnitId))
                    ).done(function (erGatewaysResponse, riskTypesResponse) {
                        self.renderGeneralCategories(erGatewaysResponse[0]);
                        self.renderCategorySpecific(riskTypesResponse[0]);
                        abp.ui.clearBusy();
                    }).fail(function (error) {
                        abp.ui.clearBusy();
                        abp.message.error('Error loading data: ' + error.message);
                    });
                }).fail(function (error) {
                    abp.ui.clearBusy();
                    abp.message.error('Error initializing templates: ' + error.message);
                });
            },

            renderGeneralCategories: function (erGateways) {
                var self = this;
                $('#generalCategoriesContainer').empty();
                categoryIndex = 0;

                if (erGateways && erGateways.length > 0) {
                    erGateways.forEach(function (gateway) {
                        var triggers = [];
                        try {
                            if (gateway.jsonQuestions) {
                                triggers = JSON.parse(gateway.jsonQuestions);
                            }
                        } catch (e) {
                            console.error('Error parsing JSON for category:', gateway.category, e);
                        }
                        self.addGeneralCategory(gateway.category, triggers);
                    });
                } else {
                    // Add empty category if none exist
                    self.addGeneralCategory('', []);
                }
            },

            renderCategorySpecific: function (riskTypes) {
                var self = this;
                $('#categorySpecificContainer').empty();

                if (riskTypes && riskTypes.length > 0) {
                    riskTypes.forEach(function (riskType) {
                        var triggers = [];
                        try {
                            if (riskType.jsonQuestions) {
                                triggers = JSON.parse(riskType.jsonQuestions);
                            }
                        } catch (e) {
                            console.error('Error parsing JSON for risk type:', riskType.title, e);
                        }
                        self.addRiskType(riskType.id, riskType.title, triggers);
                    });
                }
            },

            addGeneralCategory: function (categoryName, triggers) {
                var template = $('#generalCategoryTemplate').html();
                template = template.replace(/\{\{INDEX\}\}/g, categoryIndex);
                template = template.replace(/\{\{CATEGORY_NAME\}\}/g, categoryName || '');

                var $category = $(template);
                $('#generalCategoriesContainer').append($category);

                var $triggersContainer = $category.find('.triggers-container');
                var self = this;

                if (triggers && triggers.length > 0) {
                    triggers.forEach(function (trigger) {
                        self.addTrigger($triggersContainer, trigger);
                    });
                } else {
                    // Add one empty trigger
                    self.addTrigger($triggersContainer, '');
                }

                categoryIndex++;
            },

            addTrigger: function ($container, triggerText) {
                var template = $('#triggerInputTemplate').html();
                template = template.replace(/\{\{TRIGGER_TEXT\}\}/g, triggerText || '');
                $container.append(template);
            },

            addRiskType: function (riskTypeId, riskTypeTitle, triggers) {
                var template = $('#riskTypeTemplate').html();
                template = template.replace(/\{\{RISKTYPE_ID\}\}/g, riskTypeId);
                template = template.replace(/\{\{RISKTYPE_TITLE\}\}/g, riskTypeTitle || '');

                var $riskType = $(template);
                $('#categorySpecificContainer').append($riskType);

                var $triggersContainer = $riskType.find('.escalation-triggers-container');
                var self = this;

                if (triggers && triggers.length > 0) {
                    triggers.forEach(function (trigger) {
                        self.addEscalationTrigger($triggersContainer, trigger);
                    });
                } else {
                    // Add one empty trigger
                    self.addEscalationTrigger($triggersContainer, '');
                }
            },

            addEscalationTrigger: function ($container, triggerText) {
                var template = $('#escalationTriggerInputTemplate').html();
                template = template.replace(/\{\{TRIGGER_TEXT\}\}/g, triggerText || '');
                $container.append(template);
            },

            saveGeneralCategories: function () {
                var self = this;
                var orgUnitId = $('#organizationUnitId').val();

                if (!orgUnitId) {
                    abp.message.warn('Please select an organization first.');
                    return;
                }

                var categories = [];
                var isValid = true;

                $('.general-category-item').each(function () {
                    var $category = $(this);
                    var categoryName = $category.find('.category-name').val().trim();
                    var triggers = [];

                    if (!categoryName) {
                        abp.message.warn('Please enter a category name for all categories.');
                        isValid = false;
                        return false; // break loop
                    }

                    $category.find('.trigger-input').each(function () {
                        var triggerText = $(this).val().trim();
                        if (triggerText) {
                            triggers.push(triggerText);
                        }
                    });

                    if (triggers.length === 0) {
                        abp.message.warn('Please add at least one trigger for category: ' + categoryName);
                        isValid = false;
                        return false; // break loop
                    }

                    categories.push({
                        category: categoryName,
                        jsonQuestions: JSON.stringify(triggers),
                        isPublish: false,
                        organizationUnitId: parseInt(orgUnitId)
                    });
                });

                if (!isValid) {
                    return;
                }

                var input = {
                    organizationUnitId: parseInt(orgUnitId),
                    erGateways: categories
                };

                abp.ui.setBusy();

                _erGatewayService.saveBulk(input)
                    .done(function () {
                        abp.ui.clearBusy();
                        abp.notify.success('General categories saved successfully!');
                        self.loadData(); // Reload data
                    })
                    .fail(function (error) {
                        abp.ui.clearBusy();
                        abp.message.error('Error saving general categories: ' + error.message);
                    });
            },

            saveCategorySpecific: function () {
                var self = this;
                var orgUnitId = $('#organizationUnitId').val();

                if (!orgUnitId) {
                    abp.message.warn('Please select an organization first.');
                    return;
                }

                var riskTypes = [];

                $('.risk-type-item').each(function () {
                    var $riskType = $(this);
                    var riskTypeId = parseInt($riskType.data('risktype-id'));
                    var triggers = [];

                    $riskType.find('.escalation-trigger-input').each(function () {
                        var triggerText = $(this).val().trim();
                        if (triggerText) {
                            triggers.push(triggerText);
                        }
                    });

                    riskTypes.push({
                        riskTypeId: riskTypeId,
                        jsonQuestions: JSON.stringify(triggers)
                    });
                });

                var input = {
                    organizationUnitId: parseInt(orgUnitId),
                    riskTypes: riskTypes
                };

                abp.ui.setBusy();

                _riskTypeService.saveRiskTypeEscalationTriggersBulk(input)
                    .done(function () {
                        abp.ui.clearBusy();
                        abp.notify.success('Category-specific triggers saved successfully!');
                    })
                    .fail(function (error) {
                        abp.ui.clearBusy();
                        abp.message.error('Error saving category-specific triggers: ' + error.message);
                    });
            }
        };

        // Initialize ER Escalation Protocol on page load
        EREscalationProtocol.init();

    });
})();
