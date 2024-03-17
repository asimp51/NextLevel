(function ($) {
    app.modals.CreateOrEditProjectFileModal = function () {

        var _projectFilesService = abp.services.app.projectFiles;
        var _projectFileWorkflowsService = abp.services.app.projectFileWorkflows;

        var _modalManager;
        var _$projectFileInformationForm = null;

		      
        var _transferFileModal = new app.ModalManager({
            viewUrl: abp.appPath + 'App/Projects/TransferFile',
            modalClass: 'TransferFileModal'
        });
        
        function formatState(state) {
            if (!state.id) {
                return state.text;
            }
            var profileId = (state.element.title == "" ? null : state.element.title)
            var profilePicture = "/Profile/GetProfilePictureByUser?userId=" + state.id + "&profilePictureId=" + profileId;

            var $state = $(
                '<span><img src="' + profilePicture + '" class="profile-image-sm rounded-circle" /> ' + state.text + '</span>'
            );
            return $state;

        }
        var modalId;
        this.init = function (modalManager) {
            _modalManager = modalManager;

            var modal = _modalManager.getModal();
            modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });
             modalId = _modalManager.getModalId();

            modal.find("input[name='moveAfter']").on('change', function (event, state) {
                debugger;
                if (event.target.checked) {
                    $("#ProjectFile_MoveAfter").val(true);

                    $("#ProjectFile_MoveAfterId").show();
                }
                else {
                    $("#ProjectFile_MoveAfter").val(true);

                    $("#ProjectFile_MoveAfterId").hide();

                }


            });
            debugger;
            //modal.find("#ProjectFiles_Tags").select2({
            //    tags: [],
            //    tokenSeparators: [',', ' ']
            //});
             modal.find('.date-picker').datetimepicker({
                locale: abp.localization.currentLanguage.name,
                format: 'L'
            });




            modal.find('#kt_repeater_1').repeater({
                initEmpty: false,

                defaultValues: {
                    'text-input': 'foo'
                },
          //      isFirstItemUndeletable: true,
                show: function () {
                    $(this).slideDown();
                    //   var repeaterItems = $("div[data-repeater-item] > div.col-md-11");
                    $(this).find(".appId").attr("id","")
                    debugger;
                    modal.find('.aprrover').each(function (index) {
                        $(this).removeAttr('id');
                        if ($(this).attr("type") != "hidden") {
                            $(this).select2({
                                placeholder: "select user",
                                allowClear: true,
                                dropdownParent: $('#' + modalId),
                                templateResult: formatState,
                                templateSelection: formatState
                            });
                        }


                    });
                    //$(this).find('.select2').removeClass('select2-hidden-accessible');
                    //$(this).find('.select2-container').remove();
                    //var name = $(this).find('select')[0].name;
                    //$("select[name='" + name + "']").select2({
                    //    placeholder: "select user",
                    //    allowClear: true,
                    //    dropdownParent: $('#' + modalId),
                    //    templateResult: formatState,
                    //    templateSelection: formatState
                    //});


                },

                hide: function (deleteElement) {
                    var params = [this];
                    debugger
                    var id = $(this).find(".appId")[0].id;
                    
                    if (id != "") {
                        abp.message.confirm(
                            '',
                            app.localize('AreYouSure'),
                            function (isConfirmed) {
                                if (isConfirmed) {
                                    _projectFileWorkflowsService.delete({
                                        id: id
                                    }).done(function (response) {
                                        if (response) {
                                            $(this).slideUp(deleteElement);
                                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                                            abp.event.trigger('app.createOrEditDocumentManagementModalSaved');

                                        }
                                        else
                                            abp.notify.success(app.localize('Youcannotdelete'));

                                    });
                                }
                            }
                        );
                    }
                    else {

                        $(this).slideUp(deleteElement);

                    }
                },
                ready: function (setIndexes) {
                    modal.find('.aprrover').each(function (index) {
                        $(this).removeAttr('id');
                        if ($(this).attr("type") != "hidden") {
                            $(this).select2({
                                placeholder: "select user",
                                allowClear: true,
                                dropdownParent: $('#' + modalId),
                                templateResult: formatState,
                                templateSelection: formatState
                            });
                        }

                    });
                }
            });
            _$projectFileInformationForm = _modalManager.getModal().find('form[name=ProjectFileInformationsForm]');
            _$projectFileInformationForm.validate();
            debugger;
        //    $("span[id=MyApprovalMenu]").after('<span class="dl-ref bg-primary-500 hidden-nav-function-minify hidden-nav-function-top">7,500+</span>');
            

        };
        function deleteProjectFileWorkflow(projectFileWorkflow) {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _projectFileWorkflowsService.delete({
                            id: projectFileWorkflow
                        }).done(function () {
                            _modalManager.close();

                            abp.notify.success(app.localize('SuccessfullyDeleted'));
                            abp.event.trigger('app.ReloadProjectFileApproverModel', { Id: $("#id").val() });
                            abp.event.trigger('app.createOrEditDocumentManagementModalSaved');
                            abp.event.trigger('app.createOrEditProjectFileModal', { Id: $("#id").val() });

                        //    _createOrEditModal1.open({ id: $("#id").val() });


                        });
                    }
                }
            );
        }

        //var _createOrEditModal11 = new app.ModalManager({
        //    viewUrl: abp.appPath + 'App/ProjectFiles/CreateOrEditModal',
        //    scriptUrl: abp.appPath + 'view-resources/Areas/App/Views/ProjectFiles/_CreateOrEditModal.js',
        //    modalClass: 'CreateOrEditProjectFileModal'
        //});
        $(document).on("click", ".appId", function (event) {
            event.stopImmediatePropagation()
            deleteProjectFileWorkflow(this.id)


        });


        $('#OpenProjectLookupTableButton').click(function () {
            debugger;
            var projectFile = _$projectFileInformationForm.serializeFormToObject();

            _transferFileModal.open({ id: projectFile.projectId, Type: projectFile.type }, function (data) {
                debugger
                _$projectFileInformationForm.find('input[name=MoveAfterName]').val(data.displayName);
                _$projectFileInformationForm.find('input[name=MoveAfterId]').val(data.id);
            });
        });
        $(document).on("click", ".subfolderP", function (event) {
            event.stopImmediatePropagation()
            debugger;
            abp.ui.setBusy("#Movesubfolder");

            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/Projects/TransferFileSub",
                datatype: 'html',
                async: false,
                data: { id: this.id, Type: 2 ,direction :1 },
                success: function (response) {
                    abp.ui.clearBusy("#Movesubfolder");
                    debugger
                    if (response.trim().length !== 0) {
                        $(".Movesubfolder").html("")
                        $(".Movesubfolder").html(response)
                    }
                    else {
                        abp.notify.info(app.localize('FurtherDataNotExist'));

                    }
                }
            });

        });
        $(document).on("click", ".subfolderN", function (event) {
            event.stopImmediatePropagation()
            abp.ui.setBusy("#Movesubfolder");

            $.ajax({
                method: 'POST',
                url: abp.appPath + "App/Projects/TransferFileSub",
                datatype: 'html',
                async: false,
                data: { id: this.id, Type: 2, direction: 0},
                success: function (response) {
                    abp.ui.clearBusy("#Movesubfolder");
                    debugger;
                    if (response.trim().length !== 0) {
                        $(".Movesubfolder").html("")
                        $(".Movesubfolder").html(response)
                    }
                    else {
                        abp.notify.info(app.localize('FurtherDataNotExist'));

                    }
                }
            });

        });

        $('.cancel-button').on('click', function () {
            abp.message.confirm(
                '',
                app.localize('AreYouSure'),
                function (isConfirmed) {
                    if (isConfirmed) {
                        _projectFilesService.deleteWorkflow({
                            id: $("#id").val()
                        }).done(function (result) {
                            if (result) {
                                abp.notify.success(app.localize('SuccessfullyDeleted'));
                                abp.event.trigger('app.ReloadProjectFileApproverModel', { Id: $("#id").val() });
                                abp.event.trigger('app.createOrEditDocumentManagementModalSaved');

                                _modalManager.close();
                            }
                            else
                                abp.notify.success(app.localize('Youcannotcancel'));

                        });
                    }
                }
            );

        });

        $('.Review-button').on('click', function () {
           
            _projectFilesService.review({
                id: this.id
                        }).done(function (result) {
                                abp.notify.success(app.localize('RequestIsSent'));
                               abp.event.trigger('app.ReloadProjectFileApproverModel', { Id: $("#id").val() });
                             //   abp.event.trigger('app.createOrEditDocumentManagementModalSaved');

                           
                        });
               
        });

        $(document).on('change', 'input:radio[name="moveAfterradioId"]', function (e) {
            debugger;
            $("#MoveAfterId").val(this.value)
            $("#MoveAfterName").val(this.id)

            _transferFileModal.close();


        });
        $('#ProjectTable tbody').on('click', '[id*=selectbtn]', function () {
            var data = dataTable.row($(this).parents('tr')).data();
            _modalManager.setResult(data);
            _modalManager.close();
        });
        $(document).on("click", '#ClearProjectNameButton', function () {
            debugger;
            $("#MoveAfterId").val("");
            $("#MoveAfterName").val("");
        });
        
       

        this.save = function () {
            if (!_$projectFileInformationForm.valid()) {
                return;
            }
            debugger;


            var projectFile = _$projectFileInformationForm.serializeFormToObject();
            var Approvers = [];
            $(".aprrover").each(function () {
                debugger;
                Approvers.push(this.value);

            });
            //$.each(projectFile.Repeated, function (i, val) {

            //    console.log(val.Approvees);
            //    Approvers.push(val.Approvees);
            //});

            projectFile.Approvers = Approvers
            if (Approvers.length > 0 || projectFile.isApproved== "true") {
                abp.ui.setBusy("#" + modalId);

                _projectFilesService.update(
                    projectFile
                ).done(function () {
                    abp.notify.info(app.localize('SavedSuccessfully'));
                    $(".approval").text(app.localize('ViewApprovalWorkflow'))
                    $("#start").hide()
                    $("#startAndcancel").show()
                    debugger;

                    var href = document.location.href;
                    var lastPathSegment = href.substr(href.lastIndexOf('/') + 1);
                    if (lastPathSegment == "DocumentManagements" || lastPathSegment == "DocumentManagements#") {
                        abp.event.trigger('app.createOrEditDocumentManagementModalSaved');
                        abp.event.trigger('app.ReloadProjectFileApproverModel', { Id: $("#id").val() });

                    }
                    else
                        abp.event.trigger('app.OpenWorkflow', { isClose: true });
                    _modalManager.close();

                }).always(function () {
                    abp.ui.clearBusy("#" + modalId);
                    _modalManager.close();

                });
            }
            else {
                abp.notify.warn("Select the atleast one approver");

            }
        };


    };
})(jQuery);