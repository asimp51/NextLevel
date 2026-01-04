(function () {
    $(function () {

        var _anayticsCategoriesService = abp.services.app.anayticsCategories;

        var _permissions = {
            create: abp.auth.hasPermission('Pages.AnayticsCategories.Create'),
            edit: abp.auth.hasPermission('Pages.AnayticsCategories.Edit'),
            'delete': abp.auth.hasPermission('Pages.AnayticsCategories.Delete')
        };

        var _createModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnayticsCategories/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnayticsCategories/_CreateOrEditModal.js',
            modalClass: 'CreateAnayticsCategoryModal'
        });

        var _editModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnayticsCategories/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnayticsCategories/_CreateOrEditModal.js',
            modalClass: 'CreateAnayticsCategoryModal'
        });



        //var _entityTypeHistoryModal = app.modals.EntityTypeHistoryModal.create();

        //function entityHistoryIsEnabled() {
        //    return abp.custom.EntityHistory &&
        //        abp.custom.EntityHistory.IsEnabled &&
        //        _.filter(abp.custom.EntityHistory.EnabledEntities, function (entityType) {
        //            return entityType === _entityTypeFullName;
        //        }).length === 1;
        //}

        var organizationTree = {

            $tree: $('#OrganizationUnitEditTree'),

            $emptyInfo: $('#OrganizationUnitTreeEmptyInfo'),

            show: function () {
                organizationTree.$emptyInfo.hide();
                organizationTree.$tree.show();
            },

            hide: function () {
                organizationTree.$emptyInfo.show();
                organizationTree.$tree.hide();
            },

            unitCount: 0,

            setUnitCount: function (unitCount) {
                organizationTree.unitCount = unitCount;
                if (unitCount) {
                    organizationTree.show();
                } else {
                    organizationTree.hide();
                }
            },

            refreshUnitCount: function () {
                organizationTree.setUnitCount(organizationTree.$tree.jstree('get_json').length);
            },

            selectedOu: {
                id: null,
                displayName: null,
                code: null,

                set: function (ouInTree) {
                    if (!ouInTree) {
                        organizationTree.selectedOu.id = null;
                        organizationTree.selectedOu.displayName = null;
                        organizationTree.selectedOu.code = null;
                    } else {
                        organizationTree.selectedOu.id = ouInTree.id;
                        organizationTree.selectedOu.displayName = ouInTree.original.displayName;
                        organizationTree.selectedOu.code = ouInTree.original.code;
                    }

                    //members.load();
                    //roles.load();
                }
            },

            contextMenu: function (node) {

                var items = {
                    editUnit: {
                        label: app.localize('Edit'),
                        icon: 'la la-pencil',
                        _disabled: !_permissions.create,
                        action: function (data) {
                            var instance = $.jstree.reference(data.reference);

                            _editModal.open({
                                id: node.id
                            },
                                function (updatedOu) {
                                    node.original.displayName = updatedOu.displayName;
                                    instance.rename_node(node, organizationTree.generateTextOnTree(updatedOu));
                                });
                        }
                    },

                    addSubUnit: {
                        label: app.localize('AddSubCategory'),
                        icon: 'la la-plus',
                        _disabled: !_permissions.create,
                        action: function () {
                            organizationTree.addUnit(node.id);
                        }
                    },


                    'delete': {
                        label: app.localize("Delete"),
                        icon: 'la la-remove',
                        _disabled: !_permissions.create,
                        action: function (data) {
                            var instance = $.jstree.reference(data.reference);

                            abp.message.confirm(
                                //app.localize('OrganizationUnitDeleteWarningMessage', node.original.displayName),
                                app.localize('AreYouSure'),
                                function (isConfirmed) {
                                    if (isConfirmed) {
                                        _anayticsCategoriesService.delete({
                                            id: node.id
                                        }).done(function () {
                                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                                            instance.delete_node(node);
                                            organizationTree.refreshUnitCount();
                                        }).fail(function (err) {
                                            setTimeout(function () { abp.message.error(err.message); }, 500);
                                        });
                                    }
                                }
                            );
                        }
                    }
                };

                //if (entityHistoryIsEnabled()) {
                //    items.history = {
                //        label: app.localize('History'),
                //        icon: 'la la-history',
                //        _disabled: !_permissions.manageOrganizationTree,
                //        action: function () {
                //            _entityTypeHistoryModal.open({
                //                entityTypeFullName: _entityTypeFullName,
                //                entityId: node.original.id,
                //                entityTypeDescription: node.original.displayName
                //            });
                //        }
                //    };
                //}

                return items;
            },

            addUnit: function (parentId) {
                var instance = $.jstree.reference(organizationTree.$tree);

                _createModal.open({
                    parentId: parentId
                }, function (newOu) {
                    instance.create_node(
                        parentId ? instance.get_node(parentId) : '#',
                        {
                            id: newOu.id,
                            parent: newOu.parentId ? newOu.parentId : '#',
                            code: newOu.code,
                            displayName: newOu.displayName,
                            text: organizationTree.generateTextOnTree(newOu),
                            state: {
                                opened: true
                            }
                        });

                    organizationTree.refreshUnitCount();
                });
            },

            generateTextOnTree: function (ou) {
                var itemClass = "";//(ou.memberCount > 0 || ou.roleCount) ? ' ou-text-has-members' : ' ou-text-no-members';
                return '<span title="' + ou.code + '" class="ou-text text-dark' + itemClass + '" data-ou-id="' + ou.id + '">' +
                    app.htmlUtils.htmlEncodeText(ou.displayName) +
                    ' <i class="fa fa-caret-down text-muted"></i> ' +
                    ' <span style="font-size: .82em; opacity: .5;">';
                //'<span class="ou-text-member-count ml-2">' + ou.memberCount + ' ' + app.localize('Members') +
                //' ,</span> <span class="ou-text-role-count ml-1">' + ou.roleCount + ' ' + app.localize('Roles') +
                //'</span></span></span>';
            },

            //incrementMemberCount: function (ouId, incrementAmount) {
            //    var treeNode = organizationTree.$tree.jstree('get_node', ouId);
            //    treeNode.original.memberCount = treeNode.original.memberCount + incrementAmount;
            //    organizationTree.$tree.jstree('rename_node', treeNode, organizationTree.generateTextOnTree(treeNode.original));
            //},

            //incrementRoleCount: function (ouId, incrementAmount) {
            //    var treeNode = organizationTree.$tree.jstree('get_node', ouId);
            //    treeNode.original.roleCount = treeNode.original.roleCount + incrementAmount;
            //    organizationTree.$tree.jstree('rename_node', treeNode, organizationTree.generateTextOnTree(treeNode.original));
            //},

            getTreeDataFromServer: function (callback) {
                _anayticsCategoriesService.getAnayticsCategories({}).done(function (result) {
                    var treeData = _.map(result.items, function (item) {
                        return {
                            id: item.id,
                            parent: item.parentId ? item.parentId : '#',
                            code: item.code,
                            displayName: item.displayName,
                            // memberCount: item.memberCount,
                            //  roleCount: item.roleCount,
                            text: organizationTree.generateTextOnTree(item),
                            state: {
                                opened: true
                            }
                        };
                    });

                    callback(treeData);
                });
            },

            init: function () {
                organizationTree.getTreeDataFromServer(function (treeData) {

                    organizationTree.setUnitCount(treeData.length);

                    organizationTree.$tree
                        .on('changed.jstree', function (e, data) {
                            if (data.selected.length != 1) {
                                organizationTree.selectedOu.set(null);
                            } else {
                                var selectedNode = data.instance.get_node(data.selected[0]);
                                organizationTree.selectedOu.set(selectedNode);
                            }
                        })
                        .on('move_node.jstree', function (e, data) {

                            var parentNodeName = (!data.parent || data.parent == '#')
                                ? app.localize('Root')
                                : organizationTree.$tree.jstree('get_node', data.parent).original.displayName;

                            abp.message.confirm(
                                app.localize('OrganizationUnitMoveConfirmMessage', data.node.original.displayName, parentNodeName),
                                app.localize('AreYouSure'),
                                function (isConfirmed) {
                                    if (isConfirmed) {
                                        _organizationUnitService.moveOrganizationUnit({
                                            id: data.node.id,
                                            newParentId: data.parent === '#' ? null : data.parent
                                        }).done(function () {
                                            abp.notify.success(app.localize('SuccessfullyMoved'));
                                            organizationTree.reload();
                                        }).fail(function (err) {
                                            organizationTree.$tree.jstree('refresh'); //rollback
                                            setTimeout(function () { abp.message.error(err.message); }, 500);
                                        });
                                    } else {
                                        organizationTree.$tree.jstree('refresh'); //rollback
                                    }
                                }
                            );
                        })
                        .jstree({
                            'core': {
                                data: treeData,
                                multiple: false,
                                check_callback: function (operation, node, node_parent, node_position, more) {
                                    return true;
                                }
                            },
                            types: {
                                "default": {
                                    "icon": "fa fa-folder kt--font-warning"
                                },
                                "file": {
                                    "icon": "fa fa-file  kt--font-warning"
                                }
                            },
                            contextmenu: {
                                items: organizationTree.contextMenu
                            },
                            sort: function (node1, node2) {
                                if (this.get_node(node2).original.displayName < this.get_node(node1).original.displayName) {
                                    return 1;
                                }

                                return -1;
                            },
                            plugins: [
                                'types',
                                'contextmenu',
                                'wholerow',
                                'sort',
                                'dnd'
                            ]
                        });

                    $('#AddCategoryButton').click(function (e) {
                        e.preventDefault();
                        organizationTree.addUnit(null);
                    });

                    organizationTree.$tree.on('click', '.ou-text .fa-caret-down', function (e) {
                        e.preventDefault();

                        var ouId = $(this).closest('.ou-text').attr('data-ou-id');
                        setTimeout(function () {
                            organizationTree.$tree.jstree('show_contextmenu', ouId);
                        }, 100);
                    });
                });
            },

            reload: function () {
                organizationTree.getTreeDataFromServer(function (treeData) {
                    organizationTree.setUnitCount(treeData.length);
                    organizationTree.$tree.jstree(true).settings.core.data = treeData;
                    organizationTree.$tree.jstree('refresh');
                });
            }
        };




        organizationTree.init();


        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////



        var _$analyticReportsTable = $('#AnalyticReportsTable');
        var _analyticReportsService = abp.services.app.analyticReports;

        $('.date-picker').datetimepicker({
            locale: abp.localization.currentLanguage.name,
            format: 'L'
        });

        var _permissions = {
            create: abp.auth.hasPermission('Pages.AnalyticReports.Create'),
            edit: abp.auth.hasPermission('Pages.AnalyticReports.Edit'),
            'delete': abp.auth.hasPermission('Pages.AnalyticReports.Delete')
        };

        var _createOrEditModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticReports/CreateOrEditModal',
            scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/AnalyticReports/_CreateOrEditModal.js',
            modalClass: 'CreateOrEditAnalyticReportModal'
        });

        var _viewAnalyticReportModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/AnalyticReports/ViewanalyticReportModal',
            modalClass: 'ViewAnalyticReportModal'
        });




        var getDateFilter = function (element) {
            if (element.data("DateTimePicker").date() == null) {
                return null;
            }
            return element.data("DateTimePicker").date().format("YYYY-MM-DDT00:00:00Z");
        }

        var dataTable = _$analyticReportsTable.DataTable({
            paging: true,
            serverSide: true,
            processing: true,
            bFilter: false,

            listAction: {
                ajaxFunction: _analyticReportsService.getAll,
                inputFilter: function () {
                    return {
                        filter: $('#AnalyticReportsTableFilter').val(),
                        reportNameFilter: $('#ReportNameFilterId').val(),
                        startPeriodFilter: $('#StartPeriodFilterId').val(),
                        //minFromFilter: getDateFilter($('#MinFromFilterId')),
                        //maxFromFilter: getDateFilter($('#MaxFromFilterId')),
                        //minToFilter: getDateFilter($('#MinToFilterId')),
                        //maxToFilter: getDateFilter($('#MaxToFilterId')),
                        userNameFilter: $('#UserNameFilterId').val(),
                        organizationUnitDisplayNameFilter: $('#OrganizationUnitDisplayNameFilterId').val()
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
                                    _viewAnalyticReportModal.open({ id: data.record.analyticReport.id });
                                }
                            },
                            {
                                text: app.localize('Edit'),
                                visible: function () {
                                    return _permissions.edit;
                                },
                                action: function (data) {
                                    _createOrEditModal.open({ id: data.record.analyticReport.id });
                                }
                            },
                            {
                                text: app.localize('Delete'),
                                visible: function () {
                                    return _permissions.delete;
                                },
                                action: function (data) {
                                    deleteAnalyticReport(data.record.analyticReport);
                                }
                            }]
                    }
                },
                {
                    targets: 1,
                    data: "analyticReport.reportName",
                    name: "reportName"
                },
                {
                    targets: 2,
                    data: "analyticReport.startPeriod",
                    name: "startPeriod"
                },
                {
                    targets: 3,
                    data: "analyticReport.from",
                    name: "from",
                    render: function (from) {
                        if (from) {
                            return moment(from).format('L');
                        }
                        return "";
                    }

                },
                {
                    targets: 4,
                    data: "analyticReport.to",
                    name: "to",
                    render: function (to) {
                        if (to) {
                            return moment(to).format('L');
                        }
                        return "";
                    }

                },
                {
                    targets: 5,
                    data: "userName",
                    name: "userFk.name"
                },
                {
                    targets: 6,
                    data: "organizationUnitDisplayName",
                    name: "organizationUnitFk.displayName"
                }
            ]
        });

        function getAnalyticReports() {
            dataTable.ajax.reload();
        }

        function deleteAnalyticReport(analyticReport) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _analyticReportsService.delete({
                            id: analyticReport.id
                        }).done(function () {
                            getAnalyticReports(true);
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

        $('.createag').click(function () {
            _createOrEditModal.open();
        });

        $('#ExportToExcelButton').click(function () {
            _analyticReportsService
                .getAnalyticReportsToExcel({
                    filter: $('#AnalyticReportsTableFilter').val(),
                    reportNameFilter: $('#ReportNameFilterId').val()
                })
                .done(function (result) {
                    app.downloadTempFile(result);
                });
        });

        abp.event.on('app.createOrEditAnalyticReportModalSaved', function () {
            getAnalyticReports();
        });

        $('#GetAnalyticReportsButton').click(function (e) {
            e.preventDefault();
            getAnalyticReports();
        });

        $(document).keypress(function (e) {
            if (e.which === 13) {
                getAnalyticReports();
            }
        });

    });
})();
